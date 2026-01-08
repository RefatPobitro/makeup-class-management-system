using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MakeupClassManagementSystem.Database
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString = @"Server=.\SQLEXPRESS;Database=MakeupClassManagementDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }
        
        public static DataTable GetData(string query, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        if (parameters != null && parameters.Length > 0)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database query failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; 
            }
            return dataTable;
        }

        // This method is obsolete and was causing errors. Use GetData for SELECT queries.
        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
             return GetData(query, parameters);
        }

        // Get all teachers (for dropdown)
        public static DataTable GetAllTeachers()
        {
            string query = @"SELECT t.TeacherID, u.FullName FROM Teachers t JOIN Users u ON t.UserID = u.UserID WHERE u.IsActive = 1 ORDER BY u.FullName";
            return GetData(query);
        }

        // Get all courses (for dropdown)
        public static DataTable GetAllCourses()
        {
            string query = @"SELECT CourseID, CourseCode, CourseName FROM Courses WHERE IsActive = 1 ORDER BY CourseCode";
            return GetData(query);
        }

        // Add a new schedule (Admin)
        public static bool AddSchedule(int teacherId, int courseId, DateTime date, TimeSpan startTime, TimeSpan endTime, string room, string scheduleType, string notes)
        {
            string query = @"INSERT INTO Schedules (TeacherID, CourseID, ScheduleDate, StartTime, EndTime, Room, ScheduleType, Status, CreatedDate, Notes, RequestedBy, AcceptedBy) VALUES (@TeacherID, @CourseID, @ScheduleDate, @StartTime, @EndTime, @Room, @ScheduleType, 'Available', GETDATE(), @Notes, NULL, NULL)";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@TeacherID", teacherId),
                new SqlParameter("@CourseID", courseId),
                new SqlParameter("@ScheduleDate", date),
                new SqlParameter("@StartTime", startTime),
                new SqlParameter("@EndTime", endTime),
                new SqlParameter("@Room", room),
                new SqlParameter("@ScheduleType", scheduleType),
                new SqlParameter("@Notes", notes ?? (object)DBNull.Value)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Get all available schedules (for teacher)
        public static DataTable GetAvailableSchedules()
        {
            string query = @"SELECT s.*, c.CourseCode, c.CourseName, u.FullName AS TeacherName FROM Schedules s JOIN Courses c ON s.CourseID = c.CourseID JOIN Teachers t ON s.TeacherID = t.TeacherID JOIN Users u ON t.UserID = u.UserID WHERE s.Status = 'Available' ORDER BY s.ScheduleDate, s.StartTime";
            return GetData(query);
        }

        // Teacher requests a schedule
        public static bool RequestSchedule(int scheduleId, int teacherId)
        {
            string query = "UPDATE Schedules SET Status = 'Requested', RequestedBy = @TeacherID WHERE ScheduleID = @ScheduleID";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ScheduleID", scheduleId),
                new SqlParameter("@TeacherID", teacherId)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Admin views requested schedules
        public static DataTable GetRequestedSchedules()
        {
            string query = @"SELECT s.*, c.CourseCode, c.CourseName, u.FullName AS TeacherName, tu.FullName AS RequestedByName FROM Schedules s JOIN Courses c ON s.CourseID = c.CourseID JOIN Teachers t ON s.TeacherID = t.TeacherID JOIN Users u ON t.UserID = u.UserID LEFT JOIN Teachers tr ON s.RequestedBy = tr.TeacherID LEFT JOIN Users tu ON tr.UserID = tu.UserID WHERE s.Status = 'Requested' ORDER BY s.ScheduleDate, s.StartTime";
            return GetData(query);
        }

        // Admin accepts a requested schedule
        public static bool AcceptSchedule(int scheduleId, int adminId)
        {
            string query = "UPDATE Schedules SET Status = 'Booked', AcceptedBy = @AdminID WHERE ScheduleID = @ScheduleID";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ScheduleID", scheduleId),
                new SqlParameter("@AdminID", adminId)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Admin views booked schedules
        public static DataTable GetBookedSchedules()
        {
            string query = @"SELECT s.*, c.CourseCode, c.CourseName, u.FullName AS TeacherName, tu.FullName AS RequestedByName, au.FullName AS AcceptedByName FROM Schedules s JOIN Courses c ON s.CourseID = c.CourseID JOIN Teachers t ON s.TeacherID = t.TeacherID JOIN Users u ON t.UserID = u.UserID LEFT JOIN Teachers tr ON s.RequestedBy = tr.TeacherID LEFT JOIN Users tu ON tr.UserID = tu.UserID LEFT JOIN Users au ON s.AcceptedBy = au.UserID WHERE s.Status = 'Booked' ORDER BY s.ScheduleDate, s.StartTime";
            return GetData(query);
        }

        // Admin cancels a booked schedule
        public static bool CancelSchedule(int scheduleId)
        {
            string query = "UPDATE Schedules SET Status = 'Cancelled' WHERE ScheduleID = @ScheduleID";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ScheduleID", scheduleId)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Teacher views their own requested/booked schedules
        public static DataTable GetTeacherSchedules(int teacherId)
        {
            string query = @"SELECT s.*, c.CourseCode, c.CourseName FROM Schedules s JOIN Courses c ON s.CourseID = c.CourseID WHERE (s.RequestedBy = @TeacherID OR s.TeacherID = @TeacherID) AND (s.Status = 'Requested' OR s.Status = 'Booked') ORDER BY s.ScheduleDate, s.StartTime";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@TeacherID", teacherId)
            };
            return GetData(query, parameters);
        }

        // Student views all booked schedules
        public static DataTable GetStudentSchedules()
        {
            string query = @"SELECT s.*, c.CourseCode, c.CourseName, u.FullName AS TeacherName FROM Schedules s JOIN Courses c ON s.CourseID = c.CourseID JOIN Teachers t ON s.TeacherID = t.TeacherID JOIN Users u ON t.UserID = u.UserID WHERE s.Status = 'Booked' ORDER BY s.ScheduleDate, s.StartTime";
            return GetData(query);
        }

        // Search schedules (all statuses)
        public static DataTable SearchSchedules(string keyword)
        {
            string query = @"SELECT s.*, c.CourseCode, c.CourseName, u.FullName AS TeacherName FROM Schedules s JOIN Courses c ON s.CourseID = c.CourseID JOIN Teachers t ON s.TeacherID = t.TeacherID JOIN Users u ON t.UserID = u.UserID WHERE (c.CourseCode LIKE @kw OR c.CourseName LIKE @kw OR u.FullName LIKE @kw OR s.Room LIKE @kw) ORDER BY s.ScheduleDate, s.StartTime";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };
            return GetData(query, parameters);
        }

        // Update a schedule (Admin)
        public static bool UpdateSchedule(int scheduleId, DateTime date, TimeSpan startTime, TimeSpan endTime, string room, string notes)
        {
            string query = @"UPDATE Schedules SET ScheduleDate = @Date, StartTime = @StartTime, EndTime = @EndTime, Room = @Room, Notes = @Notes WHERE ScheduleID = @ScheduleID";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Date", date),
                new SqlParameter("@StartTime", startTime),
                new SqlParameter("@EndTime", endTime),
                new SqlParameter("@Room", room),
                new SqlParameter("@Notes", notes ?? (object)DBNull.Value),
                new SqlParameter("@ScheduleID", scheduleId)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Delete a schedule (Admin)
        public static bool DeleteSchedule(int scheduleId)
        {
            string query = @"DELETE FROM Schedules WHERE ScheduleID = @ScheduleID";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ScheduleID", scheduleId)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        // Helper: Get CourseID by CourseName
        public static int GetCourseIdByName(string courseName)
        {
            string query = "SELECT CourseID FROM Courses WHERE CourseName = @name";
            var dt = GetData(query, new SqlParameter("@name", courseName));
            if (dt.Rows.Count == 1)
                return Convert.ToInt32(dt.Rows[0]["CourseID"]);
            return 0;
        }

        // Helper: Get TeacherID by TeacherName
        public static int GetTeacherIdByName(string teacherName)
        {
            string query = "SELECT t.TeacherID FROM Teachers t JOIN Users u ON t.UserID = u.UserID WHERE u.FullName = @name";
            var dt = GetData(query, new SqlParameter("@name", teacherName));
            if (dt.Rows.Count == 1)
                return Convert.ToInt32(dt.Rows[0]["TeacherID"]);
            return 0;
        }
    }
} 