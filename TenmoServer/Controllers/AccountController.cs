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
    [Route("[controller]")]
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
            if (balance != null)
            {
                return Ok(balance);
            }
            else
            {
                return NoContent();
            }
            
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
    }
}
