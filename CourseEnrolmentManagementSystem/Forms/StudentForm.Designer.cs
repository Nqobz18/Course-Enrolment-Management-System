using System.Windows.Forms;

namespace CourseEnrolmentManagementSystem.Forms
{
    partial class StudentForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvStudents;
        private Label lblStudentNumber, lblFirstName, lblLastName, lblEmail, lblPhone, lblDob;
        private TextBox txtStudentNumber, txtFirstName, txtLastName, txtEmail, txtPhone;
        private DateTimePicker dtpDob;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvStudents = new DataGridView();
            lblStudentNumber = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblDob = new Label();
            txtStudentNumber = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            dtpDob = new DateTimePicker();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();

            // dgvStudents
            dgvStudents.Location = new System.Drawing.Point(16, 16);
            dgvStudents.Size = new System.Drawing.Size(560, 260);
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // Labels + inputs (two-column form layout below the grid)
            int formTop = 292;
            int rowHeight = 30;

            lblStudentNumber.Text = "Student Number:";
            lblStudentNumber.Location = new System.Drawing.Point(16, formTop);
            lblStudentNumber.AutoSize = true;
            txtStudentNumber.Location = new System.Drawing.Point(140, formTop - 3);
            txtStudentNumber.Size = new System.Drawing.Size(160, 23);

            lblFirstName.Text = "First Name:";
            lblFirstName.Location = new System.Drawing.Point(320, formTop);
            lblFirstName.AutoSize = true;
            txtFirstName.Location = new System.Drawing.Point(420, formTop - 3);
            txtFirstName.Size = new System.Drawing.Size(156, 23);

            lblLastName.Text = "Last Name:";
            lblLastName.Location = new System.Drawing.Point(16, formTop + rowHeight);
            lblLastName.AutoSize = true;
            txtLastName.Location = new System.Drawing.Point(140, formTop + rowHeight - 3);
            txtLastName.Size = new System.Drawing.Size(160, 23);

            lblEmail.Text = "Email:";
            lblEmail.Location = new System.Drawing.Point(320, formTop + rowHeight);
            lblEmail.AutoSize = true;
            txtEmail.Location = new System.Drawing.Point(420, formTop + rowHeight - 3);
            txtEmail.Size = new System.Drawing.Size(156, 23);

            lblPhone.Text = "Phone:";
            lblPhone.Location = new System.Drawing.Point(16, formTop + rowHeight * 2);
            lblPhone.AutoSize = true;
            txtPhone.Location = new System.Drawing.Point(140, formTop + rowHeight * 2 - 3);
            txtPhone.Size = new System.Drawing.Size(160, 23);

            lblDob.Text = "Date of Birth:";
            lblDob.Location = new System.Drawing.Point(320, formTop + rowHeight * 2);
            lblDob.AutoSize = true;
            dtpDob.Location = new System.Drawing.Point(420, formTop + rowHeight * 2 - 3);
            dtpDob.Size = new System.Drawing.Size(156, 23);
            dtpDob.Format = DateTimePickerFormat.Short;

            // Buttons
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

            // StudentForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(592, buttonTop + 60);
            MinimumSize = new System.Drawing.Size(608, 500);
            Controls.Add(dgvStudents);
            Controls.Add(lblStudentNumber);
            Controls.Add(txtStudentNumber);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(txtLastName);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblDob);
            Controls.Add(dtpDob);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Manage Students";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
