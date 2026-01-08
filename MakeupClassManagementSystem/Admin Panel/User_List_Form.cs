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

namespace MakeupClassManagementSystem.Admin_Panel
{
    public partial class User_List_Form : Form
    {
        public User_List_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }
        
        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
            // Ensure Admin_Dashboard_Form is visible after closing
            bool dashboardOpen = false;
            foreach (Form f in Application.OpenForms)
            {
                if (f is Admin_Dashboard_Form)
                {
                    dashboardOpen = true;
                    if (!f.Visible) f.Show();
                    break;
                }
            }
            if (!dashboardOpen)
            {
                var dashboard = new Admin_Dashboard_Form();
                dashboard.Show();
            }
        }

        private void Mycourses_Button_Click(object sender, EventArgs e)
        {
            var form = new New_Registered_Form();
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }

        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        
        private void User_List_Form_Load(object sender, EventArgs e)
        {
            LoadAllUsers();
        }

        private void LoadAllUsers()
        {
            try
            {
                // Query to get all users using stored procedure
                DataTable usersTable = DatabaseConnection.GetData("SELECT * FROM Users WHERE IsActive = 1");

                if (usersTable != null && usersTable.Rows.Count > 0)
                {
                    dataGridView2.DataSource = usersTable;
                    
                    // Hide UserID column for better display
                    if (dataGridView2.Columns["UserID"] != null)
                        dataGridView2.Columns["UserID"].Visible = false;
                        
                    // Format the grid
                    dataGridView2.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
                else
                {
                    MessageBox.Show("No users found in the database.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load user list: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete_button_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["UserID"].Value);
            string userType = dataGridView2.CurrentRow.Cells["UserType"].Value.ToString();
            string username = dataGridView2.CurrentRow.Cells["Username"].Value.ToString();

            // Prevent self-delete for default admin
            if (CurrentUser.Username == "shoriful0404" && username == "shoriful0404")
            {
                MessageBox.Show("You cannot delete yourself (default admin).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Only default admin can delete admin users (except himself)
            if (userType == "Admin")
            {
                if (CurrentUser.Username != "shoriful0404")
                {
                    MessageBox.Show("Only the default admin can delete admin users.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string deleteQuery = "DELETE FROM Users WHERE UserID = @UserID";
                int result = MakeupClassManagementSystem.Database.DatabaseConnection.ExecuteNonQuery(
                    deleteQuery,
                    new System.Data.SqlClient.SqlParameter("@UserID", userId)
                );
                if (result > 0)
                {
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllUsers(); // Refresh list
                }
            }
        }

        private void Update_button_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to update.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int userId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["UserID"].Value);
                string currentStatus = dataGridView2.CurrentRow.Cells["IsActive"].Value.ToString();
                
                // Toggle active status
                bool newStatus = !Convert.ToBoolean(currentStatus);
                string updateQuery = "UPDATE Users SET IsActive = @IsActive WHERE UserID = @UserID";
                
                int result = DatabaseConnection.ExecuteNonQuery(updateQuery, 
                    new System.Data.SqlClient.SqlParameter("@IsActive", newStatus),
                    new System.Data.SqlClient.SqlParameter("@UserID", userId));

                if (result > 0)
                {
                    string statusText = newStatus ? "activated" : "deactivated";
                    MessageBox.Show($"User {statusText} successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllUsers(); // Refresh list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void Refresh_button_Click(object sender, EventArgs e)
        {
            LoadAllUsers();
        }

        private void Disable_button_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to disable.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Are you sure you want to disable this user?", "Confirm Disable", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            try
            {
                int userId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["UserID"].Value);
                string query = "UPDATE Users SET IsActive = 0 WHERE UserID = @UserID";
                var parameters = new System.Data.SqlClient.SqlParameter[] { new System.Data.SqlClient.SqlParameter("@UserID", userId) };
                int rowsAffected = DatabaseConnection.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("User has been disabled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to disable user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Search_Textbox_TextChanged(object sender, EventArgs e)
        {
            string filterText = Search_Textbox.Text.Trim().ToLower();
            if (dataGridView2.DataSource is DataTable dt)
            {
                if (string.IsNullOrEmpty(filterText))
                {
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    var filtered = dt.AsEnumerable()
                        .Where(row => row["Username"].ToString().ToLower().Contains(filterText)
                            || row["Email"].ToString().ToLower().Contains(filterText)
                            || row["FullName"].ToString().ToLower().Contains(filterText))
                        .CopyToDataTable();
                    dataGridView2.DataSource = filtered;
                }
            }
        }
    }
}
