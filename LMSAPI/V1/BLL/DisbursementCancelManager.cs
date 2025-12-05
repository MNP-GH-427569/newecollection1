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
    public class DisbursementCancelManager
    {
        public DisbursementCancelResponse DisbursementCancel(DisbursementCancelRequest disbursementCancelRequest)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            DisbursementCancelResponse disbursementCancelResponse = new DisbursementCancelResponse();
            try
            {
                string[] loanDetails = disbursementCancelRequest.inputdata.Split('^');
                if (loanDetails[0] == "1" )
                {
                    int already_cancel_count1 = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOANCANCELLATION_REQUEST where loan_id='" + disbursementCancelRequest.LoanId + "' and STATUS_ID= 2 ", DbConnectionHandler.SQLMode.Query, null);
                    if (already_cancel_count1 > 0)
                    {
                        disbursementCancelResponse.outputMessage = "Alert";
                        disbursementCancelResponse.status.code = APIStatus.alert;
                        disbursementCancelResponse.status.message = "The Loan cancellation is already requested,you can approve the same";
                        disbursementCancelResponse.status.flag = ProcessStatus.failed;
                        return disbursementCancelResponse;
                    }
                }
                if (loanDetails[0] == "2" || loanDetails[0] == "3")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from LOANCANCELLATION_REQUEST where loan_id='" + disbursementCancelRequest.LoanId+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == disbursementCancelRequest.EnteredBy)
                    {
                        disbursementCancelResponse.status.message = "Maker and Author should not be same";
                        disbursementCancelResponse.status.flag = ProcessStatus.failed;
                        disbursementCancelResponse.status.code = APIStatus.alert;
                        return disbursementCancelResponse;
                    }
                }
                string input_data = disbursementCancelRequest.inputdata ;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", disbursementCancelRequest.FirmId, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", disbursementCancelRequest.BranchId, DbType.Int32, ParameterDirection.Input);
                param1.Add("ModuleID", disbursementCancelRequest.ModuleId, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", disbursementCancelRequest.inputdata, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", disbursementCancelRequest.EnteredBy, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("loan_cancellation", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                 string strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    #region RefundDtls
                    if (loanDetails[0] == "1")
                    {
                        
                        if (disbursementCancelRequest.LoanCancellationRefundList!=null)
                        {
                            List<string> CMD = new List<string>();
                            CMD.Clear();
                            // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_CANCELLATIONREFUNDDTL_HIS select * from LOAN_CANCELLATION_REFUND_DTL where loan_id ='" + disbursementCancelRequest.LoanId + "' ");
                            CMD.Add("DELETE from LOAN_CANCELLATION_REFUND_DTL where loan_id ='" + disbursementCancelRequest.LoanId + "'");
                          
                            for (int i = 0; i < disbursementCancelRequest.LoanCancellationRefundList.Count(); i++)
                            {
                                CMD.Add("insert into LOAN_CANCELLATION_REFUND_DTL(loan_id " +
                                                                                  " ,product_id               " +
                                                                                  " ,firm_id                  " +
                                                                                  " ,branch_id                " +
                                                                                  " ,cancellation_id          " +
                                                                                  " ,charge_id                " +
                                                                                  " ,charge_name              " +
                                                                                  " ,TotalDues                " +
                                                                                  " ,TotalAllocatedAmount     " +
                                                                                  " ,AdjustedByOtherPayables  " +
                                                                                  " ,IncomeBooking            " +
                                                                                  " ,IncomeAmount             " +
                                                                                  " ,RefundAmount             " +
                                                                                  " ,AmountTobeCollected      " +
                                                                                  " ,AppliedIncome            " +
                                                                                  " ,enter_date                 " +
                                                                                  " ,enter_by                  )" +
                                                                         "values('" + disbursementCancelRequest.LoanId + "','" +
                                                                                   disbursementCancelRequest.productId + "','" +
                                                                                   disbursementCancelRequest.FirmId + "','" +
                                                                                   disbursementCancelRequest.BranchId + "','" +
                                                                                   custDetails[1] + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].ChargeId + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].ChargeName + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].TotalDues + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].TotalAllocatedAmount + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].AdjustedByOtherPayables + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].IncomeBooking + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].IncomeAmount + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].RefundAmount + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].AmountTobeCollected + "','" +
                                                                                   disbursementCancelRequest.LoanCancellationRefundList[i].AppliedIncome + "'," +
                                                                                   "sysdate '" +
                                                                                   disbursementCancelRequest.EnteredBy + "')");
                            }


                            int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        }
                            
                    }
                    strings = custDetails[0];
                    string condition = custDetails[1];
                    #endregion
                    if(condition=="0")
                    {
                        disbursementCancelResponse.outputMessage = "Alert";
                        disbursementCancelResponse.status.code = APIStatus.alert;
                    }
                    if (condition == "1")
                    {
                        disbursementCancelResponse.outputMessage = "Success";
                        disbursementCancelResponse.status.code = APIStatus.success;
                    }
                    if (condition == "2")
                    {
                        disbursementCancelResponse.outputMessage = "Failed";
                        disbursementCancelResponse.status.code = APIStatus.failed;
                    }

                    
                    disbursementCancelResponse.status.message = strings;
                    disbursementCancelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementCancelResponse.outputMessage = "Failed";
                    disbursementCancelResponse.status.code = APIStatus.exception;
                    disbursementCancelResponse.status.message = strings;
                    disbursementCancelResponse.status.flag = ProcessStatus.success;
                }

                return disbursementCancelResponse;
            }
            catch (Exception ex)
            {

               // disbursementCancelResponse.outputMessage ="Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DisbursementCancel/Cancel", disbursementCancelRequest.ToString(), ex.Message.ToString(), null);
                disbursementCancelResponse.status.message = "Internal Server Error";

                return disbursementCancelResponse;
            }
        }
        public DisbursementCancelGetResponse DisbursementCancelGetData(DisbursementCancelGetRequest disbursementCancelGetRequest)
        {
            DisbursementCancelGetResponse disbursementCancelGetResponse = new DisbursementCancelGetResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select loan_id " +
                         " ,to_char(value_date,'dd/MM/yyyy') VALUE_DATE " +
                         " ,customer_id    CUSTOMER_ID" +
                         " ,customer_name  CUSTOMER_NAME" +
                         " ,ApplicationId  APPLICATION_ID" +
                         " ,loan_amount    LOAN_AMOUNT" +
                         " ,to_char(loan_date,'dd/MM/yyyy')      LOAN_DATE" +
                         " ,disbursementId " +
                         " ,disbursement_amount DISBURSED_AMOUNT" +
                         " ,cancellation_type  cancellation_type" +
                         " ,reason            REASON_FOR_CANCEL" +
                         " ,remarks           REMARKS" +
                         " ,status_id " +
                        " , REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , to_char(REQUESTED_ON,'dd/MM/yyyy') REQUESTED_ON " +
                        " , nvl(CANCELLATION_CHARGE,0)  CancellationCharge "+
                        " , nvl(INTEREST_AMOUNT,0)  InterestAmount"+
                         " From LOANCANCELLATION_REQUEST where  loan_id ='" + disbursementCancelGetRequest.LoanId +"' and status_id =2 " ;
                List<DisbursementCancelGetProperties> DisbursementCancelList = objDbConnectionHandler.GetRecords<DisbursementCancelGetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (DisbursementCancelList.Count() > 0)
                {
                    disbursementCancelGetResponse.DisbursementCancelList = DisbursementCancelList;
                    disbursementCancelGetResponse.status.code = APIStatus.success;
                    disbursementCancelGetResponse.status.message = "Success";
                    disbursementCancelGetResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementCancelGetResponse.status.code = APIStatus.no_Data_Found;
                    disbursementCancelGetResponse.status.message = "No Data Found";
                    disbursementCancelGetResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursementCancelGetResponse.status.flag = ProcessStatus.failed;
                disbursementCancelGetResponse.status.code = APIStatus.exception;
                disbursementCancelGetResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DisbursementCancel/DisbursementCancelGetData", disbursementCancelGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return disbursementCancelGetResponse;
        }
        public LoanCancellationRefundGetResponse getLoanCancelRefundDetails(LoanCancellationRefundGetRequest request)
        {
            LoanCancellationRefundGetResponse LoanCancelRefundDetailsResponse = new LoanCancellationRefundGetResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from Table(loancancellationrefund_charges(" + request.FIRM_ID + ", " + request.BranchID + "," + request.Product_ID + ",'" + request.InputData + "'))";
                List<LoanCancellationRefundProperties> LoanCancellationRefundList = objDbConnectionHandler.GetRecords<LoanCancellationRefundProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (LoanCancellationRefundList.Count() > 0)
                {
                    LoanCancelRefundDetailsResponse.LoanCancellationRefundList = LoanCancellationRefundList;
                    LoanCancelRefundDetailsResponse.status.code = APIStatus.success;
                    LoanCancelRefundDetailsResponse.status.message = "Success";
                    LoanCancelRefundDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    LoanCancelRefundDetailsResponse.status.code = APIStatus.no_Data_Found;
                    LoanCancelRefundDetailsResponse.status.message = "No Data Found";
                    LoanCancelRefundDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                LoanCancelRefundDetailsResponse.status.flag = ProcessStatus.failed;
                LoanCancelRefundDetailsResponse.status.code = APIStatus.exception;
                LoanCancelRefundDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DisbursementCancel/getLoanCancelRefundDetails", request.ToString(), ex.Message.ToString(), null);

            }
            return LoanCancelRefundDetailsResponse;
        }
        public LoanCancellationRefundGetResponse getLoanCancelRefundDetailsForApproval(LoanCancellationRefundGetRequest request)
        {
            LoanCancellationRefundGetResponse LoanCancelRefundDetailsResponse = new LoanCancellationRefundGetResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from LOAN_CANCELLATION_REFUND_DTL where loan_id ='" + request.InputData + "'";
                List<LoanCancellationRefundProperties> LoanCancellationRefundList = objDbConnectionHandler.GetRecords<LoanCancellationRefundProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (LoanCancellationRefundList.Count() > 0)
                {
                    LoanCancelRefundDetailsResponse.LoanCancellationRefundList = LoanCancellationRefundList;
                    LoanCancelRefundDetailsResponse.status.code = APIStatus.success;
                    LoanCancelRefundDetailsResponse.status.message = "Success";
                    LoanCancelRefundDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    LoanCancelRefundDetailsResponse.status.code = APIStatus.no_Data_Found;
                    LoanCancelRefundDetailsResponse.status.message = "No Data Found";
                    LoanCancelRefundDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                LoanCancelRefundDetailsResponse.status.flag = ProcessStatus.failed;
                LoanCancelRefundDetailsResponse.status.code = APIStatus.exception;
                LoanCancelRefundDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DisbursementCancel/getLoanCancelRefundDetailsForApproval", request.ToString(), ex.Message.ToString(), null);

            }
            return LoanCancelRefundDetailsResponse;
        }

        public getLCRApprovalDtlResponse getLoanCancelRefundApprovalDtl(getLCRApprovalDtlRequest request)
        {
            getLCRApprovalDtlResponse LoanCancelRResponse = new getLCRApprovalDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t.loan_id," +
                    "t.VALUE_DATE," +
                    "t.CUSTOMER_ID," +
                    "t.CUSTOMER_NAME," +
                    "t.APPLICATIONID," +
                    "t.LOAN_AMOUNT," +
                    "t.LOAN_DATE," +
                    "t.DISBURSEMENTID," +
                    "t.DISBURSEMENT_AMOUNT," +
                    "t.CANCELLATION_TYPE," +
                    "t.REASON," +
                    "t.REMARKS," +
                    "t.STATUS_ID," +
                    "t.REQUESTED_BY||'/'||fn_Get_UserDtl(REQUESTED_BY,'EMPNAME') REQUESTED_BY," +
                    "t.REQUESTED_ON," + "t.APPROVED_BY||'/'||fn_Get_UserDtl(APPROVED_BY,'EMPNAME') APPROVED_BY," +
                    "t.APPROVED_ON," +
                    "t.LOAN_CANCELLATION_ID," +
                    "t.FIRMID," +
                    "t.PRODUCTID," +
                    "t.CANCELLATION_CHARGE," +
                    "t.INTEREST_AMOUNT" +
                    " from LOANCANCELLATION_REQUEST t where t.loan_id like '%" + request.loan_id + "%'and t.status_id = 1";
                List<LCRProperties> LCRList = objDbConnectionHandler.GetRecords<LCRProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (LCRList.Count() > 0)
                {
                    LoanCancelRResponse.LCRList = LCRList;
                    LoanCancelRResponse.status.code = APIStatus.success;
                    LoanCancelRResponse.status.message = "Success";
                    LoanCancelRResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    LoanCancelRResponse.status.code = APIStatus.no_Data_Found;
                    LoanCancelRResponse.status.message = "No Data Found";
                    LoanCancelRResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                LoanCancelRResponse.status.flag = ProcessStatus.failed;
                LoanCancelRResponse.status.code = APIStatus.exception;
                LoanCancelRResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DisbursementCancel/getLoanCancelRefundApprovalDtl", request.ToString(), ex.Message.ToString(), null);

            }
            return LoanCancelRResponse;
        }


    }
}

