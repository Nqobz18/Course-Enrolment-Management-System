using System.Windows.Forms;

namespace CourseEnrolmentManagementSystem.Forms
{
    partial class CourseForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvCourses;
        private Label lblCourseCode, lblCourseName, lblFaculty, lblDuration, lblCapacity;
        private TextBox txtCourseCode, txtCourseName, txtFaculty;
        private NumericUpDown numDuration, numCapacity;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCourses = new DataGridView();
            lblCourseCode = new Label();
            lblCourseName = new Label();
            lblFaculty = new Label();
            lblDuration = new Label();
            lblCapacity = new Label();
            txtCourseCode = new TextBox();
            txtCourseName = new TextBox();
            txtFaculty = new TextBox();
            numDuration = new NumericUpDown();
            numCapacity = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            SuspendLayout();

            // dgvCourses
            dgvCourses.Location = new System.Drawing.Point(16, 16);
            dgvCourses.Size = new System.Drawing.Size(600, 260);
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.ReadOnly = true;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.MultiSelect = false;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            int formTop = 292;
            int rowHeight = 30;

            lblCourseCode.Text = "Course Code:";
            lblCourseCode.Location = new System.Drawing.Point(16, formTop);
            lblCourseCode.AutoSize = true;
            txtCourseCode.Location = new System.Drawing.Point(140, formTop - 3);
            txtCourseCode.Size = new System.Drawing.Size(120, 23);
            txtCourseCode.CharacterCasing = CharacterCasing.Upper;
            txtCourseCode.MaxLength = 10;

            lblCourseName.Text = "Course Name:";
            lblCourseName.Location = new System.Drawing.Point(280, formTop);
            lblCourseName.AutoSize = true;
            txtCourseName.Location = new System.Drawing.Point(400, formTop - 3);
            txtCourseName.Size = new System.Drawing.Size(200, 23);

            lblFaculty.Text = "Faculty:";
            lblFaculty.Location = new System.Drawing.Point(16, formTop + rowHeight);
            lblFaculty.AutoSize = true;
            txtFaculty.Location = new System.Drawing.Point(140, formTop + rowHeight - 3);
            txtFaculty.Size = new System.Drawing.Size(460, 23);

            lblDuration.Text = "Duration (years):";
            lblDuration.Location = new System.Drawing.Point(16, formTop + rowHeight * 2);
            lblDuration.AutoSize = true;
            numDuration.Location = new System.Drawing.Point(140, formTop + rowHeight * 2 - 3);
            numDuration.Size = new System.Drawing.Size(80, 23);
            numDuration.Minimum = 1;
            numDuration.Maximum = 8;
            numDuration.Value = 3;

            lblCapacity.Text = "Capacity:";
            lblCapacity.Location = new System.Drawing.Point(280, formTop + rowHeight * 2);
            lblCapacity.AutoSize = true;
            numCapacity.Location = new System.Drawing.Point(400, formTop + rowHeight * 2 - 3);
            numCapacity.Size = new System.Drawing.Size(80, 23);
            numCapacity.Minimum = 1;
            numCapacity.Maximum = 2000;
            numCapacity.Value = 50;

            int buttonTop = formTop + rowHeight * 3 + 10;
            btnAdd.Text = "Add";
            btnAdd.Location = new System.Drawing.Point(16, buttonTop);
            btnAdd.Size = new System.Drawing.Size(110, 34);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Update";
            btnUpdate.Location = new System.Drawing.Point(136, buttonTop);
            btnUpdate.Size = new System.Drawing.Size(110, 34);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Delete";
            btnDelete.Location = new System.Drawing.Point(256, buttonTop);
            btnDelete.Size = new System.Drawing.Size(110, 34);
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "Clear";
            btnClear.Location = new System.Drawing.Point(376, buttonTop);
            btnClear.Size = new System.Drawing.Size(110, 34);
            btnClear.Click += btnClear_Click;

            // CourseForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(632, buttonTop + 60);
            MinimumSize = new System.Drawing.Size(648, 500);
            Controls.Add(dgvCourses);
            Controls.Add(lblCourseCode);
            Controls.Add(txtCourseCode);
            Controls.Add(lblCourseName);
            Controls.Add(txtCourseName);
            Controls.Add(lblFaculty);
            Controls.Add(txtFaculty);
            Controls.Add(lblDuration);
            Controls.Add(numDuration);
            Controls.Add(lblCapacity);
            Controls.Add(numCapacity);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Manage Courses";
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
