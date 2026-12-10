using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Car_Rental_System.Clients {
    /// <summary>
    /// Represents the base entity for all registered clients in the rental system.
    /// </summary>
    internal abstract class Client {
        #region Attributes & Properties
        private static int idCounter = 0;

        public int Id { get; private set; }

        private string fullName;
        public string FullName {
            get { return fullName; }
            set {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty or whitespace.", nameof(FullName));
                fullName = value;
             }
           
        }

        private string phoneNumber;
        public string PhoneNumber {
            get {
                return phoneNumber;
            }
            set {
                // Expected format: Egyptian mobile number starting with +20 followed by 10 digits (13 characters total).
                if (value is null)
                    throw new ArgumentNullException(nameof(PhoneNumber), "Phone number cannot be null.");

                if (value.Length >= 3 && value.Substring(0, 3) != "+20")
                    throw new ArgumentException("Phone number must start with +20.", nameof(PhoneNumber));
                
                if (value.Length != 13)
                    throw new ArgumentException("Phone number must be exactly 13 characters long.", nameof(PhoneNumber));
                
                bool allDigits = true;
                for(int i = 1; i < 13; ++i) {
                    if (char.IsDigit(value[i]) == false) allDigits = false;
                }

                if(!allDigits)
                    throw new ArgumentException("Phone number must contain only digits after '+'.", nameof(PhoneNumber));

                phoneNumber = value;
            }
        }

        public string DriverLicenseNumber {get;}

        public int MaxVehiclesAllowed { get; protected set; }

        public int ActiveRentalsCount { get; private set; } = 0;

        public decimal SecurityDeposit { get; protected set; }

        public decimal DiscountRate { get; protected set; }

        public bool CanRentMore => ActiveRentalsCount < MaxVehiclesAllowed;
        #endregion

        #region Constructor
        protected Client(string fullName, string phoneNumber, string driverLicenseNumber) {
            if (string.IsNullOrWhiteSpace(driverLicenseNumber))
                throw new ArgumentException("Driver license number cannot be empty or whitespace.", nameof(DriverLicenseNumber));

            FullName = fullName;
            PhoneNumber = phoneNumber;
            DriverLicenseNumber = driverLicenseNumber;

            // Auto-increment ID only after all input validations succeed.
            Id = ++idCounter;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Increments the active rentals count when a new rental contract is opened.
        /// </summary>
        public void IncreaseRentalCount(){
            if (!CanRentMore)
                throw new InvalidOperationException($"Client '{FullName}' has reached the maximum limit of {MaxVehiclesAllowed} active rental(s).");
            ActiveRentalsCount++;
        }
        /// <summary>
        /// Decrements the active rentals count when an active rental contract is completed or cancelled.
        /// </summary>
        public void DecreaseRentalCount(){
            if (ActiveRentalsCount == 0)
                throw new InvalidOperationException($"Client '{FullName}' has no active rentals to decrease.");
            ActiveRentalsCount--; 
        }

        public override string ToString() {
            return $"Id: {Id} - " +
                $"Full name: {FullName} - " +
                $"Phone number: {PhoneNumber} - " +
                $"Active rentals count: {ActiveRentalsCount} - " +
                $"Can rent more: {CanRentMore}";
        }
        
        #endregion

    }
}
