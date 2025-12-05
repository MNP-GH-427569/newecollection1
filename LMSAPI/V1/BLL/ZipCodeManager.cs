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
    public class ZipCodeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ZipCodeResponse GetZipCodeDetails(int flag,int districtID)
        {
            ZipCodeResponse ZipCodeResponse = new ZipCodeResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            if (flag == 1)
            { 
                if (districtID == 0)
                {
                    ZipCodeResponse.status.flag = ProcessStatus.failed;
                    ZipCodeResponse.status.code = APIStatus.invalidParameterValue;
                    ZipCodeResponse.status.message = "Please enter district";
                    return ZipCodeResponse;
                }
            }
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();           
            List<CountryProperties> countryList = new List<CountryProperties>();
            try
            {
                if (flag == 1)
                    query = "select ZIP_CODE_ID,ZIP_CODE,POST_OFFICE from zip_code_master where (status_id = 1 or status_id = 3) and district_id = " + districtID + " order by POST_OFFICE";
                else
                { 
                    query = "select t1.ZIP_CODE_ID,t1.ZIP_CODE,t1.POST_OFFICE,t1.IS_NEGATIVE_AREA,t1.DISTRICT_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.district_name,t2.state_id,t3.state_name,t3.country_id,t4.country_name  from zip_code_master t1,district_master t2,state_master t3,country_master t4 where t1.district_id = t2.district_id and t2.state_id = t3.state_id and t3.country_id = t4.country_id order by t1.POST_OFFICE";
                    CountryMasterManager countryMasterManager = new CountryMasterManager();
                    countryList = countryMasterManager.GetCountries(1).countryList;                   
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<ZipcodeProperties> zipcodeList = objDbConnectionHandler.GetRecords<ZipcodeProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (zipcodeList.Count() > 0 || statusList.Count() > 0)
                {
                    ZipCodeResponse.statusList = statusList;
                    ZipCodeResponse.countryList = countryList;
                    ZipCodeResponse.zipcodeList = zipcodeList;
                    ZipCodeResponse.status.code = APIStatus.success;
                    ZipCodeResponse.status.message = "Success";
                    ZipCodeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    ZipCodeResponse.status.code = APIStatus.no_Data_Found;
                    ZipCodeResponse.status.message = "No Data Found";
                    ZipCodeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                ZipCodeResponse.status.flag = ProcessStatus.failed;
                ZipCodeResponse.status.code = APIStatus.exception;
                ZipCodeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ZipCode/getZipCodeDetails", "".ToString(), ex.Message, null);

            }
            return ZipCodeResponse;
        }
        public ZipCodeResponse GetZipCodeData(int zipcode)
        {
            ZipCodeResponse ZipCodeResponse = new ZipCodeResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;                
            try
            {              
                query = "select t1.ZIP_CODE_ID,t1.POST_OFFICE,t1.DISTRICT_ID,t2.district_name,t2.state_id,t3.state_name,t3.country_id,t4.country_name  from zip_code_master t1,district_master t2,state_master t3,country_master t4 where t1.district_id = t2.district_id and t2.state_id = t3.state_id and t3.country_id = t4.country_id and t1.zip_code = " + zipcode + " order by t1.POST_OFFICE";                                   
                List<ZipcodeProperties> zipcodeList = objDbConnectionHandler.GetRecords<ZipcodeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (zipcodeList.Count() > 0)
                {
                    ZipCodeResponse.zipcodeList = zipcodeList;
                    ZipCodeResponse.status.code = APIStatus.success;
                    ZipCodeResponse.status.message = "Success";
                    ZipCodeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    ZipCodeResponse.status.code = APIStatus.no_Data_Found;
                    ZipCodeResponse.status.message = "No Data Found";
                    ZipCodeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                ZipCodeResponse.status.flag = ProcessStatus.failed;
                ZipCodeResponse.status.code = APIStatus.exception;
                ZipCodeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ZipCode/getZipCodeData", "".ToString(), ex.Message, null);
            }
            return ZipCodeResponse;
        }
        public ZipCodeResponse AddZipCodes(ZipCodeRequest _zipCodeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ZipCodeResponse zipCodeResponse = new ZipCodeResponse();
            try
            {
                int zipcode_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 37 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 37");
                _CMD.Add("insert into zip_code_master(ZIP_CODE_ID,ZIP_CODE,POST_OFFICE,DISTRICT_ID,IS_NEGATIVE_AREA,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + zipcode_id + "," + _zipCodeRequest.ZIP_CODE + ",upper('" + _zipCodeRequest.POST_OFFICE + "')," + _zipCodeRequest.DISTRICT_ID + "," + _zipCodeRequest.IS_NEGATIVE_AREA + "," + _zipCodeRequest.STATUS_ID + ",'" + _zipCodeRequest.ENTERED_BY + "',sysdate)");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    zipCodeResponse.status.code = APIStatus.success;
                    zipCodeResponse.status.message = "Success";
                    zipCodeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    zipCodeResponse.status.code = APIStatus.failed;
                    zipCodeResponse.status.message = "Insertion Failed";
                    zipCodeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                zipCodeResponse.status.flag = ProcessStatus.failed;
                zipCodeResponse.status.code = APIStatus.exception;
                zipCodeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ZipCode", _zipCodeRequest.ToString(), ex.Message, null);
            }
            return zipCodeResponse;
        }
        public ZipCodeResponse UpdateZipCodes(ZipCodeRequest _zipCodeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ZipCodeResponse zipCodeResponse = new ZipCodeResponse();
            if (_zipCodeRequest.ZIP_CODE_ID == 0)
            {
                zipCodeResponse.status.flag = ProcessStatus.failed;
                zipCodeResponse.status.code = APIStatus.invalidParameterValue;
                zipCodeResponse.status.message = "invalid zip code id";
                return zipCodeResponse;
            }
            if (_zipCodeRequest.MODIFIED_BY == string.Empty)
            {
                zipCodeResponse.status.flag = ProcessStatus.failed;
                zipCodeResponse.status.code = APIStatus.invalidParameterValue;
                zipCodeResponse.status.message = "Please enter Modified By";
                return zipCodeResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("INSERT INTO zip_code_master_his select * from zip_code_master where zip_code_id = " + _zipCodeRequest.ZIP_CODE_ID + "");
                _CMD.Add("update zip_code_master set ZIP_CODE = " + _zipCodeRequest.ZIP_CODE + ",POST_OFFICE=upper('" + _zipCodeRequest.POST_OFFICE + "'),DISTRICT_ID = " + _zipCodeRequest.DISTRICT_ID + ",IS_NEGATIVE_AREA = " + _zipCodeRequest.IS_NEGATIVE_AREA + ",STATUS_ID = " + _zipCodeRequest.STATUS_ID + ",MODIFIED_BY = '" + _zipCodeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ZIP_CODE_ID = " + _zipCodeRequest.ZIP_CODE_ID + "");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    zipCodeResponse.status.code = APIStatus.success;
                    zipCodeResponse.status.message = "Success";
                    zipCodeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    zipCodeResponse.status.code = APIStatus.failed;
                    zipCodeResponse.status.message = "Updation Failed";
                    zipCodeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                zipCodeResponse.status.flag = ProcessStatus.failed;
                zipCodeResponse.status.code = APIStatus.exception;
                zipCodeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ZipCode/UpdateZipCode", _zipCodeRequest.ToString(), ex.Message, null);
            }
            return zipCodeResponse;
        }

        public ZipCodeResponse DeleteZipCodes(ZipCodeRequest _zipCodeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ZipCodeResponse ZipCodeResponse = new ZipCodeResponse();
            if (_zipCodeRequest.ZIP_CODE_ID == 0)
            {
                ZipCodeResponse.status.flag = ProcessStatus.failed;
                ZipCodeResponse.status.code = APIStatus.invalidParameterValue;
                ZipCodeResponse.status.message = "invalid zip code id";
                return ZipCodeResponse;
            }
            if (_zipCodeRequest.MODIFIED_BY == string.Empty)
            {
                ZipCodeResponse.status.flag = ProcessStatus.failed;
                ZipCodeResponse.status.code = APIStatus.invalidParameterValue;
                ZipCodeResponse.status.message = "Please enter Modified By";
                return ZipCodeResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO zip_code_master_his select * from zip_code_master where zip_code_id = " + _zipCodeRequest.ZIP_CODE_ID + "");
                _CMD.Add("update zip_code_master set STATUS_ID = " + _zipCodeRequest.STATUS_ID + ",MODIFIED_BY = '" + _zipCodeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ZIP_CODE_ID = " + _zipCodeRequest.ZIP_CODE_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    ZipCodeResponse.status.code = APIStatus.success;
                    ZipCodeResponse.status.message = "Success";
                    ZipCodeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    ZipCodeResponse.status.code = APIStatus.failed;
                    ZipCodeResponse.status.message = "Deletion Failed";
                    ZipCodeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                ZipCodeResponse.status.flag = ProcessStatus.failed;
                ZipCodeResponse.status.code = APIStatus.exception;
                ZipCodeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ZipCode/DeleteZipCode", _zipCodeRequest.ToString(), ex.Message, null);
            }
            return ZipCodeResponse;
        }
    }
}
