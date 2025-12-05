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
    public class CollReversalApprovalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CollRequestDataResponse GetCollectionReqData(CollRequestDataRequest _collRequestDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CollRequestDataResponse collRequestDataResponse = new CollRequestDataResponse();
            string qry = string.Empty;
            LoansManager loansManager = new LoansManager();
            try
            {
                List<string> branch = objDbConnectionHandler.GetRecords<string>("select branch_id from table(fn_userbranches('" + _collRequestDataRequest.UserId + "','" + _collRequestDataRequest.FunctionID + "'))", DbConnectionHandler.SQLMode.Query, null);
                //string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + loanSearchRequest.SEARCH_DATA + "'", DbConnectionHandler.SQLMode.Query, null);
                if (branch.Count > 0)
                {
                    qry = "and t.branch_id in (select branch_id from table(fn_userbranches('" + _collRequestDataRequest.UserId + "','" + _collRequestDataRequest.FunctionID + "')))";
                }
                // string query = "select request_id,t2.branch_name as branch,loan_id,trans_id,amount,remark_id ,remark_text  from Loan_Collection_Reversal t,branch_master t2 where t.branch_id = t2.branch_id and status=2 and product_id=" + _collRequestDataRequest.Product_ID + " and t.Firm_ID=" + _collRequestDataRequest.FIRM_ID + " " + qry + "";
                // string query = " select t.request_id,t2.branch_name as branch,t.loan_id, t.trans_id, t.amount, t.remark_id,t.remark_text,t3.instrument_reference_no, t4.payment_mode , t3.receipt_number from Loan_Collection_Reversal t, branch_master t2, loan_collection_master t3,payment_mode  t4   where t.branch_id = t2.branch_id and t.trans_id = t3.trans_id and t3.instrument_id = t4.payment_mode_id and t.status = 2 and t.Firm_ID=" + _collRequestDataRequest.FIRM_ID + " " + qry + "";
                //string query = "select t.request_id, " +
                //               " t2.branch_name as branch, " +
                //               " t.loan_id, " +
                //               " t.trans_id, " +
                //               " t.amount, " +
                //               " t.remark_id, " +
                //               " t.remark_text, " +
                //               " t3.instrument_reference_no, " +
                //               " t4.payment_mode, " +
                //               " t3.receipt_number " +
                //               " from Loan_Collection_Reversal t, " +
                //               " branch_master            t2, " +
                //               " loan_collection_master t3, " +
                //               " payment_mode             t4 " +
                //               " where t.branch_id = t2.branch_id " +
                //               " and t.firm_id = t2.firm_id " +


                //               " and t.loan_id = t3.loan_id " +
                //               " and t.trans_id = t3.trans_id " +
                //               " and t.product_id = t3.product_id " +


                //               " and t3.instrument_id = t4.payment_mode_id " +
                //               " and t3.product_id = t4.product_id " +
                //               " and t3.firm_id = t4.firm_id " +


                //               " and t.status = 2 " +
                //               " and t.Firm_ID = " + _collRequestDataRequest.FIRM_ID + qry + " order by t.requested_on" ;
                string query = " select t.request_id, " +
                              " t2.branch_name as branch, " +
                              " t.loan_id, " +
                              " t.trans_id, " +
                              " t.amount, " +
                              " t.REQUESTED_BY, " +
                              " fn_Get_UserDtl(t.REQUESTED_BY,'EMPNAME') REQUESTED_NAME, " +
                              " t.remark_id, " +
                              " t.remark_text, " +
                              " t3.instrument_reference_no, " +
                              " t4.payment_mode, " +
                              " t3.receipt_number, sm.account_name account_type " +
                              " from Loan_Collection_Reversal t left join branch_master t2 " +
                              " on t.branch_id = t2.branch_id and t.firm_id = t2.firm_id " +
                              " left join loan_collection_master t3 on t.loan_id = t3.loan_id " +
                              " and t.trans_id = t3.trans_id " +
                              " and t.product_id = t3.product_id " +
                              " left join payment_mode t4 " +
                              " on t3.instrument_id = t4.payment_mode_id " +
                              " and t3.product_id = t4.product_id " +
                              " and t3.firm_id = t4.firm_id " +
                              " left join subsidary_master sm " +
                              " on t4.ledger_id = sm.PARENT_ACC " +
                              " and t3.subaccount_no = sm.ACCOUNT_NO " +
                              " and t3.firm_id = sm.FIRM_ID " +
                              " and t3.branch_id = sm.BRANCH_ID " +
                              "  where " +
                              " t.status = 2 " +
                              " and t.Firm_ID = " + _collRequestDataRequest.FIRM_ID +
                              " order by t.requested_on";

                List<CollRequestDataProperties> collreqList = objDbConnectionHandler.GetRecords<CollRequestDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (collreqList.Count() > 0)
                {
                    collRequestDataResponse.collReqDataList = collreqList;
                    collRequestDataResponse.status.code = APIStatus.success;
                    collRequestDataResponse.status.message = "Success";
                    collRequestDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collRequestDataResponse.status.code = APIStatus.no_Data_Found;
                    collRequestDataResponse.status.message = "No Data Found";
                    collRequestDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collRequestDataResponse.status.flag = ProcessStatus.failed;
                collRequestDataResponse.status.code = APIStatus.exception;
                collRequestDataResponse.status.message = "Internal Server Error";
                string errorcode =objDbConnectionHandler.InsertErrorLog("CollReversalApproval/getCollRequestData", _collRequestDataRequest.ToString(), ex.Message.ToString(), null);
            }
            return collRequestDataResponse;
        }
        public CollectionReversalResponse CollectionReversalApproval(CollReversalApprovalRequest _collReversalApprovalRequest)
        {
            CollectionReversalResponse collectionReversalResponse = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = "select nvl(REQUESTED_BY,'0') from loan_collection_reversal where loan_id='" + _collReversalApprovalRequest.LOAN_ID + "' and REQUEST_ID ='"+_collReversalApprovalRequest.REQ_ID +"'";
            object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
            if (enterby.ToString() == _collReversalApprovalRequest.ENTERED_BY)
            {
                collectionReversalResponse.status.message = "Maker and Author should not be same";
                collectionReversalResponse.status.flag = ProcessStatus.failed;
                return collectionReversalResponse;
            }
            try
            {

                string strings;
                DynamicParameters param1 = new DynamicParameters();
                int productid = objDbConnectionHandler.GetRecord<int>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _collReversalApprovalRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                param1.Add("FirmID", _collReversalApprovalRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", _collReversalApprovalRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", productid, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", _collReversalApprovalRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("ReqID", _collReversalApprovalRequest.REQ_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("ApproveStatus", _collReversalApprovalRequest.APPROVE_STATUS, DbType.Int32, ParameterDirection.Input);
                param1.Add("EnteredBy", _collReversalApprovalRequest.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Approved_remark_id", _collReversalApprovalRequest.APPROVED_REMARK_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("Approved_remark_Text", _collReversalApprovalRequest.APPROVED_REMARKS_TEXT, DbType.String, ParameterDirection.Input, 500);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_coll_Reversal_approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                collectionReversalResponse.outputMessage = strings;
                collectionReversalResponse.status.code = APIStatus.success;
                collectionReversalResponse.status.message = "Success";
                collectionReversalResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                collectionReversalResponse.status.flag = ProcessStatus.failed;
                collectionReversalResponse.status.code = APIStatus.exception;
                collectionReversalResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CollReversalApproval", _collReversalApprovalRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionReversalResponse;
        }
    }
}
