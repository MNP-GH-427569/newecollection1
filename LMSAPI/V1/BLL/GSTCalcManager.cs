using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class GSTCalcManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public GSTCalcResponse GSTCalculation(GSTCalcRequest request)
        {
            GSTCalcResponse response = new GSTCalcResponse();

            try
            {

                string taxAmount = objDbConnectionHandler.GetRecord<string>("select fn_getTaxGst(" + request.chargeID + ",'" + request.loanID + "', " + request.type + "," + request.Amount + ")  from dual", DbConnectionHandler.SQLMode.Query, null);
                string[] data = taxAmount.Split('^');
                if (data.Count() > 0)
                {
                    response.TaxableAmount = Convert.ToDecimal(data[0]);
                    response.GSTAmount = Convert.ToDecimal(data[1]);
                    response.CessAmount = Convert.ToDecimal(data[2]);
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("GSTCalculation", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
    }
}
