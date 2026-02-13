using System;
using VehicleInspection.HttpResponseResult;
using VehicleInspection.HelperClass;
using app.vehicleinspection.com.Interfaces;
using System.Text.RegularExpressions;

namespace app.vehicleinspection.com.Implementation
{
    public class Validation
    {
        /// <summary>
        /// This variable used to store the logging object.
        /// </summary>
        private readonly ILog _logger;
        /// <summary>
        /// This variable used to store the Http Response Dto object.
        /// </summary>
        private readonly HttpResponseDto _httpResponseDto = null;

        public Validation(ILog logger, HttpResponseDto httpResponseDto)
        {
            this._logger = logger;
            _httpResponseDto = httpResponseDto;
        }

        /// <summary>
        /// This method is used to verify the User Id
        /// </summary>
        /// <param name="userId">User id of the user</param>
        /// <returns>Returns Tuple object</returns>
        public void UserIdValidation(string userId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(userId) || userId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a User ID";
                }
                else if (!Regex.IsMatch(userId.Trim(), @"^[a-zA-Z0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter valid user details";
                }
                else if (!Regex.IsMatch(userId, @"^.{3,15}$"))
                {
                    _httpResponseDto.Result = "Please enter valid user details";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the password
        /// </summary>
        /// <param name="password">Password of the user</param>
        /// <returns>Returns Tuple object</returns>
        public void PasswordValidation(string password)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(password) || password.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Password";
                }
                else if (!Regex.IsMatch(password, @"^.{1,20}$"))
                {
                    _httpResponseDto.Result = "Please enter valid user details";
                }
                else
                {
                    _httpResponseDto.IsError = false;
                    _httpResponseDto.StatusCode = 200;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Vehicle Number
        /// </summary>
        /// <param name="vehicleNumber">Vehicle Number</param>
        /// <returns>Returns Tuple object</returns>
        public void VehicleNumberValidation(string vehicleNumber)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(vehicleNumber) || vehicleNumber.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Vehicle Number";
                }
                else if (!Regex.IsMatch(vehicleNumber, @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Vehicle Number";
                }
                else if (!Regex.IsMatch(vehicleNumber, @"^.{1,5}$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Vehicle Number";
                }
                else
                {
                    _httpResponseDto.IsError = false;
                    _httpResponseDto.StatusCode = 200;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Inspection Type Id
        /// </summary>
        /// <param name="inspectionTypeId">Inspection TypeId</param>
        /// <returns>Returns Tuple object</returns>
        public void InspectionTypeIdValidation(string inspectionTypeId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(inspectionTypeId) || inspectionTypeId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Inspection Type Id";
                }
                else if (!int.TryParse(inspectionTypeId, out int intId))
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Type Id";
                }
                else if (intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Type Id";
                }
                else
                {
                    _httpResponseDto.IsError = false;
                    _httpResponseDto.StatusCode = 200;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the EquipmentMapId
        /// </summary>
        /// <param name="equipmentMapId">Equipment Map Id</param>
        /// <returns>Returns Tuple object</returns>
        public void EquipmentMapIdValidation(string equipmentMapId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(equipmentMapId) || equipmentMapId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Equipment Map Id";
                }
                else if (!Regex.IsMatch(equipmentMapId, @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Equipment Map Id";
                }
                else if (!int.TryParse(equipmentMapId, out int intId))
                {
                    _httpResponseDto.Result = "Please enter a valid Equipment Map Id";
                }
                else if (intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Equipment Map Id";
                }
                else
                {
                    _httpResponseDto.IsError = false;
                    _httpResponseDto.StatusCode = 200;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Symptom Id
        /// </summary>
        /// <param name="symptomId">Symptom Id</param>
        /// <returns>Returns Tuple object</returns>
        public void SymptomIdValidation(string symptomId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(symptomId) || symptomId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Symptom Id";
                }
                else if (!Regex.IsMatch(symptomId, @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Symptom Id";
                }
                else if (!int.TryParse(symptomId, out int intSymptom))
                {
                    _httpResponseDto.Result = "Please enter a valid Symptom Id";
                }
                else if (intSymptom == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Symptom Id";
                }
                else
                    _httpResponseDto.StatusCode = 200;
            }
        }

        /// <summary>
        /// This method is used to verify the Inspection Status Id
        /// </summary>
        /// <param name="inspectionStatusId">Inspection Status Id</param>
        /// <returns>Returns Tuple object</returns>
        public void UpdateInspectionStatusIdValidation(string inspectionStatusId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(inspectionStatusId) || inspectionStatusId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter an Inspection Status Id";
                }
                else if (!Regex.IsMatch(inspectionStatusId.Trim(), @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Status Id";
                }
                else if (Convert.ToInt32(inspectionStatusId) != 0 && Convert.ToInt32(inspectionStatusId) != 1)
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Status Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Inspection Id
        /// </summary>
        /// <param name="inspectionId">Inspection Id</param>
        /// <returns>Returns Tuple object</returns>
        public void InspectionIdValidation(string inspectionId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(inspectionId) || inspectionId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter an Inspection Id";
                }
                else if (!Regex.IsMatch(inspectionId.Trim(), @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Id";
                }
                else if (!int.TryParse(inspectionId, out int intId))
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Id";
                }
                else if (intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Old Password
        /// </summary>
        /// <param name="oldPassword">Old Password</param>
        /// <returns>Returns Tuple object</returns>
        public void OldPasswordValidation(string oldPassword)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(oldPassword) || oldPassword.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Current Password";
                    return;
                }

                try
                {
                    oldPassword = HelperClass.DecryptStringAES(oldPassword);
                }
                catch (Exception decrptEx)
                {
                    _logger.Error($"{GetType().FullName},OldPasswordValidation: Exception OldPassword: {decrptEx.Message}");
                    _httpResponseDto.Result = "Please enter a valid Current Password";
                    return;
                }

                _httpResponseDto.StatusCode = 200;
                _httpResponseDto.IsError = false;
            }
        }

        /// <summary>
        /// This method is used to verify the New Password
        /// </summary>
        /// <param name="newPassword">New Password</param>
        /// <returns>Returns Tuple object</returns>
        public void NewPasswordValidation(string newPassword)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(newPassword) || newPassword.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a New Password";
                    return;
                }

                try
                {
                    newPassword = HelperClass.DecryptStringAES(newPassword);
                }
                catch (Exception decrptEx)
                {
                    _logger.Error($"{GetType().FullName},NewPasswordValidation: Exception NewPassword: {decrptEx.Message}");
                    _httpResponseDto.Result = "Please enter a valid New Password";
                    return;
                }

                if (newPassword.Length < 3 || newPassword.Length > 20)
                {
                    _httpResponseDto.Result = "New Password must be between 3 and 20 and allows all characters & symbols";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Confirm New Password
        /// </summary>
        /// <param name="confirmNewPassword">Confirm New Password</param>
        /// <returns>Returns Tuple object</returns>
        public void ConfirmNewPasswordValidation(string confirmNewPassword)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(confirmNewPassword) || confirmNewPassword.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Confirm Password";
                    return;
                }

                try
                {
                    confirmNewPassword = HelperClass.DecryptStringAES(confirmNewPassword);
                }
                catch (Exception decrptEx)
                {
                    _logger.Error($"{GetType().FullName},ConfirmNewPasswordValidation: Exception ConfirmNewPassword: {decrptEx.Message}");
                    _httpResponseDto.Result = "Please enter a valid Confirm Password";
                    return;
                }

                _httpResponseDto.IsError = false;
                _httpResponseDto.StatusCode = 200;
            }
        }
    }
}
