namespace app.vehicleinspection.com.DomainClasses
{
    public class GetVehicleDetailsRequest
    {
        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Odometer Value
        /// </summary>
        public string OdometerValue { get; set; }
    }

    public class GetVehicleDetailsDBClass
    {
        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Odometer Value
        /// </summary>
        public string OdometerValue { get; set; }

        /// <summary>
        /// Used to store User Type Id
        /// </summary>
        public int UserTypeId { get; set; }
    }
}
