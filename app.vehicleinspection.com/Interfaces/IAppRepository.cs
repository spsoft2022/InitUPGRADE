using app.vehicleinspection.com.DomainClasses;
using app.vehicleinspection.com.Implementation;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using VehicleInspection.HttpResponseResult;

namespace app.vehicleinspection.com.Interfaces
{
    /// <summary>
    /// This interface used for app repository
    /// </summary>
    public interface IAppRepository
    {
        /// <summary>
        /// This method is used to get the app theme
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetAppTheme();

        /// <summary>
        /// This method is used to verify the login of the user
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        Task<HttpResponseDto> AppLogin(UserLoginRequest inputObject);

        /// <summary>
        /// This method used to change the old password
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ChangePassword(ChangePassword inputObject, string userid);

        /// <summary>
        /// This method is used to get all inspection types
        /// </summary>
        /// <param name="userTypeId">User type id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetInspectionTypes(int userTypeId);

        /// <summary>
        /// This method is used to verify the user token
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> VerifyUserToken(RefreshUserTokenRequest inputObject);

        /// <summary>
        /// This metohod is used to insert the user token
        /// </summary>
        /// <param name="token">Token of the user</param>        
        /// <param name="userId">Id of the user</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> InsertUserToken(string token, string userId);

        /// <summary>
        /// This method is used to get the vehicle details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehicleDetails(GetVehicleDetailsDBClass inputObject);

        /// <summary>
        /// This method is used to get the inspection form details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="driverId">Driver id</param>
        /// <param name="userTypeId">User type id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetInspectionFormDetails(GetInspectionFormDetailsRequest inputObject, string driverId, int userTypeId);

        /// <summary>
        /// This method used to save the inspection form deatils
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> SaveInspectionFormDetails(DBSaveInspectionDetailsInput inputObject);

        /// <summary>
        /// This method is used to get the symptoms
        /// </summary>
        /// <param name="eqptmapId">Id of the symptoms</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetSymptoms(string eqptmapId);

        /// <summary>
        /// This method used to get the vehicle details with last inspection submitted and inspected
        /// </summary>
        /// <param name="vehicleNumber">Object that contains the input data</param>
        /// <param name="userId">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetInspectorVehicleDetails(string vehicleNumber, string userId);

        /// <summary>
        /// This method is used to get the inspection list details
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetInspectionList();

        /// <summary>
        /// This method used to to get the vehicle category view defects
        /// </summary>
        /// <param name="vehicleNumber">Vehicle number</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehicleCategoryViewDefects(string vehicleNumber);

        /// <summary>
        /// This method is used to get the vehicle inspection status
        /// </summary>
        /// <param name="driverId">Driver id of the vehicle number</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehicleInspectionStatus(string driverId);

        /// <summary>
        /// This method used to to update the vehicle defects approvals
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateInspectionDefectStatus(JObject inputObject);

        /// <summary>
        /// This method is used to get the driver inspection last status
        /// </summary>
        /// <param name="driverId">Driver Id</param>
        /// <returns>LoginUser Object</returns>
        Task<HttpResponseDto> DiverInspectionLastStatus(string driverId);

        /// <summary>
        /// This method is used to refresh the token
        /// </summary>
        /// <param name="token">Token of the user</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> RefreshUserToken(string token);

        /// <summary>
        /// This method is used to logout from the application
        /// </summary>
        /// <param name="userId">User id of the user</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UserLogout(string userId);

        /// <summary>
        /// This method is used to verify the QR code
        /// </summary>
        /// <param name="appConfigurationToken">Token of the QR code</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> VerifyQRCode(string appConfigurationToken);

        /// <summary>
        /// This method is get the webroot url of the app project
        /// </summary>
        /// <returns>Response object</returns>
        HttpResponseDto GetAppWebrootUrl();
    }
}
