using System.Windows.Forms;

namespace CourseEnrolmentManagementSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnStudents;
        private Button btnCourses;
        private Button btnEnrolments;
        private Button btnExit;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnStudents = new Button();
            btnCourses = new Button();
            btnEnrolments = new Button();
            btnExit = new Button();
            lblStatus = new Label();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(40, 30);
            lblTitle.Text = "Course Enrolment Management System";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = System.Drawing.Color.DimGray;
            lblSubtitle.Location = new System.Drawing.Point(42, 70);
            lblSubtitle.Text = "Manage students, degree programmes, and enrolments.";

            // btnStudents
            btnStudents.Location = new System.Drawing.Point(42, 130);
            btnStudents.Size = new System.Drawing.Size(220, 48);
            btnStudents.Text = "Manage Students";
            btnStudents.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnStudents.Click += btnStudents_Click;

            // btnCourses
            btnCourses.Location = new System.Drawing.Point(42, 190);
            btnCourses.Size = new System.Drawing.Size(220, 48);
            btnCourses.Text = "Manage Courses";
            btnCourses.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnCourses.Click += btnCourses_Click;

            // btnEnrolments
            btnEnrolments.Location = new System.Drawing.Point(42, 250);
            btnEnrolments.Size = new System.Drawing.Size(220, 48);
            btnEnrolments.Text = "Manage Enrolments";
            btnEnrolments.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnEnrolments.Click += btnEnrolments_Click;

            // btnExit
            btnExit.Location = new System.Drawing.Point(42, 320);
            btnExit.Size = new System.Drawing.Size(220, 40);
            btnExit.Text = "Exit";
            btnExit.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnExit.Click += btnExit_Click;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(42, 380);
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatus.Text = "Checking database connection...";

            // MainForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(480, 430);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(btnStudents);
            Controls.Add(btnCourses);
            Controls.Add(btnEnrolments);
            Controls.Add(btnExit);
            Controls.Add(lblStatus);
            MinimumSize = new System.Drawing.Size(500, 480);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Course Enrolment Management System";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
