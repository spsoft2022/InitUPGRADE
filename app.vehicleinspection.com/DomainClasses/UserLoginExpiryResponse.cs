using System;

namespace app.vehicleinspection.com.DomainClasses
{
    public class UserLoginExpiryResponse : UserLoginResponse
    {
        /// <summary>
        /// Used to store Expiry Time
        /// </summary>
        public DateTime ExpiryTime { get; set; }
    }
}
