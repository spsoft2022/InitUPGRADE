namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetVehicleDefectsListResponse
    {
        /// <summary>
        /// Used to store the inspection id
        /// </summary>
        public int InspectionId { get; set; }

        /// <summary>
        /// Used to store the status updated date
        /// </summary>
        public string StatusUpdatedDate { get; set; }

        /// <summary>
        /// Used to store the check list category
        /// </summary>
        public string CheckListCategory { get; set; }

        /// <summary>
        /// Used to store the defect category
        /// </summary>
        public string DefectEquipment { get; set; }

        /// <summary>
        /// Used to store the inspection type
        /// </summary>
        public string InspectionType { get; set; }

        /// <summary>
        /// Used to store the inspection status
        /// </summary>
        public string InspectionStatus { get; set; }

        /// <summary>
        /// Used to store the defect symptom
        /// </summary>
        public string DefectSymptom { get; set; }
    }
}
