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
    public class HR_RegistrationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();           
        public HR_RegistrationResponse AddOccupationData(HR_RegistrationRequest _hR_RegistrationRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            HR_RegistrationResponse hr_RegistrationResponse = new HR_RegistrationResponse();           
            try
            {
              
                List<string> _CMD = new List<string>();
                _CMD.Clear();



                _CMD.Add("insert into hr_registrationtbl(FIRM_ID,EMP_CODE,IMEI_NO,STATUS_ID)values(" + _hR_RegistrationRequest.FIRM_ID + "," + _hR_RegistrationRequest.EMP_CODE + "," + _hR_RegistrationRequest.IMEI_NO + "," + _hR_RegistrationRequest.STATUS_ID + ")");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    hr_RegistrationResponse.status.code = APIStatus.success;
                    hr_RegistrationResponse.status.message = "Success";
                    hr_RegistrationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    hr_RegistrationResponse.status.code = APIStatus.failed;
                    hr_RegistrationResponse.status.message = "Insertion Failed";
                    hr_RegistrationResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                hr_RegistrationResponse.status.flag = ProcessStatus.failed;
                hr_RegistrationResponse.status.code = APIStatus.exception;
                hr_RegistrationResponse.status.message = "Internal Server Error";
            }
            return hr_RegistrationResponse;
        }      
    }
}
