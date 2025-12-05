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
    public class SupervisorApprovalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public SupervisorApprovalResponse GetEmployeeData(EmployeeDataRequest _employeeDataRequest)
        {
            SupervisorApprovalResponse supervisorApprovalResponse = new SupervisorApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {              
                string query = string.Empty;   
                query = "select t1.proposal_id,t1.EMPLOYEE_CODE,t1.CUST_NAME,t2.LOAN_AMOUNT,t2.TENURE from loan_quotation_mst t1,loan_quotation_dtl t2 where t1.proposal_id = t2.proposal_id and t1.SUPERVISOR_ID = '" + _employeeDataRequest.SUPERVISOR_ID + "' AND t1.proposal_id not in (select proposal_id from SUPERVISOR_APPROVAL_DATA)";
      
                List<EmployeeDataProperties> employeeDataList = objDbConnectionHandler.GetRecords<EmployeeDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (employeeDataList.Count() > 0)
                {
                    supervisorApprovalResponse.EmployeeDataList = employeeDataList;
                    supervisorApprovalResponse.status.code = APIStatus.success;
                    supervisorApprovalResponse.status.message = "Success";
                    supervisorApprovalResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    supervisorApprovalResponse.status.code = APIStatus.no_Data_Found;
                    supervisorApprovalResponse.status.message = "No Data Found";
                    supervisorApprovalResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                supervisorApprovalResponse.status.flag = ProcessStatus.failed;
                supervisorApprovalResponse.status.code = APIStatus.exception;
                supervisorApprovalResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("SupervisorApproval/getEmployeeData", _employeeDataRequest.ToString(), ex.Message, null);

            }
            return supervisorApprovalResponse;
        }             
        public SupervisorApprovalResponse AddSupervisorApproval(SupervisorApprovalRequest _supervisorApprovalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SupervisorApprovalResponse supervisorApprovalResponse = new SupervisorApprovalResponse();           
            try
            {
              
                int supervisor_approval_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 87 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                   
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 87");
                   
                _CMD.Add("insert into SUPERVISOR_APPROVAL_DATA(FIRM_ID,SUPERVISOR_APPROVAL_ID,SUPERVISOR_ID,PROPOSAL_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _supervisorApprovalRequest.FIRM_ID + "," + supervisor_approval_id + "," + _supervisorApprovalRequest.SUPERVISOR_ID + ",'" + _supervisorApprovalRequest.PROPOSAL_ID + "'," + _supervisorApprovalRequest.STATUS_ID + ",'" + _supervisorApprovalRequest.ENTERED_BY + "',sysdate)");                  
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {

                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add("firmId", _supervisorApprovalRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 2);
                    dynamicParameters.Add("branchId", _supervisorApprovalRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                    dynamicParameters.Add("proposalId", _supervisorApprovalRequest.PROPOSAL_ID, DbType.String, ParameterDirection.Input, 16);
                    dynamicParameters.Add("userId", _supervisorApprovalRequest.ENTERED_BY, DbType.String, ParameterDirection.Input, 35);
                    dynamicParameters.Add("applicationId", null, DbType.Int32, ParameterDirection.Output, 8);
                    dynamicParameters.Add("retFlag", null, DbType.Int32, ParameterDirection.Output, 8);
                    dynamicParameters.Add("doFlag", null, DbType.Int32, ParameterDirection.Output, 8);
                    dynamicParameters.Add("message", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("ProposalConfirm", DbConnectionHandler.SQLMode.StoredProcedure, dynamicParameters);
                    
                    supervisorApprovalResponse.status.code = APIStatus.success;
                    supervisorApprovalResponse.status.message = "Success";
                    supervisorApprovalResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    supervisorApprovalResponse.status.code = APIStatus.failed;
                    supervisorApprovalResponse.status.message = "Insertion Failed";
                    supervisorApprovalResponse.status.flag = ProcessStatus.failed;
                }               
            }
            catch (Exception ex)
            {
                supervisorApprovalResponse.status.flag = ProcessStatus.failed;
                supervisorApprovalResponse.status.code = APIStatus.exception;
                supervisorApprovalResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("SupervisorApproval", _supervisorApprovalRequest.ToString(), ex.Message, null);
            }
            return supervisorApprovalResponse;
        }      
    }
}
