using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TenmoServer.Models;

namespace TenmoServer.DAO
{
    public interface IAccountDAO
    {
        Account GetBalance(string username);
        List<Account> GetAllAccounts();
        bool TransferFunds(SendMoney transRequest);
        List<Transfer> GetAllTransfers(string username);
    }
}
