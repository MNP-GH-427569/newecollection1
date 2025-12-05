using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Response;
using DataAccessLibrary;
using Dapper;
using Microsoft.Extensions.Configuration;
using LMSAPI.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.Models.Request;
using System.Data;
namespace LMSAPI.V1.BLL
{
    public class SMSManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public string SendSMS(SMSRequest sMSRequest)
        {
           //SMSHelper.SMS sMSHelper = new SMSHelper.SMS();

            return null;
           // return sMSHelper.SendSMS(1, sMSRequest.mobileNo, sMSRequest.Message, 1, "039747");
        }
    }
}
