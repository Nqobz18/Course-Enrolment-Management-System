using System;
using System.Windows.Forms;
using CourseEnrolmentManagementSystem.Data;
using CourseEnrolmentManagementSystem.Models;

namespace CourseEnrolmentManagementSystem.Forms
{
    public partial class CourseForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private int? _selectedCourseId = null;

        public CourseForm()
        {
            InitializeComponent();
            Load += CourseForm_Load;
            dgvCourses.SelectionChanged += DgvCourses_SelectionChanged;
        }

        private void CourseForm_Load(object sender, EventArgs e) => RefreshGrid();

        private void RefreshGrid()
        {
            try
            {
                var courses = _db.GetAllCourses();
                dgvCourses.DataSource = null;
                dgvCourses.DataSource = courses;

                if (dgvCourses.Columns["IsFull"] != null)
                    dgvCourses.Columns["IsFull"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load courses: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCourses_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow?.DataBoundItem is not Course course) return;

            _selectedCourseId = course.CourseID;
            txtCourseCode.Text = course.CourseCode;
            txtCourseName.Text = course.CourseName;
            txtFaculty.Text = course.Faculty;
            numDuration.Value = course.DurationYears;
            numCapacity.Value = course.Capacity;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCourseCode.Text) ||
                string.IsNullOrWhiteSpace(txtCourseName.Text) ||
                string.IsNullOrWhiteSpace(txtFaculty.Text))
            {
                MessageBox.Show("Course code, course name, and faculty are required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private Course BuildCourseFromInputs() => new Course
        {
            CourseID = _selectedCourseId ?? 0,
            CourseCode = txtCourseCode.Text.Trim().ToUpper(),
            CourseName = txtCourseName.Text.Trim(),
            Faculty = txtFaculty.Text.Trim(),
            DurationYears = (int)numDuration.Value,
            Capacity = (int)numCapacity.Value
        };

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _db.AddCourse(BuildCourseFromInputs());
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not add course: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCourseId == null)
            {
                MessageBox.Show("Select a course from the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput()) return;

            try
            {
                _db.UpdateCourse(BuildCourseFromInputs());
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update course: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCourseId == null)
            {
                MessageBox.Show("Select a course from the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete this course and all related enrolments?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _db.DeleteCourse(_selectedCourseId.Value);
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete course: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            _selectedCourseId = null;
            txtCourseCode.Clear();
            txtCourseName.Clear();
            txtFaculty.Clear();
            numDuration.Value = 3;
            numCapacity.Value = 50;
            dgvCourses.ClearSelection();
        }
    }
}
