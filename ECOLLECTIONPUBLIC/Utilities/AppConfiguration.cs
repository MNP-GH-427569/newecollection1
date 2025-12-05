using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ECOLLECTIONPUBLIC.Utilities
{
    class AppConfiguration
    {
        public readonly string _BaseUrlGen = string.Empty;
        public readonly string _EcollectionUrlGen = string.Empty;

        public AppConfiguration()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
            _BaseUrlGen = root.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            _EcollectionUrlGen = root.GetSection("ServiceUrlSettings").GetSection("ecollectionbaseUrl").Value;

            //_mogodbname= root.GetSection("MySettings").GetSection("MongoDBName").Value;
            //_password = root.GetSection("MySettings").GetSection("Password").Value;
            //var appSetting = root.GetSection("ApplicationSettings");
        }
        public string BaseUrlGen
        {
            get => _BaseUrlGen;
        }


        public string EcollectionUrlGen
        {
            get => _EcollectionUrlGen;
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
