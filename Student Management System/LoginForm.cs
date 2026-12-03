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
    public partial class LoginForm : Form
    {
        StudentClass student = new StudentClass();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Login_Button_Click(object sender, EventArgs e)
        {
            string Uname = TextBox_UserName.Text;
            string Password = TextBox_Password.Text;
            DataTable table = (student.GetList(new SqlCommand("SELECT * FROM UserTbl WHERE Username = '" + Uname + "' AND Password = '" + Password + "'")));
            if(table.Rows.Count>0)
            {
                this.Hide();
            }
            
        }

        private void Close_Application_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Close_Application_MouseEnter(object sender, EventArgs e)
        {
            Close_Application.ForeColor = Color.Red;
        }

        private void Close_Application_MouseLeave(object sender, EventArgs e)
        {
            Close_Application.ForeColor = Color.Transparent;
        }
    }
}
