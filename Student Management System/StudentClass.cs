using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Student_Management_System
{
    internal class StudentClass
    {
        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        public DataTable GetStudentList(SqlCommand cmd)
        {
            Con.Open();
            cmd.Connection = Con;

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt= new DataTable();
            sda.Fill(dt);

            Con.Close();
            return dt;
        }

        // Create a function to execute the count query(total, male, female)
        public string ExeCount (string query)
        {
            SqlCommand cmd = new SqlCommand(query, Con);
            Con.Open();
            string count = cmd.ExecuteScalar().ToString();
            Con.Close();
            return count;
        }

        // to get the total student
        public string TotalStudent()
        {
            return ExeCount("SELECT COUNT (*) FROM StudentTbl");
        }

        // to get the male total 
        public string MaleStudent()
        {
            return ExeCount("SELECT COUNT (*) FROM StudentTbl WHERE Gender = 'Male'");
        }

        // to get the female total 
        public string FemaleStudent()
        {
            return ExeCount("SELECT COUNT (*) FROM StudentTbl WHERE Gender = 'Female'");
        }

        //create a function search for student (first name, last name, address)
        public DataTable SearchStudent(string searchdata)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM StudentTbl WHERE CONCAT(StudentFirstName, StudentLastName, Address) LIKE '%"+ searchdata+"%'", Con);
            SqlDataAdapter sda = new SqlDataAdapter (cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        // create a method for any command in StudentTbl
        public DataTable GetList(SqlCommand cmd)
        {
            Con.Open();
            cmd.Connection = Con;

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            Con.Close();

            return dt;
        }


        // Create a method to delete a course
        public bool DeleteCourse(int id)
        {
            SqlCommand cmd = new SqlCommand(
                "DELETE FROM CourseTbl WHERE CourseId = @CI", Con);

            cmd.Parameters.Add("@CI", SqlDbType.Int).Value = id;

            Con.Open();

            if (cmd.ExecuteNonQuery() == 1)
            {
                Con.Close();
                return true;
            }
            else
            {
                Con.Close();
                return false;
            }
        }

    }
}
