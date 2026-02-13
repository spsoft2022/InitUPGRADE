namespace operations.vehicleinspection.com.DomainClasses
{
    public class VehicleInspectionNotificationsResponse
    {
        /// <summary>
        /// Used to store Driver Inspection Id
        /// </summary>
        public int DriverInspectionId { get; set; }

        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Vehicle Type
        /// </summary>
        public string VehicleType { get; set; }

        /// <summary>
        /// Used to store Updated Date
        /// </summary>
        public string UpdatedDate { get; set; }

        /// <summary>
        /// Used to store Total Defects
        /// </summary>
        public string TotalDefects { get; set; }

        /// <summary>
        /// Used to store Inspection Type Id
        /// </summary>
        public int InspectionTypeId { get; set; }
    }
}
