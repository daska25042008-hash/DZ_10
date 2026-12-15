using System;
namespace BankLibrary
{
    public class Account
    {
        private static int count = 0;
        private int num;
        private double money;
        private AccountType type;
        private static int NextNum()
        {
            count++;
            return count;
        }
        public Account()
        {
            num = NextNum();
        }
        public Account(double m, AccountType t)
        {
            num = NextNum();
            money = m;
            type = t;
        }
        public void Fill(double m, AccountType t)
        {
            money = m;
            type = t;
        }
        public void Put(double sum)
        {
            money = money + sum;
        }
        public bool Take(double sum)
        {
            if (sum > 0 && money >= sum)
            {
                money = money - sum;
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Transfer(Account from, double sum)
        {
            if (from.Take(sum))
            {
                Put(sum);
                return true;
            }
            else
            {
                return false;
            }
        }
        public int GetNum()
        {
            return num;
        }
        public double GetMoney()
        {
            return money;
        }
        public AccountType GetTypeAccount()
        {
            return type;
        }
        public static bool operator ==(Account a, Account b)
        {
            if (ReferenceEquals(a, b))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.num == b.num &&
                   a.money.Equals(b.money) &&
                   a.type == b.type;
        }
        public static bool operator !=(Account a, Account b)
        {
            return !(a == b);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Account account)
                return this == account;
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(num, money, type);
        }
        public override string ToString()
        {
            return $"Номер счета: {num}, баланс: {money}, тип: {type}";
        }
    }
}
