using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MakeupClassManagementSystem.Admin_Panel;
using MakeupClassManagementSystem.Models;
using MakeupClassManagementSystem.Student_Panel;

namespace MakeupClassManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            EnsureDefaultAdmin();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (Login_Form loginForm = new Login_Form())
                {
                    var result = loginForm.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        switch (CurrentUser.UserType)
                        {
                            case "Admin":
                                Application.Run(new Admin_Dashboard_Form());
                                break;
                            case "Teacher":
                                Application.Run(new Teacher_Dashboard(CurrentUser.TeacherID.GetValueOrDefault()));
                                break;
                            case "Student":
                                Application.Run(new Student_Dashboard_Form(CurrentUser.StudentID.GetValueOrDefault()));
                                break;
                        }
                        break; // Dashboard থেকে logout করলে অ্যাপ বন্ধ হবে
                    }
                    else
                    {
                        break; // Login cancel করলে অ্যাপ বন্ধ হবে
                    }
                }
            }
        }

        private static void EnsureDefaultAdmin()
        {
            string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = 'shoriful0404'";
            object result = MakeupClassManagementSystem.Database.DatabaseConnection.ExecuteScalar(checkQuery);
            if (Convert.ToInt32(result) == 0)
            {
                string insertQuery = "INSERT INTO Users (FullName, Username, Password, UserType, Email, IsActive) VALUES (@FullName, @Username, @Password, @UserType, @Email, 1)";
                MakeupClassManagementSystem.Database.DatabaseConnection.ExecuteNonQuery(
                    insertQuery,
                    new System.Data.SqlClient.SqlParameter("@FullName", "Default Admin"),
                    new System.Data.SqlClient.SqlParameter("@Username", "shoriful0404"),
                    new System.Data.SqlClient.SqlParameter("@Password", "0404"),
                    new System.Data.SqlClient.SqlParameter("@UserType", "Admin"),
                    new System.Data.SqlClient.SqlParameter("@Email", "admin@system.com")
                );
            }
        }
    }
}
