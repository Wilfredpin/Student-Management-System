using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class ManageStudentForm : Form
    {
        StudentClass student = new StudentClass();
        public ManageStudentForm()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        public void ShowTable()
        {
            DataGridView_Student.DataSource = student.GetStudentList(new SqlCommand("SELECT * FROM StudentTbl"));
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
            if (DataGridView_Student.CurrentRow.Cells[5].Value.ToString() == "Male")
            {
                radioButton_Male.Checked = true;
            }

            TextBox_Phone.Text = DataGridView_Student.CurrentRow.Cells[4].Value.ToString();
            TextBox_Address.Text = DataGridView_Student.CurrentRow.Cells[6].Value.ToString();
            byte[] img = (byte[])DataGridView_Student.CurrentRow.Cells[7].Value;
            MemoryStream ms = new MemoryStream(img);
            PictureBox_Photo.Image = Image.FromStream(ms);
        }

        private void Button_Search_Click(object sender, EventArgs e)
        {
            DataGridView_Student.DataSource = student.SearchStudent(TextBox_Search.Text);
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
            imageColumn = (DataGridViewImageColumn)DataGridView_Student.Columns[7];
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }

        private void Clear_Click_1(object sender, EventArgs e)
        {
            TextBox_FirstName.Text = "";
            TextBox_LastName.Text = "";
            TextBox_Address.Text = "";
            TextBox_Phone.Text = "";
            radioButton_Male.Checked = false;
            radioButton_Female.Checked = false;
            PictureBox_Photo.Image = null;
            TextBox_Id.Text = "";
        }

        private void button_Update_Click_1(object sender, EventArgs e)
        {
            if (!radioButton_Male.Checked && !radioButton_Female.Checked)
            {
                MessageBox.Show("Please select a gender");
                return;
            }

            if (TextBox_FirstName.Text == "" || TextBox_LastName.Text == "" || TextBox_Address.Text == "" || TextBox_Phone.Text == "" || PictureBox_Photo.Image == null || TextBox_Id.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE StudentTbl SET StudentFirstName = @FN, StudentLastName = @LN, BirthDate = @BD, Phone = @PH, Gender = @GN, Address = @ADR, Photo = @PHT WHERE Id = @ID", Con);
                    byte[] photoBytes;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        PictureBox_Photo.Image.Save(ms, PictureBox_Photo.Image.RawFormat);
                        photoBytes = ms.ToArray();
                    }
                    cmd.Parameters.AddWithValue("@ID", TextBox_Id.Text);
                    cmd.Parameters.AddWithValue("@FN", TextBox_FirstName.Text);
                    cmd.Parameters.AddWithValue("@LN", TextBox_LastName.Text);
                    cmd.Parameters.AddWithValue("@BD", BirthDate.Value.Date);
                    cmd.Parameters.AddWithValue("@PH", TextBox_Phone.Text);
                    cmd.Parameters.AddWithValue("@GN", radioButton_Male.Checked ? "Male" : "Female");
                    cmd.Parameters.AddWithValue("@ADR", TextBox_Address.Text);
                    cmd.Parameters.Add("@PHT", SqlDbType.VarBinary, -1).Value = photoBytes;

                    int born_year = BirthDate.Value.Year;
                    int this_year = DateTime.Now.Year;

                    int studentAge = this_year - born_year;

                    if (studentAge < 10 || studentAge > 100)
                    {
                        MessageBox.Show("The student age must be between 10 and 100",
                            "Invalid Birthdate",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student Info Updated!!!");
                    ShowTable();
                    Con.Close();



                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (Con.State == System.Data.ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }

        private void button_Delete_Click_1(object sender, EventArgs e)
        {
            if (TextBox_Id.Text.Equals(""))
            {
                MessageBox.Show("Need Student Id", "Field Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM StudentTbl WHERE Id = @ID", Con);

                    cmd.Parameters.AddWithValue("@ID", TextBox_Id.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Subject Deleted Successfully!!!");
                    ShowTable();
                    Con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (Con.State == System.Data.ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }
    }
}
