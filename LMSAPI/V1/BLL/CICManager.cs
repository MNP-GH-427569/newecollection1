using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class CICManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public CICResponse CICReport(CICRequest cicrequest)
        {
            CICResponse cicresponse = new CICResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {              
                string strings;
                DynamicParameters param1 = new DynamicParameters();

                string loandt;
                loandt = cicrequest.loandt.ToString();
                DateTime parsedDateTime;
                if (DateTime.TryParseExact(loandt, "dd/MM/yyyy",
                                    CultureInfo.InvariantCulture,
                                    DateTimeStyles.None,
                                    out parsedDateTime));
                loandt = parsedDateTime.ToString("dd/MMM/yyyy");

                param1.Add("loandt", cicrequest.loandt, DbType.String, ParameterDirection.Input);
                param1.Add("outputmsg", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("prccibiltw_test1", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("outputmsg").ToString();
                cicresponse.outputmsg = strings;
                cicresponse.status.code = APIStatus.success;
                cicresponse.status.message = "Success";
                cicresponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                cicresponse.status.flag = ProcessStatus.failed;
                cicresponse.status.code = APIStatus.exception;
                cicresponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CIC/CICReport", cicrequest.ToString(), ex.Message.ToString(), null);

            }
            return cicresponse;
        }
    }
}
