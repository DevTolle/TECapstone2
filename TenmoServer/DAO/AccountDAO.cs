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

                SqlCommand command = new SqlCommand("SELECT a.balance, a.account_id, a.user_id FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username", connection);

                command.Parameters.AddWithValue("@username", username);

                SqlDataReader reader = command.ExecuteReader();
                    Account account = new Account();
                while(reader.Read())
                {
                    account.Account_id = Convert.ToInt32(reader["account_id"]);
                    account.Balance = Convert.ToDecimal(reader["balance"]);
                    account.User_id = Convert.ToInt32(reader["user_id"]);
                    return account;
                }
                return account;
                
            }

        }
        public bool TransferFunds(SendMoney sendMoney)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Opening Connection, then performing transfer
                connection.Open();
                #region transferStart
                bool transferComplete = false;
                SqlCommand command = new SqlCommand("UPDATE accounts SET balance = (balance - @fundsToTransfer) FROM accounts a INNER JOIN users u ON u.user_id = a.user_id WHERE u.username =  @username", connection);
                command.Parameters.AddWithValue("@fundsToTransfer", sendMoney.MoneyToSend);
                command.Parameters.AddWithValue("@username", sendMoney.SenderUsername);
                int rowsAffected = command.ExecuteNonQuery();
                SqlCommand command2 = new SqlCommand("UPDATE accounts SET balance = (balance + @fundsToTransfer) FROM accounts a INNER JOIN users u ON u.user_id = a.user_id WHERE u.username = @usertoTransfer", connection);
                command2.Parameters.AddWithValue("@usertoTransfer", sendMoney.Receiver);
                command2.Parameters.AddWithValue("@fundsToTransfer", sendMoney.MoneyToSend);
                int verification = command2.ExecuteNonQuery();
                if (rowsAffected + verification == 2) { transferComplete = true; } else { transferComplete = false; }
                #endregion
                // Now, adding a transfer log into the database
                #region AddToLog
                if (transferComplete == false)
                {
                    return false;
                }
                // Select IDs from database matching user because we took in usernames
                // as params instead of using integers
                #region getSenderAndRecieverIDs
                SqlCommand getSenderID = new SqlCommand("SELECT a.account_id FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username", connection);
                getSenderID.Parameters.AddWithValue("@username", sendMoney.SenderUsername);
                SqlCommand getRecieverID = new SqlCommand("SELECT a.account_id FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username", connection);
                getRecieverID.Parameters.AddWithValue("@username", sendMoney.Receiver);
                int senderID = Convert.ToInt32(getSenderID.ExecuteScalar());
                int RecieverID = Convert.ToInt32(getRecieverID.ExecuteScalar());
                #endregion
                // Adding transfer log to database
                SqlCommand logger = new SqlCommand("INSERT INTO transfers (transfer_type_id, transfer_status_id, account_from, account_to, amount) VALUES (1001, 2001, @sender, @reciever, @amount)", connection);
                logger.Parameters.AddWithValue("@sender", senderID);
                logger.Parameters.AddWithValue("@reciever", RecieverID);
                logger.Parameters.AddWithValue("@amount", sendMoney.MoneyToSend);
                int logComplete = logger.ExecuteNonQuery();
                if (logComplete == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                #endregion
            }
        }
        public List<Transfer> GetAllTransfers(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand command = new SqlCommand("SELECT a.account_id FROM users u INNER JOIN accounts a ON a.user_id = u.user_id WHERE u.username = @username", conn);
                command.Parameters.AddWithValue("@username", username);
                int userAccountID = Convert.ToInt32(command.ExecuteScalar());
                List<Transfer> results = new List<Transfer>();
                SqlCommand command2 = new SqlCommand("SELECT u.username, t.transfer_id, t.transfer_status_id, t.transfer_type_id, t.account_from, t.account_to, t.amount FROM transfers t INNER JOIN accounts a ON a.account_id = t.account_to INNER JOIN users u ON u.user_id = a.user_id WHERE account_from = @userAccountID", conn);
                command2.Parameters.AddWithValue("userAccountID", userAccountID);
                SqlDataReader reader = command2.ExecuteReader();
                while (reader.Read())
                {
                    Transfer trans = new Transfer();
                    trans.transfer_id = Convert.ToInt32(reader["transfer_id"]);
                    int transfer_status_id = Convert.ToInt32(reader["transfer_status_id"]);
                    int transfer_type_id = Convert.ToInt32(reader["transfer_type_id"]);
                    if (transfer_type_id == 1001)
                    {
                        trans.transfer_type = "Send";
                    }
                    else if (transfer_type_id == 1000)
                    {
                        trans.transfer_type = "Request";
                    }
                    trans.account_to = Convert.ToString(reader["username"]);
                    trans.account_from = username;
                    trans.amount = Convert.ToDecimal(reader["amount"]);
                    if (transfer_status_id == 2001)
                    {
                        trans.transfer_status = "Approved";
                    }
                    else if (transfer_status_id == 2002)
                    {
                        trans.transfer_status = "Denied";
                    }
                    else
                    {
                        trans.transfer_status = "Pending";
                    }
                    results.Add(trans);
                }
                return results;
            }
        }
    }
}
