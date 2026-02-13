namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetVehiclesListResponse
    {
        /// <summary>
        /// Used to store VehicleId
        /// </summary>
        public string VehicleId { get; set; }

        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Vehicle Type
        /// </summary>
        public string VehicleType { get; set; }

        /// <summary>
        /// Used to store Odometer
        /// </summary>
        public string Odometer { get; set; }

        /// <summary>
        /// Used to store LicensePlate
        /// </summary>
        public string LicensePlate { get; set; }

        /// <summary>
        /// Used to store Creation Date
        /// </summary>
        public string CreationDate { get; set; }

        /// <summary>
        /// Used to store the Vehicle Status
        /// </summary>
        public string VehicleStatus { get; set; }
    }
}
