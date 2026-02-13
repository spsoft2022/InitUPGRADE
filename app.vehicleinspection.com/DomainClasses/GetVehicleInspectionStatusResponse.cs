namespace app.vehicleinspection.com.DomainClasses
{
    public class GetVehicleInspectionStatusResponse
    {
        /// <summary>
        /// Used to store Vehicle Number
        /// </summary>
        public string VehicleNumber { get; set; }

        /// <summary>
        /// Used to store New Check list values
        /// </summary>
        public int InspectionStatus { get; set; }

        /// <summary>
        /// Used to store Date
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Used to store Type
        /// </summary>
        public string Type { get; set; }
    }
}
