using app.vehicleinspection.com.DomainClasses;
using app.vehicleinspection.com.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using VehicleInspection.HelperClass;
using VehicleInspection.HttpResponseResult;
using VehicleInspection.ILog;
using VehicleInspection.TokenManager;

namespace app.vehicleinspection.com.Implementation
{
    /// <summary>
    /// This repository used for app implementation.
    /// </summary>
    public class MySqlAppRepository : IAppRepository
    {
        /// <summary>
        /// This variable used for log object
        /// </summary>
        private readonly ILog _logger;

        /// <summary>
        /// This variable used for memory cache object
        /// </summary>
        private readonly IMemoryCache _memoryCache;

        /// <summary>
        /// <summary>
        /// This variable used for hosting environment object
        /// </summary>
        private readonly IHostingEnvironment _hostingEnvironment;

        /// <summary>
        /// This variable used for configuration object
        /// </summary>
        private readonly IConfiguration _configuration;

        public MySqlAppRepository(ILog logger, IMemoryCache memoryCache, IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            this._logger = logger;
            this._memoryCache = memoryCache;
            this._hostingEnvironment = hostingEnvironment;
            this._configuration = configuration;
        }

        #region Public Get App Theme
        /// <summary>
        /// This method is used to get the app theme
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetAppTheme()
        {
            string methodName = "GetAppTheme";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetAppTheme", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => mySqlDataAdapter.Fill(dataTable));
                    if (dataTable.Rows.Count == 1)
                    {
                        string name = dataTable.Rows[0]["fld_logopath"].ToString();
                        string path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + name);
                        GetAppThemeResponse appTheme = new GetAppThemeResponse()
                        {
                            HeaderColor = dataTable.Rows[0]["fld_headercolor"].ToString().Trim(),
                            BodyColor = dataTable.Rows[0]["fld_bodycolor"].ToString().Trim(),
                            LogoImage = path.Trim() + "?" + DateTime.Now
                        };

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = appTheme;
                    }
                    else if (dataTable.Rows.Count > 1)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: dataTable.Rows.Count: {dataTable.Rows.Count}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                    }
                    else if (dataTable.Rows.Count > 0)
                        httpResponseDto.Result = new { Message = "No data found" };

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public App Login
        /// <summary>
        /// This method is used to verify the login of the user
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> AppLogin(UserLoginRequest inputObject)
        {
            string methodName = "AppLogin";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                inputObject.UserID = HelperClass.DecryptStringAES(inputObject.UserID);
                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UserLogin", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId",inputObject.UserID);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            int userTypeId = Convert.ToInt32(row["fld_usertypeId"]);
                            string userType = row["fld_usertype"].ToString();
                            string passwordHashValue = inputObject.Password;

                            if (userTypeId == (int)UserType.SuperAdministrator || userTypeId == (int)UserType.Administrator
                                || userTypeId == (int)UserType.OperationsSupervisor || userTypeId == (int)UserType.OperationsManager)
                            {
                                httpResponseDto.Result = new { Message = "Please enter valid user details" };  // D or VI should not be allowed
                                return httpResponseDto;
                            }

