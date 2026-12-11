using System;
using DZ_10.Classes;
using DZ_10.Models;
namespace DZ_10
{
    class Program
    {
        static void Main()
        {
            AccountFactory factory = new AccountFactory();
            int num1 = factory.CreateAccount();
            int num2 = factory.CreateAccount(5000, AccountType.Savings);
            int num3 = factory.CreateAccount(3000, AccountType.Current);
            Console.WriteLine("Созданы счета:");
            Console.WriteLine(num1);
            Console.WriteLine(num2);
            Console.WriteLine(num3);
            factory.CloseAccount(num2);
            factory.CloseAccount(10);
        }
    }
}

