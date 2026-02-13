namespace operations.vehicleinspection.com.DomainClasses
{
    public class CreateEquipmentAssignmentRequest
    {
        ///<summary>
        /// Used to store the Vehicle Type Id
        ///</summary>
        public string VehicleTypeId { get; set; }

        ///<summary>
        /// Used to store the Equipment Map Id
        ///</summary>
        public string EquipmentMapId { get; set; }

        ///<summary>
        /// Used to store the Is Assigned
        ///</summary>
        public string IsAssigned { get; set; }
    }
}
