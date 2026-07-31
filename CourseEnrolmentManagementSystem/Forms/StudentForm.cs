using System;
using System.Windows.Forms;
using CourseEnrolmentManagementSystem.Data;
using CourseEnrolmentManagementSystem.Models;

namespace CourseEnrolmentManagementSystem.Forms
{
    public partial class StudentForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private int? _selectedStudentId = null;

        public StudentForm()
        {
            InitializeComponent();
            Load += StudentForm_Load;
            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged;
        }

        private void StudentForm_Load(object sender, EventArgs e) => RefreshGrid();

        private void RefreshGrid()
        {
            try
            {
                var students = _db.GetAllStudents();
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                if (dgvStudents.Columns["FullName"] != null)
                    dgvStudents.Columns["FullName"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load students: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is not Student student) return;

            _selectedStudentId = student.StudentID;
            txtStudentNumber.Text = student.StudentNumber;
            txtFirstName.Text = student.FirstName;
            txtLastName.Text = student.LastName;
            txtEmail.Text = student.Email;
            txtPhone.Text = student.PhoneNumber;
            dtpDob.Value = student.DateOfBirth ?? DateTime.Now.AddYears(-18);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentNumber.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Student number, first name, last name, and email are required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Student BuildStudentFromInputs() => new Student
        {
            StudentID = _selectedStudentId ?? 0,
            StudentNumber = txtStudentNumber.Text.Trim(),
            FirstName = txtFirstName.Text.Trim(),
            LastName = txtLastName.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
            DateOfBirth = dtpDob.Value.Date
        };

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _db.AddStudent(BuildStudentFromInputs());
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not add student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == null)
            {
                MessageBox.Show("Select a student from the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput()) return;

            try
            {
                _db.UpdateStudent(BuildStudentFromInputs());
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == null)
            {
                MessageBox.Show("Select a student from the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete this student and all of their enrolments?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _db.DeleteStudent(_selectedStudentId.Value);
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            _selectedStudentId = null;
            txtStudentNumber.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            dtpDob.Value = DateTime.Now.AddYears(-18);
            dgvStudents.ClearSelection();
        }
    }
}
