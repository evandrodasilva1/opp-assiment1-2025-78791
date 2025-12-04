using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace evandro_opp_assiment1_2025_78791
{
    internal class RentalCarTests
    {
    }
}

 RentalCarTests.cs(in Unit Test project)

using Microsoft.VisualStudio.TestTools.UnitTesting;
            using OopAssignment.Domain;
            using System;

namespace OopAssignment.Tests
{
    [TestClass]
    public class RentalCarTests
    {
        [TestMethod]
        public void Borrow_WhenNotBorrowed_SetsBorrowedTrue()
        {
            var car = new RentalCar("Toyota", "Corolla", "Saloon", "123", 40.0, false);

            car.Borrow();

            Assert.IsTrue(car.Borrowed);
        }

        [TestMethod]
        public void Borrow_WhenAlreadyBorrowed_DoesNotChangeState()
        {
            var car = new RentalCar("Toyota", "Corolla", "Saloon", "123", 40.0, true);

            car.Borrow();

            Assert.IsTrue(car.Borrowed);
        }

        [TestMethod]
        public void ReturnRentalCar_SetsBorrowedFalse()
        {
            var car = new RentalCar("Toyota", "Corolla", "Saloon", "123", 40.0, true);

            car.ReturnRentalCar();

            Assert.IsFalse(car.Borrowed);
        }

        [TestMethod]
        public void ChangePrice_UpdatesPrice()
        {
            var car = new RentalCar("Toyota", "Corolla", "Saloon", "123", 40.0, false);

            car.ChangePrice(55.5);

            Assert.AreEqual(55.5, car.Price, 0.001);
        }

        [TestMethod]
        public void CheckPrice_ReturnsCurrentPrice()
        {
            var car = new RentalCar("Toyota", "Corolla", "Saloon", "123", 70.0, false);

            double price = car.CheckPrice();

            Assert.AreEqual(70.0, price, 0.001);
        }

        [TestMethod]
        public void CheckBorrowed_ReturnsCurrentStatus()
        {
            var car = new RentalCar("Toyota", "Corolla", "Saloon", "123", 40.0, true);

            bool status = car.CheckBorrowed();

            Assert.IsTrue(status);
        }