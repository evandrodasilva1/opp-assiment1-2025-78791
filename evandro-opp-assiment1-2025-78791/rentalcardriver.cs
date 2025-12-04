using System;
using static System.Net.Mime.MediaTypeNames;

RentalCarDriver.cs(in Console project)

using System;
            using OopAssignment.Domain;

namespace OopAssignment.ConsoleApp
{
    public class RentalCarDriver
    {
        public static void Main(string[] args)
        {
            RentalCar car1 = new RentalCar("Toyota", "Corolla", "Saloon", "201-D-12345", 50.0, false);
            RentalCar car2 = new RentalCar("Honda", "Civic", "HatchBack", "201-D-54321", 55.0);
            RentalCar car3 = new RentalCar("BMW", "Z4", "Convertible", "202-D-99999", 120.0, true);
            RentalCar car4 = new RentalCar("Nissan", "Qashqai", "CrossOver");

            Console.WriteLine("Initial details");
            car1.Display();
            car2.Display();
            car3.Display();
            car4.Display();

            Console.WriteLine("Borrow car1");
            car1.Borrow();
            Console.WriteLine("Car1 borrowed: " + car1.CheckBorrowed());

            Console.WriteLine("Return car3");
            car3.ReturnRentalCar();
            Console.WriteLine("Car3 borrowed: " + car3.CheckBorrowed());

            Console.WriteLine("Change price of car2");
            car2.ChangePrice(60.0);
            Console.WriteLine("Car2 price: " + car2.CheckPrice());

            Console.WriteLine("Try to borrow car3 two times");
            car3.Borrow();
            car3.Borrow(); 
            Console.WriteLine("Car3 borrowed: " + car3.CheckBorrowed());

            Console.WriteLine("Final details");
            car1.Display();
            car2.Display();
            car3.Display();
            car4.Display();

            Console.WriteLine("Press ENTER to finish");
            Console.ReadLine();
        }
    }
    pjhcar3.Borrow(); 
            Console.WriteLine("Car3 borrowed: " + car3.CheckBorrowed());

            Console.WriteLine("Final details");
            car1.Display();
            car2.Display();
            car3.Display();
            car4.Display();
                    Console.WriteLine("Press ENTER to finish");
            Console.ReadLine();
        }
    }     











