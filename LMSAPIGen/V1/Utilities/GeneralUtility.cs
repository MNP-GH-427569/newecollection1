using DataAccessLibrary;
using LMSAPIGen.V1.Controllers;
using LMSAPIGen.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Utilities
{
    public class GeneralUtility
    {
        private HttpClient httpClient = new HttpClient();

        //private RijndaelManaged myRijndael = new RijndaelManaged();
        //private int iterations;
        //private byte[] salt;
        HttpContext httpContext;
        public T InvokePostHttpClient<T, F>(F obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                   

                }

            }

            return (T)ob;
        }

        public EncryptedResponse InvokePostHttp2(string obj, string url, string token)
        {
            //DbConnectionHandler1 objDbConnectionHandler = new DbConnectionHandler1();
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (token == null || token == "")
            {
                nwresponse.message = "UnAuthorized";
                return nwresponse;
            }
            string orgtoken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiMCwnMzUxODg4JywwNzQ3OSIsImlzcyI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTAwMCIsImF1ZCI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTAwMCJ9.whOx0wZgxFwmeR__rkiG6PQF2fXkAwr2S2dUGxWL9sg";
            string[] value = token.Split("QCMkJV4mKg");
            token = value[0] + value[2];

            if (value[1] == null || value[1] == "")
            {
                nwresponse.message = "UnAuthorized";
                return nwresponse;
            }
            if(token != orgtoken || token ==null || token == "")
            {
                nwresponse.message = "UnAuthorized";
                return nwresponse;
            }
            string contents = DecryptPassword1(obj, value[1]);

            var jsonResponse = string.Empty;
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();

                    if (jsonResponse.Contains("ORA-"))
                    {
                       // string error = objDbConnectionHandler.InsertErrorLog("LMS", contents, jsonResponse, null);

                        JObject jsonObject = JObject.Parse(jsonResponse);

                        string newKeyValue = "Internal Server Error";
                        jsonObject["status"]["message"] = newKeyValue;

                        string updatedJsonString = jsonObject.ToString();

                        string ob = EncryptPassword1(updatedJsonString, value[1]);

                        var MyString = ob;
                        var first = MyString.Substring(0, (int)(MyString.Length / 2));
                        var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                        var result = first + value[1] + last;

                        nwresponse.message = result;


                    }
                    else
                    {
                        string ob = EncryptPassword1(jsonResponse.ToString(), value[1]);

                        var MyString = ob;
                        var first = MyString.Substring(0, (int)(MyString.Length / 2));
                        var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                        var result = first + value[1] + last;

                        nwresponse.message = result;
                    }
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                }

            }
            return nwresponse;
        }
        public EncryptedResponse InvokePostHttp(string obj, string url)
        {
            
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();


            //string[] value = token.Split("MQ==");
            

            
            string contents = DecryptPassword(obj);
            //string contents = JsonConvert.SerializeObject(obj);
           // string contents = DecryptPassword(input);
            var jsonResponse = string.Empty;
           // Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();

                   
                        string ob = EncryptPassword(jsonResponse.ToString());

                        nwresponse.message = ob;
                    
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                   

                }

            }

            return nwresponse;
        }

        public EncryptedResponse InvokePostHttp21(string obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();

            var cts = new CancellationTokenSource();
            //string[] value = token.Split("MQ==");



            string contents = DecryptPassword(obj);
            //string contents = JsonConvert.SerializeObject(obj);
            // string contents = DecryptPassword(input);
            var jsonResponse = string.Empty;
            // Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                //httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true });
                httpClient.Timeout = TimeSpan.FromMinutes(10);
                cts.CancelAfter(httpClient.Timeout);
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();


                    string ob = EncryptPassword(jsonResponse.ToString());

                    nwresponse.message = ob;

                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                }

            }

            return nwresponse;
        }
        public T InvokeGetHttpClientWithoutRequest21<T>(string url, string authToken)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            var cts = new CancellationTokenSource();

            var jsonResponse = string.Empty;
            Object ob = new object();
            //try
            //{
           // using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
            {
                httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true });
                httpClient.Timeout = TimeSpan.FromMinutes(30);
                cts.CancelAfter(httpClient.Timeout);

                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                response = httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }
            //}
            //catch (Exception ex)
            //{
            //    T Obj = Activator.CreateInstance<T>();
            //    if (cts.IsCancellationRequested)
            //    {
            //       // Obj = Activator.CreateInstance<T>();
            //        jsonResponse = "Api call failed because the Api did not properly respond after a period of time";
            //    }
            //    else
            //    {

            //        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
            //      //  Obj = JsonConvert.DeserializeObject<G>(jsonResponse);
            //    }

            //}
            return (T)ob;
        }
        public EncryptedResponse InvokePostHttp1(string obj, string url,string token)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();


            string[] value = token.Split("QCMkJV4mKg");
            token = value[0] + value[2];

            if(value[1]==null|| value[1] == "")
            {
                return nwresponse;
            }

            string query = "select count(*) tbl_key_updation where key='"+value[1]+"' and token='"+ token+"'";

            int count=objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
            if (count > 0)
            {

                query = "select (sysdate- t.updtd_time)* 24 * 60 from tbl_key_updation t where key='" + value[1] + "' and token='" + token + "'";
                decimal count1 = objDbConnectionHandler.ExecuteScalar<decimal>(query, DbConnectionHandler.SQLMode.Query, null);

                if (count1 <= 3)
                {


                    string contents = DecryptPassword1(obj, value[1]);

                    var jsonResponse = string.Empty;
                    using (var httpClient = new HttpClient())
                    {
                        httpClient.DefaultRequestHeaders.Clear();
                        response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                        if (response.IsSuccessStatusCode)
                        {

                            jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();

                            if (jsonResponse.Contains("ORA-"))
                            {
                                string error = objDbConnectionHandler.InsertErrorLog("LMS", contents, jsonResponse, null);

                                JObject jsonObject = JObject.Parse(jsonResponse);

                                string newKeyValue = "Internal Server Error";
                                jsonObject["status"]["message"] = newKeyValue;

                                string updatedJsonString = jsonObject.ToString();

                                string ob = EncryptPassword1(updatedJsonString, value[1]);

                                var MyString = ob;
                                var first = MyString.Substring(0, (int)(MyString.Length / 2));
                                var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                                var result = first+value[1]+last;

                                nwresponse.message = result;


                            }
                            else
                            {
                                string ob = EncryptPassword1(jsonResponse.ToString(), value[1]);

                                var MyString = ob;
                                var first = MyString.Substring(0, (int)(MyString.Length / 2));
                                var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                                var result = first+value[1]+last;

                                nwresponse.message = result;
                            }
                            //ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                        }

                    }
                }
                else
                {
                    

                    //string ob = EncryptPassword1(error, value[1]);
                    nwresponse.message = "UnAuthorized";

                }
            }
            else
            {

                nwresponse.message= "UnAuthorized";

            }

            return nwresponse;
        }

        public EncryptedResponse EncryptedDtl1(string url,string token)
        {
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            var jsonResponse = string.Empty;
            var ob = string.Empty;
            Object ob1 = new object();

            string[] value = token.Split("QCMkJV4mKg");
            token = value[0] + value[2];

            if (value[1] == null || value[1] == "")
            {
                return nwresponse;
            }

            string query = "select count(*) tbl_key_updation where key='" + value[1] + "' and token='" + token + "'";

            int count = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);

            if (count > 0)
            {
                query = "select (sysdate- t.updtd_time)* 24 * 60 from tbl_key_updation t where key='" + value[1] + "' and token='" + token + "'";
                decimal count1 = objDbConnectionHandler.ExecuteScalar<decimal>(query, DbConnectionHandler.SQLMode.Query, null);

                if (count1 <= 3)
                {


                    using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
                    {

                        response = httpClient.GetAsync(url).Result;

                        if (response.IsSuccessStatusCode)
                        {

                            jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();

                            if (jsonResponse.Contains("ORA-"))
                            {
                                string error = objDbConnectionHandler.InsertErrorLog("LMS", url, jsonResponse, null);

                                JObject jsonObject = JObject.Parse(jsonResponse);

                                string newKeyValue = "Internal Server Error";
                                jsonObject["status"]["message"] = newKeyValue;

                                string updatedJsonString = jsonObject.ToString();

                                 ob = EncryptPassword1(updatedJsonString, value[1]);

                                var MyString = ob;
                                var first = MyString.Substring(0, (int)(MyString.Length / 2));
                                var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                                var result = first+value[1]+last;

                                nwresponse.message = result;


                            }
                            else
                            {
                                 ob = EncryptPassword1(jsonResponse.ToString(), value[1]);

                                var MyString = ob;
                                var first = MyString.Substring(0, (int)(MyString.Length / 2));
                                var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                                var result = first + value[1] + last;

                                nwresponse.message = result;
                            }

                        }

                    }
                }
                else
                {

                    nwresponse.message = "UnAuthorized";

                }

            }
            else
            {

                nwresponse.message = "UnAuthorized";

            }
            return nwresponse;
        }

        public EncryptedResponse InvokePostHttpLogin(string obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();
            // object[] inputArray = new object[1];
            // inputArray[0]= obj;
            string[] str = new string[1];

            //// str[0]=inputArray[0];
            // string[] resultArray = Array.ConvertAll(inputArray, x => x.ToString());
            string contents = DecryptPassword(obj);
            string emp = contents.Substring(15, 6);
            //string contents = JsonConvert.SerializeObject(obj);
            // string contents = DecryptPassword(input);
            var jsonResponse = string.Empty;
            // Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                    string ob = EncryptPassword(jsonResponse.ToString());
                    string ob1 = EncryptPassword(emp.ToString());

                    var MyString1 = ob1;
                    var first1 = MyString1.Substring(0, (int)(MyString1.Length / 2));
                    var last1 = MyString1.Substring((int)(MyString1.Length / 2), (int)(MyString1.Length / 2));

                    var MyString = ob;
                    var first = MyString.Substring(0, (int)(MyString.Length / 2));
                    var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));

                    Random random = new Random();
                    int randomNumber = random.Next(1, 11);

                    if (randomNumber % 2 == 0)
                    {
                        ob = first1 + first + ob1 + last + last1;
                    }
                    else
                    {
                        ob = last1 + first + ob1 + last + first1;
                    }


                    nwresponse.message = ob;

                }

            }

            return nwresponse;
        }
        public async Task<T> InvokePostHttpClientasyc<T, F>(F obj, string url, string authToken = null)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }
            return await Task.FromResult<T>((T)ob);
        }


        public T InvokePostHttpClientWithoutRequest<T>(string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };

            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, null).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }

        public string BuildACEOnPremiseRequestUrl(string ip, string port, string url = "")
        {
            string urlFormat = "http://{0}:{1}";
            string requestUrl = "";
            if (!string.IsNullOrEmpty(url))
            {
                requestUrl = url;
            }
            else if (!string.IsNullOrEmpty(ip) && string.IsNullOrEmpty(port))
            {
                requestUrl = ip;
            }
            else
            {
                requestUrl = string.Format(urlFormat, ip, port);
            }
            return requestUrl;
        }


        public T InvokeGetHttpClientWithoutRequest<T>(string url, string authToken)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };

            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
            {
                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                response = httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                }

            }

            return (T) ob;
        }

        private static void AddHeaders(HttpRequestHeaders httpRequestHeaders, bool isPostOperation = false, string sampleUserContext = "")
        {
            httpRequestHeaders.Accept.Clear();
            //string sampleUserContext = string.Empty;
            httpRequestHeaders.Add("Authorization", sampleUserContext);
            if (isPostOperation)
                httpRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
        public EncryptedResponse EncryptedDtl (string url)
        {
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();
            var jsonResponse = string.Empty;
            var ob = string.Empty;
            Object ob1 = new object();
            using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
            {
                
                response = httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                    //string ob1 = EncryptPassword(ob.ToString()); ob
                    ob = EncryptPassword(jsonResponse.ToString());
                    nwresponse.message = ob;
                    
                }

            }
            return nwresponse;
        }
       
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
            using (var rijAlg = new RijndaelManaged())
            {
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                var encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption.  
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.  
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            // Return the encrypted bytes from the memory stream.  
            return encrypted;
        }
        public string EncryptPassword(string EncryptedText)
        {
            
            string ret = string.Empty;
            string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            var decriptedFromJavascript = EncryptStringToBytes(EncryptedText, keybytes, iv);
            return ret = Convert.ToBase64String(decriptedFromJavascript);
           

        }
        public string EncryptPassword1(string EncryptedText,string key)
        {

            string ret = string.Empty;
            //string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            var decriptedFromJavascript = EncryptStringToBytes(EncryptedText, keybytes, iv);
            return ret = Convert.ToBase64String(decriptedFromJavascript);


        }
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
            using (var rijAlg = new RijndaelManaged())
            {
                //Settings  
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                try
                {
                    // Create the streams used for decryption.  
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {

                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream  
                                // and place them in a string.  
                                plaintext = srDecrypt.ReadToEnd();

                            }

                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }

            return plaintext;
        }
        public string DecryptPassword(string EncryptedText)
        {
            
            string ret = string.Empty;
            string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            if (EncryptedText == null)
            {
                return EncryptedText;
            }
            else
            {
                var encrypted = Convert.FromBase64String(EncryptedText);
                var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
                return decriptedFromJavascript;
            }

        }
        public string DecryptPassword1(string EncryptedText,string key)
        {

            string ret = string.Empty;
            //string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            if (EncryptedText == null)
            {
                return EncryptedText;
            }
            else
            {
                var encrypted = Convert.FromBase64String(EncryptedText);
                var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
                return decriptedFromJavascript;
            }

        }
        public class CustomResponseHeaderMiddleware
        {
            private readonly RequestDelegate _next;

            public CustomResponseHeaderMiddleware(RequestDelegate next)
            {
                _next = next;
            }

            public async Task Invoke(HttpContext context)
            {
                
                context.Response.OnStarting(state =>
                {
                    var httpContext = (HttpContext)state;
                    httpContext.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000");
                    httpContext.Response.Headers.Add("X-Content-Type-Options", "nosniff");
                    httpContext.Response.Headers.Add("X-Xss-Protection", "1; mode=block");
                    httpContext.Response.Headers.Add("X-Frame-Options", "DENY");
                    httpContext.Response.Headers.Add("Referrer-Policy", "no-referrer");
                    httpContext.Response.Headers.Add("X-Permitted-Cross-Domain-Policies", "none");
                    //httpContext.Response.Headers.Add("Feature-Policy", camera 'none'; geolocation 'none'; microphone 'none'; usb 'none'");
                    httpContext.Response.Headers.Add("Content-Security-Policy","default-src 'self'; report-uri /idgreport");
                   
                    return Task.CompletedTask;
                }, context);

                await _next(context);
            }
        }
        public class ApiClient
        {
            private readonly HttpClient _httpClient;

            public ApiClient(HttpClient httpClient)
            {
                _httpClient = httpClient;
            }

            public HttpClient GetApiClient()
            {
                return _httpClient;
            }
        }




    }
}
