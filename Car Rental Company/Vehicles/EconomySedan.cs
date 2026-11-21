using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_Company.Vehicles {
    internal class EconomySedan : Vehicle {
        #region Attributes & Properities
        private double fuelLevel;

        public double FuelLevel {
            get { return fuelLevel; }
            set {
                if (value > 100 || value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Fuel level must be a number from 0 to 100");
                fuelLevel = value;
            }
        }
        public const double LowFuelPenalty = 300;
        #endregion

        #region Constructor
        public EconomySedan(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer, double fuelLevel) : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            FuelLevel = fuelLevel;
        }
        #endregion

    }
}
