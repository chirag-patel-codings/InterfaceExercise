using System;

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

            // Because all the three classes 'Car', 'Truck' and 'SUV' are implemenenting both the interfaces 'IVehicle' and 'ICompany',
            // all the members from both the interfaces are available to their classes' constructors, and in the 'DisplayDetails' function's
            // parameter of type 'IVehicle' (or even if its 'ICompany'), all the objects can be passed with all of their values.
            objCar.DisplayDetails(objCar);
            objTruck.DisplayDetails(objTruck);
            objSUV.DisplayDetails(objSUV);

            //In order to also interpolate values from ICompany, research how to extend interfaces. - NOT REQUIRED HERE AS ALL THE MEMBERS OF IMPLIMENTING CLASSS ARE AVAILABLE.
            // PLEASE CHECK THE 'Research' Branch for "Extended Interface".
            
        }
    }
}
