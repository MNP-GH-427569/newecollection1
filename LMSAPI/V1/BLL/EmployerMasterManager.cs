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
    public class EmployerMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public EmployerMasterResponse GetEmployers(int flag,FirmRequest _firmRequest)
        {
            EmployerMasterResponse employerMasterResponse = new EmployerMasterResponse();            
            string query = string.Empty;
            List<CommonMasterProperties> businessNatureList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> sectorList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> superGroupList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> companyTypeList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> employerCategoryList = new List<CommonMasterProperties>();
            List<IndustryProperties> industryList = new List<IndustryProperties>();
            List<SubIndustryProperties> subindustryList = new List<SubIndustryProperties>();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            try
            {
                if (flag == 1)
                    query = "select EMPLOYER_ID,EMPLOYER_NAME from employer_master where (status_id = 1 or status_id = 3) and firm_ID = " + _firmRequest.FIRM_ID + " order by EMPLOYER_NAME";
                else
                {
                    query = "select t1.EMPLOYER_ID,t1.EMPLOYER_CODE,t1.EMPLOYER_NAME,t1.BUSINESS_NATURE,t1.SECTOR,t1.INDUSTRY_ID,t1.SUB_INDUSTRY_ID,t1.SUPER_GROUP,t1.COMPANY_TYPE,t1.EMPLOYER_CATEGORY,t1.IS_BASE_COMPANY,t1.WEBSITE,t1.STATUS_ID," +
                        "case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from employer_master t1 where t1.firm_ID = " + _firmRequest.FIRM_ID + " order by t1.EMPLOYER_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 58;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    businessNatureList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 60;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    sectorList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 63;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    superGroupList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 61;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    companyTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 62;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    employerCategoryList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    IndustryManager industryManager = new IndustryManager();
                    industryList = industryManager.GetIndustryDetails(_firmRequest, 1).industryList;

                    SubIndustryManager subIndustryManager = new SubIndustryManager();
                    subindustryList = subIndustryManager.GetSubIndustryDetails(_firmRequest, 1).subindustryList;
                }
                List<EmployerMasterProperties> employerList = objDbConnectionHandler.GetRecords<EmployerMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (businessNatureList.Count() > 0 || sectorList.Count() > 0 || superGroupList.Count() > 0 || companyTypeList.Count() > 0 || employerCategoryList.Count() > 0 || industryList.Count() > 0 || subindustryList.Count() > 0 || statusList.Count() > 0)
                {
                    employerMasterResponse.statusList = statusList;
                    employerMasterResponse.employerList = employerList;
                    employerMasterResponse.businessNatureList = businessNatureList;
                    employerMasterResponse.sectorList = sectorList;
                    employerMasterResponse.companyTypeList = companyTypeList;
                    employerMasterResponse.employerCategoryList = employerCategoryList;
                    employerMasterResponse.superGroupList = superGroupList;
                    employerMasterResponse.industryList = industryList;
                    employerMasterResponse.subindustryList = subindustryList;
                    employerMasterResponse.status.code = APIStatus.success;
                    employerMasterResponse.status.message = "Success";
                    employerMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    employerMasterResponse.status.code = APIStatus.no_Data_Found;
                    employerMasterResponse.status.message = "No Data Found";
                    employerMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.exception;
                employerMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Employers", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return employerMasterResponse;
        }
        public EmployerMasterResponse AddEmployers(EmployerMasterRequest _employerMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            EmployerMasterResponse employerMasterResponse = new EmployerMasterResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from employer_master where firm_id = " + _employerMasterRequest.FIRM_ID + "  and upper(EMPLOYER_NAME)=upper('" + _employerMasterRequest.EMPLOYER_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int employer_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 40 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 40");
                    _CMD.Add("insert into employer_master(FIRM_ID,EMPLOYER_ID,EMPLOYER_CODE,EMPLOYER_NAME,BUSINESS_NATURE,SECTOR,INDUSTRY_ID,SUB_INDUSTRY_ID,SUPER_GROUP,COMPANY_TYPE,EMPLOYER_CATEGORY,IS_BASE_COMPANY,WEBSITE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _employerMasterRequest.FIRM_ID + "," +
                        "" + employer_id + ",upper('" + _employerMasterRequest.EMPLOYER_CODE + "'),upper('" + _employerMasterRequest.EMPLOYER_NAME + "')," + _employerMasterRequest.BUSINESS_NATURE + "," + _employerMasterRequest.SECTOR + "," + _employerMasterRequest.INDUSTRY_ID + "," +
                        "" + _employerMasterRequest.SUB_INDUSTRY_ID + "," + _employerMasterRequest.SUPER_GROUP + "," + _employerMasterRequest.COMPANY_TYPE + "," + _employerMasterRequest.EMPLOYER_CATEGORY + "," + _employerMasterRequest.IS_BASE_COMPANY + ",upper('" + _employerMasterRequest.WEBSITE + "')," + _employerMasterRequest.STATUS_ID + ",'" + _employerMasterRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        employerMasterResponse.status.code = APIStatus.success;
                        employerMasterResponse.status.message = "Success";
                        employerMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        employerMasterResponse.status.code = APIStatus.failed;
                        employerMasterResponse.status.message = "Insertion Failed";
                        employerMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    employerMasterResponse.status.code = APIStatus.alreadyExist;
                    employerMasterResponse.status.message = "Employer name already exists";
                    employerMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.exception;
                employerMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Employers", _employerMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return employerMasterResponse;
        }
        public EmployerMasterResponse UpdateEmployers(EmployerMasterRequest _employerMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            EmployerMasterResponse employerMasterResponse = new EmployerMasterResponse();
            if (_employerMasterRequest.EMPLOYER_ID == 0)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.invalidParameterValue;
                employerMasterResponse.status.message = "invalid employer id";
                return employerMasterResponse;
            }
            if (_employerMasterRequest.MODIFIED_BY == string.Empty)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.invalidParameterValue;
                employerMasterResponse.status.message = "Please enter Modified By";
                return employerMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from employer_master where firm_id = " + _employerMasterRequest.FIRM_ID + "  and upper(EMPLOYER_NAME)=upper('" + _employerMasterRequest.EMPLOYER_NAME + "') and employer_id != " + _employerMasterRequest.EMPLOYER_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO employer_master_his select * from employer_master where employer_id = " + _employerMasterRequest.EMPLOYER_ID + " and firm_id = " + _employerMasterRequest.FIRM_ID + "");
                    _CMD.Add("update employer_master set EMPLOYER_CODE=upper('" + _employerMasterRequest.EMPLOYER_CODE + "'),EMPLOYER_NAME = upper('" + _employerMasterRequest.EMPLOYER_NAME + "'),BUSINESS_NATURE = " + _employerMasterRequest.BUSINESS_NATURE + ",SECTOR = " + _employerMasterRequest.SECTOR + "," +
                        "INDUSTRY_ID = " + _employerMasterRequest.INDUSTRY_ID + ",SUB_INDUSTRY_ID= " + _employerMasterRequest.SUB_INDUSTRY_ID + ",SUPER_GROUP = " + _employerMasterRequest.SUPER_GROUP + ",COMPANY_TYPE = " + _employerMasterRequest.COMPANY_TYPE + ",EMPLOYER_CATEGORY=" + _employerMasterRequest.EMPLOYER_CATEGORY + "," +
                        "IS_BASE_COMPANY = " + _employerMasterRequest.IS_BASE_COMPANY + ",WEBSITE = upper('" + _employerMasterRequest.WEBSITE + "'),STATUS_ID = " + _employerMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _employerMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where employer_id = " + _employerMasterRequest.EMPLOYER_ID + " and firm_id = " + _employerMasterRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        employerMasterResponse.status.code = APIStatus.success;
                        employerMasterResponse.status.message = "Success";
                        employerMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        employerMasterResponse.status.code = APIStatus.failed;
                        employerMasterResponse.status.message = "Updation Failed";
                        employerMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    employerMasterResponse.status.code = APIStatus.alreadyExist;
                    employerMasterResponse.status.message = "Employer name already exists";
                    employerMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.exception;
                employerMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Employers/UpdateEmployers", _employerMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return employerMasterResponse;
        }

        public EmployerMasterResponse DeleteEmployers(EmployerMasterRequest _employerMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            EmployerMasterResponse employerMasterResponse = new EmployerMasterResponse();
            if (_employerMasterRequest.EMPLOYER_ID == 0)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.invalidParameterValue;
                employerMasterResponse.status.message = "invalid employer id";
                return employerMasterResponse;
            }
            if (_employerMasterRequest.MODIFIED_BY == string.Empty)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.invalidParameterValue;
                employerMasterResponse.status.message = "Please enter Modified By";
                return employerMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO employer_master_his select * from employer_master where employer_id = " + _employerMasterRequest.EMPLOYER_ID + " and firm_id = " + _employerMasterRequest.FIRM_ID + "");
                _CMD.Add("update employer_master set STATUS_ID = " + _employerMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _employerMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where employer_id = " + _employerMasterRequest.EMPLOYER_ID + " and firm_id = " + _employerMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    employerMasterResponse.status.code = APIStatus.success;
                    employerMasterResponse.status.message = "Success";
                    employerMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    employerMasterResponse.status.code = APIStatus.failed;
                    employerMasterResponse.status.message = "Deletion Failed";
                    employerMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                employerMasterResponse.status.flag = ProcessStatus.failed;
                employerMasterResponse.status.code = APIStatus.exception;
                employerMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Employers/DeleteEmployers", _employerMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return employerMasterResponse;
        }


    }
}
