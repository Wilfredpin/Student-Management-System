using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Student_Management_System
{
    internal class ScoreClass
    {
        DBconnect connect = new DBconnect();

        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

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
    }
}
