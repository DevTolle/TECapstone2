using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TenmoServer.Models;
using TenmoServer.DAO;


namespace TenmoServer.Controllers
{
    [Route("account")]
    [ApiController]
   
    public class AccountController : ControllerBase
    {
        private readonly IAccountDAO accountDAO;
        public AccountController(IAccountDAO accountDAO)
            {
            this.accountDAO = accountDAO;
            }

        [HttpGet("balance")]
        [Authorize]
        public ActionResult GetBalance()
        {
           
            string username = User.Identity.Name;

            Account balance = accountDAO.GetBalance(username);

            if (username == null) 
            {
                return NoContent();
            }

            return Ok(balance);
            
        }
        [HttpGet]
        [Authorize]
        public ActionResult GetAllAccounts()
        {
            List<Account> accounts = accountDAO.GetAllAccounts();
            if (accounts != null)
            {
                return Ok(accounts);
            } 
            else
            {
                return NoContent();
            }
        }
        [HttpPut("transfer")]
        [Authorize]
        public ActionResult TransferFunds(decimal fundsToTransfer, string receiverOfFunds)
        {
            string username = User.Identity.Name;
            bool isTransferred = accountDAO.TransferFunds(fundsToTransfer, username, receiverOfFunds);

            if(isTransferred)
            {
                return Ok();
            }
            else
            {
                return BadRequest("Sorry, that user does not exist.");
            }
            
        }
    }
}
