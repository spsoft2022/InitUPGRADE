namespace app.vehicleinspection.com.DomainClasses
{
    public class GetVehicleDetailsResponse
    {
        /// <summary>
        /// Used to store Vehicle Id
        /// </summary>
        public int VehicleId { get; set; }

        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Vehicle Type Id
        /// </summary>
        public int VehicleTypeId { get; set; }

        /// <summary>
        /// Used to store Vehicle Type
        /// </summary>
        public string VehicleType { get; set; }

        /// <summary>
        /// Used to store Odometer Value
        /// </summary>
        public string OdometerValue { get; set; }

        /// <summary>
        /// Used to store License Plate
        /// </summary>
        public string LicensePlate { get; set; }
    }
}
