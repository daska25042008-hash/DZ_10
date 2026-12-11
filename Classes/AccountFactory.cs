using System.Collections;
using DZ_10.Models;
namespace DZ_10.Classes
{
    internal class AccountFactory
    {
        private Hashtable accounts = new Hashtable();
        public int CreateAccount()
        {
            Account account = new Account();
            int number = account.GetNum();
            accounts.Add(number, account);
            return number;
        }
        public int CreateAccount(double money, AccountType type)
        {
            Account account = new Account(money, type);
            int number = account.GetNum();
            accounts.Add(number, account);
            return number;
        }
        public void CloseAccount(int number)
        {
            if (accounts.ContainsKey(number))
            {
                accounts.Remove(number);
                Console.WriteLine("Счет закрыт");
            }
            else
            {
                Console.WriteLine("Счет не найден");
            }
        }
    }
}
