using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DGVPrinterHelper;

namespace Student_Management_System
{
    public partial class PrintCourse : Form
    {
        CourseClass course = new CourseClass();
        DGVPrinter printer = new DGVPrinter();
        public PrintCourse()
        {
            InitializeComponent();
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            //SELECT * FROM CourseTbl WHERE CONCAT (CourseName) LIKE "%python%"
            DataGridView_Course.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl WHERE CONCAT (CourseName) LIKE '%" + TextBox_Search.Text + "%'"));
        }

        private void Button_PrintCourse_Click(object sender, EventArgs e)
        {
            // We need DVGprinter helper for print pdf 
            printer.Title = "Wdemy Course List";
            printer.SubTitle = string.Format("Date: [0]", DateTime.Now.Date);
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "Designed By Wilfred";
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;
            printer.PrintDataGridView(DataGridView_Course);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PrintCourse_Load(object sender, EventArgs e)
        {
            DataGridView_Course.DataSource = course.GetCourse(new SqlCommand("SELECT * FROM CourseTbl"));
        }
    }
}
