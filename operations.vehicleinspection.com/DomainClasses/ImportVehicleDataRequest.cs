namespace operations.vehicleinspection.com.DomainClasses
{
    public class ImportVehicleDataRequest
    {
        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Vehicle Type
        /// </summary>
        public string VehicleType { get; set; }

        /// <summary>
        /// Used to store Odometer Value
        /// </summary>
        public string OdometerValue { get; set; }

        /// <summary>
        /// Used to store Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Used to store License Plate
        /// </summary>
        public string LicensePlate { get; set; }
    }
}
