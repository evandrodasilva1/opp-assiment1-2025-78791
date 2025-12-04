RentalCar.cs(in Domain project)

using System;

namespace OopAssignment.Domain
{
    public abstract class Vehicle
    {
        public string Manufacturer { get; protected set; }
        public string Model { get; protected set; }
        public string BodyType { get; protected set; }
        public string RegistrationNumber { get; protected set; }

        protected Vehicle(string manufacturer, string model, string bodyType, string registrationNumber)
        {
            Manufacturer = manufacturer;
            Model = model;
            BodyType = bodyType;
            RegistrationNumber = registrationNumber;
        }
    }

    public interface IRentable
    {
        void Borrow();
        void ReturnRentalCar();
        void ChangePrice(double price);
        double CheckPrice();
        bool CheckBorrowed();
        void Display();
    }

    public class RentalCar : Vehicle, IRentable
    {
        public double Price { get; private set; }
        public bool Borrowed { get; private set; }

        
        public RentalCar(
        string manufacturer,
        string model,
        string bodyType,
        string registrationNumber,
        double price,
        bool borrowed)
        : base(manufacturer, model, bodyType, registrationNumber)
        {
            ValidateManufacturer(manufacturer);
            ValidateModel(model);
            ValidateBodyType(bodyType);
            ValidateRegistrationNumber(registrationNumber);
            ChangePrice(price);
            Borrowed = borrowed;
        }

        
        public RentalCar(
        string manufacturer,
        string model,
        string bodyType,
        string registrationNumber,
        double price)
        : this(manufacturer, model, bodyType, registrationNumber, price, false)
        {
        }

        
        public RentalCar(
        string manufacturer,
        string model,
        string bodyType)
        : this(manufacturer, model, bodyType, "UNKNOWN", 0.0, false)
        {
        }

        public void Borrow()
        {
            if (!Borrowed) 
        {
                Borrowed = true;
            }
else
            {
                Console.WriteLine("Error: this RentalCar is already on loan.");
            }
        }

        public void ReturnRentalCar()
        {
            Borrowed = false;
        }

        public void ChangePrice(double price)
        {
            ValidatePrice(price);
            Price = price;
        }

        public double CheckPrice()
        {
            return Price;
        }

        public bool CheckBorrowed()
        {
            return Borrowed;
        }

        public void Display()
        {
            Console.WriteLine("************************************");
            Console.WriteLine($"Manufacturer: {Manufacturer}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Body type: {BodyType}");
            Console.WriteLine($"Registration number: {RegistrationNumber}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Borrowed: {Borrowed}");
            Console.WriteLine();
        }

        

        private void ValidateManufacturer(string manufacturer)
        {
            if (string.IsNullOrWhiteSpace(manufacturer))
            {
                throw new ArgumentException("Manufacturer cannot be empty");
            }
        }

        private void ValidateModel(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Model cannot be empty");
            }
        }

        private void ValidateBodyType(string bodyType)
        {
            string[] allowed =
            {

}

            
        private void ValidateRegistrationNumber(string registrationNumber)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
            {
                throw new ArgumentException("Registration number cannot be empty");
            }
        }

        private void ValidatePrice(double price)
        {
            if (price < 0)
            {
                throw new ArgumentException("Price cannot be negative");
            }
        }
    }
}


















