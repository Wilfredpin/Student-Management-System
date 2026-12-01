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

        // create a method to update score

        // Method to update a student's score
        public bool UpdateScore(int StdId, string cName, int newScore, string desc)
        {
            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE ScoreTbl SET Score = @SC, Description = @DESC WHERE StudentId = @SID AND CourseName = @CoN", Con);

                cmd.Parameters.Add("@SID", SqlDbType.Int).Value = StdId;
                cmd.Parameters.Add("@CoN", SqlDbType.VarChar).Value = cName;
                cmd.Parameters.Add("@SC", SqlDbType.Int).Value = newScore;
                cmd.Parameters.Add("@DESC", SqlDbType.VarChar).Value = desc;

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                if (Con.State == System.Data.ConnectionState.Open)
                {
                    Con.Close();
                }
            }
        }


        // Create a method to delete score data
        public bool DeleteScore(int StdId, string cName)
        {
            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ScoreTbl WHERE StudentId = @SID AND CourseName = @CoN", Con);

                cmd.Parameters.Add("@SID", SqlDbType.Int).Value = StdId;
                cmd.Parameters.Add("@CoN", SqlDbType.VarChar).Value = cName;

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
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
