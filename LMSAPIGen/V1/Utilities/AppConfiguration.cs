using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LMSAPIGen.V1.Utilities
{
    class AppConfiguration
    {
        public readonly string _BaseUrlGen = string.Empty;
        public readonly string _UrlGen = string.Empty;
        public readonly string _BaseUrlTW = string.Empty;


        public AppConfiguration()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
            _BaseUrlGen = root.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            _UrlGen = root.GetSection("ServiceUrlSettings").GetSection("Url").Value;
            _BaseUrlTW = root.GetSection("ServiceUrlSettings").GetSection("baseUrl_tw").Value;

            //_mogodbname= root.GetSection("MySettings").GetSection("MongoDBName").Value;
            //_password = root.GetSection("MySettings").GetSection("Password").Value;
            //var appSetting = root.GetSection("ApplicationSettings");
        }
        public string BaseUrlGen
        {
            get => _BaseUrlGen;
        }
        public string UrlGen
        {
            get => _UrlGen;
        }
        public string BaseUrlTW
        {
            get => _BaseUrlTW;
        }
        //public string MongoDBName
        //{
        //    get => _mogodbname;
        //}
        //public string Password
        //{
        //    get => _password;
        //}
    }
}
