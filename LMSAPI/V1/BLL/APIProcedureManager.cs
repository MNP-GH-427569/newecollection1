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
    public class APIProcedureManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();      
        public APIResponse GetAPIData(APIProcedureRequest _aPIRequest)
        {
            APIResponse apiResponse = new APIResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select procedure_name,procedure_id from TBL_API_PROC_LIST where procedure_id = " + _aPIRequest.PROCEDURE_ID + "";
                List<APIProcedureProperties> apiList = objDbConnectionHandler.GetRecords<APIProcedureProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _aPIRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _aPIRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _aPIRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("InputData", _aPIRequest.INPUT_DATA, DbType.String, ParameterDirection.Input, 4000);             
                param1.Add("UserID", _aPIRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery(Convert.ToString(apiList[0].PROCEDURE_NAME), DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                apiResponse.outputMessage = strings;
                apiResponse.status.code = APIStatus.success;
                apiResponse.status.message = "Success";
                apiResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.exception;
                apiResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("APIProcedures/ ", _aPIRequest.ToString(), ex.Message.ToString(), null);
            }
            return apiResponse;
        }
      
    }
}
