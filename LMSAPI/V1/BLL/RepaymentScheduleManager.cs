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
using Oracle.ManagedDataAccess.Client;
namespace LMSAPI.V1.BLL
{
    public class RepaymentScheduleManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();            
        public RepaymentScheduleResponse GetRepaymentScheduleData(RepaymentScheduleRequest repaymentScheduleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RepaymentScheduleResponse repaymentScheduleResponse = new RepaymentScheduleResponse();

            LoansManager loansManager = new LoansManager();         
            try
            {
                string interest_startdate = System.DateTime.Now.ToString("dd/MMM/yyyy");
                try
                {
                    interest_startdate = Convert.ToDateTime(repaymentScheduleRequest.INTEREST_START_DATE).ToString("dd/MMM/yyyy");
                }
                catch(Exception ex)
                {
                    interest_startdate = System.DateTime.Now.ToString("dd/MMM/yyyy");
                }
               
               // string intStartDate = objDbConnectionHandler.GetRecord<string>("select INT_START_DATE intStartDate from loan_parameters where application_id=" + repaymentScheduleRequest.applicationId + "", DbConnectionHandler.SQLMode.Query, null);
                string query = "select * from table(fn_inst_schedule(" + repaymentScheduleRequest.LOAN_AMOUNT + "," + repaymentScheduleRequest.TENURE + "," + repaymentScheduleRequest.ROI + ",'" + repaymentScheduleRequest.TENURE_DTLS + "'," + repaymentScheduleRequest.SCHEME_ID + ",'" + interest_startdate + "'))";

                

                List<RepaymentScheduleProperties> repaymentschList = objDbConnectionHandler.GetRecords<RepaymentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (repaymentschList.Count() > 0)
                {
                    repaymentScheduleResponse.repaymentschList = repaymentschList;
                    repaymentScheduleResponse.status.code = APIStatus.success;
                    repaymentScheduleResponse.status.message = "Success";
                    repaymentScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    repaymentScheduleResponse.status.code = APIStatus.no_Data_Found;
                    repaymentScheduleResponse.status.message = "No Data Found";
                    repaymentScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                repaymentScheduleResponse.status.flag = ProcessStatus.failed;
                repaymentScheduleResponse.status.code = APIStatus.exception;
                repaymentScheduleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RepaymentSchedule", repaymentScheduleRequest.ToString(), ex.Message, null);

            }
            return repaymentScheduleResponse;
        }   
    }
}
