using System;

namespace CourseEnrolmentManagementSystem.Models
{
    /// <summary>
    /// Represents a single student's enrolment into a course.
    /// </summary>
    public class Enrolment
    {
        public int EnrolmentID { get; set; }
        public int StudentID { get; set; }
        public int CourseID { get; set; }
        public DateTime EnrolmentDate { get; set; }
        public string Status { get; set; }

        // Convenience fields populated by JOIN queries for display in the grid.
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
    }
}
