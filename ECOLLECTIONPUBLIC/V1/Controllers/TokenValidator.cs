using ECOLLECTIONPUBLIC.Models.Request;
using ECOLLECTIONPUBLIC.Utilities;
using ECOLLECTIONPUBLIC.V1.Models.Request;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using static Amazon.RegionEndpoint;

namespace ECOLLECTIONPUBLIC.Controllers
{
    public class TokenValidator : ActionFilterAttribute
    {
        IConfiguration configuration;

        private bool tokenValidationRequired = true;
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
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
                        if (error == "Authorized")   /////////// return true if the token is valid
                        {
                            if (isAutherized(authorizationToken))   /////////// return true if the user is autherized is ready to do
                            {
                                validUser = true;
                            }
                        }
                        else if (error == "Session Timeout")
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
                TokenRequest validTokenRequest = new TokenRequest();
                validTokenRequest.userContextObj = userContextObj;
                string Uri = appConfiguration.BaseUrlGen + "v1/TokenValidator/TokenValidate";
                Models.Response.ValidTokenResponse response = generalUtility.InvokePostHttpClient<Models.Response.ValidTokenResponse, Models.Request.TokenRequest>(validTokenRequest, Uri);
                //string Uri = configuration.GetSection("v1/Token/TokenValidator").Value;
                //CVDTO.Response.Response<ValidTokenResponse> response = new CVHelpers.ApiManager().InvokePostHttpClientt<Response<ValidTokenResponse>, ValidTokenRequest>(validTokenRequest, Uri).Item1;                //ValidTokenResponse validTokenResponse = ValidToken(validTokenRequest);
                if (response.flag == 1)
                {
                    isValidToken = "Authorized";
                }
                else if (response.flag == 2)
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






    public class SecurityMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Validate and sanitize parameters in the query string
            var sanitizedQueryParams = new Dictionary<string, StringValues>();
            foreach (var queryParam in context.Request.Query)
            {
                string sanitizedValue = SanitizeInput(queryParam.Value);
                sanitizedQueryParams[queryParam.Key] = sanitizedValue;
            }

            context.Request.Query = new QueryCollection(sanitizedQueryParams);

            // Validate and sanitize headers
            var sanitizedHeaders = new HeaderDictionary();
            foreach (var header in context.Request.Headers)
            {
                string sanitizedValue = SanitizeInput(header.Value);
                sanitizedHeaders[header.Key] = sanitizedValue;
            }

            context.Request.Query = new QueryCollection(sanitizedQueryParams);

            // Check for additional parameters in the header URL
            if (HasAdditionalParameters(context.Request.Headers))
            {
                // Log or handle the presence of additional parameters
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Bad Request: Additional parameters in the header URL are not allowed.");
                return;
            }

            await _next(context);
        }

        private string SanitizeInput(StringValues input)
        {
            // Implement your sanitization logic here (e.g., replace single quotes with double quotes)
            return input.ToString().Replace("'", "\"");
        }

        private bool HasAdditionalParameters(IHeaderDictionary headers)
        {
            // Implement your logic to check for additional parameters in the header URL
            // For example, check if there are parameters other than the expected ones
            var allowedHeaders = new List<string> { "Accept", "Content-Type" };
            return headers.Keys.Any(header => !allowedHeaders.Contains(header));
        }
    }

    public static class SecurityMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityMiddleware>();
        }
    }



}
