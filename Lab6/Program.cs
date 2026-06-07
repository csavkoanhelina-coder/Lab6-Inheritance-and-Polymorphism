using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine(new string('═', 60));
            Console.WriteLine("ЗАВДАННЯ №1: Транспортні засоби (Vehicle)");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine();

            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota Camry", 120),
                new Bicycle("Giant Escape", 25),
                new Airplane("Boeing 737", 900)
            };

            Console.WriteLine("--- Рух транспорту (динамічний поліморфізм) ---");
            Console.WriteLine();
            foreach (var vehicle in vehicles)
            {
                vehicle.Move();
            }

            Console.WriteLine();
            Console.WriteLine("--- Заправка (тільки для Car та Airplane) ---");
            Console.WriteLine();
            foreach (var vehicle in vehicles)
            {
                if (vehicle is IRefuelable refuelable)
                {
                    refuelable.Refill();
                }
            }

            Console.WriteLine();

            Console.WriteLine(new string('═', 60));
            Console.WriteLine("ЗАВДАННЯ №2: Харчові продукти (Варіант 28)");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine();

            List<Food> foods = new List<Food>
            {
                new Fruit("Яблуко", 150, 10.5),
                new Fruit("Банан", 120, 17.2),
                new Meat("Яловичина", 200, 15.0),
                new Meat("Куряче філе", 180, 3.5),
                new Dairy("Сир твердий", 50, 25.0, 1.5),
                new Dairy("Йогурт", 150, 2.5, 12.0)
            };

            Console.WriteLine("--- Харчові продукти та їх калорійність ---");
            Console.WriteLine();
            foreach (var food in foods)
            {
                food.DisplayInfo();
            }

            Console.WriteLine();
            Console.WriteLine("--- Найкалорійніший продукт на 100г ---");
            Console.WriteLine();

            Food maxCalorieFood = foods[0];
            foreach (var food in foods)
            {
                if (food.GetCaloriesPer100g() > maxCalorieFood.GetCaloriesPer100g())
                {
                    maxCalorieFood = food;
                }
            }
            Console.WriteLine($"🏆 {maxCalorieFood.Name} - {maxCalorieFood.GetCaloriesPer100g():F1} ккал/100г");

            Console.WriteLine();

            Console.WriteLine(new string('═', 60));
            Console.WriteLine("ЗАВДАННЯ №3: Артефакти (виправлений код з GitHub)");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine();

            Console.WriteLine("🔍 ПРОБЛЕМА в оригінальному коді:");
            Console.WriteLine("  • В нащадках використано 'new' замість 'override'");
            Console.WriteLine("  • В базовому класі відсутнє 'virtual'");
            Console.WriteLine("  • При ітерації по List<Artifact> викликається метод базового класу");
            Console.WriteLine();
            Console.WriteLine("✅ ВИПРАВЛЕННЯ:");
            Console.WriteLine("  • Додано 'virtual' в базовий клас Artifact");
            Console.WriteLine("  • Замінено 'new' на 'override' в нащадках");
            Console.WriteLine();
            Console.WriteLine("--- Демонстрація роботи виправленого коду ---");
            Console.WriteLine();

            List<Artifact> artifacts = new List<Artifact>
            {
                new Weapon("Меч Вогню", 75),
                new Potion("Зілля Здоров'я", 50),
                new Armor("Кіраса Титана", 40),
                new Weapon("Лук Вітру", 45),
                new Potion("Зілля Мудрості", 30)
            };

            Console.WriteLine("Ітерація по List<Artifact> (тип посилання - Artifact):");
            Console.WriteLine();
            foreach (var artifact in artifacts)
            {
                artifact.DisplayInfo();
            }

            Console.WriteLine();
            Console.WriteLine("🎯 ВИСНОВОК: Незважаючи на тип посилання Artifact,");
            Console.WriteLine("   викликаються методи конкретних типів (Weapon, Potion, Armor)");
            Console.WriteLine("   завдяки ДИНАМІЧНОМУ ПОЛІМОРФІЗМУ (virtual/override).");

            Console.WriteLine();
            Console.WriteLine(new string('═', 60));
            Console.WriteLine("ЛАБОРАТОРНА РОБОТА №6 ВИКОНАНА УСПІШНО!");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}