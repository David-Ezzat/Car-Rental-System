using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.Vehicles {
    /// <summary>
    /// Represents an electric vehicle with battery capacity tracking, flat charging fees, and long-term rental discounts.
    /// </summary>
    internal class ElectricVehicle : Vehicle{

        #region Attributes & Properties
        private double batteryCapacity; // Measured in kilowatt-hours (kWh)
        public double BatteryCapacity {
            get { return batteryCapacity; }
            set {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Battery capacity must be greater than 0.");
                batteryCapacity = value;
            }
        }

        // One-time flat battery charging fee applied per rental contract.
        public const double BatteryChargingFee =  200;

        // Minimum rental duration (in days) required to qualify for the long-term discount.
        public const int DiscountThresholdDays  = 7;

        // 10% discount applied to the rental days cost when the rental period meets the threshold.
        public const double LongTermDiscountRate = 0.1;
        #endregion

        #region Constructor
        public ElectricVehicle(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer, double batteryCapacity) : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            BatteryCapacity = batteryCapacity;
        } 
        #endregion
    }
}
