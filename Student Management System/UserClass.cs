using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Student_Management_System
{
    internal class UserClass
    {
        SqlConnection Con = new SqlConnection(
            "Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        // Method to register a new user
        public bool RegisterUser(string username, string password)
        {
            try
            {
                Con.Open();

                
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM UserTbl WHERE UserName = @UN", Con);

                checkCmd.Parameters.Add("@UN", SqlDbType.VarChar).Value = username;

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    return false;
                }

                // Hash the password before saving
                string Password = BCrypt.Net.BCrypt.HashPassword(password);

                
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO UserTbl(UserName, Password) VALUES(@UN, @PW)", Con);

                cmd.Parameters.Add("@UN", SqlDbType.VarChar).Value = username;
                cmd.Parameters.Add("@PW", SqlDbType.VarChar).Value = Password;

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (Con.State == ConnectionState.Open)
                {
                    Con.Close();
                }
            }
        }


        // Method to login a registered user
        public bool LoginUser(string username, string password)
        {
            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT [Password] FROM UserTbl WHERE UserName = @UN", Con);

                cmd.Parameters.Add("@UN", SqlDbType.VarChar).Value = username;

                object result = cmd.ExecuteScalar();

                // Check if username exists
                if (result == null)
                {
                    return false;
                }

                // Retrieve the stored hashed password
                string storedHash = result.ToString();

                // Compare normal password with stored hash
                return BCrypt.Net.BCrypt.Verify(password, storedHash);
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
