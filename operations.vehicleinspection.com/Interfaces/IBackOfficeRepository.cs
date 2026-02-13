using operations.vehicleinspection.com.DomainClasses;
using operations.vehicleinspection.com.Implementation;
using System.Data;
using System.Threading.Tasks;
using VehicleInspection.HttpResponseResult;

namespace operations.vehicleinspection.com.Interfaces
{
    /// <summary>
    /// This interface used for back office repository.
    /// </summary>
    public interface IBackOfficeRepository
    {
        /// <summary>
        /// This method is used to get all user types
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetUserTypes();

        /// <summary>
        /// This method is used to get all countries
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetCountries();

        /// <summary>
        /// This method is used to save user details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateUser(CreateUserAccountRequest inputObject);

        /// <summary>
        /// This method is used to get the user by id
        /// </summary>
        /// <param name="userId">Id of the user</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetUserByID(string userId);

        /// <summary>
        /// This method is used to update the user details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateUserDetails(UpdateUserDetailsRequest inputObject);

        /// <summary>
        /// This method is used to delete the user
        /// </summary>
        /// <param name="userId">Id of the user</param>
        /// <param name="tokenResponse">Token resonse object</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteUser(string userId, VerifyUserTokenResponse tokenResponse);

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
        /// This metohod is used to preview import the drivers data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="failedDataTable">Object that contains the failed records</param>
        /// <returns>Action Result</returns>
        Task<HttpResponseDto> PreviewImportDriverData(DataTable inputObject, DataTable failedDataTable);

        /// <summary>
        /// This metohod is used to import the drivers data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        Task<HttpResponseDto> ImportDriverData(DataTable inputObject, DataTable failedTable);

        /// <summary>
        /// This metohod is used to preview import the vehicle data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="failedDataTable">Object that contains the failed data</param>
        /// <returns>Action Result</returns>
        Task<HttpResponseDto> PreviewImportVehicleData(DataTable inputObject, DataTable failedDataTable);

        /// <summary>
        /// This metohod is used to import the vehicle data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="failedDataTable">Object that contains the failed records</param>
        /// <returns>Action Result</returns>
        Task<HttpResponseDto> ImportVehicleData(DataTable inputObject, DataTable failedDataTable);

        /// <summary>
        /// This method is used to get all Defect Status
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetDefectStatus();

        /// <summary>
        /// This method is used to get the vehicle defects list
        /// </summary>
        /// <param name="vehicleNumber">Vehicle Number</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehicleDefectsList(string vehicleNumber);

        /// <summary>
        /// This method is used to delete vehicle
        /// </summary>
        /// <param name="vehicleNumber">Vehicle number</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteVehicle(string vehicleNumber);

        /// <summary>
        /// This method is used to view the inspection form details
        /// </summary>
        /// <param name="id">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ViewInspectionFormDetails(string id);

        /// <summary>
        /// This method is used to update the inspection status
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="userId">User id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateInspectionStatus(UpdateInspectionStatusRequest inputObject, string userId);

        /// <summary>
        /// This method is used to change the app theme colour
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="imagePath">Image path</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ChangeAppThemeColourAndLogo(ChangeAppThemeColourAndLogoRequest inputObject, string imagePath);

        /// <summary>
        /// This method used to get the vehicles inspection notifications
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehicleInspectionNotifications();

        /// <summary>
        /// This method used to cretae the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateEquipment(CreateEquipmentRequest inputObject);

        /// <summary>
        /// This method used to update the equipment
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateEquipment(UpdateEquipmentRequest inputObject);

        /// <summary>
        /// This method used to delete the equipment
        /// </summary>
        /// <param name="equpimentId">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteEquipment(string equpimentId);

        /// <summary>
        /// This method used to view the equipment
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ViewEquipment();

        /// <summary>
        /// This method used to cretae the symptom
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateSymptom(CreateSymptomRequest inputObject);

        /// <summary>
        /// This method used to update the symptom
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateSymptom(UpdateSymptomRequest inputObject);

        /// <summary>
        /// This method used to delete the symptom
        /// </summary>
        /// <param name="symptomId">Symptom Id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteSymptom(string symptomId);

        /// <summary>
        /// This method used to view the symptom
        /// </summary>
        /// <param name="equipmentMapId">Equipment Map Id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ViewSymptom(string equipmentMapId);

        /// <summary>
        /// This method used to create the category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateCategory(CraeteCategoryRequest inputObject);

