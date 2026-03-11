using System;
using System.Diagnostics.Contracts;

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
    // Create a stubbed out method called DisplayDetails in your IVehicle interface.
    public void DisplayDetails(IVehicle insObject); // 'IVehicle' would allow any/every implementing class.

}
