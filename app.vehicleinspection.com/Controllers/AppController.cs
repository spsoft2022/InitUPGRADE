using app.vehicleinspection.com.DomainClasses;
using app.vehicleinspection.com.Implementation;
using app.vehicleinspection.com.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using VehicleInspection.HelperClass;
using VehicleInspection.HttpResponseResult;
using VehicleInspection.ILog;
using VehicleInspection.ListExtension;
using VehicleInspection.StringExtension;
using VehicleInspection.Validation;

namespace app.vehicleinspection.com.Controllers
{
    /// <summary>
    /// This controller used for app services.
    /// </summary>
    [Produces("application/json")]
    [EnableCors("CorsPolicy")]
    [Route("[controller]")]
    [ApiController]
    public class AppController : Controller
    {
        /// <summary>
        /// This variable used to store the logging object.
        /// </summary>
        private readonly VehicleInspection.ILog.ILog _logger;

        /// <summary>
        /// This variable used to store the app repository object.
        /// </summary>
        private readonly IAppRepository _appRepository;

        /// <summary>
        /// This variable used to store the hosting environment object.
        /// </summary>
        private readonly IHostingEnvironment _hostingEnvironment;

        /// <summary>
        /// This variable used to store the Http Response Dto object.
        /// </summary>
        private readonly HttpResponseDto _httpResponseDto = null;

        public AppController(ILog logger, IAppRepository appRepository, IHostingEnvironment hostingEnvironment)
        {
            this._logger = logger;
            this._appRepository = appRepository;
            this._hostingEnvironment = hostingEnvironment;
            _httpResponseDto = new HttpResponseDto() { IsError = false, StatusCode = 200 };
        }