        /// <summary>
        /// This method used to update the category
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateCategory(UpdateCategoryRequest inputObject);

        /// <summary>
        /// This method used to delete the category
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteCategory(string categoryId);

        /// <summary>
        /// This method used to view the category
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ViewCategory();

        /// <summary>
        /// This method used to store the create vehicle type
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateVehicleType(CreateVehicleType inputObject);

        /// <summary>
        /// This method is used to get vehicle types
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehicleTypes();

        /// <summary>
        /// This method used to update the vehicle type
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateVehicleType(UpdateVehicleType inputObject);

        /// <summary>
        /// This method used to delete the vehicle type
        /// </summary>
        /// <param name="vehicleType">Vehicle Type</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteVehicleType(string vehicleType);

        /// <summary>
        /// This method used to store the create sub category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateSubCategory(CreateSubCategory inputObject);

        /// <summary>
        /// This method used to get the view sub category
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ViewSubCategory();

        /// <summary>
        /// This method used to update the sub category
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateSubCategory(UpdateSubCategory inputObject);

        /// <summary>
        /// This method used to delete the sub category
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteSubCategory(string subCategoryId);

        /// <summary>
        /// This method is used to view equipment mapping
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ViewEquipmentMapping();

        /// <summary>
        /// this method is used to save equipment mapping
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateEquipmentMapping(CreateEquipmentMapping inputObject);

        /// <summary>
        /// This method is used to delete equipment mapping
        /// </summary>
        /// <param name="equipmentMappingId">Equipment Mapping Id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> DeleteEquipmentMapping(string equipmentMappingId);

        /// <summary>
        /// This method is used to reset the password
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="backOfficeUserTypeId">Backoffice User Id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ResetPassword(ReSetPasswordRequest inputObject, int backOfficeUserTypeId);

        /// <summary>
        /// This method is used to add the category images
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="imagePath">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> AddCategoryImages(AddCategoryImagesRequest inputObject, string imagePath);

        /// <summary>
        /// This method is used to assign category image
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> AssignCategoryImage(AssignCategoryImageRequest inputObject);

        /// <summary>
        /// This method is used to add inspection type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> AddInspectionType(AddInspectionTypeRequest inputObject);

        /// <summary>
        /// This method used to update the inspection type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UpdateInspectionType(UpdateInspectionTypeRequest inputObject);

        /// <summary>
        /// This method is used to get category images
        /// </summary>
        /// <param name="categoryId">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetCategoryImages(string categoryId);

        /// <summary>
        /// This method is used to get app type users
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetAppUserTypes();

        /// <summary>
        /// This method is used to assign the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateEquipmentAssignment(CreateEquipmentAssignmentRequest inputObject);

        /// <summary>
        /// This method is used to get equipment assignment
        /// </summary>
        /// <param name="vehileTypeId">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetEquipmentAssignment(string vehileTypeId);

        /// <summary>
        /// This method is used to set mandatory for equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> CreateEquipmentMandatory(CreateEquipmentMandatoryRequest inputObject);

        /// <summary>
        /// This method is used to get equipment mandatory
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetEquipmentMandatory(GetEquipmentMandatoryRequest inputObject);

        /// <summary>
        /// This method is used to get user list with filters
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetUsersListWithFilters(GetUsersListWithFiltersRequest inputObject);

        /// <summary>
        /// This method is used to get vehicles list with filters
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetVehiclesListWithFilters(GetVehiclesListWithFiltersRequest inputObject);

        /// <summary>
        /// This method used to change the old password
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> ChangePassword(ChangePassword inputObject, string userid);

        /// <summary>
        /// This method is used to get the app theme
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetAppTheme();

        /// <summary>
        /// This method is used to verify the login of the user
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> UserLogin(UserLoginRequest inputObject);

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
        /// This method is used to get all inspection types
        /// </summary>
        /// <param name="userTypeId">User type id</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetInspectionTypes(int userTypeId);

        /// <summary>
        /// This method is used to generate the QR code
        /// </summary>
        /// <param name="userId">User id of the user</param>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GenerateQRCode(string userId);

        /// <summary>
        /// This method is used to get all inspection check lists with filters
        /// </summary>
        /// <returns>Response object</returns>
        Task<HttpResponseDto> GetInspectionCheckListsWithFilter(GetInspectionCheckListsWithFilterRequest inputObject);
    }
}
