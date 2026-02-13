namespace operations.vehicleinspection.com.DomainClasses
{
    public class ViewSymptomResponse
    {
        /// <summary>
        /// Used to store Symptom Id
        /// </summary>
        public int SymptomId { get; set; }

        /// <summary>
        /// Used to store Symptom
        /// </summary>
        public string Symptom { get; set; }

        /// <summary>
        /// Used to store Equipment Map Id
        /// </summary>
        public string EquipmentMapId { get; set; }
    }
}
