namespace operations.vehicleinspection.com.DomainClasses
{
    public class CreateSymptomRequest
    {
        /// <summary>
        /// Used to store Equipment Map Id 
        /// </summary>
        public string EquipmentMapId { get; set; }

        /// <summary>
        /// Used to store Symptom 
        /// </summary>
        public string Symptom { get; set; }
    }
}
