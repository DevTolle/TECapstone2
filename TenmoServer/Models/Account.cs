using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TenmoServer.Models
{
    public class Account
    {
        int account_id { get; set; }

        int user_id { get; set; }

        decimal balance { get; set; }
    }
}
