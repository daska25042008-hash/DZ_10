using BankLibrary;
namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            AccountFactory factory = new AccountFactory();
            int num1 = factory.CreateAccount();
            int num2 = factory.CreateAccount(5000, AccountType.Current);
            int num3 = factory.CreateAccount(10000, AccountType.Savings);
            Console.WriteLine("Созданы счета:");
            Console.WriteLine(num1);
            Console.WriteLine(num2);
            Console.WriteLine(num3);
            factory.CloseAccount(num1);
            factory.CloseAccount(10);
        }
    }
}
