using System;
using System.Data;
using System.Windows.Forms;
using MakeupClassManagementSystem.Database;

namespace MakeupClassManagementSystem.Admin_Panel
{
    public partial class ScheduleEditForm : Form
    {
        private int? scheduleId;
        private bool isEdit;

        public ScheduleEditForm(int? scheduleId = null)
        {
            InitializeComponent();
            this.scheduleId = scheduleId;
            isEdit = scheduleId.HasValue;
            LoadDropdowns();
            if (isEdit) LoadScheduleData();
        }

        private void LoadDropdowns()
        {
            comboTeacher.DataSource = DatabaseConnection.GetAllTeachers();
            comboTeacher.DisplayMember = "FullName";
            comboTeacher.ValueMember = "TeacherID";
            comboCourse.DataSource = DatabaseConnection.GetAllCourses();
            comboCourse.DisplayMember = "CourseName";
            comboCourse.ValueMember = "CourseID";
            comboType.Items.AddRange(new string[] { "Regular", "Makeup" });
            comboType.SelectedIndex = 0;
        }

        private void LoadScheduleData()
        {
            var dt = DatabaseConnection.GetData("SELECT * FROM Schedules WHERE ScheduleID = @id", new System.Data.SqlClient.SqlParameter("@id", scheduleId));
            if (dt.Rows.Count == 1)
            {
                var row = dt.Rows[0];
                comboTeacher.SelectedValue = row["TeacherID"];
                comboCourse.SelectedValue = row["CourseID"];
                datePicker.Value = Convert.ToDateTime(row["ScheduleDate"]);
                startTimePicker.Value = DateTime.Today.Add((TimeSpan)row["StartTime"]);
                endTimePicker.Value = DateTime.Today.Add((TimeSpan)row["EndTime"]);
                txtRoom.Text = row["Room"].ToString();
                comboType.SelectedItem = row["ScheduleType"].ToString();
                txtNotes.Text = row["Notes"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int teacherId = (int)comboTeacher.SelectedValue;
            int courseId = (int)comboCourse.SelectedValue;
            DateTime date = datePicker.Value.Date;
            TimeSpan startTime = startTimePicker.Value.TimeOfDay;
            TimeSpan endTime = endTimePicker.Value.TimeOfDay;
            string room = txtRoom.Text.Trim();
            string scheduleType = comboType.SelectedItem.ToString();
            string notes = txtNotes.Text.Trim();
            bool success;
            if (isEdit)
            {
                success = DatabaseConnection.UpdateSchedule(scheduleId.Value, date, startTime, endTime, room, notes);
            }
            else
            {
                success = DatabaseConnection.AddSchedule(teacherId, courseId, date, startTime, endTime, room, scheduleType, notes);
            }
            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to save schedule.");
            }
        }
    }
} 