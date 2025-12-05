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
    public class OccupationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public OccupationMasterResponse GetOccupationData(FirmRequest _firmRequest,int flag)
        {
            OccupationMasterResponse occupationMasterResponse = new OccupationMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();           
            try
            {              
                string query = string.Empty;   
                if (flag == 1)
                    query = "select t1.OCCUPATION_ID,t1.OCCUPATION from occupation_master t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.OCCUPATION ";
                else
                    query = "select t1.OCCUPATION_ID,t1.PROFILE_TYPE,t1.IS_CAUTION_PROFILE,t1.MIN_AGE,t1.EXP_YEARS,t1.MAX_AGE,t1.OCCUPATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE  from occupation_master t1 where  t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.OCCUPATION";

                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
              
                List<OccupationMasterProperties> occupationList = objDbConnectionHandler.GetRecords<OccupationMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (occupationList.Count() > 0 || statusList.Count() > 0)
                {
                    occupationMasterResponse.occupationList = occupationList;                                  
                    occupationMasterResponse.statusList = statusList;                    
                    occupationMasterResponse.status.code = APIStatus.success;
                    occupationMasterResponse.status.message = "Success";
                    occupationMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    occupationMasterResponse.status.code = APIStatus.no_Data_Found;
                    occupationMasterResponse.status.message = "No Data Found";
                    occupationMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.exception;
                occupationMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Occupation", _firmRequest.ToString(), ex.Message, null);

            }
            return occupationMasterResponse;
        }        
        public OccupationMasterResponse AddOccupationData(OccupationMasterRequest _occupationMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            OccupationMasterResponse occupationMasterResponse = new OccupationMasterResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from occupation_master where firm_id = " + _occupationMasterRequest.FIRM_ID + " and upper(OCCUPATION)=upper('" + _occupationMasterRequest.OCCUPATION + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int occupation_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 34 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 34");
                    _CMD.Add("insert into occupation_master(FIRM_ID,OCCUPATION_ID,OCCUPATION,PROFILE_TYPE,IS_CAUTION_PROFILE,MIN_AGE,MAX_AGE,EXP_YEARS,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _occupationMasterRequest.FIRM_ID + "," + occupation_id + ",upper('" + _occupationMasterRequest.OCCUPATION + "')," + _occupationMasterRequest.PROFILE_TYPE + "," + _occupationMasterRequest.IS_CAUTION_PROFILE + "," + _occupationMasterRequest.MIN_AGE + "," + _occupationMasterRequest.MAX_AGE + "," + _occupationMasterRequest.EXP_YEARS + "," + _occupationMasterRequest.STATUS_ID + ",'" + _occupationMasterRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        occupationMasterResponse.status.code = APIStatus.success;
                        occupationMasterResponse.status.message = "Success";
                        occupationMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        occupationMasterResponse.status.code = APIStatus.failed;
                        occupationMasterResponse.status.message = "Insertion Failed";
                        occupationMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    occupationMasterResponse.status.code = APIStatus.alreadyExist;
                    occupationMasterResponse.status.message = "Occupation already exists";
                    occupationMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.exception;
                occupationMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Occupation", _occupationMasterRequest.ToString(), ex.Message, null);
            }
            return occupationMasterResponse;
        }
        public OccupationMasterResponse UpdateOccupationData(OccupationMasterRequest _occupationMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            OccupationMasterResponse occupationMasterResponse = new OccupationMasterResponse();
            if (_occupationMasterRequest.OCCUPATION_ID == 0)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.invalidParameterValue;
                occupationMasterResponse.status.message = "invalid occupation id";
                return occupationMasterResponse;
            }
            if (_occupationMasterRequest.MODIFIED_BY == string.Empty)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.invalidParameterValue;
                occupationMasterResponse.status.message = "Please enter Modified By";
                return occupationMasterResponse;
            }
            try
            {               
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from occupation_master where firm_id = " + _occupationMasterRequest.FIRM_ID + " and upper(OCCUPATION)=upper('" + _occupationMasterRequest.OCCUPATION + "') and OCCUPATION_ID != " + _occupationMasterRequest.OCCUPATION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    _CMD.Add("INSERT INTO occupation_master_his select * from occupation_master where occupation_id = " + _occupationMasterRequest.OCCUPATION_ID + " and firm_id = " + _occupationMasterRequest.FIRM_ID + "");
                    _CMD.Add("update occupation_master set OCCUPATION = upper('" + _occupationMasterRequest.OCCUPATION + "'),PROFILE_TYPE='" + _occupationMasterRequest.PROFILE_TYPE + "',IS_CAUTION_PROFILE = " + _occupationMasterRequest.IS_CAUTION_PROFILE + ",MIN_AGE = " + _occupationMasterRequest.MIN_AGE + ",EXP_YEARS = " + _occupationMasterRequest.EXP_YEARS + ",MAX_AGE = " + _occupationMasterRequest.MAX_AGE + ",STATUS_ID = " + _occupationMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _occupationMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where OCCUPATION_ID = " + _occupationMasterRequest.OCCUPATION_ID + " and firm_id = " + _occupationMasterRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        occupationMasterResponse.status.code = APIStatus.success;
                        occupationMasterResponse.status.message = "Success";
                        occupationMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        occupationMasterResponse.status.code = APIStatus.failed;
                        occupationMasterResponse.status.message = "Updation Failed";
                        occupationMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    occupationMasterResponse.status.code = APIStatus.alreadyExist;
                    occupationMasterResponse.status.message = "Occupation already exists";
                    occupationMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.exception;
                occupationMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Occupation/UpdateOccupation", _occupationMasterRequest.ToString(), ex.Message, null);
            }
            return occupationMasterResponse;
        }

        public OccupationMasterResponse DeleteOccupationData(OccupationMasterRequest _occupationMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            OccupationMasterResponse occupationMasterResponse = new OccupationMasterResponse();
            if (_occupationMasterRequest.OCCUPATION_ID == 0)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.invalidParameterValue;
                occupationMasterResponse.status.message = "invalid occupation id";
                return occupationMasterResponse;
            }
            if (_occupationMasterRequest.MODIFIED_BY == string.Empty)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.invalidParameterValue;
                occupationMasterResponse.status.message = "Please enter Modified By";
                return occupationMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO occupation_master_his select * from occupation_master where occupation_id = " + _occupationMasterRequest.OCCUPATION_ID + " and firm_id = " + _occupationMasterRequest.FIRM_ID + "");
                _CMD.Add("update occupation_master set STATUS_ID = " + _occupationMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _occupationMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where Occupation_id = " + _occupationMasterRequest.OCCUPATION_ID + " and firm_id = " + _occupationMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    occupationMasterResponse.status.code = APIStatus.success;
                    occupationMasterResponse.status.message = "Success";
                    occupationMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    occupationMasterResponse.status.code = APIStatus.failed;
                    occupationMasterResponse.status.message = "Deletion Failed";
                    occupationMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.exception;
                occupationMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Occupation/DeleteOccupation", _occupationMasterRequest.ToString(), ex.Message, null);
            }
            return occupationMasterResponse;
        }
    }
}
