using System;
using System.Collections.Generic;
using System.Text;

namespace TenmoClient.Data
{
    public class Account
    {
        public Account()
        {
        }
        public int Account_id { get; set; }

        public int User_id { get; set; }

        public decimal Balance { get; set; }

        public string Username { get; set; }
    }
}
