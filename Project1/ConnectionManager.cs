using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;



namespace Project1
{
      public class ConnectionManager
    {
        public static SqlConnection newCon;
        public static string conStr = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;


        public static SqlConnection GetConnection()
        { 
            newCon = new SqlConnection(conStr);
            return newCon;
        
        }
       

    }
}
