/* Jeff O'Hara
 * 5-22-26
 * 
 * Vehicile Maintenance tracker app. It allows the user to interact with a console application and 
 * add, view, search, filter, update, and delete records on vehicles. This would be useful for a body shop/repair
 * shop to manage their inventory and keep status.
 */

using System;

namespace VehicleMaintenanceTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            MaintenanceManager manager = new MaintenanceManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("   VEHICLE MAINTENANCE TRACKER");
                Console.WriteLine("================================");
                Console.WriteLine("Choose an option by typing the number.");
                Console.WriteLine();
                Console.WriteLine("1. Add maintenance record");
                Console.WriteLine("2. View all records");
                Console.WriteLine("3. Search records");
                Console.WriteLine("4. Filter by vehicle");
                Console.WriteLine("5. Update maintenance status");
                Console.WriteLine("6. Delete record");
                Console.WriteLine("7. Exit");
                Console.Write("\nEnter your choice, such as 1 or 2: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.AddRecord();
                }
                else if (choice == "2")
                {
                    manager.ViewAllRecords();
                }
                else if (choice == "3")
                {
                    manager.SearchRecords();
                }
                else if (choice == "4")
                {
                    manager.FilterByVehicle();
                }
                else if (choice == "5")
                {
                    manager.UpdateStatus();
                }
                else if (choice == "6")
                {
                    manager.DeleteRecord();
                }
                else if (choice == "7")
                {
                    running = false;
                    Console.WriteLine("Exiting Vehicle Maintenance Tracker.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please type a number from 1 through 7.");
                }
            }
        }
    }
}