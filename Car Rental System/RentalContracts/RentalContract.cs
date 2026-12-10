using Car_Rental_System.Clients;
using Car_Rental_System.Vehicles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.RentalContracts {
    /// <summary>
    /// Represents a rental agreement linking a client to a vehicle, tracking lifecycle status, costs, and penalties.
    /// </summary>
    internal class RentalContract {
        #region Attributes & Properties
        public Client Client { get; }

        public Vehicle Vehicle { get; }

        private static int idCounter = 0;
        public int Id { get; }

        private int agreedRentalDays;
        public int AgreedRentalDays {
            get { return agreedRentalDays; }
            private set {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(nameof(AgreedRentalDays), "Agreed rental days must be at least 1.");
                agreedRentalDays = value;
            }
        }
        public int? ActualRentalDays { get; private set; } = null;

        public double OdometerReadingAtPickup { get; }
        public double? OdometerReadingAtReturn { get; private set; } = null;

        public double? FuelLevelAtPickup { get; }
        public double? FuelLevelAtReturn { get; private set; }

        public decimal InitialCost { get; }
        public decimal? FinalCost { get; private set; } = null;

        public ContractStatus Status { get; private set; }
        #endregion

        #region Constructor
        public RentalContract(Client client, Vehicle vehicle, int agreedRentalDays) {
            ArgumentNullException.ThrowIfNull(client);
            ArgumentNullException.ThrowIfNull(vehicle);

            if (!client.CanRentMore)
                throw new ArgumentException($"Client '{client.FullName}' has reached the maximum limit of {client.MaxVehiclesAllowed} active rental(s).", nameof(client));

            if (vehicle.Status != VehicleStatus.Available)
                throw new ArgumentException($"Vehicle '{vehicle.PlateNumber}' is currently {vehicle.Status} and cannot be rented.", nameof(vehicle));

            // Initialize contract state and update vehicle and client status after all validations succeed.
            Client = client;
            Vehicle = vehicle;
            AgreedRentalDays = agreedRentalDays;
            Status = ContractStatus.Active;
            InitialCost = vehicle.CalculateInitialCost(AgreedRentalDays) * (1m - client.DiscountRate);
            Vehicle.MarkRented();
            OdometerReadingAtPickup = Vehicle.CurrentOdometer;
            Client.IncreaseRentalCount();
            Id = ++idCounter;
            if (Vehicle is EconomySedan sedan)
                FuelLevelAtPickup = sedan.FuelLevel;
        }
        #endregion

        #region Methods
        public override string ToString() {
            return "================ Contract Details ================\n" +
                $"Contract Id {Id}\n" +
                $"Client: {Client.ToString()}\n" +
                $"Vehicle: {Vehicle.ToString()}\n" +
                $"Agreed rental days: {AgreedRentalDays}\n" +
                $"Actual rental days: {ActualRentalDays}\n" +
                $"Initial Cost: {InitialCost}\n" +
                $"Final Cost: {FinalCost}\n" +
                $"Odometer reading at pickup: {OdometerReadingAtPickup}\n" +
                $"Odometer reading at return: {OdometerReadingAtReturn}\n" +
                $"Status: {Status}\n" +
                (Status == ContractStatus.Completed ? $"Net Settlement: {FinalCost - Client.SecurityDeposit}\n" : "");
        }

        /// <summary>
        /// Calculates the late return penalty charged at double the base daily rental rate per extra day.
        /// </summary>
        private decimal CalculateLatePenalty(int actualRentalDays) {
            if (actualRentalDays <= AgreedRentalDays)
                return 0m;
            return (actualRentalDays - AgreedRentalDays) * Vehicle.BaseRentalPrice * 2m;
        }

        /// <summary>
        /// Completes an active contract upon vehicle return, calculates final settlement costs, and releases the vehicle.
        /// </summary>
        public void CloseContract(int actualRentalDays, double odometerReadingAtReturn, double? fuelLevelAtReturn = null) {
            if (Status != ContractStatus.Active)
                throw new InvalidOperationException("Cannot close a non-active contract.");

            if (actualRentalDays < 1)
                throw new ArgumentException("Actual rental days must be at least 1.", nameof(actualRentalDays));

            if (odometerReadingAtReturn < OdometerReadingAtPickup)
                throw new ArgumentException("Odometer reading at return cannot be less than pickup reading.", nameof(odometerReadingAtReturn));

            if (Vehicle is EconomySedan sedan) {
                if (fuelLevelAtReturn is null)
                    throw new ArgumentNullException(nameof(fuelLevelAtReturn), "Fuel level at return is required for an economy sedan.");

                // Validate and update sedan fuel level first before mutating contract state.
                sedan.FuelLevel = fuelLevelAtReturn.Value;
                FuelLevelAtReturn = fuelLevelAtReturn;
            }

            // Calculate late and category-specific return penalties.
            decimal latePenalty = CalculateLatePenalty(actualRentalDays);
            decimal returnPenalty = Vehicle.CalculateReturnPenalty(AgreedRentalDays, OdometerReadingAtPickup, odometerReadingAtReturn, FuelLevelAtPickup, FuelLevelAtReturn);
            FinalCost = InitialCost + latePenalty + returnPenalty;

            // Update contract, vehicle, and client states.
            ActualRentalDays = actualRentalDays;
            OdometerReadingAtReturn = odometerReadingAtReturn;
            Vehicle.CurrentOdometer = odometerReadingAtReturn;
            Vehicle.MarkAvailable();
            Client.DecreaseRentalCount();

            Status = ContractStatus.Completed;
        }

        /// <summary>
        /// Cancels an active contract without updating odometer readings and releases the vehicle.
        /// </summary>
        public void CancelContract() {
            if (Status != ContractStatus.Active)
                throw new ArgumentException("Cannot cancel a non-active contract.");

            Vehicle.MarkAvailable();
            Client.DecreaseRentalCount();
            Status = ContractStatus.Cancelled;
        }
        #endregion
    }
}