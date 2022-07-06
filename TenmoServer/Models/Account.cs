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
            this.account_id = account_id;
            this.user_id = user_id;
            this.balance = balance;
        }
        int account_id { get; set; }

        int user_id { get; set; }

        decimal balance { get; set; }
    }
}
