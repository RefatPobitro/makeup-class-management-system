using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using MakeupClassManagementSystem.Database;

namespace MakeupClassManagementSystem
{
    public partial class SignIn_Form : Form
    {
        public SignIn_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Signin_Button_Click(object sender, EventArgs e)
        {
            string username = Id_Textbox.Text.Trim();
            string password = Password_Textbox.Text;
            string userType = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(userType))
            {
                MessageBox.Show("Please fill in all required fields: User ID, Password, and User Role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Username", username);
                        if ((int)checkCommand.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Username already exists. Please choose a different one.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string query = "INSERT INTO Users (Username, Password, UserType, FullName, Email, Phone, Address, IsActive) VALUES (@Username, @Password, @UserType, @FullName, @Email, NULL, NULL, 0)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@UserType", userType);
                        command.Parameters.AddWithValue("@FullName", username); 
                        command.Parameters.AddWithValue("@Email", username + "@example.com");

                        if (command.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Registration successful! Please wait for admin approval.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                            new Login_Form().Show();
                        }
                        else
                        {
                            MessageBox.Show("Registration failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Login_Form().ShowDialog();
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