                            if (passwordHashValue.ToString() == row["fld_password"].ToString().Trim())
                            {
                                string newToken = TokenManager.GenerateToken(inputObject.UserID);
                                string firstName = row["fld_firstname"].ToString();
                                string lastName = row["fld_lastname"].ToString();

                                HttpResponseDto insertUserTokenDto = await InsertUserToken(newToken, inputObject.UserID);
                                if (insertUserTokenDto.StatusCode != 200)
                                {
                                    _logger.Error($"{GetType().FullName},{methodName}: result {result}");
                                    httpResponseDto.StatusCode = 500;
                                    httpResponseDto.Result = new { Message = "A technical error occurred" };
                                }
                                else
                                {
                                    // Remove old cache
                                    string oldToken = (insertUserTokenDto.Result as InsertUserTokenResponse).OldToken;
                                    if (!string.IsNullOrEmpty(oldToken) && oldToken.Trim().Length > 0)
                                        _memoryCache.Remove(oldToken);

                                    UserLoginResponse userLoginResponse = new UserLoginResponse() { UserId = inputObject.UserID, UserTypeId = userTypeId, UserType = userType, FirstName = firstName, LastName = lastName, Token = newToken };
                                    UserLoginExpiryResponse expiryResponse = HelperClass.ConvertObject<UserLoginExpiryResponse>(userLoginResponse);

                                    if (userTypeId == (int)UserType.SuperAdministrator || userTypeId == (int)UserType.Administrator || userTypeId == (int)UserType.OperationsSupervisor
                                       || userTypeId == (int)UserType.OperationsManager)
                                    {
                                        expiryResponse.ExpiryTime = DateTime.UtcNow.AddMinutes(HelperClass.TokenTime);
                                    }
                                    else // Driver or Vehicle Inspector
                                    {
                                        expiryResponse.ExpiryTime = DateTime.MaxValue;
                                    }

                                    MemoryCacheEntryOptions cacheExpirationOptions = new MemoryCacheEntryOptions
                                    {
                                        AbsoluteExpiration = DateTime.MaxValue,
                                        Priority = CacheItemPriority.Normal
                                    };

                                    _memoryCache.Set(newToken, expiryResponse, cacheExpirationOptions);

                                    httpResponseDto.StatusCode = 200;
                                    httpResponseDto.IsError = false;
                                    httpResponseDto.Result = userLoginResponse;
                                }
                                return httpResponseDto;
                            }
                            else
                                httpResponseDto.Result = new { Message = "Please enter valid user details" }; // Password
                        }
                    }
                    else
                        httpResponseDto.Result = new { Message = "Please enter valid user details" };  // User id

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();
            }
        }
        #endregion

        #region Public Change Password
        ///<summary>This method is used to Change Password</summary>
        ///<param name="inputObject">Object that contains the input data</param>
        ///<returns>change password</returns>
        public async Task<HttpResponseDto> ChangePassword(ChangePassword inputObject, string userid)
        {
            string methodName = "ChangePassword";
            _logger.Information($"{GetType().FullName},{methodName}:Started");
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);
            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ChangePassword", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userid);
                    mySqlCommand.Parameters.AddWithValue("p_fld_oldpassword", HelperClass.EncryptStringAES(inputObject.OldPassword));
                    mySqlCommand.Parameters.AddWithValue("p_fld_newpassword", HelperClass.EncryptStringAES(inputObject.NewPassword));

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" };

                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" }; // InActive user

                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Current Password is incorrect" };

                    else if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Password changed successfully" };
                    }
                    else
                    {
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                        _logger.Error($"{GetType().FullName},{methodName}: result : {result}");
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Get Inspection Types
        /// <summary>
        /// This method is used to get the inspection types
        /// </summary>
        /// <param name="userTypeId">User type id</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetInspectionTypes(int userTypeId)
        {
            string methodName = "GetInspectionTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetFormTypesResponse> formTypesList = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetInspectionTypes", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", userTypeId);

                    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => mySqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (formTypesList == null)
                                formTypesList = new List<GetFormTypesResponse>();

                            string path = string.Empty;
                            string imagePath = (dataTable.Rows[i]["fld_imagepath"] != null && dataTable.Rows[i]["fld_imagepath"].ToString().Length > 0) ? dataTable.Rows[i]["fld_imagepath"].ToString() : string.Empty;
                            if (!string.IsNullOrEmpty(imagePath))
                                path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + imagePath);
                            else
                                path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + "InspectionTypeDefaultImage.png");

                            GetFormTypesResponse formTypes = new GetFormTypesResponse()
                            {
                                InspectionTypeId = Convert.ToInt32(dataTable.Rows[i]["fld_inspectiontypeId"]),
                                InspectionType = dataTable.Rows[i]["fld_inspectiontype"].ToString(),
                                ImagePath = path
                            };

                            formTypesList.Add(formTypes);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }

            if (formTypesList != null)
            {
                httpResponseDto.StatusCode = 200;
                httpResponseDto.IsError = false;
                httpResponseDto.Result = formTypesList;
            }
            else
                httpResponseDto.Result = new { Message = "No Trips available" };

            return httpResponseDto;
        }
        #endregion

        #region Public Get Vehicle Details
        /// <summary>
        /// This method is used to get the vehicle details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> GetVehicleDetails(GetVehicleDetailsDBClass inputObject)
        {
            string methodName = "GetVehicleDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetVehicleDetailsResponse> vehiclesList = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetVehicleDetails", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", inputObject.VehicleNumber);
                    mySqlCommand.Parameters.AddWithValue("p_fld_odometer", HelperClass.DBNull(inputObject.OdometerValue));
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", HelperClass.DBNull(inputObject.UserTypeId));

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" }; // InActive Vehicle Number
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Vehicle is Breakdown" };
                    else if (result > 0)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            if (vehiclesList == null)
                                vehiclesList = new List<GetVehicleDetailsResponse>();

                            foreach (DataRow row in dt.Rows)
                            {
                                GetVehicleDetailsResponse vehicleDetails = new GetVehicleDetailsResponse()
                                {
                                    VehicleId = Convert.ToInt32(row["fld_vehicleId"].ToString()),
                                    OdometerValue = row["fld_odometer"].ToString(),
                                    VehicleNumber = row["fld_vehiclenumber"].ToString(),
                                    VehicleTypeId = Convert.ToInt32(row["fld_vehicletypeId"].ToString()),
                                    VehicleType = row["fld_vehicletype"].ToString(),
                                    LicensePlate = row["fld_licenseplate"].ToString()
                                };

                                vehiclesList.Add(vehicleDetails);
                            }

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = vehiclesList;
                        }
                        else
                            httpResponseDto.Result = new { Message = "No data found" };
                    }
                    else
                    {
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                        _logger.Error($"{GetType().FullName},{methodName}: result : {result}");
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Insert User Token
        /// <summary>
        /// This metohod is used to insert the user token
        /// </summary>
        /// <param name="token">Token of the user</param>        
        /// <param name="userId">Id of the user</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> InsertUserToken(string token, string userId)
        {
            string methodName = "InsertUserToken";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_InsertUserToken", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_token", token);
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_oldtoken", MySqlDbType.VarChar);
                    mySqlCommand.Parameters["p_fld_oldtoken"].Size = 2000;
                    mySqlCommand.Parameters["p_fld_oldtoken"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteScalarAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;

                        string oldToken = mySqlCommand.Parameters["p_fld_oldtoken"].Value.ToString();
                        if (!string.IsNullOrEmpty(oldToken) && oldToken.Trim().Length > 0)
                        {
                            httpResponseDto.Result = new InsertUserTokenResponse() { OldToken = oldToken, Message = "Token inserted successfully" };
                        }
                        else // New user doesn't have old token
                        {
                            httpResponseDto.Result = new InsertUserTokenResponse() { Message = "Token inserted successfully" };
                        }
                    }
                    else
                        httpResponseDto.Result = new { Message = "Please enter a valid Token" };

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Verify User Token
        /// <summary>
        /// This method is used to verify the user token
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> VerifyUserToken(RefreshUserTokenRequest inputObject)
        {
            string methodName = "VerifyUserToken";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 401, IsError = true };

            string token = inputObject.Token;
            if (string.IsNullOrEmpty(token) || token.Trim().Length == 0)
            {
                httpResponseDto.StatusCode = 400;
                httpResponseDto.Result = "Please enter a Token";
                return httpResponseDto;
            }

            if (_memoryCache.TryGetValue(inputObject.Token, out object memcacheResult))
            {
                if (memcacheResult is UserLoginExpiryResponse expiryResponse && expiryResponse.ExpiryTime != null)
                {
                    if (DateTime.UtcNow > expiryResponse.ExpiryTime)
                    {
                        httpResponseDto.StatusCode = 408;
                        httpResponseDto.Result = new { Message = "Unauthorized access token" };
                        return httpResponseDto;
                    }
                }
                else
                {
                    _logger.Error($"{GetType().FullName},{methodName}: {inputObject.Token} Retrieving expiryResponse is failed");
                    httpResponseDto.StatusCode = 500;
                    httpResponseDto.Result = new { Message = "A technical error occurred" };
                }
            }

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);
            try
            {

                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_VerifyUserToken", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_token", inputObject.Token);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        if (dataTable.Rows.Count != 1)
                        {
                            _logger.Error($"{GetType().FullName},{methodName}: dataTable.Rows.Count {result}");
                            httpResponseDto.StatusCode = 500;
                            httpResponseDto.Result = new { Message = "A technical error occurred" };
                        }
                        else
                        {
                            DataRow dataRow = dataTable.Rows[0];

                            string userId = (dataRow["fld_userId"] != DBNull.Value) ? dataRow["fld_userId"].ToString() : string.Empty;
                            int userTypeId = (dataRow["fld_usertypeId"] != DBNull.Value) ? Convert.ToInt32(dataRow["fld_usertypeId"]) : 0;
                            string userType = (dataRow["fld_usertype"] != DBNull.Value) ? dataRow["fld_usertype"].ToString() : string.Empty;

                            if (userTypeId == (int)UserType.VehicleInspector || userTypeId == (int)UserType.Driver)
                            {
                                httpResponseDto.StatusCode = 200;
                                httpResponseDto.IsError = false;
                                httpResponseDto.Result = new VerifyUserTokenResponse() { UserId = userId, UserTypeId = userTypeId, UserType = userType };
                            }
                            else
                            {
                                string tokenUserId = TokenManager.ValidateToken(inputObject.Token);
                                if (string.IsNullOrEmpty(tokenUserId))
                                {
                                    httpResponseDto.StatusCode = 408;
                                    httpResponseDto.Result = new { Message = "Unauthorized access token" };
                                }
                                else
                                {
                                    httpResponseDto.StatusCode = 200;
                                    httpResponseDto.IsError = false;
                                    httpResponseDto.Result = new VerifyUserTokenResponse() { UserId = userId, UserTypeId = userTypeId, UserType = userType };
                                }
                            }
                        }
                    }
                    else if (result == 0)
                    {
                        _logger.Information($"{GetType().FullName},{methodName}:{httpResponseDto.StatusCode}: Unauthorized access user");
                        httpResponseDto.StatusCode = 401;
                        httpResponseDto.Result = new { Message = "Unauthorized access user" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.StatusCode = 400;
                        httpResponseDto.Result = new { Message = "User doesn't exist" };
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Get Inspection Form Details
        /// <summary>
        /// This method is used to get the inspection form details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="driverId">Driver id</param>
        /// <param name="userTypeId">User type id</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> GetInspectionFormDetails(GetInspectionFormDetailsRequest inputObject, string driverId, int userTypeId)
        {
            string methodName = "GetInspectionFormDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetInspectionFormDetails", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", Convert.ToInt32(inputObject.VehicleNumber));
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontypeId", HelperClass.DBNull(inputObject.InspectionTypeId));
                    mySqlCommand.Parameters.AddWithValue("p_fld_driverId", driverId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", userTypeId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    MySqlDataAdapter sda = new MySqlDataAdapter(mySqlCommand);
                    DataSet ds = new DataSet();
                    await Task.Run(() => sda.Fill(ds));

                    List<SymptomObject> symptomsList = new List<SymptomObject>();

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        if (ds.Tables.Count == 4)
                        {
                            DataTable dtDefectList = ds.Tables[0];
                            DataTable dtInspectionMapping = ds.Tables[1];
                            DataTable dtImages = ds.Tables[2];
                            DataTable dtSymptoms = ds.Tables[3];

                            if (dtInspectionMapping.Rows.Count > 0 && dtImages.Rows.Count > 0)
                            {
                                var inspectionMappingDetails = dtInspectionMapping.Rows.OfType<DataRow>().Where(k => !string.IsNullOrEmpty(k["fld_categoryId"].ToString().Trim())).Select(c => new { CategoryId = c["fld_categoryId"].ToString(), Category = c["fld_category"].ToString(), SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString(), EquipmentId = c["fld_equipmentId"].ToString(), Equipment = c["fld_equipment"].ToString(), EquipmentStatus = 0, MandatoryCheck = c["fld_mandatory_check"].ToString() }).Distinct().ToList();

                                List<CategoryImages> categoryImagesCount = new List<CategoryImages>();
                                var categoryImages = dtImages.Rows.OfType<DataRow>().Where(k => !string.IsNullOrEmpty(k["fld_categoryId"].ToString().Trim())).Select(c => new { CategoryId = c["fld_categoryId"].ToString(), Category = c["fld_category"].ToString(), CategoryImagePath = this._configuration.GetConnectionString("OperationsImageBasePath") + "/Images/" + c["fld_imagepath"].ToString() }).Distinct().ToList();

                                var symptoms = dtSymptoms.Rows.OfType<DataRow>().Where(k => !string.IsNullOrEmpty(k["fld_Id"].ToString().Trim())).Select(c => new { EquipmentId = c["fld_Id"].ToString(), SymptomId = c["fld_symptomId"].ToString(), Symptom = c["fld_symptom"].ToString() }).Distinct().ToList();

                                foreach (var defect in symptoms)
                                {
                                    SymptomObject symptom = new SymptomObject()
                                    {
                                        EquipmentId = Convert.ToInt32(defect.EquipmentId),
                                        SymptomId = Convert.ToInt32(defect.SymptomId),
                                        Symptom = defect.Symptom,
                                    };

                                    var defectList = dtDefectList.Rows.OfType<DataRow>().Where(k => !string.IsNullOrEmpty(k["fld_equipmentId"].ToString().Trim()) && k["fld_equipmentId"].ToString() == defect.EquipmentId && k["fld_symptomId"].ToString() == defect.SymptomId).Select(c => new { Description = c["fld_description"].ToString(), ImagePath1 = c["fld_imagepath1"].ToString(), ImagePath2 = c["fld_imagepath2"].ToString(), ImagePath3 = c["fld_imagepath3"].ToString(), ImagePath4 = c["fld_imagepath4"].ToString() }).Distinct().FirstOrDefault();
                                    if (defectList != null)
                                    {
                                        symptom.Description = defectList.Description;
                                        symptom.ImagePath1 = (!string.IsNullOrEmpty(defectList.ImagePath1)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + defectList.ImagePath1 : null;
                                        symptom.ImagePath2 = (!string.IsNullOrEmpty(defectList.ImagePath2)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + defectList.ImagePath2 : null;
                                        symptom.ImagePath3 = (!string.IsNullOrEmpty(defectList.ImagePath3)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + defectList.ImagePath3 : null;
                                        symptom.ImagePath4 = (!string.IsNullOrEmpty(defectList.ImagePath4)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + defectList.ImagePath4 : null;
                                        symptom.Status = 1;
                                    }
                                    else
                                        symptom.Status = 0;

                                    symptomsList.Add(symptom);
                                }

                                foreach (var count in categoryImages)
                                {
                                    var eqipmentCount = dtInspectionMapping.Rows.OfType<DataRow>().Where(k => k["fld_categoryId"].ToString().Trim() == count.CategoryId).Distinct().ToList().Count;
                                    if (Convert.ToInt32(eqipmentCount) != 0)
                                        categoryImagesCount.Add(new CategoryImages { CategoryId = Convert.ToInt32(count.CategoryId), Category = count.Category, CategoryImagePath = count.CategoryImagePath, EquipmentCount = Convert.ToInt32(eqipmentCount) });
                                }

                                httpResponseDto.StatusCode = 200;
                                httpResponseDto.IsError = false;
                                httpResponseDto.Result = new { inspectionMappingDetails, categoryImagesCount, symptomsList };
                            }
                            else
                            {
                                httpResponseDto.Result = "Symptoms are not mapped with checklist";
                            }
                        }
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "This inspection form already submitted" };
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "This inspection form already checking by another user" };
                    }
                    else if (result == -3) // Vehicle number doesn't exist
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else if (result == -4) // InActive Vehicle Number
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else if (result == -5)
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid User Id" };
                    }
                    else if (result == -6) // Vehicle is Breakdown
                    {
                        httpResponseDto.Result = new { Message = "Vehicle is Breakdown" };
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Save Inspection Form Details
        /// <summary>
        /// This method is used to save the inspection form details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> SaveInspectionFormDetails(DBSaveInspectionDetailsInput inputObject)
        {
            string methodName = "SaveInspectionFormDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            DataTable inpectionDetails = HelperClass.ToDataTable(inputObject.inspectionObj);
            DataTable inpectionimages = HelperClass.ToDataTable(inputObject.inspectionDetailsImages);
            _logger.Information($"{GetType().FullName},{methodName}: inpectionDetails.Rows.Count: " + inpectionDetails.Rows.Count);

            string jsonPayload = HelperClass.DataTableToJSONWithJSONNet(inpectionDetails);
            var parameters = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_IDJsonPayload",
                    Value=jsonPayload
                }
            };

            string jsonPayload1 = HelperClass.DataTableToJSONWithJSONNet(inpectionimages);
            var parameters1 = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_IMJsonPayload",
                    Value=jsonPayload1
                }
            };
            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_SaveInspectionFormDetails", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    if (parameters != null && parameters.Count > 0 && parameters.Any())
                    {
                        foreach (var parameter in parameters)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }

                    if (parameters1 != null && parameters1.Count > 0)
                    {
                        foreach (var parameter in parameters1)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }

                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", inputObject.VehicleNumber);
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontypeId", Convert.ToInt32(inputObject.InspectionTypeId));
                    mySqlCommand.Parameters.AddWithValue("p_fld_driverId", inputObject.UserId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Form data submitted successfully" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "You didn't have permission to submit the inspection" };
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "Form data submition failed" };
                    }
                    else if (result == -3) // Vehicle number doesn't exist
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else if (result == -4)  // Vehicle number is InActive
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else if (result == -5)
                    {
                        httpResponseDto.Result = new { Message = "Form inspection submit time has been exceeded" };
                    }
                    _logger.Information($"{GetType().FullName},{methodName}: result {result} ");

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Get Symptoms
        /// <summary>
        /// This method is used to get the symptoms
        /// </summary>
        /// <param name="eqptmapId">Id of the symptoms</param>
        /// <returns>symptom Object</returns>
        public async Task<HttpResponseDto> GetSymptoms(string eqptmapId)
        {
            string methodName = "GetSymptoms";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetSymptomResponse> symptomList = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mysqlCommand = new MySqlCommand("SP_GetSymptoms", mySqlConnection))
                {
                    mysqlCommand.CommandType = CommandType.StoredProcedure;
                    mysqlCommand.Parameters.AddWithValue("p_fld_eqpt_map_Id", eqptmapId);

                    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mysqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => mySqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (symptomList == null)
                                symptomList = new List<GetSymptomResponse>();

                            GetSymptomResponse symptom = new GetSymptomResponse()
                            {
                                SymptomId = Convert.ToInt32(dataTable.Rows[i]["fld_symptomId"]),
                                Symptom = dataTable.Rows[i]["fld_symptom"].ToString()
                            };

                            symptomList.Add(symptom);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }

            if (symptomList != null)
            {
                httpResponseDto.StatusCode = 200;
                httpResponseDto.IsError = false;
                httpResponseDto.Result = symptomList;
            }
            else
                httpResponseDto.Result = new { Message = "No data found" };

            return httpResponseDto;
        }
        #endregion

        #region Public Get Inspector Vehicle Details
        /// <summary>
        /// This method used to get the vehicle details with last inspection submitted and inspected
        /// </summary>
        /// <param name="vehicleNumber">Object that contains the input data</param>
        /// <param name="userId">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetInspectorVehicleDetails(string vehicleNumber, string userId)
        {
            string methodName = "GetInspectorVehicleDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            GetVehicleDefectDetailsListViews vehicleDetails = null;
            DriverIspectionDetails driverInspection = null;
            DepotInspectionDetails depotInspection = null;
            DefectDetails defectDetails = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetInspectorVehicleDetails", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", vehicleNumber);
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userId);
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    MySqlDataAdapter sda = new MySqlDataAdapter(mySqlCommand);
                    DataSet ds = new DataSet();
                    await Task.Run(() => sda.Fill(ds));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0 && ds.Tables.Count == 4)
                    {
                        DataTable dtVehicleDetails = ds.Tables[0];
                        DataTable dtDefectDetails = ds.Tables[1];
                        DataTable dtDriverInspection = ds.Tables[2];
                        DataTable dtDepotInspection = ds.Tables[3];

                        if (dtVehicleDetails.Rows.Count == 1)
                        {
                            vehicleDetails = new GetVehicleDefectDetailsListViews()
                            {
                                VehicleNumber = dtVehicleDetails.Rows[0]["fld_vehiclenumber"].ToString(),
                                VehicleType = dtVehicleDetails.Rows[0]["fld_vehicletype"].ToString(),
                                LicensePlate = (dtVehicleDetails.Rows[0]["fld_licenseplate"] != null && dtVehicleDetails.Rows[0]["fld_licenseplate"].ToString().Length > 0) ? dtVehicleDetails.Rows[0]["fld_licenseplate"].ToString() : "-",
                                Mileage = dtVehicleDetails.Rows[0]["fld_odometer"] != null && dtVehicleDetails.Rows[0]["fld_odometer"].ToString().Length > 0 ? dtVehicleDetails.Rows[0]["fld_odometer"].ToString() : "Unavailable",
                                VehicleStatus = dtVehicleDetails.Rows[0]["fld_vehicle_status"] != null && dtVehicleDetails.Rows[0]["fld_vehicle_status"].ToString().Length > 0 ? dtVehicleDetails.Rows[0]["fld_vehicle_status"].ToString() : String.Empty
                            };
                        }
                        else
                        {
                            vehicleDetails = new GetVehicleDefectDetailsListViews()
                            {
                                VehicleNumber = "None",
                                VehicleType = "-",
                                LicensePlate = "-",
                                Mileage = "-",
                                VehicleStatus = "-"
                            };
                        }

                        if (dtDriverInspection.Rows.Count == 1)
                        {
                            driverInspection = new DriverIspectionDetails()
                            {
                                LastCheck = dtDriverInspection.Rows[0]["fld_updateddate"].ToString(),
                                DriverName = dtDriverInspection.Rows[0]["DriverName"].ToString(),
                            };
                        }
                        else
                        {
                            driverInspection = new DriverIspectionDetails()
                            {
                                LastCheck = "None",
                                DriverName = "-",
                            };
                        }

                        if (dtDepotInspection.Rows.Count == 1)
                        {
                            depotInspection = new DepotInspectionDetails()
                            {
                                LastCheck = dtDepotInspection.Rows[0]["fld_Inspectorcheckdate"].ToString(),
                                InspectorName = dtDepotInspection.Rows[0]["fld_Inspectorname"].ToString(),
                            };
                        }
                        else
                        {
                            depotInspection = new DepotInspectionDetails()
                            {
                                LastCheck = "None",
                                InspectorName = "-",
                            };
                        }

                        if (dtDefectDetails.Rows.Count > 0)
                        {
                            string equipment = string.Join(", ", dtDefectDetails.Rows.OfType<DataRow>().Select(c => c["fld_equipment"]).Distinct().ToArray());
                            int newDefects = dtDefectDetails.Rows.OfType<DataRow>().Count(k => k["fld_inspectionstatusId"].ToString().Trim().Equals("1"));
                            int inProgressDefects = dtDefectDetails.Rows.OfType<DataRow>().Count(k => k["fld_inspectionstatusId"].ToString().Trim().Equals("2"));
                            int readyDefects = dtDefectDetails.Rows.OfType<DataRow>().Count(k => k["fld_inspectionstatusId"].ToString().Trim().Equals("3"));

                            defectDetails = new DefectDetails()
                            {
                                TotalDefects = dtDefectDetails.Rows.Count,
                                NewCount = newDefects,
                                InPrgoressCount = inProgressDefects,
                                ReadyCount = readyDefects,
                                Equipment = !string.IsNullOrEmpty(equipment.Trim()) ? equipment.Trim() : "-"
                            };
                        }
                        else
                        {
                            defectDetails = new DefectDetails()
                            {
                                TotalDefects = 0,
                                NewCount = 0,
                                InPrgoressCount = 0,
                                ReadyCount = 0,
                                Equipment = "-"
                            };
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { vehicleDetails, driverInspection, depotInspection, defectDetails };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No data found" };
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Get Inspection List
        /// <summary>
        /// This method is used to get the inspection List
        /// </summary>
        /// <returns>defect list object</returns>
        public async Task<HttpResponseDto> GetInspectionList()
        {
            string methodName = "GetInspectionList";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetInspectionListResponse> inspectionList = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetInspectionList", mySqlConnection))
                {

                    MySqlDataAdapter sda = new MySqlDataAdapter(mySqlCommand);
                    DataSet ds = new DataSet();
                    await Task.Run(() => sda.Fill(ds));

                    if (ds.Tables.Count > 1)
                    {
                        DataTable inspectionTable = ds.Tables[0];
                        DataTable dateTable = ds.Tables[1];

                        if (inspectionTable.Rows.Count > 0)
                        {
                            if (inspectionList == null)
                                inspectionList = new List<GetInspectionListResponse>();

                            foreach (DataRow row in inspectionTable.Rows)
                            {
                                string vehicleNumber = row["fld_vehiclenumber"].ToString();
                                string vehicleType = row["fld_vehicletype"].ToString();
                                int newCount = Convert.ToInt32(row["NewCount"].ToString());
                                int maintenanceCount = Convert.ToInt32(row["MaintenanceCount"].ToString());
                                int correctedCount = Convert.ToInt32(row["ReadyForInspectionCount"].ToString());
                                int newCriticalCount = Convert.ToInt32(row["NewCriticalCount"].ToString());
                                int maintenanceCriticalCount = Convert.ToInt32(row["MaintenanceCriticalCount"].ToString());
                                int correctedCriticalCount = Convert.ToInt32(row["ReadyForInspectionCriticalCount"].ToString());

                                string lastDate = GetDate(dateTable, vehicleNumber);

                                if (!(newCount == 0 && maintenanceCount == 0 && correctedCount == 0 && newCriticalCount == 0 && maintenanceCriticalCount == 0 && correctedCriticalCount == 0))
                                {
                                    GetInspectionListResponse vehicleinspectionList = new GetInspectionListResponse()
                                    {
                                        VehicleNumber = vehicleNumber,
                                        VehicleType = vehicleType,
                                        DefectsCount = newCount + maintenanceCount + correctedCount,
                                        NewCount = newCount,
                                        MaintenanceCount = maintenanceCount,
                                        ReadyForInspectionCount = correctedCount,
                                        NewCriticalCount = newCriticalCount,
                                        MaintenanceCriticalCount = maintenanceCriticalCount,
                                        ReadyForInspectionCriticalCount = correctedCriticalCount,
                                        LastInpsectionDate = lastDate
                                    };

                                    inspectionList.Add(vehicleinspectionList);
                                }
                            }

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = inspectionList;
                        }
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No match found" };
                    }

                    return httpResponseDto;
                }
            }

            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }

        /// <summary>
        /// This method is used to get the last inspection date
        /// </summary>
        /// <param name="dateTable">Date table</param>
        /// <param name="vehicleNumber">Vehicle number</param>
        /// <returns> return last inspection date </returns>
        private string GetDate(DataTable dateTable, string vehicleNumber)
        {
            string date = "-";

            for (int i = 0; i <= dateTable.Rows.Count - 1; i++)
            {
                string vn = dateTable.Rows[i][0].ToString();
                if (vn == vehicleNumber)
                {
                    date = (dateTable.Rows[i][1] != null && dateTable.Rows[i][1].ToString().Trim().Length > 0) ? dateTable.Rows[i][1].ToString() : "-";
                    break;
                }
            }

            return date;
        }
        #endregion

        #region Public Get Vehicle Category View Defects
        /// <summary>
        /// This method is used to get the Vehicle Category Defects Details
        /// </summary>
        /// <param name="vehicleNumber">Object that contains the input data</param>
        /// <returns>defect list object</returns>
        public async Task<HttpResponseDto> GetVehicleCategoryViewDefects(string vehicleNumber)
        {
            string methodName = "GetVehicleCategoryViewDefects";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            List<CategoryDefects> equipmentList = new List<CategoryDefects>();

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetVehicleDefectsViewByCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", Convert.ToInt32(vehicleNumber));
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataSet dataSet = new DataSet();
                    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);

                    await Task.Run(() => mySqlDataAdapter.Fill(dataSet));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        DataTable inspectionDetailsDt = dataSet.Tables[0];
                        DataTable newDt = dataSet.Tables[1];
                        DataTable inProgressDt = dataSet.Tables[2];
                        DataTable readyForCheckDt = dataSet.Tables[3];

                        if (inspectionDetailsDt.Rows.Count > 0)
                        {
                            if (equipmentList == null)
                                equipmentList = new List<CategoryDefects>();

                            CategoryDefects cdList = null;
                            Symptoms syDetails = null;
                            var equipmentList1 = inspectionDetailsDt.Rows.OfType<DataRow>().Select(c => new { EquipmentId = c["fld_equipmentId"].ToString() }).Distinct().ToList();

                            foreach (var item in equipmentList1)
                            {
                                var equipmentData = inspectionDetailsDt.Rows.OfType<DataRow>().Where(k => k["fld_equipmentId"].ToString() == item.EquipmentId).Select(c => new { Category = c["fld_category"].ToString(), SubCategory = c["fld_subcategory"].ToString(), Equipment = c["fld_equipment"].ToString(), EquipmentId = c["fld_equipmentId"].ToString(), InspectionDetailsId = c["fld_Id"].ToString() }).Distinct().FirstOrDefault();

                                string category = equipmentData.Category;
                                string subCategory = equipmentData.SubCategory;
                                string equipmentId = equipmentData.EquipmentId;
                                string equipment = equipmentData.Equipment;

                                cdList = new CategoryDefects()
                                {
                                    EquipmentId = equipmentId,
                                    Equipment = equipment,
                                    Category = category,
                                    SubCategory = subCategory,
                                };

                                var totalSymptom = inspectionDetailsDt.Rows.OfType<DataRow>().Where(k => (k["fld_equipmentId"].ToString() == equipmentData.EquipmentId)).Select(c => new { EquipmentId = c["fld_equipmentId"].ToString(), Equipment = c["fld_equipment"].ToString(), SymptomId = c["fld_symptomId"].ToString(), Symptom = c["fld_symptom"].ToString(), Description = c["fld_description"].ToString(), Image1 = c["fld_imagepath1"].ToString(), Image2 = c["fld_imagepath2"].ToString(), Image3 = c["fld_imagepath3"].ToString(), Image4 = c["fld_imagepath4"].ToString(), InspectionStatusId = c["fld_inspectionstatusId"].ToString(), InspectionStatus = c["fld_inspectionstatus"].ToString(), InspectionId = c["fld_Id"].ToString(), DriverInspectionId = c["fld_dri_Ins_Id"].ToString(), DriverInspectionDate = c["fld_updateddate"].ToString() }).Distinct().ToList();

                                foreach (var symtom in totalSymptom)
                                {
                                    var newDateObject = newDt.Rows.OfType<DataRow>().Where(w => (w["inspectiondetailsId"].ToString() == symtom.InspectionId && w["driverInsId"].ToString() == symtom.DriverInspectionId)).Select(c => new { Date = c["date"].ToString() }).Distinct().ToList();
                                    var inProgressObject = inProgressDt.Rows.OfType<DataRow>().Where(w => (w["inspectiondetailsId"].ToString() == symtom.InspectionId && w["driverInsId"].ToString() == symtom.DriverInspectionId)).Select(c => new { Date = c["date"].ToString() }).Distinct().ToList();
                                    var readyForCheckObject = readyForCheckDt.Rows.OfType<DataRow>().Where(w => (w["inspectiondetailsId"].ToString() == symtom.InspectionId && w["driverInsId"].ToString() == symtom.DriverInspectionId)).Select(c => new { Date = c["date"].ToString() }).Distinct().ToList();

                                    List<SortedDate> sortedDates = new List<SortedDate>();

                                    foreach (var count in newDateObject)
                                    {
                                        sortedDates.Add(new SortedDate() { Status = "Created", Date = count.Date });
                                    }

                                    foreach (var count1 in inProgressObject)
                                    {
                                        sortedDates.Add(new SortedDate() { Status = "Repair", Date = count1.Date });
                                    }

                                    foreach (var count2 in readyForCheckObject)
                                    {
                                        sortedDates.Add(new SortedDate() { Status = "Ready", Date = count2.Date });
                                    }

                                    sortedDates.Sort(delegate (SortedDate ps1, SortedDate ps2) { return DateTime.Compare(DateTime.ParseExact(ps2.Date, "dd.MM.yy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture), DateTime.ParseExact(ps1.Date, "dd.MM.yy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)); });

                                    foreach (SortedDate sortedDate in sortedDates)
                                    {
                                        sortedDate.Date = DateTime.ParseExact(sortedDate.Date, "dd.MM.yy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture).ToString("dd.MM.yy HH:mm");
                                    }

                                    cdList.symptomDetails = new List<Symptoms>();
                                    syDetails = new Symptoms()
                                    {
                                        InspectionId = symtom.InspectionId,
                                        SymptomId = symtom.SymptomId,
                                        Symptom = symtom.Symptom.ToString(),
                                        Description = symtom.Description.ToString(),
                                        ImagePath1 = string.IsNullOrEmpty(symtom.Image1.ToString()) ? string.Empty : this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + symtom.Image1.ToString(),
                                        ImagePath2 = string.IsNullOrEmpty(symtom.Image2.ToString()) ? string.Empty : this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + symtom.Image2.ToString(),
                                        ImagePath3 = string.IsNullOrEmpty(symtom.Image3.ToString()) ? string.Empty : this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + symtom.Image3.ToString(),
                                        ImagePath4 = string.IsNullOrEmpty(symtom.Image4.ToString()) ? string.Empty : this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + symtom.Image4.ToString(),
                                        InspectionStatusId = string.IsNullOrEmpty(symtom.InspectionStatusId.ToString()) ? 0 : Convert.ToInt32(symtom.InspectionStatusId.ToString()),
                                        InspectionStatus = string.IsNullOrEmpty(symtom.InspectionStatus.ToString()) ? "-" : symtom.InspectionStatus.ToString(),
                                        DefectHistory = sortedDates,
                                        DriverInspectionDate = string.IsNullOrEmpty(symtom.DriverInspectionDate.ToString()) ? "-" : symtom.DriverInspectionDate.ToString(), // SubmittedDate/StartedDate
                                    };
                                    cdList.symptomDetails.Add(syDetails);
                                }

                                equipmentList.Add(cdList);
                            }

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = new { equipmentList };

                            return httpResponseDto;
                        }
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No data found" };
                    }
                }

                return httpResponseDto;
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Get Vehicle Inspection Status
        /// <summary>
        /// This method used to get the vehicle inspection status
        /// </summary>
        /// <param name="driverId">Driver id</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetVehicleInspectionStatus(string driverId)
        {
            string methodName = "GetVehicleInspectionStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetVehicleInspectionStatusResponse> list = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand MySqlCommand = new MySqlCommand("SP_GetVehicleInspectionStatus", mySqlConnection))
                {
                    MySqlCommand.CommandType = CommandType.StoredProcedure;
                    MySqlCommand.Parameters.AddWithValue("p_fld_driverId", driverId);

                    MySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    MySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(MySqlCommand);
                    await Task.Run(() => mySqlDataAdapter.Fill(dataTable));
                    int result = Convert.ToInt32(MySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        if (dataTable.Rows.Count > 0)
                        {
                            if (list == null)
                                list = new List<GetVehicleInspectionStatusResponse>();

                            foreach (DataRow dataRow in dataTable.Rows)
                            {
                                GetVehicleInspectionStatusResponse response = new GetVehicleInspectionStatusResponse()
                                {
                                    Date = dataRow["date"].ToString(),
                                    InspectionStatus = Convert.ToInt32(dataRow["inpectionstatus"]), // 1 Approved, 2 Rejected, 3 Wait, 4 Submit checklist, 5 NA
                                    Type = (Convert.ToInt32(dataRow["instype"]) == 0) ? "New" : "Old",
                                    VehicleNumber = dataRow["vehiclenumber"].ToString()
                                };

                                list.Add(response);
                            }

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = list;
                        }
                        else
                        {
                            httpResponseDto.Result = new { Message = "No data found" };
                        }
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Driver Id" };
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Update Inspection Defect Status
        /// <summary>
        /// This method is used to get the Vehicle Equipment Defects Approvals
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>defect list object</returns>
        public async Task<HttpResponseDto> UpdateInspectionDefectStatus(JObject inputObject)
        {
            string methodName = "UpdateInspectionDefectStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateInspectionDefectStatus", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectionId", inputObject["InspectionId"].ToString());
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectionstatusId", inputObject["InspectionStatusId"].ToString());
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", inputObject["VehicleNumber"].ToString());
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspector_Id", inputObject["InspectorId"].ToString());

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Inspection Status updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please contact Administrator" };
                    else if (result == -2) // Inspection id has no defect
                    {
                        _logger.Information($"{GetType().FullName},{methodName}: result : {result}: Inspection id has no defect");
                        httpResponseDto.Result = new { Message = "Please enter a valid Inspection Id" };
                    }
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    else
                    {
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                        _logger.Error($"{GetType().FullName},{methodName}: result : {result}");
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Diver Inspection Last Status
        /// <summary>
        /// This method is used to get the driver inspection last status
        /// </summary>
        /// <param name="driverId">Driver Id</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DiverInspectionLastStatus(string driverId)
        {
            string methodName = "DiverInspectionLastStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DiverInspectionLastStatus", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_driverId", driverId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        DataRow dataRow = dt.Rows[0];
                        DiverInspectionLastStatusResponse response = new DiverInspectionLastStatusResponse()
                        {
                            UpdatedDate = dataRow["date"].ToString(),
                            InspectionStatus = dataRow["status"].ToString(),
                            VehicleNumber = (dataRow["vehiclenumber"] != null && dataRow["vehiclenumber"].ToString().Length > 0) ? dataRow["vehiclenumber"].ToString() : "-"
                        };

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = response;
                    }
                    else
                        httpResponseDto.Result = new { Message = "Please enter valid User Details" };  // User id

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Refresh User Token
        /// <summary>
        /// This method is used to refresh the token
        /// </summary>
        /// <param name="token">Token of the user</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> RefreshUserToken(string token)
        {
            string methodName = "RefreshUserToken";
            _logger.Information($"{GetType().FullName},{methodName}: Started");
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            HttpResponseDto tokenResponseDto = await VerifyUserToken(new RefreshUserTokenRequest() { Token = token });
            if (tokenResponseDto.StatusCode != 200 && tokenResponseDto.StatusCode != 408)
            {
                return tokenResponseDto;
            }

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_RefreshUserToken", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_token", token);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_usertypeId", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_usertypeId"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_usertype", MySqlDbType.VarChar);
                    mySqlCommand.Parameters["p_fld_usertype"].Size = 50;
                    mySqlCommand.Parameters["p_fld_usertype"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_userId", MySqlDbType.VarChar, 15).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteScalarAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    string userId = mySqlCommand.Parameters["p_fld_userId"].Value.ToString();

                    if (result > 0)
                    {
                        string newToken = TokenManager.GenerateToken(userId.ToString());
                        HttpResponseDto insertUserTokenDto = await InsertUserToken(newToken, userId.ToString());
                        if (insertUserTokenDto.StatusCode != 200)
                        {
                            _logger.Error($"{GetType().FullName},{methodName}: InsertUserToken error occurred : {insertUserTokenDto.Result}");
                            httpResponseDto.StatusCode = 500;
                            httpResponseDto.Result = new { Message = "A technical error occurred" };
                        }
                        else
                        {
                            _memoryCache.Remove(token);

                            int userTypeId = Convert.ToInt32(mySqlCommand.Parameters["p_fld_usertypeId"].Value);
                            string userType = mySqlCommand.Parameters["p_fld_usertype"].Value.ToString();

                            UserLoginResponse userLoginResponse = new UserLoginResponse() { UserId = userId.ToString(), UserTypeId = userTypeId, UserType = userType, Token = newToken };
                            UserLoginExpiryResponse expiryResponse = HelperClass.ConvertObject<UserLoginExpiryResponse>(userLoginResponse);

                            if (userTypeId == (int)UserType.SuperAdministrator || userTypeId == (int)UserType.Administrator
                                || userTypeId == (int)UserType.OperationsSupervisor || userTypeId == (int)UserType.OperationsManager)
                            {
                                expiryResponse.ExpiryTime = DateTime.UtcNow.AddMinutes(HelperClass.TokenTime);
                            }
                            else // Driver or Vehicle Inspector
                            {
                                expiryResponse.ExpiryTime = DateTime.MaxValue;
                            }

                            _memoryCache.Set(newToken, expiryResponse);

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = new { Token = newToken };
                        }
                    }
                    else if (result == 0)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result {result}: User id not found");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Token" };
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();
            }
        }
        #endregion

        #region Public User Logout
        /// <summary>
        /// This method is used to logout from the application
        /// </summary>
        /// <param name="userId">User id of the user</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> UserLogout(string userId)
        {
            string methodName = "UserLogout";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UserLogout", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.VarChar);
                    mySqlCommand.Parameters["p_fld_result"].Size = 2000;
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    string token = (mySqlCommand.Parameters["p_fld_result"] != null) ? mySqlCommand.Parameters["p_fld_result"].Value.ToString() : string.Empty;

                    if (token.Length > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "User logged out successfully" };
                    }
                    else
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" };

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Verify QR Code
        /// <summary>
        /// This method is used to verify the QR code
        /// </summary>
        /// <param name="appConfigurationToken">Token of the QR code</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> VerifyQRCode(string appConfigurationToken)
        {
            string methodName = "VerifyQRCode";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("mySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_VerifyQRCode", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_token", HelperClass.DecryptStringAES(appConfigurationToken));

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Token verified successfully" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Error reading QR code" }; // Token does not exist
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "Error reading QR code" }; // Please enter a valid Token
                    }
                    else if (result == -3)
                    {
                        httpResponseDto.Result = new { Message = "Error reading QR code" };  // Token time has been expired
                    }

                    return httpResponseDto;
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Get App Webroot Url
        /// <summary>
        /// This method is get the webroot url of the app project
        /// </summary>
        /// <returns>Response Object</returns>
        public HttpResponseDto GetAppWebrootUrl()
        {
            string methodName = "GetAppWebrootUrl";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            try
            {
                if (!string.IsNullOrEmpty(_hostingEnvironment.WebRootPath))
                {
                    httpResponseDto.StatusCode = 200;
                    httpResponseDto.IsError = false;
                    httpResponseDto.Result = new { AppImagePath = _hostingEnvironment.WebRootPath };
                }
                else
                {
                    _logger.Error($"{GetType().FullName},{methodName}: _hostingEnvironment.WebRootPath not found {_hostingEnvironment.WebRootPath}");
                    httpResponseDto.StatusCode = 500;
                    httpResponseDto.IsError = true;
                    httpResponseDto.Result = "A technical error occurred";
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception: " + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");

            }

            return httpResponseDto;
        }
        #endregion
    }
}
