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
namespace LMSAPI.V1.BLL
{
    public class HolidayMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public HolidayMasterResponse GetHoliday(FirmRequest _firmRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            HolidayMasterResponse holidayMasterResponse = new HolidayMasterResponse();

            StateMasterManager stateMasterManager = new StateMasterManager();            
            GeneralManager generalManager = new GeneralManager();
            
                     
            try
            {
                string query = "select t1.FIRM_ID,t1.HOLIDAY_ID,t1.STATE_ID,t1.HOLIDAY_TYPE_ID,t1.HOLIDAY_DESCRIPTION,t1.HOLIDAY_DATE,t1.WEEKLY_OFF_DAY,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.COMMON_DATA_NAME as HOLIDAY_TYPE,t3.STATE_NAME from holiday_master t1,common_master t2,state_master t3 where t1.holiday_type_id = t2.COMMON_DATA_ID and t1.state_id = t3.state_id and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.HOLIDAY_DESCRIPTION,t1.HOLIDAY_DATE";
                List<HolidayMasterProperties> holidayList = objDbConnectionHandler.GetRecords<HolidayMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
               
                List<StateMasterProperties> stateList = stateMasterManager.GetStates(1,0).stateList;
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 1;
                commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                List<CommonMasterProperties> holidayTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                

                if (stateList.Count() > 0)
                {
                    holidayMasterResponse.holidayList = holidayList;
                    holidayMasterResponse.stateList = stateList;
                    holidayMasterResponse.statusList = statusList;
                    holidayMasterResponse.holidayTypeList = holidayTypeList;                    
                    holidayMasterResponse.status.code = APIStatus.success;
                    holidayMasterResponse.status.message = "Success";
                    holidayMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    holidayMasterResponse.status.code = APIStatus.no_Data_Found;
                    holidayMasterResponse.status.message = "No Data Found";
                    holidayMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                holidayMasterResponse.status.flag = ProcessStatus.failed;
                holidayMasterResponse.status.code = APIStatus.exception;
                holidayMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Holiday/getHolidays", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return holidayMasterResponse;
        }      
        public BranchMasterResponse GetBranches(FirmRequest firmRequest,int stateID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            BranchMasterResponse branchMasterResponse = new BranchMasterResponse();

            BranchMasterManager branchMasterManager = new BranchMasterManager();
            if (stateID == 0)
            {
                branchMasterResponse.status.flag = ProcessStatus.failed;
                branchMasterResponse.status.code = APIStatus.invalidParameterValue;
                branchMasterResponse.status.message = "invalid state id";
                return branchMasterResponse;
            }
            try
            {           
                List<BranchMasterProperties> branchList = branchMasterManager.GetBranches(firmRequest,1,stateID).branchList;               

                if (branchList.Count() > 0)
                {
                    branchMasterResponse.branchList = branchList;
                    branchMasterResponse.status.code = APIStatus.success;
                    branchMasterResponse.status.message = "Success";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    branchMasterResponse.status.code = APIStatus.no_Data_Found;
                    branchMasterResponse.status.message = "No Data Found";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                branchMasterResponse.status.flag = ProcessStatus.failed;
                branchMasterResponse.status.code = APIStatus.exception;
                branchMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Holiday/getbranches", firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return branchMasterResponse;
        }
        public HolidayMasterResponse AddHolidays(HolidayMasterRequest _holidayRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            HolidayMasterResponse holidayMasterResponse = new HolidayMasterResponse();
            if (Convert.ToInt32(_holidayRequest.HOLIDAY_TYPE_ID) == 1 || Convert.ToInt32(_holidayRequest.HOLIDAY_TYPE_ID) == 2)
            {
                if (_holidayRequest.HOLIDAY_DATE.DayOfYear == 1)
                {
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                    holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                    holidayMasterResponse.status.message = "invalid date";
                    return holidayMasterResponse;
                }
            }
            else if (Convert.ToInt32(_holidayRequest.HOLIDAY_TYPE_ID) == 3)
            {
                if (_holidayRequest.WEEKLY_OFF_DAY == 0)
                {
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                    holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                    holidayMasterResponse.status.message = "invalid weekly off day";
                    return holidayMasterResponse;
                }
            }
            try
            {
                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from holiday_master where firm_id = " + _holidayRequest.FIRM_ID + " and holiday_type_id = " + _holidayRequest.HOLIDAY_TYPE_ID + " and upper(HOLIDAY_DESCRIPTION)=upper('" + _holidayRequest.HOLIDAY_DESCRIPTION + "')", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    int holiday_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 1");
                    _CMD.Add("insert into Holiday_Master(FIRM_ID,HOLIDAY_ID,STATE_ID,BRANCH_ID,HOLIDAY_TYPE_ID,HOLIDAY_DESCRIPTION,HOLIDAY_DATE,WEEKLY_OFF_DAY,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _holidayRequest.FIRM_ID + "," + holiday_id + "," + _holidayRequest.STATE_ID + "," + _holidayRequest.BRANCH_ID + "," + _holidayRequest.HOLIDAY_TYPE_ID + ",upper('" + _holidayRequest.HOLIDAY_DESCRIPTION + "'),to_date('" + _holidayRequest.HOLIDAY_DATE + "','MM/DD/YYYY HH:MI:SS AM')," + _holidayRequest.WEEKLY_OFF_DAY + "," + _holidayRequest.STATUS_ID + ",'" + _holidayRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        holidayMasterResponse.status.code = APIStatus.success;
                        holidayMasterResponse.status.message = "Success";
                        holidayMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        holidayMasterResponse.status.code = APIStatus.failed;
                        holidayMasterResponse.status.message = "Insertion Failed";
                        holidayMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    holidayMasterResponse.status.code = APIStatus.alreadyExist;
                    holidayMasterResponse.status.message = "Holiday already exists";
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                holidayMasterResponse.status.flag = ProcessStatus.failed;
                holidayMasterResponse.status.code = APIStatus.exception;
                holidayMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Holiday", _holidayRequest.ToString(), ex.Message.ToString(), null);

            }
            return holidayMasterResponse;
        }
        public HolidayMasterResponse UpdateHolidays(HolidayMasterRequest _holidayRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            HolidayMasterResponse holidayMasterResponse = new HolidayMasterResponse();
            if (_holidayRequest.HOLIDAY_ID == 0)
            {
                holidayMasterResponse.status.flag = ProcessStatus.failed;
                holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                holidayMasterResponse.status.message = "invalid holiday id";
                return holidayMasterResponse;
            }
            if (Convert.ToInt32(_holidayRequest.HOLIDAY_TYPE_ID) == 1 || Convert.ToInt32(_holidayRequest.HOLIDAY_TYPE_ID) == 2)
            {
                if (_holidayRequest.HOLIDAY_DATE.DayOfYear == 1)
                {
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                    holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                    holidayMasterResponse.status.message = "invalid date";
                    return holidayMasterResponse;
                }
            }
            else if (Convert.ToInt32(_holidayRequest.HOLIDAY_TYPE_ID) == 3)
            {
                if (_holidayRequest.WEEKLY_OFF_DAY == 0)
                {
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                    holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                    holidayMasterResponse.status.message = "invalid weekly off day";
                    return holidayMasterResponse;
                }
            }
            if (_holidayRequest.MODIFIED_BY == string.Empty)
            {
                holidayMasterResponse.status.flag = ProcessStatus.failed;
                holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                holidayMasterResponse.status.message = "Please enter Modified By";
                return holidayMasterResponse;
            }
            try
            {
                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from holiday_master where firm_id = " + _holidayRequest.FIRM_ID + " and holiday_type_id = " + _holidayRequest.HOLIDAY_TYPE_ID + " and upper(HOLIDAY_DESCRIPTION)=upper('" + _holidayRequest.HOLIDAY_DESCRIPTION + "') and HOLIDAY_ID != " + _holidayRequest.HOLIDAY_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    _CMD.Add("INSERT INTO Holiday_Master_His select * from holiday_master where holiday_id = " + _holidayRequest.HOLIDAY_ID + " and firm_id = " + _holidayRequest.FIRM_ID + "");
                    _CMD.Add("update Holiday_Master set STATE_ID = " + _holidayRequest.STATE_ID + ",BRANCH_ID = " + _holidayRequest.BRANCH_ID + ",HOLIDAY_TYPE_ID = " + _holidayRequest.HOLIDAY_TYPE_ID + ",HOLIDAY_DESCRIPTION = upper('" + _holidayRequest.HOLIDAY_DESCRIPTION + "'),HOLIDAY_DATE = to_date('" + _holidayRequest.HOLIDAY_DATE + "','MM/DD/YYYY HH:MI:SS AM'),WEEKLY_OFF_DAY = " + _holidayRequest.WEEKLY_OFF_DAY + ",STATUS_ID = " + _holidayRequest.STATUS_ID + ",MODIFIED_BY ='" + _holidayRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where HOLIDAY_ID = " + _holidayRequest.HOLIDAY_ID + " and firm_id = " + _holidayRequest.FIRM_ID + "");
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        holidayMasterResponse.status.code = APIStatus.success;
                        holidayMasterResponse.status.message = "Success";
                        holidayMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        holidayMasterResponse.status.code = APIStatus.failed;
                        holidayMasterResponse.status.message = "Updation Failed";
                        holidayMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    holidayMasterResponse.status.code = APIStatus.alreadyExist;
                    holidayMasterResponse.status.message = "Holiday already exists";
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                holidayMasterResponse.status.flag = ProcessStatus.failed;
                holidayMasterResponse.status.code = APIStatus.exception;
                holidayMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Holiday/UpdateHoliday", _holidayRequest.ToString(), ex.Message.ToString(), null);

            }
            return holidayMasterResponse;
        }
        public HolidayMasterResponse DeleteHolidays(HolidayMasterRequest _holidayRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            HolidayMasterResponse holidayMasterResponse = new HolidayMasterResponse();

            try
            {
                if (_holidayRequest.HOLIDAY_ID == 0)
                {
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                    holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                    holidayMasterResponse.status.message = "invalid holiday id";
                    return holidayMasterResponse;
                }
                if (_holidayRequest.MODIFIED_BY == string.Empty)
                {
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                    holidayMasterResponse.status.code = APIStatus.invalidParameterValue;
                    holidayMasterResponse.status.message = "Please enter Modified By";
                    return holidayMasterResponse;
                }
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO Holiday_Master_His select * from holiday_master where holiday_id = " + _holidayRequest.HOLIDAY_ID + " and firm_id  = " + _holidayRequest.FIRM_ID + "");
                _CMD.Add("update Holiday_Master set STATUS_ID = " + _holidayRequest.STATUS_ID + ",MODIFIED_BY = '" + _holidayRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where HOLIDAY_ID = " + _holidayRequest.HOLIDAY_ID + " and firm_id  = " + _holidayRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    holidayMasterResponse.status.code = APIStatus.success;
                    holidayMasterResponse.status.message = "Success";
                    holidayMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    holidayMasterResponse.status.code = APIStatus.failed;
                    holidayMasterResponse.status.message = "Deletion Failed";
                    holidayMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                holidayMasterResponse.status.flag = ProcessStatus.failed;
                holidayMasterResponse.status.code = APIStatus.exception;
                holidayMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Holiday/DeleteHoliday", _holidayRequest.ToString(), ex.Message.ToString(), null);

            }
            return holidayMasterResponse;
        }
    }
}

