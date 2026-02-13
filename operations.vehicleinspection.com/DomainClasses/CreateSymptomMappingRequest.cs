namespace operations.vehicleinspection.com.DomainClasses
{
    public class CreateSymptomMappingRequest
    {
        /// <summary>
        /// Used to store Symptom Id
        /// </summary>
        public string SymptomId { get; set; }

        /// <summary>
        /// Used to store Equipment Id
        /// </summary>
        public string EquipmentId { get; set; }
    }
}
