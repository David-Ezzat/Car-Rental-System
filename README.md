# Car Rental Management System

A console-based **Car Rental Management System** built with **C# and .NET**, designed around core **Object-Oriented Programming (OOP)** principles and clean separation of concerns between domain models, business services, and the presentation layer.

---

## Features

- **Fleet Management (`Vehicles`):**
  - Polymorphic vehicle hierarchy (`EconomySedan`, `SUV`, `ElectricVehicle`) inheriting from an abstract `Vehicle` base class.
  - Category-specific initial pricing, duration discounts, and return penalty rules.
  - Operational state tracking (`Available`, `Rented`, `UnderMaintenance`) with strict transition guards.
- **Client Management (`Clients`):**
  - Tiered client accounts (`IndividualClient` and `VIPClient`) inheriting from an abstract `Client` base class.
  - Built-in validation for Egyptian phone numbers (`+20` followed by 10 digits) and unique driver license numbers.
  - Automatic tracking of concurrent active rentals against tier limits.
- **Rental Contract Lifecycle (`RentalContracts`):**
  - Full contract state machine (`Active`, `Completed`, `Cancelled`) with auto-incremented IDs assigned only after all validations pass.
  - Automatic late-return penalty calculation, odometer verification, fuel-level checks, and net deposit settlement.
- **Centralized Service Layer (`Management`):**
  - `RentalManager` coordinates all operations, exposes collections safely via `IReadOnlyList<T>`, and enforces case-insensitive uniqueness on plate numbers and driver licenses.
  - Built-in reporting for fleet availability, active contracts, client contract history, and total realized revenue from completed contracts.
- **Interactive Console UI (`Program.cs`):**
  - Menu-driven CLI pre-loaded with seed data for immediate testing, validated input helpers, and centralized exception handling.

---

## Business Rules Overview

### Client Tiers
| Tier | Max Active Rentals | Security Deposit | Contract Discount |
| :--- | :---: | :---: | :---: |
| **Individual** | 1 vehicle | 2,000 EGP | 0% |
| **VIP / Corporate** | 3 vehicles | 0 EGP (Exempt) | 15% |

### Vehicle Categories & Pricing
| Category | Initial Cost Formula | Return Penalty Rules |
| :--- | :--- | :--- |
| **Economy Sedan** | `Days × BaseRate` | **300 EGP** flat penalty if returned with lower fuel level than pickup |
| **SUV** | `Days × (BaseRate + 150 EGP Insurance)` | Charged per extra km exceeding `Days × DailyKmLimit` |
| **Electric Vehicle** | `(Days × BaseRate) + 200 EGP Charging Fee` *(10% off base cost for 7+ days)* | No category-specific return penalty |

> **Late Return Penalty:** Any return exceeding `AgreedRentalDays` incurs `ExtraDays × BaseRentalPrice × 2` across all vehicle categories.

---

## Project Structure

```text
Car Rental System/
├── Clients/
│   ├── Client.cs
│   ├── IndividualClient.cs
│   └── VIPClient.cs
├── Management/
│   └── RentalManager.cs
├── RentalContracts/
│   ├── ContractStatus.cs
│   └── RentalContract.cs
├── Vehicles/
│   ├── EconomySedan.cs
│   ├── ElectricVehicle.cs
│   ├── SUV.cs
│   ├── Vehicle.cs
│   └── VehicleStatus.cs
└── Program.cs
```

---

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (.NET 8.0 or later)

### Run Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/David-Ezzat/Car-Rental-System.git](https://github.com/David-Ezzat/Car-Rental-System.git)
   ```
2. Navigate to the project directory and run the application:
   ```bash
   cd "Car Rental System"
   dotnet run
   ```
