using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing;

namespace Student_Management_System
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();

        }

        StudentClass student = new StudentClass();

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Clear()
        {
            TextBox_FirstName.Text = "";
            TextBox_LastName.Text = "";
            TextBox_Address.Text = "";
            TextBox_Phone.Text = "";
            radioButton_Male.Checked = false;
            radioButton_Female.Checked = false;
            PictureBox_Photo.Image = null;
        }

        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        private void button_Add_Click(object sender, EventArgs e)
        {

            if (!radioButton_Male.Checked && !radioButton_Female.Checked)
            {
                MessageBox.Show("Please select a gender");
                return;
            }

            if (TextBox_FirstName.Text == "" || TextBox_LastName.Text == "" || TextBox_Address.Text == "" || TextBox_Phone.Text == "" || PictureBox_Photo.Image == null)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into StudentTbl(StudentFirstName, StudentLastName, BirthDate, Phone, Gender, Address, Photo)values(@FN, @LN, @BD, @PH, @GN, @ADR, @PHT)", Con);
                    byte[] photoBytes;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        PictureBox_Photo.Image.Save(ms, PictureBox_Photo.Image.RawFormat);
                        photoBytes = ms.ToArray();
                    }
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
                    MessageBox.Show("Student Registered!!!");
                    showTable();
                    Con.Close();
                    Clear();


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

        private void button_Clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button_Upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Photo(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif";

            if (opf.ShowDialog() == DialogResult.OK)
            {
                PictureBox_Photo.Image = Image.FromFile(opf.FileName);
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {
            showTable();
        }

        public void showTable()
        {
            DataGridView_Student.DataSource = student.GetStudentList(new SqlCommand("SELECT * FROM StudentTbl"));
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
            imageColumn = (DataGridViewImageColumn)DataGridView_Student.Columns[7];
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }

        private void button_Clear_Click_1(object sender, EventArgs e)
        {
            Clear();
        }

    }
}
