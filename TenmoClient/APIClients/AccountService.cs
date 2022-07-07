using System;
using System.Collections.Generic;
using System.Text;
using RestSharp.Authenticators;
using RestSharp;
using TenmoClient.APIClients;
using TenmoClient.Data;



namespace TenmoClient.APIClients
{
    public class AccountService : AuthService
    {
        private const string API_BASE_URL = "https://localhost:44315/";
       

         public Account GetBalance()
        {
            RestRequest request = new RestRequest(API_BASE_URL + "account/balance");
            IRestResponse<Account> response = client.Get<Account>(request);
            return response.Data;
        }
        public List<Account> GetOtherUsers()
        {
            RestRequest request = new RestRequest(API_BASE_URL + "account");
            IRestResponse<List<Account>> response = client.Get<List<Account>>(request);
            return response.Data;
        }
        public Account TransferFunds(decimal fundsToTransfer, string username, string usertoTransfer)
        {
            RestRequest request = new RestRequest(API_BASE_URL + "transfer");
            IRestResponse<Account> response = client.Put<Account>(request);
            return response.Data;
        }
    }
}
