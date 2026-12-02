using DGVPrinterHelper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class PrintScoreForm : Form
    {
        ScoreClass score = new ScoreClass();
        DGVPrinter printer = new DGVPrinter();

        public PrintScoreForm()
        {
            InitializeComponent();
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            DataGridView_Score.DataSource = score.GetList(new SqlCommand("SELECT ScoreTbl.StudentId, StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName, ScoreTbl.Score, ScoreTbl.Description FROM StudentTbl INNER JOIN scoreTbl ON ScoreTbl.StudentId=StudentTbl.Id WHERE CONCAT(StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName) LIKE '%" + TextBox_Search.Text + "%'"));
        }

        private void Print_Button_Click(object sender, EventArgs e)
        {
            // We need DVGprinter helper for print pdf 
            printer.Title = "Wdemy Student Score List";
            printer.SubTitle = string.Format("Date: [0]", DateTime.Now.Date);
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "Designed By Wilfred";
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;
            printer.PrintDataGridView(DataGridView_Score);
        }

        private void PrintScoreForm_Load(object sender, EventArgs e)
        {
            ShowScore();
        }

        public void ShowScore()
        {
            DataGridView_Score.DataSource = score.GetList(new SqlCommand("SELECT ScoreTbl.StudentId, StudentTbl.StudentFirstName, StudentTbl.StudentLastName, ScoreTbl.CourseName, ScoreTbl.Score, ScoreTbl.Description FROM StudentTbl INNER JOIN scoreTbl ON ScoreTbl.StudentId=StudentTbl.Id"));
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Button_PrintCourse_Click(object sender, EventArgs e)
        {
            // We need DVGprinter helper for print pdf 
            printer.Title = "Wdemy Student Score List";
            printer.SubTitle = string.Format("Date: [0]", DateTime.Now.Date);
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "Designed By Wilfred";
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;
            printer.PrintDataGridView(DataGridView_Score);
        }
    }
}
