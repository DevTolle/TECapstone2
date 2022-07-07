using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TenmoServer.Models
{
    public class Account
    {
        public Account()
        {
            this.Account_id = Account_id;
            this.User_id = User_id;
            this.Balance = Balance;
        }
        int Account_id { get; set; }

        int User_id { get; set; }

        decimal Balance { get; set; }
    }
}
