using MakeupClassManagementSystem.Student_Panel;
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
    public partial class Teacher_Dashboard : Form
    {
        private int currentTeacherID = 1; // Default teacher ID for testing
        
        public Teacher_Dashboard()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public Teacher_Dashboard(int teacherID) : this()
        {
            currentTeacherID = teacherID;
        }

        private void Mycourses_Button_Click(object sender, EventArgs e)
        {
            var form = new My_Course_Form(currentTeacherID);
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            var form = new Book_Schedule_Form(currentTeacherID);
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }

        private void Notice_Button_Click(object sender, EventArgs e)
        {
            var form = new Notice_Form();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }
        
        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Teacher_Dashboard_Load(object sender, EventArgs e)
        {
            LoadTeacherInfo();
        }

        private void LoadTeacherInfo()
        {
            try
            {
                // Get teacher information
                string query = @"SELECT u.FullName, t.Department, t.Qualification, t.Experience
                                FROM Teachers t
                                JOIN Users u ON t.UserID = u.UserID
                                WHERE t.TeacherID = @TeacherID";
                
                DataTable teacherInfo = DatabaseConnection.GetData(query,
                    new System.Data.SqlClient.SqlParameter("@TeacherID", currentTeacherID));

                if (teacherInfo != null && teacherInfo.Rows.Count > 0)
                {
                    DataRow row = teacherInfo.Rows[0];
                    // Update labels with teacher information
                    // You can add labels to display this information
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load teacher information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Mycourse_Panel(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            
        }
    }
}
