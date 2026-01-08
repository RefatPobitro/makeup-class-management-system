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
    public partial class Student_Dashboard_Form : Form
    {
        private int currentStudentID = 1; // Default student ID for testing
        
        public Student_Dashboard_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public Student_Dashboard_Form(int studentID) : this()
        {
            currentStudentID = studentID;
        }

        private void Notice_Button_Click(object sender, EventArgs e)
        {
            var form = new View_Notice_Form();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }
        
        private void Mycourses_Button_Click(object sender, EventArgs e)
        {
            var form = new St_MyCourses_Form(currentStudentID);
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }
        
        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Home_Button_Click(object sender, EventArgs e)
        {

        }

        private void DisplayUpComingClass_Panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Search_Textbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Search_Button_Click(object sender, EventArgs e)
        {

        }

        private void Student_Dashboard_Form_Load(object sender, EventArgs e)
        {
            LoadStudentInfo();
        }

        private void LoadStudentInfo()
        {
            try
            {
                // Get student information
                string query = @"SELECT u.FullName, s.StudentID_Number, s.Batch, s.Semester, s.Department
                                FROM Students s
                                JOIN Users u ON s.UserID = u.UserID
                                WHERE s.StudentID = @StudentID";
                
                DataTable studentInfo = DatabaseConnection.GetData(query,
                    new System.Data.SqlClient.SqlParameter("@StudentID", currentStudentID));

                if (studentInfo != null && studentInfo.Rows.Count > 0)
                {
                    DataRow row = studentInfo.Rows[0];
                    // Update labels with student information
                    // You can add labels to display this information
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load student information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
