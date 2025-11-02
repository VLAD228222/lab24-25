using System;
using System.Collections.Generic;
using System.IO;

namespace Lab24_25_Var4
{
    class Sluzhbovets : IEquatable<Sluzhbovets>
    {
        public int Id { get; set; }
        public string Prizvyshche { get; set; }
        public string Pidrozdil { get; set; }
        public string Posada { get; set; }
        public double Oklad { get; set; }

        public Sluzhbovets() { }

        public Sluzhbovets(int id, string priz, string pidr, string pos, double ok)
        {
            Id = id; Prizvyshche = priz; Pidrozdil = pidr; Posada = pos; Oklad = ok;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Прізвище: {Prizvyshche}, Підрозділ: {Pidrozdil}, Посада: {Posada}, Оклад: {Oklad} грн";
        }

        public bool Equals(Sluzhbovets s)
        {
            if (s == null) return false;
            return (this.Id == s.Id && this.Prizvyshche == s.Prizvyshche);
        }
    }

    class Program
    {
        static string filePath = "sluzhbovci.txt";
        static List<Sluzhbovets> list = new List<Sluzhbovets>();

        static void Main()
        {
            LoadFromFile();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Додати нового службовця");
                Console.WriteLine("2. Переглянути список службовців");
                Console.WriteLine("3. Видалити службовця");
                Console.WriteLine("4. Пошук службовця");
                Console.WriteLine("5. Вихід");
                Console.Write("Виберіть пункт меню: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddNew(); break;
                    case "2": ShowAll(); break;
                    case "3": Remove(); break;
                    case "4": Search(); break;
                    case "5":
                        SaveToFile();
                        Console.WriteLine("Роботу завершено.");
                        return;
                    default: Console.WriteLine("Невірний вибір!"); break;
                }
            }
        }

        static void AddNew()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Прізвище: ");
            string priz = Console.ReadLine();
            Console.Write("Підрозділ: ");
            string pidr = Console.ReadLine();
            Console.Write("Посада: ");
            string pos = Console.ReadLine();
            Console.Write("Оклад: ");
            double ok = double.Parse(Console.ReadLine());

            list.Add(new Sluzhbovets(id, priz, pidr, pos, ok));
            Console.WriteLine("Службовця додано.");
        }

        static void ShowAll()
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            Console.WriteLine("\n=== СПИСОК СЛУЖБОВЦІВ ===");
            foreach (var s in list)
                Console.WriteLine(s);

            double sum = 0;
            foreach (var s in list) sum += s.Oklad;
            Console.WriteLine($"\nЗагальна кількість: {list.Count}");
            Console.WriteLine($"Сума окладів: {sum} грн");
        }

        static void Remove()
        {
            Console.Write("Введіть ID службовця для видалення: ");
            int id = int.Parse(Console.ReadLine());
            list.RemoveAll(s => s.Id == id);
            Console.WriteLine("Службовця видалено (якщо існував).");
        }

        static void Search()
        {
            Console.Write("Введіть прізвище для пошуку: ");
            string priz = Console.ReadLine();
            var found = list.FindAll(s => s.Prizvyshche.Contains(priz, StringComparison.OrdinalIgnoreCase));

            if (found.Count == 0)
                Console.WriteLine("Службовців не знайдено.");
            else
            {
                Console.WriteLine("Знайдені службовці:");
                foreach (var s in found)
                    Console.WriteLine(s);
            }
        }

        static void SaveToFile()
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (var s in list)
                    sw.WriteLine($"{s.Id};{s.Prizvyshche};{s.Pidrozdil};{s.Posada};{s.Oklad}");
            }
        }

        static void LoadFromFile()
        {
            if (!File.Exists(filePath)) return;
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] p = line.Split(';');
                if (p.Length == 5)
                {
                    int id = int.Parse(p[0]);
                    string priz = p[1];
                    string pidr = p[2];
                    string pos = p[3];
                    double ok = double.Parse(p[4]);
                    list.Add(new Sluzhbovets(id, priz, pidr, pos, ok));
                }
            }
        }
    }
}

