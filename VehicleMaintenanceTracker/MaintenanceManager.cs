using System;
using System.Collections.Generic;

namespace VehicleMaintenanceTracker
{
    // This class manages the maintenance records and all related actions.
    public class MaintenanceManager
    {
        // Stores all maintenance records while the program is running.
        private List<MaintenanceRecord> records = new List<MaintenanceRecord>();

        // Automatically creates unique record IDs.
        private int nextRecordId = 1001;

        // Adds a new maintenance record.
        public void AddRecord()
        {
            Console.WriteLine("\n=== Add Maintenance Record ===");
            Console.WriteLine("Enter information for one vehicle maintenance item.");
            Console.WriteLine("Example vehicle: 2024 Honda Passport");
            Console.WriteLine("Example service: Oil Change, Tire Rotation, Brake Inspection\n");

            Console.Write("Vehicle name: ");
            string vehicleName = Console.ReadLine();

            Console.Write("Service type: ");
            string serviceType = Console.ReadLine();

            int mileage = GetMileageFromUser();

            decimal cost = GetCostFromUser();

            MaintenanceRecord newRecord = new MaintenanceRecord(nextRecordId, vehicleName, serviceType, mileage, cost);

            records.Add(newRecord);

            Console.WriteLine("\nMaintenance record added successfully.");
            Console.WriteLine($"Assigned Record ID: {nextRecordId}");

            nextRecordId++;
        }

        // Displays all maintenance records.
        public void ViewAllRecords()
        {
            Console.WriteLine("\n=== All Maintenance Records ===");

            if (records.Count == 0)
            {
                Console.WriteLine("No maintenance records have been added yet.");
                return;
            }

            foreach (MaintenanceRecord record in records)
            {
                DisplayRecordDetails(record);
            }
        }

        // Searches records by vehicle name or service type.
        public void SearchRecords()
        {
            Console.WriteLine("\n=== Search Maintenance Records ===");
            Console.WriteLine("You can search by vehicle name or service type.");
            Console.WriteLine("Example searches: Passport, BMW, Oil, Tires, Brake\n");

            Console.Write("Enter search term: ");
            string searchTerm = Console.ReadLine().ToLower();

            bool found = false;

            foreach (MaintenanceRecord record in records)
            {
                bool vehicleMatches = record.VehicleName.ToLower().Contains(searchTerm);
                bool serviceMatches = record.ServiceType.ToLower().Contains(searchTerm);

                if (vehicleMatches || serviceMatches)
                {
                    DisplayRecordDetails(record);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching maintenance records found.");
            }
        }

        // Filters records by vehicle name.
        public void FilterByVehicle()
        {
            Console.WriteLine("\n=== Filter By Vehicle ===");
            Console.WriteLine("Type part or all of a vehicle name.");
            Console.WriteLine("Example: Passport, BMW, Honda, 435i\n");

            Console.Write("Vehicle search: ");
            string vehicleSearch = Console.ReadLine().ToLower();

            bool found = false;

            foreach (MaintenanceRecord record in records)
            {
                if (record.VehicleName.ToLower().Contains(vehicleSearch))
                {
                    DisplayRecordDetails(record);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No records found for that vehicle.");
            }
        }

        // Updates a maintenance record status.
        public void UpdateStatus()
        {
            Console.WriteLine("\n=== Update Maintenance Status ===");

            if (records.Count == 0)
            {
                Console.WriteLine("There are no records to update.");
                return;
            }

            DisplayRecordSummary();

            Console.Write("\nEnter the Record ID to update, such as 1001: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int recordId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Record ID.");
                return;
            }

            MaintenanceRecord recordToUpdate = records.Find(record => record.RecordId == recordId);

            if (recordToUpdate == null)
            {
                Console.WriteLine("No record with that ID was found.");
                return;
            }

            Console.WriteLine("\nChoose new status:");
            Console.WriteLine("1. Pending");
            Console.WriteLine("2. Scheduled");
            Console.WriteLine("3. Completed");
            Console.Write("Choose option 1, 2, or 3: ");

            string statusChoice = Console.ReadLine();

            if (statusChoice == "1")
            {
                recordToUpdate.Status = "Pending";
            }
            else if (statusChoice == "2")
            {
                recordToUpdate.Status = "Scheduled";
            }
            else if (statusChoice == "3")
            {
                recordToUpdate.Status = "Completed";
            }
            else
            {
                Console.WriteLine("Invalid status option. No changes were made.");
                return;
            }

            Console.WriteLine($"Record {recordToUpdate.RecordId} status updated to {recordToUpdate.Status}.");
        }

        // Deletes a maintenance record.
        public void DeleteRecord()
        {
            Console.WriteLine("\n=== Delete Maintenance Record ===");

            if (records.Count == 0)
            {
                Console.WriteLine("There are no records to delete.");
                return;
            }

            DisplayRecordSummary();

            Console.Write("\nEnter the Record ID to delete, such as 1001: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int recordId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Record ID.");
                return;
            }

            MaintenanceRecord recordToDelete = records.Find(record => record.RecordId == recordId);

            if (recordToDelete == null)
            {
                Console.WriteLine("No record with that ID was found.");
                return;
            }

            records.Remove(recordToDelete);

            Console.WriteLine($"Record {recordId} deleted successfully.");
        }

        // Helper method for safely getting mileage from the user.
        private int GetMileageFromUser()
        {
            while (true)
            {
                Console.Write("Mileage, numbers only, such as 8500 or 125000: ");
                string input = Console.ReadLine().Trim();

                bool isValidMileage = int.TryParse(input, out int mileage);

                if (isValidMileage && mileage >= 0)
                {
                    return mileage;
                }

                Console.WriteLine("Invalid mileage. Please enter a whole number with no commas.");
            }
        }

        // Helper method for safely getting service cost from the user.
        private decimal GetCostFromUser()
        {
            while (true)
            {
                Console.Write("Service cost, numbers only, such as 79.99 or 250: ");
                string input = Console.ReadLine().Trim();

                bool isValidCost = decimal.TryParse(input, out decimal cost);

                if (isValidCost && cost >= 0)
                {
                    return cost;
                }

                Console.WriteLine("Invalid cost. Please enter a positive number without a dollar sign.");
            }
        }

        // Displays full details for one record.
        private void DisplayRecordDetails(MaintenanceRecord record)
        {
            Console.WriteLine($"\nRecord ID: {record.RecordId}");
            Console.WriteLine($"Vehicle: {record.VehicleName}");
            Console.WriteLine($"Service Type: {record.ServiceType}");
            Console.WriteLine($"Mileage: {record.Mileage}");
            Console.WriteLine($"Cost: {record.Cost:C}");
            Console.WriteLine($"Status: {record.Status}");
            Console.WriteLine($"Date Added: {record.DateAdded}");
        }

        // Displays a shorter list for update/delete actions.
        private void DisplayRecordSummary()
        {
            Console.WriteLine("\n--- Current Maintenance Records ---");

            foreach (MaintenanceRecord record in records)
            {
                Console.WriteLine($"ID: {record.RecordId} | {record.VehicleName} | {record.ServiceType} | Status: {record.Status}");
            }
        }
    }
}