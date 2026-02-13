using OfficeOpenXml;
using System;
using System.Linq;

namespace operations.vehicleinspection.com.Implementation
{
    public static class EpPlusExtensionMethods
    {
        /// <summary>
        /// This method is used to identify the column index by column name
        /// </summary>
        /// <param name="ws">ExcelWorksheet object</param>
        /// <param name="columnName">Column name to find</param>
        /// <returns>Returns column index</returns>
        public static int GetColumnByName(this ExcelWorksheet ws, string columnName)
        {
            if (ws == null)
            {
                throw new ArgumentNullException(nameof(ws));
            }

            try
            {
                return ws.Cells["1:1"].First(c => c.Value.ToString() == columnName).Start.Column;
            }
            catch
            {
                return -1;
            }
        }
    }
}
