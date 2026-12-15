using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BankLibrary
{
    public class Event
    {
        public string Name { get; set; }
        public string Date { get; set; }

        public Event(string name, string date)
        {
            Name = name;
            Date = date;
        }

        public List<Student> SelectParticipants(List<Student> students, int countPerGroup)
        {
            HashSet<string> recentParticipants = GetRecentParticipants();
            List<Student> selected = new List<Student>();
            Random random = new Random();

            var groups = students.GroupBy(student => student.Group);

            foreach (var group in groups)
            {
                List<Student> available = group.ToList();

                int count = Math.Min(countPerGroup, available.Count);

                for (int i = 0; i < count; i++)
                {
                    int totalWeight = 0;

                    foreach (Student student in available)
                    {
                        if (recentParticipants.Contains(student.Name + ";" + student.Group))
                        {
                            totalWeight += 1;
                        }
                        else
                        {
                            totalWeight += 3;
                        }
                    }

                    int number = random.Next(totalWeight);
                    int currentWeight = 0;

                    for (int j = 0; j < available.Count; j++)
                    {
                        Student student = available[j];

                        if (recentParticipants.Contains(student.Name + ";" + student.Group))
                        {
                            currentWeight += 1;
                        }
                        else
                        {
                            currentWeight += 3;
                        }

                        if (number < currentWeight)
                        {
                            selected.Add(student);
                            available.RemoveAt(j);
                            break;
                        }
                    }
                }
            }

            return selected;
        }

        private HashSet<string> GetRecentParticipants()
        {
            HashSet<string> participants = new HashSet<string>();

            if (!File.Exists("Events.txt"))
            {
                return participants;
            }

            string content = File.ReadAllText("Events.txt");
            string[] events = content.Split(
                new string[] { "---" },
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (string eventInfo in events.TakeLast(3))
            {
                string[] lines = eventInfo.Split(
                    new[] { '\r', '\n' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                foreach (string line in lines)
                {
                    if (line.Contains(";"))
                    {
                        participants.Add(line.Trim());
                    }
                }
            }

            return participants;
        }

        public void SaveToFile(List<Student> participants)
        {
            using (StreamWriter writer = new StreamWriter("Events.txt", true))
            {
                writer.WriteLine("Дата розыгрыша: " + Date);
                writer.WriteLine("Мероприятие: " + Name);
                writer.WriteLine("Список выбранных студентов:");

                foreach (Student student in participants)
                {
                    writer.WriteLine(student.Name + ";" + student.Group);
                }

                writer.WriteLine("---");
            }
        }
    }
}