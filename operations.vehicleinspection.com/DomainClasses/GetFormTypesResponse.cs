namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetFormTypesResponse
    {
        /// <summary>
        /// Used to store Inspection Type Id
        /// </summary>
        public int InspectionTypeId { get; set; }

        /// <summary>
        /// Used to store Inspection Type
        /// </summary>
        public string InspectionType { get; set; }

        /// <summary>
        /// Used to store Image Byte
        /// </summary>
        public string ImagePath { get; set; }
    }
}
