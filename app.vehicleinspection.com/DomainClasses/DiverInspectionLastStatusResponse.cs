namespace app.vehicleinspection.com.DomainClasses
{
    public class DiverInspectionLastStatusResponse
    {
        /// <summary>
        /// Used to store Driver Id
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Updated Date
        /// </summary>
        public string UpdatedDate { get; set; }

        /// <summary>
        /// Used to store Inspection Status
        /// </summary>
        public string InspectionStatus { get; set; }
    }
}
