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
        public string Model { get; }

        public int YearOfManufacture { get; }

        private decimal baseRentalPrice;
        public decimal BaseRentalPrice {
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
        protected Vehicle(string plateNumber, string model, int yearOfManufacture, decimal baseRentalPrice, double currentOdometer) {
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

        #region Methods
        public override string ToString() {
            return $"Plate number: {PlateNumber} - " +
                $"Model: {Model} - " +
                $"Year of manufacture: {YearOfManufacture} - " +
                $"Rental price: {BaseRentalPrice} - " +
                $"Odometer readings: {currentOdometer} - " +
                $"Status: {Status}";
        }

        /// <summary>
        /// Calculates the initial rental cost including category-specific fees and duration discounts.
        /// </summary>
        public abstract decimal CalculateInitialCost(int agreedRentalDays);

        /// <summary>
        /// Calculates category-specific penalties incurred upon vehicle return.
        /// </summary>
        public abstract decimal CalculateReturnPenalty(int agreedRentalDays, double odometerReadingAtPickup, double odometerReadingAtReturn, double? fuelLevelAtPickup = null, double? fuelLevelAtReturn = null);

        /// <summary>
        /// Marks the vehicle as available for rent.
        /// </summary>
        public void MarkAvailable() {
            Status = VehicleStatus.Available;
        }

        /// <summary>
        /// Marks an available vehicle as currently rented.
        /// </summary>
        public void MarkRented() {
            if (Status != VehicleStatus.Available)
                throw new InvalidOperationException($"Cannot rent a vehicle that is currently {Status}.");
            Status = VehicleStatus.Rented;
        }

        /// <summary>
        /// Sends an available vehicle to maintenance.
        /// </summary>
        public void MarkUnderMaintenance() {
            if (Status != VehicleStatus.Available)
                throw new InvalidOperationException($"Cannot maintain a vehicle that is currently {Status}.");
            Status = VehicleStatus.UnderMaintenance;
        }
        #endregion
    }
}