using System;

namespace InterfaceExercise;

// Create 3 classes called Car , Truck , & SUV
// Set each class to inherit from both IVehicle and ICompany and implement their members.- NOT REQUIRED as 'IVehicle' is extended by 'ICompany'
public class Car: IVehicle
{
    
    // ICompany interface members
    public string CompanyName { get; set; }
    public int YearEstablished { get; set; }
    
    // IVehicle interface members
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int NoOfWheels { get; set; }

    // Create 2 members that are specific to each class
    public bool IsConvertible { get; set; } = true;
    public double TrunkCapacity { get; set; }     // Cubic foot

    /*
    // Implement the stubbed out method in the derived classes.
    public void DisplayDetails(IVehicle insObject)
    {
        
        // Accessing the object details through System.Type class and System.Reflection.PropertyInfo[] array
        var carProperties = typeof(Car).GetProperties();
        foreach(var carProperty in carProperties)
        {
            Console.WriteLine($"{carProperty.Name}: {carProperty.GetValue(insObject)}");
        }
        Console.WriteLine("-------------------------------------");
    }
    */
}
