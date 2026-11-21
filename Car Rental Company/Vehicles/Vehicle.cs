using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_Company.Vehicles {
    internal abstract class Vehicle {
        #region Properities & Attributes
        public string PlateNumber { get; } // get only so that it can't be changed
        public string Model { get;  } // get only because of the same reason

        public int YearOfManufacture { get; } // get only 

        private double baseRentalPrice;
        public double BaseRentalPrice {
            get { return baseRentalPrice; }
            set {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Rent Price MUST be bigger than 0");
                baseRentalPrice = value;
            }
        }

        private double currentOdometer;
        public double CurrentOdometer {
            get { return currentOdometer; }
            set {
                if (value < currentOdometer)
                    throw new ArgumentOutOfRangeException(nameof(value), "Current reading cannot be less than the previous readings");
                
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Current reading cannot be less than 0");
                currentOdometer = value;
            }

        }

        public VehicleStatus Status { get; private set; }

        #endregion

        #region Constructors
        public Vehicle(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer) {
            PlateNumber = plateNumber;
            Model = model;
            YearOfManufacture = yearOfManufacture;
            BaseRentalPrice = baseRentalPrice;
            CurrentOdometer = currentOdometer; // no exception because the value of the currentOdometer is default [0] so any valid param will be bigger than or equal to 0

        } 
        #endregion

    }
}
