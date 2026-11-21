using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.Vehicles {
    /// <summary>
    /// Represents the base entity for all rentable vehicles in the fleet.
    /// </summary>
    internal abstract class Vehicle {
        #region Attributes & Properties
        public string PlateNumber { get; }
        public string Model { get;  } 

        public int YearOfManufacture { get; } 

        private double baseRentalPrice;
        public double BaseRentalPrice {
            get { return baseRentalPrice; }
            set {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Base daily rental price must be greater than 0.");
                baseRentalPrice = value;
            }
        }

        private double currentOdometer;
        public double CurrentOdometer {
            get { return currentOdometer; }
            set {
                if (value < currentOdometer)
                    throw new ArgumentOutOfRangeException(nameof(value), "New odometer reading cannot be less than the current reading.");
                
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Odometer reading cannot be negative.");
                currentOdometer = value;
            }

        }

        public VehicleStatus Status { get; private set; }

        #endregion

        #region Constructors
        protected Vehicle(string plateNumber, string model, int yearOfManufacture, double baseRentalPrice, double currentOdometer) {
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Plate number cannot be empty or whitespace.", nameof(plateNumber));

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Vehicle model cannot be empty or whitespace.", nameof(model));

            PlateNumber = plateNumber;
            Model = model;
            YearOfManufacture = yearOfManufacture;
            BaseRentalPrice = baseRentalPrice;
            // Backing field defaults to 0, so any initial reading >= 0 passes validation.
            CurrentOdometer = currentOdometer;

        } 
        #endregion

    }
}
