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

        public List<Account> GetAllAccounts()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                List<Account> results = new List<Account>();
                SqlCommand command = new SqlCommand("SELECT u.user_id, u.username, a.account_id, a.balance FROM accounts a INNER JOIN users u ON u.user_id = a.user_id", connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int account_id = Convert.ToInt32(reader["account_id"]);
                    decimal balance = Convert.ToDecimal(reader["balance"]);
                    int user_id = Convert.ToInt32(reader["user_id"]);
                    string username = Convert.ToString(reader["username"]);
                    Account acct = new Account(account_id, user_id, balance, username);
                    results.Add(acct);
                }
                return results;
            }
        }
        public Account GetBalance(string username)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("SELECT a.balance FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username", connection);

                command.Parameters.AddWithValue("@username", username);

                SqlDataReader reader = command.ExecuteReader();
                Account account = new Account();
                while(reader.Read())
                {
                   
                    account.Balance = Convert.ToDecimal(reader["balance"]);
                    
                }
                return account;
            }

        }
        public bool TransferFunds(TransRequest transRequest)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("UPDATE accounts SET balance = balance - @fundsToTransfer FROM accounts a INNER JOIN users u ON u.user_id = a.user_id WHERE u.username = @username", connection);
                command.Parameters.AddWithValue("@fundsToTransfer", transRequest.FundsToTransfer);
                command.Parameters.AddWithValue("@username", transRequest.Username);
                SqlCommand command2 = new SqlCommand("UPDATE accounts SET balance = balance + @fundsToTransfer FROM accounts a INNER JOIN users u ON u.user_id = a.user_id WHERE u.username = @usertoTransfer", connection);
                command2.Parameters.AddWithValue("@usertoTransfer", transRequest.ReceiverOfFunds);
                command2.Parameters.AddWithValue("@fundsToTransfer", transRequest.FundsToTransfer);
                int rowsAffected = command.ExecuteNonQuery();
                int verification = command2.ExecuteNonQuery();
                if (rowsAffected + verification >= 2) { return true; } else { return false; }
            }
        }
    }
}
