using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    public class TokenValidator: ActionFilterAttribute
    {
        IConfiguration configuration;

        private bool tokenValidationRequired = true;
        Utilities.GeneralUtility generalUtility = new Utilities.GeneralUtility();
        Utilities.AppConfiguration appConfiguration = new Utilities.AppConfiguration();
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool validUser = false;
            if (isServiceAvailable())   /////////// return true if the api service is ready to do
            {
                if (isDBServerAvailable())   /////////// return true if the DB server is available
                {
                    StringValues authorizationToken;
                    filterContext.HttpContext.Request.Headers.TryGetValue("Authorization", out authorizationToken);
                    string controllerName = filterContext.RouteData.Values["controller"].ToString();
                    string actionName = filterContext.RouteData.Values["action"].ToString();
                    var Method = filterContext.HttpContext.Request.Method.ToString();

                    if (Method == "POST")
                    {
                        if (filterContext.HttpContext.Request.QueryString.HasValue)
                        {
                            filterContext.Result = new StatusCodeResult(400);
                            return;
                        }
                    }


                    string[] cname = { "employee", "login" };

                    if (isTokenAvailable(authorizationToken))   /////////// return true if the token is available in the token
                    {
                        string error = isValidToken(authorizationToken);
                        if (error== "Authorized")   /////////// return true if the token is valid
                        {
                            if (isAutherized(authorizationToken))   /////////// return true if the user is autherized is ready to do
                            {
                                validUser = true;
                            }
                        }
                        else if(error== "Session Timeout")
                        {
                            filterContext.Result = new StatusCodeResult(440);
                            return;

                        }
                    }
                }
            }

            if (!validUser)
            {
                filterContext.Result = new StatusCodeResult(401);
                return;
            }
        }

        private bool isTokenAvailable(string userContextObj)
        {
            bool checkToken = false;
            if (userContextObj != null)
            {
                checkToken = true;
            }
            return checkToken;
        }

        private bool isAutherized(string userContextObj)
        {
            return true;
        }

        private string isValidToken(string userContextObj)
        {
            //bool isValidToken = false;
            string isValidToken = "false";
            try
            {
                Models.Request.ValidTokenRequest validTokenRequest = new Models.Request.ValidTokenRequest();
                validTokenRequest.userContextObj = userContextObj;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/TokenValidate";
                Models.Response.ValidTokenResponse response = generalUtility.InvokePostHttpClient<Models.Response.ValidTokenResponse, Models.Request.ValidTokenRequest>(validTokenRequest, Uri);
                //string Uri = configuration.GetSection("v1/Token/TokenValidator").Value;
                //CVDTO.Response.Response<ValidTokenResponse> response = new CVHelpers.ApiManager().InvokePostHttpClientt<Response<ValidTokenResponse>, ValidTokenRequest>(validTokenRequest, Uri).Item1;                //ValidTokenResponse validTokenResponse = ValidToken(validTokenRequest);
                if(response.flag == 1)
                {
                    isValidToken = "Authorized";
                }
                else if(response.flag==2)
                {
                    isValidToken = "Session Timeout";
                }
                


            }
            catch (Exception ex)
            {
                isValidToken = "Unauthorized";
            }
            return isValidToken;
        }

        private bool isDBServerAvailable()
        {
            return true;
        }

        private bool isServiceAvailable()
        {
            return true;
        }
    }
}
