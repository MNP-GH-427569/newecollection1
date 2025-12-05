using APIBaseClassLibrary.V1.Models.Request;
using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;

namespace APIBaseClassLibrary.V1.BLL
{
    public class ApiBaseBLL
    {
        //public SendSmsResponse SendSMS(SendSmsRequest request)
        //{


        //    SendSmsResponse response = new SendSmsResponse();
        //    SMS SMSobj = new SMS();
        //    var smsout = SMSobj.SendSMS(request.firm_id, request.mobileNo, request.Message, request.accountType, request.code);
        //    response.Outmessage = smsout;
        //    return response;
        //}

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
    }
}
