using Car_Rental_System.Clients;
using Car_Rental_System.RentalContracts;
using Car_Rental_System.Vehicles;

namespace Car_Rental_System {
    internal class Program {
        static void Main(string[] args) {
            #region 1. Fleet & Client Initialization
            ElectricVehicle teslaModel3 = new ElectricVehicle("EG-101", "Tesla Model 3", 2024, 1000, 15000, 75.0);
            EconomySedan toyotaCorolla = new EconomySedan("EG-202", "Toyota Corolla", 2023, 500, 42000, 80.0);
            SUV jeepGrandCherokee = new SUV("EG-303", "Jeep Grand Cherokee", 2024, 1200, 28000, 150, 10);

            IndividualClient individualClient = new IndividualClient("Omar Hassan", "+201012345678", "EG-DL-1001");
            VIPClient vipClient = new VIPClient("TechCorp Logistics", "+201198765432", "EG-DL-2002");

            Console.WriteLine("================ Registered Fleet ================");
            Console.WriteLine(teslaModel3);
            Console.WriteLine(toyotaCorolla);
            Console.WriteLine(jeepGrandCherokee);

            Console.WriteLine("\n================ Registered Clients ================");
            Console.WriteLine(individualClient);
            Console.WriteLine(vipClient);
            #endregion

            #region 2. Opening Rental Contracts
            // 7-day EV rental (qualifies for 10% EV long-term discount + 200 flat charging fee)
            RentalContract electricContract = new RentalContract(individualClient, teslaModel3, 7);

            // 3-day Economy Sedan rental for a VIP client (15% VIP discount applied)
            RentalContract sedanContract = new RentalContract(vipClient, toyotaCorolla, 3);

            // 2-day SUV rental for a VIP client (150/day off-road insurance + 15% VIP discount)
            RentalContract suvContract = new RentalContract(vipClient, jeepGrandCherokee, 2);

            Console.WriteLine("\n================ Active Contracts Opened ================");
            Console.WriteLine(electricContract);
            Console.WriteLine(sedanContract);
            Console.WriteLine(suvContract);
            #endregion

            #region 3. Closing & Cancelling Contracts
            // Early return (5 days instead of 7): charged full 7 agreed days, no penalties
            electricContract.CloseContract(actualRentalDays: 5, odometerReadingAtReturn: 15600);

            // Late return (5 days instead of 3) + lower fuel level (45% vs 80%): late + low-fuel penalties
            sedanContract.CloseContract(actualRentalDays: 5, odometerReadingAtReturn: 42450, fuelLevelAtReturn: 45.0);

            // On-time return (2 days) + excess mileage (400 km vs 300 km limit): excess mileage penalty
            suvContract.CloseContract(actualRentalDays: 2, odometerReadingAtReturn: 28400);

            Console.WriteLine("\n================ Contracts After Settlement ================");
            Console.WriteLine(electricContract);
            Console.WriteLine(sedanContract);
            Console.WriteLine(suvContract);

            // Demonstrate opening and cancelling a contract (releases vehicle without updating odometer)
            RentalContract cancelledContract = new RentalContract(individualClient, toyotaCorolla, 4);
            cancelledContract.CancelContract();

            Console.WriteLine("\n================ Cancelled Contract ================");
            Console.WriteLine(cancelledContract);
            #endregion
        }
    }
}