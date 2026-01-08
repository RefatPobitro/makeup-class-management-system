using System;

namespace MakeupClassManagementSystem.Models
{
    public class Schedule
    {
        public int ScheduleID { get; set; }
        public int TeacherID { get; set; }
        public int CourseID { get; set; }
        public DateTime ScheduleDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; }
        public string ScheduleType { get; set; } // Regular, Makeup
        public string Status { get; set; } // Scheduled, Completed, Cancelled
        public DateTime CreatedDate { get; set; }
        public string Notes { get; set; }
        
        // Additional properties for display
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string TeacherName { get; set; }
    }
} 