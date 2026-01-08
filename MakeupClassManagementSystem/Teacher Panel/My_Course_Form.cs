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
    public partial class My_Course_Form : Form
    {
        private int currentTeacherID = 0;

        public My_Course_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public My_Course_Form(int teacherID) : this()
        {
            currentTeacherID = teacherID;
        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Bookschedule_Button_Click(object sender, EventArgs e)
        {
            var form = new Book_Schedule_Form(currentTeacherID);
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
        private void My_Course_Form_Load(object sender, EventArgs e)
        {
            LoadTeacherCourses();
        }

        private void LoadTeacherCourses()
        {
            try
            {
                if (currentTeacherID == 0)
                {
                    // If no teacher ID provided, try to get from current user session
                    // For now, we'll use a default teacher ID for testing
                    currentTeacherID = 1; // This should be replaced with actual session management
                }

                // Get teacher courses using stored procedure
                string query = "EXEC sp_GetTeacherCourses @TeacherID";
                DataTable coursesTable = DatabaseConnection.GetData(query, 
                    new System.Data.SqlClient.SqlParameter("@TeacherID", currentTeacherID));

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
                    MessageBox.Show("No courses found for this teacher.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    label2.Text = "Total Courses: 0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load teacher courses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Course1_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // This can be used to filter courses or show specific course details
        }

        private void Refresh_button_Click(object sender, EventArgs e)
        {
            LoadTeacherCourses();
        }

        private void ViewStudents_button_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a course to view students.", "No Course Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int courseID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CourseID"].Value);
                string courseName = dataGridView1.CurrentRow.Cells["CourseName"].Value.ToString();
                
                // Show enrolled students for this course
                string query = @"SELECT s.StudentID_Number, u.FullName, u.Email, u.Phone, sc.EnrollmentDate
                                FROM StudentCourses sc
                                JOIN Students s ON sc.StudentID = s.StudentID
                                JOIN Users u ON s.UserID = u.UserID
                                WHERE sc.CourseID = @CourseID AND sc.TeacherID = @TeacherID AND sc.IsActive = 1
                                ORDER BY u.FullName";
                
                DataTable studentsTable = DatabaseConnection.GetData(query,
                    new System.Data.SqlClient.SqlParameter("@CourseID", courseID),
                    new System.Data.SqlClient.SqlParameter("@TeacherID", currentTeacherID));

                if (studentsTable != null && studentsTable.Rows.Count > 0)
                {
                    string message = $"Students enrolled in {courseName}:\n\n";
                    foreach (DataRow row in studentsTable.Rows)
                    {
                        message += $"ID: {row["StudentID_Number"]}\n";
                        message += $"Name: {row["FullName"]}\n";
                        message += $"Email: {row["Email"]}\n";
                        message += $"Phone: {row["Phone"]}\n";
                        message += $"Enrolled: {Convert.ToDateTime(row["EnrollmentDate"]).ToString("dd/MM/yyyy")}\n";
                        message += "----------------------------------------\n";
                    }
                    
                    MessageBox.Show(message, $"Students - {courseName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No students enrolled in {courseName}.", "No Students", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
