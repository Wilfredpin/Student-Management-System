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
    public partial class Print : Form
    {
        StudentClass student = new StudentClass();
        public Print()
        {
            InitializeComponent();
        }

        private void Print_Load(object sender, EventArgs e)
        {
            ShowData(new SqlCommand("SELECT * FROM StudentTbl"));
        }

        // create a method to show the student list in datagridview
        public void ShowData(SqlCommand cmd)
        {
            DataGridView_Student.ReadOnly = true;
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
            DataGridView_Student.Height = 80;
            DataGridView_Student.DataSource = student.GetList(cmd);
            // column 7 is the image column index
            imageColumn = (DataGridViewImageColumn)DataGridView_Student.Columns[7];
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }
    }
}
