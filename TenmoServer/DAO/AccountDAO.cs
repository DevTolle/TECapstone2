using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using TenmoServer.Models;

namespace TenmoServer.DAO
{
    public class AccountDAO : IAccountDAO
    {
        private readonly string connectionString = "Server=.\\SQLEXPRESS;Database=tenmo;Trusted_Connection=True;";

        public AccountDAO(string connectionString)
        {
            this.connectionString = connectionString;
        }

        
        public Account GetBalance(string username)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("SELECT a.balance FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username", connection);

                command.Parameters.AddWithValue("@username", username);

                Account result = (Account)command.ExecuteScalar();
                 
                return result;
            }

        }


    }
}
