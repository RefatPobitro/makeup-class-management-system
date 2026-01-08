using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MakeupClassManagementSystem.Database;
using MakeupClassManagementSystem.Admin_Panel;

namespace MakeupClassManagementSystem.Admin_Panel
{
    public partial class Admin_Dashboard_Form : Form
    {
        // Dropdowns for teacher, course, schedule type
        private DataGridView dataGridViewAvailable;
        private DataGridView dataGridViewRequested;
        private DataGridView dataGridViewBooked;
        private Button Accept_button;
        private Button Cancel_button;

        public Admin_Dashboard_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeScheduleGrids();
            // Bind button events
            this.Add_button.Click += Add_button_Click;
            this.Update_button.Click += Update_button_Click;
            this.Delete_button.Click += Delete_button_Click;
        }

        private void InitializeScheduleGrids()
        {
            // Available
            dataGridViewAvailable = dataGridView1;
            // Remove original CourseName and TeacherName columns if they exist
            if (dataGridViewAvailable.Columns.Contains("CourseName"))
                dataGridViewAvailable.Columns.Remove("CourseName");
            if (dataGridViewAvailable.Columns.Contains("TeacherName"))
                dataGridViewAvailable.Columns.Remove("TeacherName");
            // Set up ComboBox columns for CourseName and TeacherName
            if (!dataGridViewAvailable.Columns.Contains("CourseName"))
            {
                var courseCol = new DataGridViewComboBoxColumn();
                courseCol.Name = "CourseName";
                courseCol.HeaderText = "CourseName";
                courseCol.DataSource = DatabaseConnection.GetAllCourses();
                courseCol.DisplayMember = "CourseName";
                courseCol.ValueMember = "CourseName";
                dataGridViewAvailable.Columns.Add(courseCol);
            }
            if (!dataGridViewAvailable.Columns.Contains("TeacherName"))
            {
                var teacherCol = new DataGridViewComboBoxColumn();
                teacherCol.Name = "TeacherName";
                teacherCol.HeaderText = "TeacherName";
                teacherCol.DataSource = DatabaseConnection.GetAllTeachers();
                teacherCol.DisplayMember = "FullName";
                teacherCol.ValueMember = "FullName";
                dataGridViewAvailable.Columns.Add(teacherCol);
            }
            // Requested
            dataGridViewRequested = new DataGridView { Left = dataGridView1.Left, Top = dataGridView1.Bottom + 10, Width = dataGridView1.Width, Height = 150, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            this.panel2.Controls.Add(dataGridViewRequested);
            // Booked
            dataGridViewBooked = dataGridView2;
            // Accept button for requested
            Accept_button = new Button { Text = "Accept", Left = dataGridViewRequested.Right - 120, Top = dataGridViewRequested.Bottom + 5, Width = 100, Height = 35, BackColor = System.Drawing.Color.MediumSeaGreen, ForeColor = System.Drawing.Color.White };
            Accept_button.Click += Accept_button_Click;
            this.panel2.Controls.Add(Accept_button);
            // Cancel button for booked
            Cancel_button = CancleSchedule_button;
            Cancel_button.Click += Cancel_button_Click;
        }

        private void LoadSchedules()
        {
            dataGridViewAvailable.DataSource = DatabaseConnection.GetAvailableSchedules();
            dataGridViewRequested.DataSource = DatabaseConnection.GetRequestedSchedules();
            dataGridViewBooked.DataSource = DatabaseConnection.GetBookedSchedules();

            // শুধু এই কলামগুলো দেখান
            string[] important = { "ScheduleDate", "StartTime", "EndTime", "Room", "Status" };

            foreach (DataGridViewColumn col in dataGridViewAvailable.Columns)
            {
                // ComboBox কলামগুলো দেখান
                if (col is DataGridViewComboBoxColumn)
                    col.Visible = true;
                // important array-তে থাকলে দেখান
                else if (important.Contains(col.Name))
                    col.Visible = true;
                // বাকি সব লুকিয়ে দিন
                else
                    col.Visible = false;
            }
            dataGridViewAvailable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // Booked টেবিলের জন্য
            string[] bookedImportant = { "CourseName", "TeacherName", "ScheduleDate", "StartTime", "EndTime", "Room", "Status" };
            foreach (DataGridViewColumn col in dataGridViewBooked.Columns)
            {
                if (bookedImportant.Contains(col.Name))
                    col.Visible = true;
                else
                    col.Visible = false;
            }
            dataGridViewBooked.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadSchedules();
        }

        private void Add_button_Click(object sender, EventArgs e)
        {
            dataGridViewAvailable.EndEdit();
            try
            {
                int lastRowIdx = dataGridViewAvailable.Rows.Count - 2;
                if (lastRowIdx < 0) { MessageBox.Show("No new row to add."); return; }
                var row = dataGridViewAvailable.Rows[lastRowIdx];
                DateTime scheduleDate = Convert.ToDateTime(row.Cells["ScheduleDate"].Value);
                TimeSpan startTime = TimeSpan.Parse(row.Cells["StartTime"].Value.ToString());
                TimeSpan endTime = TimeSpan.Parse(row.Cells["EndTime"].Value.ToString());
                string room = row.Cells["Room"].Value?.ToString();
                string scheduleType = row.Cells["Status"].Value?.ToString() ?? "Makeup";
                string courseName = row.Cells["CourseName"].Value?.ToString();
                string teacherName = row.Cells["TeacherName"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(courseName) || string.IsNullOrWhiteSpace(teacherName))
                {
                    MessageBox.Show("Please fill all required fields (Room, CourseName, TeacherName)");
                    return;
                }
                int courseId = DatabaseConnection.GetCourseIdByName(courseName);
                int teacherId = DatabaseConnection.GetTeacherIdByName(teacherName);
                if (courseId == 0 || teacherId == 0)
                {
                    MessageBox.Show("Invalid Course or Teacher name.");
                    return;
                }
                bool success = DatabaseConnection.AddSchedule(teacherId, courseId, scheduleDate, startTime, endTime, room, scheduleType, "");
                if (success)
                {
                    MessageBox.Show("Schedule added successfully.");
                    LoadSchedules();
                }
                else
                {
                    MessageBox.Show("Failed to add schedule.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
            }
        }

        private void Update_button_Click(object sender, EventArgs e)
        {
            dataGridViewAvailable.EndEdit();
            if (dataGridViewAvailable.CurrentRow == null)
            {
                MessageBox.Show("Select a schedule to update.");
                return;
            }
            try
            {
                int scheduleId = (int)dataGridViewAvailable.CurrentRow.Cells["ScheduleID"].Value;
                DateTime scheduleDate = Convert.ToDateTime(dataGridViewAvailable.CurrentRow.Cells["ScheduleDate"].Value);
                TimeSpan startTime = TimeSpan.Parse(dataGridViewAvailable.CurrentRow.Cells["StartTime"].Value.ToString());
                TimeSpan endTime = TimeSpan.Parse(dataGridViewAvailable.CurrentRow.Cells["EndTime"].Value.ToString());
                string room = dataGridViewAvailable.CurrentRow.Cells["Room"].Value?.ToString();
                string notes = "";
                bool success = DatabaseConnection.UpdateSchedule(scheduleId, scheduleDate, startTime, endTime, room, notes);
                if (success)
                {
                    MessageBox.Show("Schedule updated.");
                    LoadSchedules();
                }
                else
                {
                    MessageBox.Show("Failed to update schedule.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
            }
        }

        private void Delete_button_Click(object sender, EventArgs e)
        {
            if (dataGridViewAvailable.CurrentRow == null)
            {
                MessageBox.Show("Select a schedule to delete.");
                return;
            }
            int scheduleId = (int)dataGridViewAvailable.CurrentRow.Cells["ScheduleID"].Value;
            if (MessageBox.Show("Are you sure you want to delete this schedule?", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool success = DatabaseConnection.DeleteSchedule(scheduleId);
                if (success)
                {
                    MessageBox.Show("Schedule deleted.");
                    LoadSchedules();
                }
                else
                {
                    MessageBox.Show("Failed to delete schedule.");
                }
            }
        }

        private void Mycourses_Button_Click(object sender, EventArgs e)
        {
            var form = new New_Registered_Form();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }

        private void View_Notice_Button_Click(object sender, EventArgs e)
        {
            var form = new User_List_Form();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }

        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Accept_button_Click(object sender, EventArgs e)
        {
            if (dataGridViewRequested.CurrentRow == null) { MessageBox.Show("Select a request to accept."); return; }
            int scheduleId = (int)dataGridViewRequested.CurrentRow.Cells["ScheduleID"].Value;
            int adminId = 1; // TODO: Replace with actual logged-in admin UserID
            bool success = DatabaseConnection.AcceptSchedule(scheduleId, adminId);
            if (success) { MessageBox.Show("Accepted!"); LoadSchedules(); }
            else { MessageBox.Show("Failed to accept."); }
        }

        private void Cancel_button_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooked.CurrentRow == null) { MessageBox.Show("Select a booked schedule to cancel."); return; }
            int scheduleId = (int)dataGridViewBooked.CurrentRow.Cells["ScheduleID"].Value;
            bool success = DatabaseConnection.CancelSchedule(scheduleId);
            if (success) { MessageBox.Show("Cancelled!"); LoadSchedules(); }
            else { MessageBox.Show("Failed to cancel."); }
        }

        private void Search_Button_Click(object sender, EventArgs e)
        {
            string keyword = Search_Textbox.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) { LoadSchedules(); return; }
            dataGridViewAvailable.DataSource = DatabaseConnection.SearchSchedules(keyword);
        }
    }
}
