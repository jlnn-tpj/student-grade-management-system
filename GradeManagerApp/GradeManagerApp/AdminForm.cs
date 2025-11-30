using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GradeManagerApp
{
    public partial class AdminForm : Form
    {
        private int _adminId;

        public AdminForm(int adminId, string fullName)
        {
            InitializeComponent();
            _adminId = adminId;
            this.Text = "Admin Control Panel - " + fullName;

            LoadUsers();
            LoadGrades();
            LoadTeachers();
        }

        private void LoadUsers()
        {
            string sql = "SELECT UserId, FullName, Username, Role FROM Users";
            dgvUsers.DataSource = DBHelper.GetDataTable(sql);
        }

        private void LoadGrades()
        {
            string sql = @"SELECT g.GradeId, u.FullName AS Student, 
                                  g.CourseId, g.GradeValue, g.Verified, g.UploadedOn
                           FROM Grades g
                           JOIN Students s ON g.StudentId = s.StudentId
                           JOIN Users u ON s.UserId = u.UserId";

            dgvGrades.DataSource = DBHelper.GetDataTable(sql);
        }
        private void LoadTeachers()
        {
            var dt = DBHelper.GetDataTable("SELECT UserId, FullName FROM Users WHERE Role='Teacher'");
            cboAssignTeacher.DataSource = dt;
            cboAssignTeacher.DisplayMember = "FullName";
            cboAssignTeacher.ValueMember = "UserId";
        }
        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            string name = txtCourseName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Course name cannot be empty");
                return;
            }

            if (cboAssignTeacher.SelectedValue == null || cboAssignTeacher.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Select a teacher to assign the course.");
                return;
            }

            int teacherId = Convert.ToInt32(cboAssignTeacher.SelectedValue);

            try
            {
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO Courses (CourseName, TeacherId) VALUES (@n, @t)",
                    new SqlParameter("@n", name),
                    new SqlParameter("@t", teacherId));

                // UI indicator for admin
                MessageBox.Show("Course added successfully. It will appear in the teacher's portal.");

                // clear input and refresh admin lists
                txtCourseName.Text = string.Empty;
                LoadTeachers();
                LoadGrades();

                // If a TeacherForm is open, notify it to refresh courses/grades
                foreach (Form open in Application.OpenForms)
                {
                    if (open is TeacherForm tf)
                    {
                        try
                        {
                            tf.RefreshCourses();
                        }
                        catch
                        {
                            // ignore – best-effort refresh of open teacher forms
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding course: " + ex.Message);
            }
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (dgvGrades.CurrentRow == null)
            {
                MessageBox.Show("Select a grade first.");
                return;
            }

            int gradeId = Convert.ToInt32(dgvGrades.CurrentRow.Cells["GradeId"].Value);

            DBHelper.ExecuteNonQuery("UPDATE Grades SET Verified = 1 WHERE GradeId = @gid",
                new SqlParameter("@gid", gradeId));

            MessageBox.Show("Grade verified!");
            LoadGrades();
        }

        private void btnUnverify_Click(object sender, EventArgs e)
        {
            if (dgvGrades.CurrentRow == null)
            {
                MessageBox.Show("Select a grade first.");
                return;
            }

            int gradeId = Convert.ToInt32(dgvGrades.CurrentRow.Cells["GradeId"].Value);

            DBHelper.ExecuteNonQuery("UPDATE Grades SET Verified = 0 WHERE GradeId = @gid",
                new SqlParameter("@gid", gradeId));

            MessageBox.Show("Grade marked as unverified.");
            LoadGrades();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // returns to previous form
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new LoginForm().Show();
        }

    }
}

