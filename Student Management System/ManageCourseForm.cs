using Microsoft.Data.SqlClient;

namespace Student_Management_System
{
    public partial class ManageCourseForm : Form
    {
        CourseClass course = new CourseClass();
        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        public ManageCourseForm()
        {
            InitializeComponent();
        }

        private void ManageCourseForm_Load(object sender, EventArgs e)
        {
            ShowTable();
        }

        //show data of the course
        private void ShowTable()
        {
            //to show course list on datagridview
            DataGridView_Course.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl"));
        }

        private void DataGridView_Course_Click(object sender, EventArgs e)
        {
            TextBox_Id.Text = DataGridView_Course.CurrentRow.Cells[0].Value.ToString();
            TextBox_SubjectName.Text = DataGridView_Course.CurrentRow.Cells[1].Value.ToString();
            TextBox_Hour.Text = DataGridView_Course.CurrentRow.Cells[2].Value.ToString();
            TextBox_Description.Text = DataGridView_Course.CurrentRow.Cells[3].Value.ToString();
        }

        

        private void Button_Clear_Click(object sender, EventArgs e)
        {
            TextBox_SubjectName.Text = "";
            TextBox_Id.Text = "";
            TextBox_Hour.Text = "";
            TextBox_Description.Text = "";
        }

        private void button_Update_Click(object sender, EventArgs e)
        {
            if (TextBox_SubjectName.Text == "" || TextBox_Id.Text.Equals("") || TextBox_Hour.Text == "" || TextBox_Description.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE CourseTbl SET CourseName = @CN, CourseHour = @CH, Description = DESC WHERE CourseId = @CI", Con);

                    cmd.Parameters.AddWithValue("@CI", TextBox_Id.Text);
                    cmd.Parameters.AddWithValue("@CN", TextBox_SubjectName.Text);
                    cmd.Parameters.AddWithValue("@LN", TextBox_Hour.Text);
                    cmd.Parameters.AddWithValue("@BD", TextBox_Description.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Subject Updated Successfully!!!");
                    ShowTable();
                    Con.Close();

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

        private void DataGridView_Course_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (TextBox_Id.Text.Equals(""))
            {
                MessageBox.Show("Need Course Id", "Field Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM CourseTbl WHERE CourseId = @CI", Con);

                    cmd.Parameters.AddWithValue("@CI", TextBox_Id.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Subject Deleted Successfully!!!");
                    ShowTable();
                    Con.Close();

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

        private void DataGridView_Course_Click_1(object sender, EventArgs e)
        {
            TextBox_Id.Text = DataGridView_Course.CurrentRow.Cells[0].Value.ToString();
            TextBox_SubjectName.Text = DataGridView_Course.CurrentRow.Cells[1].Value.ToString();
            TextBox_Hour.Text = DataGridView_Course.CurrentRow.Cells[2].Value.ToString();
            TextBox_Description.Text = DataGridView_Course.CurrentRow.Cells[3].Value.ToString();
        }

        private void Button_Search_Click(object sender, EventArgs e)
        {
            //SELECT * FROM CourseTbl WHERE CONCAT (CourseName) LIKE "%python%"
            DataGridView_Course.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl WHERE CONCAT (CourseName) LIKE '%"+TextBox_Search.Text+"%'"));
            
        }
    }
}

