namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetVehiclesListWithFiltersRequest
    {
        /// <summary>
        /// Used to store License Plate
        /// </summary>
        public string LicensePlate { get; set; }

        /// <summary>
        /// Used to store Vehicle Type Id
        /// </summary>
        public string VehicleTypeId { get; set; }

        /// <summary>
        /// Used to store Vehicle Status
        /// </summary>
        public string VehicleStatus { get; set; }
    }
}
