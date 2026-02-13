namespace operations.vehicleinspection.com.DomainClasses
{
    public class ChangePassword
    {
        /// <summary>
        /// Used to store old password
        /// </summary>
        public string OldPassword { get; set; }

        /// <summary>
        /// Used to store new password
        /// </summary>
        public string NewPassword { get; set; }

        /// <summary>
        /// Used to store confirm new password
        /// </summary>
        public string ConfirmNewPassword { get; set; }
    }
}
