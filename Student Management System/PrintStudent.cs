using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Management;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DGVPrinterHelper;

namespace Student_Management_System
{
    public partial class PrintStudent : Form
    {
        StudentClass student = new StudentClass();
        DGVPrinter printer = new DGVPrinter();
        public PrintStudent()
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
            printer.Title = "Wdemy Students List";
            printer.SubTitle = string.Format("Date: [0]", DateTime.Now.Date);
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "Designed By Wilfred";
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;
            printer.PrintDataGridView(DataGridView_Student);
        }

    }
}
