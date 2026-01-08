using System;

namespace MakeupClassManagementSystem.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string UserType { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        // Additional properties for specific user types
        public int? TeacherID { get; set; }
        public int? StudentID { get; set; }
        public string StudentID_Number { get; set; }
        public string Department { get; set; }
        public string Batch { get; set; }
        public string Semester { get; set; }
    }
} 