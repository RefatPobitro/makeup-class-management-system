using MakeupClassManagementSystem.Database;
using MakeupClassManagementSystem.Student_Panel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MakeupClassManagementSystem.Admin_Panel
{
    public partial class New_Registered_Form : Form
    {
        // private DataTable pendingUsersTable;

        public New_Registered_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(New_Registered_Form_Load);
            this.Enable_button.Click += new EventHandler(Enable_button_Click);
            this.Reject_button.Click += new EventHandler(Reject_button_Click);
            dataGridView1.MultiSelect = false;
        }

        private void New_Registered_Form_Load(object sender, EventArgs e)
        {
            LoadPendingUsers();
        }

        private void LoadPendingUsers()
        {
            try
            {
                // Only show relevant columns for pending users
                string query = "SELECT UserID, FullName, Username, Email, UserType, CreatedDate FROM Users WHERE IsActive = 0";
                DataTable pendingUsersTable = DatabaseConnection.GetData(query);
                if (pendingUsersTable != null)
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = pendingUsersTable;
                    if (dataGridView1.Columns["UserID"] != null)
                        dataGridView1.Columns["UserID"].Visible = false;
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
                else
                {
                    MessageBox.Show("Could not load pending users data.", "Data Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load pending users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Enable_button_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to enable.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);
                string query = "UPDATE Users SET IsActive = 1 WHERE UserID = @UserID";
                SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };
                int rowsAffected = DatabaseConnection.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("User account has been enabled successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingUsers(); // Refresh the list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to enable account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Reject_button_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to reject.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Are you sure you want to permanently reject and delete this user?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            try
            {
                int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);
                string query = "DELETE FROM Users WHERE UserID = @UserID";
                SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };
                int rowsAffected = DatabaseConnection.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("User account has been rejected and deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingUsers(); // Refresh the list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reject account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void User_List_button_Click(object sender, EventArgs e)
        {
            var form = new User_List_Form();
            form.Show();
            this.Dispose();
        }

        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
