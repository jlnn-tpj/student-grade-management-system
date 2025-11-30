using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace GradeManagerApp
{
    public partial class StudentForm : Form
    {
        private int _studentId;
        private string _fullName;

        public StudentForm(int studentId, string fullName)
        {
            InitializeComponent();
            _studentId = studentId;
            _fullName = fullName;
            this.Text = $"Student Portal - {_fullName}";
            LoadMyGrades();
        }

        private void LoadMyGrades()
        {
            string sql = @"SELECT c.CourseName AS Course, g.GradeValue, g.Verified, g.UploadedOn
                           FROM Grades g
                           JOIN Courses c ON g.CourseId = c.CourseId
                           WHERE g.StudentId = @sid";

            dgvMyGrades.DataSource = DBHelper.GetDataTable(sql, new SqlParameter("@sid", _studentId));
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // export csv
            if (dgvMyGrades.Rows.Count == 0) { MessageBox.Show("No grades to export."); return; }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV|*.csv", FileName = "grades.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var sw = new StreamWriter(sfd.FileName))
                    {
                        // header
                        sw.WriteLine("Course,Grade,Verified,UploadedOn");
                        foreach (DataGridViewRow r in dgvMyGrades.Rows)
                        {
                            if (r.IsNewRow) continue;
                            sw.WriteLine($"{r.Cells["Course"].Value},{r.Cells["GradeValue"].Value},{r.Cells["Verified"].Value},{r.Cells["UploadedOn"].Value}");
                        }
                    }
                    MessageBox.Show("Exported to CSV.");
                }
            }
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
