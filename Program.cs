using BankLibrary;
namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Account account1 = new Account(5000, AccountType.Current);
            Account account2 = account1;
            Account account3 = new Account(10000, AccountType.Savings);
            Console.WriteLine("Информация о счетах:");
            Console.WriteLine(account1);
            Console.WriteLine(account3);
            Console.WriteLine();
            Console.WriteLine("Проверка операторов:");
            Console.WriteLine("account1 == account2: " + (account1 == account2));
            Console.WriteLine("account1 != account3: " + (account1 != account3));
            Console.WriteLine();
            Console.WriteLine("Проверка Equals:");
            Console.WriteLine("account1.Equals(account2): " + account1.Equals(account2));
            Console.WriteLine("account1.Equals(account3): " + account1.Equals(account3));
            Console.WriteLine();
            Console.WriteLine("Хеш-коды:");
            Console.WriteLine("account1: " + account1.GetHashCode());
            Console.WriteLine("account2: " + account2.GetHashCode());
            Console.WriteLine("account3: " + account3.GetHashCode());
        }
    }
}
