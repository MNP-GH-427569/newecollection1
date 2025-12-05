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
    public class TATManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();     
        public TATResponse AddTATEntry(TATEntryRequest _tATEntryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            TATResponse tATResponse = new TATResponse();
            try
            {

                int cnt = 0;

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                string query = string.Empty;              
                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from TAT_ENTRY where APPLICATION_ID = " + _tATEntryRequest.APPLICATION_ID + " and FUNCTION_ID = " + _tATEntryRequest.FUNCTION_ID + " and firm_id = " + _tATEntryRequest.FIRM_ID + " and product_id = " + _tATEntryRequest.PRODUCT_ID + " and WORK_START_TIME is null", DbConnectionHandler.SQLMode.Query, null);
                if (count != 0)
                    _CMD.Add("update TAT_ENTRY set WORK_START_TIME = sysdate,END_TIME=sysdate,MODIFIED_BY ='" + _tATEntryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where APPLICATION_ID = " + _tATEntryRequest.APPLICATION_ID + " and FUNCTION_ID = " + _tATEntryRequest.FUNCTION_ID + " and firm_id = " + _tATEntryRequest.FIRM_ID + " and product_id = " + _tATEntryRequest.PRODUCT_ID + "");
                else
                {
                    int tatID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 80 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    _CMD.Add("insert into TAT_ENTRY(FIRM_ID,TAT_ID,APPLICATION_ID,FUNCTION_ID,PRODUCT_ID,ASSIGNED_TIME,WORK_START_TIME,END_TIME,ENTERED_BY,ENTERED_DATE)values(" + _tATEntryRequest.FIRM_ID + "," + tatID + "," + _tATEntryRequest.APPLICATION_ID + "," + _tATEntryRequest.FUNCTION_ID + "," + _tATEntryRequest.PRODUCT_ID + ",sysdate,sysdate,sysdate,'" + _tATEntryRequest.ENTERED_BY + "',sysdate)");
                    cnt = cnt + 1;
                    query = "select t1.to_function_id from user_field_link_master t1,form_event_master t2 where t1.FUNCTION_EVENT_ID=t2.FORM_EVENT_ID and t2.function_id = " + _tATEntryRequest.FUNCTION_ID + " and t1.firm_id = " + _tATEntryRequest.FIRM_ID + "  and t1.product_id = " + _tATEntryRequest.PRODUCT_ID + "";
                    List<FunctionProperties> functionList = objDbConnectionHandler.GetRecords<FunctionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (functionList.Count() > 0)
                    {
                        int totatID = tatID + 1;
                        cnt = cnt + 1;
                        _CMD.Add("insert into TAT_ENTRY(FIRM_ID,TAT_ID,APPLICATION_ID,FUNCTION_ID,PRODUCT_ID,ASSIGNED_TIME,ENTERED_BY,ENTERED_DATE)values(" + _tATEntryRequest.FIRM_ID + "," + totatID + "," + _tATEntryRequest.APPLICATION_ID + "," + _tATEntryRequest.FUNCTION_ID + "," + _tATEntryRequest.PRODUCT_ID + ",sysdate,'" + _tATEntryRequest.ENTERED_BY + "',sysdate)");
                    }
                    _CMD.Add("update key_master set value = value+" + cnt + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 80 ");

                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    tATResponse.status.code = APIStatus.success;
                    tATResponse.status.message = "Success";
                    tATResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    tATResponse.status.code = APIStatus.failed;
                    tATResponse.status.message = "Insertion Failed";
                    tATResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                tATResponse.status.flag = ProcessStatus.failed;
                tATResponse.status.code = APIStatus.exception;
                tATResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("TATEntry", _tATEntryRequest.ToString(), ex.Message, null);

            }
            return tATResponse;
        }
        public TATResponse UpdateTATEntry(TATEntryRequest _tATEntryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            TATResponse tATResponse = new TATResponse();           
            if (_tATEntryRequest.MODIFIED_BY == string.Empty)
            {
                tATResponse.status.flag = ProcessStatus.failed;
                tATResponse.status.code = APIStatus.invalidParameterValue;
                tATResponse.status.message = "Please enter Modified By";
                return tATResponse;
            }
            try
            {                
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update TAT_ENTRY set END_TIME = to_date('" + _tATEntryRequest.END_TIME + "','MM/DD/YYYY HH:MI:SS AM'),MODIFIED_BY ='" + _tATEntryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where APPLICATION_ID = " + _tATEntryRequest.APPLICATION_ID + " and FUNCTION_ID = " + _tATEntryRequest.FUNCTION_ID + " and firm_id = " + _tATEntryRequest.FIRM_ID + " and product_id = " + _tATEntryRequest.PRODUCT_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    tATResponse.status.code = APIStatus.success;
                    tATResponse.status.message = "Success";
                    tATResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    tATResponse.status.code = APIStatus.failed;
                    tATResponse.status.message = "Updation Failed";
                    tATResponse.status.flag = ProcessStatus.failed;
                }               
            }
            catch (Exception ex)
            {
                tATResponse.status.flag = ProcessStatus.failed;
                tATResponse.status.code = APIStatus.exception;
                tATResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("TATEntry/UpdateTATEntry", _tATEntryRequest.ToString(), ex.Message, null);
            }
            return tATResponse;
        }
    }
}
