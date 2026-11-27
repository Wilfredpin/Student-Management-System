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

        // create a method to check already course score 
        public bool CheckScore(int StdId, string cName)
        {
            DataTable dt = GetList(new SqlCommand("SELECT * FROM ScoreTbl WHERE StudentId = "+ StdId +" AND CourseName = '" +cName + "'"));
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
