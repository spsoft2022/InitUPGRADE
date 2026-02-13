using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetInspectionCheckListsWithFilterRequest
    {
        ///<summary>
        /// Used to the store Start Date
        ///</summary>
        public string StartDate { get; set; }

        ///<summary>
        /// Used to store the End Date
        ///</summary>
        public string EndDate { get; set; }

        ///<summary>
        /// Used to store the Vehicle Number
        ///</summary>
        public string VehicleNumber { get; set; }

        ///<summary>
        /// Used to store the User Name
        ///</summary>
        public string UserName { get; set; }

        ///<summary>
        /// Used to store the Inspection Status
        ///</summary>
        public string InspectionStatus { get; set; }
    }
}
