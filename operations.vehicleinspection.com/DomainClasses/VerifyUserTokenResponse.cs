namespace operations.vehicleinspection.com.DomainClasses
{
    public class VerifyUserTokenResponse
    {
        /// <summary>
        /// Used to store User Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Used to store User Type Id
        /// </summary>
        public int UserTypeId { get; set; }

        /// <summary>
        /// Used to store User Type
        /// </summary>
        public string UserType { get; set; }
    }
}
