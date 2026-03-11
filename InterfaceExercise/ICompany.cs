using System;

namespace InterfaceExercise;

// Create 2 Interfaces called IVehicle & ICompany
public interface ICompany
{

    // Create 2 members that are specific to each every company (regardless of vehicle type.)
    public string CompanyName { get; set; }     // Default values can't be initialized here
    public int YearEstablished { get; set; }

}
