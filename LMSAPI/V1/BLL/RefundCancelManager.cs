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
    public class RefundCancelManager
    {
        DataAccessLibrary.DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public GetLoanDetailsForRefundCancelResponse GetLoansForRefundCancel(GetLoanDetailsForRefundCancelRequest _Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetLoanDetailsForRefundCancelResponse Response = new GetLoanDetailsForRefundCancelResponse();
            string query = string.Empty;
            try
            {
                if (_Request.flag == 1)
                {
                    query = "select m.loan_id,m.refund_id,m.refund_id||'-'||m.requested_amount descr from loan_refund_dtl m where m.loan_id='" + _Request.loanno + "' and m.status=1";
                }
                else
                {
                    query = "select m.loan_id,m.refund_id,ml.customer_name,ml.loan_amount,ml.loan_date,case ml.loan_status when 1 then 'Active' when 0 then 'Settled' end loanstatus,m.requested_amount refund_amount,pm.payment_mode,bm.bank_name, m.customer_acc_no,mn.ifsc,atp.bank_account_type account_type," +
                        " mn.cust_name_bank beneficiaryname,m.utr_number,ml.customer_id,ppm.product_name product,m.instrument_date paymentdate,mn.bank_id bankid,pm.payment_mode_id paymodeid  from loan_refund_dtl m,loan_master ml,payment_mode pm,bank_master bm,customer_bank_dtl mn,product_master ppm,los_bankaccount_type atp where m.loan_id = '" + _Request.loanno + "' and m.loan_id = ml.loan_id " +
                        " and m.payment_mode = pm.payment_mode_id and ml.product_id=pm.product_id and m.customer_bank_id = bm.bank_id and m.customer_acc_no = mn.account_number and bm.bank_id=mn.bank_id and m.status = 1 and m.refund_id='" + _Request.refundid + "' and ml.product_id=ppm.product_id and mn.account_type=atp.type_id";
                }
                List<GetLoanDetailsForRefundCancelProperties> List = objDbConnectionHandler.GetRecords<GetLoanDetailsForRefundCancelProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (List.Count() > 0)
                {
                    Response.loanlist = List;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("RefundCancel", _Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }
        public RefundCancelResponse RefundCancelRequest(RefundCancelRequest request)
        {
            RefundCancelResponse response = new RefundCancelResponse();
            try
            {
                RefundCancelDocProperties objRequest = new RefundCancelDocProperties();
                List<RefundCancelDocProperties> refundDocument = new List<RefundCancelDocProperties>();
                GeneralDataManager generalDataManager = new GeneralDataManager();
                OracleDocManger docManger = new OracleDocManger();
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                List<string> cmd = new List<string>();

                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*)  from LOAN_REFUND_CANCEL_DTL t where t.loan_id='" + request.LoanId + "' and t.status=1 and t.refund_id='" + request.Refund_Id + "' ", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Already Refund Cancel Requested.";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }

                DynamicParameters param1 = new DynamicParameters();
                param1.Add("BranchId", request.Branch_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("FirmId", request.Firm_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", request.LoanId, DbType.String, ParameterDirection.Input, 25);
                param1.Add("RefundAmt", request.Refund_Amount, DbType.Decimal, ParameterDirection.Input, 200);
                param1.Add("RefundId", request.Refund_Id, DbType.Decimal, ParameterDirection.Input, 200);
                param1.Add("PaymentMode", request.Paymentmode, DbType.Int32, ParameterDirection.Input, 10);
                param1.Add("Remarks", request.Remarks, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("EnteredBy", request.EnterBy, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Cust_bank_ID", request.Customer_BankId, DbType.String, ParameterDirection.Input, 20);
                param1.Add("Cust_Acc_No", request.Customer_Acc_No, DbType.String, ParameterDirection.Input, 20);
                param1.Add("Utrno", request.Utr_No, DbType.String, ParameterDirection.Input, 20);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 2000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_Loan_Refund_Cancel_Req", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                int status = param1.Get<int>("Status");
                int refund_id = 0;
                if (status == 1)
                {
                    refund_id = Convert.ToInt32(param1.Get<string>("OutputMessage"));

                    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    List<string> CMD = new List<string>();
                    if (request.attachement != null)
                    {
                        //try
                        //{
                        objRequest.Data = Convert.FromBase64String(request.attachement);
                        //}
                        //catch (Exception e)
                        //{
                        //    string xx = e.Message;
                        //    response.status.code = APIStatus.invalidParameterValue;
                        //    response.status.message = "Please provide a valid document format";
                        //    response.status.flag = ProcessStatus.success;
                        //    return response;
                        //}

                        int documentNo = int.Parse(request.Product_ID.ToString() + generalDataManager.GetKeyValue(1, 0, 2, 145, request.Product_ID));
                        objDbConnectionHandler.ExecuteNonQuery("update LOAN_REFUND_CANCEL_DTL set ATTACHMENTNAME='" + request.attachementName + "' ,  ATTACHMENT_TYPE ='" + request.attachement_type + "' , DOC_ID = '" + documentNo + "' where loan_id='" + request.LoanId + "' and refund_id =" + request.Refund_Id + " and request_id=" + refund_id + "", DbConnectionHandler.SQLMode.Query, null);
                        string query = generalDataManager.UpdateKeyValue(1, 0, 2, 145, request.Product_ID);
                        objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        objRequest.LoanID = request.LoanId;
                        objRequest.DocumentNo = documentNo;
                        objRequest.Extension = request.attachement_Ext;



                        refundDocument.Add(objRequest);

                        for (int k1 = 0; k1 < refundDocument.Count; k1++)
                        {
                            RefundCancelDocProperties refundDocumentMongo = refundDocument[k1];
                            if (Docflag == 0)
                            {
                                UpdateRefundCancelDocuments(1, refundDocumentMongo);
                            }

                        }

                    }

                    response.status.code = APIStatus.success;
                    response.status.message = "Request successfully completed";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {

                    response.status.code = APIStatus.failed;
                    response.status.message = param1.Get<string>("OutputMessage");
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("RefundCancel", request.ToString(), ex.Message.ToString(), null);
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }

        private int UpdateRefundCancelDocuments(int transactionType, RefundCancelDocProperties DocumentProperties)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    mongoDbConnectionHandler.Insert("LoanRefundCancel_Documents", DocumentProperties);
                }
                else
                {
                    mongoDbConnectionHandler.Update("LoanRefundCancel_Documents", DocumentProperties, "DocumentNo", DocumentProperties.DocumentNo);
                }
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;
        }

        public GetLoansForRefundCancelApprovalResponse GetLoansForRefundCancelApproval(GetLoansForRefundCancelApprovalRequest _Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetLoansForRefundCancelApprovalResponse Response = new GetLoansForRefundCancelApprovalResponse();
            List<GetLoansForRefundCancelApprovalProperties> List = new List<GetLoansForRefundCancelApprovalProperties>();
            RefundCancelDocProperties refdoc = new RefundCancelDocProperties();
            string query = string.Empty;
            try
            {
                if (_Request.flag == 1)
                {
                    query = "select n.loan_id ,n.request_id,n.refund_id ,n.refund_amount ,n.req_cancel_remarks,n.requested_by , n.req_date  " +
                        " from LOAN_REFUND_CANCEL_DTL n where n.status=1";
                    List = objDbConnectionHandler.GetRecords<GetLoansForRefundCancelApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                else
                {
                    query = "select n.*,ml.customer_name,ml.loan_amount,ml.loan_date,case ml.loan_status when 1 then 'Active' when 0 then 'Settled' end loanstatus,pm.payment_mode pay_mode,bm.bank_name,mn.ifsc,atp.bank_account_type account_type,mn.cust_name_bank beneficiaryname,n.attachment,ml.customer_id,rf.instrument_date paymentdate,ppm.product_name productname,  " +
                        "um.emp_name empname from LOAN_REFUND_CANCEL_DTL n,loan_master ml,payment_mode pm,bank_master bm,customer_bank_dtl mn,loan_refund_dtl rf,product_master  ppm,user_master   um,los_bankaccount_type atp where n.status=1 and n.loan_id='" + _Request.loanno + "' and n.request_id='" + _Request.reqcancelid + "' and ml.loan_id=n.loan_id " +
                        " and n.payment_mode=pm.payment_mode_id and n.customer_bank_id=bm.bank_id and n.customer_acc_no=mn.account_number and bm.bank_id=mn.bank_id and ml.product_id=pm.product_id and n.loan_id=rf.loan_id and n.refund_id=rf.refund_id and ppm.product_id=ml.product_id and n.requested_by=um.emp_code and ml.product_id=um.product_id and mn.account_type=atp.type_id";

                    List = objDbConnectionHandler.GetRecords<GetLoansForRefundCancelApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count() > 0)
                    {
                        if (List[0].attachment == null)
                        {
                            refdoc = GetRefundCancelDocs(List[0].doc_id);
                            if (refdoc == null)
                            {
                                List[0].attachment = null;
                                List[0].attachment_ext = null;
                            }
                            else
                            {
                                List[0].attachment = refdoc.Data;
                                List[0].attachment_ext = refdoc.Extension;
                            }
                        }

                    }

                }


                if (List.Count() > 0)
                {
                    Response.loanlists = List;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("RefundCancel", _Request.ToString(), ex.Message.ToString(), null);
            }
            return Response;
        }
        private RefundCancelDocProperties GetRefundCancelDocs(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            RefundCancelDocProperties refDocument = new RefundCancelDocProperties();
            try
            {
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    refDocument = mongoDbConnectionHandler.Select<RefundCancelDocProperties>("LoanRefundCancel_Documents", "DocumentNo", DocumentNo);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return refDocument;
        }
        public RefundCancelResponse RefundCancelApproval(RefundCancelApprovalRequest request)
        {
            RefundCancelResponse response = new RefundCancelResponse();
            try
            {
                string query = "select nvl(REQUESTED_BY, '0') from LOAN_REFUND_CANCEL_DTL where LOAN_ID ='" + request.LoanId + "' and request_id='" + request.Request_Id + "'  and refund_id='" + request.Refund_Id + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == request.EnterBy)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Maker and Author should not be same";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("LoanId", request.LoanId, DbType.String, ParameterDirection.Input, 25);
                param1.Add("RefundId", request.Refund_Id, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("EnteredBy", request.EnterBy, DbType.String, ParameterDirection.Input, 10);
                param1.Add("flag", request.flag, DbType.Int32, ParameterDirection.Input);
                param1.Add("CancelReqId", request.Request_Id, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("Approveremarks", request.Remarks, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("outputmessage", null, DbType.String, ParameterDirection.Output, 4000);
                param1.Add("status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_Loan_Refund_Cancel_Approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                int outMessage = param1.Get<int>("status");
                string outPutmsg = param1.Get<string>("outputmessage");
                if (outMessage == 1)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = param1.Get<string>("outputmessage").ToString();
                    response.status.flag = ProcessStatus.success;
                }
                else
                {

                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("RefundCancel", request.ToString(), ex.Message.ToString(), null);
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }
    }
}
