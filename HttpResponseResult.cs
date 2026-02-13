using Microsoft.AspNetCore.Mvc;

namespace VehicleInspection.HttpResponseResult
{
    public static class HttpResponseResult
    {
        /// <summary>
        /// This method used to return proper action object 
        /// </summary>
        /// <param name="dynamicResult">Dynamic object</param>
        /// <returns>Return as action object </returns>
        public static IActionResult ResultHandling(dynamic dynamicResult)
        {
            return new BaseHttpResponseResult().ResultHandling(dynamicResult);
        }
    }

    public class BaseHttpResponseResult : ControllerBase
    {
        /// <summary>
        /// This method used to return proper action object 
        /// </summary>
        /// <param name="dynamicResult">Dynamic object</param>
        /// <returns>Return as action object </returns>
        public IActionResult ResultHandling(dynamic dynamicResult)
        {
            HttpResponseDto httpResponseDto = null;

            try
            {
                // Create HttpResponseDto object
                httpResponseDto = new HttpResponseDto()
                {
                    StatusCode = dynamicResult.StatusCode,
                    IsError = (dynamicResult.StatusCode != 200),
                };

                // Initialize the result object
                if (dynamicResult == null || dynamicResult.Value == null)
                    httpResponseDto.Result = new { Message = "No data found" };
                else
                    httpResponseDto.Result = (dynamicResult != null && dynamicResult.Value != null && dynamicResult.Value.GetType() == typeof(string)) ? new { Message = dynamicResult.Value } : dynamicResult.Value;
            }
            catch
            {
                // Suppress the error
            }

            // Return the action result object
            return StatusCode(dynamicResult.StatusCode, httpResponseDto);
        }
    }

    public class HttpResponseDto
    {
        /// <summary>
        /// Used to store the status code
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Used to store the error value
        /// </summary>
        public bool IsError { get; set; }

        /// <summary>
        /// Used to store the result set
        /// </summary>
        public object Result { get; set; }
    }
}