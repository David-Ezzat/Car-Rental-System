namespace Car_Rental_System.RentalContracts {
    /// <summary>
    /// Represents the lifecycle states of a rental contract.
    /// </summary>
    internal enum ContractStatus {
        Active = 0, // Default status when a new contract is opened
        Completed,
        Cancelled
    }
}