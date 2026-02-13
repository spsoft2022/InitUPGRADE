namespace app.vehicleinspection.com.DomainClasses
{
    public class GetInspectionFormDetailsRequest
    {
        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Inspection Type Id
        /// </summary>
        public string InspectionTypeId { get; set; }
    }
}
