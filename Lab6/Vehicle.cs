using System;

namespace Lab6
{
    public abstract class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }

        public Vehicle(string brand, int speed)
        {
            Brand = brand;
            Speed = speed;
        }

        public abstract void Move();
    }

    public interface IRefuelable
    {
        void Refill();
    }

    public class Car : Vehicle, IRefuelable
    {
        public Car(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"🚗 Автомобіль {Brand} їде зі швидкістю {Speed} км/год по дорозі.");
        }

        public void Refill()
        {
            Console.WriteLine($"⛽ Автомобіль {Brand} заправлено бензином.");
        }
    }

    public class Bicycle : Vehicle
    {
        public Bicycle(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"🚲 Велосипед {Brand} рухається зі швидкістю {Speed} км/год, крутячи педалі.");
        }
    }

    public class Airplane : Vehicle, IRefuelable
    {
        public Airplane(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"✈️ Літак {Brand} летить зі швидкістю {Speed} км/год у небі.");
        }

        public void Refill()
        {
            Console.WriteLine($"⛽ Літак {Brand} заправлено авіаційним паливом.");
        }
    }
}