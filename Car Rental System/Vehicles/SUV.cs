using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.Vehicles {
    /// <summary>
    /// Represents a Sport Utility Vehicle (SUV) with daily mileage limits and off-road insurance.
    /// </summary>
    internal class SUV : Vehicle {
        #region Attributes & Properties
        private double dailyKilometerLimit;
        public double DailyKilometerLimit {
            get { return dailyKilometerLimit; }
            set {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Daily kilometer limit must be greater than 0.");
                dailyKilometerLimit = value;
            }
        }

        private double costPerAdditionalKilometer;
        public double CostPerAdditionalKilometer {
            get { return costPerAdditionalKilometer; }
            set {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Cost per additional kilometer must be greater than 0.");
                costPerAdditionalKilometer = value;
            }
        }

        // Mandatory off-road insurance fee charged per agreed rental day.
        public const double DailyOffRoadInsuranceFee = 150;
        #endregion

        #region Constructor
        public SUV(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer, double dailyKilometerLimit, double costPerAdditionalKilometer)
            : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            DailyKilometerLimit = dailyKilometerLimit;
            CostPerAdditionalKilometer = costPerAdditionalKilometer;
        }
        #endregion

        #region Methods
        public override string ToString() {
            return $"{base.ToString()} - " +
                $"Daily kilometer limit: {DailyKilometerLimit} - " +
                $"Cost per additional kilometer: {CostPerAdditionalKilometer}";
        }

        public override double CalculateInitialCost(int agreedRentalDays) {
            return agreedRentalDays * (BaseRentalPrice + DailyOffRoadInsuranceFee);
        }

        public override double CalculateReturnPenalty(int agreedRentalDays, double odometerReadingAtPickup, double odometerReadingAtReturn, double? fuelLevelAtPickup = null, double? fuelLevelAtReturn = null) {
            double allowedKilometers = agreedRentalDays * DailyKilometerLimit;
            double traveledKilometers = odometerReadingAtReturn - odometerReadingAtPickup;
            if (traveledKilometers > allowedKilometers)
                return (traveledKilometers - allowedKilometers) * CostPerAdditionalKilometer;
            else
                return 0;
        }
        #endregion
    }
}