using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TenmoServer.Models
{
    public class TransRequest
    {
        public decimal FundsToTransfer { get; set; }

        public string ReceiverOfFunds { get; set; }

        public string Username { get; set; }

    }
}
