namespace CourseEnrolmentManagementSystem.Models
{
    /// <summary>
    /// Represents a degree programme / course that students can enrol in.
    /// </summary>
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Faculty { get; set; }
        public int DurationYears { get; set; }
        public int Capacity { get; set; }

        /// <summary>Current number of active enrolments (populated by queries, not stored).</summary>
        public int EnrolledCount { get; set; }

        public bool IsFull => EnrolledCount >= Capacity;

        public override string ToString() => $"{CourseCode} - {CourseName}";
    }
}
