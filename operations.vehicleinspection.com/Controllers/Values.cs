using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace operations.vehicleinspection.com.Controllers
{
    [Produces("application/json")]
    [EnableCors("CorsPolicy")]
    [Route("[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        /// <summary>
        /// This variable used for hosting environment object
        /// </summary>
        private readonly IHostingEnvironment _hostingEnvironment;

        /// <summary>
        /// Controller method
        /// </summary>
        /// <param name="hostingEnvironment">IHostingEnvironment object</param>
        public ValuesController(IHostingEnvironment hostingEnvironment)
        {
            this._hostingEnvironment = hostingEnvironment;
        }

        // GET api/values
        [HttpGet]
        public ActionResult<IEnumerable<string>> Get()
        {
            string text = $"Environment: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}, IpAddress: {Request.HttpContext.Connection.RemoteIpAddress}, ContentRootPath: {_hostingEnvironment.ContentRootPath}, WebRootPath: {_hostingEnvironment.WebRootPath}";
            return new string[] { text };
        }
    }
}
