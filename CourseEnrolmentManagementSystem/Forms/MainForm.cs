using System;
using System.Windows.Forms;
using CourseEnrolmentManagementSystem.Data;

namespace CourseEnrolmentManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public MainForm()
        {
            InitializeComponent();
            Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = _db.TestConnection()
                ? "Database connection: OK"
                : "Database connection: FAILED — check App.config connection string.";
            lblStatus.ForeColor = _db.TestConnection() ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            using var form = new StudentForm();
            form.ShowDialog(this);
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            using var form = new CourseForm();
            form.ShowDialog(this);
        }

        private void btnEnrolments_Click(object sender, EventArgs e)
        {
            using var form = new EnrolmentForm();
            form.ShowDialog(this);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
