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

namespace MakeupClassManagementSystem
{
    public partial class Book_Schedule_Form : Form
    {
        private int teacherId; // Set this from login/session
        private DataGridView dataGridViewAvailable;
        private DataGridView dataGridViewReserved;

        public Book_Schedule_Form(int teacherId)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.teacherId = teacherId;
            InitializeScheduleGrids();
        }

        private void InitializeScheduleGrids()
        {
            // Remove old TextBox controls if present
            if (this.Controls.Contains(AvailableSchedule_textBox))
                this.Controls.Remove(AvailableSchedule_textBox);
            if (this.Controls.Contains(Reserved_textBox))
                this.Controls.Remove(Reserved_textBox);

            // Available Schedules DataGridView
            dataGridViewAvailable = new DataGridView
            {
                Left = 350,
                Top = 70,
                Width = 900,
                Height = 220,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Name = "dataGridViewAvailable"
            };
            this.Controls.Add(dataGridViewAvailable);

            // Reserved/Booked Schedules DataGridView
            dataGridViewReserved = new DataGridView
            {
                Left = 350,
                Top = 320,
                Width = 900,
                Height = 220,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Name = "dataGridViewReserved"
            };
            this.Controls.Add(dataGridViewReserved);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadSchedules();
        }

        private void LoadSchedules()
        {
            dataGridViewAvailable.DataSource = DatabaseConnection.GetAvailableSchedules();
            dataGridViewReserved.DataSource = DatabaseConnection.GetTeacherSchedules(teacherId);
            // Show only important columns
            string[] important = { "CourseName", "TeacherName", "ScheduleDate", "StartTime", "EndTime", "Room", "Status" };
            foreach (DataGridViewColumn col in dataGridViewAvailable.Columns)
                col.Visible = important.Contains(col.Name);
            dataGridViewAvailable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            foreach (DataGridViewColumn col in dataGridViewReserved.Columns)
                col.Visible = important.Contains(col.Name);
            dataGridViewReserved.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void Request_button_Click(object sender, EventArgs e)
        {
            if (dataGridViewAvailable.CurrentRow == null) { MessageBox.Show("Select a schedule to request."); return; }
            int scheduleId = (int)dataGridViewAvailable.CurrentRow.Cells["ScheduleID"].Value;
            bool success = DatabaseConnection.RequestSchedule(scheduleId, teacherId);
            if (success)
            {
                MessageBox.Show("Requested!");
                LoadSchedules();
            }
            else
            {
                MessageBox.Show("Failed to request schedule.");
            }
        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Mycourses_Button_Click(object sender, EventArgs e)
        {
            var form = new My_Course_Form(0);
            form.Show();
            this.Dispose();
        }

        private void Notice_Button_Click(object sender, EventArgs e)
        {
            var form = new Notice_Form();
            form.Show();
            this.Dispose();
        }

        private void Logout_button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
