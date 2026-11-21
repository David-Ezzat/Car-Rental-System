using Car_Rental_System.Clients;
using Car_Rental_System.Vehicles;

namespace Car_Rental_System {
    internal class Program {
        static void Main(string[] args) {
            ElectricVehicle V01 = new ElectricVehicle("aab123", "Tesla", 2024, 200, 20, 200000);

            EconomySedan V02 = new EconomySedan("###", "##", 2000, 200, 200, 50);

            IndividualClient C01 = new IndividualClient("David Ezzat", "+201226534214", "123");

            VIPClient C02 = new VIPClient("VIP David Ezzat", "+201226534214", "123");

            Console.WriteLine(C01.MaxVehiclesAllowed);
            Console.WriteLine(C02.MaxVehiclesAllowed);
            Console.WriteLine("---------------");
            Console.WriteLine($"{C01.DiscountRate * 100}%");
            Console.WriteLine($"{C02.DiscountRate * 100}%");

        }
    }
}
