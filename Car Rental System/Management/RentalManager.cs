using System;
using System.Collections.Generic;
using Car_Rental_System.Clients;
using Car_Rental_System.RentalContracts;
using Car_Rental_System.Vehicles;

namespace Car_Rental_System.Management {
    /// <summary>
    /// Coordinates fleet inventory, client registration, rental contract lifecycles, maintenance workflows, and system reports.
    /// </summary>
    internal class RentalManager {
        #region Attributes & Properties
        private readonly List<Vehicle> vehicles = new List<Vehicle>();
        private readonly List<Client> clients = new List<Client>();
        private readonly List<RentalContract> contracts = new List<RentalContract>();

        public IReadOnlyList<Vehicle> Vehicles => vehicles.AsReadOnly();
        public IReadOnlyList<Client> Clients => clients.AsReadOnly();
        public IReadOnlyList<RentalContract> Contracts => contracts.AsReadOnly();

        public int TotalVehicles => vehicles.Count;
        public int TotalClients => clients.Count;
        public int TotalContracts => contracts.Count;
        #endregion

        #region Fleet & Client Management
        /// <summary>
        /// Registers a new vehicle in the fleet after verifying its plate number is unique.
        /// </summary>
        public Vehicle AddVehicle(Vehicle vehicle) {
            if (vehicle is null)
                throw new ArgumentNullException(nameof(vehicle), "Vehicle cannot be null.");

            if (vehicles.Exists(v => string.Equals(v.PlateNumber, vehicle.PlateNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A vehicle with plate number '{vehicle.PlateNumber}' already exists in the fleet.");

            vehicles.Add(vehicle);
            return vehicle;
        }

        /// <summary>
        /// Registers a new client in the system after verifying their driver license number is unique.
        /// </summary>
        public Client RegisterClient(Client client) {
            if (client is null)
                throw new ArgumentNullException(nameof(client), "Client cannot be null.");

            if (clients.Exists(c => string.Equals(c.DriverLicenseNumber, client.DriverLicenseNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A client with license number '{client.DriverLicenseNumber}' already exists in the system.");

            clients.Add(client);
            return client;
        }
        #endregion

        #region Contract Management
        /// <summary>
        /// Opens a new rental contract linking an existing client and an available vehicle.
        /// </summary>
        public RentalContract OpenContract(int clientId, string vehiclePlateNumber, int agreedRentalDays) {
            Client client = FindClientById(clientId);
            Vehicle vehicle = FindVehicleByPlate(vehiclePlateNumber);

            RentalContract contract = new RentalContract(client, vehicle, agreedRentalDays);
            contracts.Add(contract);
            return contract;
        }

        /// <summary>
        /// Closes an active contract upon vehicle return and calculates final settlement charges.
        /// </summary>
        public void CloseContract(int contractId, int actualReturnDays, double odometerReadingAtReturn, double? fuelLevelAtReturn = null) {
            RentalContract contract = FindContractById(contractId);
            contract.CloseContract(actualReturnDays, odometerReadingAtReturn, fuelLevelAtReturn);
        }

        /// <summary>
        /// Cancels an active rental contract and releases the assigned vehicle.
        /// </summary>
        public void CancelContract(int contractId) {
            RentalContract contract = FindContractById(contractId);
            contract.CancelContract();
        }
        #endregion

        #region Maintenance Management
        /// <summary>
        /// Sends an available vehicle to maintenance by its plate number.
        /// </summary>
        public void MarkVehicleUnderMaintenance(string plateNumber) {
            Vehicle vehicle = FindVehicleByPlate(plateNumber);
            vehicle.MarkUnderMaintenance();
        }

        /// <summary>
        /// Marks a vehicle under maintenance as available again for rental.
        /// </summary>
        public void CompleteVehicleMaintenance(string plateNumber) {
            Vehicle vehicle = FindVehicleByPlate(plateNumber);
            if (vehicle.Status != VehicleStatus.UnderMaintenance)
                throw new InvalidOperationException($"Vehicle '{plateNumber}' is currently {vehicle.Status} and not under maintenance.");

            vehicle.MarkAvailable();
        }
        #endregion

        #region Reporting Methods
        /// <summary>
        /// Retrieves all vehicles currently available for rental.
        /// </summary>
        public List<Vehicle> GetAvailableVehicles() {
            return vehicles.FindAll(v => v.Status == VehicleStatus.Available);
        }

        /// <summary>
        /// Retrieves all vehicles matching the specified operational status.
        /// </summary>
        public List<Vehicle> GetVehiclesByStatus(VehicleStatus status) {
            return vehicles.FindAll(v => v.Status == status);
        }

        /// <summary>
        /// Retrieves all currently active rental contracts.
        /// </summary>
        public List<RentalContract> GetActiveContracts() {
            return contracts.FindAll(c => c.Status == ContractStatus.Active);
        }

        /// <summary>
        /// Retrieves the full contract history for a specific client.
        /// </summary>
        public List<RentalContract> GetClientContracts(int clientId) {
            FindClientById(clientId);
            return contracts.FindAll(c => c.Client.Id == clientId);
        }

        /// <summary>
        /// Calculates the total realized revenue from all completed contracts.
        /// </summary>
        public decimal CalculateTotalRevenue() {
            decimal totalRevenue = 0m;
            foreach (var contract in contracts) {
                if (contract.Status == ContractStatus.Completed) {
                    totalRevenue += contract.FinalCost ?? 0.0m;
                }
            }
            return totalRevenue;
        }
        #endregion

        #region Private Lookup Helpers
        private Client FindClientById(int clientId) {
            Client? client = clients.Find(c => c.Id == clientId);
            if (client is null)
                throw new KeyNotFoundException($"No client found with ID {clientId}.");
            return client;
        }

        private Vehicle FindVehicleByPlate(string plateNumber) {
            Vehicle? vehicle = vehicles.Find(v => string.Equals(v.PlateNumber, plateNumber, StringComparison.OrdinalIgnoreCase));
            if (vehicle is null)
                throw new KeyNotFoundException($"No vehicle found with plate number '{plateNumber}'.");
            return vehicle;
        }

        private RentalContract FindContractById(int contractId) {
            RentalContract? contract = contracts.Find(c => c.Id == contractId);
            if (contract is null)
                throw new KeyNotFoundException($"No rental contract found with ID {contractId}.");
            return contract;
        }
        #endregion
    }
}