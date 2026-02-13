using System.Collections.Generic;

namespace app.vehicleinspection.com.DomainClasses
{
    public class SaveInspectionDetailsInput
    {
        /// <summary>
        /// Used to store the Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store the Inspection Type Id
        /// </summary>
        public string InspectionTypeId { get; set; }

        /// <summary>
        /// Used to store the inspection details 
        /// </summary>
        public List<InspectionDetails> inspectionObj { get; set; }

        /// <summary>
        /// Used to store the inspection details 
        /// </summary>
        public List<InspectionDetailsImages> inspectionDetailsImages { get; set; }
    }

    public class InspectionDetails
    {
        /// <summary>
        /// Used to store the Category Id
        /// </summary>
        public string CategoryId { get; set; }

        /// <summary>
        /// Used to store the Sub Category Id
        /// </summary>
        public string SubCategoryId { get; set; }

        /// <summary>
        /// Used to store the Equipement Map Id
        /// </summary>
        public string EquipementMapId { get; set; }

        /// <summary>
        /// Used to store the Defect Status
        /// </summary>
        public string DefectStatus { get; set; }

        /// <summary>
        /// Used to store the Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Used to store the Symptom Id
        /// </summary>
        public string SymptomId { get; set; }
    }

    public class InspectionDetailsImages
    {
        /// <summary>
        /// Used to store the Equipement Map Id
        /// </summary>
        public string EquipementMapId { get; set; }

        /// <summary>
        /// Used to store the Symptom Id
        /// </summary>
        public string SymptomId { get; set; }

        /// <summary>
        /// Used to store the Equipement Image1
        /// </summary>
        public byte[] Image1 { get; set; }

        /// <summary>
        /// Used to store the Equipement Image2
        /// </summary>
        public byte[] Image2 { get; set; }

        /// <summary>
        /// Used to store the Equipement Image4
        /// </summary>
        public byte[] Image3 { get; set; }

        /// <summary>
        /// Used to store the Equipement Image4
        /// </summary>
        public byte[] Image4 { get; set; }
    }

    /// <summary>
    /// DB Saving
    /// </summary>

    public class DBSaveInspectionDetailsInput
    {
        /// <summary>
        /// Used to store the User Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Used to store the Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store the Inspection Type Id
        /// </summary>
        public int InspectionTypeId { get; set; }

        /// <summary>
        /// Used to store the inspection details 
        /// </summary>
        public List<DBInspectionDetails> inspectionObj { get; set; }

        /// <summary>
        /// Used to store the inspection equipment images
        /// </summary>
        public List<DBInspectionDetailsImagePaths> inspectionDetailsImages { get; set; }
    }

    public class DBInspectionDetails
    {
        /// <summary>
        /// Used to store the Equipement Map Id
        /// </summary>
        public int fld_equipmentId { get; set; }

        /// <summary>
        /// Used to store the Defect Status
        /// </summary>
        public int fld_defectstatus { get; set; }

        /// <summary>
        /// Used to store the Description
        /// </summary>
        public string fld_description { get; set; }

        /// <summary>
        /// Used to store the inspection status Id
        /// </summary>
        public int fld_inspectionstatusId { get; set; }

        /// <summary>
        /// Used to store the Symptom Id
        /// </summary>
        public string SymptomId { get; set; }
    }

    public class DBInspectionDetailsImagePaths
    {
        /// <summary>
        /// Used to store the Equipment Map Id
        /// </summary>
        public int fld_equipmentId { get; set; }

        /// <summary>
        /// Used to store the Symptom Id
        /// </summary>
        public int fld_symptomId { get; set; }

        /// <summary>
        /// Used to store the Equipement Image1
        /// </summary>
        public string fld_imagepath1 { get; set; }

        /// <summary>
        /// Used to store the Equipement Image2
        /// </summary>
        public string fld_imagepath2 { get; set; }

        /// <summary>
        /// Used to store the Equipement Image4
        /// </summary>
        public string fld_imagepath3 { get; set; }

        /// <summary>
        /// Used to store the Equipement Image4
        /// </summary>
        public string fld_imagepath4 { get; set; }
    }
}