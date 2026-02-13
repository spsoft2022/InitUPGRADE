namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetUsersListWithFiltersRequest
    {
        /// <summary>
        /// Used to store Start Date
        /// </summary>
        public string StartDate { get; set; }

        /// <summary>
        /// Used to store End Date
        /// </summary>
        public string EndDate { get; set; }

        /// <summary>
        /// Used to store Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Used to store Mobile Number
        /// </summary>
        public string MobileNumber { get; set; }

        /// <summary>
        /// Used to store User TypeId
        /// </summary>
        public string UserTypeId { get; set; }
    }
}
