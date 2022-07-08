using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TenmoServer.Models
{
    public class SendMoney
    {
        public decimal MoneyToSend { get; set; }

        public string Receiver { get; set; }

        public string SenderUsername { get; set; }

        public int ReceiverId { get; set; }

    }
}
