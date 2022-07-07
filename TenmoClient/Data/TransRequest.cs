using System;
using System.Collections.Generic;
using System.Text;

namespace TenmoClient.Data
{
    public class TransRequest
    {
        public decimal FundsToTransfer { get; set; }

        public string ReceiverOfFunds { get; set; }

        public string Username { get; set; }
    }
}
