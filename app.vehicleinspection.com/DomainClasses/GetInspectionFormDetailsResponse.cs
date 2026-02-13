namespace app.vehicleinspection.com.DomainClasses
{
    using System.Collections.Generic;

    public class GetInspectionFormDetailsResponse
    {
        /// <summary>
        /// Used to store Category Id
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Used to store Category Id
        /// </summary>
        public string SubCategoryId { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public string SubCategory { get; set; }

        /// <summary>
        /// Used to store Category Id
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public string Equipment { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public int EquipmentStatus { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public string MandatoryCheck { get; set; }
    }

    public class CategoryImages
    {
        /// <summary>
        /// Used to store Category Id
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Used to store Category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Used to store Category Image Path
        /// </summary>
        public string CategoryImagePath { get; set; }

        /// <summary>
        /// Used to store Equipment Count
        /// </summary>
        public int EquipmentCount { get; set; }

    }
    public class InspectionMappingDetails
    {
        /// <summary>
        /// Used to store Sub Equipment Id
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Used to store Equipment
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Used to store Sub Equipment Id
        /// </summary>
        public int SubCategoryId { get; set; }

        /// <summary>
        /// Used to store Equipment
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
        /// Used to store Sub Equipment Id
        /// </summary>
        public int EquipmentStatus { get; set; }
    }

    public class SymptomObject
    {
        /// <summary>
        /// Used to store Equipment Id
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// Used to store Symptom Id
        /// </summary>
        public int SymptomId { get; set; }

        /// <summary>
        /// Used to store Symptom
        /// </summary>
        public string Symptom { get; set; }

        /// <summary>
        /// Used to store Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Used to store ImagePath1
        /// </summary>
        public string ImagePath1 { get; set; }

        /// <summary>
        /// Used to store ImagePath2
        /// </summary>
        public string ImagePath2 { get; set; }

        /// <summary>
        /// Used to store ImagePath3
        /// </summary>
        public string ImagePath3 { get; set; }

        /// <summary>
        /// Used to store ImagePath4
        /// </summary>
        public string ImagePath4 { get; set; }

        /// <summary>
        /// Used to store Status
        /// </summary>
        public int Status { get; set; }
    }
}
