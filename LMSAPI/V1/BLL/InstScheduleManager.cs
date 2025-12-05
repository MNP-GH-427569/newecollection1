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
    public class InstScheduleManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();            
        public InstScheduleResponse GetInstScheduleData(EMICalculatorRequest _emiCalculatorRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            InstScheduleResponse instScheduleResponse = new InstScheduleResponse();

            LoansManager loansManager = new LoansManager();         
            try
            {
                //string query = "select * from table(installment_schedule(" + _emiCalculatorRequest.LOAN_AMOUNT + "," + _emiCalculatorRequest.TENURE + "," + _emiCalculatorRequest.DURATION + "," + _emiCalculatorRequest.ROI + "," + _emiCalculatorRequest.INTTYPE + "," + _emiCalculatorRequest.LOANTYPE + "," + _emiCalculatorRequest.COLLECTTYPE + "))";

                string query = "select * from table(Instment_Schedule(" + _emiCalculatorRequest.LOAN_AMOUNT + "," + _emiCalculatorRequest.TENURE + "," + _emiCalculatorRequest.DURATION + "," + _emiCalculatorRequest.ROI + "," + _emiCalculatorRequest.INTTYPE + "," + _emiCalculatorRequest.LOANTYPE + "," + _emiCalculatorRequest.COLLECTTYPE + "))";
                List<InstScheduleProperties> instScheduleList = objDbConnectionHandler.GetRecords<InstScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                int amount = objDbConnectionHandler.GetRecord<int>("select PARMTR_VALUE from GENERAL_PARAMETER where PARMTR_ID=503 and MODULE_ID=3", DbConnectionHandler.SQLMode.Query, null);
                int max = instScheduleList[0].INSTALLMENT_AMOUNT * instScheduleList.Count();
               // int max=objDbConnectionHandler.GetRecord<int>("select from loan_parameters where application_id=")
                if (max > amount)
                {
                    instScheduleResponse.MaxAmount = amount;
                }
                else
                {
                    instScheduleResponse.MaxAmount = max;
                }
                if (instScheduleList.Count() > 0)
                {
                    instScheduleResponse.instScheduleList = instScheduleList;                 
                    instScheduleResponse.status.code = APIStatus.success;
                    instScheduleResponse.status.message = "Success";
                    instScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instScheduleResponse.status.code = APIStatus.no_Data_Found;
                    instScheduleResponse.status.message = "No Data Found";
                    instScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instScheduleResponse.status.flag = ProcessStatus.failed;
                instScheduleResponse.status.code = APIStatus.exception;
                instScheduleResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentSchedule", _emiCalculatorRequest.ToString(), ex.Message.ToString(), null);

            }
            return instScheduleResponse;
        }   
    }
}
