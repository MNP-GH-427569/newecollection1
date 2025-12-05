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
    public class StateMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public StateMasterResponse GetStates(int flag,int countryID)
        {
            StateMasterResponse stateMasterResponse = new StateMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            List<CountryProperties> countryList = new List<CountryProperties>();            
            try
            {              
                string query = string.Empty;
                if (flag == 1)
                { 
                    if(countryID == 0)
                        query = "select STATE_ID,STATE_NAME,GST_STATE_CODE from state_master where (status_id = 1 or status_id = 3) order by STATE_NAME";
                    else
                        query = "select STATE_ID,STATE_NAME,GST_STATE_CODE from state_master where (status_id = 1 or status_id = 3) and country_id = " + countryID + " order by STATE_NAME";
                }
                else
                {
                    if (countryID == 0)
                        query = "select t1.STATE_ID,t1.STATE_CODE,t1.STATE_NAME,t1.COUNTRY_ID,t1.GST_STATE_CODE,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.country_name  from state_master t1,country_master t2 where t1.country_id = t2.country_id order by t1.STATE_NAME";
                    else
                        query = "select t1.STATE_ID,t1.STATE_CODE,t1.STATE_NAME,t1.COUNTRY_ID,t1.GST_STATE_CODE,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.country_name  from state_master t1,country_master t2 where t1.country_id = t2.country_id and t1.country_id = " + countryID + " order by t1.STATE_NAME";
                    CountryMasterManager countryMasterManager = new CountryMasterManager();
                    countryList = countryMasterManager.GetCountries(1).countryList;
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<StateMasterProperties> stateList = objDbConnectionHandler.GetRecords<StateMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (stateList.Count() > 0 || countryList.Count() > 0)
                {
                    stateMasterResponse.stateList = stateList;
                    stateMasterResponse.countryList = countryList;
                    stateMasterResponse.statusList = statusList;
                    stateMasterResponse.status.code = APIStatus.success;
                    stateMasterResponse.status.message = "Success";
                    stateMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    stateMasterResponse.status.code = APIStatus.no_Data_Found;
                    stateMasterResponse.status.message = "No Data Found";
                    stateMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.exception;
                stateMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("States/getStates", "".ToString(), ex.Message, null);

            }
            return stateMasterResponse;
        }        
        public StateMasterResponse AddStates(StateMasterRequest _stateMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            StateMasterResponse stateMasterResponse = new StateMasterResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from state_master where upper(STATE_NAME)=upper('" + _stateMasterRequest.STATE_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int state_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 4 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 4");
                    _CMD.Add("insert into state_master(STATE_ID,STATE_CODE,STATE_NAME,COUNTRY_ID,GST_STATE_CODE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + state_id + ",upper('" + _stateMasterRequest.STATE_CODE + "'),upper('" + _stateMasterRequest.STATE_NAME + "')," + _stateMasterRequest.COUNTRY_ID + ",'" + _stateMasterRequest.GST_STATE_CODE + "'," + _stateMasterRequest.STATUS_ID + ",'" + _stateMasterRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        stateMasterResponse.status.code = APIStatus.success;
                        stateMasterResponse.status.message = "Success";
                        stateMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        stateMasterResponse.status.code = APIStatus.failed;
                        stateMasterResponse.status.message = "Insertion Failed";
                        stateMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    stateMasterResponse.status.code = APIStatus.alreadyExist;
                    stateMasterResponse.status.message = "State already exists";
                    stateMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.exception;
                stateMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("States", _stateMasterRequest.ToString(), ex.Message, null);
            }
            return stateMasterResponse;
        }
        public StateMasterResponse UpdateStates(StateMasterRequest _stateMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            StateMasterResponse stateMasterResponse = new StateMasterResponse();
            if (_stateMasterRequest.STATE_ID == 0)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.invalidParameterValue;
                stateMasterResponse.status.message = "invalid state id";
                return stateMasterResponse;
            }
            if (_stateMasterRequest.MODIFIED_BY == string.Empty)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.invalidParameterValue;
                stateMasterResponse.status.message = "Please enter Modified By";
                return stateMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from state_master where upper(STATE_NAME)=upper('" + _stateMasterRequest.STATE_NAME + "') and state_id != " + _stateMasterRequest.STATE_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO state_master_his select * from state_master where STATE_ID = " + _stateMasterRequest.STATE_ID + "");
                    _CMD.Add("update state_master set STATE_CODE=upper('"+ _stateMasterRequest.STATE_CODE + "'),STATE_NAME = upper('" + _stateMasterRequest.STATE_NAME + "'),COUNTRY_ID = " + _stateMasterRequest.COUNTRY_ID + ",GST_STATE_CODE = '" + _stateMasterRequest.GST_STATE_CODE + "',STATUS_ID = " + _stateMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _stateMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where state_id = " + _stateMasterRequest.STATE_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        stateMasterResponse.status.code = APIStatus.success;
                        stateMasterResponse.status.message = "Success";
                        stateMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        stateMasterResponse.status.code = APIStatus.failed;
                        stateMasterResponse.status.message = "Updation Failed";
                        stateMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    stateMasterResponse.status.code = APIStatus.alreadyExist;
                    stateMasterResponse.status.message = "State already exists";
                    stateMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.exception;
                stateMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("States/UpdateStates", _stateMasterRequest.ToString(), ex.Message, null);
            }
            return stateMasterResponse;
        }

        public StateMasterResponse DeleteStates(StateMasterRequest _stateMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            StateMasterResponse stateMasterResponse = new StateMasterResponse();
            if (_stateMasterRequest.STATE_ID == 0)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.invalidParameterValue;
                stateMasterResponse.status.message = "invalid state id";
                return stateMasterResponse;
            }
            if (_stateMasterRequest.MODIFIED_BY == string.Empty)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.invalidParameterValue;
                stateMasterResponse.status.message = "Please enter Modified By";
                return stateMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO state_master_his select * from state_master where STATE_ID = " + _stateMasterRequest.STATE_ID + "");
                _CMD.Add("update state_master set STATUS_ID = " + _stateMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _stateMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where state_id = " + _stateMasterRequest.STATE_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    stateMasterResponse.status.code = APIStatus.success;
                    stateMasterResponse.status.message = "Success";
                    stateMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    stateMasterResponse.status.code = APIStatus.failed;
                    stateMasterResponse.status.message = "Deletion Failed";
                    stateMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                stateMasterResponse.status.flag = ProcessStatus.failed;
                stateMasterResponse.status.code = APIStatus.exception;
                stateMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("States/DeleteStates", _stateMasterRequest.ToString(), ex.Message, null);
            }
            return stateMasterResponse;
        }
    }
}
