using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void Close_Application_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SignUp_Button_Click(object sender, EventArgs e)
        {

            if (TextBox_UserName.Text.Trim() == "" || TextBox_Password.Text == "" || TextBox_ConfirmPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields");
                return;
            }

            if (TextBox_Password.Text != TextBox_ConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            try
            {
                UserClass user = new UserClass();

                bool registered = user.RegisterUser(
                    TextBox_UserName.Text.Trim(),
                    TextBox_Password.Text
                );


                if (registered)
                {
                    MessageBox.Show("Account Created Successfully! Click on the Login Button To Login");


                    TextBox_UserName.Clear();
                    TextBox_Password.Clear();
                    TextBox_ConfirmPassword.Clear();
                }
                else
                {
                    MessageBox.Show("Username already exists. Please choose another username.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Sign_Up_Link_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            this.Hide();
            login.Show();
        }
    }
}
