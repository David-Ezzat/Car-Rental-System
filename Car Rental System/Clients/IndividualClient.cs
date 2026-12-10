using System;
using System.Collections.Generic;
using System.Text;

namespace Car_Rental_System.Clients {
    /// <summary>
    /// Represents an individual client permitted to rent one vehicle at a time with a fixed security deposit and no automatic discounts.
    /// </summary>
    internal class IndividualClient : Client {
        #region Constants
        // Maximum number of concurrent active rentals allowed for an individual client.
        public const int DefaultMaxVehicles = 1;

        // Fixed refundable security deposit required upon opening a rental contract.
        public const decimal DefaultSecurityDeposit = 2000.0m;

        // Individual clients are not eligible for automatic contract discounts.
        public const decimal DefaultDiscountRate = 0.0m;
        #endregion

        #region Constructor
        public IndividualClient(string fullName, string phoneNumber, string driverLicenseNumber)
            : base(fullName, phoneNumber, driverLicenseNumber) {
            MaxVehiclesAllowed = DefaultMaxVehicles;
            SecurityDeposit = DefaultSecurityDeposit;
            DiscountRate = DefaultDiscountRate;
        }
        #endregion

        #region Methods
        public override string ToString() {
            return $"Type: Individual - " +
                $"{base.ToString()}";
        }
        #endregion
    }
}
