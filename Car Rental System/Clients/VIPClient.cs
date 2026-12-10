namespace Car_Rental_System.Clients {
    /// <summary>
    /// Represents a corporate or VIP client permitted to rent up to 3 vehicles simultaneously, exempt from security deposits, and eligible for a 15% discount.
    /// </summary>
    internal class VIPClient : Client {
        #region Constants
        // Maximum number of concurrent active rentals allowed for a corporate/VIP client.
        public const int DefaultMaxVehicles = 3;

        // Corporate/VIP clients are fully exempt from paying a security deposit.
        public const decimal DefaultSecurityDeposit = 0.0m;

        // 15% discount applied to the contract cost after category fees and before any penalties.
        public const decimal DefaultDiscountRate = 0.15m;
        #endregion

        #region Constructor
        public VIPClient(string fullName, string phoneNumber, string driverLicenseNumber)
            : base(fullName, phoneNumber, driverLicenseNumber) {
            MaxVehiclesAllowed = DefaultMaxVehicles;
            SecurityDeposit = DefaultSecurityDeposit;
            DiscountRate = DefaultDiscountRate;
        }
        #endregion

        #region Methods
        public override string ToString() {
            return $"Type: VIP - " +
                $"{base.ToString()}";
        }
        #endregion
    }
}