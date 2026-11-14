using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Student_Management_System
{
    public partial class ScoreForm : Form
    {
        CourseClass course = new CourseClass();
        StudentClass student = new StudentClass();
        public ScoreForm()
        {
            InitializeComponent();
        }

        private void ScoreForm_Load(object sender, EventArgs e)
        {
            // populate the combobox with courses name
            ComboBox_SelectCourse.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl"));
            ComboBox_SelectCourse.DisplayMember = "CourseName";
            ComboBox_SelectCourse.ValueMember = "";

            // To Display the student list on Datagridview
            DataGridView_Student.DataSource = student.GetList(new SqlCommand("SELECT Id, StudentFirstName, StudentLastName FROM StudentTbl"));
        }
    }
}
