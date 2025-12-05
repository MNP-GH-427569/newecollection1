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
    public class SubIndustryManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public SubIndustryResponse GetSubIndustryDetails(FirmRequest _firmRequest,int flag)
        {
            SubIndustryResponse subIndustryResponse = new SubIndustryResponse();
           
            string query = string.Empty;
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            List<IndustryProperties> industryList = new List<IndustryProperties>();
            IndustryManager industryManager = new IndustryManager();
            try
            {    
                if (flag == 1)
                    query = "select SUB_INDUSTRY_ID,SUB_INDUSTRY_NAME from sub_industry_master where (status_id = 1 or status_id = 3) and firm_id = " + _firmRequest.FIRM_ID + " order by SUB_INDUSTRY_NAME";
                else
                { 
                    query = "select t1.SUB_INDUSTRY_ID,t1.SUB_INDUSTRY_NAME,t1.INDUSTRY_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.INDUSTRY_NAME  from sub_industry_master t1,industry_master t2  where t1.INDUSTRY_ID = t2.INDUSTRY_ID and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.SUB_INDUSTRY_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;


                    industryList = industryManager.GetIndustryDetails(_firmRequest, 1).industryList;

                }
                List<SubIndustryProperties> subindustryList = objDbConnectionHandler.GetRecords<SubIndustryProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (industryList.Count() > 0 || statusList.Count() > 0 || subindustryList.Count() > 0)
                {
                    subIndustryResponse.industryList = industryList;
                    subIndustryResponse.statusList = statusList;
                    subIndustryResponse.subindustryList = subindustryList;
                    subIndustryResponse.status.code = APIStatus.success;
                    subIndustryResponse.status.message = "Success";
                    subIndustryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    subIndustryResponse.status.code = APIStatus.no_Data_Found;
                    subIndustryResponse.status.message = "No Data Found";
                    subIndustryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.exception;
                subIndustryResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("SubIndustries", _firmRequest.ToString(), ex.Message, null);

            }
            return subIndustryResponse;
        }
        public SubIndustryResponse AddSubIndustryData(SubIndustryRequest _subindustryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SubIndustryResponse subIndustryResponse = new SubIndustryResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from sub_industry_master where firm_id = " + _subindustryRequest.FIRM_ID + "  and upper(SUB_INDUSTRY_NAME)=upper('" + _subindustryRequest.SUB_INDUSTRY_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int subindustry_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 36 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id=36");
                    _CMD.Add("insert into sub_industry_master(FIRM_ID,SUB_INDUSTRY_ID,SUB_INDUSTRY_NAME,INDUSTRY_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _subindustryRequest.FIRM_ID + "," + subindustry_id + ",upper('" + _subindustryRequest.SUB_INDUSTRY_NAME + "')," + _subindustryRequest.INDUSTRY_ID + "," + _subindustryRequest.STATUS_ID + ",'" + _subindustryRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        subIndustryResponse.status.code = APIStatus.success;
                        subIndustryResponse.status.message = "Success";
                        subIndustryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        subIndustryResponse.status.code = APIStatus.failed;
                        subIndustryResponse.status.message = "Insertion Failed";
                        subIndustryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    subIndustryResponse.status.code = APIStatus.alreadyExist;
                    subIndustryResponse.status.message = "Sub Industry already exists";
                    subIndustryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.exception;
                subIndustryResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("SubIndustries", _subindustryRequest.ToString(), ex.Message, null);
            }
            return subIndustryResponse;
        }
        public SubIndustryResponse UpdateSubIndustryData(SubIndustryRequest _subindustryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SubIndustryResponse subIndustryResponse = new SubIndustryResponse();
            if (_subindustryRequest.SUB_INDUSTRY_ID == 0)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.invalidParameterValue;
                subIndustryResponse.status.message = "invalid sub industry id";
                return subIndustryResponse;
            }
            if (_subindustryRequest.MODIFIED_BY == string.Empty)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.invalidParameterValue;
                subIndustryResponse.status.message = "Please enter Modified By";
                return subIndustryResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from sub_industry_master where firm_id = " + _subindustryRequest.FIRM_ID + "  and upper(SUB_INDUSTRY_NAME)=upper('" + _subindustryRequest.SUB_INDUSTRY_NAME + "') and sub_industry_id != " + _subindustryRequest.SUB_INDUSTRY_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO sub_industry_master_his select * from sub_industry_master where sub_industry_id = " + _subindustryRequest.SUB_INDUSTRY_ID + " and firm_id = " + _subindustryRequest.FIRM_ID + "");
                    _CMD.Add("update sub_industry_master set SUB_INDUSTRY_NAME=upper('" + _subindustryRequest.SUB_INDUSTRY_NAME + "'),INDUSTRY_ID = " + _subindustryRequest.INDUSTRY_ID + ",STATUS_ID = " + _subindustryRequest.STATUS_ID + ",MODIFIED_BY = '" + _subindustryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where sub_industry_id = " + _subindustryRequest.SUB_INDUSTRY_ID + " and firm_id = " + _subindustryRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        subIndustryResponse.status.code = APIStatus.success;
                        subIndustryResponse.status.message = "Success";
                        subIndustryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        subIndustryResponse.status.code = APIStatus.failed;
                        subIndustryResponse.status.message = "Updation Failed";
                        subIndustryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    subIndustryResponse.status.code = APIStatus.alreadyExist;
                    subIndustryResponse.status.message = "Sub Industry already exists";
                    subIndustryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.exception;
                subIndustryResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("SubIndustries/UpdateSubIndustries", _subindustryRequest.ToString(), ex.Message, null);
            }
            return subIndustryResponse;
        }

        public SubIndustryResponse DeleteSubIndustryData(SubIndustryRequest _subindustryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            SubIndustryResponse subIndustryResponse = new SubIndustryResponse();
            if (_subindustryRequest.SUB_INDUSTRY_ID == 0)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.invalidParameterValue;
                subIndustryResponse.status.message = "invalid sub industry id";
                return subIndustryResponse;
            }
            if (_subindustryRequest.MODIFIED_BY == string.Empty)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.invalidParameterValue;
                subIndustryResponse.status.message = "Please enter Modified By";
                return subIndustryResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO sub_industry_master_his select * from sub_industry_master where sub_industry_id = " + _subindustryRequest.SUB_INDUSTRY_ID + " and firm_id = " + _subindustryRequest.FIRM_ID + "");
                _CMD.Add("update sub_industry_master set STATUS_ID = " + _subindustryRequest.STATUS_ID + ",MODIFIED_BY = '" + _subindustryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where sub_industry_id = " + _subindustryRequest.SUB_INDUSTRY_ID + " and firm_id = " + _subindustryRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    subIndustryResponse.status.code = APIStatus.success;
                    subIndustryResponse.status.message = "Success";
                    subIndustryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    subIndustryResponse.status.code = APIStatus.failed;
                    subIndustryResponse.status.message = "Deletion Failed";
                    subIndustryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                subIndustryResponse.status.flag = ProcessStatus.failed;
                subIndustryResponse.status.code = APIStatus.exception;
                subIndustryResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("SubIndustries/DeleteSubIndustries", _subindustryRequest.ToString(), ex.Message, null);
            }
            return subIndustryResponse;
        }
    }
}
