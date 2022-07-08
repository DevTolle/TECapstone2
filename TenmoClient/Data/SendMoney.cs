using System;
using System.Collections.Generic;
using System.Text;

namespace TenmoClient.Data
{
    public class SendMoney
    {
        public decimal MoneyToSend { get; set; }

        public string Receiver { get; set; }

        public string SenderUsername { get; set; }
    }
}
