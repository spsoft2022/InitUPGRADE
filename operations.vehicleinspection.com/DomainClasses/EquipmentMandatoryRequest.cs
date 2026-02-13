namespace operations.vehicleinspection.com.DomainClasses
{
    public class CreateEquipmentMandatoryRequest
    {
        ///<summary>
        /// Used to store the Inspection Type Id
        ///</summary>
        public string InspectionTypeId { get; set; }

        ///<summary>
        /// Used to store the User Type Id
        ///</summary>
        public string UserTypeId { get; set; }

        ///<summary>
        /// Used to store the Equipment Map Id
        ///</summary>
        public string EquipmentMapId { get; set; }

        ///<summary>
        /// Used to store the mandatory for equipment
        ///</summary>
        public string IsMandatory { get; set; }
    }
}
