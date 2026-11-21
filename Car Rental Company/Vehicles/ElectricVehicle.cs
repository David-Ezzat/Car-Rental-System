using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_Company.Vehicles {
    internal class ElectricVehicle : Vehicle{

        #region Attributes & Proprieties
        public double BatteryCapacity { get; set; } // in (kWh)

        public const double BatteryChargingFee =  200;

        public const int DiscountThresholdDays  = 7;

        public const double LongTermDiscountRate = 0.1;
        #endregion

        #region Constructor
        public ElectricVehicle(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer, double batteryCapacity) : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            BatteryCapacity = batteryCapacity;
        } 
        #endregion
    }
}