        /// <summary>
        /// This method is used to get the app theme
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetAppTheme")]
        public async Task<IActionResult> GetAppTheme()
        {
            string methodName = "GetAppTheme";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetAppTheme();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to verify the login of the user
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("AppLogin")]
        public async Task<IActionResult> AppLogin([FromBody] UserLoginRequest inputObject)
        {
            string methodName = "AppLogin";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {

                try
                {
                    inputObject.UserID = HelperClass.DecryptStringAES(inputObject.UserID);
                }
                catch (Exception decrptEx)
                {
                    _logger.Error($"{GetType().FullName},UserIdValidation: Exception UserID: {decrptEx.Message}");
                    return HttpResponseResult.ResultHandling(StatusCode(400, new { Message = "Please enter a valid User ID" }));
                }

                try
                {
                    inputObject.Password = HelperClass.DecryptStringAES(inputObject.Password);
                }
                catch (Exception decrptEx)
                {
                    _logger.Error($"{GetType().FullName},UserIdValidation: Exception UserID: {decrptEx.Message}");
                    return HttpResponseResult.ResultHandling(StatusCode(400, new { Message = "Please enter a valid Password" }));
                }

                (new Validation(_logger, _httpResponseDto)).UserIdValidation(inputObject.UserID);
                (new Validation(_logger, _httpResponseDto)).PasswordValidation(inputObject.Password);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.AppLogin(inputObject);
                if (response.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
                }

                UserLoginResponse tokenResponse = response.Result as UserLoginResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector && tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, new { Message = "Please enter valid user details" }));
                }

                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        ///<summary>
        ///This method is used to change old password to new password
        ///</summary>
        ///<returns>ActionResult</returns>
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePassword inputObject)
        {
            string methodName = "ChangePassword";
            _logger.Information($"{GetType().FullName},{methodName}:Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).OldPasswordValidation(inputObject.OldPassword);
                (new Validation(_logger, _httpResponseDto)).NewPasswordValidation(inputObject.NewPassword);
                (new Validation(_logger, _httpResponseDto)).ConfirmNewPasswordValidation(inputObject.ConfirmNewPassword);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (inputObject.OldPassword == inputObject.NewPassword)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Current Password and New Password should not be same"));
                }

                if (inputObject.NewPassword != inputObject.ConfirmNewPassword)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "The New Password and its Confirm Password do not match"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                HttpResponseDto response = await _appRepository.ChangePassword(inputObject, tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the inspection types
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetInspectionTypes")]
        public async Task<IActionResult> GetInspectionTypes()
        {
            string methodName = "GetInspectionTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.Driver && tokenResponse.UserTypeId != (int)UserType.VehicleInspector
                    && tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetInspectionTypes(tokenResponse.UserTypeId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the vehicle details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("GetVehicleDetails")]
        public async Task<IActionResult> GetVehicleDetails([FromBody] GetVehicleDetailsRequest inputObject)
        {
            string methodName = "GetVehicleDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector && tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(inputObject.VehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                GetVehicleDetailsDBClass getVehicleDetailsDBClass = HelperClass.ConvertObject<GetVehicleDetailsDBClass>(inputObject);
                getVehicleDetailsDBClass.UserTypeId = tokenResponse.UserTypeId;

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetVehicleDetails(getVehicleDetailsDBClass);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the inspection form details
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("GetInspectionFormDetails")]
        public async Task<IActionResult> GetInspectionFormDetails([FromBody] GetInspectionFormDetailsRequest inputObject)
        {
            string methodName = "GetInspectionFormDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector && tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(inputObject.VehicleNumber);
                (new Validation(_logger, _httpResponseDto)).InspectionTypeIdValidation(inputObject.InspectionTypeId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetInspectionFormDetails(inputObject, tokenResponse.UserId, tokenResponse.UserTypeId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to save the inspection form details
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("SaveInspectionFormDetails")]
        public async Task<IActionResult> SaveInspectionFormDetails([FromBody] SaveInspectionDetailsInput inputObject)
        {
            string methodName = "SaveInspectionFormDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                if (inputObject == null)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a details properly"));
                }

                if (inputObject.inspectionObj == null)
                {
                    _logger.Error($"{GetType().FullName},{methodName}: inputObject.inspectionObj null");
                }

                if (inputObject.inspectionDetailsImages == null)
                {
                    _logger.Error($"{GetType().FullName},{methodName}: inputObject.inspectionDetailsImages null");
                }

                if (inputObject.inspectionObj.Count == 0)
                {
                    _logger.Error($"{GetType().FullName},{methodName}: inputObject.inspectionObj count: " + inputObject.inspectionObj.Count);
                    _logger.Error($"{GetType().FullName},{methodName}: inputObject.inspectionDetailsImages count: " + inputObject.inspectionDetailsImages.Count);
                    _logger.Error($"{GetType().FullName},{methodName}: inputObject.InspectionTypeId: " + inputObject.InspectionTypeId);
                    _logger.Error($"{GetType().FullName},{methodName}: inputObject.VehicleNumber: " + inputObject.VehicleNumber);
                }

                string token = HttpContext.Request.Headers["Token"].FirstOrDefault();
                if (string.IsNullOrEmpty(token) || token.Trim().Length == 0)
                {
                    _logger.Information($"{GetType().FullName},{methodName}: Token");
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Token"));
                }

                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = token });
                if (verifyTokenDto.StatusCode != 200)
                {
                    _logger.Information($"{GetType().FullName},{methodName}: VerifyUserToken");
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector && tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(inputObject.VehicleNumber);
                (new Validation(_logger, _httpResponseDto)).InspectionTypeIdValidation(inputObject.InspectionTypeId);

                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                int intId = 0;
                if (inputObject.inspectionObj == null || inputObject.inspectionObj.Count == 0)
                {
                    try
                    {
                        _logger.Information($"{GetType().FullName},{methodName}: CategoryId" + inputObject.inspectionObj[0].EquipementMapId);
                    }
                    catch (Exception ex)
                    {
                        _logger.Information($"{GetType().FullName},{methodName}: CategoryId" + ex.Message);
                    }

                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter details properly"));
                }

                foreach (InspectionDetails inspectionDetails in inputObject.inspectionObj)
                {
                    if (string.IsNullOrEmpty(inspectionDetails.CategoryId) || inspectionDetails.CategoryId.Trim().Length == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Category Id"));
                    }

                    if (!Regex.IsMatch(inspectionDetails.CategoryId, @"^[0-9]+$"))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Category Id"));
                    }

                    if (!int.TryParse(inspectionDetails.CategoryId, out intId))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Category Id"));
                    }

                    if (intId == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Category Id"));
                    }

                    if (!string.IsNullOrEmpty(inspectionDetails.SubCategoryId) && inspectionDetails.SubCategoryId.Trim().Length > 0)
                    {
                        if (!Regex.IsMatch(inspectionDetails.SubCategoryId, @"^[0-9]+$"))
                        {
                            return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Sub Category Id"));
                        }

                        if (!int.TryParse(inspectionDetails.SubCategoryId, out intId))
                        {
                            return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Sub Category Id"));
                        }

                        if (intId == 0)
                        {
                            return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Sub Category Id"));
                        }

                        if (!string.IsNullOrEmpty(inspectionDetails.Description))
                        {
                            inspectionDetails.Description = inspectionDetails.Description.TrimMidSpaces();
                            inspectionDetails.Description = inspectionDetails.Description.CapitalizeFirstLetter();

                            if (inspectionDetails.Description.Trim().Length > 1000)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Description exceeded the maximum length"));
                            }
                        }
                    }

                    (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(inspectionDetails.EquipementMapId);
                    if (_httpResponseDto.StatusCode != 200)
                        return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                    if (string.IsNullOrEmpty(inspectionDetails.DefectStatus) || inspectionDetails.DefectStatus.Trim().Length == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Defect Status"));
                    }

                    if (!Regex.IsMatch(inspectionDetails.DefectStatus, @"^[0-9]+$"))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Defect Status"));
                    }

                    if (!int.TryParse(inspectionDetails.DefectStatus, out intId))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Defect Status"));
                    }

                    if (intId != 1 && intId != 2)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Defect Status"));
                    }

                    if (intId == 2)
                    {
                        (new Validation(_logger, _httpResponseDto)).SymptomIdValidation(inspectionDetails.SymptomId);

                        if (_httpResponseDto.StatusCode != 200)
                            return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));
                    }

                    inspectionDetails.DefectStatus = (intId == 2) ? "1" : "0";
                }

                List<DBInspectionDetailsImagePaths> imagesList = new List<DBInspectionDetailsImagePaths>();
                if (inputObject.inspectionDetailsImages != null && inputObject.inspectionDetailsImages.Count > 0)
                {
                    foreach (InspectionDetailsImages inspectionDetailsImage in inputObject.inspectionDetailsImages)
                    {
                        (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(inspectionDetailsImage.EquipementMapId);

                        (new Validation(_logger, _httpResponseDto)).SymptomIdValidation(inspectionDetailsImage.SymptomId);
                        if (_httpResponseDto.StatusCode != 200)
                            return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));
                    }

                    string rootpath = _hostingEnvironment.WebRootPath + @"/Images/InspectionImages/";

                    // Create a Inspection root folder
                    bool exists = System.IO.Directory.Exists(rootpath);
                    if (!exists)
                        System.IO.Directory.CreateDirectory(rootpath);

                    string VehiclePath = rootpath + inputObject.VehicleNumber;

                    // Create a vehicle folder
                    bool VehiclePathexists = System.IO.Directory.Exists(VehiclePath);
                    if (!VehiclePathexists)
                        System.IO.Directory.CreateDirectory(VehiclePath);

                    string tripPath = Path.Combine(VehiclePath, inputObject.InspectionTypeId);
                    // Create a Inspection type folder
                    bool tripexists = System.IO.Directory.Exists(tripPath);
                    if (!tripexists)
                        System.IO.Directory.CreateDirectory(tripPath);

                    string datePath = Path.Combine(tripPath, DateTime.Now.Date.ToString("yyyy-MM-dd"));
                    // Create a Inspection type folder
                    bool datePatheEists = System.IO.Directory.Exists(datePath);
                    if (!datePatheEists)
                        System.IO.Directory.CreateDirectory(datePath);

                    string userType = Path.Combine(datePath, tokenResponse.UserId);
                    // Create a Inspection type folder
                    bool userTypeEists = System.IO.Directory.Exists(userType);
                    if (!userTypeEists)
                        System.IO.Directory.CreateDirectory(userType);

                    if (inputObject.inspectionDetailsImages.Count > 0)
                    {
                        var duplicateImageList = inputObject.inspectionDetailsImages.GetAllRepeated(z => new { z.EquipementMapId, z.SymptomId }).ToList();
                        if (duplicateImageList.Count > 1)
                        {
                            inputObject.inspectionDetailsImages.GetAllRepeated(z => new { z.EquipementMapId, z.SymptomId }).ToList()
                                .ForEach(z => _logger.Error($"{GetType().FullName},{methodName}: Duplicate images are saved: EquipmentMapId: {z.EquipementMapId}, SymptomId: {z.SymptomId}"));
                            return HttpResponseResult.ResultHandling(StatusCode(500, "Duplicate Inspection form data found"));
                        }
                    }

                    foreach (InspectionDetailsImages insImg in inputObject.inspectionDetailsImages)
                    {
                        string imagePath1 = string.Empty;
                        string imagePath2 = string.Empty;
                        string imagePath3 = string.Empty;
                        string imagePath4 = string.Empty;

                        if (insImg.Image1 != null && insImg.Image1.Length > 0)
                            using (Image image = Image.FromStream(new MemoryStream(insImg.Image1)))
                            {
                                imagePath1 = Path.Combine(userType, Guid.NewGuid() + ".jpg");
                                image.Save(imagePath1, ImageFormat.Jpeg);
                            }

                        if (insImg.Image2 != null && insImg.Image2.Length > 0)
                            using (Image image = Image.FromStream(new MemoryStream(insImg.Image2)))
                            {
                                imagePath2 = Path.Combine(userType, Guid.NewGuid() + ".jpg");
                                image.Save(imagePath2, ImageFormat.Jpeg);
                            }

                        if (insImg.Image3 != null && insImg.Image3.Length > 0)
                            using (Image image = Image.FromStream(new MemoryStream(insImg.Image3)))
                            {
                                imagePath3 = Path.Combine(userType, Guid.NewGuid() + ".jpg");
                                image.Save(imagePath3, ImageFormat.Jpeg);
                            }

                        if (insImg.Image4 != null && insImg.Image4.Length > 0)
                            using (Image image = Image.FromStream(new MemoryStream(insImg.Image4)))
                            {
                                imagePath4 = Path.Combine(userType, Guid.NewGuid() + ".jpg");
                                image.Save(imagePath4, ImageFormat.Jpeg);
                            }

                        imagePath1 = imagePath1.Replace(rootpath, string.Empty);
                        imagePath2 = imagePath2.Replace(rootpath, string.Empty);
                        imagePath3 = imagePath3.Replace(rootpath, string.Empty);
                        imagePath4 = imagePath4.Replace(rootpath, string.Empty);

                        imagesList.Add(new DBInspectionDetailsImagePaths { fld_equipmentId = Convert.ToInt32(insImg.EquipementMapId), fld_symptomId = Convert.ToInt32(insImg.SymptomId), fld_imagepath1 = imagePath1, fld_imagepath2 = imagePath2, fld_imagepath3 = imagePath3, fld_imagepath4 = imagePath4 });
                    }
                }

                DBSaveInspectionDetailsInput saveInspectionDetailsDBInput = new DBSaveInspectionDetailsInput
                {
                    UserId = tokenResponse.UserId,
                    VehicleNumber = inputObject.VehicleNumber,
                    InspectionTypeId = Convert.ToInt32(inputObject.InspectionTypeId)
                };

                List<DBInspectionDetails> dBInspectionDetails = new List<DBInspectionDetails>();
                foreach (InspectionDetails inspectionDetails in inputObject.inspectionObj)
                {
                    DBInspectionDetails dbInsDetails = new DBInspectionDetails
                    {
                        fld_equipmentId = Convert.ToInt32(inspectionDetails.EquipementMapId),
                        fld_defectstatus = Convert.ToInt32(inspectionDetails.DefectStatus),
                        fld_description = inspectionDetails.Description,
                        fld_inspectionstatusId = (int)InspectionStatus.New,
                        SymptomId = inspectionDetails.SymptomId
                    };

                    dBInspectionDetails.Add(dbInsDetails);
                }

                saveInspectionDetailsDBInput.inspectionObj = dBInspectionDetails;
                saveInspectionDetailsDBInput.inspectionDetailsImages = imagesList;

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.SaveInspectionFormDetails(saveInspectionDetailsDBInput);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.StackTrace}");

                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the symptoms
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetSymptoms/{eqptmapId}")]
        public async Task<IActionResult> GetSymptoms(string eqptmapId)
        {
            string methodName = "GetSymptoms";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.Driver && tokenResponse.UserTypeId != (int)UserType.VehicleInspector)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(eqptmapId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetSymptoms(eqptmapId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method used to get the Vehicle Details with last inspection submitted and inspected
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetInspectorVehicleDetails/{vehicleNumber}")]
        public async Task<IActionResult> GetInspectorVehicleDetails(string vehicleNumber)
        {
            string methodName = "GetInspectorVehicleDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(vehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetInspectorVehicleDetails(vehicleNumber, tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the inspection list
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetInspectionList")]
        public async Task<IActionResult> GetInspectionList()
        {
            string methodName = "GetInspectionList";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetInspectionList();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to view the vehicle category defects view
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetVehicleCategoryViewDefects/{vehicleNumber}")]
        public async Task<IActionResult> GetVehicleCategoryViewDefects(string vehicleNumber)
        {
            string methodName = "GetVehicleCategoryViewDefects";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(vehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetVehicleCategoryViewDefects(vehicleNumber);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method used to get the Vehicle Insperction Status
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetVehicleInspectionStatus")]
        public async Task<IActionResult> GetVehicleInspectionStatus()
        {
            string methodName = "GetVehicleInspectionStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.GetVehicleInspectionStatus(tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update defect inspection details
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateInspectionDefectStatus")]
        public async Task<IActionResult> UpdateInspectionDefectStatus([FromBody] UpdateInspectionDefectStatusRequest inputObject)
        {
            string methodName = "UpdateInspectionDefectStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).InspectionIdValidation(inputObject.InspectionId);
                (new Validation(_logger, _httpResponseDto)).UpdateInspectionStatusIdValidation(inputObject.InspectionStatusId); // 0-Approved 1-Rejected
                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(inputObject.VehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                JObject jObject = (JObject)JToken.FromObject(inputObject);
                jObject["InspectorId"] = tokenResponse.UserId;

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.UpdateInspectionDefectStatus(jObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the driver inspection last status
        /// </summary>        
        /// <returns>Action Result</returns>
        [HttpGet("DiverInspectionLastStatus")]
        public async Task<IActionResult> DiverInspectionLastStatus()
        {
            string methodName = "DiverInspectionLastStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.DiverInspectionLastStatus(tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to refresh the token
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("RefreshUserToken")]
        public async Task<IActionResult> RefreshUserToken()
        {
            string methodName = "RefreshUserToken";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.RefreshUserToken(HttpContext.Request.Headers["Token"].FirstOrDefault());
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to logout from the application
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("UserLogout")]
        public async Task<IActionResult> UserLogout()
        {
            string methodName = "UserLogout";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _appRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Unauthorized access token"));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.VehicleInspector && tokenResponse.UserTypeId != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.UserLogout(tokenResponse.UserId.ToString());
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to logout from the application
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("VerifyQRCode")]
        public async Task<IActionResult> VerifyQRCode()
        {
            string methodName = "VerifyQRCode";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                string appConfigurationToken = HttpContext.Request.Headers["AppConfigurationToken"].FirstOrDefault();
                if (string.IsNullOrEmpty(appConfigurationToken) || appConfigurationToken.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an App Configuration Token"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _appRepository.VerifyQRCode(appConfigurationToken);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is get the webroot url of the app project
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetAppWebrootUrl")]
        public IActionResult GetAppWebrootUrl()
        {
            string methodName = "GetAppWebrootUrl";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = _appRepository.GetAppWebrootUrl();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }
    }
}
