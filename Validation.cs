using System;
using VehicleInspection.HttpResponseResult;
using System.Text.RegularExpressions;
//using operations.vehicleinspection.com.Interfaces;
//using operations.vehicleinspection.com.DomainClasses;
//using app.vehicleinspection.com.Interfaces;
//using VehicleInspection.OperationStatus;

namespace VehicleInspection.Validation
{
    public class Validation
    {
        /// <summary>
        /// This variable used to store the logging object.
        /// </summary>
        private readonly VehicleInspection.ILog.ILog _logger;

        /// <summary>
        /// This variable used to store the Http Response Dto object.
        /// </summary>
        private readonly HttpResponseDto _httpResponseDto = null;

        public Validation(VehicleInspection.ILog.ILog logger, HttpResponseDto httpResponseDto)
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
                    oldPassword =VehicleInspection.HelperClass.HelperClass.DecryptStringAES(oldPassword);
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
                    newPassword =VehicleInspection.HelperClass.HelperClass.DecryptStringAES(newPassword);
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
                    confirmNewPassword = VehicleInspection.HelperClass.HelperClass.DecryptStringAES(confirmNewPassword);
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

        ////////////////////////////////////////////////////////////////////////////////
        /// <summary>
        /// This method is used to verify the first name
        /// </summary>
        /// <param name="firstName">First Name</param>
        public void FirstNameValidation(string firstName)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(firstName) || firstName.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a First Name";
                }
                else if (!Regex.IsMatch(firstName.Trim(), @"^[a-zA-Z- ']+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z), symbols (’-) and space";
                }
                else if (!Regex.IsMatch(firstName.Trim(), @"^.{2,30}$"))
                {
                    _httpResponseDto.Result = "First Name must be between 2 and 30 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the last name
        /// </summary>
        /// <param name="lastName">Last Name</param>
        public void LastNameValidation(string lastName)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(lastName) || lastName.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Last Name";
                }
                else if (!Regex.IsMatch(lastName.Trim(), @"^[a-zA-Z- ']+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z), symbols (’-) and space";
                }
                else if (!Regex.IsMatch(lastName.Trim(), @"^.{1,30}$"))
                {
                    _httpResponseDto.Result = "Last Name must be between 1 and 30 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Email Address
        /// </summary>
        /// <param name="emailAddress">Email Address</param>
        public void EmailAddressValidation(string emailAddress, bool isRequired)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (isRequired && (string.IsNullOrEmpty(emailAddress) || emailAddress.Trim().Length == 0))
                {
                    _httpResponseDto.Result = "Please enter a Email Address";
                    return;
                }
                else if (!string.IsNullOrEmpty(emailAddress))
                {
                    if (!Regex.IsMatch(emailAddress.Trim(),
                  @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                  @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                  RegexOptions.IgnoreCase))
                    {
                        _httpResponseDto.Result = "Please enter a valid email address";
                        return;
                    }
                    else if (!Regex.IsMatch(emailAddress, @"^.{6,50}$"))
                    {
                        _httpResponseDto.Result = "Email Address must be between 6 to 50 characters";
                        return;
                    }
                }

                _httpResponseDto.StatusCode = 200;
                _httpResponseDto.IsError = false;
            }
        }

        /// <summary>
        /// This method is used to verify the Mobile Number
        /// </summary>
        /// <param name="mobileNumber">Mobile Number</param>
        public void MobileNumberValidation(string mobileNumber, bool isRequired)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (isRequired && (string.IsNullOrEmpty(mobileNumber) || mobileNumber.Trim().Length == 0))
                {
                    _httpResponseDto.Result = "Please enter a Email Address";
                    return;
                }
                else if (!string.IsNullOrEmpty(mobileNumber) && mobileNumber.Trim().Length > 0)
                {
                    if (!Regex.IsMatch(mobileNumber, @"^[0-9]{7,10}$"))
                    {
                        _httpResponseDto.Result = "Please enter valid mobile number";
                        return;
                    }
                }

                _httpResponseDto.StatusCode = 200;
                _httpResponseDto.IsError = false;
            }
        }

        /// <summary>
        /// This method is used to verify the Country Id
        /// </summary>
        /// <param name="countryId">CountryId</param>
        public void CountryIdValidation(string countryId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(countryId) || countryId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please select country";
                }
                else if (!Regex.IsMatch(countryId.Trim(), @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please enter a valid Country Id";
                }
                else if (!int.TryParse(countryId, out int intId))
                {
                    _httpResponseDto.Result = "Please enter a valid Country Id";
                }
                else if (intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Country Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the User Type Id
        /// </summary>
        /// <param name="userTypeId">User Type Id</param>
        public void UserTypeIdValidation(string userTypeId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(userTypeId) || userTypeId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a User Type Id";
                }
                else if (!Regex.IsMatch(userTypeId.Trim(), @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please select valid User Type";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Inspection Status Id
        /// </summary>
        /// <param name="inspectionStatusId">Inspection Status Id</param>
        /// <returns>Returns Tuple object</returns>
        public void InspectionStatusIdValidation(string inspectionStatusId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(inspectionStatusId) || inspectionStatusId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter an Inspection Status Id";
                }
                else if (!int.TryParse(inspectionStatusId, out int intId) || intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Inspection Status Id";
                }
                else if (!Enum.IsDefined(typeof(VehicleInspection.InspectionStatus.InspectionStatus), Convert.ToInt32(inspectionStatusId)))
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
        /// This method is used to verify the Operation Status Id
        /// </summary>
        /// <param name="operationStatusId">Operation Status Id</param>
        public void OperationStatusIdValidation(string operationStatusId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(operationStatusId) || operationStatusId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please select valid Operation Status";
                }
                else if (!Regex.IsMatch(operationStatusId, @"^[0-9]+$"))
                {
                    _httpResponseDto.Result = "Please select valid Operation Status";
                }
                else if (!int.TryParse(operationStatusId, out _))
                {
                    _httpResponseDto.Result = "Please select valid Operation Status";
                }
                else if (!Enum.IsDefined(typeof(VehicleInspection.OperationStatus.OperationStatus), Convert.ToInt32(operationStatusId)))
                {
                    _httpResponseDto.Result = "Please select valid Operation Status";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Category Id
        /// </summary>
        /// <param name="categoryId">Category</param>
        public void CategoryIdValidation(string categoryId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(categoryId) || categoryId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Category Id";
                }
                else if (!int.TryParse(categoryId, out int intId) || intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Category Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Category
        /// </summary>
        /// <param name="category">Category</param>
        public void CategoryValidation(string category)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(category) || category.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Category";
                }
                else if (!Regex.IsMatch(category.Trim(), @"^[a-zA-Z ]+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z) and space";
                }
                else if (!Regex.IsMatch(category.Trim(), @"^.{3,50}$"))
                {
                    _httpResponseDto.Result = "Category must be between 3 and 50 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Sub Category
        /// </summary>
        /// <param name="subCategory">Sub Category</param>
        public void SubCategoryValidation(string subCategory)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(subCategory) || subCategory.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Sub Category";
                }
                else if (!Regex.IsMatch(subCategory.Trim(), @"^[a-zA-Z ]+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z) and space";
                }
                else if (!Regex.IsMatch(subCategory.Trim(), @"^.{3,50}$"))
                {
                    _httpResponseDto.Result = "Sub Category must be between 3 and 50 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Sub Category Id
        /// </summary>
        /// <param name="subCategoryId">Sub Category Id</param>
        /// <param name="isRequired">Sub Category Id</param>
        public void SubCategoryIdValidation(string subCategoryId, bool isRequired)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (isRequired && (string.IsNullOrEmpty(subCategoryId) || subCategoryId.Trim().Length == 0))
                {
                    _httpResponseDto.Result = "Please enter a Sub Category Id";
                }
                else if (!string.IsNullOrEmpty(subCategoryId) && (!int.TryParse(subCategoryId, out int intId) || intId == 0))
                {
                    _httpResponseDto.Result = "Please enter a valid Sub Category Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Equipment
        /// </summary>
        /// <param name="equipment">Equipment</param>
        public void EquipmentValidation(string equipment)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(equipment) || equipment.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter an Equipment";
                }
                else if (!Regex.IsMatch(equipment.Trim(), @"[a-zA-Z0-9/ ]+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z), numbers, symbol (/) and space";
                }
                else if (!Regex.IsMatch(equipment.Trim(), @"^.{3,50}$"))
                {
                    _httpResponseDto.Result = "Equipment must be between 3 and 50 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Equipment Id
        /// </summary>
        /// <param name="equipmentId">Equipment</param>
        public void EquipmentIdValidation(string equipmentId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(equipmentId) || equipmentId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter an Equipment Id";
                }
                else if (!int.TryParse(equipmentId, out int intId) || intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Equipment Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Symptom
        /// </summary>
        /// <param name="symptom">Symptom</param>
        public void SymptomValidation(string symptom)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(symptom) || symptom.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Symptom";
                }
                else if (!Regex.IsMatch(symptom.Trim(), @"^[a-zA-Z0-9()/\-, ]+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z), numbers, symbols (/-,()) and space";
                }
                else if (!Regex.IsMatch(symptom.Trim(), @"^.{3,500}$"))
                {
                    _httpResponseDto.Result = "Symptom must be between 3 and 500 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Vehicle Type
        /// </summary>
        /// <param name="vehicleType">VehicleType</param>
        public void VehicleTypeValidation(string vehicleType)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(vehicleType) || vehicleType.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Vehicle Type";
                }
                else if (!Regex.IsMatch(vehicleType.Trim(), @"^[a-zA-Z0-9- ]+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z), numbers, symbol(-) and space";
                }
                else if (!Regex.IsMatch(vehicleType.Trim(), @"^.{3,50}$"))
                {
                    _httpResponseDto.Result = "Vehicle Type must be between 3 and 50 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Vehicle Type Id
        /// </summary>
        /// <param name="vehicleTypeId">Vehicle Type Id</param>
        public void VehicleTypeIdValidation(string vehicleTypeId)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(vehicleTypeId) || vehicleTypeId.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter a Vehicle Type Id";
                }
                else if (!int.TryParse(vehicleTypeId, out int intId) || intId == 0)
                {
                    _httpResponseDto.Result = "Please enter a valid Vehicle Type Id";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }

        /// <summary>
        /// This method is used to verify the Inspection Type
        /// </summary>
        /// <param name="inspectionType">Inspection Type</param>
        public void InspectionTypeValidation(string inspectionType)
        {
            if (_httpResponseDto.StatusCode == 200)
            {
                _httpResponseDto.StatusCode = 400;
                _httpResponseDto.IsError = true;

                if (string.IsNullOrEmpty(inspectionType) || inspectionType.Trim().Length == 0)
                {
                    _httpResponseDto.Result = "Please enter an Inspection Type";
                }
                else if (!Regex.IsMatch(inspectionType.Trim(), @"^[a-zA-Z ]+$"))
                {
                    _httpResponseDto.Result = "Allowed letters (A-Z, a-z) and space";
                }
                else if (!Regex.IsMatch(inspectionType, @"^.{3,10}$"))
                {
                    _httpResponseDto.Result = "Inspection Type must be between 3 and 10 characters";
                }
                else
                {
                    _httpResponseDto.StatusCode = 200;
                    _httpResponseDto.IsError = false;
                }
            }
        }
    }
}

