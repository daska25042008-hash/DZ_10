
using System;
using DZ_10;
class Program
{
    static void Main()
    {
        int num1 = Creator.CreateBuild(30, 10, 100, 2);
        int num2 = Creator.CreateBuild(45, 15, 150, 3);
        int num3 = Creator.CreateBuild();
        Console.WriteLine("Номер первого здания: " + num1);
        Console.WriteLine("Номер второго здания: " + num2);
        Console.WriteLine("Номер третьего здания: " + num3);
        Creator.DeleteBuild(num2);
        Creator.DeleteBuild(10);
    }
}

