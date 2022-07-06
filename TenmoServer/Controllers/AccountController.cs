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
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountDAO accountDAO;
        public AccountController(IAccountDAO accountDAO)
            {
            this.accountDAO = accountDAO;
            }

        [HttpGet]
        public ActionResult GetBalance()
        {
            string username = User.Identity.Name;

            Account balance = accountDAO.GetBalance(username);

            if(balance == null)
            {
                return NoContent();
            }

            return Ok(balance);
            
        }
    }
}
