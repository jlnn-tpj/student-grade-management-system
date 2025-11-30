using System.Drawing;

namespace GradeManagerApp
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUsers;
        private System.Windows.Forms.Label lblGrades;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridView dgvGrades;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.Button btnUnverify;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TextBox txtCourseName;
        private System.Windows.Forms.ComboBox cboAssignTeacher;
        private System.Windows.Forms.Button btnAddCourse;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblUsers = new System.Windows.Forms.Label();
            this.lblGrades = new System.Windows.Forms.Label();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.dgvGrades = new System.Windows.Forms.DataGridView();
            this.btnVerify = new System.Windows.Forms.Button();
            this.btnUnverify = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.txtCourseName = new System.Windows.Forms.TextBox();
            this.cboAssignTeacher = new System.Windows.Forms.ComboBox();
            this.btnAddCourse = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUsers
            // 
            this.lblUsers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers.Location = new System.Drawing.Point(20, 10);
            this.lblUsers.Name = "lblUsers";
            this.lblUsers.Size = new System.Drawing.Size(120, 25);
            this.lblUsers.TabIndex = 0;
            this.lblUsers.Text = "All Users";
            // 
            // lblGrades
            // 
            this.lblGrades.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrades.Location = new System.Drawing.Point(20, 235);
            this.lblGrades.Name = "lblGrades";
            this.lblGrades.Size = new System.Drawing.Size(150, 25);
            this.lblGrades.TabIndex = 2;
            this.lblGrades.Text = "All Uploaded Grades";
            // 
            // dgvUsers
            // 
            this.dgvUsers.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvUsers.Location = new System.Drawing.Point(20, 40);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(450, 180);
            this.dgvUsers.TabIndex = 1;
            // 
            // dgvGrades
            // 
            this.dgvGrades.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvGrades.Location = new System.Drawing.Point(20, 265);
            this.dgvGrades.Name = "dgvGrades";
            this.dgvGrades.ReadOnly = true;
            this.dgvGrades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrades.Size = new System.Drawing.Size(650, 220);
            this.dgvGrades.TabIndex = 3;
            // 
            // btnVerify
            // 
            this.btnVerify.Location = new System.Drawing.Point(690, 265);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(120, 35);
            this.btnVerify.TabIndex = 4;
            this.btnVerify.Text = "Verify Grade";
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            // 
            // btnUnverify
            // 
            this.btnUnverify.Location = new System.Drawing.Point(690, 305);
            this.btnUnverify.Name = "btnUnverify";
            this.btnUnverify.Size = new System.Drawing.Size(120, 35);
            this.btnUnverify.TabIndex = 5;
            this.btnUnverify.Text = "Unverify Grade";
            this.btnUnverify.Click += new System.EventHandler(this.btnUnverify_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(654, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 25);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(735, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 25);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // txtCourseName
            // 
            this.txtCourseName.Location = new System.Drawing.Point(409, 507);
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new System.Drawing.Size(180, 20);
            this.txtCourseName.TabIndex = 8;
            // 
            // cboAssignTeacher
            // 
            this.cboAssignTeacher.Location = new System.Drawing.Point(253, 506);
            this.cboAssignTeacher.Name = "cboAssignTeacher";
            this.cboAssignTeacher.Size = new System.Drawing.Size(150, 21);
            this.cboAssignTeacher.TabIndex = 9;
            // 
            // btnAddCourse
            // 
            this.btnAddCourse.Location = new System.Drawing.Point(595, 507);
            this.btnAddCourse.Name = "btnAddCourse";
            this.btnAddCourse.Size = new System.Drawing.Size(75, 23);
            this.btnAddCourse.TabIndex = 10;
            this.btnAddCourse.Text = "Add Course";
            this.btnAddCourse.Click += new System.EventHandler(this.btnAddCourse_Click);
            // 
            // AdminForm
            // 
            this.ClientSize = new System.Drawing.Size(830, 548);
            this.Controls.Add(this.lblUsers);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.lblGrades);
            this.Controls.Add(this.dgvGrades);
            this.Controls.Add(this.btnVerify);
            this.Controls.Add(this.btnUnverify);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.txtCourseName);
            this.Controls.Add(this.cboAssignTeacher);
            this.Controls.Add(this.btnAddCourse);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Panel";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
