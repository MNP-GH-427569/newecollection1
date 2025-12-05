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
    public class CountryMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CountryResponse GetCountries(int flag)
        {
            CountryResponse countryResponse = new CountryResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select COUNTRY_ID,COUNTRY_NAME from country_master where (status_id = 1 or status_id = 3) order by COUNTRY_NAME";
                else
                { 
                    query = "select t1.COUNTRY_ID,t1.COUNTRY_NAME,t1.COUNTRY_ISD_CODE,t1.COUNTRY_ISO_CODE,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from country_master t1 order by t1.COUNTRY_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();                    
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<CountryProperties> countryList = objDbConnectionHandler.GetRecords<CountryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (countryList.Count() > 0 || statusList.Count() > 0)
                {
                    countryResponse.countryList = countryList;
                    countryResponse.statusList = statusList;
                    countryResponse.status.code = APIStatus.success;
                    countryResponse.status.message = "Success";
                    countryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    countryResponse.status.code = APIStatus.no_Data_Found;
                    countryResponse.status.message = "No Data Found";
                    countryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.exception;
                countryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Country/getCountries", "", ex.Message.ToString(), null);

            }
            return countryResponse;
        }        
        public CountryResponse AddCountries(CountryRequest _countryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CountryResponse countryResponse = new CountryResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from country_master where  upper(COUNTRY_NAME)=upper('" + _countryRequest.COUNTRY_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int country_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 5 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 5");
                    _CMD.Add("insert into country_master(COUNTRY_ID,COUNTRY_NAME,COUNTRY_ISD_CODE,COUNTRY_ISO_CODE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + country_id + ",upper('" + _countryRequest.COUNTRY_NAME + "'),'" + _countryRequest.COUNTRY_ISD_CODE + "',upper('" + _countryRequest.COUNTRY_ISO_CODE + "')," + _countryRequest.STATUS_ID + ",'" + _countryRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        countryResponse.status.code = APIStatus.success;
                        countryResponse.status.message = "Success";
                        countryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        countryResponse.status.code = APIStatus.failed;
                        countryResponse.status.message = "Insertion Failed";
                        countryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    countryResponse.status.code = APIStatus.alreadyExist;
                    countryResponse.status.message = "Country already exists";
                    countryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.exception;
                countryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Country", _countryRequest.ToString(), ex.Message.ToString(), null);

            }
            return countryResponse;
        }
        public CountryResponse UpdateCountries(CountryRequest _countryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CountryResponse countryResponse = new CountryResponse();
            if (_countryRequest.COUNTRY_ID == 0)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.invalidParameterValue;
                countryResponse.status.message = "invalid country id";
                return countryResponse;
            }
            if (_countryRequest.MODIFIED_BY == string.Empty)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.invalidParameterValue;
                countryResponse.status.message = "Please enter Modified By";
                return countryResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from country_master where  upper(COUNTRY_NAME)=upper('" + _countryRequest.COUNTRY_NAME + "') and country_id != " + _countryRequest.COUNTRY_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO country_master_his select * from country_master where country_id = " + _countryRequest.COUNTRY_ID + "");
                    _CMD.Add("update country_master set COUNTRY_NAME=upper('" + _countryRequest.COUNTRY_NAME + "'),COUNTRY_ISD_CODE = '" + _countryRequest.COUNTRY_ISD_CODE + "',COUNTRY_ISO_CODE = upper('" + _countryRequest.COUNTRY_ISO_CODE + "'),STATUS_ID = " + _countryRequest.STATUS_ID + ",MODIFIED_BY = '" + _countryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where country_id = " + _countryRequest.COUNTRY_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        countryResponse.status.code = APIStatus.success;
                        countryResponse.status.message = "Success";
                        countryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        countryResponse.status.code = APIStatus.failed;
                        countryResponse.status.message = "Updation Failed";
                        countryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    countryResponse.status.code = APIStatus.alreadyExist;
                    countryResponse.status.message = "Country already exists";
                    countryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.exception;
                countryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Country/UpdateCountry", _countryRequest.ToString(), ex.Message.ToString(), null);

            }
            return countryResponse;
        }

        public CountryResponse DeleteCountries(CountryRequest _countryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            CountryResponse countryResponse = new CountryResponse();
            if (_countryRequest.COUNTRY_ID == 0)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.invalidParameterValue;
                countryResponse.status.message = "invalid country id";
                return countryResponse;
            }
            if (_countryRequest.MODIFIED_BY == string.Empty)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.invalidParameterValue;
                countryResponse.status.message = "Please enter Modified By";
                return countryResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO country_master_his select * from country_master where COUNTRY_ID = " + _countryRequest.COUNTRY_ID + "");
                _CMD.Add("update country_master set STATUS_ID = " + _countryRequest.STATUS_ID + ",MODIFIED_BY = '" + _countryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where COUNTRY_ID = " + _countryRequest.COUNTRY_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    countryResponse.status.code = APIStatus.success;
                    countryResponse.status.message = "Success";
                    countryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    countryResponse.status.code = APIStatus.failed;
                    countryResponse.status.message = "Deletion Failed";
                    countryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                countryResponse.status.flag = ProcessStatus.failed;
                countryResponse.status.code = APIStatus.exception;
                countryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Country/DeleteCountry", _countryRequest.ToString(), ex.Message.ToString(), null);

            }
            return countryResponse;
        }
    }
}
