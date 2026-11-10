using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Student_Management_System
{
    public partial class ManageStudentForm : Form
    {
        StudentClass student = new StudentClass();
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
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Photo(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif";

            if (opf.ShowDialog() == DialogResult.OK)
            {
                PictureBox_Photo.Image = Image.FromFile(opf.FileName);
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {

        }

        public void ShowTable()
        {
            DataGridView_Student.DataSource = student.GetStudentList();
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
            imageColumn = (DataGridViewImageColumn)DataGridView_Student.Columns[7];
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }

        private void ManageStudentForm_Load(object sender, EventArgs e)
        {
            ShowTable();
        }
        // Display student data from student to textbox
        private void DataGridView_Student_Click(object sender, EventArgs e)
        {
            TextBox_Id.Text = DataGridView_Student.CurrentRow.Cells[0].Value.ToString();
            TextBox_FirstName.Text = DataGridView_Student.CurrentRow.Cells[1].Value.ToString();
            TextBox_LastName.Text = DataGridView_Student.CurrentRow.Cells[2].Value.ToString();

            BirthDate.Value = (DateTime)DataGridView_Student.CurrentRow.Cells[3].Value;
            if (DataGridView_Student.CurrentRow.Cells[4].Value.ToString() == "Male")
            {
                radioButton_Male.Checked = true;
            }

            TextBox_Phone.Text = DataGridView_Student.CurrentRow.Cells[5].Value.ToString();
            TextBox_Address.Text = DataGridView_Student.CurrentRow.Cells[6].Value.ToString();
            byte[] img = (byte[])DataGridView_Student.CurrentRow.Cells[7].Value;
            MemoryStream ms = new MemoryStream(img);
            PictureBox_Photo.Image = Image.FromStream(ms);
        }

        private void Button_Search_Click(object sender, EventArgs e)
        {

        }
    }
}
