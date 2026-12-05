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
            {
                if (TextBox_UserName.Text == "" || TextBox_Password.Text == "")
                {
                    MessageBox.Show("Please enter your username and password");
                    return;
                }

                try
                {
                    UserClass user = new UserClass();

                    bool loggedIn = user.LoginUser(
                        TextBox_UserName.Text.Trim(),
                        TextBox_Password.Text
                    );

                    if (loggedIn)
                    {
                        MessageBox.Show("Login Successful!");

                        // Open your Dashboard
                        MainForm dashboard = new MainForm();
                        dashboard.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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

        private void Sign_Up_Link_Click(object sender, EventArgs e)
        {
            SignUpForm signup = new SignUpForm();
            this.Hide();
            signup.Show();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
