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

namespace MakeupClassManagementSystem.Student_Panel
{
    public partial class St_MyCourses_Form : Form
    {
        private int currentStudentID = 0;

        public St_MyCourses_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public St_MyCourses_Form(int studentID) : this()
        {
            currentStudentID = studentID;
        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Notice_Button_Click(object sender, EventArgs e)
        {
            var form = new View_Notice_Form();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }

        private void Logout_button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void St_MyCourses_Form_Load(object sender, EventArgs e)
        {
            LoadStudentCourses();
        }

        private void LoadStudentCourses()
        {
            try
            {
                if (currentStudentID == 0)
                {
                    // If no student ID provided, try to get from current user session
                    // For now, we'll use a default student ID for testing
                    currentStudentID = 1; // This should be replaced with actual session management
                }

                // Get student courses using stored procedure
                string query = "EXEC sp_GetStudentCourses @StudentID";
                DataTable coursesTable = DatabaseConnection.GetData(query, 
                    new System.Data.SqlClient.SqlParameter("@StudentID", currentStudentID));

                if (coursesTable != null && coursesTable.Rows.Count > 0)
                {
                    dataGridView1.DataSource = coursesTable;
                    
                    // Hide CourseID column for better display
                    if (dataGridView1.Columns["CourseID"] != null)
                        dataGridView1.Columns["CourseID"].Visible = false;
                        
                    // Format the grid
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    
                    // Update course count
                    label2.Text = $"Total Courses: {coursesTable.Rows.Count}";
                }
                else
                {
                    MessageBox.Show("No courses found for this student.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    label2.Text = "Total Courses: 0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load student courses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Refresh_button_Click(object sender, EventArgs e)
        {
            LoadStudentCourses();
        }

        private void ViewSchedule_button_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a course to view schedule.", "No Course Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int courseID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CourseID"].Value);
                string courseName = dataGridView1.CurrentRow.Cells["CourseName"].Value.ToString();
                
                // Show schedule for this course
                string query = @"SELECT s.ScheduleDate, s.StartTime, s.EndTime, s.Room, s.ScheduleType, s.Status, s.Notes
                                FROM Schedules s
                                WHERE s.CourseID = @CourseID
                                ORDER BY s.ScheduleDate, s.StartTime";
                
                DataTable scheduleTable = DatabaseConnection.GetData(query,
                    new System.Data.SqlClient.SqlParameter("@CourseID", courseID));

                if (scheduleTable != null && scheduleTable.Rows.Count > 0)
                {
                    string message = $"Schedule for {courseName}:\n\n";
                    foreach (DataRow row in scheduleTable.Rows)
                    {
                        message += $"Date: {Convert.ToDateTime(row["ScheduleDate"]).ToString("dd/MM/yyyy")}\n";
                        message += $"Time: {TimeSpan.Parse(row["StartTime"].ToString()).ToString(@"hh\:mm")} - {TimeSpan.Parse(row["EndTime"].ToString()).ToString(@"hh\:mm")}\n";
                        message += $"Room: {row["Room"]}\n";
                        message += $"Type: {row["ScheduleType"]}\n";
                        message += $"Status: {row["Status"]}\n";
                        if (row["Notes"] != DBNull.Value)
                            message += $"Notes: {row["Notes"]}\n";
                        message += "----------------------------------------\n";
                    }
                    
                    MessageBox.Show(message, $"Schedule - {courseName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No schedule found for {courseName}.", "No Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load schedule: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
