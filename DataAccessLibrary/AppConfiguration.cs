using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DataAccessLibrary
{
    public class AppConfiguration
    {
        public readonly string _connectionString = string.Empty;
        public readonly string _mailAddress = string.Empty;
        public readonly string _smtpServer = string.Empty;
        public readonly string _mailusername = string.Empty;
        public readonly string _mailpwd = string.Empty;
        public readonly string _collectionurl = string.Empty;
        public readonly string _mogodbname = string.Empty;
        public readonly string _DocConnectionString = string.Empty;
        public readonly string _password = string.Empty;
        public readonly string _mogodbserver = string.Empty;
        public AppConfiguration()
        {
            PasswordSecurity passwordSecurity = new PasswordSecurity();
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
           _connectionString = root.GetSection("MySettings").GetSection("Connection").Value + passwordSecurity.Decrypt(root.GetSection("MySettings").GetSection("Password").Value);
            _mailAddress = root.GetSection("MySettings").GetSection("MailAddress").Value;
            _smtpServer = root.GetSection("MySettings").GetSection("SmtpServer").Value;
            _mailusername = root.GetSection("MySettings").GetSection("Mailusername").Value;
            _mailpwd = root.GetSection("MySettings").GetSection("Mailpwd").Value;
            _collectionurl = root.GetSection("ConnectionString").GetSection("CollectionUrl").Value;
            _mogodbname = root.GetSection("MySettings").GetSection("MongoDBName").Value;
            _DocConnectionString = root.GetSection("MySettings").GetSection("Docdbconnection").Value;
              _password = root.GetSection("MySettings").GetSection("Password").Value;
            //var appSetting = root.GetSection("ApplicationSettings");
            _mogodbserver = root.GetSection("MySettings").GetSection("MongoServer").Value;
        }
        public string MongoDBSERVER
        {
            get => _mogodbserver;
        }
        public string ConnectionString
        {
            get => _connectionString;
        }
        public string MailAddress
        {
            get => _mailAddress;
        }
        public string SmtpServer
        {
            get => _smtpServer;
        }
        public string Mailusername
        {
            get => _mailusername;
        }
        public string Mailpwd
        {
            get => _mailpwd;
        }
        public string collectionurl
        {
            get => _collectionurl;
        }
        public string MongoDBName
        {
            get => _mogodbname;
        }
        public string DocConnectionString
        {
            get => _DocConnectionString;
        }
    }
}
