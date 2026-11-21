using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.Vehicles {
    /// <summary>
    /// Represents an economy sedan vehicle with fuel level tracking and refueling penalties.
    /// </summary>
    internal class EconomySedan : Vehicle {

        #region Attributes & Properties
        private double fuelLevel;

        public double FuelLevel {
            get { return fuelLevel; }
            set {
                if (value > 100 || value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Fuel level percentage must be between 0 and 100.");
                fuelLevel = value;
            }
        }

        // Fixed penalty applied if the vehicle is returned with a lower fuel level than at pickup.
        public const double LowFuelPenalty = 300;
        #endregion

        #region Constructor
        public EconomySedan(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer, double fuelLevel) : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            FuelLevel = fuelLevel;
        }
        #endregion

    }
}
