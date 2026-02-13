namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetInspectionCheckListsResponse
    {
        /// <summary>
        /// Used to store the inspection id
        /// </summary>
        public int InspectionId { get; set; }

        /// <summary>
        /// Used to store the Created Date
        /// </summary>
        public string CreatedDate { get; set; }

        /// <summary>
        /// Used to store the Submitted Date
        /// </summary>
        public string SubmittedDate { get; set; }

        /// <summary>
        /// Used to store the Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store the Driver Id
        /// </summary>
        public string DriverId { get; set; }

        /// <summary>
        /// Used to store the Driver Name
        /// </summary>
        public string DriverName { get; set; }

        /// <summary>
        /// Used to store the inspection status
        /// </summary>
        public string InspectionStatus { get; set; }

        /// <summary>
        /// Used to store the Defect Count
        /// </summary>
        public string DefectCount { get; set; }

        /// <summary>
        /// Used to store the Maintenance Count
        /// </summary>
        public string MaintenanceCount { get; set; }
    }
}
