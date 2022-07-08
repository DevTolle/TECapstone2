using System;
using TenmoClient.Data;
using TenmoClient.APIClients;
using System.Collections.Generic;


namespace TenmoClient
{
    public class UserInterface
    {
        private readonly ConsoleService consoleService = new ConsoleService();
        private readonly AuthService authService = new AuthService();
        private readonly AccountService accountService = new AccountService();

        private bool quitRequested = false;

        public void Start()
        {
            while (!quitRequested)
            {
                while (!authService.IsLoggedIn)
                {
                    ShowLogInMenu();
                }

                // If we got here, then the user is logged in. Go ahead and show the main menu
                ShowMainMenu();
            }
        }

        private void ShowLogInMenu()
        {
            Console.WriteLine("Welcome to TEnmo!");
            Console.WriteLine("1: Login");
            Console.WriteLine("2: Register");
            Console.Write("Please choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int loginRegister))
            {
                Console.WriteLine("Invalid input. Please enter only a number.");
            }
            else if (loginRegister == 1)
            {
                HandleUserLogin();
            }
            else if (loginRegister == 2)
            {
                HandleUserRegister();
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }
        }

        private void ShowMainMenu()
        {
            int menuSelection;
            do
            {
                Console.WriteLine();
                Console.WriteLine("Welcome to TEnmo! Please make a selection: ");
                Console.WriteLine("1: View your current balance");
                Console.WriteLine("2: View your past transfers");
                Console.WriteLine("3: View your pending requests");
                Console.WriteLine("4: Send TE bucks");
                Console.WriteLine("5: Request TE bucks");
                Console.WriteLine("6: Log in as different user");
                Console.WriteLine("0: Exit");
                Console.WriteLine("---------");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out menuSelection))
                {
                    Console.WriteLine("Invalid input. Please enter only a number.");
                }
                else
                {
                    switch (menuSelection)
                    {
                        case 1: // View Balance
                            Account account = accountService.GetBalance();
                            Console.WriteLine();
                            Console.WriteLine("Your current balance is: " + account.Balance.ToString("C"));
                            break;

                        case 2: // View Past Transfers
                           List<Transfer> transfers = accountService.TransferHistory();
                           foreach (Transfer transfer in transfers)
                            {
                                Console.WriteLine($"{transfer.transfer_id}          From: {transfer.account_from}    To: {transfer.account_to}          {transfer.amount.ToString("C")}");
                            }
                            Console.WriteLine("Please enter transfer ID to view details (0 to cancel): ");
                            string response2 = Console.ReadLine();
                            if (response2 == "0")
                            {
                                break;
                            }
                            else
                            {
                                int id = Convert.ToInt32(response2);
                                RunDetailsMenu(id);
                            }
                            break;

                        case 3: // View Pending Requests
                            Console.WriteLine("NOT IMPLEMENTED!"); // TODO: Implement me
                            break;

                        case 4: // Send TE Bucks
                            List<Account> accounts = accountService.GetOtherUsers();
                            Console.WriteLine("User_id   ---------------   Username");
                            foreach (Account acct in accounts)
                            {
                                Console.WriteLine(acct.User_id + "   ---------------   " + acct.Username);
                                Console.WriteLine();
                            }
                            Console.WriteLine("What username would you like to send TE bucks to?");
                            string response = Console.ReadLine();
                            Console.WriteLine("How much would you like to send?");
                            string amount = Console.ReadLine();
                            decimal amountToFund = Convert.ToDecimal(amount);
                            Account sufficientFunds = accountService.GetBalance();
                            if (sufficientFunds.Balance < amountToFund)
                            {
                                Console.WriteLine("You don't have enough money, you fuzzy bunny!");
                            }
                            else
                            {
                                SendMoney trans = new SendMoney();
                                trans.MoneyToSend = amountToFund;
                                trans.Receiver = response;
                                accountService.TransferFunds(trans);
                                Console.WriteLine("Successfully Transferred!");
                            }
                            break;

                        case 5: // Request TE Bucks
                            Console.WriteLine("NOT IMPLEMENTED!"); // TODO: Implement me
                            break;

                        case 6: // Log in as someone else

                            authService.ClearAuthenticator();

                            // NOTE: You will need to clear any stored JWTs in other API Clients
                            Console.WriteLine("Logged Out!");

                            return; // Leaves the menu and should return as someone else

                        case 0: // Quit
                            Console.WriteLine("Goodbye!");
                            quitRequested = true;
                            return;

                        default:
                            Console.WriteLine("That doesn't seem like a valid choice.");
                            break;
                    }
                }
            } while (menuSelection != 0);
        }

        private void HandleUserRegister()
        {
            bool isRegistered = false;

            while (!isRegistered) //will keep looping until user is registered
            {
                LoginUser registerUser = consoleService.PromptForLogin();
                isRegistered = authService.Register(registerUser);
            }

            Console.WriteLine("");
            Console.WriteLine("Registration successful. You can now log in.");
        }

        private void HandleUserLogin()
        {
            while (!authService.IsLoggedIn) //will keep looping until user is logged in
            {
                LoginUser loginUser = consoleService.PromptForLogin();

                // Log the user in
                API_User authenticatedUser = authService.Login(loginUser);
                
                if (authenticatedUser != null)
                {
                    string jwt = authenticatedUser.Token;
                    
                    accountService.UpdateToken(jwt);
                    // TODO: Do something with this JWT.
                    Console.WriteLine("Login Successful!");
                    
                }
            }
        }
        private void RunDetailsMenu(int transferID)
        {
            List<Transfer> transfers = accountService.TransferHistory();
            foreach (Transfer transfer in transfers)
            {
                if (transfer.transfer_id == transferID)
                {
                    Console.WriteLine($"Id: {transfer.transfer_id}");
                    Console.WriteLine($"From: {transfer.account_from}");
                    Console.WriteLine($"To: {transfer.account_to}");
                    Console.WriteLine($"Type: {transfer.transfer_type}");
                    Console.WriteLine($"Status: {transfer.transfer_status}");
                    Console.WriteLine($"Amount: {transfer.amount.ToString("C")}");
                }
            }
            

        }
    }
}
