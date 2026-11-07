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
        public DataTable GetStudentList()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM StudentTbl", Con);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt= new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
