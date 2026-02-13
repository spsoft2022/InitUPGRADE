namespace app.vehicleinspection.com.DomainClasses
{
    public class GetVehicleDefectDetailsListViews
    {
        /// <summary>
        /// Used to get the vehicle number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to get the vehicle Type
        /// </summary>
        public string VehicleType { get; set; }

        /// <summary>
        /// Used to get the license plate
        /// </summary>
        public string LicensePlate { get; set; }

        /// <summary>
        /// Used to get the mileage from odo meter
        /// </summary>
        public string Mileage { get; set; }
        /// <summary>
        /// Used to get the vehicle status
        /// </summary>
        public string VehicleStatus { get; set; }
    }
    public class DefectDetails
    {
        /// <summary>
        /// Used to get the total number of defects
        /// </summary>
        public int TotalDefects { get; set; }

        /// <summary>
        /// Used to get the equipment
        /// </summary>
        public string Equipment { get; set; }

        /// <summary>
        /// Used to get the New Count
        /// </summary>
        public int NewCount { get; set; }

        /// <summary>
        /// Used to get the In Prgoress Count
        /// </summary>
        public int InPrgoressCount { get; set; }

        /// <summary>
        /// Used to get the Ready Count
        /// </summary>
        public int ReadyCount { get; set; }
    }

    public class DriverIspectionDetails
    {
        /// <summary>
        /// Used to get the last updated time
        /// </summary>
        public string LastCheck { get; set; }

        /// <summary>
        /// Used to get the drvier name
        /// </summary>
        public string DriverName { get; set; }
    }

    public class DepotInspectionDetails
    {
        /// <summary>
        /// Used to get the last updated time
        /// </summary>
        public string LastCheck { get; set; }

        /// <summary>
        /// Used to get the drvier name
        /// </summary>
        public string InspectorName { get; set; }
    }
}
