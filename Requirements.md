##### Vehicles:

* **license plate number**
* **Model**
* **Year of manufacture**
* **base daily rental price**
* **current odometer reading (in kilometers)**
* **status (available / rented / under maintenance)**



##### **Types of vehicles:**

1. ###### **Economy Sedan**

   * **Fuel level(percentage)**
   * **If returned with a lower fuel level a fee of 300 will be applied.**
2. ###### **SUV (Sport Utility Vehicle)**

   * **Daily mileage limit**
   * **cost per additional kilometer**
   * **A mandatory off-road insurance fee (150 EGP per day) applies, in addition to the cost for any kilometers exceeding the total allowance (daily limit × number of rental days).**
3. ###### **Electric car**

   * **Battery capacity (kWh)**
   * **fixed charging fees**
   * **A fixed battery-charging fee (200 EGP) is applied once per contract, and the customer receives a 10% discount on the total rental cost if the rental period is 7 days or longer.**



###### **Clients:**

* ###### **unique Id**
* ###### **Full Name**
* ###### **Phone Number**
* ###### **Driver's license number (unique)**
* ###### **membership type (Individual, Corporate/VIP).**



## **Types of Clients:**

1. ###### **Individual Client:**

   * **Permitted to rent only one vehicle at a time.**
   * **Required to pay a fixed, refundable security deposit (2,000 EGP) upon opening the contract.**
   * **Not eligible for any automatic discounts.**
2. ###### **Corporate / VIP Client:**

   * **Permitted to rent up to 3 vehicles simultaneously.**
   * **Fully exempt from the refundable security deposit.**
   * **Eligible for a 15% discount on the total contract cost (calculated after adding vehicle category fees, but before any potential penalties).**

##### **Rental Contracts:**

* **Links one client and one vehicle.**
* **Contract ID (unique)**
* **Agreed rental days**
* **Odometer reading at pickup**
* **Odometer reading at return**
* **Fuel level at pickup (for Economy Sedan)**
* **Initial cost**
* **Final cost**
* **Status (Active / Completed / Cancelled)**



## **Business Rules \& Constraints:**

1. ###### **Data Constraints:**

   * **Base daily rental price cannot be less than or equal to 0.**
   * **Agreed rental days cannot be less than 1 day.**
   * **Duplicate vehicle license plate numbers are not allowed.**
   * **Duplicate client driver's license numbers are not allowed.**
2. ###### **Status Constraints:**

   * **A vehicle can only be rented if its status is "Available".**
   * **A vehicle cannot be sent to maintenance while it is currently "Rented".**
   * **Vehicle status cannot be manually changed between "Available" and "Rented"; this transition happens strictly by opening, completing, or cancelling a rental contract.**
3. ###### **Late Return Rules:**

   * **If the vehicle is returned in fewer than or equal to the agreed rental days, the client is charged for the full agreed rental days (no refund for early return).**
   * **If the vehicle is returned late (actual days greater than agreed days), each extra day is charged at double (2x) the vehicle's base daily rental price.**
   * **The Corporate/VIP 15% discount does NOT apply to late return penalties or any other penalties.**



## **System Scenarios:**

1. ###### **Scenario 1: Add a New Vehicle to the Fleet**

   * **Check that the garage has not reached its maximum capacity (30 vehicles).**
   * **Select the vehicle type (Economy Sedan / SUV / Electric Car) and enter its base details and type-specific details.**
   * **Validate that the license plate is unique and numeric values are valid, then add the vehicle with a default status of "Available".**
2. ###### **Scenario 2: Register a New Client**

   * **Check that the client registry has not reached its maximum capacity (50 clients).**
   * **Select the membership type (Individual / Corporate-VIP) and enter the client's details.**
   * **Validate that the driver's license number is unique, then save the client.**
3. ###### **Scenario 3: Open a New Rental Contract (Vehicle Pickup)**

   * **Select the client, the desired vehicle, and enter the agreed number of rental days.**
   * **Validate that the contract registry has not reached its maximum capacity (100 contracts).**
   * **Validate that the selected vehicle's status is "Available".**
   * **Validate that the client has not exceeded their maximum allowed active rentals based on membership type (1 for Individual, 3 for Corporate/VIP).**
   * **If all conditions pass: create the contract with status "Active", copy the vehicle's current odometer reading as the pickup odometer reading (and record fuel level at pickup if Economy Sedan), calculate the initial cost and required security deposit, and automatically change the vehicle's status to "Rented".**
4. ###### **Scenario 4: Return Vehicle \& Close Contract (Final Settlement)**

   * **Select a contract with status "Active" only.**
   * **Enter the actual number of rental days and the return odometer reading (and enter the current fuel level if Economy Sedan).**
   * **Reject the operation if the return odometer reading is less than the pickup odometer reading, or if the actual rental days are less than 1.**
   * **Calculate base cost for agreed days plus vehicle type fees (SUV daily off-road insurance, or Electric Car fixed charging fee with 10% discount on rental days cost if rental period is 7 days or longer).**
   * **Apply Corporate/VIP 15% discount if applicable (calculated after category fees and before any penalties).**
   * **Add any applicable penalties: late return fee (2x base daily price per extra day), Economy Sedan low-fuel fee (300 EGP if return fuel level is less than pickup fuel level), and SUV extra mileage fee (excess kilometers × cost per additional kilometer).**
   * **Deduct the upfront security deposit paid (2,000 EGP for Individual) and display the net amount due from or refundable to the client.**
   * **Update the vehicle's odometer reading (and fuel level for Economy Sedan) to the new values, change the vehicle's status to "Available", and change the contract's status to "Completed".**
5. ###### **Scenario 5: Cancel a Rental Contract**

   * **Select a contract with status "Active".**
   * **Change the contract status to "Cancelled", immediately revert the vehicle's status to "Available" without updating its odometer, and refund the full security deposit to the client.**
6. ###### **Scenario 6: Maintenance Management**

   * **Send to maintenance: Select a vehicle with status "Available" to change its status to "Under Maintenance" (rejected if already "Rented" or "Under Maintenance").**
   * **Finish maintenance: Select a vehicle with status "Under Maintenance" to return its status to "Available".**
7. ###### **Scenario 7: Queries \& Reports**

   * **Display all vehicles along with their type, status, and full details.**
   * **Display currently "Available" vehicles only.**
   * **Display all currently "Active" contracts with the client's name and the vehicle's license plate.**
   * **Display a specific client's contract history (Active, Completed, and Cancelled) and the total revenue generated from their "Completed" contracts only.**

