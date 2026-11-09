using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class ManageStudentForm : Form
    {
        public ManageStudentForm()
        {
            InitializeComponent();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            TextBox_FirstName.Text = "";
            TextBox_LastName.Text = "";
            TextBox_Address.Text = "";
            TextBox_Phone.Text = "";
            radioButton_Male.Checked = false;
            radioButton_Female.Checked = false;
            PictureBox_Photo.Image = null;
        }

        private void button_Update_Click(object sender, EventArgs e)
        {

        }

        private void button_Delete_Click(object sender, EventArgs e)
        {

        }
    }
}
