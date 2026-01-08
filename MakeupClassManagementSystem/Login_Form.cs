using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using MakeupClassManagementSystem.Database;
using MakeupClassManagementSystem.Models;
using MakeupClassManagementSystem.Admin_Panel;
using MakeupClassManagementSystem.Student_Panel;

namespace MakeupClassManagementSystem
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Form_Load(object sender, EventArgs e)
        {
            // Test database connection on form load
            if (!DatabaseConnection.TestConnection())
            {
                MessageBox.Show("Database connection failed! Please check your SQL Server connection.", "Connection Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Button_Click(object sender, EventArgs e)
        {
            string username = Id_Textbox.Text.Trim();
            string password = Password_Textbox.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_UserLogin", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool isActive = Convert.ToBoolean(reader["IsActive"]);
                                if (isActive)
                                {
                                    CurrentUser.UserID = Convert.ToInt32(reader["UserID"]);
                                    CurrentUser.Username = reader["Username"].ToString();
                                    CurrentUser.FullName = reader["FullName"].ToString();
                                    CurrentUser.UserType = reader["UserType"].ToString();

                                    // Robust column check for TeacherID/StudentID
                                    if (HasColumn(reader, "TeacherID") && !reader.IsDBNull(reader.GetOrdinal("TeacherID")))
                                        CurrentUser.TeacherID = reader.GetInt32(reader.GetOrdinal("TeacherID"));
                                    else
                                        CurrentUser.TeacherID = null;

                                    if (HasColumn(reader, "StudentID") && !reader.IsDBNull(reader.GetOrdinal("StudentID")))
                                        CurrentUser.StudentID = reader.GetInt32(reader.GetOrdinal("StudentID"));
                                    else
                                        CurrentUser.StudentID = null;

                                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    this.DialogResult = DialogResult.OK;
                                }
                                else
                                {
                                    MessageBox.Show("Your account is pending for admin approval.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SignIn_Button_Click(object sender, EventArgs e)
        {
            using (SignIn_Form signIn_Form = new SignIn_Form())
            {
                this.Hide();
                signIn_Form.ShowDialog();
                Id_Textbox.Clear();
                Password_Textbox.Clear();
                Id_Textbox.Focus();
                // Hide any duplicate Login_Form except this (do not close)
                foreach (Form f in Application.OpenForms)
                {
                    if (f is Login_Form && f != this)
                    {
                        f.Hide();
                    }
                }
                this.Show();
                this.BringToFront();
            }
        }

        private void SignIn_LinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SignIn_Form signInForm = new SignIn_Form())
            {
                this.Hide();
                signInForm.ShowDialog();
                Id_Textbox.Clear();
                Password_Textbox.Clear();
                Id_Textbox.Focus();
                // Hide any duplicate Login_Form except this (do not close)
                foreach (Form f in Application.OpenForms)
                {
                    if (f is Login_Form && f != this)
                    {
                        f.Hide();
                    }
                }
                this.Show();
                this.BringToFront();
            }
        }

        private void Clear_Button_Click(object sender, EventArgs e)
        {
            Id_Textbox.Clear();
            Password_Textbox.Clear();
            Id_Textbox.Focus();
        }

        private bool HasColumn(IDataRecord reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // Static class to store current user information
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string UserType { get; set; }
        public static int? TeacherID { get; set; }
        public static int? StudentID { get; set; }
    }
}
