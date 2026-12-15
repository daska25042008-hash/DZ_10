using System;
using System.Collections.Generic;
using BankLibrary;

namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person("Анна", "Сериалы", "сериал", "Ура! Наконец-то выйдет новый сериал!"),
                new Person("Максим", "Хоккей", "хоккей", "Отлично! Обязательно посмотрю матч!"),
                new Person("Мария", "Концерты", "концерт", "Здорово! Нужно купить билет!")
            };

            Console.Write("Введите событие: ");
            string eventName = Console.ReadLine() ?? "";

            bool found = false;

            foreach (Person person in people)
            {
                if (person.ReactTo(eventName))
                {
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Никого это событие не заинтересовало.");
            }
        }
    }
}
