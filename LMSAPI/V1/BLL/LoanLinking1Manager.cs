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
    public class LoanLinking1Manager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanLinkingResponse Add1(LoanLinkingRequest request)
        {
            LoanLinkingResponse response = new LoanLinkingResponse();
            try
            {
                if(request.Flag==2)
                {
                    string[] data = request.LanLinking.Split("#");
                    
                    string query1 = "select nvl(enter_by,'0') from lan_linking_details where loan_account_number=" + data[4] + " and status_id = 2";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query1, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.userId)
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Maker and Author should not be same";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }
                

                int status;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmId", request.FirmId, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("ProductId", request.ProductId, DbType.Int32, ParameterDirection.Input);
                param1.Add("LanLinking", request.LanLinking, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("userId", request.userId, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("flag", request.Flag, DbType.Int32, ParameterDirection.Input);
                param1.Add("ErrorStatus", null, DbType.Int32, ParameterDirection.Output, 10);
                param1.Add("Returnmsg", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("LanLinkingDetailsEntryNew", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                status = param1.Get<int>("ErrorStatus");

                if (status == 0)
                {

                    response.outputMessage = "Success";
                    response.status.code = APIStatus.success;
                    response.status.message = param1.Get<string>("Returnmsg");
                    response.status.flag = ProcessStatus.success;

                }
                else if (status == 1)
                {

                    response.outputMessage = "Success";
                    response.status.code = APIStatus.alert;
                    response.status.message = param1.Get<string>("Returnmsg");
                    response.status.flag = ProcessStatus.success;
                }
                else
                {

                    response.status.code = APIStatus.exception;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanLinking1/Add1", request.ToString(), ex.Message, null);

            }
            return response;
        }
        public LoanLinkingResponse Delink1(LoanDeLinkingRequest request)
        {
            LoanLinkingResponse response = new LoanLinkingResponse();
            try
            {
                //if (request.Flag == 2)
                //{

                //    string query1 = "select nvl(enter_by,'0') from lan_linking_details where loan_account_number=" + request.primaryLoanId + " and status_id = 3";
                //    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query1, DbConnectionHandler.SQLMode.Query, null);
                //    if (enterby.ToString() == request.userId)
                //    {
                //        response.status.code = APIStatus.failed;
                //        response.status.message = "Maker and Author should not be same";
                //        response.status.flag = ProcessStatus.failed;
                //        return response;
                //    }
                //}

                //int status;
                //DynamicParameters param1 = new DynamicParameters();
                //param1.Add("FirmId", request.FirmId, DbType.Int32, ParameterDirection.Input, 14);
                //param1.Add("ProductId", request.ProductId, DbType.Int32, ParameterDirection.Input);
                //param1.Add("secondaryLoanId", request.secondaryLoanId, DbType.String, ParameterDirection.Input, 20);
                //param1.Add("primaryLoanId", request.primaryLoanId, DbType.String, ParameterDirection.Input, 20);
                //param1.Add("userId", request.userId, DbType.String, ParameterDirection.Input, 4000);
                //param1.Add("flag", request.Flag, DbType.Int32, ParameterDirection.Input);
                //param1.Add("ErrorStatus", null, DbType.Int32, ParameterDirection.Output, 10);
                //param1.Add("Returnmsg", null, DbType.String, ParameterDirection.Output, 4000);

                //objDbConnectionHandler.ExecuteNonQuery("DeLanLinkingDetailsEntryNew", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                //status = param1.Get<int>("ErrorStatus");

                string query = " update CUST_SERVICE_NOC_BLOCK_UNBLOCK set action='Un-block',entered_by='"+request.userId+"',entered_date=sysdate where loan_id='"+request.primaryLoanId+"' and action='Block' and remarks='AutoLink'";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                if (result>=1)
                {

                    response.outputMessage = "Loan Delinked";
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {

                    response.status.code = APIStatus.exception;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanLinking1/DeLink1", request.ToString(), ex.Message, null);

            }
            return response;

        }
        public GetLinkedResponse GetDetails1(GetLoanLinkingRequest GetLinkedRequest)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            GetLinkedResponse functionResponse = new GetLinkedResponse();
            try
            {
                string query = string.Empty;
                string qry = "select t.loan_account_number primary_loan_id ,t.linking_loan_id sub_loan_id,t.customer_id,t.linking_loan_id loan_linking_id,t.enter_by,t.remarks,l.customer_name,l.loan_date,l.loan_amount,t.REQUEST_ID,t.branch from lan_linking_details t,loan_master l where l.loan_id = t.loan_account_number and t.loan_account_number = '" + GetLinkedRequest.loanId + "' and t.STATUS_ID=2";
                List<GetLinkedProperties> List = objDbConnectionHandler.GetRecords<GetLinkedProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    functionResponse.List = List;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanLinking1/GetLinkedDetails1", GetLinkedRequest.ToString(), ex.Message, null);

            }
            return functionResponse;
        }

        public DelinkResponse GetDelinkils1(GetLoanLinkingRequest DelinkRequest)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            DelinkResponse functionResponse = new DelinkResponse();
            try
            {
                string query = string.Empty;
                //string qry = "select t.loan_account_number primary_loan_id ,t.linking_loan_id sub_loan_id,t.customer_id,t.linking_loan_id loan_linking_id,t.enter_by,t.remarks,l.customer_name,l.loan_date,l.loan_amount,t.REQUEST_ID,t.branch from lan_linking_details t,loan_master l where l.loan_id = t.loan_account_number and t.loan_account_number = '" + DelinkRequest.loanId + "' and t.STATUS_ID=3";
                string qry = "select distinct tu.loan_id primary_loan_id,tu.customer_name,tu.remarks,lm.customer_id,lm.loan_date,lm.loan_amount from CUST_SERVICE_NOC_BLOCK_UNBLOCK tu,loan_master lm where lm.loan_id=tu.loan_id and tu.action='Block' and tu.remarks='AutoLink' and tu.loan_id='" + DelinkRequest.loanId+"'";

                List<DelinkProperties> List = objDbConnectionHandler.GetRecords<DelinkProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    functionResponse.List = List;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanLinking1/GetDeLinkedDetails1", DelinkRequest.ToString(), ex.Message, null);

            }
            return functionResponse;
        }
        public GetLoanLinkingResponse getLinked1(GetLoanLinkingRequest request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            GetLoanLinkingResponse functionResponse = new GetLoanLinkingResponse();
            try
            {
                string query = string.Empty;
                string qry = "select t.loan_account_number primary_loan_id ,t.linking_loan_id sub_loan_id,t.customer_id,t.linking_loan_id loan_linking_id,t.enter_by,t.remarks,l.customer_name,l.loan_date,l.loan_amount,t.REQUEST_ID from lan_linking_details t,loan_master l where l.loan_id = t.loan_account_number and t.loan_account_number = '" + request.loanId + "' and t.STATUS_ID=1";
                List<GetLinkedProperties> List = objDbConnectionHandler.GetRecords<GetLinkedProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    functionResponse.List = List;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanLinking1/GetLinkedList1", request.ToString(), ex.Message, null);

            }
            return functionResponse;


        }

        public ReschedulingResponse getLoanLinkingDetailsForApproval1(ReschedulingGetRequest _reschedinpRequest)
        {
            ReschedulingResponse loanSearchResponse = new ReschedulingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t.CUSTOMER_NAME, " +
                        " t.LOAN_AMOUNT,to_char(t.LOAN_DATE,'dd/MM/yyyy')  LOAN_DATE,t.TENURE,t.INTEREST_RATE, " +
                        " a.outstanding,t.LOAN_ID,reschedule_mode,a.proposed_tenure PROPOSED_TENURE," +
                        " a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI, " +
                        " a.REMARKS, to_char(a.maturity_date, 'dd/MM/yyyy') maturity_date, " +
                        " (select to_char(due_date,'dd/MM/yyyy') from loan_installment_dtl where loan_id = '" + _reschedinpRequest.loan_id + "' and installment_no=1) emi_date,  " +
                        " a.FREQUENCY  frequency , to_char(a.DUE_DATE,'dd/MM/yyyy')  due_date, a.RATE_TYPE  rate_type, a.ANCHOR_TYPE  anchor_type, a.INSTALLMENT_AMOUNT installment_amount, " +
                        " a.attachement " +
                        "  ,a.ANCHOR_RATE " +
                        " , a.attachement_ext " +
                        " , a.attachement_type " +
                        " , a.attachementname  attachementName" +
                        " , to_char(a.TRANSACTION_DATE,'dd/MM/yyyy')	 TRANSACTION_DATE" +
                        " , to_char(a.RESCHEDULING_EFFECTIVE_DATE,'dd/MM/yyyy')	RESCHEDULING_EFFECTIVE_DATE" +
                        " , a.ADDITIONAL_CHARGES	" +
                        " , a.TREATMENT_DETAILS	" +
                        " , a.REASON  	" +
                        " , to_char(a.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE  	" +
                        " , a.INSTALLMENT_PLAN " +
                        " , a.REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , a.REQUESTED_ON REQUESTED_ON " +
                        " , a.PROPOSED_VALUE proposed " +
                        " from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id and t.loan_id = '" + _reschedinpRequest.loan_id + "' and status_id =2";
                List<CustRescheduleLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustRescheduleLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.RescheduleDataList = loanDataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "No Data Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("", _reschedinpRequest.ToString(), ex.Message, null);

            }
            return loanSearchResponse;
        }
    }
}
