using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace VehicleInspection.HelperClass
{
    public static class HelperClass
    {
        /// <summary>
        /// This secret key used in AES encryption and decryption
        /// </summary>
        private static readonly string _keyStr = "8080808080808080";
        /// <summary>
        /// This secret initialization vector used in AES encryption and decryption
        /// </summary>
        private static readonly string _ivStr = "8080808080808080";

        /// <summary>
        /// Used to store app image base path
        /// </summary>
        public static string AppImageBasePath { set; get; }

        /// <summary>
        /// Used to store token expiry time
        /// </summary>
        public static readonly int TokenTime = 15; // Minutes

        #region Public AES Encryption and Decryption
        /// <summary>
        /// This method is used to encrypt the string
        /// </summary>
        /// <param name="plainText">String to encrypt</param>
        /// <returns>Encrypted string</returns>
        public static string EncryptStringAES(string plainText)
        {
            byte[] keybytes = Encoding.UTF8.GetBytes(_keyStr);
            byte[] iv = Encoding.UTF8.GetBytes(_ivStr);

            byte[] encrypted = EncryptStringToBytes(plainText, keybytes, iv);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// This method is used to decrypt the cipher text
        /// </summary>
        /// <param name="cipherText">Cipher text to decrypt</param>
        /// <returns>Decrypted string</returns>
        public static string DecryptStringAES(string cipherText)
        {
            byte[] keybytes = Encoding.UTF8.GetBytes(_keyStr);
            byte[] iv = Encoding.UTF8.GetBytes(_ivStr);

            byte[] encrypted = Convert.FromBase64String(cipherText);
            string decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);

            return string.Format(decriptedFromJavascript);
        }

        /// <summary>
        /// This method is used to encrypt the text using key and initialization vector
        /// </summary>
        /// <param name="plainText"></param>
        /// <param name="key">Secret key</param>
        /// <param name="iv">Secret initialization vector</param>
        /// <returns>Return the encrypted bytes</returns>
        private static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            // Check arguments.  
            if (plainText == null || plainText.Length <= 0)
            {
                throw new ArgumentNullException("plainText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            byte[] encrypted;
            // Create a RijndaelManaged object  
            // with the specified key and IV.  
            using (RijndaelManaged rijAlg = new RijndaelManaged())
            {
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                ICryptoTransform encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption.  
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            // Write all data to the stream.  
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            // Return the encrypted bytes from the memory stream.  
            return encrypted;
        }

        /// <summary>
        /// This method is used to decrypt the cipher text
        /// </summary>
        /// <param name="cipherText">Cipher text to decrypt</param>
        /// <param name="key">Secret key</param>
        /// <param name="iv">Secret initialization vector</param>
        /// <returns>Return the decrypted text</returns>
        private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.  
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }

            // Declare the string used to hold
            // the decrypted text.  
            string plaintext = null;

            // Create an RijndaelManaged object  
            // with the specified key and IV.  
            using (RijndaelManaged rijAlg = new RijndaelManaged())
            {
                // Settings  
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                ICryptoTransform decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                try
                {
                    // Create the streams used for decryption.  
                    using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                    {
                        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream  
                                // and place them in a string.  
                                plaintext = srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                catch (CryptographicException ex)
                {
                    throw new CryptographicException("DecryptStringFromBytes: Error in base64Encode" + ex.Message);
                }
            }

            return plaintext;
        }
        #endregion

        #region Public Base64 Encode and Decode
        /// <summary>
        /// This function encodes the string 
        /// </summary>
        /// <param name="textToEncode">Text to encode</param>
        /// <returns>Encoded string</returns>
        public static string EncodePasswordToBase64(string textToEncode)
        {
            try
            {
                byte[] encData_byte = System.Text.Encoding.UTF8.GetBytes(textToEncode);
                return Convert.ToBase64String(encData_byte);
            }
            catch (CryptographicException ex)
            {
                throw new CryptographicException("EncodePasswordToBase64: Error in base64Encode" + ex.Message);
            }
        }

        /// <summary>
        /// This function decodes the string
        /// </summary>
        /// <param name="encodedText">Encoded text to decode</param>
        /// <returns>string value</returns>
        public static string DecodeFrom64(string encodedText)
        {
            string result = string.Empty;
            try
            {
                System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
                System.Text.Decoder utf8Decode = encoder.GetDecoder();
                byte[] todecode_byte = Convert.FromBase64String(encodedText);
                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
                char[] decoded_char = new char[charCount];
                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
                result = new string(decoded_char);
            }
            catch
            {
                // Suppress the error.
            }

            return result;
        }
        #endregion

        #region Public Convert Objects
        /// <summary>
        /// This method is used to convert object 
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="sourceObj">Source object to be converted</param>
        /// <returns>Returns </returns>
        public static T ConvertObject<T>(object sourceObj)
        {
            Type destType = typeof(T);
            T destObj = Activator.CreateInstance<T>();

            try
            {
                if (sourceObj.GetType() == typeof(JObject))
                {
                    foreach (JProperty sourceJProperty in (sourceObj as JObject).Properties())
                    {
                        foreach (PropertyInfo destinationPropertyInfo in destType.GetProperties())
                        {
                            if (destinationPropertyInfo.Name == sourceJProperty.Name)
                            {
                                var value = (object)null;
                                if (destinationPropertyInfo.PropertyType == typeof(string))
                                    value = sourceJProperty.Value.ToString();
                                else if (destinationPropertyInfo.PropertyType == typeof(int))
                                    value = Convert.ToInt32(sourceJProperty.Value);
                                else if (destinationPropertyInfo.PropertyType == typeof(DateTime))
                                    value = Convert.ToDateTime(sourceJProperty.Value);
                                else if (destinationPropertyInfo.PropertyType == typeof(decimal))
                                    value = Convert.ToDecimal(sourceJProperty.Value);
                                else if (destinationPropertyInfo.PropertyType == typeof(Boolean))
                                    value = Convert.ToBoolean(sourceJProperty.Value);
                                destinationPropertyInfo.SetValue(destObj, value, null);
                            }
                        }
                    }
                }
                else
                {
                    foreach (PropertyInfo sourcePropertyInfo in sourceObj.GetType().GetProperties())
                    {
                        foreach (PropertyInfo destPropertyInfo in destType.GetProperties())
                        {
                            if (destPropertyInfo.Name == sourcePropertyInfo.Name)
                                destPropertyInfo.SetValue(destObj, sourcePropertyInfo.GetValue(sourceObj, null), null);
                        }
                    }
                }
            }
            catch
            {
                // Suppress the error
            }

            return destObj;
        }

        /// <summary>
        /// This method is used to convert datatable to list
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="dt">DataTable to be converted</param>
        /// <returns>Returns list</returns>
        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        /// <summary>
        /// This method is used to convert list object to datatable
        /// </summary>
        /// <typeparam name="T">Type object</typeparam>
        /// <param name="items">List items</param>
        /// <returns>Returns datatable</returns>
        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            // Get all the properties by using reflection   
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in props)
            {
                // Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {

                    values[i] = props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
        #endregion

        #region Public GetItem
        /// <summary>
        /// This method is used to get the item
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="dr">DataRow to be checked</param>
        /// <returns>Return type</returns>
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                }
            }

            return obj;
        }
        #endregion

        #region Public DBNull
        /// <summary>
        /// This method is used to return DBNull when empty
        /// </summary>
        /// <param name="value">Value to be checked</param>
        /// <returns>Returns DBNull as object</returns>
        public static object DBNull(object value)
        {
            if (value == null)
                return System.DBNull.Value;

            if (value is DateTime time)
            {
                if (time.Date == DateTime.MinValue.Date)
                    return System.DBNull.Value;
                else
                    return time.ToString("yyyy-MM-dd");
            }

            if (value is string @string && string.IsNullOrEmpty(@string))
            {
                return System.DBNull.Value;
            }

            return value;
        }
        #endregion

        #region Public DataTableToJSONWithJSONNet
        /// <summary>
        /// This method is used to return DBNull when empty
        /// </summary>
        /// <param name="table">DataTable to be converted</param>
        /// <returns>Returns json as string</returns>
        public static string DataTableToJSONWithJSONNet(DataTable table)
        {
            return JsonConvert.SerializeObject(table);
        }

        #endregion
    }
}