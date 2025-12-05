using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using LMSAPIGen.V1.Controllers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Cors.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Swagger;
using static LMSAPIGen.V1.Utilities.GeneralUtility;

namespace LMSAPIGen
{
    public class Startup
    {
        string[] corsOrigin = { "https://uatvef.manappuram.com", "http://localhost:4200", "https://mavef.manappuram.com", "http://localhost:4500" };

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddSwaggerGen(options =>
            {

                // swagger added for documentation
                options.SwaggerDoc("v1", new Info { Title = "LMSAPIGen", Version = "V1" });


                options.AddSecurityDefinition("Bearer", new ApiKeyScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = "header",
                    Type = "apiKey"
                });
                options.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>>
                {
                    { "Bearer", new string[] { } }
                });

            });

            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
                options.Secure = CookieSecurePolicy.Always;
                options.HttpOnly = HttpOnlyPolicy.Always;
            });
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            //services.AddSingleton<ApiClient>();
            services.AddDistributedMemoryCache();
            //services.AddTransient<TokenValidator>();
            services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);
            services.AddResponseCompression(options => { options.MimeTypes = MimeTypes.CommonMimeTypes; });
            ////////////////////
            services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN"; // Custom header name
            });
            ////////////////////////
            services.AddCors(options =>
            {
                options.AddPolicy("fiver",
                    policy => policy.WithOrigins(corsOrigin).AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin().AllowCredentials()
                    );
            });
            
            services.AddMvc(options =>
            {
                options.Filters.Add(new CorsAuthorizationFilterFactory("fiver"));
            
            });



        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.Use(async (context, next) =>

            {
                var access_token = context.Request.Headers["Authorization"];

                context.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN"); // Or this
                context.Response.Headers.Add("X-Xss-Protection", "1; mode=block");  // Or this
                context.Response.Headers.Add("X-Content-Type-Options", "nosniff"); // Or this
                context.Response.Headers.Add("Referrer-Policy", "no-referrer");
                context.Response.Headers.Remove("X-Powered-By");
                context.Response.Headers.Add("Server", "no-referrer");
                //context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
                context.Response.Headers.Remove("X-AspNet-Version");
                context.Response.Headers.Remove("X-AspNetMvc-Version");
                context.Response.Headers.Remove("Server");
                //context.Request.Headers.Remove("Cookie");

                context.Response.OnStarting(state =>
                {
                    var ctx = (HttpContext)state;

                    if (!ctx.Response.Headers.ContainsKey("Arr-Disable-Session-Affinity"))
                    {
                        ctx.Response.Headers.Add("Arr-Disable-Session-Affinity", "True"); // Disables the Azure ARRAffinity cookie
                    }

                    if (ctx.Response.Headers.ContainsKey("server"))
                    {
                        ctx.Response.Headers.Remove("server"); // For security reasons
                    }

                    if (ctx.Response.Headers.ContainsKey("x-powered-by") || ctx.Response.Headers.ContainsKey("X-Powered-By"))
                    {
                        ctx.Response.Headers.Remove("x-powered-by");
                        ctx.Response.Headers.Remove("X-Powered-By");
                    }


                    if (!ctx.Response.Headers.ContainsKey("X-Frame-Options"))
                    {
                        ctx.Response.Headers.Add("X-Frame-Options", "DENY");
                    }

                    return Task.FromResult(0);
                }, context);


                await next();

            });

            var cookiePolicyOptions = new CookiePolicyOptions
            {
                MinimumSameSitePolicy = SameSiteMode.Strict,
                Secure = CookieSecurePolicy.Always,
                HttpOnly = HttpOnlyPolicy.Always
            };
            //app.UseMiddleware<CreateSession>();
           
            app.UseCookiePolicy(cookiePolicyOptions);
            //app.UseMiddleware<CookieValidationMiddleware>();
            app.UseMiddleware<RateLimitMiddleware>();
            app.UseMiddleware<CreateSession>();
            app.UseHttpsRedirection();
            app.UseMvc();
            //app.UseMiddleware(typeof(CustomResponseHeaderMiddleware));
            ////////////
            //app.Use(async (context, next) =>
            //{
            //    // Access the cookie value from the request header
            //    string cookieValue = context.Request.Cookies["Cookie"];
            //    // string cookieValue = context.Request.Headers["Cookie"];
            //    //cookieValue = ".AspNetCore.Antiforgery.GF-jlzHaDrk=CfDJ8HuWU5TkWpVPnDucaINddhp6Jh6n4LjH1RBT0uK-5lbLMYQmBiGI80_i9EwyfOKX2rq0MDKEx0jaXqek0lmUyqRTachGC497sXMoeoKtf_tvaRgGYFSQkVnqrtlZSa8Pa4mQMU8Dq7zj6kXznVHxse0";

            //    // Check if the cookie value is null
            //    if (string.IsNullOrEmpty(cookieValue))
            //    {
            //        // Set the response status code to 403 Forbidden
            //        context.Response.StatusCode = StatusCodes.Status403Forbidden;
            //        await context.Response.WriteAsync("Forbidden: Cookie value is missing.");
            //        return;
            //    }

            //    // Call the next middleware in the pipeline
            //    await next.Invoke();
            //});
            ///////////////

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("../swagger/v1/swagger.json", "LMSAPIGen");
            });

            app.UseMvc(routes =>
            {
                // SwaggerGen won't find controllers that are routed via this technique.
                routes.MapRoute("default", "{controller=Home}/{action=Index}/{id?}");
            });

            app.UseWhen(
            context => !context.Request.Method.Equals("GET") && !context.Request.Method.Equals("POST"),
             appBuilder =>
             {
                 appBuilder.Run(async context =>
                 {
                     context.Response.StatusCode = 405; // Method Not Allowed
                                                        //await context.Response.("405 Method Not Allowed");
                 });
             });
        }
    }

    public class CookieValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public CookieValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                var cookieValue = context.Request.Headers["Cookie"]; 
                //cookieValue = ".AspNetCore.Antiforgery.GF-jlzHaDrk=CfDJ8HuWU5TkWpVPnDucaINddhp6Jh6n4LjH1RBT0uK-5lbLMYQmBiGI80_i9EwyfOKX2rq0MDKEx0jaXqek0lmUyqRTachGC497sXMoeoKtf_tvaRgGYFSQkVnqrtlZSa8Pa4mQMU8Dq7zj6kXznVHxse0";
                if (string.IsNullOrEmpty(cookieValue))
                {
                    context.Response.StatusCode = 403; // Forbidden
                    //await context.Response.WriteAsync(context.Request.Path+"-1");
                    return;
                }
            }
            //await context.Response.WriteAsync(context.Request.Path + "-2");

            await _next(context);
        }
    }
    public class CreateSession
    {
        private readonly RequestDelegate _next;

        public CreateSession(RequestDelegate next)
        {
            this._next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            var request = httpContext.Request;
            if (request.Method == HttpMethods.Post && request.ContentLength > 0)
            {

                request.EnableBuffering();
                var buffer = new byte[Convert.ToInt32(request.ContentLength)];
                await request.Body.ReadAsync(buffer, 0, buffer.Length);
                //get body string here...`
                var requestContent = Encoding.UTF8.GetString(buffer);

                request.Body.Position = 0;  //rewinding the stream to 0
                if (MimeTypes.IsInjection(requestContent))
                {
                    httpContext.Response.ContentType = "text/plain";
                    httpContext.Response.StatusCode = 401; //UnAuthorized
                    await httpContext.Response.WriteAsync("UnAuthorized");
                }
            }
            else
            {
                if (MimeTypes.IsInjection(request.QueryString.ToString()))
                {
                    httpContext.Response.ContentType = "text/plain";
                    httpContext.Response.StatusCode = 401; //UnAuthorized
                    await httpContext.Response.WriteAsync("UnAuthorized");
                }
            }
            await _next(httpContext);

        }
    }


    public class RateLimitMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Dictionary<string, Dictionary<string, RateLimitInfo>> _rateLimits; // Track rate limits for each client and API

        public RateLimitMiddleware(RequestDelegate next)
        {
            _next = next;
            _rateLimits = new Dictionary<string, Dictionary<string, RateLimitInfo>>();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Get the client's identifier (e.g., IP address)
            var clientId = context.Connection.RemoteIpAddress.ToString();

            // Get the requested API or route
            var apiRoute = context.Request.Path.ToString();

            // Define rate limit parameters for this API or route (e.g., 10 requests per minute)
            var limit = 20; // Max requests allowed
            var period = TimeSpan.FromMinutes(1); // Time period for rate limiting

            // Check if the client's rate limit entry exists for this API or route
            if (!_rateLimits.ContainsKey(clientId))
            {
                _rateLimits[clientId] = new Dictionary<string, RateLimitInfo>();
            }

            if (!_rateLimits[clientId].ContainsKey(apiRoute))
            {
                _rateLimits[clientId][apiRoute] = new RateLimitInfo
                {
                    Timestamp = DateTime.UtcNow,
                    Requests = 1
                };
            }
            else
            {
                var rateLimitInfo = _rateLimits[clientId][apiRoute];
                var elapsedTime = DateTime.UtcNow - rateLimitInfo.Timestamp;

                // Reset the request count if the time period has passed
                if (elapsedTime >= period)
                {
                    rateLimitInfo.Timestamp = DateTime.UtcNow;
                    rateLimitInfo.Requests = 1;
                }
                else
                {
                    // Check if the rate limit is exceeded
                    if (rateLimitInfo.Requests >= limit)
                    {
                        // Rate limit exceeded, return a 429 Too Many Requests response
                        context.Response.StatusCode = 429;
                        await context.Response.WriteAsync("Too Many Requests");
                        return;
                    }

                    // Increment the request count
                    rateLimitInfo.Requests++;
                }
            }

            // Proceed with the request
            await _next(context);
        }
    }




    public class RateLimitInfo
    {
        public DateTime Timestamp { get; set; }
        public int Requests { get; set; }
    }
    internal static class MimeTypes
    {
        public static readonly IEnumerable<string> CommonMimeTypes = new[]
        {
        "application/javascript",
        "application/json",
        "application/ld+json",
        "application/msword",
        "application/octet-stream",
        "application/ogg",
        "application/pdf",
        "application/rtf",
        "application/vnd.apple.installer+xml",
        "application/vnd.mozilla.xul+xml",
        "application/vnd.ms-excel",
        "application/vnd.ms-fontobject",
        "application/vnd.ms-powerpoint",
        "application/vnd.oasis.opendocument.presentation",
        "application/vnd.oasis.opendocument.spreadsheet",
        "application/vnd.oasis.opendocument.text",
        "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.visio",
        "application/x-csh",
        "application/x-sh",
        "application/x-shockwave-flash",
        "application/xhtml+xml",
        "application/xml",
        "audio/3gpp",
        "audio/3gpp2",
        "audio/aac",
        "audio/midi",
        "audio/x-midi",
        "audio/mpeg",
        "audio/ogg",
        "audio/opus",
        "audio/wav",
        "audio/webm",
        "font/otf",
        "font/ttf",
        "font/woff",
        "font/woff2",
        "image/bmp",
        "image/gif",
        "image/jpeg",
        "image/png",
        "image/svg+xml",
        "image/tiff",
        "image/vnd.microsoft.icon",
        "image/webp",
        "text/calendar",
        "text/css",
        "text/csv",
        "text/html",
        "text/javascript",
        "text/json",
        "text/plain",
        "text/xml",
        "video/3gpp",
        "video/3gpp2",
        "video/mp2t",
        "video/mpeg",
        "video/ogg",
        "video/webm",
        "video/x-msvideo",
    };
        public static bool IsInjection(string inputText)
        {
            bool isInj = false;
            Regex rgx = new Regex(@"^(?=.*SELECT.*FROM)(?!.*(?:CREATE|DROP|UPDATE|INSERT|ALTER|DELETE|ATTACH|DETACH)).*$", RegexOptions.IgnoreCase);



            inputText = inputText.ToUpper().Trim();
            if (rgx.IsMatch(inputText))
            {
                isInj = true;
            }
            else
            {
                isInj = false;
            }

            string regexForTypicalInj = @"/\w*((\%27)|(\'))((\%6F)|o|(\%4F))((\%72)|r|(\%52))/ix";
            Regex reT = new Regex(regexForTypicalInj);
            if (reT.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            inputText = inputText.ToLower().Trim();

            string regexForUnion = @"/((\%27)|(\'))union/ix";
            Regex reUn = new Regex(regexForUnion);
            if (reUn.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }


            string regexForSelect = @"/((\%27)|(\'))select/ix";
            Regex reS = new Regex(regexForSelect);
            if (reS.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForInsert = @"/((\%27)|(\'))insert/ix";
            Regex reI = new Regex(regexForInsert);
            if (reI.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForUpdate = @"/((\%27)|(\'))update/ix";
            Regex reU = new Regex(regexForUpdate);
            if (reU.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForDelete = @"/((\%27)|(\'))delete/ix";
            Regex reDel = new Regex(regexForDelete);
            if (reDel.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForDrop = @"/((\%27)|(\'))drop/ix";
            Regex reDr = new Regex(regexForDrop);
            if (reDr.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForAlter = @"/((\%27)|(\'))alter/ix";
            Regex reA = new Regex(regexForAlter);
            if (reA.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForCreate = @"/((\%27)|(\'))create/ix";
            Regex reC = new Regex(regexForCreate);
            if (reC.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            string regexForOR = @"/((\%27)|(\')) or1=1 /ix";
            Regex rer = new Regex(regexForOR);
            if (rer.IsMatch(inputText))
                isInj = true;
            else
            {
                isInj = false;
            }
            if (inputText.Contains("or1=1"))
                isInj = true;
            else
            {
                isInj = false;
            }
            if (inputText.Contains("or 1=1"))
                isInj = true;
            else
            {
                isInj = false;
            }
            //if (inputText.Contains("-"))
            //    isInj = true;
            //else
            //{
            //    isInj = false;
            //}
            return isInj;

        }
    }
} 

       




