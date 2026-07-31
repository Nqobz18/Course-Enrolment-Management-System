using System;

namespace CourseEnrolmentManagementSystem.Models
{
    /// <summary>
    /// Represents a student record in the system.
    /// </summary>
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime RegisteredOn { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public override string ToString() => $"{StudentNumber} - {FullName}";
    }
}
