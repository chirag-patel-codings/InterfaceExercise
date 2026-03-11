using System;
using System.Collections.Generic;

namespace InterfaceExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            //TODO Be sure to follow BEST PRACTICES when creating classes and interfaces

            //Now, create objects of your 3 classes and give their members values.
            //Creatively display and organize their values
            
            Car objCar = new Car() { Year = 2016, Make = "Toyota", Model = "Corolla", NoOfWheels = 4, IsConvertible = false, TrunkCapacity = 25.3, CompanyName = "Car Holding Company", YearEstablished = 1995 };
            Truck objTruck = new Truck() { Year = 2017, Make = "Chevrolet", Model = "Silverado", NoOfWheels = 8, BedLength = 2500, TowingCapacity = 13300, CompanyName = "Truck Holding Company", YearEstablished = 1996 };
            SUV objSUV = new SUV() { Year = 2018, Make = "Honda", Model = "CR-V", NoOfWheels = 6, HasThirdRowSeating = true, SeatingConfiguration = "2-3-3", CompanyName = "SUV Holding Company", YearEstablished = 1997 };


            var vehicles = new List<IVehicle>() { objCar, objTruck, objSUV };
            
            // Because all the three classes 'Car', 'Truck' and 'SUV' are implemenenting the interface 'IVehicle' which is extended by 'ICompany',
            // all the members from both the interfaces are available to their classes' constructors (due to inheritance), and in all classes, 
            // the 'DisplayDetails' function's parameter of type 'IVehicle' (or even 'ICompany'), all the objects can be passed with all of their values.

            foreach(var vehicle in vehicles)
            {
                vehicle.DisplayDetails(vehicle);
            }

            //In order to also interpolate values from ICompany, research how to extend interfaces. - COMPLETED
            // With the extended interfaces, the extending interface duplication, in their deriving classes, does not require duplication of the extending interface members.
            // Interfaces can also have extension methods (same as regular classes) through a static class.
            
        }
    }
}
