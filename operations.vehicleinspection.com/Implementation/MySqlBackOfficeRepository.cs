using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using operations.vehicleinspection.com.DomainClasses;
using operations.vehicleinspection.com.Interfaces;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using VehicleInspection.HelperClass;
using VehicleInspection.HttpResponseResult;
using VehicleInspection.TokenManager;
using System.Net.Http;
using System.Net.Http.Json;

namespace operations.vehicleinspection.com.Implementation
{
    /// <summary>
    /// This repository used for back office implementation.
    /// </summary>
    public class MySqlBackOfficeRepository : IBackOfficeRepository
    {
        /// <summary>
        /// This variable used for log object
        /// </summary>
        private readonly VehicleInspection.ILog.ILog _logger;

        /// <summary>
        /// This variable used for memory cache object
        /// </summary>
        private readonly IMemoryCache _memoryCache;

        /// <summary>
        /// This variable used for configuration object
        /// </summary>
        private readonly IConfiguration _configuration;

        public MySqlBackOfficeRepository(VehicleInspection.ILog.ILog logger, IMemoryCache memoryCache, IConfiguration configuration)
        {
            this._logger = logger;
            this._memoryCache = memoryCache;
            this._configuration = configuration;
        }

        #region Public Get User Types
        /// <summary>
        /// This method is used to get the all user types
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetUserTypes()
        {
            string methodName = "GetUserTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetUserTypesResponse> userTypesList = null;

            string mySqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetUserTypes", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (userTypesList == null)
                                userTypesList = new List<GetUserTypesResponse>();

                            GetUserTypesResponse userType = new GetUserTypesResponse()
                            {
                                UserTypeId = Convert.ToInt32(dataTable.Rows[i]["fld_usertypeId"]),
                                UserType = dataTable.Rows[i]["fld_usertype"].ToString()
                            };

                            userTypesList.Add(userType);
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

            if (userTypesList != null)
            {
                httpResponseDto.StatusCode = 200;
                httpResponseDto.IsError = false;
                httpResponseDto.Result = userTypesList;
            }
            else
                httpResponseDto.Result = new { Message = "No data found" };

            return httpResponseDto;
        }
        #endregion

        #region Public Get Countries
        /// <summary>
        /// This method is used to get all countries
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetCountries()
        {
            string methodName = "GetCountries";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetCountriesResponse> countiesList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetCountries", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (countiesList == null)
                                countiesList = new List<GetCountriesResponse>();

                            GetCountriesResponse country = new GetCountriesResponse()
                            {
                                CountryId = Convert.ToInt32(dataTable.Rows[i]["fld_countryId"]),
                                Country = dataTable.Rows[i]["fld_country"].ToString(),
                                CountryCode = dataTable.Rows[i]["fld_country_code"].ToString(),
                                CountryExtenstion = dataTable.Rows[i]["fld_country_extension"].ToString()
                            };

                            countiesList.Add(country);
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

            if (countiesList != null)
            {
                httpResponseDto.StatusCode = 200;
                httpResponseDto.IsError = false;
                httpResponseDto.Result = countiesList;
            }
            else
                httpResponseDto.Result = new { Message = "No data found" };

            return httpResponseDto;
        }
        #endregion

        #region Public Create User Account
        /// <summary>
        /// This method is used to create the user
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> CreateUser(CreateUserAccountRequest inputObject)
        {
            string methodName = "CreateUser";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateUser", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_firstname", inputObject.FirstName);
                    mySqlCommand.Parameters.AddWithValue("p_fld_lastname", inputObject.LastName);
                    mySqlCommand.Parameters.AddWithValue("p_fld_email", HelperClass.DBNull(inputObject.EmailAddress));
                    mySqlCommand.Parameters.AddWithValue("p_fld_phonenumber", HelperClass.DBNull(inputObject.MobileNumber));
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", inputObject.UserTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_creation_type", (int)UserCreationType.Manually);

                    if (inputObject.CountryId == null || inputObject.CountryId.Trim().Equals("0"))
                        mySqlCommand.Parameters.AddWithValue("p_fld_countryId", DBNull.Value);
                    else
                        mySqlCommand.Parameters.AddWithValue("p_fld_countryId", inputObject.CountryId);

                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", inputObject.UserId);

                    mySqlCommand.Parameters.AddWithValue("p_fld_password", HelperClass.EncryptStringAES(inputObject.UserId));
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        string newToken = TokenManager.GenerateToken(inputObject.UserId);
                        HttpResponseDto insertUserToken = await InsertUserToken(newToken, inputObject.UserId);
                        if (insertUserToken.StatusCode != 200)
                        {
                            _logger.Error($"{GetType().FullName},{methodName}: result {result}");
                            httpResponseDto.StatusCode = 500;
                            httpResponseDto.Result = new { Message = "A technical error occurred" };
                        }
                        else
                        {
                            string oldToken = (insertUserToken.Result as InsertUserTokenResponse).OldToken;
                            if (!string.IsNullOrEmpty(oldToken))
                            {
                                _memoryCache.Remove(oldToken);
                            }

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = new { Message = "User created successfully" };
                        }
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Email Address already exists" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Mobile Number already exists" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Please select valid User Type" };
                    else if (result == -4)
                        httpResponseDto.Result = new { Message = "User ID already exists" };
                    else if (result == -5)
                        httpResponseDto.Result = new { Message = "Please enter a valid Country Id" };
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

