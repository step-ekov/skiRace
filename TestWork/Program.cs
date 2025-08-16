using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace TestWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Файлы в Debug
            string originalDocument = "test.txt";
            string finalDocument = "resultTest.txt";

            List<string> people = File.ReadAllLines(originalDocument).ToList();
            Random random = new Random();
            List<string> separatePeople = new List<string>();

            while (people.Count > 0)
            {
                int randomCount = random.Next(people.Count);
                var person = people[randomCount];

                if (separatePeople.Count == 0)
                {
                    separatePeople.Add(person);
                    people.Remove(person);
                }
                else
                {
                    bool added = false;
                    for (int i = 0; i < people.Count; i++)
                    {
                        var personInSeparator = separatePeople[separatePeople.Count - 1];
                        var nowPerson = people[i];
                        if (nowPerson.Split(',')[1].Trim() != personInSeparator.Split(',')[1].Trim())
                        {
                            separatePeople.Add(nowPerson);
                            people.Remove(nowPerson);
                            added = true;
                            break;
                        }
                    }
                    if (added == false)
                    {
                        separatePeople.Add(person);
                        people.Remove(person);
                    }
                }
            }

            try
            {
                using (StreamWriter streamWriter = new StreamWriter(finalDocument))
                {
                    foreach (var person in separatePeople)
                    {
                        streamWriter.WriteLine(person);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не получилось записать, ошибка: {ex.Message}");
            }
        }
    }
}
