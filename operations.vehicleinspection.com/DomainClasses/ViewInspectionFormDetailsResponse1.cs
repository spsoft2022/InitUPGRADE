using System.Collections.Generic;

namespace operations.vehicleinspection.com.DomainClasses
{
    public class ViewInspectionFormDetailsResponse1
    {
        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store Driver Id
        /// </summary>
        public string DriverId { get; set; }

        /// <summary>
        /// Used to store Driver Name
        /// </summary>
        public string DriverName { get; set; }

        /// <summary>
        /// Used to store Vehicle Type
        /// </summary>
        public string VehicleType { get; set; }

        /// <summary>
        /// Used to store Inspection Type
        /// </summary>
        public string InspectionType { get; set; }

        /// <summary>
        /// Used to store Inspection Date
        /// </summary>
        public string InspectionDate { get; set; }

        /// <summary>
        /// Used to store Vehicle Status
        /// </summary>
        public int VehicleStatus { get; set; }

        /// <summary>
        /// Used to store Mobile Number
        /// </summary>
        public string MobileNumber { get; set; }

        /// <summary>
        /// Used to store Country Extension
        /// </summary>
        public string CountryExtension { get; set; }

        /// <summary>
        /// Used to store Country Code
        /// </summary>
        public string CountryCode { get; set; }

        /// <summary>
        /// Used to store Role
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Used to store Inspection Status
        /// </summary>
        public string InspectionStatus { get; set; }

        /// <summary>
        /// Used to store the category List
        /// </summary>
        public List<CategoryLst1> CategoryList { get; set; }
    }

    public class CategoryLst1
    {
        /// <summary>
        /// Used to store Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Used to store Category Id
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Used to store Sub Category Id
        /// </summary>
        public int SubCategoryId { get; set; }

        /// <summary>
        /// Used to store Sub Category
        /// </summary>
        public string SubCategory { get; set; }

        /// <summary>
        /// Used to store Sub Equipment Id
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// Used to store Equipment
        /// </summary>
        public string Equipment { get; set; }

        /// <summary>
        /// Used to store Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Used to store Inspection Status Id
        /// </summary>
        public int InspectionStatusId { get; set; }

        /// <summary>
        /// Used to store Inspection Status
        /// </summary>
        public string InspectionStatus { get; set; }

        /// <summary>
        /// Used to store Operational Status
        /// </summary>
        public int OperationalStatus { get; set; }

        public IEnumerable<string> Images { get; set; }

        public IEnumerable<byte[]> Base64Images { get; set; }

        /// <summary>
        /// Used to store Sub Symptom Id
        /// </summary>
        public int SymptomId { get; set; }

        /// <summary>
        /// Used to store Symptom
        /// </summary>
        public string Symptom { get; set; }
    }
}