using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Management_System
{
    internal class ScoreClass
    {
        DBconnect connect = new DBconnect();

        SqlConnection Con = new SqlConnection("Data Source=.\\THELASTSQL;Initial Catalog=Student_Records;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

       
    }
}
