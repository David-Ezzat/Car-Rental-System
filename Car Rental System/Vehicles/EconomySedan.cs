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
        public const decimal LowFuelPenalty = 300m;
        #endregion

        #region Constructor
        public EconomySedan(string plateNumber, string model, int yearOfManufacture, decimal baseRentalPrice, double currentOdometer, double fuelLevel)
            : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            FuelLevel = fuelLevel;
        }
        #endregion

        #region Methods
        public override string ToString() {
            return $"{base.ToString()} - " +
                $"Fuel level: {FuelLevel}";
        }

        public override decimal CalculateInitialCost(int agreedRentalDays) {
            return agreedRentalDays * BaseRentalPrice;
        }

        public override decimal CalculateReturnPenalty(int agreedRentalDays, double odometerReadingAtPickup, double odometerReadingAtReturn, double? fuelLevelAtPickup = null, double? fuelLevelAtReturn = null) {
            if (fuelLevelAtPickup is null || fuelLevelAtReturn is null)
                throw new ArgumentNullException(nameof(fuelLevelAtReturn), "Fuel level at pickup and return cannot be null.");
            if (fuelLevelAtReturn < fuelLevelAtPickup) return LowFuelPenalty;
            else return 0m;
        }
        #endregion
    }
}