        #region Public Get User By ID
        /// <summary>
        /// This method is used to get the user by id
        /// </summary>
        /// <param name="userId">Id of the user</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> GetUserByID(string userId)
        {
            string methodName = "GetUserByID";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetUserByID", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" }; // InActive user
                    else if (result > 0)
                    {
                        if (dt.Rows.Count == 1)
                        {
                            DataRow row = dt.Rows[0];

                            GetUserByIDResponse response = new GetUserByIDResponse()
                            {
                                CountryId = (row["fld_countryId"] != null && row["fld_countryId"].ToString() != "0") ? row["fld_countryId"].ToString() : "",
                                EmailAddress = row["fld_email"].ToString(),
                                FirstName = row["fld_firstname"].ToString(),
                                LastName = row["fld_lastname"].ToString(),
                                MobileNumber = row["fld_phonenumber"].ToString(),
                                UserId = row["fld_userId"].ToString(),
                                UserTypeId = row["fld_usertypeId"].ToString(),
                                UserType = row["fld_usertype"].ToString(),
                            };

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = response;
                        }
                        else if (dt.Rows.Count == 0)
                        {
                            httpResponseDto.Result = new { Message = "No data found" };
                        }
                        else if (dt.Rows.Count > 1)
                        {
                            _logger.Error($"{GetType().FullName},{methodName}: : Multiple records found");
                            httpResponseDto.Result = new { Message = "A technical error occurred" };
                        }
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

        #region Public Update User Details
        /// <summary>
        /// This method is used to update the user details
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateUserDetails(UpdateUserDetailsRequest inputObject)
        {
            string methodName = "UpdateUserDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateUserDetails", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_Id", inputObject.Id);
                    mySqlCommand.Parameters.AddWithValue("p_fld_countryId", HelperClass.DBNull(inputObject.CountryId));
                    mySqlCommand.Parameters.AddWithValue("p_fld_email", HelperClass.DBNull(inputObject.EmailAddress));
                    mySqlCommand.Parameters.AddWithValue("p_fld_firstname", inputObject.FirstName);
                    mySqlCommand.Parameters.AddWithValue("p_fld_lastname", inputObject.LastName);
                    mySqlCommand.Parameters.AddWithValue("p_fld_phonenumber", HelperClass.DBNull(inputObject.MobileNumber));
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", inputObject.UserId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", inputObject.UserTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_password", HelperClass.EncryptStringAES(inputObject.UserId));
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result == 0)
                        httpResponseDto.Result = new { Message = "Please enter a valid Id" };
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please select valid User Type" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Country Id" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "User ID already exists" };
                    else if (result == -4)
                        httpResponseDto.Result = new { Message = "User does not exist" }; // InActive user
                    else if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "User details updated successfully" };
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

        #region Public Delete User
        /// <summary>
        /// This method is used to delete the user
        /// </summary>
        /// <param name="userId">Id of the user</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DeleteUser(string userId, VerifyUserTokenResponse tokenResponse)
        {
            string methodName = "DeleteUser";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteUser", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_sourceusertypeId", tokenResponse.UserTypeId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result == -1) // User id doesn't exist
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" };
                    else if (result == -2) // InActive user
                        httpResponseDto.Result = new { Message = "Please enter a valid User ID" };
                    else if (result == -3) // Super admin can't delete another Super admin
                        httpResponseDto.Result = new { Message = "User doesn't have permission" };
                    else if (result == -4) // IT admin can't delete another IT admin
                        httpResponseDto.Result = new { Message = "User doesn't have permission" };
                    else if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "User deleted successfully" };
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

            string mySqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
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

            string mySqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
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

        #region Public Import Driver Data
        /// <summary>
        /// This metohod is used to import the drivers data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>   
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> ImportDriverData(DataTable inputObject, DataTable failedTable)
        {
            string methodName = "ImportDriverData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<object> list = new List<object>();

            string jsonPayload = HelperClass.DataTableToJSONWithJSONNet(inputObject);
            var parameters = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_JsonPayload",
                    Value=jsonPayload
                }
            };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ImportDriverData", mySqlConnection))
                {

                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    if (parameters.Any())
                    {
                        foreach (var parameter in parameters)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }

                    mySqlCommand.Parameters.Add("p_fld_new_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_new_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_updated_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_updated_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_no_change_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_no_change_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_failed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_failed_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_removed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_removed_records"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());

                    int newRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_new_records"].Value);
                    int updatedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_updated_records"].Value);
                    int noChangeRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_no_change_records"].Value);
                    int failedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_failed_records"].Value);
                    int removedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_removed_records"].Value);

                    // Only failed records
                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        string userId = (dataRow["fld_userId"] != DBNull.Value) ? dataRow["fld_userId"].ToString() : string.Empty;
                        string firstName = (dataRow["fld_firstname"] != DBNull.Value) ? dataRow["fld_firstname"].ToString() : string.Empty;
                        string lastName = (dataRow["fld_lastname"] != DBNull.Value) ? dataRow["fld_lastname"].ToString() : string.Empty;
                        string email = (dataRow["fld_email"] != DBNull.Value) ? dataRow["fld_email"].ToString() : "-";
                        string phoneNumber = (dataRow["fld_phonenumber"] != DBNull.Value) ? dataRow["fld_phonenumber"].ToString() : "-";
                        string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : "-";

                        var record = new { UserId = userId, FirstName = firstName, LastName = lastName, EmailAddress = email, MobileNumber = phoneNumber, Status = status };
                        list.Add(record);
                    }

                    httpResponseDto.StatusCode = 200;
                    httpResponseDto.IsError = false;

                    httpResponseDto.Result = new
                    {
                        TotalRecords = inputObject.Rows.Count - removedRecordsCount,
                        NewRecords = newRecordsCount,
                        ModifiedRecords = updatedRecordsCount,
                        NoChangeRecords = noChangeRecordsCount,
                        FailedRecords = failedRecordsCount,
                        RemovedRecords = removedRecordsCount,
                        PreviewList = list
                    };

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

        #region Public Preview Import Driver Data
        /// <summary>
        /// This metohod is used to preview the import drivers data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>   
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> PreviewImportDriverData(DataTable inputObject, DataTable failedDataTable)
        {
            string methodName = "PreviewImportDriverData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<object> list = new List<object>();

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            string jsonPayload = HelperClass.DataTableToJSONWithJSONNet(inputObject);
            var parameters = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_JsonPayload",
                    Value=jsonPayload
                }
            };

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_PreviewImportDriverData", mySqlConnection))
                {

                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    if (parameters.Any())
                    {
                        foreach (var parameter in parameters)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }

                    mySqlCommand.Parameters.Add("p_fld_new_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_new_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_updated_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_updated_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_no_change_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_no_change_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_failed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_failed_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_removed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_removed_records"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());

                    int newRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_new_records"].Value);
                    int updatedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_updated_records"].Value);
                    int noChangeRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_no_change_records"].Value);
                    int failedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_failed_records"].Value);
                    int removedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_removed_records"].Value);

                    foreach (DataRow dataRow in failedDataTable.Rows)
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
                        list.Add(record);
                    }

                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        string userId = (dataRow["fld_userId"] != DBNull.Value && dataRow["fld_userId"].ToString().Length > 0) ? dataRow["fld_userId"].ToString() : string.Empty;
                        string firstName = (dataRow["fld_firstname"] != DBNull.Value && dataRow["fld_firstname"].ToString().Length > 0) ? dataRow["fld_firstname"].ToString() : string.Empty;
                        string lastName = (dataRow["fld_lastname"] != DBNull.Value && dataRow["fld_lastname"].ToString().Length > 0) ? dataRow["fld_lastname"].ToString() : string.Empty;
                        string email = (dataRow["fld_email"] != DBNull.Value && dataRow["fld_email"].ToString().Length > 0) ? dataRow["fld_email"].ToString() : string.Empty;
                        string phoneNumber = (dataRow["fld_phonenumber"] != DBNull.Value) ? dataRow["fld_phonenumber"].ToString() : string.Empty;
                        string status = (dataRow["fld_status"] != DBNull.Value && dataRow["fld_status"].ToString().Length > 0) ? dataRow["fld_status"].ToString() : string.Empty;
                        string password = string.Empty;
                        try
                        {
                            password = (dataRow["fld_password"] != DBNull.Value && dataRow["fld_password"].ToString().Length > 0) ? HelperClass.DecryptStringAES(dataRow["fld_password"].ToString()) : string.Empty;
                        }
                        catch
                        {
                            password = (dataRow["fld_password"] != DBNull.Value && dataRow["fld_password"].ToString().Length > 0) ? dataRow["fld_password"].ToString() : string.Empty;
                        }

                        var record = new { UserId = userId, Password = password, FirstName = firstName, LastName = lastName, EmailAddress = email, MobileNumber = phoneNumber, Status = status };
                        list.Add(record);
                    }

                    httpResponseDto.StatusCode = 200;
                    httpResponseDto.IsError = false;

                    httpResponseDto.Result = new
                    {
                        TotalRecords = inputObject.Rows.Count + failedRecordsCount,
                        NewRecords = newRecordsCount,
                        ModifiedRecords = updatedRecordsCount,
                        NoChangeRecords = noChangeRecordsCount,
                        FailedRecords = failedRecordsCount,
                        RemovedRecords = removedRecordsCount,
                        PreviewList = list
                    };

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

        #region Public Import Vehicle Data
        /// <summary>
        /// This metohod is used to import the vehicles data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>   
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> ImportVehicleData(DataTable inputObject, DataTable failedDataTable)
        {
            string methodName = "ImportVehicleData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<object> list = new List<object>();

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            string jsonPayload = HelperClass.DataTableToJSONWithJSONNet(inputObject);
            var parameters = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_JsonPayload",
                    Value=jsonPayload
                }
            };

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ImportVehicleData", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    if (parameters.Any())
                    {
                        foreach (var parameter in parameters)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }

                    mySqlCommand.Parameters.Add("p_fld_new_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_new_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_updated_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_updated_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_no_change_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_no_change_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_failed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_failed_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_removed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_removed_records"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());

                    int newRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_new_records"].Value);
                    int updatedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_updated_records"].Value);
                    int noChangeRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_no_change_records"].Value);
                    int failedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_failed_records"].Value);
                    int removedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_removed_records"].Value);

                    foreach (DataRow dataRow in failedDataTable.Rows)
                    {
                        failedRecordsCount++;
                        string vehicleNumber = (dataRow["fld_vehiclenumber"] != DBNull.Value) ? dataRow["fld_vehiclenumber"].ToString() : string.Empty;
                        string odometerValue = (dataRow["fld_odometer"] != DBNull.Value) ? dataRow["fld_odometer"].ToString() : string.Empty;
                        string vehicleType = (dataRow["fld_vehicletype"] != DBNull.Value) ? dataRow["fld_vehicletype"].ToString() : string.Empty;
                        string licensePlate = (dataRow["fld_licenseplate"] != DBNull.Value) ? dataRow["fld_licenseplate"].ToString() : string.Empty;
                        string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : string.Empty;

                        var record = new { VehicleNumber = vehicleNumber, VehicleType = vehicleType, LicensePlate = licensePlate, OdometerValue = odometerValue, Status = status };
                        list.Add(record);
                    }

                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        string vehicleNumber = (dataRow["fld_vehiclenumber"] != DBNull.Value) ? dataRow["fld_vehiclenumber"].ToString() : string.Empty;
                        string odometerValue = (dataRow["fld_odometer"] != DBNull.Value) ? dataRow["fld_odometer"].ToString() : string.Empty;
                        string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : string.Empty;
                        string licensePlate = (dataRow["fld_licenseplate"] != DBNull.Value) ? dataRow["fld_licenseplate"].ToString() : string.Empty;
                        string vehicleType = (dataRow["fld_vehicletype"] != DBNull.Value) ? dataRow["fld_vehicletype"].ToString() : string.Empty;

                        var record = new { VehicleNumber = vehicleNumber, VehicleType = vehicleType, LicensePlate = licensePlate, OdometerValue = odometerValue, Status = status };
                        list.Add(record);
                    }

                    httpResponseDto.StatusCode = 200;
                    httpResponseDto.IsError = false;

                    httpResponseDto.Result = new
                    {
                        TotalRecords = inputObject.Rows.Count - removedRecordsCount,
                        NewRecords = newRecordsCount,
                        ModifiedRecords = updatedRecordsCount,
                        NoChangeRecords = noChangeRecordsCount,
                        FailedRecords = failedRecordsCount,
                        RemovedRecords = removedRecordsCount,
                        PreviewList = list
                    };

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

        #region Public Preview Import Vehicle Data
        /// <summary>
        /// This metohod is used to preview the import vehicles data
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>   
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> PreviewImportVehicleData(DataTable inputObject, DataTable failedDataTable)
        {
            string methodName = "PreviewImportVehicleData";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<object> list = new List<object>();

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            string jsonPayload = HelperClass.DataTableToJSONWithJSONNet(inputObject);
            var parameters = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_JsonPayload",
                    Value=jsonPayload
                }
            };

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_PreviewImportVehicleData", mySqlConnection))
                {

                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    if (parameters.Any())
                    {
                        foreach (var parameter in parameters)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }
                    mySqlCommand.Parameters.AddWithValue("p_tbl_type_vehicles", inputObject);

                    mySqlCommand.Parameters.Add("p_fld_new_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_new_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_updated_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_updated_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_no_change_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_no_change_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_failed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_failed_records"].Direction = ParameterDirection.Output;

                    mySqlCommand.Parameters.Add("p_fld_removed_records", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_removed_records"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());

                    int newRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_new_records"].Value);
                    int updatedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_updated_records"].Value);
                    int noChangeRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_no_change_records"].Value);
                    int failedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_failed_records"].Value);
                    int removedRecordsCount = Convert.ToInt32(mySqlCommand.Parameters["p_fld_removed_records"].Value);

                    foreach (DataRow dataRow in failedDataTable.Rows)
                    {
                        failedRecordsCount++;
                        string vehicleNumber = (dataRow["fld_vehiclenumber"] != DBNull.Value) ? dataRow["fld_vehiclenumber"].ToString() : string.Empty;
                        string odometerValue = (dataRow["fld_odometer"] != DBNull.Value) ? dataRow["fld_odometer"].ToString() : string.Empty;
                        string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : string.Empty;
                        string vehicleType = (dataRow["fld_vehicletype"] != DBNull.Value) ? dataRow["fld_vehicletype"].ToString() : string.Empty;
                        string licensePlate = (dataRow["fld_licenseplate"] != DBNull.Value) ? dataRow["fld_licenseplate"].ToString() : string.Empty;
                        var record = new { VehicleNumber = vehicleNumber, VehicleType = vehicleType, OdometerValue = odometerValue, LicensePlate = licensePlate, Status = status };
                        list.Add(record);
                    }

                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        string vehicleNumber = (dataRow["fld_vehiclenumber"] != DBNull.Value) ? dataRow["fld_vehiclenumber"].ToString() : string.Empty;
                        string odometerValue = (dataRow["fld_odometer"] != DBNull.Value) ? dataRow["fld_odometer"].ToString() : string.Empty;
                        string status = (dataRow["fld_status"] != DBNull.Value) ? dataRow["fld_status"].ToString() : string.Empty;
                        string vehicleType = (dataRow["fld_vehicletype"] != DBNull.Value) ? dataRow["fld_vehicletype"].ToString() : string.Empty;
                        string licensePlate = (dataRow["fld_licenseplate"] != DBNull.Value) ? dataRow["fld_licenseplate"].ToString() : string.Empty;
                        var record = new { VehicleNumber = vehicleNumber, VehicleType = vehicleType, OdometerValue = odometerValue, LicensePlate = licensePlate, Status = status };
                        list.Add(record);
                    }

                    httpResponseDto.StatusCode = 200;
                    httpResponseDto.IsError = false;

                    httpResponseDto.Result = new
                    {
                        TotalRecords = inputObject.Rows.Count + failedRecordsCount,
                        NewRecords = newRecordsCount,
                        ModifiedRecords = updatedRecordsCount,
                        NoChangeRecords = noChangeRecordsCount,
                        FailedRecords = failedRecordsCount,
                        RemovedRecords = removedRecordsCount,
                        PreviewList = list
                    };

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

        #region Public Get Defect Status
        /// <summary>
        /// This method is used to get the all defect status
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetDefectStatus()
        {
            string methodName = "GetDefectStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetDefectStatusResponse> defectStatusList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetDefectStatus", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (defectStatusList == null)
                                defectStatusList = new List<GetDefectStatusResponse>();

                            GetDefectStatusResponse userType = new GetDefectStatusResponse()
                            {
                                InspectionstatusId = Convert.ToInt32(dataTable.Rows[i]["fld_inspectionstatusId"]),
                                Inspectionstatus = dataTable.Rows[i]["fld_inspectionstatus"].ToString()
                            };

                            defectStatusList.Add(userType);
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

            if (defectStatusList != null)
            {
                httpResponseDto.StatusCode = 200;
                httpResponseDto.IsError = false;
                httpResponseDto.Result = defectStatusList;
            }
            else
                httpResponseDto.Result = new { Message = "No data found" };

            return httpResponseDto;
        }
        #endregion

        #region Public Get Vehicle Defects List
        /// <summary>
        /// This method is used to get the vehicle defects list
        /// </summary>
        /// <param name="vehicleNumber">string vehicleNumber</param>
        /// <returns>defect list object</returns>
        public async Task<HttpResponseDto> GetVehicleDefectsList(string vehicleNumber)
        {
            string methodName = "GetVehicleDefectsList";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetVehicleDefectsListResponse> defectsList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetVehicleDefectsList", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicleNumber", vehicleNumber);
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    MySqlDataAdapter sda = new MySqlDataAdapter(mySqlCommand);
                    DataSet ds = new DataSet();
                    await Task.Run(() => sda.Fill(ds));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        DataTable defectsDt = ds.Tables[0];

                        if (defectsDt.Rows.Count > 0)
                        {
                            if (defectsList == null)
                                defectsList = new List<GetVehicleDefectsListResponse>();

                            foreach (DataRow row in defectsDt.Rows)
                            {
                                GetVehicleDefectsListResponse vehicleDefectsList = new GetVehicleDefectsListResponse()
                                {
                                    InspectionId = (row["fld_driver_Ins_Id"] != DBNull.Value) ? Convert.ToInt32(row["fld_driver_Ins_Id"]) : 0,
                                    StatusUpdatedDate = (row["status_updated_date"] != DBNull.Value && row["status_updated_date"].ToString().Length > 0) ? row["status_updated_date"].ToString() : "-",
                                    CheckListCategory = (row["fld_category"] != DBNull.Value) ? row["fld_category"].ToString() : string.Empty,
                                    DefectEquipment = (row["fld_equipment"] != DBNull.Value) ? row["fld_equipment"].ToString() : string.Empty,
                                    DefectSymptom = (row["fld_symptom"] != DBNull.Value) ? row["fld_symptom"].ToString() : string.Empty,
                                    InspectionType = (row["fld_inspectiontype"] != DBNull.Value) ? row["fld_inspectiontype"].ToString() : string.Empty,
                                    InspectionStatus = (row["fld_inspectionstatus"] != DBNull.Value) ? row["fld_inspectionstatus"].ToString() : string.Empty,
                                };

                                defectsList.Add(vehicleDefectsList);
                            }

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = defectsList;
                        }
                        else
                        {
                            httpResponseDto.Result = new { Message = "This vehicle has no defect" };
                        }
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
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

        #region Public Delete Vehicle
        /// <summary>
        /// This method is used to delete vehicle
        /// </summary>
        /// <param name="vehicleNumber">Vehicle number</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> DeleteVehicle(string vehicleNumber)
        {
            string methodName = "DeleteVehicle";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteVehicle", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", vehicleNumber);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    dataTable.Load(await mySqlCommand.ExecuteReaderAsync());

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Vehicle deleted successfully" };
                    }
                    else if (result == -1) // Vehicle number doesn't exist
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "Delete option is not possible to breakdown vehicles" }; // Already Break down
                    }
                    else if (result == -3) // InActive Vehicle
                    {
                        httpResponseDto.Result = new { Message = "Vehicle Number does not exist" };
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

        #region Public View Inspection Form Details
        /// <summary>
        /// This method is used to view inspection form details
        /// </summary>
        /// <param name="id">Object that contains the input data</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> ViewInspectionFormDetails(string id)
        {
            string methodName = "ViewInspectionFormDetails";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            ViewInspectionFormDetailsResponse1 getInspectionFormDetailsResponse = null;
            List<CategoryLst1> categoryList = new List<CategoryLst1>();

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewInspectionFormDetails", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_Id", id);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    MySqlDataAdapter sda = new MySqlDataAdapter(mySqlCommand);
                    DataSet ds = new DataSet();
                    await Task.Run(() => sda.Fill(ds));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0 && ds.Tables.Count == 2 && ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];
                        DataTable dtCategories = ds.Tables[1];

                        getInspectionFormDetailsResponse = new ViewInspectionFormDetailsResponse1()
                        {
                            DriverId = dt.Rows[0]["fld_driverId"].ToString(),
                            DriverName = dt.Rows[0]["fld_drivername"].ToString(),
                            InspectionDate = dt.Rows[0]["fld_creationdate"].ToString(),
                            InspectionType = dt.Rows[0]["fld_inspectiontype"].ToString(),
                            VehicleNumber = dt.Rows[0]["fld_vehiclenumber"].ToString(),
                            VehicleType = dt.Rows[0]["fld_vehicletype"].ToString(),
                            VehicleStatus = Convert.ToInt32(dt.Rows[0]["fld_vehicle_status"]),
                            MobileNumber = (dt.Rows[0]["fld_phonenumber"] != null && dt.Rows[0]["fld_phonenumber"].ToString().Length > 0) ? dt.Rows[0]["fld_phonenumber"].ToString() : "-",
                            CountryExtension = (dt.Rows[0]["fld_country_extension"] != null && dt.Rows[0]["fld_country_extension"].ToString().Length > 0) ? dt.Rows[0]["fld_country_extension"].ToString() : "-",
                            CountryCode = (dt.Rows[0]["fld_country_code"] != null && dt.Rows[0]["fld_country_code"].ToString().Length > 0) ? dt.Rows[0]["fld_country_code"].ToString() : "-",
                            Role = dt.Rows[0]["fld_usertype"].ToString(),
                            InspectionStatus = dt.Rows[0]["fld_Status"].ToString()
                        };

                        // Loop through the category list
                        for (int j = 0; j < dtCategories.Rows.Count; j++)
                        {
                            string mapId = dtCategories.Rows[j]["fld_Id"].ToString();
                            string categoryId = dtCategories.Rows[j]["fld_categoryId"].ToString();
                            string category = dtCategories.Rows[j]["fld_category"].ToString();
                            int subCategoryId = (dtCategories.Rows[j]["fld_subcategoryId"] != null && dtCategories.Rows[j]["fld_subcategoryId"].ToString().Length > 0) ? Convert.ToInt32(dtCategories.Rows[j]["fld_subcategoryId"]) : 0;
                            string subCategory = (dtCategories.Rows[j]["fld_subcategory"] != null && dtCategories.Rows[j]["fld_subcategory"].ToString().Length > 0) ? dtCategories.Rows[j]["fld_subcategory"].ToString() : "-";
                            string equipmentId = dtCategories.Rows[j]["fld_equipmentId"].ToString();
                            string equipment = dtCategories.Rows[j]["fld_equipment"].ToString();
                            string description = dtCategories.Rows[j]["fld_description"].ToString();
                            int inspectionStatusId = Convert.ToInt32(dtCategories.Rows[j]["fld_inspectionstatusId"].ToString());
                            string inspectionStatus = dtCategories.Rows[j]["fld_inspectionstatus"].ToString();
                            int operationalStatus = Convert.ToInt32(dtCategories.Rows[j]["fld_operations_status"].ToString());
                            string imagePath1 = (dtCategories.Rows[j]["fld_imagepath1"] != null) ? dtCategories.Rows[j]["fld_imagepath1"].ToString() : string.Empty;
                            string imagePath2 = (dtCategories.Rows[j]["fld_imagepath2"] != null) ? dtCategories.Rows[j]["fld_imagepath2"].ToString() : string.Empty;
                            string imagePath3 = (dtCategories.Rows[j]["fld_imagepath3"] != null) ? dtCategories.Rows[j]["fld_imagepath3"].ToString() : string.Empty;
                            string imagePath4 = (dtCategories.Rows[j]["fld_imagepath4"] != null) ? dtCategories.Rows[j]["fld_imagepath4"].ToString() : string.Empty;
                            string symptomId = dtCategories.Rows[j]["fld_symptomId"].ToString();
                            string symptom = dtCategories.Rows[j]["fld_symptom"].ToString();

                            string path1 = (!string.IsNullOrEmpty(imagePath1)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + imagePath1 : string.Empty;
                            string path2 = (!string.IsNullOrEmpty(imagePath2)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + imagePath2 : string.Empty;
                            string path3 = (!string.IsNullOrEmpty(imagePath3)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + imagePath3 : string.Empty;
                            string path4 = (!string.IsNullOrEmpty(imagePath4)) ? this._configuration.GetConnectionString("ImageBasePath") + "/Images/InspectionImages/" + imagePath4 : string.Empty;

                            List<string> list = new List<string>();
                            if (!string.IsNullOrEmpty(path1))
                                list.Add(path1);
                            if (!string.IsNullOrEmpty(path2))
                                list.Add(path2);
                            if (!string.IsNullOrEmpty(path3))
                                list.Add(path3);
                            if (!string.IsNullOrEmpty(path4))
                                list.Add(path4);
                            string[] imageStrings = list.ToArray();

                            if (string.IsNullOrEmpty(HelperClass.AppImageBasePath))
                            {
                                HttpClient client = new HttpClient();

                                client.DefaultRequestHeaders.Accept.Clear();
                                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                                HttpResponseMessage response = await client.GetAsync(this._configuration.GetConnectionString("GetAppWebrootUrl"));
                                int statusCode = (int)response.StatusCode;
                                object responseObject = response.Content.ReadFromJsonAsync<object>().Result;
                                if (statusCode != 200)
                                {
                                    httpResponseDto.StatusCode = statusCode;
                                    httpResponseDto.Result = (responseObject as dynamic).Result;
                                    return httpResponseDto;
                                }

                                HelperClass.AppImageBasePath = (responseObject as dynamic).Result.AppImagePath;
                            }

                            _logger.Information($"{GetType().FullName},{methodName}: AppImageBasePath: {HelperClass.AppImageBasePath}");

                            path1 = (!string.IsNullOrEmpty(imagePath1)) ? HelperClass.AppImageBasePath + "/Images/InspectionImages/" + imagePath1 : string.Empty;
                            path2 = (!string.IsNullOrEmpty(imagePath2)) ? HelperClass.AppImageBasePath + "/Images/InspectionImages/" + imagePath2 : string.Empty;
                            path3 = (!string.IsNullOrEmpty(imagePath3)) ? HelperClass.AppImageBasePath + "/Images/InspectionImages/" + imagePath3 : string.Empty;
                            path4 = (!string.IsNullOrEmpty(imagePath4)) ? HelperClass.AppImageBasePath + "/Images/InspectionImages/" + imagePath4 : string.Empty;
                            List<byte[]> byteList = new List<byte[]>();

                            if (!string.IsNullOrEmpty(path1))
                            {
                                if (!System.IO.File.Exists(path1))
                                    path1 = path1.Replace("http:", string.Empty);

                                if (System.IO.File.Exists(path1))
                                    byteList.Add(System.IO.File.ReadAllBytes(path1));
                                else
                                    _logger.Information($"{GetType().FullName},{methodName}: image not found: " + path1);
                            }

                            if (!string.IsNullOrEmpty(path2))
                            {
                                if (!System.IO.File.Exists(path2))
                                    path2 = path2.Replace("http:", string.Empty);

                                if (System.IO.File.Exists(path2))
                                    byteList.Add(System.IO.File.ReadAllBytes(path2));
                                else
                                    _logger.Information($"{GetType().FullName},{methodName}: image not found: " + path2);
                            }

                            if (!string.IsNullOrEmpty(path3))
                            {
                                if (!System.IO.File.Exists(path3))
                                    path3 = path3.Replace("http:", string.Empty);

                                if (System.IO.File.Exists(path3))
                                    byteList.Add(System.IO.File.ReadAllBytes(path3));
                                else
                                    _logger.Information($"{GetType().FullName},{methodName}: image not found: " + path3);
                            }

                            if (!string.IsNullOrEmpty(path4))
                            {
                                if (!System.IO.File.Exists(path4))
                                    path4 = path4.Replace("http:", string.Empty);

                                if (System.IO.File.Exists(path4))
                                    byteList.Add(System.IO.File.ReadAllBytes(path4));
                                else
                                    _logger.Information($"{GetType().FullName},{methodName}: image not found: " + path4);
                            }

                            CategoryLst1 categoryObj = new CategoryLst1()
                            {
                                Id = Convert.ToInt32(mapId),
                                Category = category,
                                CategoryId = Convert.ToInt32(categoryId),
                                Description = description,
                                Equipment = equipment,
                                EquipmentId = Convert.ToInt32(equipmentId),
                                SubCategoryId = subCategoryId,
                                SubCategory = subCategory,
                                SymptomId = Convert.ToInt32(symptomId),
                                Symptom = symptom,
                                InspectionStatusId = inspectionStatusId,
                                InspectionStatus = inspectionStatus,
                                OperationalStatus = operationalStatus,
                                Images = imageStrings,
                                Base64Images = byteList
                            };
                            categoryList.Add(categoryObj);
                        }

                        getInspectionFormDetailsResponse.CategoryList = new List<CategoryLst1>();
                        getInspectionFormDetailsResponse.CategoryList = categoryList;
                        if (!string.IsNullOrEmpty(getInspectionFormDetailsResponse.DriverId) && getInspectionFormDetailsResponse.CategoryList.Count > 0)
                        {
                            httpResponseDto.IsError = false;
                            httpResponseDto.StatusCode = 200;
                        }

                        httpResponseDto.Result = getInspectionFormDetailsResponse;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Inspection Id" };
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

        #region Public Update Inspection Status
        /// <summary>
        /// This method is used to update the inspection status
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="userId">User id</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> UpdateInspectionStatus(UpdateInspectionStatusRequest inputObject, string userId)
        {
            string methodName = "UpdateInspectionStatus";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            bool isOperational = true; // Operational or Breakdown

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                var dataTable = new DataTable();
                DataColumn dtColumn = new DataColumn
                {
                    DataType = typeof(int),
                    ColumnName = "fld_Id",
                    Caption = "fld_Id",
                    AutoIncrement = false,
                    ReadOnly = false,
                    Unique = false
                };
                dataTable.Columns.Add(dtColumn);

                dtColumn = new DataColumn
                {
                    DataType = typeof(int),
                    ColumnName = "fld_inspectionstatusId",
                    Caption = "fld_inspectionstatusId",
                    AutoIncrement = false,
                    ReadOnly = false,
                    Unique = false
                };
                dataTable.Columns.Add(dtColumn);

                dtColumn = new DataColumn
                {
                    DataType = typeof(int),
                    ColumnName = "fld_operations_status",
                    Caption = "fld_operations_status",
                    AutoIncrement = false,
                    ReadOnly = false,
                    Unique = false
                };
                dataTable.Columns.Add(dtColumn);

                int checkListCount = inputObject.ChecklistCategoryList.Count;
                int correctedCount = 0;
                foreach (ChecklistCategory checklistCategory in inputObject.ChecklistCategoryList)
                {
                    DataRow dataRow = dataTable.NewRow();
                    dataRow["fld_Id"] = checklistCategory.Id;
                    dataRow["fld_inspectionstatusId"] = checklistCategory.InspectionStatusId;
                    dataRow["fld_operations_status"] = checklistCategory.OperationStatusId;

                    if (Convert.ToInt32(checklistCategory.InspectionStatusId) != (int)InspectionStatus.Corrected
                        && Convert.ToInt32(checklistCategory.OperationStatusId) == 0)
                        isOperational = false; // i.e. Break Down

                    if (Convert.ToInt32(checklistCategory.InspectionStatusId) == (int)InspectionStatus.Corrected)
                    {
                        correctedCount++;
                    }

                    dataTable.Rows.Add(dataRow);
                }

                if (correctedCount > 0 && checkListCount == correctedCount)
                    isOperational = true; // i.e. Operational

                string jsonPayload = HelperClass.DataTableToJSONWithJSONNet(dataTable);
                var parameters = new List<MySqlParameter>()
             {
                new MySqlParameter()
                {
                    MySqlDbType=MySqlDbType.LongText,
                    ParameterName="p_JsonPayload",
                    Value=jsonPayload
                }
            };

                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateInspectionStatus", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    if (parameters.Any())
                    {
                        foreach (var parameter in parameters)
                        {
                            mySqlCommand.Parameters.Add(parameter);
                        }
                    }

                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", inputObject.VehicleNumber);
                    mySqlCommand.Parameters.AddWithValue("p_fld_isbreakdown", isOperational);
                    mySqlCommand.Parameters.AddWithValue("p_fld_opsId", userId);
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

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
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Id" };
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Number" };
                    }
                    else if (result == -3)
                    {
                        _logger.Error($"{GetType().FullName},{methodName}:  Please enter a valid Operations Supervisor Id :" + userId);
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.IsError = true;
                        httpResponseDto.Result = new { Message = "This option is not available for this user" };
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

        #region Public Change App Theme Colour
        /// <summary>
        /// This method is used to change the app theme colour
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="imagePath">Image path</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> ChangeAppThemeColourAndLogo(ChangeAppThemeColourAndLogoRequest inputObject, string imagePath)
        {
            string methodName = "ChangeAppThemeColourAndLogo";
            _logger.Information($"{GetType().FullName},{methodName}: Started");
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mysqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mysqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ChangeAppThemeColour", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    if (string.IsNullOrEmpty(inputObject.HeaderColour))
                        mySqlCommand.Parameters.AddWithValue("p_fld_headercolor", DBNull.Value);
                    else
                        mySqlCommand.Parameters.AddWithValue("p_fld_headercolor", inputObject.HeaderColour);

                    if (string.IsNullOrEmpty(inputObject.BodyColour))
                        mySqlCommand.Parameters.AddWithValue("p_fld_bodycolor", DBNull.Value);
                    else
                        mySqlCommand.Parameters.AddWithValue("p_fld_bodycolor", inputObject.BodyColour);

                    if (string.IsNullOrEmpty(imagePath))
                        mySqlCommand.Parameters.AddWithValue("p_fld_logopath", DBNull.Value);
                    else
                        mySqlCommand.Parameters.AddWithValue("p_fld_logopath", imagePath);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        if (result == 3)
                        {
                            httpResponseDto.Result = new { Message = "App Theme Colour and Logo updated successfully" };
                        }
                        else if (result == 2)
                        {
                            httpResponseDto.Result = new { Message = "App Theme Colour updated successfully" };
                        }
                        else if (result == 1)
                        {
                            httpResponseDto.Result = new { Message = "Logo updated successfully" };
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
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

        #region Public Get Vehicle Inspection Notifications
        /// <summary>
        /// This method is used to get the Vehicle Inspection Notifications
        /// </summary>
        /// <param name="userId">Object that contains the input data</param>
        /// <returns>defect list object</returns>
        public async Task<HttpResponseDto> GetVehicleInspectionNotifications()
        {
            string methodName = "GetVehicleInspectionNotifications";

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<VehicleInspectionNotificationsResponse> vehicleInspectionNotificationsList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetVehileInspectionNotifications", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());

                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (vehicleInspectionNotificationsList == null)
                                vehicleInspectionNotificationsList = new List<VehicleInspectionNotificationsResponse>();

                            VehicleInspectionNotificationsResponse vehicleNotifications = new VehicleInspectionNotificationsResponse()
                            {
                                DriverInspectionId = Convert.ToInt32(dt.Rows[i]["fld_Id"]),
                                VehicleType = dt.Rows[i]["fld_vehicletype"].ToString(),
                                VehicleNumber = dt.Rows[i]["fld_vehiclenumber"].ToString(),
                                UpdatedDate = dt.Rows[i]["fld_updateddate"].ToString(),
                                TotalDefects = (dt.Rows[i]["fld_defectstatus"] != null && dt.Rows[i]["fld_defectstatus"].ToString().Length > 0) ? string.Format("{0:00}", Convert.ToInt32(dt.Rows[i]["fld_defectstatus"])) : "00",
                                InspectionTypeId = Convert.ToInt32(dt.Rows[i]["fld_inspectiontypeId"])
                            };

                            vehicleInspectionNotificationsList.Add(vehicleNotifications);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = vehicleInspectionNotificationsList;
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
                mySqlConnection.Close();
            }
        }
        #endregion

        #region Public Create Equipment
        /// <summary>
        /// This method is used to create the equpiment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> CreateEquipment(CreateEquipmentRequest inputObject)
        {
            string methodName = "CreateEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateEquipment", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment", inputObject.Equipment);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Equipment created successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Equipment already exists" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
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

        #region Public Update Equipment
        /// <summary>
        /// This method is used to update the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateEquipment(UpdateEquipmentRequest inputObject)
        {
            string methodName = "UpdateEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateEquipment", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_equipmentId", inputObject.EquipmentId);

                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment", inputObject.Equipment);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Equipment updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Plaesse enter a valid Equipment Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Equipment Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Equipment already exists" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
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

        #region Public Delete Equipment
        /// <summary>
        /// This method is used to delete the equipment
        /// </summary>
        /// <param name="equpimentId">Id of the user</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DeleteEquipment(string equpimentId)
        {
            string methodName = "DeleteEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteEquipment", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_equipmentId", equpimentId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Equipment deleted successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Equipment Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Equipment Id does not exist" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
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

        #region Public ViewEquipment
        /// <summary>
        /// This method is used to get equipments
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> ViewEquipment()
        {
            string methodName = "ViewEquipment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<ViewEqupimentResponse> equipmentLst = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewEquipment", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (equipmentLst == null)
                                equipmentLst = new List<ViewEqupimentResponse>();

                            ViewEqupimentResponse viewEquipment = new ViewEqupimentResponse()
                            {
                                EquipmentId = Convert.ToInt32(dataTable.Rows[i]["fld_equipmentId"]),
                                Equipment = dataTable.Rows[i]["fld_equipment"].ToString()
                            };

                            equipmentLst.Add(viewEquipment);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = equipmentLst;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No data found" };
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

            return httpResponseDto;
        }
        #endregion

        #region Public Create Symptom
        /// <summary>
        /// This method is used to create the symptom
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> CreateSymptom(CreateSymptomRequest inputObject)
        {
            string methodName = "CreateSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateSymptom", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment_map_Id", inputObject.EquipmentMapId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_symptom", inputObject.Symptom);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Symptom created successfully" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Symptom already exists" };
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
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

        #region Public Update Symptom
        /// <summary>
        /// This method is used to update the symptom
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateSymptom(UpdateSymptomRequest inputObject)
        {
            string methodName = "UpdateSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateSymptom", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_symptomId", inputObject.SymptomId);

                    mySqlCommand.Parameters.AddWithValue("p_fld_symptom", inputObject.Symptom);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Symptom updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Plaesse enter a valid Symptom Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Symptom Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Symptom already exists" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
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

        #region Public Delete Symptom
        /// <summary>
        /// This method is used to delete the user
        /// </summary>
        /// <param name="symptomId">Id of the user</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DeleteSymptom(string symptomId)
        {
            string methodName = "DeleteSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteSymptom", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_symptomId", symptomId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Symptom deleted successfully" };
                    }

                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Symptom Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Symptom Id does not exist" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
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

        #region Public View Symptom
        /// <summary>
        /// This method is used to get the view symptom
        /// </summary>
        /// <param name="equipmentMapId">Equipment Map Id</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> ViewSymptom(string equipmentMapId)
        {
            string methodName = "ViewSymptom";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<ViewSymptomResponse> symptomList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewSymptom", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment_map_Id", equipmentMapId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    DataTable dataTable = new DataTable();
                    await Task.Run(() => new MySqlDataAdapter(mySqlCommand).Fill(dataTable));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0 && dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (symptomList == null)
                                symptomList = new List<ViewSymptomResponse>();

                            ViewSymptomResponse ViewSymptom = new ViewSymptomResponse()
                            {
                                SymptomId = Convert.ToInt32(dataTable.Rows[i]["fld_symptomId"]),
                                Symptom = dataTable.Rows[i]["fld_symptom"].ToString(),
                                EquipmentMapId = dataTable.Rows[i]["fld_equipment_map_Id"].ToString()
                            };

                            symptomList.Add(ViewSymptom);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = symptomList;
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Equipment does not exist" };
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Equipment Map Id" };
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No data found" };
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

            return httpResponseDto;
        }
        #endregion

        #region Public Create Category
        /// <summary>
        /// This method is used to create category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> CreateCategory(CraeteCategoryRequest inputObject)
        {
            string methodName = "CreateCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_category", inputObject.Category);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Category created successfully" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Category already exists" };
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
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

        #region Public Delete Category
        /// <summary>
        /// This method is used to delete the category
        /// </summary>
        /// <param name="categoryId">Id of the user</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DeleteCategory(string categoryId)
        {
            string methodName = "DeleteCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_categoryId", categoryId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Category deleted successfully" };
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = new { Message = "Please enter a valid Category Id" };
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = new { Message = "Category Id does not exist" };
                    }
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
                        httpResponseDto.StatusCode = 500;
                        httpResponseDto.Result = new { Message = "A technical error occurred" };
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

        #region Public Update Category
        /// <summary>
        /// This method is used to update the category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateCategory(UpdateCategoryRequest inputObject)
        {
            string methodName = "UpdateCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_categoryId", inputObject.CategoryId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_category", inputObject.Category);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Category updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Plaesse enter a valid Category Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Category Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Category already exists" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result: {result}");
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

        #region Public View Category 
        /// <summary>
        /// This method is used to get the view category
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> ViewCategory()
        {
            string methodName = "ViewCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<ViewCategoryResponse> categoryList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (categoryList == null)
                                categoryList = new List<ViewCategoryResponse>();

                            ViewCategoryResponse ViewCategory = new ViewCategoryResponse()
                            {
                                CategoryId = Convert.ToInt32(dataTable.Rows[i]["fld_categoryId"]),
                                Category = dataTable.Rows[i]["fld_category"].ToString()
                            };

                            categoryList.Add(ViewCategory);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = categoryList;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No data found" };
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

            return httpResponseDto;
        }
        #endregion

        #region Public Create Vehicle Type
        /// <summary>
        /// This method is used to create vehicle type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> CreateVehicleType(CreateVehicleType inputObject)
        {
            string methodName = "CreateVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateVehicleType", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletype", inputObject.VehicleType);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Vehicle Type created successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Vehicle Type already exists" };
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

        #region Public Get Vehicle Type
        /// <summary>
        /// This method is used to get vehicle types
        /// </summary>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> GetVehicleTypes()
        {
            string methodName = "GetVehicleTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");
            List<GetVehicleTypesResponse> vehicleTypesList = null;
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewVehicleType", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (vehicleTypesList == null)
                                vehicleTypesList = new List<GetVehicleTypesResponse>();

                            GetVehicleTypesResponse vehicleType = new GetVehicleTypesResponse()
                            {
                                VehicleTypeId = Convert.ToInt32(dataTable.Rows[i]["fld_vehicletypeId"]),
                                VehicleType = dataTable.Rows[i]["fld_vehicletype"].ToString()
                            };

                            vehicleTypesList.Add(vehicleType);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = vehicleTypesList;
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

        #region Public Delete Vehicle Type
        /// <summary>
        /// This method used to delete the vehicle type
        /// </summary>
        /// <param name="vehicleType">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DeleteVehicleType(string vehicleType)
        {
            string methodName = "DeleteVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteVehicleType", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletypeId", vehicleType);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Vehicle Type deleted successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Type Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Vehicle Type Id does not exist" };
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

        #region Public Update Vehicle Type
        /// <summary>
        /// This method is used to update vehicle type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateVehicleType(UpdateVehicleType inputObject)
        {
            string methodName = "UpdateVehicleType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateVehicleType", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletypeId", inputObject.VehicleTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletype", inputObject.VehicleType);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Vehicle Type updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Type Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Vehicle Type Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Vehicle Type already exists" };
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

        #region Public Create Sub Category
        /// <summary>
        /// This method is used to create sub category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> CreateSubCategory(CreateSubCategory inputObject)
        {
            string methodName = "CreateSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateSubCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_subcategory", inputObject.SubCategory);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Sub Category created successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Sub Category already exists" };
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

        #region Public View Sub Category
        /// <summary>
        /// This method is used to view vehicle types
        /// </summary>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> ViewSubCategory()
        {
            string methodName = "ViewSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");
            List<GetSubCategoryResponse> vehicleTypesList = null;
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewSubCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (vehicleTypesList == null)
                                vehicleTypesList = new List<GetSubCategoryResponse>();

                            GetSubCategoryResponse vehicleType = new GetSubCategoryResponse()
                            {
                                SubCategoryId = Convert.ToInt32(dataTable.Rows[i]["fld_subcategoryId"]),
                                SubCategory = dataTable.Rows[i]["fld_subcategory"].ToString()
                            };

                            vehicleTypesList.Add(vehicleType);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = vehicleTypesList;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No data found" };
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

            return httpResponseDto;
        }
        #endregion

        #region Public Update Sub Category
        /// <summary>
        /// This method is used to update sub category
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateSubCategory(UpdateSubCategory inputObject)
        {
            string methodName = "UpdateSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateSubCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_subcategoryId", inputObject.SubCategoryId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_subcategory", inputObject.SubCategory);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Sub Category updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Sub Category Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Sub Category Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Sub Category already exists" };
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

        #region Public Delete Sub Category
        /// <summary>
        /// This method is used to delete sub category
        /// </summary>
        /// <param name="subCategoryId">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> DeleteSubCategory(string subCategoryId)
        {
            string methodName = "DeleteSubCategory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteSubCategory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_subcategoryId", subCategoryId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Sub Category deleted successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Sub Category Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Sub Category Id does not exist" };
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

        #region Publick View Equipment Mapping
        /// <summary>
        /// This method is used to get the view equipment mapping list
        /// </summary>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> ViewEquipmentMapping()
        {
            string methodName = "ViewEquipmentMapping";
            _logger.Information($"{GetType().FullName},{methodName} :Started");

            List<ViewEquipmentMappingResponse> list = null;
            HttpResponseDto httpResponseDto = new HttpResponseDto { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ViewEquipmentMapping", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        if (list == null)
                            list = new List<ViewEquipmentMappingResponse>();

                        ViewEquipmentMappingResponse viewEquipmentMappingResponse = null;
                        ViewSubCategory viewSubCategories1 = null;
                        ViewEquipment viewEquipment = null;

                        var categoryList1 = dataTable.Rows.OfType<DataRow>().Select(c => new { CategoryId = c["fld_categoryId"], Category = c["fld_category"], CategoryImagePath = c["fld_imagepath"] }).Distinct().ToList();

                        foreach (var item in categoryList1)
                        {
                            string category = item.Category.ToString();
                            string categoryImagePath = item.CategoryImagePath.ToString();
                            string path = string.Empty;
                            if (!string.IsNullOrEmpty(categoryImagePath))
                                path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + categoryImagePath);
                            else
                                path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + "CategoryDefaultImage.png");

                            viewEquipmentMappingResponse = new ViewEquipmentMappingResponse()
                            {
                                CategoryId = Convert.ToInt32(item.CategoryId),
                                Category = category,
                                CategoryImagePath = path
                            };

                            var totalSubCategories = dataTable.Rows.OfType<DataRow>().Where(w => w["fld_categoryId"].ToString().Trim() == item.CategoryId.ToString()).Select(c => new { SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString() }).Distinct().ToList();
                            foreach (var viewSubCategorioesitem in totalSubCategories)
                            {
                                string subCategoryId = viewSubCategorioesitem.SubCategoryId;
                                viewSubCategories1 = new ViewSubCategory()
                                {
                                    SubCategoryId = (!string.IsNullOrEmpty(subCategoryId)) ? Convert.ToInt32(viewSubCategorioesitem.SubCategoryId) : 0,
                                    SubCategory = viewSubCategorioesitem.SubCategory,
                                };

                                viewEquipmentMappingResponse.SubCategories = new List<ViewSubCategory>();
                                var totalequipments = dataTable.Rows.OfType<DataRow>().Where(k => k["fld_subcategoryId"].ToString() == subCategoryId && k["fld_categoryId"].ToString().Trim() == item.CategoryId.ToString()).Select(c => new { SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString(), EquipmentMapId = c["fld_Id"].ToString(), EquipmentId = c["fld_equipmentId"].ToString(), Equipment = c["fld_equipment"].ToString(), IsActive = c["fld_IsActive"].ToString() }).Distinct().ToList();
                                foreach (var equipmenytitem in totalequipments)
                                {
                                    viewSubCategories1.Equipments = new List<ViewEquipment>();
                                    viewEquipment = new ViewEquipment()
                                    {
                                        EquipmentMapId = Convert.ToInt32(equipmenytitem.EquipmentMapId),
                                        EquipmentId = Convert.ToInt32(equipmenytitem.EquipmentId),
                                        Equipment = equipmenytitem.Equipment,
                                        IsActive = Convert.ToInt32(equipmenytitem.IsActive)
                                    };
                                    viewSubCategories1.Equipments.Add(viewEquipment);
                                }

                                viewEquipmentMappingResponse.SubCategories.Add(viewSubCategories1);
                            }

                            list.Add(viewEquipmentMappingResponse);
                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = list;
                        }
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
                _logger.Error($"{GetType().FullName},{methodName}: Exception:" + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Publick Create Equipment Mapping
        /// <summary>
        /// This method is used to create equipment mapping
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> CreateEquipmentMapping(CreateEquipmentMapping inputObject)
        {
            string methodName = "CreateEquipmentMapping";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateEquipmentMapping", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_categoryId", inputObject.CategoryId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_subcategoryId", HelperClass.DBNull(inputObject.SubCategoryId));
                    mySqlCommand.Parameters.AddWithValue("p_fld_equipmentId", inputObject.EquipmentId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;
                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = true;
                        httpResponseDto.Result = "Equipment Mapping created successfully";
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Category Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Category Id" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Sub Category Id does not exist" };
                    else if (result == -4)
                        httpResponseDto.Result = new { Message = "Please enter a valid Sub Category Id" };
                    else if (result == -5)
                        httpResponseDto.Result = new { Message = "Equipment Id does not exist" };
                    else if (result == -6)
                        httpResponseDto.Result = new { Message = "Please enter a valid Equipment Id" };
                    else if (result == -7)
                        httpResponseDto.Result = new { Message = "Same Category, Sub Category and Equipment already exists" };
                    else if (result == -8)
                        httpResponseDto.Result = new { Message = "Sub Category should not be selected" };
                    else if (result == -9)
                        httpResponseDto.Result = new { Message = "Sub Category should be selected" };
                    else if (result == -10)
                        httpResponseDto.Result = new { Message = "Same Category and Equipment already exists" };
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
                _logger.Information($"{GetType().FullName},{methodName}: Exception" + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Close");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Publick Delete Equipment Mapping
        /// <summary>
        /// This method is used to delete the equipment mapping
        /// </summary>
        /// <param name="equipmentMappingId">Equipment Mapping Id</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> DeleteEquipmentMapping(string equipmentMappingId)
        {
            string methodName = "DeleteEquipmentMapping";
            _logger.Information($"{GetType().FullName},{methodName} :Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_DeleteEquipmentMapping", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment_map_Id", equipmentMappingId);
                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = "Equipment Mapping deleted successfully";
                    }
                    else if (result == -1)
                    {
                        httpResponseDto.Result = "Please enter a valid Equipment Map Id";
                    }
                    else if (result == -2)
                    {
                        httpResponseDto.Result = "Equipment Map Id does not exist";
                    }
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception:" + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }

            return httpResponseDto;
        }
        #endregion

        #region Publick Reset Password
        /// <summary>
        /// This method is used reset the password
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="backOfficeUserTypeId">Backoffice User Id</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> ResetPassword(ReSetPasswordRequest inputObject, int backOfficeUserTypeId)
        {
            string methodName = "ResetPassword";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ReSetPassword", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", inputObject.UserId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_backOfficeUserTypeId", backOfficeUserTypeId);

                    mySqlCommand.Parameters.AddWithValue("p_fld_password", HelperClass.EncryptStringAES(inputObject.UserId));

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = true;
                        httpResponseDto.Result = "Password reset successfully";
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "User Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid User Id" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "User doesn't have permission" };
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
                _logger.Information($"{GetType().FullName},{methodName}: Exception" + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Close");
                mySqlConnection.Close();

            }
        }
        #endregion

        #region Public Add Category Images
        /// <summary>
        /// This method is used to add the category images
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <param name="imagePath">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> AddCategoryImages(AddCategoryImagesRequest inputObject, string imagePath)
        {
            string methodName = "AddCategoryImages";
            _logger.Information($"{GetType().FullName},{methodName}: Started");
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_AddCategoryImages", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_categoryId", inputObject.CategoryId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_imagepath", imagePath);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Category Image added successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Category Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Category Id" };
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

        #region Public Assign Category Image
        /// <summary>
        /// This method is used to assign category image
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> AssignCategoryImage(AssignCategoryImageRequest inputObject)
        {
            string methodName = "AssignCategoryImages";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_AssignCategoryImage", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_imageId", inputObject.ImageId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_categoryId", inputObject.CategoryId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Image assigned successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Image Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Category Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Please add Category image to Category Id" };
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

        #region Public Add Inspection Type
        /// <summary>
        /// This method is used to add the inspection type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> AddInspectionType(AddInspectionTypeRequest inputObject)
        {
            string methodName = "AddInspectionType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_AddInspectionType", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontype", inputObject.InspectionType);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Inspection Type added successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = "Inspection Type already exists";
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

        #region Public Update Inspection Type
        /// <summary>
        /// This method is used to update inspection type
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UpdateInspectionType(UpdateInspectionTypeRequest inputObject)
        {
            string methodName = "UpdateInspectionType";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UpdateInspectionType", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontypeId", inputObject.InspectionTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontype", inputObject.InspectionType);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Inspection Type updated successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Inspection Type Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Inspection Id" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Inspection Type already exists" };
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

        #region Get Category Images
        /// <summary>
        /// This method is used to get all category images
        /// </summary>
        /// <param name="categoryId">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetCategoryImages(string categoryId)
        {
            string methodName = "GetCategoryImages";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetCategoryImages", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_categoryId", categoryId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32);
                    mySqlCommand.Parameters["p_fld_result"].Direction = ParameterDirection.Output;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        GetCategoryImagesResponse categoryImages = null;
                        List<CategoryImage> listImage = new List<CategoryImage>();

                        if (dataTable.Rows.Count > 0)
                        {
                            string category = dataTable.Rows[0]["fld_category"].ToString();

                            for (int i = 0; i < dataTable.Rows.Count; i++)
                            {
                                string path = string.Empty;
                                string name = (dataTable.Rows[i]["fld_imagepath"] != null && dataTable.Rows[i]["fld_imagepath"].ToString().Length > 0) ? dataTable.Rows[i]["fld_imagepath"].ToString() : string.Empty;
                                if (name.Length > 0)
                                    path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + name);

                                CategoryImage image = new CategoryImage()
                                {
                                    ImageId = (dataTable.Rows[i]["fld_imageId"] != null && dataTable.Rows[i]["fld_imageId"].ToString().Length > 0) ? Convert.ToInt32(dataTable.Rows[i]["fld_imageId"]) : 0,
                                    ImagePath = path
                                };

                                listImage.Add(image);
                            }

                            categoryImages = new GetCategoryImagesResponse()
                            {
                                CategoryId = Convert.ToInt32(categoryId),
                                Category = category,

                                Images = listImage
                            };

                            httpResponseDto.StatusCode = 200;
                            httpResponseDto.IsError = false;
                            httpResponseDto.Result = categoryImages;
                        }
                        else
                        {
                            httpResponseDto.Result = "No data found";
                        }
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Category Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter valid Category Id" };
                    else
                        httpResponseDto.Result = new { Message = "No data found" };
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

            return httpResponseDto;
        }
        #endregion

        #region Get App Type Users
        /// <summary>
        /// This method is used to get all category images
        /// </summary>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GetAppUserTypes()
        {
            string methodName = "GetAppUserTypes";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetAppTypeUsersRequest> appTypesuserList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetAppUserTypes", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    if (dataTable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            if (appTypesuserList == null)
                                appTypesuserList = new List<GetAppTypeUsersRequest>();

                            GetAppTypeUsersRequest appTypeUserTypes = new GetAppTypeUsersRequest()
                            {
                                UserTypeId = Convert.ToInt32(dataTable.Rows[i]["fld_usertypeId"]),
                                UserType = dataTable.Rows[i]["fld_usertype"].ToString(),
                            };

                            appTypesuserList.Add(appTypeUserTypes);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = appTypesuserList;
                    }
                    else
                        httpResponseDto.Result = new { Message = "No data found" };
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

            return httpResponseDto;
        }
        #endregion

        #region Public Equipment Assignment
        /// <summary>
        /// This method is used to assign the equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> CreateEquipmentAssignment(CreateEquipmentAssignmentRequest inputObject)
        {
            string methodName = "CreateEquipmentAssignment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateEquipmentAssignment", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment_map_Id", inputObject.EquipmentMapId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletypeId", inputObject.VehicleTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_IsActive", inputObject.IsAssigned);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        if (Convert.ToInt32(inputObject.IsAssigned) == 1)
                            httpResponseDto.Result = new { Message = "Equipment assigned successfully" };
                        else
                            httpResponseDto.Result = new { Message = "Equipment de-assigned successfully" };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Plaesse enter a valid Equipment Map Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Equipment Map Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Plaesse enter a valid Vehicle Type Id" };
                    else if (result == -4)
                        httpResponseDto.Result = new { Message = "Vehicle Type Id does not exist" };
                    else if (result == -5)
                        httpResponseDto.Result = new { Message = "Vehicle Type and Equipment Map Id already exists" };
                    else
                    {
                        _logger.Error($"{GetType().FullName},{methodName}: result : {result}");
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

        #region Get Equipment Assignment
        /// <summary>
        /// This method is used to get equipment assignment
        /// </summary>
        /// <param name="vehileTypeId">Vehile Type Id</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> GetEquipmentAssignment(string vehileTypeId)
        {
            string methodName = "GetEquipmentAssignment";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetEquipmentAssignmentResponse> list = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetEquipmentAssignment", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletypeId", vehileTypeId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        if (dataTable.Rows.Count > 0)
                        {
                            if (list == null)
                                list = new List<GetEquipmentAssignmentResponse>();

                            GetEquipmentAssignmentResponse viewEquipmentMappingResponse = null;
                            SubCategoryClass viewSubCategories1 = null;
                            EquipmentClass viewEquipment = null;

                            var categories = dataTable.Rows.OfType<DataRow>().Select(c => new { CategoryId = c["fld_categoryId"], Category = c["fld_category"], CategoryImagePath = c["fld_imagepath"] }).Distinct().ToList();

                            foreach (var category in categories)
                            {
                                string categoryImagePath = category.CategoryImagePath.ToString();
                                string path = string.Empty;

                                if (!string.IsNullOrEmpty(categoryImagePath))
                                    path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + categoryImagePath);
                                else
                                    path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + "CategoryDefaultImage.png");

                                viewEquipmentMappingResponse = new GetEquipmentAssignmentResponse()
                                {
                                    CategoryId = Convert.ToInt32(category.CategoryId),
                                    Category = category.Category.ToString(),
                                    CategoryImagePath = path
                                };

                                viewEquipmentMappingResponse.SubCategories = new List<SubCategoryClass>();
                                var subCategories = dataTable.Rows.OfType<DataRow>().Where(w => w["fld_categoryId"].ToString().Trim() == category.CategoryId.ToString()).Select(c => new { SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString() }).Distinct().ToList();

                                foreach (var subCategory in subCategories)
                                {
                                    string subCategoryId = subCategory.SubCategoryId;
                                    viewSubCategories1 = new SubCategoryClass()
                                    {
                                        SubCategoryId = (!string.IsNullOrEmpty(subCategoryId)) ? Convert.ToInt32(subCategory.SubCategoryId) : 0,
                                        SubCategory = subCategory.SubCategory,
                                    };

                                    viewSubCategories1.Equipments = new List<EquipmentClass>();
                                    var equipments = dataTable.Rows.OfType<DataRow>().Where(k => k["fld_subcategoryId"].ToString() == subCategoryId && k["fld_categoryId"].ToString().Trim() == category.CategoryId.ToString()).Select(c => new { SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString(), EquipmentMapId = c["fld_Id"].ToString(), EquipmentId = c["fld_equipmentId"].ToString(), Equipment = c["fld_equipment"].ToString(), IsActive = c["fld_IsActive"].ToString() }).Distinct().ToList();
                                    foreach (var equipment in equipments)
                                    {
                                        viewEquipment = new EquipmentClass()
                                        {
                                            EquipmentMapId = Convert.ToInt32(equipment.EquipmentMapId),
                                            EquipmentId = Convert.ToInt32(equipment.EquipmentId),
                                            Equipment = equipment.Equipment,
                                            IsActive = (string.IsNullOrEmpty(equipment.IsActive)) ? 0 : Convert.ToInt32(equipment.IsActive)
                                        };
                                        viewSubCategories1.Equipments.Add(viewEquipment);
                                    }

                                    viewEquipmentMappingResponse.SubCategories.Add(viewSubCategories1);
                                }

                                list.Add(viewEquipmentMappingResponse);

                                httpResponseDto.StatusCode = 200;
                                httpResponseDto.IsError = false;
                                httpResponseDto.Result = list;
                            }
                        }
                        else
                        {
                            httpResponseDto.Result = new { Message = "No data found" };
                        }
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Vehicle Type Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Vehicle Type Id" };
                    else
                        httpResponseDto.Result = new { Message = "No data found" };
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception:" + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }

            return httpResponseDto;
        }
        #endregion

        #region Public Equipment Mandatory
        /// <summary>
        /// This method is used to set mandatory for equipment
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> CreateEquipmentMandatory(CreateEquipmentMandatoryRequest inputObject)
        {
            string methodName = "CreateEquipmentMandatory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_CreateEquipmentMandatory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_equipment_map_Id", inputObject.EquipmentMapId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontypeId", HelperClass.DBNull(inputObject.InspectionTypeId));
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", inputObject.UserTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_IsMandatory", inputObject.IsMandatory);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;
                    mySqlCommand.Parameters.Add("p_MandatoryCount", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);

                    if (result > 0)
                    {
                        int mandatoryCount = Convert.ToInt32(mySqlCommand.Parameters["p_MandatoryCount"].Value);

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = new { Message = "Equipment mandatory created successfully", MandatoryCount = mandatoryCount };
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Please enter a valid Equipment Map Id" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Equipment Map Id does not exist" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "Please enter a valid Inspection Type Id" };
                    else if (result == -4)
                        httpResponseDto.Result = new { Message = "Inspection Type Id does not exist" };
                    else if (result == -5)
                        httpResponseDto.Result = new { Message = "Please enter a valid User Type Id" };
                    else if (result == -6)
                        httpResponseDto.Result = new { Message = "User Type Id does not exist" };
                    else if (result == -7)
                        httpResponseDto.Result = new { Message = "Inspection Type Id, User Type Id and Equipment Map Id already exists" };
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

        #region Get Equipment Mandatory
        /// <summary>
        /// This method is used to get equipment mandatory
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> GetEquipmentMandatory(GetEquipmentMandatoryRequest inputObject)
        {
            string methodName = "GetEquipmentMandatory";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetEquipmentMandatoryResponse> list = null;
            _logger.Information($"GetEquipmentMandatory2: InspectionTypeId {inputObject.InspectionTypeId} :UserTypeId {inputObject.UserTypeId}");

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetEquipmentMandatory", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectiontypeId", inputObject.InspectionTypeId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", inputObject.UserTypeId);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);

                    DataSet ds = new DataSet();
                    await Task.Run(() => sqlDataAdapter.Fill(ds));

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        DataTable dataTable = ds.Tables[0];
                        DataTable mandatoryCountDt = ds.Tables[1];

                        if (dataTable.Rows.Count > 0)
                        {
                            foreach (DataRow dataRow in dataTable.Rows)
                                _logger.Information($"GetEquipmentMandatory: {dataRow["fld_Id"]} : {dataRow["fld_IsMandatory"]}");

                            if (list == null)
                                list = new List<GetEquipmentMandatoryResponse>();

                            GetEquipmentMandatoryResponse viewEquipmentMappingResponse = null;
                            EMSubCategory viewSubCategories1 = null;
                            EMEquipment viewEquipment = null;

                            var categoryList1 = dataTable.Rows.OfType<DataRow>().Select(c => new { CategoryId = c["fld_categoryId"], Category = c["fld_category"], CategoryImagePath = c["fld_imagepath"] }).Distinct().ToList();

                            foreach (var item in categoryList1)
                            {
                                string category = item.Category.ToString();
                                string categoryImagePath = item.CategoryImagePath.ToString();
                                string path = string.Empty;

                                if (!string.IsNullOrEmpty(categoryImagePath))
                                    path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + categoryImagePath);
                                else
                                    path = (this._configuration.GetConnectionString("OperationsImageBasePath") + @"/Images/" + "CategoryDefaultImage.png");

                                viewEquipmentMappingResponse = new GetEquipmentMandatoryResponse()
                                {
                                    CategoryId = Convert.ToInt32(item.CategoryId),
                                    Category = category,
                                    CategoryImagePath = path
                                };

                                var totalSubCategories = dataTable.Rows.OfType<DataRow>().Where(w => w["fld_categoryId"].ToString().Trim() == item.CategoryId.ToString()).Select(c => new { SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString() }).Distinct().ToList();
                                foreach (var viewSubCategorioesitem in totalSubCategories)
                                {
                                    string subCategoryId = viewSubCategorioesitem.SubCategoryId;
                                    viewSubCategories1 = new EMSubCategory()
                                    {
                                        SubCategoryId = (!string.IsNullOrEmpty(subCategoryId)) ? Convert.ToInt32(viewSubCategorioesitem.SubCategoryId) : 0,
                                        SubCategory = viewSubCategorioesitem.SubCategory,
                                    };

                                    viewEquipmentMappingResponse.SubCategories = new List<EMSubCategory>();
                                    var totalequipments = dataTable.Rows.OfType<DataRow>().Where(k => k["fld_subcategoryId"].ToString() == subCategoryId && k["fld_categoryId"].ToString().Trim() == item.CategoryId.ToString()).Select(c => new { SubCategoryId = c["fld_subcategoryId"].ToString(), SubCategory = c["fld_subcategory"].ToString(), EquipmentMapId = c["fld_Id"].ToString(), EquipmentId = c["fld_equipmentId"].ToString(), Equipment = c["fld_equipment"].ToString(), IsMandatory = c["fld_IsMandatory"].ToString() }).Distinct().ToList();
                                    foreach (var equipmenytitem in totalequipments)
                                    {
                                        _logger.Information($"GetEquipmentMandatory: {equipmenytitem.EquipmentMapId} {equipmenytitem.IsMandatory}");

                                        viewSubCategories1.Equipments = new List<EMEquipment>();
                                        viewEquipment = new EMEquipment()
                                        {
                                            EquipmentMapId = Convert.ToInt32(equipmenytitem.EquipmentMapId),
                                            EquipmentId = Convert.ToInt32(equipmenytitem.EquipmentId),
                                            Equipment = equipmenytitem.Equipment,
                                            IsMandatory = Convert.ToInt32(equipmenytitem.IsMandatory)
                                        };
                                        viewSubCategories1.Equipments.Add(viewEquipment);
                                    }

                                    viewEquipmentMappingResponse.SubCategories.Add(viewSubCategories1);
                                }

                                list.Add(viewEquipmentMappingResponse);

                                httpResponseDto.StatusCode = 200;
                                httpResponseDto.IsError = false;
                                httpResponseDto.Result = new { EquipmentList = list, MandatoryCount = mandatoryCountDt.Rows[0]["MandatoryCount"].ToString() };
                            }
                        }
                        else
                        {
                            httpResponseDto.Result = new { Message = "No data found" };
                        }
                    }
                    else if (result == -1)
                        httpResponseDto.Result = new { Message = "Inspection Id does not exist" };
                    else if (result == -2)
                        httpResponseDto.Result = new { Message = "Please enter a valid Inspection Id" };
                    else if (result == -3)
                        httpResponseDto.Result = new { Message = "User Type Id does not exist" };
                    else if (result == -4)
                        httpResponseDto.Result = new { Message = "Please enter a valid User Type Id" };
                    else
                        httpResponseDto.Result = new { Message = "No data found" };
                }
            }
            catch (MySqlException ex)
            {
                _logger.Error($"{GetType().FullName},{methodName}: Exception:" + ex.Message);
                throw;
            }
            finally
            {
                _logger.Information($"{GetType().FullName},{methodName}: Closed");
                mySqlConnection.Close();

            }

            return httpResponseDto;
        }
        #endregion

        #region Get Users List With Filters
        /// <summary>
        /// This method is used to get all the users list with filters details 
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> GetUsersListWithFilters(GetUsersListWithFiltersRequest inputObject)
        {
            string methodName = "GetUsersListWithFilters";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetUsersListResponse> usersList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetUsersListWithFilters", mySqlConnection))
                {
                    DateTime.TryParse(inputObject.StartDate, out DateTime startDate);
                    DateTime.TryParse(inputObject.EndDate, out DateTime endDate);

                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_startdate", HelperClass.DBNull(startDate));
                    mySqlCommand.Parameters.AddWithValue("p_fld_enddate", HelperClass.DBNull(endDate));
                    mySqlCommand.Parameters.AddWithValue("p_fld_name", HelperClass.DBNull(inputObject.Name));
                    mySqlCommand.Parameters.AddWithValue("p_fld_phonenumber", HelperClass.DBNull(inputObject.MobileNumber));
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", HelperClass.DBNull(inputObject.UserTypeId));

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());

                    if (dt.Rows.Count > 0)
                    {
                        if (usersList == null)
                            usersList = new List<GetUsersListResponse>();

                        foreach (DataRow row in dt.Rows)
                        {
                            GetUsersListResponse user = new GetUsersListResponse()
                            {
                                Id = row["fld_Id"].ToString(),
                                CountryId = (row["fld_countryId"] != DBNull.Value && row["fld_countryId"].ToString().Trim().Length > 0) ? row["fld_countryId"].ToString() : "-",
                                CountryExtension = (row["fld_country_extension"] != DBNull.Value && row["fld_country_extension"].ToString().Trim().Length > 0) ? row["fld_country_extension"].ToString() : "-",
                                EmailAddress = (row["fld_email"] != DBNull.Value && row["fld_email"].ToString().Trim().Length > 0 && row["fld_email"].ToString().Trim() != "NULL") ? row["fld_email"].ToString() : "-",
                                FirstName = row["fld_firstname"].ToString(),
                                LastName = (row["fld_lastname"] != DBNull.Value && row["fld_lastname"].ToString().Trim().Length > 0) ? row["fld_lastname"].ToString() : "-",
                                MobileNumber = (row["fld_phonenumber"] != DBNull.Value && row["fld_phonenumber"].ToString().Trim().Length > 0) ? row["fld_phonenumber"].ToString() : "-",
                                UserId = row["fld_userId"].ToString(),
                                UserTypeId = row["fld_usertypeId"].ToString(),
                                UserType = row["fld_usertype"].ToString(),
                                CreationDate = (row["fld_creation_date"] != DBNull.Value && row["fld_creation_date"].ToString().Trim().Length > 0) ? row["fld_creation_date"].ToString() : "-",
                                CountryCode = (row["fld_country_code"] != DBNull.Value && row["fld_country_code"].ToString().Trim().Length > 0) ? row["fld_country_code"].ToString() : "-",
                            };

                            usersList.Add(user);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = usersList;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No Users accounts match your filters" };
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

        #region Public Get Vehicles List With Filters
        /// <summary>
        /// This method is used to get all the vehicles list with filters
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>Response Object</returns>
        public async Task<HttpResponseDto> GetVehiclesListWithFilters(GetVehiclesListWithFiltersRequest inputObject)
        {
            string methodName = "GetVehiclesListWithFilters";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetVehiclesListResponse> vehiclesList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetVehiclesListWithFilters", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_licenseplate", HelperClass.DBNull(inputObject.LicensePlate));
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehicletypeId", HelperClass.DBNull(inputObject.VehicleTypeId));
                    mySqlCommand.Parameters.AddWithValue("p_vehicleStatus", HelperClass.DBNull(inputObject.VehicleStatus));

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());

                    if (dt.Rows.Count > 0)
                    {
                        if (vehiclesList == null)
                            vehiclesList = new List<GetVehiclesListResponse>();

                        foreach (DataRow row in dt.Rows)
                        {
                            GetVehiclesListResponse vehicles = new GetVehiclesListResponse()
                            {
                                VehicleId = row["fld_vehicleId"].ToString(),
                                VehicleNumber = (row["fld_vehiclenumber"] != DBNull.Value && row["fld_vehiclenumber"].ToString().Trim().Length > 0) ? row["fld_vehiclenumber"].ToString() : "-",
                                VehicleType = (row["fld_vehicletype"] != DBNull.Value && row["fld_vehicletype"].ToString().Trim().Length > 0) ? row["fld_vehicletype"].ToString() : "-",
                                Odometer = (row["fld_odometer"] != DBNull.Value && row["fld_odometer"].ToString().Trim().Length > 0) ? row["fld_odometer"].ToString() : "-",
                                LicensePlate = (row["fld_licenseplate"] != DBNull.Value && row["fld_licenseplate"].ToString().Trim().Length > 0) ? row["fld_licenseplate"].ToString() : "-",
                                CreationDate = (row["fld_creation_date"] != DBNull.Value) ? row["fld_creation_date"].ToString() : "-",
                                VehicleStatus = (row["fld_VehicleStatus"] != DBNull.Value && row["fld_VehicleStatus"].ToString().Trim().Length > 0) ? row["fld_VehicleStatus"].ToString() : "-",
                            };

                            vehiclesList.Add(vehicles);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = vehiclesList;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "No Vehicle match your filter" };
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

        #region Public Change Password
        ///<summary>This method is used to Change Password</summary>
        ///<param name="inputObject">Object that contains the input data</param>
        ///<returns>change password</returns>
        public async Task<HttpResponseDto> ChangePassword(ChangePassword inputObject, string userid)
        {
            string methodName = "ChangePassword";
            _logger.Information($"{GetType().FullName},{methodName}:Started");
            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_ChangePassword", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userid);
                    mySqlCommand.Parameters.AddWithValue("p_fld_oldpassword", inputObject.OldPassword);
                    mySqlCommand.Parameters.AddWithValue("p_fld_newpassword", inputObject.NewPassword);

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

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetAppTheme", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));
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

        #region Public User Login
        /// <summary>
        /// This method is used to verify the login of the user
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>LoginUser Object</returns>
        public async Task<HttpResponseDto> UserLogin(UserLoginRequest inputObject)
        {
            string methodName = "UserLogin";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string mySqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(mySqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_UserLogin", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", inputObject.UserID);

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
                            string passwordHashValue =HelperClass.EncryptStringAES(inputObject.Password);

                            if (userTypeId == (int)UserType.Driver || userTypeId == (int)UserType.VehicleInspector)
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

                                    if (userTypeId == (int)UserType.SuperAdministrator || userTypeId == (int)UserType.Administrator
                                        || userTypeId == (int)UserType.OperationsSupervisor || userTypeId == (int)UserType.OperationsManager)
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

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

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

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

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

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetInspectionTypes", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_usertypeId", userTypeId);

                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
                    DataTable dataTable = new DataTable();
                    await Task.Run(() => sqlDataAdapter.Fill(dataTable));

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

        #region Public Generate QR Code
        /// <summary>
        /// This method is used to generate the QR code
        /// </summary>
        /// <param name="userId">User id of the user</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> GenerateQRCode(string userId)
        {
            string methodName = "GenerateQRCode";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GenerateQRCode", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;
                    mySqlCommand.Parameters.Add("p_fld_baseurl", MySqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteNonQueryAsync();

                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        string baseUrl = mySqlCommand.Parameters["p_fld_baseurl"].Value.ToString();
                        string newToken = TokenManager.GenerateToken(baseUrl);
                        string baseUrlToken = "{\"Token\":\"" + HelperClass.EncryptStringAES(newToken) + "\",\"BaseUrl\":\"" + HelperClass.EncryptStringAES(baseUrl) + "\",\"CreatedDate\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\"}";

                        QRCodeGenerator qrCodeGenerator = new QRCodeGenerator();
                        QRCodeData qrCodeData = qrCodeGenerator.CreateQrCode(baseUrlToken, QRCodeGenerator.ECCLevel.Q);
                        QRCode qrCode = new QRCode(qrCodeData);
                        Bitmap qrCodeImage = qrCode.GetGraphic(20);
                        byte[] byteImage = BitmapToBytesCode(qrCodeImage);
                        string base64Image = string.Concat("data:image/png;base64,", Convert.ToBase64String(byteImage));

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;

                        httpResponseDto.Result = new { Base64Image = base64Image };
                        _logger.Information($"{GetType().FullName},{methodName}: newToken {HelperClass.EncryptStringAES(newToken)}");
                        _logger.Information($"{GetType().FullName},{methodName}: BaseUrl {HelperClass.EncryptStringAES(baseUrl)}");

                        HttpResponseDto insertTokenDto = await InsertConfigurationToken(newToken, userId, base64Image);
                        if (insertTokenDto.StatusCode != 200)
                        {
                            _logger.Error($"{GetType().FullName},{methodName}: result {result}");
                            httpResponseDto.StatusCode = 500;
                            httpResponseDto.Result = new { Message = "A technical error occurred" };
                            return httpResponseDto;
                        }
                    }
                    else
                    {
                        httpResponseDto.Result = "No Baseurl found";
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

            return httpResponseDto;
        }

        private static Byte[] BitmapToBytesCode(Bitmap image)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                image.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }
        #endregion

        #region Public Insert Configuration Token
        /// <summary>
        /// This metohod is used to insert the token while configuring the App
        /// </summary>
        /// <param name="token">Token of the user</param>        
        /// <param name="userId">Id of the user</param>
        /// <param name="base64Image">Base64 image</param>
        /// <returns>Response object</returns>
        public async Task<HttpResponseDto> InsertConfigurationToken(string token, string userId, string base64Image)
        {
            string methodName = "InsertConfigurationToken";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_InsertConfigurationToken", mySqlConnection))
                {
                    mySqlCommand.CommandType = CommandType.StoredProcedure;
                    mySqlCommand.Parameters.AddWithValue("p_fld_token", token);
                    mySqlCommand.Parameters.AddWithValue("p_fld_userId", userId);
                    mySqlCommand.Parameters.AddWithValue("p_fld_base64Image", base64Image);

                    mySqlCommand.Parameters.Add("p_fld_result", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    await mySqlCommand.ExecuteScalarAsync();
                    int result = Convert.ToInt32(mySqlCommand.Parameters["p_fld_result"].Value);
                    if (result > 0)
                    {
                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = "Configurtion Token inserted successfully";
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

        #region Public Get Inspection Check Lists With Filter
        /// <summary>
        /// This method is used to get the inspection check lists with filters
        /// </summary>
        /// <param name="inputObject">Object that contains the input data</param>
        /// <returns>defect list object</returns>
        public async Task<HttpResponseDto> GetInspectionCheckListsWithFilter(GetInspectionCheckListsWithFilterRequest inputObject)
        {
            string methodName = "GetInspectionCheckListsWithFilter";
            _logger.Information($"{GetType().FullName},{methodName}: Started");

            HttpResponseDto httpResponseDto = new HttpResponseDto() { StatusCode = 400, IsError = true };
            List<GetInspectionCheckListsResponse> inspectionList = null;

            string sqlConnectionString = this._configuration.GetConnectionString("MySqlConnection");
            MySqlConnection mySqlConnection = new MySqlConnection(sqlConnectionString);

            try
            {
                mySqlConnection.Open();

                using (MySqlCommand mySqlCommand = new MySqlCommand("SP_GetInspectionCheckListsWithFilters", mySqlConnection))
                {
                    DateTime.TryParse(inputObject.StartDate, out DateTime startDate);
                    DateTime.TryParse(inputObject.EndDate, out DateTime endDate);

                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("p_fld_StartDate", HelperClass.DBNull(startDate.ToString("yyyy-MM-dd")));
                    mySqlCommand.Parameters.AddWithValue("p_fld_EndDate", HelperClass.DBNull(endDate.ToString("yyyy-MM-dd")));
                    mySqlCommand.Parameters.AddWithValue("p_fld_vehiclenumber", HelperClass.DBNull(inputObject.VehicleNumber));
                    mySqlCommand.Parameters.AddWithValue("p_fld_name", HelperClass.DBNull(inputObject.UserName));
                    mySqlCommand.Parameters.AddWithValue("p_fld_inspectionStatus", HelperClass.DBNull(inputObject.InspectionStatus));

                    DataTable dt = new DataTable();
                    dt.Load(await mySqlCommand.ExecuteReaderAsync());

                    if (dt.Rows.Count > 0)
                    {
                        if (inspectionList == null)
                            inspectionList = new List<GetInspectionCheckListsResponse>();

                        foreach (DataRow row in dt.Rows)
                        {
                            GetInspectionCheckListsResponse vehicleInspectionList = new GetInspectionCheckListsResponse()
                            {
                                InspectionId = (row["fld_inspectionId"] != DBNull.Value) ? Convert.ToInt32(row["fld_inspectionId"]) : 0,
                                CreatedDate = (row["fld_created_date"] != DBNull.Value) ? row["fld_created_date"].ToString() : "-",
                                SubmittedDate = (row["fld_submitted_date"] != DBNull.Value) ? row["fld_submitted_date"].ToString() : "-",
                                VehicleNumber = (row["fld_vehicle_number"] != DBNull.Value) ? row["fld_vehicle_number"].ToString() : string.Empty,
                                DriverId = (row["fld_driver_Id"] != DBNull.Value) ? row["fld_driver_Id"].ToString() : string.Empty,
                                DriverName = (row["fld_driver_name"] != DBNull.Value) ? row["fld_driver_name"].ToString() : string.Empty,
                                InspectionStatus = (row["fld_Status"] != DBNull.Value) ? row["fld_Status"].ToString() : "-",
                                DefectCount = (row["fld_defect_Count"] != DBNull.Value) ? row["fld_defect_Count"].ToString() : "-",
                                MaintenanceCount = (row["fld_maintenance_Count"] != DBNull.Value) ? row["fld_maintenance_Count"].ToString() : "-",
                            };

                            inspectionList.Add(vehicleInspectionList);
                        }

                        httpResponseDto.StatusCode = 200;
                        httpResponseDto.IsError = false;
                        httpResponseDto.Result = inspectionList;
                    }
                    else
                    {
                        httpResponseDto.Result = new { Message = "There are no checklist for this vehicle yet" };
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
    }
}
