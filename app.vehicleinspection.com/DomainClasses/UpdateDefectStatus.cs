namespace app.vehicleinspection.com.DomainClasses
{
    public class UpdateInspectionDefectStatusRequest
    {
        /// <summary>
        /// Used to store Inspection Id
        /// </summary>
        public string InspectionId { get; set; }

        // <summary>
        /// Used to store Inspection Status Id
        /// </summary>
        public string InspectionStatusId { get; set; }

        // <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }
    }
}
