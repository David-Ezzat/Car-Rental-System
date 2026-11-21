using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_Company.Vehicles {
    internal class SUV : Vehicle{

        #region Attributes & Proprieties
        public double DailyKilometerLimit { get; set; }

        public double CostPerAdditionalKilometer { get; set; }

        public const double DailyOffRoadInsuranceFee = 150;

        #endregion

        #region Constructor
        public SUV(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer, double dailyKilometerLimit, double costPerAdditionalKilometer) : base(plateNumber, model, yearOfManufacture, baseRentalPrice, currentOdometer) {
            DailyKilometerLimit = dailyKilometerLimit;
            CostPerAdditionalKilometer = costPerAdditionalKilometer;
        }
        #endregion

    }
}
