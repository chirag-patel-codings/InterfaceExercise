using System;
using System.Diagnostics.Contracts;
using System.Xml.Schema;

namespace InterfaceExercise;

// Create 2 Interfaces called IVehicle & ICompany
// Extending 'IVehicle' interface with 'ICompany'
public interface IVehicle : ICompany
{
    
    // Create 4 members that Car, Truck, & SUV all have in common.
    public string Make { get; set; }    // Default values can't be initialized here
    public string Model { get; set; }
    public int Year { get; set; }
    public int NoOfWheels { get; set; }

    // Option for displaying values: 
    // Create a stubbed out method called DisplayDetails in your IVehicle interface. - Implemented as Default Interface Method. -- WORKING CORRECTLY
    // 
    /// <summary>
    /// Display all the properties of all the objects that implements the 'IVehicle' interface
    /// This is the Default Method Creation in Interface, which is not recommended practise but done for learning.
    /// </summary>
    /// <param name="insObject">'IVehicle' would allow any/every implementing class.</param>
    public void DisplayDetails(IVehicle insObject) 
    {
        
        // Accessing the object details through System.Type class and System.Reflection.PropertyInfo[] array
        var vehicleProperties = insObject.GetType().GetProperties();
        foreach(var vehicleProperty in vehicleProperties)
        {
            Console.WriteLine($"{vehicleProperty.Name}: {vehicleProperty.GetValue(insObject)}");
        }
        Console.WriteLine("-------------------------------------");
    }
    
}
