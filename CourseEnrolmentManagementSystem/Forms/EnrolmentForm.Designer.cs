using System.Windows.Forms;

namespace CourseEnrolmentManagementSystem.Forms
{
    partial class EnrolmentForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblStudent, lblCourse;
        private ComboBox cmbStudents, cmbCourses;
        private Button btnEnrol, btnCancel, btnRefresh;
        private DataGridView dgvEnrolments;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblStudent = new Label();
            lblCourse = new Label();
            cmbStudents = new ComboBox();
            cmbCourses = new ComboBox();
            btnEnrol = new Button();
            btnCancel = new Button();
            btnRefresh = new Button();
            dgvEnrolments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEnrolments).BeginInit();
            SuspendLayout();

            // Enrol panel
            lblStudent.Text = "Student:";
            lblStudent.Location = new System.Drawing.Point(16, 18);
            lblStudent.AutoSize = true;
            cmbStudents.Location = new System.Drawing.Point(80, 15);
            cmbStudents.Size = new System.Drawing.Size(240, 23);
            cmbStudents.DropDownStyle = ComboBoxStyle.DropDownList;

            lblCourse.Text = "Course:";
            lblCourse.Location = new System.Drawing.Point(336, 18);
            lblCourse.AutoSize = true;
            cmbCourses.Location = new System.Drawing.Point(390, 15);
            cmbCourses.Size = new System.Drawing.Size(260, 23);
            cmbCourses.DropDownStyle = ComboBoxStyle.DropDownList;

            btnEnrol.Text = "Enrol Student";
            btnEnrol.Location = new System.Drawing.Point(16, 50);
            btnEnrol.Size = new System.Drawing.Size(140, 32);
            btnEnrol.Click += btnEnrol_Click;

            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new System.Drawing.Point(166, 50);
            btnRefresh.Size = new System.Drawing.Size(100, 32);
            btnRefresh.Click += btnRefresh_Click;

            // dgvEnrolments
            dgvEnrolments.Location = new System.Drawing.Point(16, 94);
            dgvEnrolments.Size = new System.Drawing.Size(634, 280);
            dgvEnrolments.AllowUserToAddRows = false;
            dgvEnrolments.AllowUserToDeleteRows = false;
            dgvEnrolments.ReadOnly = true;
            dgvEnrolments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrolments.MultiSelect = false;
            dgvEnrolments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnrolments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            btnCancel.Text = "Cancel Selected Enrolment";
            btnCancel.Location = new System.Drawing.Point(16, 386);
            btnCancel.Size = new System.Drawing.Size(200, 34);
            btnCancel.Click += btnCancel_Click;

            // EnrolmentForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(666, 440);
            MinimumSize = new System.Drawing.Size(682, 480);
            Controls.Add(lblStudent);
            Controls.Add(cmbStudents);
            Controls.Add(lblCourse);
            Controls.Add(cmbCourses);
            Controls.Add(btnEnrol);
            Controls.Add(btnRefresh);
            Controls.Add(dgvEnrolments);
            Controls.Add(btnCancel);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Manage Enrolments";
            ((System.ComponentModel.ISupportInitialize)dgvEnrolments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
