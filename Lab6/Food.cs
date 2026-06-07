using System;

namespace Lab6
{
    public abstract class Food
    {
        public string Name { get; set; }
        public double Weight { get; set; }

        public Food(string name, double weight)
        {
            Name = name;
            Weight = weight;
        }

        public abstract double GetCaloriesPer100g();

        public double GetTotalCalories()
        {
            return (GetCaloriesPer100g() * Weight) / 100;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"📦 {Name}: {Weight}г, {GetCaloriesPer100g():F1} ккал/100г, загалом: {GetTotalCalories():F1} ккал");
        }
    }

    public class Fruit : Food
    {
        public double SugarContent { get; set; }

        public Fruit(string name, double weight, double sugarContent)
            : base(name, weight)
        {
            SugarContent = sugarContent;
        }

        public override double GetCaloriesPer100g()
        {
            return 20 + SugarContent * 4;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"🍎 Фрукт {Name}: {Weight}г, цукор: {SugarContent}г/100г, {GetCaloriesPer100g():F1} ккал/100г, загалом: {GetTotalCalories():F1} ккал");
        }
    }

    public class Meat : Food
    {
        public double FatContent { get; set; }

        public Meat(string name, double weight, double fatContent)
            : base(name, weight)
        {
            FatContent = fatContent;
        }

        public override double GetCaloriesPer100g()
        {
            double proteinCalories = 20 * 4;
            return proteinCalories + FatContent * 9;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"🥩 М'ясо {Name}: {Weight}г, жир: {FatContent}г/100г, {GetCaloriesPer100g():F1} ккал/100г, загалом: {GetTotalCalories():F1} ккал");
        }
    }

    public class Dairy : Food
    {
        public double FatContent { get; set; }
        public double SugarContent { get; set; }

        public Dairy(string name, double weight, double fatContent, double sugarContent)
            : base(name, weight)
        {
            FatContent = fatContent;
            SugarContent = sugarContent;
        }

        public override double GetCaloriesPer100g()
        {
            return FatContent * 9 + SugarContent * 4;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"🧀 Молочний продукт {Name}: {Weight}г, жир: {FatContent}г/100г, цукор: {SugarContent}г/100г, {GetCaloriesPer100g():F1} ккал/100г, загалом: {GetTotalCalories():F1} ккал");
        }
    }
}