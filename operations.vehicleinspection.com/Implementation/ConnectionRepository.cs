using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;

namespace operations.vehicleinspection.com.Implementation
{
    public class ConnectionRepository : IDisposable
    {
        /// <summary>
        /// This variable used to store the connection string.
        /// </summary>
        public string ConnectionString;

        /// <summary>
        /// This variable used to store the imageBasePath.
        /// </summary>
        public string ImageBasePath;

        /// <summary>
        /// This variable used to store the Operations Image Base Path.
        /// </summary>
        public string OperationsImageBasePath;

        /// <summary>
        /// This variable used to store the service url.
        /// </summary>
        public string GetAppWebrootUrl;

        /// <summary>
        /// This variable used to store the object.
        /// </summary>
        protected SqlConnection SqlConnection;

        /// <summary>
        /// This variable used to store the object.
        /// </summary>
        protected MySqlConnection MySqlConnection;

        /// <summary>
        /// Connection Repository
        /// </summary>
        public ConnectionRepository()
        {
            // Please change the server,uid and pwd of database configuration in ConnectionString 
            //this.ConnectionString = @"server=SRVDBSPS01\INITSPS;uid=initSPS;pwd=initSP21;Initial Catalog=db_vehicleinspection; Max Pool Size=5000";

            this.ConnectionString = "server=localhost;user=root;password=spsoft;database=db_dev_init";

            // Please change the hosting server name and port number of app.vehicleinspection.com project in ImageBasePath
            this.ImageBasePath = "https://sahara.initse.ae:1700/app.vehicleinspection.com/wwwroot";

            // Please change the hosting server name and port number of operations.vehicleinspection.com project in OperationsImageBasePath
            this.OperationsImageBasePath = "https://sahara.initse.ae:1700/operations.vehicleinspection.com/wwwroot";

            // Please change the hosting server name and port number of app.vehicleinspection.com project in GetAppWebrootUrl
            this.GetAppWebrootUrl = "https://sahara.initse.ae:1700/app.vehicleinspection.com/App/GetAppWebrootUrl";

            this.MySqlConnection = new MySqlConnection(this.ConnectionString);
        }

        /// <summary>
        /// Connection Dispose
        /// </summary>
        public void Dispose()
        {
            //this.SqlConnection.Close();
            this.MySqlConnection.Close();
        }
    }
}
