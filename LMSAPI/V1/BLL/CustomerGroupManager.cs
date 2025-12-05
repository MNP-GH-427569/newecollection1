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
    public class CustomerGroupManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CustomerGroupResponse GetCustomerGroups(FirmRequest _firmRequest, int flag)
        {
            CustomerGroupResponse customerGroupResponse = new CustomerGroupResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {
                string query = string.Empty;
                if (flag == 1)
                {
                    query = "select GROUP_ID,GROUP_DESCRIPTION from group_master where (status_id = 1 or status_id = 3) and firm_id = " + _firmRequest.FIRM_ID + " order by GROUP_DESCRIPTION";
                }
                else
                {
                    query = "select t1.GROUP_ID,t1.GROUP_CODE,t1.GROUP_DESCRIPTION,t1.APPLICANT_EXPOSURE_LIMIT,t1.MULTIPLIER,t1.GROUP_EXPOSURE_LIMIT,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from group_master t1 where t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.GROUP_DESCRIPTION";
                }

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;


                List<CustomerGroupProperties> groupList = objDbConnectionHandler.GetRecords<CustomerGroupProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (groupList.Count() > 0)
                {
                    customerGroupResponse.groupList = groupList;
                    customerGroupResponse.statusList = statusList;
                    customerGroupResponse.status.code = APIStatus.success;
                    customerGroupResponse.status.message = "Success";
                    customerGroupResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    customerGroupResponse.status.code = APIStatus.no_Data_Found;
                    customerGroupResponse.status.message = "No Data Found";
                    customerGroupResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                customerGroupResponse.status.flag = ProcessStatus.failed;
                customerGroupResponse.status.code = APIStatus.exception;
                customerGroupResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CustomerGroup", _firmRequest.ToString(), ex.Message.ToString(), null);

            }



            return customerGroupResponse;
        }        
        //public StateMasterResponse AddStates(StateMasterRequest _stateMasterRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();

        //    StateMasterResponse stateMasterResponse = new StateMasterResponse();           
        //    try
        //    {
        //        int state_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 4 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

        //        List<string> _CMD = new List<string>();
        //        _CMD.Clear();

        //        _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 4");
        //        _CMD.Add("insert into state_master(STATE_ID,STATE_CODE,STATE_NAME,COUNTRY_ID,GST_STATE_CODE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + state_id + ",'" + _stateMasterRequest.STATE_CODE + "','" + _stateMasterRequest.STATE_NAME + "'," + _stateMasterRequest.COUNTRY_ID + ",'" + _stateMasterRequest.GST_STATE_CODE + "'," + _stateMasterRequest.STATUS_ID + ",'" + _stateMasterRequest.ENTERED_BY + "',sysdate)");

        //        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        if (result > 0)
        //        {
        //            stateMasterResponse.status.code = APIStatus.success;
        //            stateMasterResponse.status.message = "Success";
        //            stateMasterResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            stateMasterResponse.status.code = APIStatus.failed;
        //            stateMasterResponse.status.message = "Insertion Failed";
        //            stateMasterResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.exception;
        //        stateMasterResponse.status.message = ex.Message;
        //    }
        //    return stateMasterResponse;
        //}
        //public StateMasterResponse UpdateStates(StateMasterRequest _stateMasterRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();

        //    StateMasterResponse stateMasterResponse = new StateMasterResponse();
        //    if (_stateMasterRequest.STATE_ID == 0)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.invalidParameterValue;
        //        stateMasterResponse.status.message = "invalid state id";
        //        return stateMasterResponse;
        //    }
        //    if (_stateMasterRequest.MODIFIED_BY == string.Empty)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.invalidParameterValue;
        //        stateMasterResponse.status.message = "Please enter Modified By";
        //        return stateMasterResponse;
        //    }
        //    try
        //    {               
        //        List<string> _CMD = new List<string>();
        //        _CMD.Clear();

        //        _CMD.Add("INSERT INTO state_master_his select * from state_master where STATE_ID = " + _stateMasterRequest.STATE_ID + "");
        //        _CMD.Add("update state_master set STATE_CODE='"+ _stateMasterRequest.STATE_CODE + "',STATE_NAME = '" + _stateMasterRequest.STATE_NAME + "',COUNTRY_ID = " + _stateMasterRequest.COUNTRY_ID + ",GST_STATE_CODE = '" + _stateMasterRequest.GST_STATE_CODE + "',STATUS_ID = " + _stateMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _stateMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where state_id = " + _stateMasterRequest.STATE_ID + "");

        //        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        if (result > 0)
        //        {
        //            stateMasterResponse.status.code = APIStatus.success;
        //            stateMasterResponse.status.message = "Success";
        //            stateMasterResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            stateMasterResponse.status.code = APIStatus.failed;
        //            stateMasterResponse.status.message = "Updation Failed";
        //            stateMasterResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.exception;
        //        stateMasterResponse.status.message = ex.Message;
        //    }
        //    return stateMasterResponse;
        //}

        //public StateMasterResponse DeleteStates(StateMasterRequest _stateMasterRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    StateMasterResponse stateMasterResponse = new StateMasterResponse();
        //    if (_stateMasterRequest.STATE_ID == 0)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.invalidParameterValue;
        //        stateMasterResponse.status.message = "invalid state id";
        //        return stateMasterResponse;
        //    }
        //    if (_stateMasterRequest.MODIFIED_BY == string.Empty)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.invalidParameterValue;
        //        stateMasterResponse.status.message = "Please enter Modified By";
        //        return stateMasterResponse;
        //    }
        //    try
        //    {
        //        List<string> _CMD = new List<string>();
        //        _CMD.Clear();
        //        _CMD.Add("INSERT INTO state_master_his select * from state_master where STATE_ID = " + _stateMasterRequest.STATE_ID + "");
        //        _CMD.Add("update state_master set STATUS_ID = " + _stateMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _stateMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where state_id = " + _stateMasterRequest.STATE_ID + "");
        //        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        if (result > 0)
        //        {
        //            stateMasterResponse.status.code = APIStatus.success;
        //            stateMasterResponse.status.message = "Success";
        //            stateMasterResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            stateMasterResponse.status.code = APIStatus.failed;
        //            stateMasterResponse.status.message = "Deletion Failed";
        //            stateMasterResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        stateMasterResponse.status.flag = ProcessStatus.failed;
        //        stateMasterResponse.status.code = APIStatus.exception;
        //        stateMasterResponse.status.message = ex.Message;
        //    }
        //    return stateMasterResponse;
        //}
    }
}
