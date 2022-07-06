using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace TenmoServer.DAO
{
    public class AccountDAO 
    {
        private readonly string connStr;

        public AccountDAO(string connStr)
        {
            this.connStr = connStr;
        }

        
        public decimal GetBalance(string username)
        {
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("SELECT a.balance FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username");

                command.Parameters.AddWithValue("@username", username);

                decimal result = Convert.ToDecimal(command.ExecuteScalar());

                return result;
            }

        }


    }
}
