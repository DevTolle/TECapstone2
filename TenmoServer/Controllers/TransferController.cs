using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TenmoServer.DAO;
using TenmoServer.Models;
using TenmoServer.Security;

namespace TenmoServer.Controllers
{
    [Route("transfer")]
    [ApiController]
    public class TransferController : ControllerBase
    {
        private readonly IAccountDAO accountDAO;
        public TransferController(IAccountDAO accountDAO)
        {
            this.accountDAO = accountDAO;
        }
        [HttpPut("send")]
        [Authorize]
        public bool SendFunds(SendMoney request)
        {
            request.SenderUsername = User.Identity.Name;
            bool isTransferred = accountDAO.TransferFunds(request);
            if (isTransferred == true)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        [HttpGet("history")]
        [Authorize]
        public List<Transfer> GetTransferHistory()
        {
            string username = User.Identity.Name;
            return accountDAO.GetAllTransfers(username);
        }
    }
}
