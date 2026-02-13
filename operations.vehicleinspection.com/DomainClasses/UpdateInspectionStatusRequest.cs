using System.Collections.Generic;

namespace operations.vehicleinspection.com.DomainClasses
{
    public class UpdateInspectionStatusRequest
    {
        /// <summary>
        /// Used to store Checklist Category List
        /// </summary>
        public List<ChecklistCategory> ChecklistCategoryList { get; set; }

        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }
    }

    public class ChecklistCategory
    {
        /// <summary>
        /// Used to store Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Used to store Inspection Status Id
        /// </summary>
        public string InspectionStatusId { get; set; }

        /// <summary>
        /// Used to store Operation Status Id
        /// </summary>
        public string OperationStatusId { get; set; }
    }
}
