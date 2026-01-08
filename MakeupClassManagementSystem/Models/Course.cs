using System;

namespace MakeupClassManagementSystem.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Credit { get; set; }
        public string Department { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string TeacherName { get; set; }
        public int EnrolledStudents { get; set; }
        public string Semester { get; set; }
        public string Year { get; set; }
    }
} 