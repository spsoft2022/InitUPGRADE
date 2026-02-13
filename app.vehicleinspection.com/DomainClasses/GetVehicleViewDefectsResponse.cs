using System;
using System.Collections.Generic;

namespace app.vehicleinspection.com.DomainClasses
{
    public class CategoryDefects
    {
        /// <summary>
        /// Used to store the defects of the equipment id
        /// </summary>
        public string EquipmentId { get; set; }

        /// <summary>
        /// Used to store the defects of the category id
        /// </summary>
        public string Equipment { get; set; }

        /// <summary>
        /// Used to store the defects of the category id
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Used to store the defects of the sub category 
        /// </summary>
        public string SubCategory { get; set; }

        public List<Symptoms> symptomDetails { get; set; }
    }

    public class Symptoms
    {
        /// <summary>
        /// Used to store the defects of inspection id
        /// </summary>
        public string InspectionId { get; set; }

        /// <summary>
        /// Used to store the defects of symptom id
        /// </summary>
        public string SymptomId { get; set; }

        /// <summary>
        /// Used to store the defects of the symptom
        /// </summary>
        public string Symptom { get; set; }

        /// <summary>
        /// Used to store the defects of the description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Used to store the defects of the image path1
        /// </summary>
        public string ImagePath1 { get; set; }

        /// <summary>
        /// Used to store the defects of the image path2
        /// </summary>
        public string ImagePath2 { get; set; }

        /// <summary>
        /// Used to store the defects of the image path3
        /// </summary>
        public string ImagePath3 { get; set; }

        /// <summary>
        /// Used to store the defects of the image path 4
        /// </summary>
        public string ImagePath4 { get; set; }

        /// <summary>
        /// Used to store the defects of the inspection status Id
        /// </summary>
        public int InspectionStatusId { get; set; }

        /// <summary>
        /// Used to store the defects of the inspection status
        /// </summary>
        public string InspectionStatus { get; set; }

        /// <summary>
        /// Used to store the Ready For Check Date
        /// </summary>
        public List<SortedDate> DefectHistory { get; set; }

        /// <summary>
        /// Used to store the Driver Inspection Date
        /// </summary>
        public string DriverInspectionDate { get; set; }
    }

    public class SortedDate
    {
        /// <summary>
        /// Used to store the Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Used to store the Date
        /// </summary>
        public string Date { get; set; }
    }
}
