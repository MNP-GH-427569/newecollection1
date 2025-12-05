using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class LoanClosureManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanClosureResponse LoanClosureRequestPost(LoanClosureRequest request)
        {
            LoanClosureResponse response = new LoanClosureResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                int productid = objDbConnectionHandler.GetRecord<int>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", request.FirmID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", productid, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", request.LOAN_ID, DbType.String, ParameterDirection.Input, 25);
                param1.Add("TransId", request.TRANS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("TransDt", request.TRANS_DATE, DbType.DateTime, ParameterDirection.Input);
                param1.Add("TransAmt", request.TRANS_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("EnteredBy", request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Remark_id", request.REMARKS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("remark_Text", request.REMARKS_TEXT, DbType.String, ParameterDirection.Input, 500);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_closure_Request", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                response.outputMessage = strings;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosure/LoanClosureRequestPost", request.ToString(), ex.Message, null);

            }
            return response;
        }
        public LoanClosureGetResponse LoanClosureRequestGet(LoanClosureGetRequest request)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClosureGetResponse response = new LoanClosureGetResponse();

            LoansManager loansManager = new LoansManager();
            try
            {

                string query = "select distinct t1.trans_id,t1.branch_id,t1.firm_id,t1.collection_amount,t1.receipt_date,t1.RECEIPT_NUMBER ,t1.instrument_reference_no,p.payment_mode,  sm.account_name account_type from loan_closure t1 left outer join subsidary_transaction s on t1.trans_id=s.trans_id left outer join subsidary_master sm on s.account_no=sm.account_no ,loan_master t2,payment_mode p  where t1.loan_id = t2.loan_id and p.payment_mode_id=t1.instrument_id  and t1.status_id = 1 and t2.loan_status = 1 and t1.collection_status in (2) and t1.loan_id = " + request.Loan_ID + " and t1.firm_id = " + request.FIRM_ID + " and t1.product_id = " + request.Product_ID + " and t1.branch_id = " + request.BRANCH_ID + "";

                List<LoanClosureProperties> collList = objDbConnectionHandler.GetRecords<LoanClosureProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (collList.Count() > 0)
                {
                    response.loanClosureData = collList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosure/getClosureData", request.ToString(), ex.Message, null);

            }
            return response;
        }
        public LoanClosureApprovalResponse LoanClosureApprovalRequest(LoanClosureApprovalRequest request)
        {
            LoanClosureApprovalResponse response = new LoanClosureApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                int productid = objDbConnectionHandler.GetRecord<int>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                param1.Add("FirmID", request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", productid, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", request.LOAN_ID, DbType.String, ParameterDirection.Input, 25);
                param1.Add("ReqID", request.REQ_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("ApproveStatus", request.APPROVE_STATUS, DbType.Int32, ParameterDirection.Input);
                param1.Add("EnteredBy", request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Approved_remark_id", request.APPROVED_REMARK_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("Approved_remark_Text", request.APPROVED_REMARKS_TEXT, DbType.String, ParameterDirection.Input, 500);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_closure_approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                response.outputMessage = strings;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosure/LoanClosureApprovalPost", request.ToString(), ex.Message, null);

            }
            return response;
        }
        public LoanClosureApprovalGetResponse GetLoanClosureApprovalGet(LoanClosureApprovalGetRequest request)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClosureApprovalGetResponse response = new LoanClosureApprovalGetResponse();
            string qry = string.Empty;
            LoansManager loansManager = new LoansManager();
            try
            {
                List<string> branch = objDbConnectionHandler.GetRecords<string>("select branch_id from table(fn_userbranches('" + request.UserId + "','" + request.FunctionID + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (branch.Count > 0)
                {
                    qry = "and t.branch_id in (select branch_id from table(fn_userbranches('" + request.UserId + "','" + request.FunctionID + "')))";
                }
                // string query = "select request_id,t2.branch_name as branch,loan_id,trans_id,amount,remark_id ,remark_text  from Loan_Collection_Reversal t,branch_master t2 where t.branch_id = t2.branch_id and status=2 and product_id=" + _collRequestDataRequest.Product_ID + " and t.Firm_ID=" + _collRequestDataRequest.FIRM_ID + " " + qry + "";
                string query = " select t.request_id,t2.branch_name as branch,t.loan_id, t.trans_id, t.amount, t.remark_id,t.remark_text,t3.instrument_reference_no, t4.payment_mode , t3.receipt_number from LOAN_CLOSURE t, branch_master t2, loan_collection_master t3,payment_mode  t4   where t.branch_id = t2.branch_id and t.trans_id = t3.trans_id and t3.instrument_id = t4.payment_mode_id and t.status = 2 and t.product_id=" + request.Product_ID + " and t.Firm_ID=" + request.FIRM_ID + " " + qry + "";
                List<CollRequestDataProperties> collreqList = objDbConnectionHandler.GetRecords<CollRequestDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (collreqList.Count() > 0)
                {
                    response.collReqDataList = collreqList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosure/getLoanClosureApprovalGet", request.ToString(), ex.Message, null);

            }
            return response;
        }
    }
}
