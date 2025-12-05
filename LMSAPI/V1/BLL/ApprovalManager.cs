using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class ApprovalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public ApprovalResponses GetDetailsForApproval(ApprovalRequests request)
        {
            string qry="";

            ApprovalResponses response = new ApprovalResponses();

            if (request.OptionId == 44) //GetSettlementDtl
            {


                //try
                //{***************************************disbcancel***********************************************************
                string query = string.Empty;

                query = "SELECT * FROM adhoc_collection_maker t WHERE t.inputdata LIKE '%Credit%' and t.loanid='" + request.loanid + "' and t.status=2; ";
                List<ReceiveProperties> receiveList = objDbConnectionHandler.GetRecords<ReceiveProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (receiveList.Count() > 0)
                {
                    // response.loandashboardList = receiveList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.message = "No data found";
                    //disbursementCancelGetResponse.status.code = APIStatus.no_Data_Found;
                    //disbursementCancelGetResponse.status.message = "No Data Found";
                    //disbursementCancelGetResponse.status.flag = ProcessStatus.success;
                }
                //}
            }

            if (request.OptionId == 42) //GetSettlementDtl
            {


                //try
                //{***************************************disbcancel***********************************************************
                string query = string.Empty;

                query = "SELECT * FROM adhoc_collection_maker t WHERE t.inputdata LIKE '%Debit%' and t.loanid='" + request.loanid + "' and t.status=2; ";
                List<ReceiveProperties> receiveList = objDbConnectionHandler.GetRecords<ReceiveProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (receiveList.Count() > 0)
                {
                    // response.loandashboardList = receiveList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.message = "No data found";
                    //disbursementCancelGetResponse.status.code = APIStatus.no_Data_Found;
                    //disbursementCancelGetResponse.status.message = "No Data Found";
                    //disbursementCancelGetResponse.status.flag = ProcessStatus.success;
                }
                //}
            }
            if (request.OptionId == 1) //GetSettlementDtl
            {
               
                
                //try
                //{***************************************disbcancel***********************************************************
                    string query = string.Empty;

                    query = "select loan_id,a.CUSTOMER_ID, a.CUSTOMER_NAME, a.APPLICATION_ID,c.product_name,d.branch_name,fn_classification(a.loan_id) as loan_status from LOAN_MASTER a, DISB_PAYMENT_CANCEL b, product_master c ,branch_master d where a.application_id = b.application_id and a.FIRM_ID = "+request.FirmId+" and a.product_id = c.product_id and a.branch_id = d.branch_id ";
                    List<LoanDashboardProperties> resultList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    //if (DisbursementCancelList.Count() > 0)
                    //{
                    //    response.loandashboardList = DisbursementCancelList;                  
                    //    response.status.code = APIStatus.success;
                    //    response.status.message = "Success";
                    //    response.status.flag = ProcessStatus.success;
                    //}
                    //else
                    //{
                    //    //disbursementCancelGetResponse.status.code = APIStatus.no_Data_Found;
                    //    //disbursementCancelGetResponse.status.message = "No Data Found";
                    //    //disbursementCancelGetResponse.status.flag = ProcessStatus.success;
                    //}
                //}
            }
            if (request.OptionId == 2)//CollReversalApproval
            {
                //restructuring
                string query = string.Empty;
                query = "select t.LOAN_ID,t.CUSTOMER_NAME,p.product_name,d.branch_name,fn_classification(t.loan_id) as loan_status from LOAN_MASTER t, Restructuring_Request a,product_master p ,branch_master d where a.loan_id = t.loan_id and t.product_id=p.product_id and t.branch_id=d.branch_id";
                List<LoanDashboardProperties> resultList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //if (loanDataList.Count() > 0)
                //{
                //    loanSearchResponse.RescheduleDataList = loanDataList;
                //    loanSearchResponse.status.code = APIStatus.success;
                //    loanSearchResponse.status.message = "Success";
                //    loanSearchResponse.status.flag = ProcessStatus.success;
                //}
                //else
                //{
                //    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                //    loanSearchResponse.status.message = "No Data Found";
                //    loanSearchResponse.status.flag = ProcessStatus.success;
                //}
            }
            if (request.OptionId == 2)//CollReversalApproval
            {
                //loan cancellation
            }
            if (request.OptionId == 4) // getDeviationApprovalData
            {

                //installment payment cancel 
                qry = "select t.loan_id,a.CUSTOMER_NAME,t2.branch_name,p.product_name,fn_classification(t.loan_id) as loan_status from Loan_Collection_Reversal t,branch_master t2,loan_collection_master t3,payment_mode t4,product_master p,LOAN_MASTER a where t.branch_id = t2.branch_id and t.trans_id = t3.trans_id and t3.instrument_id = t4.payment_mode_id and a.loan_id=t.loan_id and t.product_id=p.product_id and t.status = 2 and t.product_id = "+request.ProductId+" and t.Firm_ID = "+request.FirmId+" ";
                List<LoanDashboardProperties> resultList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                //response.userList = userList;
                //if (response.userList.Count > 0 )
                //{

                //    response.status.code = APIStatus.success;
                //    response.status.flag = ProcessStatus.success;
                //    response.status.message = "Success";
                //}
                //else
                //{
                //    response.status.code = APIStatus.no_Data_Found;
                //    response.status.message = "No Data Found";
                //    response.status.flag = ProcessStatus.failed;
                //}
            }
            if (request.OptionId == 5) // getLoanClosureApprovalGet
            {
                
                // string query = "select request_id,t2.branch_name as branch,loan_id,trans_id,amount,remark_id ,remark_text  from Loan_Collection_Reversal t,branch_master t2 where t.branch_id = t2.branch_id and status=2 and product_id=" + _collRequestDataRequest.Product_ID + " and t.Firm_ID=" + _collRequestDataRequest.FIRM_ID + " " + qry + "";
                string query = " select t.request_id,t2.branch_name as branch,t.loan_id, t.trans_id, t.amount, t.remark_id,t.remark_text,t3.instrument_reference_no, t4.payment_mode , t3.receipt_number from LOAN_CLOSURE t, branch_master t2, loan_collection_master t3,payment_mode  t4   where t.branch_id = t2.branch_id and t.trans_id = t3.trans_id and t3.instrument_id = t4.payment_mode_id and t.status = 2 and t.product_id=" + request.ProductId + " and t.Firm_ID=" + request.FirmId + " " + qry + "";
                List<CollRequestDataProperties> collreqList = objDbConnectionHandler.GetRecords<CollRequestDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //response.collReqDataList = collreqList;
                //if (response.collReqDataList.Count > 0 )
                //{

                //    response.status.code = APIStatus.success;
                //    response.status.flag = ProcessStatus.success;
                //    response.status.message = "Success";
                //}
                //else
                //{
                //    response.status.code = APIStatus.no_Data_Found;
                //    response.status.message = "No Data Found";
                //    response.status.flag = ProcessStatus.failed;
                //}
            }
            if (request.OptionId == 6) //LoanMarking
            {
                qry = " select t.loan_id,t.application_id,t.customer_id,t.customer_name,l.req_id ,l.repo_agency,d.dealer_name as Agency_Name,l.repo_date,l.repo_status,l.reason_ID,l.reason_description, " +
                               " a.asset_id,'Asset' as Asset_type,p.product_name as Collateral_Subtype,a.asset_description,l.approval_status as Loan_marking_status " +
                               " from loan_master t, tbl_loan_marking l left outer join dealer_master    d on d.dealer_id = l.repo_agency, loan_asset_dtl a,product_master p where t.loan_id = l.loan_id " +
                               " and t.application_id = a.application_id and p.product_id = t.product_id  and l.approval_status not in(4)";// and l.approval_status in (2,3) ";
                List<LoanMarkingProperties> LoanData = objDbConnectionHandler.GetRecords<LoanMarkingProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (LoanData.Count > 0)
                {
                    for (int i = 0; i < LoanData.Count; i++)
                    {
                        if (LoanData[i].Loan_marking_status == 4)
                        {
                            LoanData[i].Reason_ID = "0";
                            LoanData[i].Repo_date = "";
                            LoanData[i].Repo_status = 0;
                            LoanData[i].Repo_agency = 0;
                            LoanData[i].Reason_description = "";
                            LoanData[i].Agency_Name = "";
                        }
                    }
                }
                //response.LoanList = LoanData;
                //if (response.LoanList.Count == 0 )
                //{

                //    response.status.code = APIStatus.success;
                //    response.status.flag = ProcessStatus.success;
                //    response.status.message = "Success";
                //}
                //else
                //{
                //    response.status.code = APIStatus.no_Data_Found;
                //    response.status.message = "No Data Found";
                //    response.status.flag = ProcessStatus.failed;
                //}
            }
            if (request.OptionId == 7) //LoanRescheduling
            {
                qry = "select t.LOAN_ID,t.CUSTOMER_NAME,t.LOAN_AMOUNT from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id   and a.status_id = 1 order by t.CUSTOMER_NAME";
                List<CustLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustLoanProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                //response.loanDataList = loanDataList;
                //if (response.loanDataList.Count > 0 )
                //{

                //    response.status.code = APIStatus.success;
                //    response.status.flag = ProcessStatus.success;
                //    response.status.message = "Success";
                //}
                //else
                //{
                //    response.status.code = APIStatus.no_Data_Found;
                //    response.status.message = "No Data Found";
                //    response.status.flag = ProcessStatus.failed;
                //}
            }
            if (request.OptionId == 8) //user type link
            {
                string query = "select t.WAIVE_ID,t.application_id,t.loan_id LOAN_ID, " +
                               " t.wiver_amt WAIVER_AMOUNT, to_char(t.tra_dt) ReceivableDate, " +
                               " t.descr Descr,t.STATUS,t.CHARGES,t.DUE_AMOUNT ,t.OVERDUE_AMOUNT,t.TAX_AMOUNT,T.TAX_WAIVED_AMT,  " +
                               " t.CHARGE_CODE,r.reason_code,r.reason_name,fn_get_commonapplicationdtl(t.application_id,'ApplicationId','CUSTOMERNAME')  BusinessPartner, " +
                               " t.ATTACHEMENT ," +
                               " t.ATTACHEMENT_EXTENSION " +
                               " from loan_waiver_dtl t, REASON_MASTER r where t.firm_id = '" + request.FirmId + "' and t.branch_id = '" + request.BranchId + "' ' and t.status = 1  and t.REASON_CODE= r.reason_code and r.reason_id=1";
                List<WaiverProperties> waiveList = objDbConnectionHandler.GetRecords<WaiverProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //response.waiveList = waiveList;
                //if ( response.waiveList.Count > 0)
                //{

                //    response.status.code = APIStatus.success;
                //    response.status.flag = ProcessStatus.success;
                //    response.status.message = "Success";
                //}
                //else
                //{
                //    response.status.code = APIStatus.no_Data_Found;
                //    response.status.message = "No Data Found";
                //    response.status.flag = ProcessStatus.failed;
                //}
            }


            if (request.OptionId == 63) //Loan A/C DashBoard
            {
                string query = "select t.loan_id LOAN_ID, a.application_id application_id, t.customer_name CUSTOMER_NAME, p.product_name PRODUCT_NAME, b.branch_name BRANCH_NAME, t.enter_by || '-' ||fn_get_userdtl(t.enter_by,'EMPNAME',43) Requestedby, to_char(t.ENTER_DATE, 'dd/Mon/yyyy') RequestedDate, decode(a.loan_status, 1, 'LIVE', 0, 'SETTLED') LOAN_STATUS from loan_collectiondtl t, loan_master a, product_master p, branch_master b where t.approved_by is null and t.loan_id = a.loan_id and t.firm_id = p.firm_id and a.product_id = p.product_id and t.firm_id = b.firm_id and t.branch_id = b.branch_id and t.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan A/C Closure request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 59) //Loan cloasure cancellation DashBoard
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                                " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from LOAN_CLOSURE_CANCELDTL t, loan_master a,product_master p, branch_master b ,user_master u" +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and t.firm_id = p.firm_id " +
                               " and t.product_id = p.product_id " +
                               " and t.firm_id = b.firm_id " +
                               " and t.branch_id = b.branch_id " +
                               " and t.ENTER_BY = u.EMP_CODE " +
                               " and a.product_id   = u.PRODUCT_ID " +
                               " and t.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan  Closure Cancellation request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 55) //Morottorium DashBoard
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " t.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from  LOAN_MOROTTORIUMDTL t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and t.firm_id = p.firm_id " +
                               " and t.product_id = p.product_id " +
                               " and t.firm_id = b.firm_id " +
                               " and t.branch_id = b.branch_id " +
                                " and t.ENTER_BY = u.EMP_CODE " +
                               " and t.product_id   = u.PRODUCT_ID " +
                               " and t.firm_id =" + request.FirmId;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Moratorium request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 73) //Morottorium Cancel DashBoard
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " t.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from  LOAN_MOROTTORIUM_CANCELDTL t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and t.firm_id = p.firm_id " +
                               " and t.product_id = p.product_id " +
                               " and t.firm_id = b.firm_id " +
                               " and t.branch_id = b.branch_id " +
                                " and t.ENTER_BY = u.EMP_CODE " +
                               " and t.product_id   = u.PRODUCT_ID " +
                               " and t.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Moratorium Cancel request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 58) //Rescheduling DashBoard
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " t.REQUESTED_BY||'-'||fn_Get_UserDtl(t.REQUESTED_BY,'EMPNAME') Requestedby, " +
                               " to_char(t.REQUESTED_ON,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status_id, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from Restructuring_Request t, loan_master a,product_master p, branch_master b " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Rescheduling request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 66) //Rescheduling Cancel DashBoard
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " t.REQUESTED_BY||'-'||fn_Get_UserDtl(t.REQUESTED_BY,'EMPNAME') Requestedby, " +
                               " to_char(t.REQUESTED_ON,'dd/Mon/yyyy') RequestedDate, "+
                               " decode(t.status_id, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from restructuring_cancel_request t, loan_master a,product_master p, branch_master b  " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Rescheduling Cancel request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 65) //Due date change DashBoard
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " t.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(REQUESTED_ON,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status_id, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from duedatechange_request t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and t.firm_id = p.firm_id " +
                               " and t.product_id = p.product_id " +
                               " and t.firm_id = b.firm_id " +
                               " and t.branch_id = b.branch_id " +
                               " and t.REQUESTED_BY = u.EMP_CODE " +
                               " and t.product_id   = u.PRODUCT_ID " +
                               " and t.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Due Date Change request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 70) //Due date cancel change DashBoard ok
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " t.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.REQUESTED_ON,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status_id, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from duedatechange_cancel_request t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and t.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and t.branch_id = b.branch_id " +
                               " and t.REQUESTED_BY = u.EMP_CODE " +
                               " and t.product_id   = u.PRODUCT_ID " +
                               " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Due Date Change Cancel request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 57) //Loan Cancellation DashBoard ok
            {
                string query = "select t.loan_id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.REQUESTED_ON,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status_id, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from loancancellation_request t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.loan_id = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.REQUESTED_BY = u.EMP_CODE " +
                               " and a.product_id   = u.PRODUCT_ID " +
                               " and a.firm_id =" + request.FirmId;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan Cancellation request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }               
            if (request.OptionId == 51) //Installment Cancel DashBoard ok
            {
                string query = "select t.Loan_Id          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(REQUESTED_ON,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from Loan_Collection_Reversal t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.APPROVED_BY is null and t.loan_id = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.REQUESTED_BY = u.EMP_CODE " +
                               " and a.product_id   = u.PRODUCT_ID " +
                               " and a.firm_id =" + request.FirmId ;
                   List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                   response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Installment Cancel request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId==52) //pdc
            {
                              string query = " select t.Loan_Id          LOAN_ID, " +
                                             " a.application_id         application_id, " +
                                             " a.customer_name          CUSTOMER_NAME, " +
                                             " p.product_name           PRODUCT_NAME, " +
                                             " b.branch_name            BRANCH_NAME, " +
                                             " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                                             " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                                             " decode(t.status_id, 0, 'Requested', 1, 'Approved') LOAN_STATUS " +
                                             " from pdc_dtl t, loan_master a,product_master p, branch_master b,user_master u " +
                                             " where t.MODIFIED_BY is null and t.loan_id = a.loan_id " +
                                             " and a.firm_id = p.firm_id " +
                                             " and a.product_id = p.product_id " +
                                             " and a.firm_id = b.firm_id " +
                                             " and a.branch_id = b.branch_id " +
                                             " and t.ENTER_BY = u.EMP_CODE " +
                                             " and a.product_id   = u.PRODUCT_ID " +
                                             " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "PDC request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 54) // waiver
            {
                string query = " select distinct(t.Loan_Id)          LOAN_ID, " +
                                              " a.application_id         application_id, " +
                                              " a.customer_name          CUSTOMER_NAME, " +
                                              " p.product_name           PRODUCT_NAME, " +
                                              " b.branch_name            BRANCH_NAME, " +
                                              " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                                              " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                                              " decode(t.status, 1, 'Requested', 2, 'Approved') LOAN_STATUS " +
                                              " from loan_waiver_dtl t, loan_master a,product_master p, branch_master b,user_master u " +
                                              " where t.approvedby is null and t.loan_id = a.loan_id " +
                                              " and a.firm_id = p.firm_id " +
                                              " and a.product_id = p.product_id " +
                                              " and a.firm_id = b.firm_id " +
                                              " and a.branch_id = b.branch_id " +
                                              " and t.ENTER_BY = u.EMP_CODE " +
                                              " and a.product_id   = u.PRODUCT_ID " +
                                              " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Waiver request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 81) //Loan Marking DashBoard
            {
                string query = "select distinct(t.LOAN_ID)          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " case t.APPROVAL_STATUS "+
                               " when 2 then 'LOAN MARKING REQUESTED'"+
                               " when 3 then 'LOAN MARKING REMOVAL REQUESTED'"+
                               " when 1 then 'LOAN MARKING APPROVED'"+
                               " end  LOAN_STATUS " +
                               " from tbl_loan_marking t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.APPROVED_BY is null and t.LOAN_ID = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.ENTER_BY = u.EMP_CODE " +
                               " and a.firm_id =" + request.FirmId +
                               " union  "+
                               " select distinct(t.LOAN_ID)          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " case t.APPROVAL_STATUS " +
                               " when 2 then 'LOAN MARKING REQUESTED'" +
                               " when 3 then 'LOAN MARKING REMOVAL REQUESTED'" +
                               " when 1 then 'LOAN MARKING APPROVED'" +
                               " end  LOAN_STATUS " +
                               " from tbl_loan_marking t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where  t.REMOVED_BY is not null and t.REM_APPROVED_BY is null and t.LOAN_ID = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.ENTER_BY = u.EMP_CODE " +
                               " and a.firm_id =" + request.FirmId;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan Marking request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 88) //Loan linking DashBoard
            {
                string query = "select distinct(t.LOAN_ACCOUNT_NUMBER)          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " decode(t.STATUS_ID, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from lan_linking_details t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.LINKING_LOAN_ID = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.ENTER_BY = u.EMP_CODE " +
                               " and a.product_id   = u.PRODUCT_ID " +
                               " and a.firm_id =" + request.FirmId;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan Linking request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 91) //Loan De linking DashBoard
            {
                string query = "select distinct(t.LINKING_LOAN_ID)          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.ENTER_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " decode(t.STATUS_ID, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from lan_linking_details t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.approved_by is null and t.LINKING_LOAN_ID = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.ENTER_BY = u.EMP_CODE " +
                               " and a.product_id   = u.PRODUCT_ID " +
                               " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan De-linking request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 56) //knockoff
            {
                string query = " select t.LOANID_FROM          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.REQUESTED_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status, 2, 'Requested', 1, 'Approved') LOAN_STATUS " +
                               " from KNOCKOFF_MST t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.APPROVED_BY is null "+
                               " and t.LOANID_FROM = a.loan_id " +
                               " and t.product_id = a.product_id  " +
                               " and t.firm_id = a.firm_id  " +
                               " and a.firm_id = p.firm_id  " +
                               " and a.product_id = p.product_id  " +
                               " and a.firm_id = b.firm_id  " +
                               " and a.branch_id = b.branch_id  " +
                               " and t.firm_id = u.firm_id  " +
                               " and t.REQUESTED_BY = u.EMP_CODE  " +
                               " and t.product_id = u.product_id         " +
                               " and a.firm_id =" + request.FirmId  ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan Knockoff request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 84) //knockoff reversal
            {
                string query = " select t.LOANID_FROM          LOAN_ID, " +
                               " a.application_id         application_id, " +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.CANCEL_REQ_DATE,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.status, 3, 'Requested', 4, 'Approved') LOAN_STATUS " +
                               " from KNOCKOFF_MST t, loan_master a,product_master p, branch_master b,user_master u " +
                               " where t.CANCEL_REQ_DATE is not null and t.cancel_appr_by is null and t.LOANID_FROM = a.loan_id " +
                               " and a.firm_id = p.firm_id " +
                               " and a.product_id = p.product_id " +
                               " and a.firm_id = b.firm_id " +
                               " and a.branch_id = b.branch_id " +
                               " and t.CANCEL_REQ_BY = u.EMP_CODE " +
                               " and t.product_id = u.product_id " +
                               " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan Knockoff reversal request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 78) //Loan Refund
            {
                string query = "select t.LOAN_ID          LOAN_ID, " +
                                              " a.application_id         application_id, " +
                                              " a.customer_name          CUSTOMER_NAME, " +
                                              " p.product_name           PRODUCT_NAME, " +
                                              " b.branch_name            BRANCH_NAME, " +
                                              " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                                              " to_char(t.req_date,'dd/Mon/yyyy') RequestedDate, " +
                                              " decode(a.loan_status, 1, 'Live', 0, 'Settled') LOAN_STATUS " +
                                              " from LOAN_REFUND_DTL t, loan_master a,product_master p, branch_master b,user_master u " +
                                              " where t.UPDATED_BY is null and t.LOAN_ID = a.loan_id " +
                                              " and a.firm_id = p.firm_id " +
                                              " and u.product_id = p.product_id " +
                                               " and a.product_id = p.product_id " +
                                              " and a.firm_id = b.firm_id " +
                                              " and a.branch_id = b.branch_id " +
                                              " and t.REQUESTED_BY = u.EMP_CODE " +
                                              " and a.firm_id =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Loan Refund request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            if (request.OptionId == 98) //Customer service request DashBoard  ok
            {
                string query = "select distinct(t.REQUEST_ID)            application_id, " +
                               " t.loan_id          LOAN_ID," +
                               " a.customer_name          CUSTOMER_NAME, " +
                               " p.product_name           PRODUCT_NAME, " +
                               " b.branch_name            BRANCH_NAME, " +
                               " u.EMP_CODE||'-'||u.EMP_NAME Requestedby, " +
                               " to_char(t.enter_date,'dd/Mon/yyyy') RequestedDate, " +
                               " decode(t.STATUS, 1, 'Closed', 0, 'Requested') LOAN_STATUS " +
                               " from COMPLAINT_REQUEST t, loan_master a,product_master p, branch_master b, user_master u " +
                               " where t.closure_date is null and t.status =0 and t.loan_id = a.loan_id " +
                               " and a.firm_id      = p.firm_id " +
                               " and a.product_id   = p.product_id " +
                               " and a.firm_id      = b.firm_id " +
                               " and a.branch_id    = b.branch_id " +
                               " and t.enterby      = u.EMP_CODE " +
                               " and a.firm_id      =" + request.FirmId ;
                List<LoanDashboardProperties> ApprovalList = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.loandashboardList = ApprovalList;
                if (response.loandashboardList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Complaint request for Approval is not available";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            return response;
        }
    }
}
