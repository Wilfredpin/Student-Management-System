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

            if (TextBox_FirstName.Text == "" || TextBox_LastName.Text == "" || TextBox_Address.Text == "" || TextBox_Phone.Text == "" ||PictureBox_Photo.Image == null )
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

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student Registered!!!");
                    Con.Close();
                    Clear();

                }
                catch(Exception ex)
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
