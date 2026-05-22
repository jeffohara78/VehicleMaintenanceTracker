using System;

namespace VehicleMaintenanceTracker
{
    // This class represents ONE vehicle maintenance record.
    public class MaintenanceRecord
    {
        public int RecordId { get; set; }

        public string VehicleName { get; set; }

        public string ServiceType { get; set; }

        public int Mileage { get; set; }

        public decimal Cost { get; set; }

        public string Status { get; set; }

        public DateTime DateAdded { get; set; }

        // Constructor used when creating a new maintenance record.
        public MaintenanceRecord(int recordId, string vehicleName, string serviceType, int mileage, decimal cost)
        {
            RecordId = recordId;
            VehicleName = vehicleName;
            ServiceType = serviceType;
            Mileage = mileage;
            Cost = cost;

            // New records start as pending until marked completed.
            Status = "Pending";

            DateAdded = DateTime.Now;
        }
    }
}