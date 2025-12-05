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
    public class DistrictMasterManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DistrictMasterResponse GetDistrictDetails(int flag,int stateID)
        {
            DistrictMasterResponse districtMasterResponse = new DistrictMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            if (flag == 1)
            { 
                if (stateID == 0)
                {
                    districtMasterResponse.status.flag = ProcessStatus.failed;
                    districtMasterResponse.status.code = APIStatus.invalidParameterValue;
                    districtMasterResponse.status.message = "Please enter state";
                    return districtMasterResponse;
                }
            }
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();           
            List<CountryProperties> countryList = new List<CountryProperties>();
            try
            {
                if (flag == 1)
                    query = "select DISTRICT_ID,DISTRICT_NAME from district_master where (status_id = 1 or status_id = 3) and state_id = " + stateID + " order by DISTRICT_NAME";
                else
                { 
                    query = "select t1.DISTRICT_ID,t1.DISTRICT_NAME,t1.STATE_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.state_name  from district_master t1,state_master t2 where t1.state_id = t2.state_id order by t1.DISTRICT_NAME";
                    CountryMasterManager countryMasterManager = new CountryMasterManager();
                    countryList = countryMasterManager.GetCountries(1).countryList;                   
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<DistrictMasterProperties> districtList = objDbConnectionHandler.GetRecords<DistrictMasterProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (districtList.Count() > 0 || statusList.Count() > 0)
                {
                    districtMasterResponse.statusList = statusList;
                    districtMasterResponse.countryList = countryList;
                    districtMasterResponse.districtList = districtList;
                    districtMasterResponse.status.code = APIStatus.success;
                    districtMasterResponse.status.message = "Success";
                    districtMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    districtMasterResponse.status.code = APIStatus.no_Data_Found;
                    districtMasterResponse.status.message = "No Data Found";
                    districtMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.exception;
                districtMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("District", "", ex.Message.ToString(), null);

            }
            return districtMasterResponse;
        }
        public DistrictMasterResponse AddDistricts(DistrictMasterRequest _districtMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DistrictMasterResponse districtMasterResponse = new DistrictMasterResponse();
            try
            {
                int district_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 18 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 18");
                _CMD.Add("insert into district_master(DISTRICT_ID,DISTRICT_NAME,STATE_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + district_id + ",upper('" + _districtMasterRequest.DISTRICT_NAME + "')," + _districtMasterRequest.STATE_ID + "," + _districtMasterRequest.STATUS_ID + ",'" + _districtMasterRequest.ENTERED_BY + "',sysdate)");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    districtMasterResponse.status.code = APIStatus.success;
                    districtMasterResponse.status.message = "Success";
                    districtMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    districtMasterResponse.status.code = APIStatus.failed;
                    districtMasterResponse.status.message = "Insertion Failed";
                    districtMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.exception;
                districtMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("District", _districtMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return districtMasterResponse;
        }
        public DistrictMasterResponse UpdateDistricts(DistrictMasterRequest _districtMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DistrictMasterResponse districtMasterResponse = new DistrictMasterResponse();
            if (_districtMasterRequest.DISTRICT_ID == 0)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.invalidParameterValue;
                districtMasterResponse.status.message = "invalid district id";
                return districtMasterResponse;
            }
            if (_districtMasterRequest.MODIFIED_BY == string.Empty)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.invalidParameterValue;
                districtMasterResponse.status.message = "Please enter Modified By";
                return districtMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("INSERT INTO district_masteR_his select * from district_master where DISTRICT_ID = " + _districtMasterRequest.DISTRICT_ID + "");
                _CMD.Add("update district_master set district_name=upper('" + _districtMasterRequest.DISTRICT_NAME + "'),STATE_ID = " + _districtMasterRequest.STATE_ID + ",STATUS_ID = " + _districtMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _districtMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where district_id = " + _districtMasterRequest.DISTRICT_ID + "");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    districtMasterResponse.status.code = APIStatus.success;
                    districtMasterResponse.status.message = "Success";
                    districtMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    districtMasterResponse.status.code = APIStatus.failed;
                    districtMasterResponse.status.message = "Updation Failed";
                    districtMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.exception;
                districtMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("District/UpdateDistrict", _districtMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return districtMasterResponse;
        }

        public DistrictMasterResponse DeleteDistricts(DistrictMasterRequest _districtMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DistrictMasterResponse districtMasterResponse = new DistrictMasterResponse();
            if (_districtMasterRequest.DISTRICT_ID == 0)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.invalidParameterValue;
                districtMasterResponse.status.message = "invalid district id";
                return districtMasterResponse;
            }
            if (_districtMasterRequest.MODIFIED_BY == string.Empty)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.invalidParameterValue;
                districtMasterResponse.status.message = "Please enter Modified By";
                return districtMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO district_masteR_his select * from district_master where DISTRICT_ID = " + _districtMasterRequest.DISTRICT_ID + "");
                _CMD.Add("update district_master set STATUS_ID = " + _districtMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _districtMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where district_id = " + _districtMasterRequest.DISTRICT_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    districtMasterResponse.status.code = APIStatus.success;
                    districtMasterResponse.status.message = "Success";
                    districtMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    districtMasterResponse.status.code = APIStatus.failed;
                    districtMasterResponse.status.message = "Deletion Failed";
                    districtMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                districtMasterResponse.status.flag = ProcessStatus.failed;
                districtMasterResponse.status.code = APIStatus.exception;
                districtMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("District/DeleteDistrict", _districtMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return districtMasterResponse;
        }
    }
}
