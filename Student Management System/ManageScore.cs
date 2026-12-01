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
            // STEP 1: Validate input fields

            if (TextBox_StudentId.Text == "" ||
                TextBox_Score.Text == "" ||
                TextBox_Description.Text == "" ||
                ComboBox_SelectCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Score Not Edited, Missing Information");
                return;
            }

            // STEP 2: Get values from the form
            int StdId = Convert.ToInt32(TextBox_StudentId.Text);

            string cName = ((DataRowView)ComboBox_SelectCourse.SelectedItem)["CourseName"].ToString();

            int newScore = Convert.ToInt32(TextBox_Score.Text);

            string desc = TextBox_Description.Text;

            // STEP 3: Call UpdateScore method
            bool updated = score.UpdateScore(StdId, cName, newScore, desc);

            // STEP 4: Display result
            if (updated)
            {
                MessageBox.Show("Score Edit Completed!!!");
                Clear();
            }
            else
            {
                MessageBox.Show("Score Update Failed or No Matching Record Found");
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(TextBox_StudentId.Text);
            if (TextBox_StudentId.Text == "" || ComboBox_SelectCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                string cName = ((DataRowView)ComboBox_SelectCourse.SelectedItem)["CourseName"].ToString();
                if (score.DeleteScore(id, cName))
                {
                    MessageBox.Show("Score Deleted Successfully");
                    ShowScore();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Score Deletion Failed or No Matching Record Found");
                }
            }
        }

        private void Button_Clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void DataGridView_Course_Click(object sender, EventArgs e)
        {
            if (DataGridView_Course.CurrentRow != null)
            {
                TextBox_StudentId.Text = DataGridView_Course.CurrentRow.Cells[0].Value.ToString();

                ComboBox_SelectCourse.Text = DataGridView_Course.CurrentRow.Cells[3].Value.ToString();

                TextBox_Score.Text = DataGridView_Course.CurrentRow.Cells[4].Value.ToString();

                TextBox_Description.Text = DataGridView_Course.CurrentRow.Cells[5].Value.ToString();
            }
        }

        private void Button_Search_Click(object sender, EventArgs e)
        {
            DataGridView_Course.DataSource = score.GetList(new SqlCommand("SELECT ScoreTbl.StudentId, StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName, ScoreTbl.Score, ScoreTbl.Description FROM StudentTbl INNER JOIN scoreTbl ON ScoreTbl.StudentId=StudentTbl.Id WHERE CONCAT(StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName) LIKE '%" + TextBox_Search.Text + "%'"));
        }
    }
}
