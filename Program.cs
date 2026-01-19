using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lemova_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();

            car.Brand = "Жигули";
            car.Number = "T144TO";
            car.Mileage = 10350;

            car.Show();

            int age = 2;
            double avg = car.AverageMileage(age);

            Console.WriteLine();
            Console.WriteLine("Средний годовой пробег: " + avg + " км");

            Console.ReadKey();
        }
    }

    class Car
    {
        public string Brand;
        public string Number;
        public int Mileage;

        public void Show()
        {
            Console.WriteLine("Данные об автомобиле");
            Console.WriteLine("Марка: " + Brand);
            Console.WriteLine("Гос. номер: " + Number);
            Console.WriteLine("Пробег: " + Mileage + " км");
        }

        public double AverageMileage(int age)
        {
            if (age > 0)
                return (double)Mileage / age;
            else
                return 0;
        }
    }
}
