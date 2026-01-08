using System;

namespace MakeupClassManagementSystem.Models
{
    public class Notice
    {
        public int NoticeID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int PostedBy { get; set; }
        public DateTime PostedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public string NoticeType { get; set; } // General, Course, Department
        
        // Additional properties for display
        public string PostedByName { get; set; }
        public string ReadStatus { get; set; } // Read, Unread
    }
} 