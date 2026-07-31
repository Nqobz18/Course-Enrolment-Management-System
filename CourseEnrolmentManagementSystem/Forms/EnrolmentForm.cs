using System;
using System.Windows.Forms;
using CourseEnrolmentManagementSystem.Data;
using CourseEnrolmentManagementSystem.Models;

namespace CourseEnrolmentManagementSystem.Forms
{
    public partial class EnrolmentForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public EnrolmentForm()
        {
            InitializeComponent();
            Load += EnrolmentForm_Load;
        }

        private void EnrolmentForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadCourses();
            RefreshGrid();
        }

        private void LoadStudents()
        {
            cmbStudents.DataSource = _db.GetAllStudents();
            // Student.ToString() is overridden to show "StudentNumber - FullName",
            // so no DisplayMember is needed — ComboBox falls back to ToString().
        }

        private void LoadCourses()
        {
            cmbCourses.DataSource = _db.GetAllCourses();
            // Course.ToString() is overridden to show "CourseCode - CourseName".
        }

        private void RefreshGrid()
        {
            try
            {
                var enrolments = _db.GetAllEnrolments();
                dgvEnrolments.DataSource = null;
                dgvEnrolments.DataSource = enrolments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load enrolments: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnrol_Click(object sender, EventArgs e)
        {
            if (cmbStudents.SelectedItem is not Student student ||
                cmbCourses.SelectedItem is not Course course)
            {
                MessageBox.Show("Select both a student and a course.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string error = _db.EnrolStudent(student.StudentID, course.CourseID);
                if (!string.IsNullOrEmpty(error))
                {
                    MessageBox.Show(error, "Cannot Enrol", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RefreshGrid();
                LoadCourses(); // refresh enrolled counts
                MessageBox.Show($"{student.FullName} has been enrolled in {course.CourseName}.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not enrol student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvEnrolments.CurrentRow?.DataBoundItem is not Enrolment enrolment)
            {
                MessageBox.Show("Select an enrolment from the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Cancel {enrolment.StudentName}'s enrolment in {enrolment.CourseName}?",
                "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _db.CancelEnrolment(enrolment.EnrolmentID);
                RefreshGrid();
                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not cancel enrolment: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
            LoadCourses();
            RefreshGrid();
        }
    }
}
