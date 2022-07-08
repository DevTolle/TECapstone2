using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TenmoServer.Models
{
    public class Transfer
    {
        public int transfer_id { get; set; }

        public string transfer_type { get; set; }

        public string transfer_status { get; set; }

        public string account_from { get; set; }

        public string account_to { get; set; }

        public decimal amount { get; set; }

    }
}
