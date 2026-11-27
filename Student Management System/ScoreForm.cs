using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Student_Management_System
{
    public partial class ScoreForm : Form
    {
        CourseClass course = new CourseClass();
        StudentClass student = new StudentClass();
        ScoreClass score = new ScoreClass();
        public ScoreForm()
        {
            InitializeComponent();
        }

        //create a function to show data on datagridview score
        private void ShowScore()
        {
            DataGridView_Student.DataSource = score.GetList(new SqlCommand("SELECT ScoreTbl.StudentId, StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName, ScoreTbl.Score, ScoreTbl.Description FROM StudentTbl INNER JOIN scoreTbl ON ScoreTbl.StudentId=StudentTbl.Id"));
        }

        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");


        private void ScoreForm_Load(object sender, EventArgs e)
        {
            // populate the combobox with courses name
            ComboBox_SelectCourse.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl"));
            ComboBox_SelectCourse.DisplayMember = "CourseName";
            ComboBox_SelectCourse.ValueMember = "";
            

            // To Display the student list on Datagridview
            DataGridView_Student.DataSource = student.GetList(new SqlCommand("SELECT Id, StudentFirstName, StudentLastName FROM StudentTbl"));
        }

        private void ShowTable()
        {

        }

        private void Clear()
        {
            TextBox_StudentId.Text = "";
            TextBox_Score.Text = "";
            TextBox_Description.Text = "";
            ComboBox_SelectCourse.SelectedIndex = -1;
        }


        private void button_Add_Click(object sender, EventArgs e)
        {
            if (TextBox_StudentId.Text == "" ||
                TextBox_Score.Text == "" ||
                TextBox_Description.Text == "" ||
                ComboBox_SelectCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
                return;
            }

            int StdId = Convert.ToInt32(TextBox_StudentId.Text);

            string cName = ((DataRowView)ComboBox_SelectCourse.SelectedItem)["CourseName"].ToString();



            if (score.CheckScore(StdId, cName))
            {
                MessageBox.Show("The score for this subject already exists",
                    "Add Score", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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

                MessageBox.Show("Score Added!!!");

                Con.Close();

                ShowTable();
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


        private void button_Clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void DataGridView_Student_Click(object sender, EventArgs e)
        {
            TextBox_StudentId.Text = DataGridView_Student.CurrentRow.Cells[0].Value.ToString();
        }

        private void button_sStudent_Click(object sender, EventArgs e)
        {
            DataGridView_Student.DataSource = student.GetList(new SqlCommand("SELECT Id, StudentFirstName, StudentLastName FROM StudentTbl"));
        }

        private void button_sScore_Click(object sender, EventArgs e)
        {
            ShowScore();
        }
    }
}
