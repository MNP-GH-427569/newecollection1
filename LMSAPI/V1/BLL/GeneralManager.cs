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
    public class GeneralManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CommonMasterReponse GetCommonMasterData(CommonMasterRequest _commonMasterRequest)
        {

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            if (_commonMasterRequest.PRODUCT_ID == 0)
            {
                _commonMasterRequest.PRODUCT_ID = 43;
            }
            if ((_commonMasterRequest.COMMON_DATA_TYPE_ID != 6 && _commonMasterRequest.COMMON_DATA_TYPE_ID != 66 && _commonMasterRequest.COMMON_DATA_TYPE_ID != 67) && _commonMasterRequest.FIRM_ID == 0)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.invalidParameterValue;
                commonMasterReponse.status.message = "invalid firm id";
                return commonMasterReponse;
            }
            if ((_commonMasterRequest.COMMON_DATA_TYPE_ID == 6 || _commonMasterRequest.COMMON_DATA_TYPE_ID == 66 || _commonMasterRequest.COMMON_DATA_TYPE_ID == 67) && _commonMasterRequest.FIRM_ID != 0)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.invalidParameterValue;
                commonMasterReponse.status.message = "invalid firm id";
                return commonMasterReponse;
            }
            try
            {
                string query = string.Empty;
                if (_commonMasterRequest.COMMON_DATA_TYPE_ID == 6)
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from common_master where status_id = 1  and common_dataType_id = " + _commonMasterRequest.COMMON_DATA_TYPE_ID + " and firm_id = " + _commonMasterRequest.FIRM_ID + "  order by DESCRIPTION";
                else if (_commonMasterRequest.COMMON_DATA_TYPE_ID == 162)
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from common_master where (status_id = 1 or status_id = 3) and common_dataType_id = " + _commonMasterRequest.COMMON_DATA_TYPE_ID + " and firm_id = " + _commonMasterRequest.FIRM_ID + "  order by to_number(DESCRIPTION)";

                else
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from common_master where (status_id = 1 or status_id = 3) and common_dataType_id = " + _commonMasterRequest.COMMON_DATA_TYPE_ID + " and firm_id = " + _commonMasterRequest.FIRM_ID + "  order by DESCRIPTION";
                List<CommonMasterProperties> commonDataList = objDbConnectionHandler.GetRecords<CommonMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (commonDataList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = commonDataList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = "Internal Server Error";
            }
            return commonMasterReponse;
        }
        public CommonMasterReponse GetDataFromCommonMaster(CommonMasterRequest _commonMasterRequest)
        {

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            if (_commonMasterRequest.PRODUCT_ID == 0)
            {
                _commonMasterRequest.PRODUCT_ID = 43;
            }
            if ((_commonMasterRequest.COMMON_DATA_TYPE_ID != 6 && _commonMasterRequest.COMMON_DATA_TYPE_ID != 66 && _commonMasterRequest.COMMON_DATA_TYPE_ID != 67) && _commonMasterRequest.FIRM_ID == 0)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.invalidParameterValue;
                commonMasterReponse.status.message = "invalid firm id";
                return commonMasterReponse;
            }
            if ((_commonMasterRequest.COMMON_DATA_TYPE_ID == 6 || _commonMasterRequest.COMMON_DATA_TYPE_ID == 66 || _commonMasterRequest.COMMON_DATA_TYPE_ID == 67) && _commonMasterRequest.FIRM_ID != 0)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.invalidParameterValue;
                commonMasterReponse.status.message = "invalid firm id";
                return commonMasterReponse;
            }
            try
            {
                string query = string.Empty;
                if (_commonMasterRequest.COMMON_DATA_TYPE_ID == 6)
                    query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=5", DbConnectionHandler.SQLMode.Query, null);
                else if (_commonMasterRequest.COMMON_DATA_TYPE_ID == 162)
                    query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=6", DbConnectionHandler.SQLMode.Query, null);

                else
                    query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=7", DbConnectionHandler.SQLMode.Query, null);
                query = query.Replace(":l1", _commonMasterRequest.COMMON_DATA_TYPE_ID.ToString()).Replace(":l2", _commonMasterRequest.FIRM_ID.ToString());

                List<CommonMasterProperties> commonDataList = objDbConnectionHandler.GetRecords<CommonMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (commonDataList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = commonDataList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = "Internal Server Error";
            }
            return commonMasterReponse;
        }
        public FunctionResponse GetFormData(GeneralRequest _generalRequest)
        {
            FunctionResponse functionResponse = new FunctionResponse();
            try
            {
                string query = string.Empty;
                string qry = "select t1.function_id,t1.function_name,t1.stage from function_master t1 where has_sub_menu = 0 and (t1.status_id = 1 or t1.status_id = 3) and FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by function_name";
                List<FunctionProperties> functionList = objDbConnectionHandler.GetRecords<FunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (functionList.Count() > 0)
                {
                    functionResponse.functionList = functionList;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
            }
            return functionResponse;
        }
        public FieldResponse GetFieldData(FirmRequest _firmRequest, int form_id)
        {
            FieldResponse fieldResponse = new FieldResponse();
            if (form_id == 0)
            {
                fieldResponse.status.flag = ProcessStatus.failed;
                fieldResponse.status.code = APIStatus.invalidParameterValue;
                fieldResponse.status.message = "invalid form id";
                return fieldResponse;
            }
            try
            {

                string query = string.Empty;
                query = "select field_id,field_name from FORM_FIELD_MASTER where (status_id = 1 or status_id = 3) and firm_id = " + _firmRequest.FIRM_ID + " and form_id = " + form_id + " order by field_name";
                List<FieldProperties> fieldList = objDbConnectionHandler.GetRecords<FieldProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (fieldList.Count() > 0)
                {
                    fieldResponse.fieldList = fieldList;
                    fieldResponse.status.code = APIStatus.success;
                    fieldResponse.status.message = "Success";
                    fieldResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    fieldResponse.status.code = APIStatus.no_Data_Found;
                    fieldResponse.status.message = "No Data Found";
                    fieldResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                fieldResponse.status.flag = ProcessStatus.failed;
                fieldResponse.status.code = APIStatus.exception;
                fieldResponse.status.message = "Internal Server Error";
            }
            return fieldResponse;
        }
        public FunctionEventAccessResponse GetFunctionEventAccessData(FirmRequest _firmRequest, int eventID, string empCode)
        {
            FunctionEventAccessResponse functionEventAccessResponse = new FunctionEventAccessResponse();
            if (eventID == 0)
            {
                functionEventAccessResponse.status.flag = ProcessStatus.failed;
                functionEventAccessResponse.status.code = APIStatus.invalidParameterValue;
                functionEventAccessResponse.status.message = "invalid event id";
                return functionEventAccessResponse;
            }
            if (empCode == string.Empty)
            {
                functionEventAccessResponse.status.flag = ProcessStatus.failed;
                functionEventAccessResponse.status.code = APIStatus.invalidParameterValue;
                functionEventAccessResponse.status.message = "invalid user id";
                return functionEventAccessResponse;
            }
            try
            {

                string query = string.Empty;
                int accessStatus = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from user_field_link_master t1,user_field_link_details t2 where t1.user_field_link_id = t2.user_field_link_id and t1.function_event_id = " + eventID + " and (t2.emp_code = '" + empCode + "' or t2.role_id in (select role_id from user_role_details t3,user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + empCode + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (accessStatus > 0)
                {
                    functionEventAccessResponse.AccessStatus = 1;
                    functionEventAccessResponse.status.code = APIStatus.success;
                    functionEventAccessResponse.status.message = "Success";
                    functionEventAccessResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionEventAccessResponse.AccessStatus = 0;
                    functionEventAccessResponse.status.code = APIStatus.no_Data_Found;
                    functionEventAccessResponse.status.message = "No Data Found";
                    functionEventAccessResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionEventAccessResponse.status.flag = ProcessStatus.failed;
                functionEventAccessResponse.status.code = APIStatus.exception;
                functionEventAccessResponse.status.message = "Internal Server Error";
            }
            return functionEventAccessResponse;
        }
        
    }
}
