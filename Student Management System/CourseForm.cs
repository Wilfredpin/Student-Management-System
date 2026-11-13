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
    public partial class CourseForm : Form
    {
        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        StudentClass student = new StudentClass();
        CourseClass course = new CourseClass();

        public CourseForm()
        {
            InitializeComponent();
        }

        private void Clear()
        {
            TextBox_SubjectName.Text = "";
            TextBox_Hour.Text = "";
            TextBox_Description.Text = "";
        }

        private void button_Add_Click(object sender, EventArgs e)
        {

            if (TextBox_SubjectName.Text == "" || TextBox_Hour.Text == "" || TextBox_Description.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into CourseTbl(CourseName, CourseHour, Description)values(@CN, @CH, @DESC)", Con);

                    cmd.Parameters.AddWithValue("@CN", TextBox_SubjectName.Text);
                    cmd.Parameters.AddWithValue("@CH", TextBox_Hour.Text);
                    cmd.Parameters.AddWithValue("@DESC", TextBox_Description.Text);


                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Course Registered!!!");
                    ShowTable();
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

        private void button_Clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            ShowTable();
        }

        private void ShowTable()
        {
            //to show course list on datagridview
            DataGridView_Course.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl"));
        }
    }
}
