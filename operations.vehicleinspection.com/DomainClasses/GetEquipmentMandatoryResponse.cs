using System.Collections.Generic;

namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetEquipmentMandatoryResponse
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
        /// Used to store the defects of the sub Categories Details
        /// </summary>
        public List<EMSubCategory> SubCategories { get; set; }
    }
    public class EMSubCategory
    {
        /// <summary>
        /// Used to store Sub Category Id
        /// </summary>
        public int SubCategoryId { get; set; }

        /// <summary>
        /// Used to store Sub Category
        /// </summary>
        public string SubCategory { get; set; }

        /// <summary>
        /// Used to store the defects of the equipmentDetails
        /// </summary>
        public List<EMEquipment> Equipments { get; set; }
    }
    public class EMEquipment
    {
        /// <summary>
        /// Used to store Equipment Map Id
        /// </summary>
        public int EquipmentMapId { get; set; }

        /// <summary>
        /// Used to store Equipment Id
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// Used to store Equipment
        /// </summary>
        public string Equipment { get; set; }

        /// <summary>
        /// Used to store Is Mandatory
        /// </summary>
        public int IsMandatory { get; set; }
    }
}
