using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using operations.vehicleinspection.com.DomainClasses;
using operations.vehicleinspection.com.Implementation;
using operations.vehicleinspection.com.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using VehicleInspection.HelperClass;
using VehicleInspection.HttpResponseResult;
using VehicleInspection.ILog;
using VehicleInspection.StringExtension;
using VehicleInspection.Validation;

namespace operations.vehicleinspection.com.Controllers
{
    /// <summary>
    /// This controller used for back office services.
    /// </summary>
    [Produces("application/json")]
    [EnableCors("CorsPolicy")]
    [Route("[controller]")]
    [ApiController]
    public class BackOfficeController : Controller
    {
        /// <summary>
        /// This variable used to store the log object.
        /// </summary>
        private readonly VehicleInspection.ILog.ILog _logger;

        /// <summary>
        /// This variable used to store the back office object.
        /// </summary>
        private readonly IBackOfficeRepository _backOfficeRepository;

        /// <summary>
        /// This variable used to store the hosting environment object.
        /// </summary>
        private readonly IHostingEnvironment _hostingEnvironment;

        /// <summary>
        /// This variable used to store the Http Response Dto object.
        /// </summary>
        private readonly HttpResponseDto _httpResponseDto = null;

        public BackOfficeController(ILog logger, IBackOfficeRepository backOfficeRepository, IHostingEnvironment hostingEnvironment)
        {
            this._logger = logger;
            this._backOfficeRepository = backOfficeRepository;
            this._hostingEnvironment = hostingEnvironment;
            _httpResponseDto = new HttpResponseDto() { IsError = false, StatusCode = 200 };
        }

        /// <summary>
        /// This method is used to get all user types
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetUserTypes")]
        public async Task<IActionResult> GetUserTypes()
        {
            string methodName = "GetUserTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetUserTypes();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get all countries
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetCountries")]
        public async Task<IActionResult> GetCountries()
        {
            string methodName = "GetCountries";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetCountries();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to save user details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserAccountRequest inputObject)
        {
            string methodName = "CreateUser";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.FirstName = inputObject.FirstName.TrimMidSpaces();
                inputObject.FirstName = inputObject.FirstName.CapitalizeFirstLetter();

                inputObject.LastName = inputObject.LastName.TrimMidSpaces();
                inputObject.LastName = inputObject.LastName.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).FirstNameValidation(inputObject.FirstName);
                (new Validation(_logger, _httpResponseDto)).LastNameValidation(inputObject.LastName);
                (new Validation(_logger, _httpResponseDto)).EmailAddressValidation(inputObject.EmailAddress, false);
                (new Validation(_logger, _httpResponseDto)).MobileNumberValidation(inputObject.MobileNumber, false);
                if (!string.IsNullOrEmpty(inputObject.MobileNumber))
                    (new Validation(_logger, _httpResponseDto)).CountryIdValidation(inputObject.CountryId);
                (new Validation(_logger, _httpResponseDto)).UserTypeIdValidation(inputObject.UserTypeId);
                (new Validation(_logger, _httpResponseDto)).UserIdValidation(inputObject.UserId);

                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (tokenResponse.UserTypeId == (int)UserType.Administrator
                    && (Convert.ToInt32(inputObject.UserTypeId) == (int)UserType.Administrator || Convert.ToInt32(inputObject.UserTypeId) == (int)UserType.SuperAdministrator))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateUser(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the user details by user id
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetUserByID/{userId}")]
        public async Task<IActionResult> GetUserByID(string userId)
        {
            string methodName = "GetUserByID";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                    && tokenResponse.UserTypeId != (int)UserType.OperationsManager && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).UserIdValidation(userId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetUserByID(userId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update the user details
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateUserDetails")]
        public async Task<IActionResult> UpdateUserDetails([FromBody] UpdateUserDetailsRequest inputObject)
        {
            string methodName = "UpdateUserDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (string.IsNullOrEmpty(inputObject.Id) || inputObject.Id.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an Id"));
                }

                if (!Regex.IsMatch(inputObject.Id.Trim(), @"^[0-9]+$"))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Id"));
                }

                if (!int.TryParse(inputObject.Id, out int intId))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Id"));
                }

                if (intId == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Id"));
                }

                inputObject.FirstName = inputObject.FirstName.TrimMidSpaces();
                inputObject.FirstName = inputObject.FirstName.CapitalizeFirstLetter();

