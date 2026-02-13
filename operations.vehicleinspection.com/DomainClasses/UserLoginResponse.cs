namespace operations.vehicleinspection.com.DomainClasses
{
    public class UserLoginResponse
    {
        /// <summary>
        /// Used to store User Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Used to store First Name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Used to store Last Name
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Used to store User Type Id
        /// </summary>
        public int UserTypeId { get; set; }

        /// <summary>
        /// Used to store User Type
        /// </summary>
        public string UserType { get; set; }

        /// <summary>
        /// Used to store Token
        /// </summary>
        public string Token { get; set; }
    }
}
