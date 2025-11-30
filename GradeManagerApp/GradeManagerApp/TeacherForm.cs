using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GradeManagerApp
{
    public partial class TeacherForm : Form
    {
        private int _userId;
        private bool _isAdmin;

        public TeacherForm(int userId, string fullname, bool isAdmin = false)
        {
            InitializeComponent();
            _userId = userId;
            _isAdmin = isAdmin;
            this.Text = $"Teacher Portal - {fullname}" + (isAdmin ? " (Admin)" : "");
            LoadStudents();
            LoadGrades();
            LoadCourses();
        }

        private void LoadStudents() // db load students 
        {
            string sql = "SELECT s.StudentId, u.FullName, s.StudentNumber FROM Students s JOIN Users u ON s.UserId = u.UserId";
            dgvStudents.DataSource = DBHelper.GetDataTable(sql);
        }

        private void LoadGrades() // db load grades
        {
            string sql =
       @"SELECT 
            g.GradeId, 
            u.FullName AS StudentName,
            c.CourseId,
            c.CourseName AS Course,
            g.GradeValue,
            g.Verified,
            g.UploadedOn,
            g.UploadedBy
         FROM Grades g
         JOIN Students s ON g.StudentId = s.StudentId
         JOIN Users u ON s.UserId = u.UserId
         JOIN Courses c ON g.CourseId = c.CourseId
         WHERE c.TeacherId = @tid";

            dgvGrades.DataSource = DBHelper.GetDataTable(sql,
                new SqlParameter("@tid", _userId));
        }
        private void LoadCourses()
        {
            string sql = "SELECT CourseId, CourseName FROM Courses WHERE TeacherId = @tid";
            var dt = DBHelper.GetDataTable(sql, new SqlParameter("@tid", _userId));

            cboCourse.DataSource = dt;
            cboCourse.DisplayMember = "CourseName";
            cboCourse.ValueMember = "CourseId";
        }


        private void btnUpload_Click(object sender, EventArgs e)
        {
            // Ensure a real student row is selected (not the new-row placeholder)
            if (dgvStudents.CurrentRow == null || dgvStudents.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            int studentId = Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentId"].Value);

            if (cboCourse.SelectedValue == null)
            {
                MessageBox.Show("Select a course.");
                return;
            }
            int courseId = Convert.ToInt32(cboCourse.SelectedValue);

            // Check if grade already exists
            var existing = DBHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Grades WHERE StudentId=@sid AND CourseId=@cid",
                new SqlParameter("@sid", studentId),
                new SqlParameter("@cid", courseId));

            if (Convert.ToInt32(existing) > 0)
            {
                MessageBox.Show("Grade already exists. You can only update the value.");
                return;
            }

            if (!decimal.TryParse(txtGrade.Text.Trim(), out decimal gradeVal))
            {
                MessageBox.Show("Invalid grade value");
                return;
            }

            DBHelper.ExecuteNonQuery(
                "INSERT INTO Grades (StudentId, CourseId, GradeValue, UploadedBy, Verified, UploadedOn) VALUES (@sid, @cid, @val, @uid, 0, @up)",
                new SqlParameter("@sid", studentId),
                new SqlParameter("@cid", courseId),
                new SqlParameter("@val", gradeVal),
                new SqlParameter("@uid", _userId),
                new SqlParameter("@up", DateTime.Now));

            MessageBox.Show("Grade uploaded and waiting for admin verification.");
            LoadGrades();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (!_isAdmin)
            {
                MessageBox.Show("Only admins can verify here. Teachers: ask admin to verify, or implement a verification workflow.");
                return;
            }
            if (dgvGrades.CurrentRow == null) return;
            int gradeId = Convert.ToInt32(dgvGrades.CurrentRow.Cells["GradeId"].Value);
            try
            {
                DBHelper.ExecuteNonQuery("UPDATE Grades SET Verified=1 WHERE GradeId=@gid", new SqlParameter("@gid", gradeId));
                MessageBox.Show("Grade verified.");
                LoadGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verify error: " + ex.Message);
            }
        }

        private void dgvGrades_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGrades.CurrentRow == null)
            {
                ClearEntryFields();
                return;
            }

            var row = dgvGrades.CurrentRow;
            // Use CourseId to select in cboCourse (falls back to text if id missing)
            if (row.Cells["CourseId"].Value != DBNull.Value)
                cboCourse.SelectedValue = Convert.ToInt32(row.Cells["CourseId"].Value);
            else
                cboCourse.Text = Convert.ToString(row.Cells["Course"].Value ?? string.Empty);

            txtGrade.Text = Convert.ToString(row.Cells["GradeValue"].Value ?? string.Empty);
        }

        private void btnUpdateGrade_Click(object sender, EventArgs e)
        {
            if (dgvGrades.CurrentRow == null)
            {
                MessageBox.Show("Select a grade first.");
                return;
            }

            int gradeId = Convert.ToInt32(dgvGrades.CurrentRow.Cells["GradeId"].Value);

            if (!decimal.TryParse(txtGrade.Text.Trim(), out decimal newVal))
            {
                MessageBox.Show("Invalid grade value.");
                return;
            }

            DBHelper.ExecuteNonQuery(
                "UPDATE Grades SET GradeValue = @val WHERE GradeId = @gid",
                new SqlParameter("@val", newVal),
                new SqlParameter("@gid", gradeId));

            MessageBox.Show("Grade updated.");
            LoadGrades();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGrades.CurrentRow == null) { MessageBox.Show("Select a grade to delete."); return; }
            var row = dgvGrades.CurrentRow;
            int gradeId = Convert.ToInt32(row.Cells["GradeId"].Value);
            int uploadedBy = row.Cells["UploadedBy"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["UploadedBy"].Value) : -1;
            bool verified = row.Cells["Verified"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["Verified"].Value);

            // permission: admin can delete any; teacher can delete only their own unverified uploads
            if (!_isAdmin)
            {
                if (uploadedBy != _userId)
                {
                    MessageBox.Show("You can only delete grades you uploaded.");
                    return;
                }
                if (verified)
                {
                    MessageBox.Show("Cannot delete a verified grade.");
                    return;
                }
            }

            var confirm = MessageBox.Show("Delete selected grade?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                DBHelper.ExecuteNonQuery("DELETE FROM Grades WHERE GradeId=@gid", new SqlParameter("@gid", gradeId));
                MessageBox.Show("Grade deleted.");
                ClearEntryFields();
                LoadGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void ClearEntryFields()
        {
            cboCourse.Text = string.Empty;
            txtGrade.Text = string.Empty;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Close this form and return to the previous form
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Hide teacher form and show login form
            this.Hide();
            var login = new LoginForm();
            login.Show();
        }

        // Public helper so AdminForm can tell an open TeacherForm to refresh immediately.
        public void RefreshCourses()
        {
            // call the existing loaders to refresh UI with newest courses/grades
            try
            {
                LoadCourses();
                LoadGrades();
                // optional: silent refresh. If you prefer notifying the teacher, uncomment:
                // MessageBox.Show("New course(s) added. Course list refreshed.", "Courses updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                // ignore refresh errors (best-effort)
            }
        }
    }
}