                inputObject.LastName = inputObject.LastName.TrimMidSpaces();
                inputObject.LastName = inputObject.LastName.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).FirstNameValidation(inputObject.FirstName);
                (new Validation(_logger, _httpResponseDto)).LastNameValidation(inputObject.LastName);
                (new Validation(_logger, _httpResponseDto)).EmailAddressValidation(inputObject.EmailAddress, false);
                (new Validation(_logger, _httpResponseDto)).MobileNumberValidation(inputObject.MobileNumber, false);
                if (!string.IsNullOrEmpty(inputObject.MobileNumber) && inputObject.MobileNumber.Trim().Length > 0)
                    (new Validation(_logger, _httpResponseDto)).CountryIdValidation(inputObject.CountryId);
                (new Validation(_logger, _httpResponseDto)).UserTypeIdValidation(inputObject.UserTypeId);
                (new Validation(_logger, _httpResponseDto)).UserIdValidation(inputObject.UserId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (tokenResponse.UserTypeId == (int)UserType.Administrator
                    && (Convert.ToInt32(inputObject.UserTypeId) == (int)UserType.SuperAdministrator || Convert.ToInt32(inputObject.UserTypeId) == (int)UserType.Administrator))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateUserDetails(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to delete the user
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteUser/{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            string methodName = "DeleteUser";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).UserIdValidation(userId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteUser(userId, tokenResponse);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This metohod is used to preview the import drivers data
        /// </summary>
        /// <param name="formFile">FormFile to select the .csv file</param>
        /// <returns>Action Result</returns>
        [HttpPost("PreviewImportDriverData")]
        public async Task<IActionResult> PreviewImportDriverData(IFormFile formFile, CancellationToken cancellationToken)
        {
            string methodName = "PreviewImportDriverData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            DataTable failedTable = GetDriverDataTable();

            HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
            if (verifyTokenDto.StatusCode != 200)
            {
                return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
            }

            VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
            if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                 && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
            }

            if (formFile == null || formFile.Length <= 0)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a .csv file"));
            }

            if (!Path.GetExtension(formFile.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a .csv file"));
            }

            var list = new List<UserInfo>();
            DataTable dataTable = GetDriverDataTable();

            try
            {
                if (Path.GetExtension(formFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = new MemoryStream())
                    {
                        await formFile.CopyToAsync(stream, cancellationToken);

                        using (var package = new ExcelPackage(stream))
                        {
                            ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                            var rowCount = worksheet.Dimension.Rows;

                            int userIdColumn = worksheet.GetColumnByName("Code");
                            int firstNameColumn = worksheet.GetColumnByName("First name");
                            int lastNameColumn = worksheet.GetColumnByName("Last name");
                            int passwordColumn = worksheet.GetColumnByName("Password");

                            if (userIdColumn < 0)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                            }

                            if (firstNameColumn < 0)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                            }

                            if (lastNameColumn < 0)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                            }

                            if (passwordColumn < 0)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                            }

                            for (int row = 2; row <= rowCount; row++)
                            {
                                string userId = worksheet.Cells[row, userIdColumn].Value?.ToString().Trim();
                                string firstName = worksheet.Cells[row, firstNameColumn].Value?.ToString().Trim();
                                string lastName = worksheet.Cells[row, lastNameColumn].Value?.ToString().Trim();
                                string password = (worksheet.Cells[row, passwordColumn] != null && worksheet.Cells[row, passwordColumn].Value != null) ? worksheet.Cells[row, passwordColumn].Value.ToString().Trim() : string.Empty;
                                password = (password.Length > 0) ? password : userId; // Set User id, if Password is empty

                                if (string.IsNullOrEmpty(userId) || userId.Trim().Length == 0)
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(userId.Trim(), @"^[a-zA-Z0-9]+$"))
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(userId, @"^.{3,15}$"))
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (string.IsNullOrEmpty(firstName) || firstName.Trim().Length == 0)
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(firstName, @"^[a-zA-Z ']+$"))
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(firstName, @"^.{2,30}$"))
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                }

                                if (string.IsNullOrEmpty(lastName) || lastName.Trim().Length == 0)
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(lastName, @"^[a-zA-Z ']+$"))
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(lastName, @"^.{1,30}$"))
                                {
                                    SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, "Failed");
                                    continue;
                                }

                                list.Add(new UserInfo
                                {
                                    UserId = userId,
                                    FirstName = firstName,
                                    LastName = lastName,
                                    Password = password,
                                });
                            }
                        }
                    }
                }
                else // csv file
                {
                    string path = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string fileName = Path.GetFileName(formFile.FileName);
                    string pathName = Path.Combine(path, fileName);
                    using (FileStream stream = new FileStream(pathName, FileMode.Create))
                    {
                        formFile.CopyTo(stream);
                    }

                    var csvDataTable = new DataTable();
                    using (var csvReader = new LumenWorks.Framework.IO.Csv.CsvReader(new StreamReader(System.IO.File.OpenRead(pathName)), true, ';'))
                    {
                        csvDataTable.Load(csvReader);
                    }

                    if (csvDataTable.Columns.Count == 1)
                        using (var csvReader = new LumenWorks.Framework.IO.Csv.CsvReader(new StreamReader(System.IO.File.OpenRead(pathName)), true, ','))
                        {
                            csvDataTable = new DataTable();
                            csvDataTable.Load(csvReader);
                        }

                    System.IO.File.Delete(pathName);

                    _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");

                    if (csvDataTable.Columns.Count == 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: No columns found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (csvDataTable.Columns.Count == 1)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One colum found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (csvDataTable.Rows.Count == 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: No records found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    int userIdColumn = (csvDataTable.Columns["Code"] != null) ? csvDataTable.Columns["Code"].Ordinal : -1;
                    int firstNameColumn = (csvDataTable.Columns["First name"] != null) ? csvDataTable.Columns["First name"].Ordinal : -1;
                    int lastNameColumn = (csvDataTable.Columns["Last name"] != null) ? csvDataTable.Columns["Last name"].Ordinal : -1;
                    int passwordColumn = (csvDataTable.Columns["Password"] != null) ? csvDataTable.Columns["Password"].Ordinal : -1;

                    if (userIdColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: User Id column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (firstNameColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: First name column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (lastNameColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Last name column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (passwordColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Password column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    for (int i = 0; i < csvDataTable.Rows.Count; i++)
                    {
                        string userId = csvDataTable.Rows[i][userIdColumn].ToString();
                        string firstName = csvDataTable.Rows[i][firstNameColumn].ToString();
                        string lastName = csvDataTable.Rows[i][lastNameColumn].ToString();
                        string password = csvDataTable.Rows[i][passwordColumn].ToString();
                        string status = string.Empty;

                        if (string.IsNullOrEmpty(userId) || userId.Trim().Length == 0)
                        {
                            status = "Failed";
                            SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, status);
                            continue;
                        }

                        if (!Regex.IsMatch(userId.Trim(), @"^[a-zA-Z0-9]+$"))
                        {
                            status = "Failed";
                            SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, status);
                            continue;
                        }

                        if (!Regex.IsMatch(userId, @"^.{3,15}$"))
                        {
                            status = "Failed";
                            SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, status);
                            continue;
                        }

                        if (string.IsNullOrEmpty(firstName) || firstName.Trim().Length == 0)
                        {
                            status = "Failed";
                        }

                        if (!Regex.IsMatch(firstName, @"^[a-zA-Z- ']+$"))
                        {
                            status = "Failed";
                        }

                        if (!Regex.IsMatch(firstName, @"^.{2,30}$"))
                        {
                            status = "Failed";
                        }

                        if (string.IsNullOrEmpty(lastName) || lastName.Trim().Length == 0)
                        {
                            status = "Failed";
                        }

                        if (!Regex.IsMatch(lastName, @"^[a-zA-Z- ']+$"))
                        {
                            status = "Failed";
                        }

                        if (!Regex.IsMatch(lastName, @"^.{1,30}$"))
                        {
                            status = "Failed";
                        }

                        if (string.IsNullOrEmpty(password) || password.Trim().Length == 0)
                        {
                            status = "Failed";
                        }

                        if (!Regex.IsMatch(password, @"^.{3,20}$"))
                        {
                            status = "Failed";
                        }

                        List<UserInfo> duplicateVehicle = list.FindAll(x => x.UserId == userId && x.Status != "Failed");
                        if (duplicateVehicle.Count > 0)
                        {
                            status = "Failed";
                        }
                        else if (status != "Failed")
                            status = "New";

                        list.Add(new UserInfo
                        {
                            UserId = userId,
                            FirstName = firstName,
                            LastName = lastName,
                            Password = password,
                            Status = status,
                            Email = null,
                            PhoneNumber = null
                        });
                    }
                }

                foreach (UserInfo userInfo in list)
                {
                    DataRow dataRow = dataTable.NewRow();
                    dataRow["fld_userId"] = HelperClass.DBNull(userInfo.UserId);
                    dataRow["fld_password"] = (userInfo.Password == null || userInfo.Password.Trim().Length == 0) ? HelperClass.DBNull(userInfo.Password) : HelperClass.EncryptStringAES(userInfo.Password);
                    dataRow["fld_firstname"] = HelperClass.DBNull(userInfo.FirstName);
                    dataRow["fld_lastname"] = HelperClass.DBNull(userInfo.LastName);
                    dataRow["fld_email"] = HelperClass.DBNull(userInfo.Email);
                    dataRow["fld_phonenumber"] = HelperClass.DBNull(userInfo.PhoneNumber);
                    dataRow["fld_usertypeId"] = (int)UserType.Driver;
                    dataRow["fld_status"] = HelperClass.DBNull(userInfo.Status);
                    dataTable.Rows.Add(dataRow);
                }

                if (dataTable.Rows.Count > 0)
                {
                    HttpResponseDto response = await _backOfficeRepository.PreviewImportDriverData(dataTable, failedTable);
                    return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
                }
                else
                {
                    if (failedTable.Rows.Count > 0)
                    {
                        int failedRecordsCount = 0;
                        HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
                        List<object> objectList = new List<object>();

                        foreach (DataRow dataRow in failedTable.Rows)
                        {
                            failedRecordsCount++;
                            string userId = (dataRow["fld_userId"] != DBNull.Value && dataRow["fld_userId"].ToString().Length > 0) ? dataRow["fld_userId"].ToString() : string.Empty;
                            string firstName = (dataRow["fld_firstname"] != DBNull.Value) ? dataRow["fld_firstname"].ToString() : string.Empty;
                            string lastName = (dataRow["fld_lastname"] != DBNull.Value) ? dataRow["fld_lastname"].ToString() : string.Empty;
                            string email = (dataRow["fld_email"] != DBNull.Value) ? dataRow["fld_email"].ToString() : string.Empty;
                            string phoneNumber = (dataRow["fld_phonenumber"] != DBNull.Value) ? dataRow["fld_phonenumber"].ToString() : string.Empty;
                            string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : string.Empty;
                            string password = (dataRow["fld_password"] != DBNull.Value) ? dataRow["fld_password"].ToString() : string.Empty;
                            var record = new { UserId = userId, Password = password, FirstName = firstName, LastName = lastName, Email = email, PhoneNumber = phoneNumber, Status = status };
                            objectList.Add(record);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;

                        httpResponseDto.Result = new
                        {
                            TotalRecords = failedRecordsCount,
                            NewRecords = 0,
                            ModifiedRecords = 0,
                            NoChangeRecords = 0,
                            FailedRecords = 0,
                            RemovedRecords = 0,
                            PreviewList = objectList
                        };

                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(httpResponseDto.StatusCode, httpResponseDto.Result));
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.IndexOf("The CSV appears to be corrupt near record", StringComparison.InvariantCultureIgnoreCase) > -1)
                {
                    _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                }

                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This metohod is used to import the drivers data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("ImportDriverData")]
        public async Task<IActionResult> ImportDriverData([FromBody] List<ImportDriverDataRequest> inputObject)
        {
            string methodName = "ImportDriverData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
            if (verifyTokenDto.StatusCode != 200)
            {
                return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
            }

            VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
            if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                 && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
            }

            if (inputObject.Count == 0)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter details properly"));
            }

            try
            {
                DataTable dataTable = GetDriverDataTable();
                DataTable failedTable = GetDriverDataTable();

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");

                foreach (ImportDriverDataRequest request in inputObject)
                {
                    string userId = request.UserId;
                    string firstName = request.FirstName;
                    string lastName = request.LastName;
                    string password = request.Password;
                    DataRow dataRow = dataTable.NewRow();
                    string status = string.Empty;

                    if (string.IsNullOrEmpty(userId) || userId.Trim().Length == 0)
                    {
                        status = "Failed";
                        SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, status);
                        continue;
                    }

                    if (!Regex.IsMatch(userId.Trim(), @"^[a-zA-Z0-9]+$"))
                    {
                        status = "Failed";
                        SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, status);
                        continue;
                    }

                    if (!Regex.IsMatch(userId, @"^.{3,15}$"))
                    {
                        status = "Failed";
                        SaveDriverFailedRow(failedTable, userId, password, firstName, lastName, status);
                        continue;
                    }

                    if (string.IsNullOrEmpty(firstName) || firstName.Trim().Length == 0)
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(firstName, @"^[a-zA-Z- ']+$"))
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(firstName, @"^.{2,30}$"))
                    {
                        status = "Failed";
                    }

                    if (string.IsNullOrEmpty(lastName) || lastName.Trim().Length == 0)
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(lastName, @"^[a-zA-Z- ']+$"))
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(lastName, @"^.{1,30}$"))
                    {
                        status = "Failed";
                    }

                    if (string.IsNullOrEmpty(password) || password.Trim().Length == 0)
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(password, @"^.{3,20}$"))
                    {
                        status = "Failed";
                    }

                    dataRow["fld_userId"] = HelperClass.DBNull(request.UserId);
                    dataRow["fld_password"] = HelperClass.DBNull(request.Password.Length > 0 ? HelperClass.EncryptStringAES(request.Password) : string.Empty);
                    dataRow["fld_firstname"] = HelperClass.DBNull(request.FirstName);
                    dataRow["fld_lastname"] = HelperClass.DBNull(request.LastName);
                    dataRow["fld_email"] = HelperClass.DBNull(request.Email);
                    dataRow["fld_phonenumber"] = HelperClass.DBNull(request.PhoneNumber);
                    dataRow["fld_usertypeId"] = (int)UserType.Driver;
                    dataRow["fld_status"] = HelperClass.DBNull(status.Length == 0 ? request.Status : status);
                    dataTable.Rows.Add(dataRow);
                }

                if (dataTable.Rows.Count > 0)
                {
                    HttpResponseDto response = await _backOfficeRepository.ImportDriverData(dataTable, failedTable);
                    return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
                }
                else
                {
                    if (failedTable.Rows.Count > 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(200, failedTable));
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method used to save failed row in failed data table to preview
        /// </summary>
        /// <param name="failedTable">Failed Data Table</param>
        /// <param name="userId">User id</param>
        /// <param name="password">Password</param>
        /// <param name="firstName">First name</param>
        /// <param name="lastName">Last name</param>
        /// <param name="failedText">Failed text</param>
        private void SaveDriverFailedRow(DataTable failedTable, string userId, string password, string firstName, string lastName, string failedText)
        {
            DataRow failedRow = failedTable.NewRow();
            failedRow["fld_userId"] = userId;
            failedRow["fld_password"] = password;
            failedRow["fld_firstname"] = firstName;
            failedRow["fld_lastname"] = lastName;
            failedRow["fld_email"] = null;
            failedRow["fld_phonenumber"] = null;
            failedRow["fld_status"] = failedText;

            failedTable.Rows.Add(failedRow);
        }

        /// <summary>
        /// This method is used get the driver data table
        /// </summary>
        /// <returns>Returns datatable</returns>
        private DataTable GetDriverDataTable()
        {
            var datatable = new DataTable();
            DataColumn dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_userId",
                Caption = "fld_userId",
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_password",
                Caption = "fld_password",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_firstname",
                Caption = "fld_firstname",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_lastname",
                Caption = "fld_lastname",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_email",
                Caption = "fld_email",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_phonenumber",
                Caption = "fld_phonenumber",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_usertypeId",
                Caption = "fld_usertypeId",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_status",
                Caption = "fld_status",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            return datatable;
        }

        /// <summary>
        /// This metohod is used to preview the import vehicle data
        /// </summary>
        /// <param name="formFile">FormFile to select the .csv file</param>
        /// <returns>Action Result</returns>
        [HttpPost("PreviewImportVehicleData")]
        public async Task<IActionResult> PreviewImportVehicleData(IFormFile formFile, CancellationToken cancellationToken)
        {
            string methodName = "PreviewImportVehicleData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
            if (verifyTokenDto.StatusCode != 200)
            {
                return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
            }

            VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
            if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                 && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
            }

            if (formFile == null || formFile.Length <= 0)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a .csv file"));
            }

            if (!Path.GetExtension(formFile.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a .csv file"));
            }

            var list = new List<VehicleInfo>();
            DataTable datatable = GetVehicleDataTable();
            DataTable failedDataTable = GetVehicleDataTable();

            try
            {
                if (Path.GetExtension(formFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
                    || Path.GetExtension(formFile.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = new MemoryStream())
                    {
                        await formFile.CopyToAsync(stream, cancellationToken);

                        using (var package = new ExcelPackage(stream))
                        {
                            ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                            var rowCount = worksheet.Dimension.Rows;

                            int vehicleTypeColumn = worksheet.GetColumnByName("Vehicle type");
                            int vehicleNumberColumn = worksheet.GetColumnByName("Number");
                            int licensePlateColumn = worksheet.GetColumnByName("License Plate");
                            int odometerColumn = worksheet.GetColumnByName("Odometer");

                            if (vehicleTypeColumn < 0)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                            }

                            if (vehicleNumberColumn < 0)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                            }

                            for (int row = 2; row <= rowCount; row++)
                            {
                                string vehicleType = (worksheet.Cells[row, vehicleTypeColumn].Value != null) ? worksheet.Cells[row, vehicleTypeColumn].Value.ToString().Trim() : string.Empty;
                                string vehicleNumber = (worksheet.Cells[row, vehicleNumberColumn].Value != null) ? worksheet.Cells[row, vehicleNumberColumn].Value.ToString().Trim() : string.Empty;
                                string licensePlate = (worksheet.Cells[row, licensePlateColumn].Value != null) ? worksheet.Cells[row, licensePlateColumn].Value.ToString().Trim() : string.Empty;
                                string odometerValue = (worksheet.Cells[row, odometerColumn] != null && worksheet.Cells[row, odometerColumn].Value != null) ? worksheet.Cells[row, odometerColumn].Value.ToString().Trim() : string.Empty;

                                if (string.IsNullOrEmpty(vehicleType) || vehicleType.Trim().Length == 0)
                                {
                                    SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, "Failed");
                                    continue;
                                }

                                if (string.IsNullOrEmpty(vehicleNumber) || vehicleNumber.Length == 0)
                                {
                                    SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(vehicleNumber, @"^[0-9]+$"))
                                {
                                    SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, "Failed");
                                    continue;
                                }

                                if (!Regex.IsMatch(vehicleNumber, @"^[0-9]{1,5}$"))
                                {
                                    SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, "Failed");
                                    continue;
                                }

                                list.Add(new VehicleInfo
                                {
                                    VehicleType = vehicleType,
                                    VehicleNumber = vehicleNumber,
                                    LicensePlate = licensePlate,
                                    OdometerValue = odometerValue
                                });
                            }
                        }
                    }
                }
                else
                {
                    string path = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string fileName = Path.GetFileName(formFile.FileName);
                    string pathName = Path.Combine(path, fileName);
                    using (FileStream stream = new FileStream(pathName, FileMode.Create))
                    {
                        formFile.CopyTo(stream);
                    }

                    var csvDataTable = new DataTable();
                    using (var csvReader = new LumenWorks.Framework.IO.Csv.CsvReader(new StreamReader(System.IO.File.OpenRead(pathName)), true, ';'))
                    {
                        csvDataTable.Load(csvReader);
                    }

                    if (csvDataTable.Columns.Count == 1)
                        using (var csvReader = new LumenWorks.Framework.IO.Csv.CsvReader(new StreamReader(System.IO.File.OpenRead(pathName)), true, ','))
                        {
                            csvDataTable = new DataTable();
                            csvDataTable.Load(csvReader);
                        }

                    System.IO.File.Delete(pathName);

                    if (csvDataTable.Columns.Count == 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: No columns found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (csvDataTable.Columns.Count == 1)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (csvDataTable.Rows.Count == 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: No records found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    int vehicleTypeColumn = (csvDataTable.Columns["Vehicle type"] != null) ? csvDataTable.Columns["Vehicle type"].Ordinal : -1;
                    int vehicleNumberColumn = (csvDataTable.Columns["Number"] != null) ? csvDataTable.Columns["Number"].Ordinal : -1;
                    int licensePlateColumn = (csvDataTable.Columns["License Plate"] != null) ? csvDataTable.Columns["License Plate"].Ordinal : -1;
                    int odometerColumn = (csvDataTable.Columns["Odometer"] != null) ? csvDataTable.Columns["Odometer"].Ordinal : -1;

                    if (vehicleTypeColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Vehicle Type column not found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (vehicleNumberColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Vehicle Number column not found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    if (licensePlateColumn < 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: License plate column not found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }

                    for (int i = 0; i < csvDataTable.Rows.Count; i++)
                    {
                        string vehicleType = csvDataTable.Rows[i][vehicleTypeColumn]?.ToString();
                        string vehicleNumber = csvDataTable.Rows[i][vehicleNumberColumn]?.ToString();
                        string licensePlate = csvDataTable.Rows[i][licensePlateColumn]?.ToString();
                        string odometerValue = (odometerColumn > -1) ? csvDataTable.Rows[i][odometerColumn].ToString() : null;
                        string status = string.Empty;

                        if (string.IsNullOrEmpty(vehicleType) || vehicleType.Trim().Length == 0)
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        if (!Regex.IsMatch(vehicleType, @"^[a-zA-Z0-9- ]+$"))
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        if (!Regex.IsMatch(vehicleType, @"^.{3,50}$"))
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        if (string.IsNullOrEmpty(vehicleNumber) || vehicleNumber.Trim().Length == 0)
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        if (!int.TryParse(vehicleNumber, out int intId))
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        vehicleNumber = intId.ToString();
                        if (intId == 0)
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        if (!Regex.IsMatch(vehicleNumber, @"^.{1,5}$"))
                        {
                            status = "Failed";
                            SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                            continue;
                        }

                        List<VehicleInfo> duplicateVehicle = list.FindAll(x => x.VehicleNumber == vehicleNumber && x.Status != "Failed");
                        if (duplicateVehicle.Count > 0)
                        {
                            status = "Failed";
                        }
                        else if (status != "Failed")
                            status = "New";

                        list.Add(new VehicleInfo
                        {
                            VehicleType = vehicleType,
                            LicensePlate = licensePlate,
                            OdometerValue = odometerValue,
                            VehicleNumber = vehicleNumber,
                            Status = status
                        });
                    }
                }

                foreach (VehicleInfo vehicleInfo in list)
                {
                    DataRow dataRow = datatable.NewRow();
                    dataRow["fld_odometer"] = HelperClass.DBNull(vehicleInfo.OdometerValue);
                    dataRow["fld_vehiclenumber"] = HelperClass.DBNull(vehicleInfo.VehicleNumber);
                    dataRow["fld_vehicletype"] = HelperClass.DBNull(vehicleInfo.VehicleType);
                    dataRow["fld_status"] = HelperClass.DBNull(vehicleInfo.Status);
                    dataRow["fld_licenseplate"] = HelperClass.DBNull(vehicleInfo.LicensePlate);
                    datatable.Rows.Add(dataRow);
                }

                if (datatable.Rows.Count > 0)
                {
                    HttpResponseDto response = await _backOfficeRepository.PreviewImportVehicleData(datatable, failedDataTable);
                    return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
                }
                else
                {
                    List<object> objectList = new List<object>();
                    HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

                    int failedRecordsCount = 0;
                    if (failedDataTable.Rows.Count > 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        foreach (DataRow dataRow in failedDataTable.Rows)
                        {
                            failedRecordsCount++;
                            string vehicleNumber = (dataRow["fld_vehiclenumber"] != DBNull.Value) ? dataRow["fld_vehiclenumber"].ToString() : string.Empty;
                            string odometerValue = (dataRow["fld_odometer"] != DBNull.Value) ? dataRow["fld_odometer"].ToString() : string.Empty;
                            string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : string.Empty;
                            string vehicleType = (dataRow["fld_vehicletype"] != DBNull.Value) ? dataRow["fld_vehicletype"].ToString() : string.Empty;
                            string licensePlate = (dataRow["fld_licenseplate"] != DBNull.Value) ? dataRow["fld_licenseplate"].ToString() : string.Empty;
                            var record = new { VehicleNumber = vehicleNumber, VehicleType = vehicleType, OdometerValue = odometerValue, LicensePlate = licensePlate, Status = status };
                            objectList.Add(record);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;

                        httpResponseDto.Result = new
                        {
                            TotalRecords = failedRecordsCount,
                            NewRecords = 0,
                            ModifiedRecords = 0,
                            NoChangeRecords = 0,
                            FailedRecords = failedRecordsCount,
                            RemovedRecords = 0,
                            PreviewList = objectList
                        };

                        return HttpResponseResult.ResultHandling(StatusCode(httpResponseDto.StatusCode, httpResponseDto.Result));
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.IndexOf("The CSV appears to be corrupt near record", StringComparison.InvariantCultureIgnoreCase) > -1)
                {
                    _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                }

                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This metohod is used to import the vehicle data
        /// </summary>
        /// <param name="inputObject">List object that contain input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("ImportVehicleData")]
        public async Task<IActionResult> ImportVehicleData([FromBody] List<ImportVehicleDataRequest> inputObject)
        {
            string methodName = "ImportVehicleData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
            if (verifyTokenDto.StatusCode != 200)
            {
                return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
            }

            VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
            if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
            {
                return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
            }

            try
            {
                DataTable dataTable = GetVehicleDataTable();
                DataTable failedDataTable = GetVehicleDataTable();

                foreach (ImportVehicleDataRequest vehicleInfo in inputObject)
                {
                    string vehicleType = vehicleInfo.VehicleType;
                    string vehicleNumber = vehicleInfo.VehicleNumber;
                    string licensePlate = vehicleInfo.LicensePlate;
                    string odometerValue = vehicleInfo.OdometerValue;
                    string status = string.Empty;

                    if (string.IsNullOrEmpty(vehicleType) || vehicleType.Trim().Length == 0)
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(vehicleType, @"^[a-zA-Z0-9- ]+$"))
                    {
                        status = "Failed";
                    }

                    if (!Regex.IsMatch(vehicleType, @"^.{3,50}$"))
                    {
                        status = "Failed";
                    }

                    if (string.IsNullOrEmpty(vehicleNumber) || vehicleNumber.Trim().Length == 0)
                    {
                        status = "Failed";
                        SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                        continue;
                    }

                    if (!int.TryParse(vehicleNumber, out int intId))
                    {
                        status = "Failed";
                        SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                        continue;
                    }

                    vehicleNumber = intId.ToString();

                    if (intId == 0)
                    {
                        status = "Failed";
                        SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                        continue;
                    }

                    if (!Regex.IsMatch(vehicleNumber, @"^.{1,5}$"))
                    {
                        status = "Failed";
                        SaveVehicleFailedRow(failedDataTable, vehicleType, vehicleNumber, licensePlate, odometerValue, status);
                        continue;
                    }

                    DataRow dataRow = dataTable.NewRow();
                    dataRow["fld_odometer"] = HelperClass.DBNull(vehicleInfo.OdometerValue);
                    dataRow["fld_vehiclenumber"] = HelperClass.DBNull(Convert.ToInt32(vehicleInfo.VehicleNumber));
                    dataRow["fld_vehicletype"] = HelperClass.DBNull(vehicleInfo.VehicleType);
                    dataRow["fld_status"] = HelperClass.DBNull(status.Length == 0 ? vehicleInfo.Status : status);
                    dataRow["fld_licenseplate"] = HelperClass.DBNull(vehicleInfo.LicensePlate);
                    dataTable.Rows.Add(dataRow);
                }

                if (dataTable.Rows.Count > 0)
                {
                    HttpResponseDto response = await _backOfficeRepository.ImportVehicleData(dataTable, failedDataTable);
                    return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
                }
                else
                {
                    if (failedDataTable.Rows.Count > 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(200, failedDataTable));
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: One column found. Please select a valid file");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a valid .csv file"));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used get the vehicle data table
        /// </summary>
        /// <returns>Returns datatable</returns>
        private DataTable GetVehicleDataTable()
        {
            var datatable = new DataTable();

            DataColumn dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_vehiclenumber",
                Caption = "fld_vehiclenumber",
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_vehicletype",
                Caption = "fld_vehicletype",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_odometer",
                Caption = "fld_odometer",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_status",
                Caption = "fld_status",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            dtColumn = new DataColumn
            {
                DataType = typeof(string),
                ColumnName = "fld_licenseplate",
                Caption = "fld_licenseplate",
                AutoIncrement = false,
                ReadOnly = false,
                Unique = false
            };
            datatable.Columns.Add(dtColumn);

            return datatable;
        }

        /// <summary>
        /// This method used to save vehicle failed rows in datatable
        /// </summary>
        /// <param name="failedDataTable">Failed Data Table</param>
        /// <param name="vehicleType">Vehicle Type</param>
        /// <param name="vehicleNumber">Vehicle Number</param>
        /// <param name="licensePlate">License Plate</param>
        /// <param name="odometer">Odometer Value</param>
        /// <param name="failedText">Failed text</param>
        private void SaveVehicleFailedRow(DataTable failedDataTable, string vehicleType, string vehicleNumber, string licensePlate, string odometer, string failedText)
        {
            DataRow failedRow = failedDataTable.NewRow();
            failedRow["fld_vehicletype"] = vehicleType;
            failedRow["fld_vehiclenumber"] = vehicleNumber;
            failedRow["fld_odometer"] = odometer;
            failedRow["fld_licenseplate"] = licensePlate;
            failedRow["fld_status"] = failedText;
            failedDataTable.Rows.Add(failedRow);
        }

        /// <summary>
        /// This method is used to get all defect status
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetDefectStatus")]
        public async Task<IActionResult> GetDefectStatus()
        {
            string methodName = "GetDefectStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetDefectStatus();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the vehicle defects list
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetVehicleDefectsList/{vehicleNumber}")]
        public async Task<IActionResult> GetVehicleDefectsList(string vehicleNumber)
        {
            string methodName = "GetVehicleDefectsList";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                    && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(vehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetVehicleDefectsList(vehicleNumber);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to delete the vehicle
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteVehicle/{vehicleNumber}")]
        public async Task<IActionResult> DeleteVehicle(string vehicleNumber)
        {
            string methodName = "DeleteVehicle";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                    && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(vehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteVehicle(vehicleNumber);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to view the inspection form details
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("ViewInspectionFormDetails/{id}")]
        public async Task<IActionResult> ViewInspectionFormDetails(string id)
        {
            string methodName = "ViewInspectionFormDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor
                    && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (string.IsNullOrEmpty(id) || id.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a id"));
                }

                if (!Regex.IsMatch(id, @"^[0-9]+$"))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid id"));
                }

                if (!int.TryParse(id, out int intId))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid id"));
                }

                if (intId == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid id"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ViewInspectionFormDetails(id);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update the inspection status
        /// </summary>
        /// <param name="inputObject">List object that contain input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateInspectionStatus")]
        public async Task<IActionResult> UpdateInspectionStatus([FromBody] UpdateInspectionStatusRequest inputObject)
        {
            string methodName = "UpdateInspectionStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor
                    && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleNumberValidation(inputObject.VehicleNumber);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (inputObject.ChecklistCategoryList == null)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an Id"));
                }

                foreach (ChecklistCategory checklistCategory in inputObject.ChecklistCategoryList)
                {
                    if (string.IsNullOrEmpty(checklistCategory.Id) || checklistCategory.Id.Trim().Length == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an Id"));
                    }

                    if (!Regex.IsMatch(checklistCategory.Id, @"^[0-9]+$"))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Id"));
                    }

                    if (!int.TryParse(checklistCategory.Id, out int intId))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Id"));
                    }

                    if (intId == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Id"));
                    }

                    (new Validation(_logger, _httpResponseDto)).InspectionStatusIdValidation(checklistCategory.InspectionStatusId);
                    (new Validation(_logger, _httpResponseDto)).OperationStatusIdValidation(checklistCategory.OperationStatusId);

                    if (_httpResponseDto.StatusCode != 200)
                        return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                    if (Convert.ToInt32(checklistCategory.InspectionStatusId) == 5 && Convert.ToInt32(checklistCategory.OperationStatusId) == (int)OperationStatus.BreakDown)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Operation Status"));
                    }
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateInspectionStatus(inputObject, tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to change the app theme colour
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("ChangeAppThemeColourAndLogo")]
        public async Task<IActionResult> ChangeAppThemeColourAndLogo([FromBody] ChangeAppThemeColourAndLogoRequest inputObject)
        {
            string methodName = "ChangeAppThemeColourAndLogo";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (string.IsNullOrEmpty(inputObject.HeaderColour) || inputObject.HeaderColour.Trim().Length == 0
                    && string.IsNullOrEmpty(inputObject.BodyColour) || inputObject.BodyColour.Trim().Length == 0
                    && string.IsNullOrEmpty(inputObject.Logo) || inputObject.Logo.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter either Header & Body colours or Logo"));
                }

                if (!string.IsNullOrEmpty(inputObject.HeaderColour) &&
                    string.IsNullOrEmpty(inputObject.BodyColour) || inputObject.BodyColour.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Body Colour"));
                }

                if (!string.IsNullOrEmpty(inputObject.BodyColour) &&
                    string.IsNullOrEmpty(inputObject.HeaderColour) || inputObject.HeaderColour.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Header Colour"));
                }

                if (!string.IsNullOrEmpty(inputObject.HeaderColour) && !Regex.IsMatch(inputObject.HeaderColour.Trim(), @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$"))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Header Colour"));
                }

                if (!string.IsNullOrEmpty(inputObject.BodyColour) && !Regex.IsMatch(inputObject.BodyColour.Trim(), @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$"))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Body Colour"));
                }

                byte[] byteImage = (byte[])null;

                if (!string.IsNullOrEmpty(inputObject.Logo))
                {
                    try
                    {
                        byteImage = Convert.FromBase64String(inputObject.Logo);
                    }
                    catch (Exception byteException)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Exception: " + byteException.Message);
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Logo"));
                    }

                    if (byteImage == null || byteImage.Length == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please select a Logo"));
                    }
                }

                string rootpath = string.Empty;
                string imagePath = string.Empty;

                if (!string.IsNullOrEmpty(inputObject.Logo))
                {
                    rootpath = _hostingEnvironment.WebRootPath + @"\Images\";
                    imagePath = rootpath + "SplashImage.png";

                    try
                    {
                        if (byteImage != null && byteImage.Length > 0)
                        {
                            var ms = new MemoryStream(byteImage);
                            long byteSize = ms.Length / 1000; // Size in KB
                            if (byteSize > 800)
                            {
                                return HttpResponseResult.ResultHandling(StatusCode(400, "Logo size should not exceed 800 KB"));
                            }

                            using (Image image = Image.FromStream(ms))
                            {
                                image.Save(imagePath, ImageFormat.Png);
                            }
                        }
                    }
                    catch (Exception byteException)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Exception: " + byteException.Message);
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Logo"));
                    }

                    imagePath = imagePath.Replace(rootpath, string.Empty);
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ChangeAppThemeColourAndLogo(inputObject, imagePath);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method used is to get the get vehicle inspection notifications
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetVehicleInspectionNotifications")]
        public async Task<IActionResult> GetVehicleInspectionNotifications()
        {
            try
            {
                HttpResponseDto response = await _backOfficeRepository.GetVehicleInspectionNotifications();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},GetVehicleInspectionNotifications: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to create the category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("CreateCategory")]
        public async Task<IActionResult> CreateCategory([FromBody] CraeteCategoryRequest inputObject)
        {
            string methodName = "CreateCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.Category = inputObject.Category.TrimMidSpaces();
                inputObject.Category = inputObject.Category.CapitalizeFirstLetter();
                (new Validation(_logger, _httpResponseDto)).CategoryValidation(inputObject.Category);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateCategory(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get all Categories
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("ViewCategory")]
        public async Task<IActionResult> ViewCategory()
        {
            string methodName = "ViewCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ViewCategory();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update the category
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryRequest inputObject)
        {
            string methodName = "UpdateCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.Category = inputObject.Category.TrimMidSpaces();
                inputObject.Category = inputObject.Category.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).CategoryIdValidation(inputObject.CategoryId);
                (new Validation(_logger, _httpResponseDto)).CategoryValidation(inputObject.Category);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateCategory(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to delete the category
        /// </summary>
        /// <param name="categoryId">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteCategory/{categoryId}")]
        public async Task<IActionResult> DeleteCategory(string categoryId)
        {
            string methodName = "DeleteCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).CategoryIdValidation(categoryId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteCategory(categoryId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to save sub category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("CreateSubCategory")]
        public async Task<IActionResult> CreateSubCategory([FromBody] CreateSubCategory inputObject)
        {
            string methodName = "CreateSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.SubCategory = inputObject.SubCategory.TrimMidSpaces();
                inputObject.SubCategory = inputObject.SubCategory.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).SubCategoryValidation(inputObject.SubCategory);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateSubCategory(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get sub category list
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("ViewSubCategory")]
        public async Task<IActionResult> ViewSubCategory()
        {
            string methodName = "ViewSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ViewSubCategory();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update sub category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateSubCategory")]
        public async Task<IActionResult> UpdateSubCategory([FromBody] UpdateSubCategory inputObject)
        {
            string methodName = "UpdateVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.SubCategory = inputObject.SubCategory.TrimMidSpaces();
                inputObject.SubCategory = inputObject.SubCategory.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).SubCategoryIdValidation(inputObject.SubCategoryId, true);
                (new Validation(_logger, _httpResponseDto)).SubCategoryValidation(inputObject.SubCategory);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateSubCategory(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to delete the sub category
        /// </summary>
        /// <param name="subCategoryId">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteSubCategory/{subCategoryId}")]
        public async Task<IActionResult> DeleteSubCategory(string subCategoryId)
        {
            string methodName = "DeleteSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).SubCategoryIdValidation(subCategoryId, true);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteSubCategory(subCategoryId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to create the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("CreateEquipment")]
        public async Task<IActionResult> CreateEquipment([FromBody] CreateEquipmentRequest inputObject)
        {
            string methodName = "CreateEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.Equipment = inputObject.Equipment.TrimMidSpaces();
                inputObject.Equipment = inputObject.Equipment.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).EquipmentValidation(inputObject.Equipment);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateEquipment(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get all equpiments
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("ViewEquipment")]
        public async Task<IActionResult> ViewEquipment()
        {
            string methodName = "ViewEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ViewEquipment();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateEquipment")]
        public async Task<IActionResult> UpdateEquipment([FromBody] UpdateEquipmentRequest inputObject)
        {
            string methodName = "UpdateEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.Equipment = inputObject.Equipment.TrimMidSpaces();
                inputObject.Equipment = inputObject.Equipment.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).EquipmentIdValidation(inputObject.EquipmentId);
                (new Validation(_logger, _httpResponseDto)).EquipmentValidation(inputObject.Equipment);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateEquipment(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to delete equpiment
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteEquipment/{equpimentId}")]
        public async Task<IActionResult> DeleteEquipment(string equpimentId)
        {
            string methodName = "DeleteEqupiment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).EquipmentValidation(equpimentId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteEquipment(equpimentId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to create the symptom
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("CreateSymptom")]
        public async Task<IActionResult> CreateSymptom([FromBody] CreateSymptomRequest inputObject)
        {
            string methodName = "CreateSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.Symptom = inputObject.Symptom.TrimMidSpaces();
                inputObject.Symptom = inputObject.Symptom.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(inputObject.EquipmentMapId);
                (new Validation(_logger, _httpResponseDto)).SymptomValidation(inputObject.Symptom);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateSymptom(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get all symptoms
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("ViewSymptom/{equipmentMapId}")]
        public async Task<IActionResult> ViewSymptom(string equipmentMapId)
        {
            string methodName = "ViewSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(equipmentMapId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ViewSymptom(equipmentMapId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update the symptom
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateSymptom")]
        public async Task<IActionResult> UpdateSymptom([FromBody] UpdateSymptomRequest inputObject)
        {
            string methodName = "UpdateSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.Symptom = inputObject.Symptom.TrimMidSpaces();
                inputObject.Symptom = inputObject.Symptom.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).SymptomIdValidation(inputObject.SymptomId);
                (new Validation(_logger, _httpResponseDto)).SymptomValidation(inputObject.Symptom);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateSymptom(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to delete the symptom
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteSymptom/{symptomId}")]
        public async Task<IActionResult> DeleteSymptom(string symptomId)
        {
            string methodName = "DeleteSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).SymptomIdValidation(symptomId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteSymptom(symptomId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to save vehicle type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("CreateVehicleType")]
        public async Task<IActionResult> CreateVehicleType([FromBody] CreateVehicleType inputObject)
        {
            string methodName = "CreateVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleTypeValidation(inputObject.VehicleType);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateVehicleType(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get vehicle types
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetVehicleTypes")]
        public async Task<IActionResult> GetVehicleTypes()
        {
            string methodName = "GetVehicleTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                    && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetVehicleTypes();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to update the vehicle type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateVehicleType")]
        public async Task<IActionResult> UpdateVehicleType([FromBody] UpdateVehicleType inputObject)
        {
            string methodName = "UpdateVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleTypeIdValidation(inputObject.VehicleTypeId);
                (new Validation(_logger, _httpResponseDto)).VehicleTypeValidation(inputObject.VehicleType);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateVehicleType(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method used to delete the vehicle type
        /// </summary>
        /// <param name="vehicleTypeId">Vehicle Type Id</param>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteVehicleType/{vehicleTypeId}")]
        public async Task<IActionResult> DeleteVehicleType(string vehicleTypeId)
        {
            string methodName = "DeleteVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleTypeIdValidation(vehicleTypeId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteVehicleType(vehicleTypeId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// this method is used to save equipment mapping
        /// </summary>
        /// <param name="inputObject">Object that contains input data</param>
        /// <returns>IActionResult</returns>
        [HttpPost("CreateEquipmentMapping")]
        public async Task<IActionResult> CreateEquipmentMapping(CreateEquipmentMapping inputObject)
        {
            string methodName = "CreateEquipmentMapping";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).CategoryIdValidation(inputObject.CategoryId);
                (new Validation(_logger, _httpResponseDto)).SubCategoryIdValidation(inputObject.SubCategoryId, false);
                (new Validation(_logger, _httpResponseDto)).EquipmentIdValidation(inputObject.EquipmentId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateEquipmentMapping(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// this method is used to get the equipment mapping list 
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("ViewEquipmentMapping")]
        public async Task<IActionResult> ViewEquipmentMapping()
        {
            string methodName = "ViewEquipmentMapping";
            _logger.Information($"{GetType().FullName},{methodName}:Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ViewEquipmentMapping();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }

            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception :" + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// This method is used to delete the equipment mapping
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("DeleteEquipmentMapping/{equipmentMappingId}")]
        public async Task<IActionResult> DeleteEquipmentMapping(string equipmentMappingId)
        {
            string methodName = "DeleteEquipmentMapping";
            _logger.Information($"{GetType().FullName},{methodName}:Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(equipmentMappingId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.DeleteEquipmentMapping(equipmentMappingId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception :" + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// this method is used to reset the password
        /// </summary>
        /// <param name="inputObject">Object that contains input data</param>
        /// <returns>IActionResult</returns>
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ReSetPasswordRequest inputObject)
        {
            string methodName = "ResetPassword";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).UserIdValidation(inputObject.UserId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.ResetPassword(inputObject, tokenResponse.UserTypeId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// This method is used to add the category image
        /// </summary>
        /// <param name="inputObject">Object that contains input data</param>
        /// <returns>IActionResult</returns>
        [HttpPost("AddCategoryImages")]
        public async Task<IActionResult> AddCategoryImages([FromBody] AddCategoryImagesRequest inputObject)
        {
            string methodName = "AddCategoryImages";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).CategoryIdValidation(inputObject.CategoryId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (string.IsNullOrEmpty(inputObject.Base64Image) || inputObject.Base64Image.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Base64 Image"));
                }

                byte[] byteImage = (byte[])null;
                if (!string.IsNullOrEmpty(inputObject.Base64Image))
                {
                    try
                    {
                        byteImage = Convert.FromBase64String(inputObject.Base64Image);
                    }
                    catch (Exception byteException)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Exception: " + byteException.Message);
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Base64 Image"));
                    }

                    if (byteImage == null || byteImage.Length == 0)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Base64 Image"));
                    }
                }

                string rootpath = string.Empty;
                string imagePath = string.Empty;

                if (!string.IsNullOrEmpty(inputObject.Base64Image))
                {
                    rootpath = _hostingEnvironment.WebRootPath + @"\Images\";
                    string guid = Guid.NewGuid().ToString() + ".png";
                    imagePath = Path.Combine(rootpath, guid);

                    try
                    {
                        if (byteImage != null && byteImage.Length > 0)
                            using (Image image = Image.FromStream(new MemoryStream(byteImage)))
                            {
                                image.Save(imagePath, ImageFormat.Png);
                            }
                    }
                    catch (Exception byteException)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Exception: " + byteException.Message);
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Logo"));
                    }

                    imagePath = imagePath.Replace(rootpath, string.Empty);
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.AddCategoryImages(inputObject, imagePath);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// This method is used to assign category image
        /// </summary>
        /// <param name="inputObject">Object that contains input data</param>
        /// <returns>IActionResult</returns>
        [HttpPost("AssignCategoryImage")]
        public async Task<IActionResult> AssignCategoryImage([FromBody] AssignCategoryImageRequest inputObject)
        {
            string methodName = "AssignCategoryImage";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (string.IsNullOrEmpty(inputObject.ImageId) || inputObject.ImageId.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Image Id"));
                }

                if (!int.TryParse(inputObject.ImageId, out int intId))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Image Id"));
                }

                if (intId == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Image Id"));
                }

                (new Validation(_logger, _httpResponseDto)).CategoryIdValidation(inputObject.CategoryId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.AssignCategoryImage(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// this method is used to add the inspection type
        /// </summary>
        /// <param name="inputObject">Object that contains inputData</param>
        /// <returns>IActionResult</returns>
        [HttpPost("AddInspectionType")]
        public async Task<IActionResult> AddInspectionType([FromBody] AddInspectionTypeRequest inputObject)
        {
            string methodName = "AddInspectionType";
            _logger.Information($"{GetType().FullName},{methodName}: started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (string.IsNullOrEmpty(inputObject.InspectionType) || inputObject.InspectionType.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an Inspection Type"));
                }

                inputObject.InspectionType = inputObject.InspectionType.TrimMidSpaces();
                inputObject.InspectionType = inputObject.InspectionType.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).InspectionTypeValidation(inputObject.InspectionType);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.AddInspectionType(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// This method is used to update inspection type
        /// </summary>
        /// <param name="inputObject">Object that contains inputData</param>
        /// <returns>Action Result</returns>
        [HttpPost("UpdateInspectionType")]
        public async Task<IActionResult> UpdateInspectionType([FromBody] UpdateInspectionTypeRequest inputObject)
        {
            string methodName = "UpdateInspectionType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                inputObject.InspectionType = inputObject.InspectionType.TrimMidSpaces();
                inputObject.InspectionType = inputObject.InspectionType.CapitalizeFirstLetter();

                (new Validation(_logger, _httpResponseDto)).InspectionTypeIdValidation(inputObject.InspectionTypeId);
                (new Validation(_logger, _httpResponseDto)).InspectionTypeValidation(inputObject.InspectionType);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UpdateInspectionType(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get all category images 
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetCategoryImages/{categoryId}")]
        public async Task<IActionResult> GetCategoryImages(string categoryId)
        {
            string methodName = "GetCategoryImages";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).CategoryIdValidation(categoryId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetCategoryImages(categoryId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get app type users
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetAppUserTypes")]
        public async Task<IActionResult> GetAppUserTypes()
        {
            string methodName = "GetAppUserTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetAppUserTypes();
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to assign the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains input data</param>
        /// <returns>IActionResult</returns>
        [HttpPost("CreateEquipmentAssignment")]
        public async Task<IActionResult> CreateEquipmentAssignment([FromBody] CreateEquipmentAssignmentRequest inputObject)
        {
            string methodName = "CreateEquipmentAssignment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleTypeIdValidation(inputObject.VehicleTypeId);
                (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(inputObject.EquipmentMapId);

                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (string.IsNullOrEmpty(inputObject.IsAssigned) || inputObject.IsAssigned.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an Is Assigned"));
                }

                if (!int.TryParse(inputObject.IsAssigned, out int intId))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Is Assigned"));
                }

                if (intId != 0 && intId != 1)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Is Assigned"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateEquipmentAssignment(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// This method is used to get all equipment assignment
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet("GetEquipmentAssignment/{vehileTypeId}")]
        public async Task<IActionResult> GetEquipmentAssignment(string vehileTypeId)
        {
            string methodName = "GetCategoryImages";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).VehicleTypeIdValidation(vehileTypeId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetEquipmentAssignment(vehileTypeId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to set mandatory for equipment
        /// </summary>
        /// <param name="inputObject">Object that contains input data</param>
        /// <returns>IActionResult</returns>
        [HttpPost("CreateEquipmentMandatory")]
        public async Task<IActionResult> CreateEquipmentMandatory([FromBody] CreateEquipmentMandatoryRequest inputObject)
        {
            string methodName = "CreateEquipmentMandatory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).EquipmentMapIdValidation(inputObject.EquipmentMapId);
                (new Validation(_logger, _httpResponseDto)).UserTypeIdValidation(inputObject.UserTypeId);
                (new Validation(_logger, _httpResponseDto)).InspectionTypeIdValidation(inputObject.InspectionTypeId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                if (Convert.ToInt32(inputObject.UserTypeId) != (int)UserType.VehicleInspector && Convert.ToInt32(inputObject.UserTypeId) != (int)UserType.Driver)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid User Type Id"));
                }

                if (string.IsNullOrEmpty(inputObject.IsMandatory) || inputObject.IsMandatory.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Is Mandatory"));
                }

                if (!int.TryParse(inputObject.IsMandatory, out int intId))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Is Mandatory"));
                }

                if (intId != 0 && intId != 1)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Is Mandatory"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.CreateEquipmentMandatory(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: {ex.Message}");
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occured"));
            }
        }

        /// <summary>
        /// This method is used to get equipment mandatory
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("GetEquipmentMandatory")]
        public async Task<IActionResult> GetEquipmentMandatory(GetEquipmentMandatoryRequest inputObject)
        {
            string methodName = "GetEquipmentMandatory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                (new Validation(_logger, _httpResponseDto)).UserTypeIdValidation(inputObject.UserTypeId);
                (new Validation(_logger, _httpResponseDto)).InspectionTypeIdValidation(inputObject.InspectionTypeId);
                if (_httpResponseDto.StatusCode != 200)
                    return HttpResponseResult.ResultHandling(StatusCode(_httpResponseDto.StatusCode, _httpResponseDto.Result));

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetEquipmentMandatory(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the details list with filters of all users 
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("GetUsersListWithFilters")]
        public async Task<IActionResult> GetUsersListWithFilters([FromBody] GetUsersListWithFiltersRequest inputObject)
        {
            string methodName = "GetUsersListWithFilters";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (inputObject == null)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter details properly"));
                }

                DateTime startDate = DateTime.MinValue;
                if (!string.IsNullOrEmpty(inputObject.StartDate) && inputObject.StartDate.Trim().Length > 0 && !DateTime.TryParse(inputObject.StartDate, out startDate))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Start Date"));
                }

                DateTime endDate = DateTime.MinValue;
                if (!string.IsNullOrEmpty(inputObject.EndDate) && inputObject.EndDate.Trim().Length > 0 && !DateTime.TryParse(inputObject.EndDate, out endDate))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid End Date"));
                }

                if (startDate.Date == DateTime.MinValue.Date && endDate.Date > DateTime.MinValue.Date)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Start Date"));
                }

                if (startDate.Date > DateTime.MinValue.Date && endDate.Date == DateTime.MinValue.Date)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid End Date"));
                }

                if (DateTime.MinValue.Date != startDate.Date && DateTime.MinValue.Date != endDate.Date)
                {
                    if (startDate.Date > endDate.Date)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Start Date should not be greater than End Date"));
                    }

                    if (startDate.Date > DateTime.Now.Date)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Start Date should not be greater than Current Date"));
                    }

                    if (endDate.Date > DateTime.Now.Date)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "End Date should not be greater than Current Date"));
                    }

                    int years = DateTime.Now.Year - startDate.Year;
                    int month = DateTime.Now.Month - startDate.Month;
                    int days = DateTime.Now.Day - startDate.Day;

                    if (years > 100 || (years == 100 && month > 0) && (years == 100 && month == 0 && days > 0))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "The start date should not be beyond 100 years"));
                    }
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetUsersListWithFilters(inputObject);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the vehicles list with filters
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("GetVehiclesListWithFilters")]
        public async Task<IActionResult> GetVehiclesListWithFilters(GetVehiclesListWithFiltersRequest inputObject)
        {
            string methodName = "GetVehiclesListWithFilters";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                    && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetVehiclesListWithFilters(inputObject);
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
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;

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
                HttpResponseDto response = await _backOfficeRepository.ChangePassword(inputObject, tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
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
                HttpResponseDto response = await _backOfficeRepository.GetAppTheme();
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
        [HttpPost("UserLogin")]
        public async Task<IActionResult> UserLogin([FromBody] UserLoginRequest inputObject)
        {
            string methodName = "UserLogin";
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
                HttpResponseDto response = await _backOfficeRepository.UserLogin(inputObject);
                if (response.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
                }

                UserLoginResponse tokenResponse = response.Result as UserLoginResponse;
                if (tokenResponse.UserTypeId == (int)UserType.VehicleInspector || tokenResponse.UserTypeId == (int)UserType.Driver)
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
                string token = HttpContext.Request.Headers["token"].FirstOrDefault();
                if (string.IsNullOrEmpty(token) || token.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Token"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.RefreshUserToken(token);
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
                string token = HttpContext.Request.Headers["token"].FirstOrDefault();
                if (string.IsNullOrEmpty(token) || token.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Token"));
                }

                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(401, "Unauthorized access token"));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator
                    && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.UserLogout(tokenResponse.UserId.ToString());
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
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.Driver
                    && tokenResponse.UserTypeId != (int)UserType.VehicleInspector
                    && tokenResponse.UserTypeId != (int)UserType.SuperAdministrator
                    && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetInspectionTypes(tokenResponse.UserTypeId);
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
        [HttpGet("GenerateQRCode")]
        public async Task<IActionResult> GenerateQRCode()
        {
            string methodName = "GenerateQRCode";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.Administrator)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GenerateQRCode(tokenResponse.UserId);
                return HttpResponseResult.ResultHandling(StatusCode(response.StatusCode, response.Result));
            }
            catch (Exception ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                return HttpResponseResult.ResultHandling(StatusCode(500, "A technical error occurred"));
            }
        }

        /// <summary>
        /// This method is used to get the inspection check lists with filters
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpPost("GetInspectionCheckListsWithFilter")]
        public async Task<IActionResult> GetInspectionCheckListsWithFilter([FromBody] GetInspectionCheckListsWithFilterRequest inputObject)
        {
            string methodName = "GetInspectionCheckListsWithFilter";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            try
            {
                HttpResponseDto verifyTokenDto = await _backOfficeRepository.VerifyUserToken(new RefreshUserTokenRequest() { Token = HttpContext.Request.Headers["Token"].FirstOrDefault() });
                if (verifyTokenDto.StatusCode != 200)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(verifyTokenDto.StatusCode, verifyTokenDto.Result));
                }

                VerifyUserTokenResponse tokenResponse = verifyTokenDto.Result as VerifyUserTokenResponse;
                if (tokenResponse.UserTypeId != (int)UserType.SuperAdministrator && tokenResponse.UserTypeId != (int)UserType.OperationsSupervisor
                    && tokenResponse.UserTypeId != (int)UserType.OperationsManager)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "User doesn't have permission"));
                }

                if (inputObject == null)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Start Date"));
                }

                if (string.IsNullOrEmpty(inputObject.StartDate) || inputObject.StartDate.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a Start Date"));
                }

                if (string.IsNullOrEmpty(inputObject.EndDate) || inputObject.EndDate.Trim().Length == 0)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter an End Date"));
                }

                DateTime startDate = DateTime.MinValue;
                if (!string.IsNullOrEmpty(inputObject.StartDate) && inputObject.StartDate.Trim().Length > 0 && !DateTime.TryParse(inputObject.StartDate, out startDate))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Start Date"));
                }

                DateTime endDate = DateTime.MinValue;
                if (!string.IsNullOrEmpty(inputObject.EndDate) && inputObject.EndDate.Trim().Length > 0 && !DateTime.TryParse(inputObject.EndDate, out endDate))
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid End Date"));
                }

                if (startDate.Date == DateTime.MinValue.Date && endDate.Date > DateTime.MinValue.Date)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid Start Date"));
                }

                if (startDate.Date > DateTime.MinValue.Date && endDate.Date == DateTime.MinValue.Date)
                {
                    return HttpResponseResult.ResultHandling(StatusCode(400, "Please enter a valid End Date"));
                }

                if (DateTime.MinValue.Date != startDate.Date && DateTime.MinValue.Date != endDate.Date)
                {
                    if (startDate.Date > endDate.Date)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: Start Date should not be greater than End Date");
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Start Date should not be greater than End Date"));
                    }

                    if (startDate.Date > DateTime.Now.Date)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "Start Date should not be greater than Current Date"));
                    }

                    if (endDate.Date > DateTime.Now.Date)
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "End Date should not be greater than Current Date"));
                    }

                    int years = DateTime.Now.Year - startDate.Year;
                    int month = DateTime.Now.Month - startDate.Month;
                    int days = DateTime.Now.Day - startDate.Day;

                    if (years > 100 || (years == 100 && month > 0) && (years == 100 && month == 0 && days > 0))
                    {
                        return HttpResponseResult.ResultHandling(StatusCode(400, "The start date should not be beyond 100 years"));
                    }
                }

                _logger.Information($"{GetType().FullName},{methodName}: Implementation method invoked");
                HttpResponseDto response = await _backOfficeRepository.GetInspectionCheckListsWithFilter(inputObject);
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