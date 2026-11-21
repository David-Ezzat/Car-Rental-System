using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.Vehicles {
    /// <summary>
    /// Represents the operational states of a vehicle in the fleet.
    /// </summary>
    internal enum VehicleStatus {

        Available, // Default status for newly registered vehicles

        Rented,

        UnderMaintenance 

    }
}
