using System;
using DZ_10.Models;
namespace DZ_10.Classes
{
    internal class Account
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
        internal Account()
        {
            num = NextNum();
        }
        internal Account(double m, AccountType t)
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
    }
}
