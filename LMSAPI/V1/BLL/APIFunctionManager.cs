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
    public class APIFunctionManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();      
        public APIResponse GetAPIData(APIFunctionRequest _aPIRequest,int isTablewise)
        {
            APIResponse apiResponse = new APIResponse();
            objDbConnectionHandler = new DbConnectionHandler();
        
            try
            {
                if (isTablewise == 0)
                {
                    string query = "select function_name,function_id from TBL_API_FUNC_LIST where function_id = " + _aPIRequest.FUNCTION_ID + "";
                    List<APIFunctionProperties> apiList = objDbConnectionHandler.GetRecords<APIFunctionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    string qry = "select " + apiList[0].FUNCTION_NAME + "(" + _aPIRequest.FIRM_ID + "," + _aPIRequest.BRANCH_ID + "," + _aPIRequest.MODULE_ID + ",'" + _aPIRequest.INPUT_DATA + "') from dual";
                    string data = objDbConnectionHandler.GetRecord<string>("select " + apiList[0].FUNCTION_NAME + "(" + _aPIRequest.FIRM_ID + "," + _aPIRequest.BRANCH_ID + "," + _aPIRequest.MODULE_ID + ",'" + _aPIRequest.INPUT_DATA + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                    apiResponse.outputMessage = Convert.ToString(data);
                    apiResponse.status.code = APIStatus.success;
                    apiResponse.status.message = "Success";
                    apiResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    string query = "select function_name,function_id from TBL_API_FUNC_LIST where function_id = " + _aPIRequest.FUNCTION_ID + "";
                    List<APIFunctionProperties> apiList = objDbConnectionHandler.GetRecords<APIFunctionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    string qry = "select * from table(" + apiList[0].FUNCTION_NAME + "(" + _aPIRequest.FIRM_ID + "," + _aPIRequest.BRANCH_ID + "," + _aPIRequest.MODULE_ID + ",'" + _aPIRequest.INPUT_DATA + "'))";
                    List<APIFnTableProperties> apiFnTableList = objDbConnectionHandler.GetRecords<APIFnTableProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                    apiResponse.apiFnTableList = apiFnTableList;
                    apiResponse.status.code = APIStatus.success;
                    apiResponse.status.message = "Success";
                    apiResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.exception;
                apiResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("APIFunctions", _aPIRequest.ToString(), ex.Message.ToString(), null);

            }
            return apiResponse;
        }       
    }
}
