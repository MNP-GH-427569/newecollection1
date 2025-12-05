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
    public class MISReportManager
    {
       
        public LoanCollectionResponse GetLoanCollStateList(DateRequest _dateRequest)
        {
            LoanCollectionResponse loanCollectionResponse = new LoanCollectionResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string query = string.Empty;             
                query = "select distinct t1.state_id,t2.STATE_NAME,count(t.loan_id) as LOAN_COUNT,sum(t.collection_amount) as COLL_AMT from loan_collection_master t, branch_master t1, state_master t2 " +
                    "where t.branch_id = t1.branch_id and t.firm_id = " + _dateRequest.FIRM_ID + " and t.product_id = " + _dateRequest.PRODUCT_ID + " and t1.state_id = t2.state_id and t.receipt_date >= to_date('" + _dateRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and t.receipt_date <= to_date('" + _dateRequest.TO_DT.ToShortDateString() + "', 'MM-dd-yyyy') group by t2.state_name,t1.state_id order by t2.state_name";
                List<LoanStateCollProperties> loanCollStateList = objDbConnectionHandler.GetRecords<LoanStateCollProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanCollStateList.Count() > 0)
                {
                    loanCollectionResponse.loanCollStateList = loanCollStateList;
                    loanCollectionResponse.status.code = APIStatus.success;
                    loanCollectionResponse.status.message = "Success";
                    loanCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanCollectionResponse.status.code = APIStatus.no_Data_Found;
                    loanCollectionResponse.status.message = "No Data Found";
                    loanCollectionResponse.status.flag = ProcessStatus.success;
                }               
            }
            catch (Exception ex)
            {
                loanCollectionResponse.status.flag = ProcessStatus.failed;
                loanCollectionResponse.status.code = APIStatus.exception;
                loanCollectionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MISReports/getLoanCollStateList", _dateRequest.ToString(), ex.Message, null);

            }
            return loanCollectionResponse;
        }
        public LoanCollectionResponse GetLoanCollBranchList(DateRequest _dateRequest,int stateID)
        {
            LoanCollectionResponse loanCollectionResponse = new LoanCollectionResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select distinct t.branch_id,t1.branch_name,count(t.loan_id) as LOAN_COUNT,sum(t.collection_amount) as COLL_AMT from loan_collection_master t, branch_master t1 " +
                    "where t.branch_id = t1.branch_id and t1.state_id = " + stateID + " and t.firm_id = " + _dateRequest.FIRM_ID + " and t.product_id = " + _dateRequest.PRODUCT_ID + " and t.receipt_date >= to_date('" + _dateRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and t.receipt_date <= to_date('" + _dateRequest.TO_DT.ToShortDateString() + "', 'MM-dd-yyyy') group by t1.branch_name,t.branch_id order by t1.branch_name";
                List<LoanBranchCollProperties> loanCollBranchList = objDbConnectionHandler.GetRecords<LoanBranchCollProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanCollBranchList.Count() > 0)
                {
                    loanCollectionResponse.loanCollBranchList = loanCollBranchList;
                    loanCollectionResponse.status.code = APIStatus.success;
                    loanCollectionResponse.status.message = "Success";
                    loanCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanCollectionResponse.status.code = APIStatus.no_Data_Found;
                    loanCollectionResponse.status.message = "No Data Found";
                    loanCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanCollectionResponse.status.flag = ProcessStatus.failed;
                loanCollectionResponse.status.code = APIStatus.exception;
                loanCollectionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MISReports/getLoanCollBranchList", _dateRequest.ToString(), ex.Message, null);

            }
            return loanCollectionResponse;
        }
        public LoanCollectionResponse GetLoanCollList(DateRequest _dateRequest, int branchID)
        {
            LoanCollectionResponse loanCollectionResponse = new LoanCollectionResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t.loan_id,t2.first_name as customer_name,to_date(t1.loan_date) as loan_date,to_date(t.receipt_date) as receipt_date,t1.loan_amount,t.collection_amount,t.entered_by as collected_by,0 as current_due from loan_collection_master t,loan_master t1," +
                    "customer t2 where t.loan_id = t1.loan_id and t1.customer_id = t2.cust_id " +
                    "and t.branch_id = " + branchID + " and t.receipt_date >= to_date('" + _dateRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and t.receipt_date <= to_date('" + _dateRequest.TO_DT.ToShortDateString() + "', 'MM-dd-yyyy') order by t.loan_id";
                List<LoanCollectionProperties> loanCollList = objDbConnectionHandler.GetRecords<LoanCollectionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanCollList.Count() > 0)
                {
                    loanCollectionResponse.loanCollList = loanCollList;
                    loanCollectionResponse.status.code = APIStatus.success;
                    loanCollectionResponse.status.message = "Success";
                    loanCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanCollectionResponse.status.code = APIStatus.no_Data_Found;
                    loanCollectionResponse.status.message = "No Data Found";
                    loanCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanCollectionResponse.status.flag = ProcessStatus.failed;
                loanCollectionResponse.status.code = APIStatus.exception;
                loanCollectionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MISReports/getLoanCollList", _dateRequest.ToString(), ex.Message, null);

            }
            return loanCollectionResponse;
        }
    }
}
