using System;
using System.Collections.Generic;
using Car_Rental_System.Clients;
using Car_Rental_System.Management;
using Car_Rental_System.RentalContracts;
using Car_Rental_System.Vehicles;

namespace Car_Rental_System {
    internal class Program {
        static void Main(string[] args) {
            RentalManager manager = new RentalManager();
            SeedInitialData(manager);

            while (true) {
                PrintMainMenu();
                string? choice = Console.ReadLine()?.Trim();

                if (choice == "0") {
                    Console.WriteLine("\nExiting Car Rental System. Goodbye!");
                    break;
                }

                try {
                    Console.WriteLine();
                    switch (choice) {
                        case "1":
                            HandleAddVehicle(manager);
                            break;
                        case "2":
                            HandleRegisterClient(manager);
                            break;
                        case "3":
                            HandleOpenContract(manager);
                            break;
                        case "4":
                            HandleCloseContract(manager);
                            break;
                        case "5":
                            HandleCancelContract(manager);
                            break;
                        case "6":
                            HandleSendToMaintenance(manager);
                            break;
                        case "7":
                            HandleCompleteMaintenance(manager);
                            break;
                        case "8":
                            HandleVehicleReports(manager);
                            break;
                        case "9":
                            HandleClientReports(manager);
                            break;
                        case "10":
                            HandleContractReports(manager);
                            break;
                        case "11":
                            HandleRevenueReport(manager);
                            break;
                        default:
                            PrintError("Invalid option. Please choose a number from the menu.");
                            break;
                    }
                }
                catch (Exception ex) {
                    PrintError(ex.Message);
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey(true);
            }
        }

        #region Menu & Seed Data
        private static void PrintMainMenu() {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("         CAR RENTAL MANAGEMENT SYSTEM         ");
            Console.WriteLine("==============================================");
            Console.WriteLine(" [1]  Add New Vehicle");
            Console.WriteLine(" [2]  Register New Client");
            Console.WriteLine(" [3]  Open Rental Contract");
            Console.WriteLine(" [4]  Close Rental Contract (Return Vehicle)");
            Console.WriteLine(" [5]  Cancel Rental Contract");
            Console.WriteLine(" [6]  Send Vehicle to Maintenance");
            Console.WriteLine(" [7]  Complete Vehicle Maintenance");
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine(" [8]  Fleet Reports (All / By Status)");
            Console.WriteLine(" [9]  Client List & Contract History");
            Console.WriteLine(" [10] Contracts Report (Active / All)");
            Console.WriteLine(" [11] Total Realized Revenue");
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine(" [0]  Exit");
            Console.WriteLine("==============================================");
            Console.Write("Select an option: ");
        }

        private static void SeedInitialData(RentalManager manager) {
            manager.AddVehicle(new EconomySedan("EG-101", "Toyota Corolla", 2024, 800, 15000, 100));
            manager.AddVehicle(new SUV("EG-202", "Kia Sportage", 2025, 1300, 8000, 250, 5));
            manager.AddVehicle(new ElectricVehicle("EG-303", "Tesla Model 3", 2025, 1600, 5000, 75));

            manager.RegisterClient(new IndividualClient("Ahmed Ali", "+201012345678", "LIC-1001"));
            manager.RegisterClient(new VIPClient("Sara Mohamed", "+201198765432", "LIC-2002"));
        }
        #endregion

        #region Operation Handlers
        private static void HandleAddVehicle(RentalManager manager) {
            Console.WriteLine("--- Add New Vehicle ---");
            Console.WriteLine("Vehicle Type: [1] Economy Sedan  [2] SUV  [3] Electric Vehicle");
            int type = ReadInt("Choose vehicle type: ");

            string plate = ReadNonEmptyString("Plate Number: ");
            string model = ReadNonEmptyString("Model (e.g., Toyota Corolla): ");
            int year = ReadInt("Year of Manufacture: ");
            decimal dailyRate = ReadDecimal("Base Daily Rental Price: ");
            double odometer = ReadDouble("Current Odometer (km): ");

            Vehicle vehicle = type switch
            {
                1 => new EconomySedan(
                    plate, model, year, dailyRate, odometer,
                    ReadDouble("Fuel Level (0 - 100%): ")
                ),
                2 => new SUV(
                    plate, model, year, dailyRate, odometer,
                    ReadDouble("Daily Kilometer Limit: "),
                    ReadDecimal("Cost per Additional Kilometer: ")
                ),
                3 => new ElectricVehicle(
                    plate, model, year, dailyRate, odometer,
                    ReadDouble("Battery Capacity (kWh): ")
                ),
                _ => throw new ArgumentException("Invalid vehicle type selected.")
            };

            manager.AddVehicle(vehicle);
            PrintSuccess($"Vehicle '{vehicle.PlateNumber}' ({vehicle.Model}) added successfully!");
        }

        private static void HandleRegisterClient(RentalManager manager) {
            Console.WriteLine("--- Register New Client ---");
            Console.WriteLine("Client Type: [1] Individual  [2] VIP");
            int type = ReadInt("Choose client type: ");

            string name = ReadNonEmptyString("Full Name: ");
            string phone = ReadNonEmptyString("Phone Number (+20 followed by 10 digits): ");
            string license = ReadNonEmptyString("Driver License Number: ");

            Client client = type switch
            {
                1 => new IndividualClient(name, phone, license),
                2 => new VIPClient(name, phone, license),
                _ => throw new ArgumentException("Invalid client type selected.")
            };

            manager.RegisterClient(client);
            PrintSuccess($"Client '{client.FullName}' registered successfully with ID: {client.Id}");
        }

        private static void HandleOpenContract(RentalManager manager) {
            Console.WriteLine("--- Open Rental Contract ---");
            int clientId = ReadInt("Client ID: ");
            string plate = ReadNonEmptyString("Vehicle Plate Number: ");
            int days = ReadInt("Agreed Rental Days: ");

            RentalContract contract = manager.OpenContract(clientId, plate, days);
            PrintSuccess($"Contract #{contract.Id} opened successfully!");
            Console.WriteLine(contract);
        }

        private static void HandleCloseContract(RentalManager manager) {
            Console.WriteLine("--- Close Rental Contract ---");
            int contractId = ReadInt("Contract ID: ");
            int actualDays = ReadInt("Actual Rental Days: ");
            double returnOdometer = ReadDouble("Odometer Reading at Return (km): ");
            double? fuelLevel = ReadNullableDouble("Fuel Level at Return % (required for Economy Sedan, press Enter to skip otherwise): ");

            manager.CloseContract(contractId, actualDays, returnOdometer, fuelLevel);
            PrintSuccess($"Contract #{contractId} closed and settled successfully!");
        }

        private static void HandleCancelContract(RentalManager manager) {
            Console.WriteLine("--- Cancel Rental Contract ---");
            int contractId = ReadInt("Contract ID: ");

            manager.CancelContract(contractId);
            PrintSuccess($"Contract #{contractId} cancelled and vehicle released.");
        }

        private static void HandleSendToMaintenance(RentalManager manager) {
            Console.WriteLine("--- Send Vehicle to Maintenance ---");
            string plate = ReadNonEmptyString("Vehicle Plate Number: ");

            manager.MarkVehicleUnderMaintenance(plate);
            PrintSuccess($"Vehicle '{plate}' is now under maintenance.");
        }

        private static void HandleCompleteMaintenance(RentalManager manager) {
            Console.WriteLine("--- Complete Vehicle Maintenance ---");
            string plate = ReadNonEmptyString("Vehicle Plate Number: ");

            manager.CompleteVehicleMaintenance(plate);
            PrintSuccess($"Vehicle '{plate}' maintenance completed and is now available.");
        }
        #endregion

        #region Report Handlers
        private static void HandleVehicleReports(RentalManager manager) {
            Console.WriteLine("--- Fleet Reports ---");
            Console.WriteLine($"Total Vehicles: {manager.TotalVehicles}");
            Console.WriteLine("[1] All Vehicles  [2] Available  [3] Rented  [4] Under Maintenance");
            int filter = ReadInt("Select filter: ");

            IReadOnlyList<Vehicle> list = filter switch
            {
                1 => manager.Vehicles,
                2 => manager.GetVehiclesByStatus(VehicleStatus.Available),
                3 => manager.GetVehiclesByStatus(VehicleStatus.Rented),
                4 => manager.GetVehiclesByStatus(VehicleStatus.UnderMaintenance),
                _ => throw new ArgumentException("Invalid filter option.")
            };

            if (list.Count == 0) {
                Console.WriteLine("No vehicles found matching this criteria.");
                return;
            }

            foreach (Vehicle vehicle in list) {
                Console.WriteLine(vehicle);
                Console.WriteLine("----------------------------------------------");
            }
        }

        private static void HandleClientReports(RentalManager manager) {
            Console.WriteLine("--- Clients & Contract History ---");
            Console.WriteLine($"Total Clients: {manager.TotalClients}");
            if (manager.Clients.Count == 0) {
                Console.WriteLine("No clients registered yet.");
                return;
            }

            foreach (Client client in manager.Clients) {
                Console.WriteLine(client);
            }

            Console.Write("\nEnter a Client ID to view their contracts (or press Enter to skip): ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                return;

            if (!int.TryParse(input, out int clientId))
                throw new FormatException("Invalid Client ID format.");

            List<RentalContract> clientContracts = manager.GetClientContracts(clientId);
            if (clientContracts.Count == 0) {
                Console.WriteLine("This client has no rental contracts yet.");
                return;
            }

            Console.WriteLine($"\nContracts for Client #{clientId}:");
            foreach (RentalContract contract in clientContracts) {
                Console.WriteLine(contract);
                Console.WriteLine("----------------------------------------------");
            }
        }

        private static void HandleContractReports(RentalManager manager) {
            Console.WriteLine("--- Contracts Report ---");
            Console.WriteLine($"Total Contracts: {manager.TotalContracts}");
            Console.WriteLine("[1] Active Contracts Only  [2] All Contracts");
            int filter = ReadInt("Select filter: ");

            IReadOnlyList<RentalContract> list = filter switch
            {
                1 => manager.GetActiveContracts(),
                2 => manager.Contracts,
                _ => throw new ArgumentException("Invalid filter option.")
            };

            if (list.Count == 0) {
                Console.WriteLine("No contracts found.");
                return;
            }

            foreach (RentalContract contract in list) {
                Console.WriteLine(contract);
                Console.WriteLine("----------------------------------------------");
            }
        }

        private static void HandleRevenueReport(RentalManager manager) {
            Console.WriteLine("--- Financial Summary ---");
            decimal totalRevenue = manager.CalculateTotalRevenue();
            Console.WriteLine($"Total Completed Contracts Revenue: {totalRevenue:N2} EGP");
        }
        #endregion

        #region Input & Console Helpers
        private static string ReadNonEmptyString(string prompt) {
            while (true) {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input))
                    return input;

                PrintError("Input cannot be empty. Please try again.");
            }
        }

        private static int ReadInt(string prompt) {
            while (true) {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                PrintError("Please enter a valid integer number.");
            }
        }

        private static double ReadDouble(string prompt) {
            while (true) {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double value))
                    return value;

                PrintError("Please enter a valid numeric value.");
            }
        }

        private static decimal ReadDecimal(string prompt) {
            while (true) {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;

                PrintError("Please enter a valid numeric value.");
            }
        }

        private static double? ReadNullableDouble(string prompt) {
            while (true) {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input))
                    return null;

                if (double.TryParse(input, out double value))
                    return value;

                PrintError("Please enter a valid number or press Enter to skip.");
            }
        }

        private static void PrintSuccess(string message) {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Success]: {message}");
            Console.ResetColor();
        }

        private static void PrintError(string message) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Error]: {message}");
            Console.ResetColor();
        }
        #endregion
    }
}