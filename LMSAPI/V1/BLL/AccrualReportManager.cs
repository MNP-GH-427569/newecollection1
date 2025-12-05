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
    public class AccrualReportManager
    {

        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AccrualReportResponse Get(AccrualReportRequest _accrualReportRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            AccrualReportResponse accrualReportResponse = new AccrualReportResponse();
            try
            {
                string query = "select LOAN_NO,CUST_NAME,LOAN_AMT,TOTAL_INST,LOAN_BAL,DEBT_BAL,DUE_NO,ACRUED,OVER_DUE,LOAN_DT,PHONE_NO,BRANCH,PRINCIPLE_DUE," +
                    "INTEREST_DUE,CHARGES_DUE,REALIZATION_PENDING from loan_accrual where VALUE_DT =to_date('" + _accrualReportRequest.VALUE_DT.ToShortDateString() + "','MM-dd-yyyy')";
                List<AccrualReportProperties> accrualList = objDbConnectionHandler.GetRecords<AccrualReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (accrualList.Count() > 0)
                {
                    accrualReportResponse.accrualList = accrualList;
                    accrualReportResponse.status.code = APIStatus.success;
                    accrualReportResponse.status.message = "Success";
                    accrualReportResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accrualReportResponse.status.code = APIStatus.no_Data_Found;
                    accrualReportResponse.status.message = "No Data Found";
                    accrualReportResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accrualReportResponse.status.flag = ProcessStatus.failed;
                accrualReportResponse.status.code = APIStatus.exception;
                //accrualReportResponse.status.message = ex.Message;
                accrualReportResponse.status.message = "Internal Server Error";
                string errorcode =objDbConnectionHandler.InsertErrorLog("AccrualReport", _accrualReportRequest.ToString(), ex.Message.ToString(), null);
            }
            return accrualReportResponse;
        }
    }
}

