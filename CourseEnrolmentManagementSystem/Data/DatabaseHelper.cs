using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using CourseEnrolmentManagementSystem.Models;

namespace CourseEnrolmentManagementSystem.Data
{
    /// <summary>
    /// Centralises all database connectivity and CRUD operations for the
    /// Course Enrolment Management System. Uses parameterised queries
    /// throughout to prevent SQL injection.
    /// </summary>
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["CourseEnrolmentDB"].ConnectionString;
        }

        private SqlConnection GetConnection() => new SqlConnection(_connectionString);

        public bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ------------------------------------------------------------------
        // STUDENTS
        // ------------------------------------------------------------------

        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();
            const string sql = @"SELECT StudentID, StudentNumber, FirstName, LastName, Email,
                                         PhoneNumber, DateOfBirth, RegisteredOn
                                  FROM Students ORDER BY LastName, FirstName;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(MapStudent(reader));
            }
            return students;
        }

        public int AddStudent(Student student)
        {
            const string sql = @"INSERT INTO Students (StudentNumber, FirstName, LastName, Email, PhoneNumber, DateOfBirth)
                                  OUTPUT INSERTED.StudentID
                                  VALUES (@StudentNumber, @FirstName, @LastName, @Email, @PhoneNumber, @DateOfBirth);";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            AddStudentParameters(cmd, student);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public void UpdateStudent(Student student)
        {
            const string sql = @"UPDATE Students SET
                                    StudentNumber = @StudentNumber,
                                    FirstName = @FirstName,
                                    LastName = @LastName,
                                    Email = @Email,
                                    PhoneNumber = @PhoneNumber,
                                    DateOfBirth = @DateOfBirth
                                  WHERE StudentID = @StudentID;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            AddStudentParameters(cmd, student);
            cmd.Parameters.AddWithValue("@StudentID", student.StudentID);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteStudent(int studentId)
        {
            const string sql = "DELETE FROM Students WHERE StudentID = @StudentID;";
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@StudentID", studentId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private static void AddStudentParameters(SqlCommand cmd, Student student)
        {
            cmd.Parameters.AddWithValue("@StudentNumber", student.StudentNumber);
            cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
            cmd.Parameters.AddWithValue("@LastName", student.LastName);
            cmd.Parameters.AddWithValue("@Email", student.Email);
            cmd.Parameters.AddWithValue("@PhoneNumber", (object)student.PhoneNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object)student.DateOfBirth ?? DBNull.Value);
        }

        private static Student MapStudent(SqlDataReader reader) => new Student
        {
            StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
            StudentNumber = reader.GetString(reader.GetOrdinal("StudentNumber")),
            FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
            LastName = reader.GetString(reader.GetOrdinal("LastName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
            DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
            RegisteredOn = reader.GetDateTime(reader.GetOrdinal("RegisteredOn"))
        };

        // ------------------------------------------------------------------
        // COURSES
        // ------------------------------------------------------------------

        public List<Course> GetAllCourses()
        {
            var courses = new List<Course>();
            const string sql = @"SELECT c.CourseID, c.CourseCode, c.CourseName, c.Faculty,
                                         c.DurationYears, c.Capacity,
                                         (SELECT COUNT(*) FROM Enrolments e
                                            WHERE e.CourseID = c.CourseID AND e.Status = 'Active') AS EnrolledCount
                                  FROM Courses c
                                  ORDER BY c.CourseName;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courses.Add(new Course
                {
                    CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
                    CourseCode = reader.GetString(reader.GetOrdinal("CourseCode")),
                    CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                    Faculty = reader.GetString(reader.GetOrdinal("Faculty")),
                    DurationYears = reader.GetInt32(reader.GetOrdinal("DurationYears")),
                    Capacity = reader.GetInt32(reader.GetOrdinal("Capacity")),
                    EnrolledCount = reader.GetInt32(reader.GetOrdinal("EnrolledCount"))
                });
            }
            return courses;
        }

        public int AddCourse(Course course)
        {
            const string sql = @"INSERT INTO Courses (CourseCode, CourseName, Faculty, DurationYears, Capacity)
                                  OUTPUT INSERTED.CourseID
                                  VALUES (@CourseCode, @CourseName, @Faculty, @DurationYears, @Capacity);";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            AddCourseParameters(cmd, course);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public void UpdateCourse(Course course)
        {
            const string sql = @"UPDATE Courses SET
                                    CourseCode = @CourseCode,
                                    CourseName = @CourseName,
                                    Faculty = @Faculty,
                                    DurationYears = @DurationYears,
                                    Capacity = @Capacity
                                  WHERE CourseID = @CourseID;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            AddCourseParameters(cmd, course);
            cmd.Parameters.AddWithValue("@CourseID", course.CourseID);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteCourse(int courseId)
        {
            const string sql = "DELETE FROM Courses WHERE CourseID = @CourseID;";
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CourseID", courseId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private static void AddCourseParameters(SqlCommand cmd, Course course)
        {
            cmd.Parameters.AddWithValue("@CourseCode", course.CourseCode);
            cmd.Parameters.AddWithValue("@CourseName", course.CourseName);
            cmd.Parameters.AddWithValue("@Faculty", course.Faculty);
            cmd.Parameters.AddWithValue("@DurationYears", course.DurationYears);
            cmd.Parameters.AddWithValue("@Capacity", course.Capacity);
        }

        // ------------------------------------------------------------------
        // ENROLMENTS
        // ------------------------------------------------------------------

        public List<Enrolment> GetAllEnrolments()
        {
            var enrolments = new List<Enrolment>();
            const string sql = @"SELECT e.EnrolmentID, e.StudentID, e.CourseID, e.EnrolmentDate, e.Status,
                                         s.StudentNumber, (s.FirstName + ' ' + s.LastName) AS StudentName,
                                         c.CourseCode, c.CourseName
                                  FROM Enrolments e
                                  JOIN Students s ON s.StudentID = e.StudentID
                                  JOIN Courses c ON c.CourseID = e.CourseID
                                  ORDER BY e.EnrolmentDate DESC;";

            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                enrolments.Add(new Enrolment
                {
                    EnrolmentID = reader.GetInt32(reader.GetOrdinal("EnrolmentID")),
                    StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
                    CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
                    EnrolmentDate = reader.GetDateTime(reader.GetOrdinal("EnrolmentDate")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    StudentNumber = reader.GetString(reader.GetOrdinal("StudentNumber")),
                    StudentName = reader.GetString(reader.GetOrdinal("StudentName")),
                    CourseCode = reader.GetString(reader.GetOrdinal("CourseCode")),
                    CourseName = reader.GetString(reader.GetOrdinal("CourseName"))
                });
            }
            return enrolments;
        }

        /// <summary>
        /// Enrols a student into a course, first validating that the course
        /// has not reached capacity and that the student is not already enrolled.
        /// </summary>
        /// <returns>An empty string on success, or a validation error message.</returns>
        public string EnrolStudent(int studentId, int courseId)
        {
            using var conn = GetConnection();
            conn.Open();

            const string dupSql = @"SELECT COUNT(*) FROM Enrolments
                                     WHERE StudentID = @StudentID AND CourseID = @CourseID AND Status = 'Active';";
            using (var dupCmd = new SqlCommand(dupSql, conn))
            {
                dupCmd.Parameters.AddWithValue("@StudentID", studentId);
                dupCmd.Parameters.AddWithValue("@CourseID", courseId);
                if ((int)dupCmd.ExecuteScalar() > 0)
                    return "This student is already enrolled in that course.";
            }

            const string capSql = @"SELECT c.Capacity,
                                            (SELECT COUNT(*) FROM Enrolments e WHERE e.CourseID = c.CourseID AND e.Status = 'Active') AS EnrolledCount
                                     FROM Courses c WHERE c.CourseID = @CourseID;";
            using (var capCmd = new SqlCommand(capSql, conn))
            {
                capCmd.Parameters.AddWithValue("@CourseID", courseId);
                using var reader = capCmd.ExecuteReader();
                if (reader.Read())
                {
                    int capacity = reader.GetInt32(0);
                    int enrolled = reader.GetInt32(1);
                    if (enrolled >= capacity)
                        return "This course has reached its enrolment capacity.";
                }
            }

            const string insertSql = @"INSERT INTO Enrolments (StudentID, CourseID, Status)
                                        VALUES (@StudentID, @CourseID, 'Active');";
            using (var insertCmd = new SqlCommand(insertSql, conn))
            {
                insertCmd.Parameters.AddWithValue("@StudentID", studentId);
                insertCmd.Parameters.AddWithValue("@CourseID", courseId);
                insertCmd.ExecuteNonQuery();
            }

            return string.Empty;
        }

        public void CancelEnrolment(int enrolmentId)
        {
            const string sql = "UPDATE Enrolments SET Status = 'Cancelled' WHERE EnrolmentID = @EnrolmentID;";
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EnrolmentID", enrolmentId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
