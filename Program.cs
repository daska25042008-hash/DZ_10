using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BankLibrary;

namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            string[] lines = File.ReadAllLines("Students.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split(';');

                if (data.Length == 2)
                {
                    students.Add(new Student(data[0], data[1]));
                }
            }

            var groups = students.Select(student => student.Group).Distinct().ToList();

            if (groups.Count < 2)
            {
                Console.WriteLine("Для проведения розыгрыша необходимо минимум две группы.");
                return;
            }

            Console.Write("Введите название мероприятия: ");
            string name = Console.ReadLine()!;

            Console.Write("Введите дату мероприятия: ");
            string date = Console.ReadLine()!;

            Console.Write("Введите количество участников от каждой группы: ");
            int count = int.Parse(Console.ReadLine()!);

            if (count <= 0)
            {
                Console.WriteLine("Количество участников должно быть больше нуля.");
                return;
            }

            Event eventItem = new Event(name, date);

            List<Student> participants = eventItem.SelectParticipants(students, count);

            Console.WriteLine();
            Console.WriteLine("Выбранные участники:");

            foreach (Student student in participants)
            {
                Console.WriteLine(student);
            }

            eventItem.SaveToFile(participants);

            Console.WriteLine();
            Console.WriteLine("Результаты розыгрыша сохранены в Events.txt");
        }
    }
}
