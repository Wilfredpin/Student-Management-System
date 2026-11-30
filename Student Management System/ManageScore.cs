using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class ManageScore : Form
    {
        CourseClass course = new CourseClass();
        ScoreClass score = new ScoreClass();
        public ManageScore()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");


        private void ManageScore_Load(object sender, EventArgs e)
        {
            // populate the combobox with courses name
            ComboBox_SelectCourse.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl"));
            ComboBox_SelectCourse.DisplayMember = "CourseName";
            ComboBox_SelectCourse.ValueMember = "CourseName";

            // to show score data on datagridview
            ShowScore();
        }

        public void ShowScore()
        {
            DataGridView_Course.DataSource = score.GetList(new SqlCommand("SELECT ScoreTbl.StudentId, StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName, ScoreTbl.Score, ScoreTbl.Description FROM StudentTbl INNER JOIN scoreTbl ON ScoreTbl.StudentId=StudentTbl.Id"));

        }

        private void Clear()
        {
            TextBox_StudentId.Text = "";
            TextBox_Score.Text = "";
            TextBox_Description.Text = "";
            ComboBox_SelectCourse.SelectedIndex = -1;
        }


        private void button_Update_Click(object sender, EventArgs e)
        {
            if (TextBox_StudentId.Text == "" ||
                TextBox_Score.Text == "" ||
                TextBox_Description.Text == "" ||
                ComboBox_SelectCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Score Not edit, Missing Information");
                return;
            }

            int StdId = Convert.ToInt32(TextBox_StudentId.Text);

            string cName = ((DataRowView)ComboBox_SelectCourse.SelectedItem)["CourseName"].ToString();

            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ScoreTbl(StudentId, CourseName, Score, Description) VALUES(@SID, @CoN, @SC, @DESC)", Con);

                cmd.Parameters.AddWithValue("@SID", TextBox_StudentId.Text);
                cmd.Parameters.AddWithValue("@SC", Convert.ToInt32(TextBox_Score.Text));
                cmd.Parameters.AddWithValue("@DESC", TextBox_Description.Text);
                cmd.Parameters.AddWithValue("@CoN",
                   ((DataRowView)ComboBox_SelectCourse.SelectedItem)["CourseName"].ToString());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Score Edit Completed!!!");

                Con.Close();
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (Con.State == System.Data.ConnectionState.Open)
                {
                    Con.Close();
                }
            }
        }
    }
}
