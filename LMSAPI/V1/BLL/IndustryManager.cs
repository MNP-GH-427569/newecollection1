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
    public class IndustryManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public IndustryResponse GetIndustryDetails(FirmRequest _firmRequest,int flag)
        {
            IndustryResponse industryResponse = new IndustryResponse();
           
            string query = string.Empty;
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> economicSectorList = new List<CommonMasterProperties>();
            try
            {    
                if (flag == 1)
                    query = "select INDUSTRY_ID,INDUSTRY_NAME from industry_master where (status_id = 1 or status_id = 3) and firm_id = " + _firmRequest.FIRM_ID + " order by INDUSTRY_NAME";
                else
                { 
                    query = "select t1.INDUSTRY_ID,t1.INDUSTRY_NAME,t1.ECONOMIC_SECTOR,t1.IS_INDUSTRY_NEGATIVE,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.DESCRIPTION as ECONOMICSECTOR  from industry_master t1,common_master t2  where t1.ECONOMIC_SECTOR = t2.common_data_id and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.INDUSTRY_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 50;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    economicSectorList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                }
                List<IndustryProperties> industryList = objDbConnectionHandler.GetRecords<IndustryProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (industryList.Count() > 0 || statusList.Count() > 0)
                {
                    industryResponse.industryList = industryList;
                    industryResponse.statusList = statusList;
                    industryResponse.economicSectorList = economicSectorList;
                    industryResponse.status.code = APIStatus.success;
                    industryResponse.status.message = "Success";
                    industryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    industryResponse.status.code = APIStatus.no_Data_Found;
                    industryResponse.status.message = "No Data Found";
                    industryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.exception;
                industryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Industries", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return industryResponse;
        }
        public IndustryResponse AddIndustryData(IndustryRequest _industryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            IndustryResponse industryResponse = new IndustryResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from industry_master where firm_id = " + _industryRequest.FIRM_ID + "  and upper(INDUSTRY_NAME)=upper('" + _industryRequest.INDUSTRY_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int industry_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 35 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id=35");
                    _CMD.Add("insert into industry_master(FIRM_ID,INDUSTRY_ID,INDUSTRY_NAME,ECONOMIC_SECTOR,IS_INDUSTRY_NEGATIVE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _industryRequest.FIRM_ID + "," + industry_id + ",upper('" + _industryRequest.INDUSTRY_NAME + "')," + _industryRequest.ECONOMIC_SECTOR + "," + _industryRequest.IS_INDUSTRY_NEGATIVE + "," + _industryRequest.STATUS_ID + ",'" + _industryRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        industryResponse.status.code = APIStatus.success;
                        industryResponse.status.message = "Success";
                        industryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        industryResponse.status.code = APIStatus.failed;
                        industryResponse.status.message = "Insertion Failed";
                        industryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    industryResponse.status.code = APIStatus.alreadyExist;
                    industryResponse.status.message = "Industry already exists";
                    industryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.exception;
                industryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Industries", _industryRequest.ToString(), ex.Message.ToString(), null);

            }
            return industryResponse;
        }
        public IndustryResponse UpdateIndustryData(IndustryRequest _industryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            IndustryResponse industryResponse = new IndustryResponse();
            if (_industryRequest.INDUSTRY_ID == 0)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.invalidParameterValue;
                industryResponse.status.message = "invalid industry id";
                return industryResponse;
            }
            if (_industryRequest.MODIFIED_BY == string.Empty)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.invalidParameterValue;
                industryResponse.status.message = "Please enter Modified By";
                return industryResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from industry_master where firm_id = " + _industryRequest.FIRM_ID + "  and upper(INDUSTRY_NAME)=upper('" + _industryRequest.INDUSTRY_NAME + "') and industry_id != " + _industryRequest.INDUSTRY_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO industry_master_his select * from industry_master where industry_id = " + _industryRequest.INDUSTRY_ID + " and firm_id = " + _industryRequest.FIRM_ID + "");
                    _CMD.Add("update industry_master set INDUSTRY_NAME=upper('" + _industryRequest.INDUSTRY_NAME + "'),ECONOMIC_SECTOR = " + _industryRequest.ECONOMIC_SECTOR + ",IS_INDUSTRY_NEGATIVE = " + _industryRequest.IS_INDUSTRY_NEGATIVE + ",STATUS_ID = " + _industryRequest.STATUS_ID + ",MODIFIED_BY = '" + _industryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where industry_id = " + _industryRequest.INDUSTRY_ID + " and firm_id = " + _industryRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        industryResponse.status.code = APIStatus.success;
                        industryResponse.status.message = "Success";
                        industryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        industryResponse.status.code = APIStatus.failed;
                        industryResponse.status.message = "Updation Failed";
                        industryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    industryResponse.status.code = APIStatus.alreadyExist;
                    industryResponse.status.message = "Industry already exists";
                    industryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.exception;
                industryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Industries/UpdateIndustries", _industryRequest.ToString(), ex.Message.ToString(), null);

            }
            return industryResponse;
        }

        public IndustryResponse DeleteIndustryData(IndustryRequest _industryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            IndustryResponse industryResponse = new IndustryResponse();
            if (_industryRequest.INDUSTRY_ID == 0)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.invalidParameterValue;
                industryResponse.status.message = "invalid industry id";
                return industryResponse;
            }
            if (_industryRequest.MODIFIED_BY == string.Empty)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.invalidParameterValue;
                industryResponse.status.message = "Please enter Modified By";
                return industryResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO industry_master_his select * from industry_master where industry_id = " + _industryRequest.INDUSTRY_ID + " and firm_id = " + _industryRequest.FIRM_ID + "");
                _CMD.Add("update industry_master set STATUS_ID = " + _industryRequest.STATUS_ID + ",MODIFIED_BY = '" + _industryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where industry_id = " + _industryRequest.INDUSTRY_ID + " and firm_id = " + _industryRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    industryResponse.status.code = APIStatus.success;
                    industryResponse.status.message = "Success";
                    industryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    industryResponse.status.code = APIStatus.failed;
                    industryResponse.status.message = "Deletion Failed";
                    industryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                industryResponse.status.flag = ProcessStatus.failed;
                industryResponse.status.code = APIStatus.exception;
                industryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Industries/DeleteIndustries", _industryRequest.ToString(), ex.Message.ToString(), null);

            }
            return industryResponse;
        }
    }
}
