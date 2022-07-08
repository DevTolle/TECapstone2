using System;
using System.Collections.Generic;
using System.Text;
using RestSharp.Authenticators;
using RestSharp;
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
            if (response.ResponseStatus != ResponseStatus.Completed)
            {
                Console.WriteLine("Could not connect to the server to retrieve account info");
                return null;
            }

            // What happens if we get a 400 or 500 series error code from the server?
            if (!response.IsSuccessful)
            {
                Console.WriteLine("Error communicating with server to retrieve account info: " + response.StatusDescription);
                return null;
            }
            return response.Data;
        }
        public List<Account> GetOtherUsers()
        {
            RestRequest request = new RestRequest(API_BASE_URL + "account");
            IRestResponse<List<Account>> response = client.Get<List<Account>>(request);
            return response.Data;
        }
        public Account TransferFunds(SendMoney sendMoney)
        {
            
            RestRequest request = new RestRequest(API_BASE_URL + "transfer/send");
            request.AddJsonBody(sendMoney);
            IRestResponse<Account> response = client.Put<Account>(request);
            return response.Data;
        }
        public List<Transfer> TransferHistory()
        {
            RestRequest request = new RestRequest(API_BASE_URL + "transfer/history");
            IRestResponse<List<Transfer>> response = client.Get<List<Transfer>>(request);
            return response.Data;
        }
    }
}
