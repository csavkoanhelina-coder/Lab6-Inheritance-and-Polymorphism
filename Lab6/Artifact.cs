using System;

namespace Lab6
{
    public class Artifact
    {
        public string Name { get; set; }

        public Artifact(string name)
        {
            Name = name;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"📦 Артефакт: {Name}");
        }
    }

    public class Weapon : Artifact
    {
        public int Damage { get; set; }

        public Weapon(string name, int damage) : base(name)
        {
            Damage = damage;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"⚔️ Зброя: {Name}, шкода: {Damage}");
        }
    }

    public class Potion : Artifact
    {
        public int HealAmount { get; set; }

        public Potion(string name, int healAmount) : base(name)
        {
            HealAmount = healAmount;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"🧪 Зілля: {Name}, лікує: {HealAmount} HP");
        }
    }

    public class Armor : Artifact
    {
        public int Defense { get; set; }

        public Armor(string name, int defense) : base(name)
        {
            Defense = defense;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"🛡️ Броня: {Name}, захист: {Defense}");
        }
    }
}