using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Management;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DVGPrinterHelper;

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
            //DataGridView_Student.Height = 80;
            DataGridView_Student.DataSource = student.GetList(cmd);
            // column 7 is the image column index
            imageColumn = (DataGridViewImageColumn)DataGridView_Student.Columns[7];
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            //Check the radio button
            string selectQuery;
            if (radioButton_All.Checked)
            {
                selectQuery = "SELECT * FROM StudentTbl";
            }
            else if (radioButton_Male.Checked)
            {
                selectQuery = "SELECT * FROM StudentTbl WHERE Gender ='Male'";
            }
            else
            {
                selectQuery = "SELECT * FROM StudentTbl WHERE Gender ='Female'";
            }
            ShowData(new SqlCommand(selectQuery));
        }

        private void Button_Print_Click(object sender, EventArgs e)
        {
            // We need DVGprinter helper for print pdf 
        }
    }
}
