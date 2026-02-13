namespace app.vehicleinspection.com.DomainClasses
{
    public class GetInspectionListResponse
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
        /// Used to store Defects Count
        /// </summary>      
        public int DefectsCount { get; set; }

        /// <summary>
        /// Used to store New Count
        /// </summary>
        public int NewCount { get; set; }

        /// <summary>
        /// Used to store Maintenance Count
        /// </summary>      
        public int MaintenanceCount { get; set; }

        /// <summary>
        /// Used to store Ready For Inspection Count
        /// </summary>     
        public int ReadyForInspectionCount { get; set; }

        /// <summary>
        /// Used to store New Critical Count
        /// </summary>
        public int NewCriticalCount { get; set; }

        /// <summary>
        /// Used to store Maintenance Critical Count
        /// </summary>      
        public int MaintenanceCriticalCount { get; set; }

        /// <summary>
        /// Used to store Ready For Inspection Critical Count
        /// </summary>     
        public int ReadyForInspectionCriticalCount { get; set; }

        /// <summary>
        /// Used to store Last Inpsection Date
        /// </summary>
        public string LastInpsectionDate { get; set; }
    }
}
