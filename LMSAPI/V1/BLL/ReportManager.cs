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
    public class ReportManager
    {
        public AccountStatementResponse GetAccountStatement(AccountStatementRequest _accountStatementRequest)
        {
            AccountStatementResponse accountStatementResponse = new AccountStatementResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string query1 = string.Empty;
                string query2 = string.Empty;
                int count = objDbConnectionHandler.GetRecord<Int32>("select count(*) from accounts_general where account_no = " + _accountStatementRequest.ACCOUNT_NO + " and status_id = 1", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {

                    query1 = "select document_id,document_name from pdd_doc where loan_id = '" + _accountStatementRequest.LOAN_NO + "' minus select document_id,document_name from pdd_dtl where loan_id = '" + _accountStatementRequest.LOAN_NO + "'";
                    query2 = "select * from pdd_dtl where loan_id=" + _accountStatementRequest.LOAN_NO + "";
                    query = "select * from table(AccStatementReportData(" + _accountStatementRequest.LOAN_NO + "," + _accountStatementRequest.ACCOUNT_NO + ",to_date('" + _accountStatementRequest.FROM_DT + "'),to_date('" + _accountStatementRequest.TO_DT + "')))";
                    List<AccountStatementProperties> accountStmtList = objDbConnectionHandler.GetRecords<AccountStatementProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    List<DcoumentPendingProperties> documentPendingList = objDbConnectionHandler.GetRecords<DcoumentPendingProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                    List<DocumentReceivedProperties> documentRcvdList = objDbConnectionHandler.GetRecords<DocumentReceivedProperties>(query2, DbConnectionHandler.SQLMode.Query, null);

                    if (accountStmtList.Count() > 0)
                    {
                        accountStatementResponse.accountStmtList = accountStmtList;
                        accountStatementResponse.documentRcvdList = documentRcvdList;
                        accountStatementResponse.documentPndgList = documentPendingList;
                        accountStatementResponse.status.code = APIStatus.success;
                        accountStatementResponse.status.message = "Success";
                        accountStatementResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        accountStatementResponse.status.code = APIStatus.no_Data_Found;
                        accountStatementResponse.status.message = "No Data Found";
                        accountStatementResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    accountStatementResponse.status.code = APIStatus.no_Data_Found;
                    accountStatementResponse.status.message = "Account no does not exists";
                    accountStatementResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountStatementResponse.status.flag = ProcessStatus.failed;
                accountStatementResponse.status.code = APIStatus.exception;
                accountStatementResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getAccountStatement", _accountStatementRequest.ToString(), ex.Message, null);

            }
            return accountStatementResponse;
        }
        public InstallmentScheduleResponse GetInstallmentSchedule(InstallmentScheduleRequest _installmentScheduleRequest)
        {
            InstallmentScheduleResponse installmentScheduleResponse = new InstallmentScheduleResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                int count = objDbConnectionHandler.GetRecord<Int32>("select count(*) from loan_master where loan_id = '" + _installmentScheduleRequest.LOAN_NO + "'  and firm_id=" + _installmentScheduleRequest.FIRM_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    query = "select to_char(t.installment_no) installment_no,t.due_date,t.installment_amount,t.opening_balance,t.principal_amount,t.interest_amount,t.closing_balance,EFFECTIVE_INTEREST_RATE,EFFECTIVE_RATE_DAYS  from loan_installment_dtl t where  t.loan_id='" + _installmentScheduleRequest.LOAN_NO + "' and firm_id=" + _installmentScheduleRequest.FIRM_ID + 
                            " union all  select 'Total' installment_no, null,sum(t.installment_amount), null ,sum(t.principal_amount),sum(t.interest_amount),null,null,null from loan_installment_dtl t where  t.loan_id='" + _installmentScheduleRequest.LOAN_NO + "' and firm_id=" + _installmentScheduleRequest.FIRM_ID + " order by due_date";
                    List<InstallmentScheduleProperties> instSchList = objDbConnectionHandler.GetRecords<InstallmentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (instSchList.Count() > 0)
                    {
                        installmentScheduleResponse.installmentSchList = instSchList;
                        installmentScheduleResponse.status.code = APIStatus.success;
                        installmentScheduleResponse.status.message = "Success";
                        installmentScheduleResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        installmentScheduleResponse.status.code = APIStatus.no_Data_Found;
                        installmentScheduleResponse.status.message = "No Data Found";
                        installmentScheduleResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    installmentScheduleResponse.status.code = APIStatus.no_Data_Found;
                    installmentScheduleResponse.status.message = "Loan no does not exists";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                installmentScheduleResponse.status.flag = ProcessStatus.failed;
                installmentScheduleResponse.status.code = APIStatus.exception;
                installmentScheduleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getInstallmentSchedule", _installmentScheduleRequest.ToString(), ex.Message, null);
            }
            return installmentScheduleResponse;
        }

        public CustomerDetailsResponse GetCustomerDetails(CustomerDetailsRequest _customerDetailsRequest)
        {
            CustomerDetailsResponse customerDetailsResponse = new CustomerDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                int count = objDbConnectionHandler.GetRecord<Int32>("select count(*) from loan_master where loan_id = '" + _customerDetailsRequest.LOAN_NO + "'  and firm_id=" + _customerDetailsRequest.FIRM_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    query = "select a.cust_id,a.first_name ||' '||a.middle_name||' '||a.last_name name,b.house_name,b.address_line_2,b.address_line_3,b.pincode,t.loan_date,t.loan_amount,t.interest_rate,t.tenure, s.state_name, d.district_name,c.country_name,nvl(a.mobile_phone,a.primary_phone)mobile_phone,a.primary_phone,a.primary_email_id from loan_master t,customer a,customer_address b, state_master s, district_master d, country_master c  where b.cust_id=a.cust_id and  a.cust_id=t.customer_id and b.is_primary_address = 'Y' and b.state_id=s.state_id  and b.district_id=d.district_id   and b.country=c.country_id and t.loan_id='" + _customerDetailsRequest.LOAN_NO + "' and t.firm_id = " + _customerDetailsRequest.FIRM_ID + "";
                    List<CustomerDetailsProperties> custList = objDbConnectionHandler.GetRecords<CustomerDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (custList.Count() > 0)
                    {
                        customerDetailsResponse.customerDtlsList = custList;
                        customerDetailsResponse.status.code = APIStatus.success;
                        customerDetailsResponse.status.message = "Success";
                        customerDetailsResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                        customerDetailsResponse.status.message = "No Data Found";
                        customerDetailsResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                    customerDetailsResponse.status.message = "Loan no does not exists";
                    customerDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getCustomerDetails", _customerDetailsRequest.ToString(), ex.Message, null);
            }
            return customerDetailsResponse;
        }

        public CollectionReportResponse GetCollectionDetails(int optionID,CollectionReportRequest _collectionReportRequest)
        {
            CollectionReportResponse collectionReportResponse = new CollectionReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (optionID == 1)
                {
                    query = "select t.branch_id,bm.branch_name,t.collection_id,t.loan_id,upper(t.customer_name) customer_name,TO_DATE(t.receipt_date) AS RECEIPT_DATE,t.collection_amount,t.receipt_number," +
                        "p.payment_mode,pm.product_name,pm.product_code,t.collected_by,case t.collection_status when 1 then '' else 'Realisation Pending' end as description from loan_collection_master t,branch_master bm,product_master pm,payment_mode p where t.collection_status in (1, 2) " +
                        "and t.branch_id = bm.branch_id and t.product_id = pm.product_id and t.instrument_id = p.payment_mode_id and t.firm_id = " + _collectionReportRequest.FIRM_ID + " and " +
                        "t.receipt_date >= to_date('" + _collectionReportRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and t.receipt_date <= to_date('" + _collectionReportRequest.TO_DT.ToShortDateString() + "', 'MM-dd-yyyy')  order by " +
                        "t.receipt_date,t.collection_id";
                }
                else
                {
                    if (_collectionReportRequest.LOAN_NO == string.Empty)
                    {
                        collectionReportResponse.status.flag = ProcessStatus.failed;
                        collectionReportResponse.status.code = APIStatus.invalidParameterValue;
                        collectionReportResponse.status.message = "Please enter loan no";
                        return collectionReportResponse;
                    }
                    int count = objDbConnectionHandler.GetRecord<Int32>("select count(*) from loan_master where loan_id = '" + _collectionReportRequest.LOAN_NO + "'  and firm_id=" + _collectionReportRequest.FIRM_ID + "", DbConnectionHandler.SQLMode.Query, null);
                    if (count == 0)
                    {
                        collectionReportResponse.status.code = APIStatus.no_Data_Found;
                        collectionReportResponse.status.message = "Loan no does not exists";
                        collectionReportResponse.status.flag = ProcessStatus.success;
                        return collectionReportResponse;
                    }
                    else
                    {
                        query = "select t.branch_id,bm.branch_name,t.collection_id,t.loan_id,upper(t.customer_name) customer_name,TO_DATE(t.receipt_date) AS RECEIPT_DATE,t.collection_amount,t.receipt_number," +
                        "p.payment_mode,pm.product_name,pm.product_code,t.collected_by,case t.collection_status when 1 then '' else 'Realisation Pending' end as description from loan_collection_master t,branch_master bm,product_master pm,payment_mode p where t.collection_status in (1, 2) " +
                        "and t.branch_id = bm.branch_id and t.product_id = pm.product_id and t.instrument_id = p.payment_mode_id and t.firm_id = " + _collectionReportRequest.FIRM_ID + " and t.loan_id ='" + _collectionReportRequest.LOAN_NO + "' and " +
                        "t.receipt_date >= to_date('" + _collectionReportRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and t.receipt_date <= to_date('" + _collectionReportRequest.TO_DT.ToShortDateString() + "', 'MM-dd-yyyy')  order by " +
                        "t.receipt_date,t.collection_id";
                    }
                }
                List<CollectionReportProperties> collList = objDbConnectionHandler.GetRecords<CollectionReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (collList.Count() > 0)
                {
                    collectionReportResponse.collList = collList;
                    collectionReportResponse.status.code = APIStatus.success;
                    collectionReportResponse.status.message = "Success";
                    collectionReportResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionReportResponse.status.code = APIStatus.no_Data_Found;
                    collectionReportResponse.status.message = "No Data Found";
                    collectionReportResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionReportResponse.status.flag = ProcessStatus.failed;
                collectionReportResponse.status.code = APIStatus.exception;
                collectionReportResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getCollectionDetails", _collectionReportRequest.ToString(), ex.Message, null);
            }
            return collectionReportResponse;
        }
        public LoanDashboardResponse GetLoanDatashboard(FirmRequest _firmRequest)
        {
            LoanDashboardResponse loanDashboardResponse = new LoanDashboardResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //query = "select loan_id,t.application_id,customer_name,a.product_name,b.branch_name,fn_classification(t.loan_id) as loan_status from loan_master t,product_master a ,branch_master b where t.loan_status=1 and t.product_id=a.product_id and t.branch_id=b.branch_id and t.firm_id = " + _firmRequest.FIRM_ID + " and t.product_id="+ _firmRequest .ProductID+ "";
                query = "select loan_id,t.application_id,customer_name,a.product_name,b.branch_name,fn_classification(t.loan_id) as loan_status from loan_master t,product_master a ,branch_master b where t.loan_status=1 and t.product_id=a.product_id and t.branch_id=b.branch_id and t.firm_id = " + _firmRequest.FIRM_ID + " ";
                List<LoanDashboardProperties> loandashboard = objDbConnectionHandler.GetRecords<LoanDashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loandashboard.Count() > 0)
                {
                    loanDashboardResponse.loandashboardList = loandashboard;
                    loanDashboardResponse.status.code = APIStatus.success;
                    loanDashboardResponse.status.message = "Success";
                    loanDashboardResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDashboardResponse.status.code = APIStatus.no_Data_Found;
                    loanDashboardResponse.status.message = "No Data Found";
                    loanDashboardResponse.status.flag = ProcessStatus.success;
                }            
            }
            catch (Exception ex)
            {
                loanDashboardResponse.status.flag = ProcessStatus.failed;
                loanDashboardResponse.status.code = APIStatus.exception;
                loanDashboardResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getLoanDashboard", _firmRequest.ToString(), ex.Message, null);
            }
            return loanDashboardResponse;
        }
        public DisbursementDataResponse GetDisbursementData(DisbursementDataRequest _disbursementRequest)
        {
            DisbursementDataResponse disbursementDataResponse = new DisbursementDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select a.cust_id customer_id,a.first_name customer_name,c.loan_id,    c.tenure tenure,c.interest_rate,c.loan_amount loan_amount,to_date(c.loan_date) loan_date," +
                    "b.branch_name,a.mobile_phone from customer a,branch_master b,loan_master c where c.branch_id = b.branch_id and c.customer_id = a.cust_id and to_date(c.loan_date) >=" +
                    "to_date('" + _disbursementRequest.FROM_DATE.ToShortDateString() + "','MM-dd-yyyy') and to_date(c.loan_date) <= to_date('" + _disbursementRequest.TO_DATE.ToShortDateString() + "','MM-dd-yyyy') and b.branch_id = " + _disbursementRequest.BRANCH_ID + "";
                List<DisbursementDataProperties> disbursementList = objDbConnectionHandler.GetRecords<DisbursementDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (disbursementList.Count() > 0)
                {
                    disbursementDataResponse.disbursementList = disbursementList;
                    disbursementDataResponse.status.code = APIStatus.success;
                    disbursementDataResponse.status.message = "Success";
                    disbursementDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementDataResponse.status.code = APIStatus.no_Data_Found;
                    disbursementDataResponse.status.message = "No Data Found";
                    disbursementDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursementDataResponse.status.flag = ProcessStatus.failed;
                disbursementDataResponse.status.code = APIStatus.exception;
                disbursementDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getDisbursementData", _disbursementRequest.ToString(), ex.Message, null);
            }
            return disbursementDataResponse;
        }
        public DisbursementDataResponse GetSettlementDetails(DisbursementDataRequest _disbursementRequest,int flag)
        {
            DisbursementDataResponse disbursementDataResponse = new DisbursementDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select a.cust_id customer_id,a.first_name customer_name,c.loan_id,c.tenure tenure,c.interest_rate,c.loan_amount loan_amount,to_date(c.loan_date) loan_date," +
                     "b.branch_name,a.mobile_phone from customer a,branch_master b,loan_master c where c.branch_id = b.branch_id and c.customer_id = a.cust_id and to_date(c.last_tra_Dt) >=" +
                     "to_date('" + _disbursementRequest.FROM_DATE.ToShortDateString() + "','MM-dd-yyyy') and to_date(c.last_tra_Dt) <= to_date('" + _disbursementRequest.TO_DATE.ToShortDateString() + "','MM-dd-yyyy') and b.branch_id = " + _disbursementRequest.BRANCH_ID + "";


                List<DisbursementDataProperties> settlementList = objDbConnectionHandler.GetRecords<DisbursementDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (settlementList.Count() > 0)
                {
                    disbursementDataResponse.disbursementList = settlementList;
                    disbursementDataResponse.status.code = APIStatus.success;
                    disbursementDataResponse.status.message = "Success";
                    disbursementDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementDataResponse.status.code = APIStatus.no_Data_Found;
                    disbursementDataResponse.status.message = "No Data Found";
                    disbursementDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursementDataResponse.status.flag = ProcessStatus.failed;
                disbursementDataResponse.status.code = APIStatus.exception;
                disbursementDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getSettlementData", _disbursementRequest.ToString(), ex.Message, null);
            }
            return disbursementDataResponse;
        }
        public TATReportResponse GetTATReport(TATDataRequest _tATDataRequest, int flag)
        {
            TATReportResponse tATReportResponse = new TATReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query =  string.Empty;
                if (flag == 1)
                   query = "select to_char(c.ASSIGNED_TIME,'dd/MM/yyyy hh:mi:ss') ASSIGNED_TIME,to_char(c.WORK_START_TIME,'dd/MM/yyyy hh:mi:ss') WORK_START_TIME,to_char(c.END_TIME,'dd/MM/yyyy hh:mi:ss') END_TIME,t.function_name,c.entered_by as empcode" +
                         " from TAT_Entry c,function_master t where c.function_id = t.function_id and c.firm_id = " + _tATDataRequest.FIRM_ID + " and c.product_id = " + _tATDataRequest.PRODUCT_ID + " and c.APPLICATION_ID = '" + _tATDataRequest.APPLICATION_ID + "'   and c.product_id=t.product_id";
                else
                    query = "select to_char(c.ASSIGNED_TIME,'dd/MM/yyyy hh:mi:ss') ASSIGNED_TIME,to_char(c.WORK_START_TIME,'dd/MM/yyyy hh:mi:ss') WORK_START_TIME,to_char(c.END_TIME,'dd/MM/yyyy hh:mi:ss') END_TIME,t.function_name,c.application_id" +
                         " from TAT_Entry c,function_master t where c.function_id = t.function_id and c.firm_id = " + _tATDataRequest.FIRM_ID + " and c.product_id = " + _tATDataRequest.PRODUCT_ID + " and c.ENTERED_BY = '" + _tATDataRequest.EMP_CODE + "'   and c.product_id=t.product_id";


                List<TATReportProperties> tatReportList = objDbConnectionHandler.GetRecords<TATReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (tatReportList.Count() > 0)
                {
                    tATReportResponse.TATData = tatReportList;
                    tATReportResponse.status.code = APIStatus.success;
                    tATReportResponse.status.message = "Success";
                    tATReportResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    tATReportResponse.status.code = APIStatus.no_Data_Found;
                    tATReportResponse.status.message = "No Data Found";
                    tATReportResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                tATReportResponse.status.flag = ProcessStatus.failed;
                tATReportResponse.status.code = APIStatus.exception;
                tATReportResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getTATReport", _tATDataRequest.ToString(), ex.Message, null);
            }
            return tATReportResponse;
        }
        public AccountStatementDtlResponse GetAccountStatementDtlData(string loanID)
        {
            AccountStatementDtlResponse accountStatementResponse = new AccountStatementDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
               
                query = "select c.first_name,c.primary_phone,a.house_name,a.address_line_2,a.address_line_3,a.address_line_4,a.pincode,a.mobile_phone,c.primary_email_id from customer c,loan_master t,customer_address a where t.customer_id = c.cust_id and c.cust_id = a.cust_id and a.is_primary_address = 'Y' and t.loan_id = '" + loanID + "'";
                List<CustomerDataProperties> custDataList = objDbConnectionHandler.GetRecords<CustomerDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t.tra_dt as TRADT,t.descr as DESCRIPTION,decode(type,'D',t.amount,0) debit,decode(type,'C',t.amount,0) credit,t.value_dt as VALUEDT from loan_tran t where t.loan_no = '" + loanID + "'";
                List<AccountStatementProperties> accountStmtDtlList = objDbConnectionHandler.GetRecords<AccountStatementProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select a.account_name,sum(decode(type,'D',amount,0)) as debit,sum(decode(type,'C',amount,0)) as credit from loan_tran t,accounts_general a  where t.account_no = a.account_no and  t.loan_no = '" + loanID + "' group by t.account_no,a.account_name";
                List<AccountStatementDtlProperties> accountStmtList = objDbConnectionHandler.GetRecords<AccountStatementDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t.disbursed_date,t.disbused_amount,'' as Payment_Details from disbursement_details t where t.loan_id = '" + loanID + "'";
                List<DisbursementProperties> disbursementList = objDbConnectionHandler.GetRecords<DisbursementProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select 'Assets' as collateral_type,d.product_category collateral_sub_type,t.asset_reference_number,'' as Collateral_details from loan_asset_dtl t,loan_master t1,los_product_category d where t.application_id = t1.application_id and t.collateral_sub_type = d.id and t1.loan_id = '" + loanID + "'";
                List<CollateralProperties> collateralList = objDbConnectionHandler.GetRecords<CollateralProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select * from vw_loan_inst_details where loan_id = '" + loanID + "'";
                List<LoanInstDetailsProperties> loanInstDtlList = objDbConnectionHandler.GetRecords<LoanInstDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select * from vw_loan_details where loan_id = '" + loanID + "'";
                List<LoanDetailsProperties> loanDtlList = objDbConnectionHandler.GetRecords<LoanDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select * from vw_loan_data where loan_id = '" + loanID + "'";
                List<LoanDataProperties> loanDataList = objDbConnectionHandler.GetRecords<LoanDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (custDataList.Count() > 0)
                {
                    accountStatementResponse.customerDataList = custDataList;
                    accountStatementResponse.accountStmtList = accountStmtList;
                    accountStatementResponse.accountStmtDtlList = accountStmtDtlList;
                    accountStatementResponse.disbursementList = disbursementList;
                    accountStatementResponse.collateralList = collateralList;
                    accountStatementResponse.loanInstDtlList = loanInstDtlList;
                    accountStatementResponse.loanDtlList = loanDtlList;
                    accountStatementResponse.loanDataList = loanDataList;
                    accountStatementResponse.status.code = APIStatus.success;
                    accountStatementResponse.status.message = "Success";
                    accountStatementResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountStatementResponse.status.code = APIStatus.no_Data_Found;
                    accountStatementResponse.status.message = "No Data Found";
                    accountStatementResponse.status.flag = ProcessStatus.success;
                }               
            }
            catch (Exception ex)
            {
                accountStatementResponse.status.flag = ProcessStatus.failed;
                accountStatementResponse.status.code = APIStatus.exception;
                accountStatementResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getAccountStatementDtl", "".ToString(), ex.Message, null);
            }
            return accountStatementResponse;
        }

        public CustomerWiseDtlResponse GetCustomerWiseBalanceData()
        {
            CustomerWiseDtlResponse custwisebalResponse = new CustomerWiseDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select vw.LOAN_ID LOAN_ID,vw.CUSTOMER_NAME CUSTOMER_NAME,vw.BRANCH_NAME BRANCH_NAME,vw.BALANCE_PRINCIPAL PRINCIPLE_BAL,vw.DEBTORS_BALANCE DEBTORS_BAL,vw.ACCRUED_INTEREST ACCRUED_INT,vw.LOAN_DATE LOAN_DATE,vw.CUSTOMER_ID CUSTOMER_ID,vw.TOTAL_INTEREST TOTAL_INT,vw.OTHER_CHARGES OTHER_CHARGE,vw.SETTLEMENT_VALUE SETTLE_VAL,vw.DUE_NO DUE_NO,vw.TOTAL_INSTALLMENT TOTAL_INSTAL,vw.maturity_date MATURITY_DT,vw.FROM_DUE DUE_FROM,vw.TO_DUE DUE_TO  from VIEW_OVERDUE_EXTRACT vw order by vw.CUSTOMER_NAME";
                //query = "select vw.LOAN_ID LOAN_ID,vw.CUSTOMER_NAME CUSTOMER_NAME,vw.BRANCH_NAME BRANCH_NAME,vw.BALANCE_PRINCIPAL PRINCIPLE_BAL,vw.DEBTORS_BALANCE DEBTORS_BAL,vw.ACCRUED_INTEREST ACCRUED_INT,vw.LOAN_DATE LOAN_DATE,vw.CUSTOMER_ID CUSTOMER_ID,vw.TOTAL_INTEREST TOTAL_INT,vw.OTHER_CHARGES OTHER_CHARGE,vw.SETTLEMENT_VALUE SETTLE_VAL,vw.DUE_NO DUE_NO,vw.TOTAL_INSTALLMENT TOTAL_INSTAL,vw.maturity_date MATURITY_DT,vw.FROM_DUE DUE_FROM,vw.TO_DUE DUE_TO  from VIEW_OVERDUE_EXTRACT vw order by CAST(vw.LOAN_ID AS int)";
                List<CustomerWiseReportProperties> custDataList = objDbConnectionHandler.GetRecords<CustomerWiseReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                               
                if (custDataList.Count() > 0)
                {
                    custwisebalResponse.custdtlList = custDataList;
                    custwisebalResponse.status.code = APIStatus.success;
                    custwisebalResponse.status.message = "Success";
                    custwisebalResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    custwisebalResponse.status.code = APIStatus.no_Data_Found;
                    custwisebalResponse.status.message = "No Data Found";
                    custwisebalResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                custwisebalResponse.status.flag = ProcessStatus.failed;
                custwisebalResponse.status.code = APIStatus.exception;
                custwisebalResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getCustomerWiseBalanceReport", "".ToString(), ex.Message, null);
            }
            return custwisebalResponse;
        }

        public CustomerWiseDtlResponse GetCustomerChargedtl(string loanID)
        {
            CustomerWiseDtlResponse custwisebalResponse = new CustomerWiseDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t.application_id Application_Id,t.loan_id LOAN_ID,t.sequence_id Sequence_Id,t.charge_id Charge_Id,t.charge_name CHARGE_NAME,t.charge_type CHARGE_TYPE,t.charge_amount CHARGE_AMOUNT,t.effective_amount EFFECTIVE_AMOUNT,t.tax_amount TAX_AMOUNT,t.net_amount NET_AMOUNT,t.PAID_DATE PAID_DATE,t.RECEIVED_AMOUNT RECEIVED_AMOUNT,t.SCHEME_BASED SCHEME_BASED from vw_loan_charge_dtl t where t.loan_id='"+ loanID +"'";
                List<ChargeDtlProperties> chgdtlList = objDbConnectionHandler.GetRecords<ChargeDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (chgdtlList.Count() > 0)
                {
                    custwisebalResponse.chargedtlList = chgdtlList;
                    custwisebalResponse.status.code = APIStatus.success;
                    custwisebalResponse.status.message = "Success";
                    custwisebalResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    custwisebalResponse.status.code = APIStatus.no_Data_Found;
                    custwisebalResponse.status.message = "No Data Found";
                    custwisebalResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                custwisebalResponse.status.flag = ProcessStatus.failed;
                custwisebalResponse.status.code = APIStatus.exception;
                custwisebalResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getChargeDtlReport", "".ToString(), ex.Message, null);
            }
            return custwisebalResponse;
        }
        public OverdueExtractResponse GetOverDueExtract(OverDueExtractRequest _overDueExtractRequest)
        {
            OverdueExtractResponse overdueExtractResponse = new OverdueExtractResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from VIEW_OVERDUE_EXTRACT where firm_id = " + _overDueExtractRequest.FIRM_ID + " and product_id = " + _overDueExtractRequest.PRODUCT_ID + " and to_date(overdue_date) =" +
                     "to_date('" + _overDueExtractRequest.AsOn_DT.ToShortDateString() + "','MM-dd-yyyy') ";
                List<OverdueExtractProperties> overdueList = objDbConnectionHandler.GetRecords<OverdueExtractProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (overdueList.Count() > 0)
                {
                    overdueExtractResponse.overdueList = overdueList;
                    overdueExtractResponse.status.code = APIStatus.success;
                    overdueExtractResponse.status.message = "Success";
                    overdueExtractResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    overdueExtractResponse.status.code = APIStatus.no_Data_Found;
                    overdueExtractResponse.status.message = "No Data Found";
                    overdueExtractResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                overdueExtractResponse.status.flag = ProcessStatus.failed;
                overdueExtractResponse.status.code = APIStatus.exception;
                overdueExtractResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getOverDueExtract", _overDueExtractRequest.ToString(), ex.Message, null);
            }
            return overdueExtractResponse;
        }
        public LoandetailsReportResponse GetLoanDetails(LoandetailsReportRequest loandetailsRequest)
        {
            LoandetailsReportResponse loandetailsResponse = new LoandetailsReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from VIEW_LOAN_DETAILS where firm_id = " + loandetailsRequest.FIRM_ID + " and product_id = " + loandetailsRequest.Product_ID + " and to_date(LOAN_DATE) between " +
                    "to_date('" + loandetailsRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and to_date('" + loandetailsRequest.TO_DT.ToShortDateString() + "','MM-dd-yyyy')";


                List<LoandetailsReportProperties> loandetailsList = objDbConnectionHandler.GetRecords<LoandetailsReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (loandetailsList.Count() > 0)
                {
                    loandetailsResponse.loandetailsList = loandetailsList;
                    loandetailsResponse.status.code = APIStatus.success;
                    loandetailsResponse.status.message = "Success";
                    loandetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loandetailsResponse.status.code = APIStatus.no_Data_Found;
                    loandetailsResponse.status.message = "No Data Found";
                    loandetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loandetailsResponse.status.flag = ProcessStatus.failed;
                loandetailsResponse.status.code = APIStatus.exception;
                loandetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getLoanDetails", loandetailsRequest.ToString(), ex.Message, null);
            }
            return loandetailsResponse;
        }

        public NPAReportResponse GetNPADetails(NPAReportRequest npadetailsRequest)
        {
            NPAReportResponse npadetailsResponse = new NPAReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from VIEW_NPA_DETAILS where firm_id = " + npadetailsRequest.FIRM_ID + " and product_id = " + npadetailsRequest.Product_ID + "";


                List<NPAReportProperties> npadetailsList = objDbConnectionHandler.GetRecords<NPAReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (npadetailsList.Count() > 0)
                {
                    npadetailsResponse.npadetailsList = npadetailsList;
                    npadetailsResponse.status.code = APIStatus.success;
                    npadetailsResponse.status.message = "Success";
                    npadetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    npadetailsResponse.status.code = APIStatus.no_Data_Found;
                    npadetailsResponse.status.message = "No Data Found";
                    npadetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                npadetailsResponse.status.flag = ProcessStatus.failed;
                npadetailsResponse.status.code = APIStatus.exception;
                npadetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/GetNPADetails", npadetailsRequest.ToString(), ex.Message, null);
            }
            return npadetailsResponse;
        }

        public DisbursementReportResponse GetDisbursementReportDetails(DisbursementReportRequest disbdetailsRequest)
        {
            DisbursementReportResponse disbdetailsResponse = new DisbursementReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from view_disbursement_details where firm_id = " + disbdetailsRequest.FIRM_ID + " and product_id = " + disbdetailsRequest.Product_ID + "";

                List<DisbursementReportProperties> disbrptdetailsList = objDbConnectionHandler.GetRecords<DisbursementReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (disbrptdetailsList.Count() > 0)
                {
                    disbdetailsResponse.disbreportList = disbrptdetailsList;
                    disbdetailsResponse.status.code = APIStatus.success;
                    disbdetailsResponse.status.message = "Success";
                    disbdetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbdetailsResponse.status.code = APIStatus.no_Data_Found;
                    disbdetailsResponse.status.message = "No Data Found";
                    disbdetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbdetailsResponse.status.flag = ProcessStatus.failed;
                disbdetailsResponse.status.code = APIStatus.exception;
                disbdetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/GetDisbursementDetails", disbdetailsRequest.ToString(), ex.Message, null);
            }
            return disbdetailsResponse;
        }

        public SettlementDetailsResponse GetSettlementDetls(SettlmentReportRequest settlementRequest)
        {
            SettlementDetailsResponse settlementdetailsResponse = new SettlementDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<settleProperties> settlementList = objDbConnectionHandler.GetRecords<settleProperties>("select fn_settlementData(" + settlementRequest.loan_ID + ",to_date('" + settlementRequest.SettlementDate.ToShortDateString() + "','MM-dd-yyyy')) Msg from dual", DbConnectionHandler.SQLMode.Query, null);

                if (settlementList.Count() > 0)
                {
                    string[] docstr = settlementList[0].Msg.Split('^');
                    settlementdetailsResponse.CustomerName = docstr[0];
                    settlementdetailsResponse.CustomerAddress = docstr[1];
                    settlementdetailsResponse.Locality = docstr[2];
                    settlementdetailsResponse.State = docstr[3];
                    settlementdetailsResponse.LoanAmount = Convert.ToInt32(docstr[4]);
                    settlementdetailsResponse.LoanDate = docstr[5];
                    settlementdetailsResponse.FuturePrinciple = Convert.ToInt32(docstr[6]);
                    settlementdetailsResponse.CurrentDue = Convert.ToInt32(docstr[7]);
                    settlementdetailsResponse.LateFee = Convert.ToInt32(docstr[8]);
                    settlementdetailsResponse.ChargesPending = Convert.ToInt32(docstr[9]);
                    settlementdetailsResponse.SettlementValue = Convert.ToInt32(docstr[10]);
                    settlementdetailsResponse.status.code = APIStatus.success;
                    settlementdetailsResponse.status.message = "Success";
                    settlementdetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    settlementdetailsResponse.status.code = APIStatus.no_Data_Found;
                    settlementdetailsResponse.status.message = "No Data Found";
                    settlementdetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                settlementdetailsResponse.status.flag = ProcessStatus.failed;
                settlementdetailsResponse.status.code = APIStatus.exception;
                settlementdetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getSettlementDetails", settlementRequest.ToString(), ex.Message, null);
            }
            return settlementdetailsResponse;
        }

        public OverdueReportResponse GetLoanOverDueDetails(OverDueReportRequest oddetailsRequest)
        {
            OverdueReportResponse oddetailsResponse = new OverdueReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from vw_odreport where firmid = " + oddetailsRequest.FIRM_ID + " and productid = " + oddetailsRequest.PRODUCT_ID+ "";


                List<LoanOverdueProperties> oddetailsList = objDbConnectionHandler.GetRecords<LoanOverdueProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (oddetailsList.Count() > 0)
                {
                    oddetailsResponse.lnoverdueList = oddetailsList;
                    oddetailsResponse.status.code = APIStatus.success;
                    oddetailsResponse.status.message = "Success";
                    oddetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    oddetailsResponse.status.code = APIStatus.no_Data_Found;
                    oddetailsResponse.status.message = "No Data Found";
                    oddetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                oddetailsResponse.status.flag = ProcessStatus.failed;
                oddetailsResponse.status.code = APIStatus.exception;
                oddetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getLoanOverDueDetails", oddetailsRequest.ToString(), ex.Message, null);
            }
            return oddetailsResponse;
        }

        public PortfolioExtractResponse GetPortfolioExtract(GeneralRequest generalRequest)
        {
            PortfolioExtractResponse portfolioExtractResponse = new PortfolioExtractResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from view_portfolio_extract where firm_id = " + generalRequest.FIRM_ID + " and product_id = " + generalRequest.PRODUCT_ID + "";
                List<PortfolioExtractProperties> portfolioList = objDbConnectionHandler.GetRecords<PortfolioExtractProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (portfolioList.Count() > 0)
                {
                    portfolioExtractResponse.portfolioList = portfolioList;
                    portfolioExtractResponse.status.code = APIStatus.success;
                    portfolioExtractResponse.status.message = "Success";
                    portfolioExtractResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    portfolioExtractResponse.status.code = APIStatus.no_Data_Found;
                    portfolioExtractResponse.status.message = "No Data Found";
                    portfolioExtractResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                portfolioExtractResponse.status.flag = ProcessStatus.failed;
                portfolioExtractResponse.status.code = APIStatus.exception;
                portfolioExtractResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getPortfolioExtract", generalRequest.ToString(), ex.Message, null);
            }
            return portfolioExtractResponse;
        }
        public DealerLoanDataResponse GetDealerLoanData(DealerLoanDataRequest dealerLoanDataRequest)
        {
            DealerLoanDataResponse dealerLoanResponse = new DealerLoanDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string query1 = string.Empty;
                string query2 = string.Empty;
                string query3 = string.Empty;
                string query4 = string.Empty;

                string[] docstr = dealerLoanDataRequest.checkbox.Split('*');

                if (docstr[0] == "1")
                {
                    query1 = " and dealer_id='" + dealerLoanDataRequest.dealer_id + "'";
                }
                if (docstr[1] == "2")
                {
                    query2 = "and DISBURSAL_DATE >= to_date('" + dealerLoanDataRequest.Loan_FROM_DT + "', 'MM-dd-yyyy') and DISBURSAL_DATE <= to_date('" + dealerLoanDataRequest.Loan_TO_DT + "', 'MM-dd-yyyy')";

                }
                if (docstr[2] == "3")
                {
                    query3 = " and to_date(PAID_DATE) between " +
                     "to_date('" + dealerLoanDataRequest.Paid_FROM_DT + "','MM-dd-yyyy') and to_date('" + dealerLoanDataRequest.Paid_TO_DT + "','MM-dd-yyyy')";
                }
                if (docstr[3] == "4")
                {
                    query4 = " and branch_id= '" + dealerLoanDataRequest.branch_id + "'";
                }
                query = "select * from vw_dealreloandata where 1=1 " + query1 + "" + query2 + "" + query3 + "" + query4 + "";
                List<DealerLoanDataProperties> dealerloanList = objDbConnectionHandler.GetRecords<DealerLoanDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (dealerloanList.Count() > 0)
                {
                    dealerLoanResponse.dealerloanList = dealerloanList;
                    dealerLoanResponse.status.code = APIStatus.success;
                    dealerLoanResponse.status.message = "Success";
                    dealerLoanResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerLoanResponse.status.code = APIStatus.no_Data_Found;
                    dealerLoanResponse.status.message = "No Data Found";
                    dealerLoanResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dealerLoanResponse.status.flag = ProcessStatus.failed;
                dealerLoanResponse.status.code = APIStatus.exception;
                dealerLoanResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getDealerLoanData", dealerLoanDataRequest.ToString(), ex.Message, null);
            }
            return dealerLoanResponse;
        }
        public LatePaymentReportResponse GetLatePayment(LatePaymentReportRequest latePaymentRequest)
        {
            LatePaymentReportResponse latePaymentResponse = new LatePaymentReportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from vw_latePayment where loan_id= " + latePaymentRequest.loan_ID + " and to_date(due_date) between " +
                     "to_date('" + latePaymentRequest.FROM_DT.ToShortDateString() + "','MM-dd-yyyy') and to_date('" + latePaymentRequest.TO_DT.ToShortDateString() + "','MM-dd-yyyy')";

                List<LatePaymentReportProperties> latepaymentList = objDbConnectionHandler.GetRecords<LatePaymentReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (latepaymentList.Count() > 0)
                {
                    latePaymentResponse.latePaymentList = latepaymentList;
                    latePaymentResponse.status.code = APIStatus.success;
                    latePaymentResponse.status.message = "Success";
                    latePaymentResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    latePaymentResponse.status.code = APIStatus.no_Data_Found;
                    latePaymentResponse.status.message = "No Data Found";
                    latePaymentResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                latePaymentResponse.status.flag = ProcessStatus.failed;
                latePaymentResponse.status.code = APIStatus.exception;
                latePaymentResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getLatePayment", latePaymentRequest.ToString(), ex.Message, null);
            }
            return latePaymentResponse;
        }

        public DocumentResponse GetPDDocList(PDDDetailsRequest pdddtlRequest)
        {
            DocumentResponse docResponse = new DocumentResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string query1 = string.Empty;
                query = "select * from VIEW_PDD_DETAILS where loan_id='"+ pdddtlRequest.LOAN_ID + "'";
                query1 = "select distinct * from VIEW_PDD_CUST_DETAILS where loan_id='" + pdddtlRequest.LOAN_ID + "'";

                List<PDDocumentReportProperties> pdddocList = objDbConnectionHandler.GetRecords<PDDocumentReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<CustomerDetailsProperties> custlist = objDbConnectionHandler.GetRecords<CustomerDetailsProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (pdddocList.Count() > 0)
                {
                    docResponse.pddrptlist = pdddocList;
                    docResponse.custList = custlist;
                    docResponse.status.code = APIStatus.success;
                    docResponse.status.message = "Success";
                    docResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    docResponse.status.code = APIStatus.no_Data_Found;
                    docResponse.status.message = "No Data Found";
                    docResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                docResponse.status.flag = ProcessStatus.failed;
                docResponse.status.code = APIStatus.exception;
                docResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getPDDReportDetails", pdddtlRequest.ToString(), ex.Message, null);
            }
            return docResponse;
        }
        public DisbursalPaymentDtlResponse GetDisbursalPaymentDtl(DisbursalPaymentDtlRequest disbursalPaymentRequest)
        {
            DisbursalPaymentDtlResponse disbursalPaymentResponse = new DisbursalPaymentDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string query1 = string.Empty;
                string query2 = string.Empty;
                string query3 = string.Empty;

                string[] docstr = disbursalPaymentRequest.checkbox.Split('*');

                if (docstr[0] == "1")
                {
                    query1 = " and loan_id='" + disbursalPaymentRequest.loan_id + "'";
                }
                if (docstr[1] == "2")
                {
                    query2 = "and Disbursal_date >= to_date('" + disbursalPaymentRequest.Disbursal_FROM_DT + "', 'MM-dd-yyyy') and DISBURSAL_DATE <= to_date('" + disbursalPaymentRequest.Disbursal_TO_DT + "', 'MM-dd-yyyy')";
                }
                if (docstr[2] == "3")
                {
                    query3 = " and branch_id= '" + disbursalPaymentRequest.branch_id + "'";
                }
                query = "select * from vw_disbursalpayment where 1=1 " + query1 + "" + query2 + "" + query3 + " "; 


                List<DisbursalPaymentDtlProperties> disbursalPaymentList = objDbConnectionHandler.GetRecords<DisbursalPaymentDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (disbursalPaymentList.Count() > 0)
                {
                    disbursalPaymentResponse.disbursalPaymentDtlList = disbursalPaymentList;
                    disbursalPaymentResponse.status.code = APIStatus.success;
                    disbursalPaymentResponse.status.message = "Success";
                    disbursalPaymentResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursalPaymentResponse.status.code = APIStatus.no_Data_Found;
                    disbursalPaymentResponse.status.message = "No Data Found";
                    disbursalPaymentResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursalPaymentResponse.status.flag = ProcessStatus.failed;
                disbursalPaymentResponse.status.code = APIStatus.exception;
                disbursalPaymentResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getDisbursalPaymentDtl", disbursalPaymentRequest.ToString(), ex.Message, null);
            }
            return disbursalPaymentResponse;
        }

        public ReportDetailsResponse GetReportDetails(int productID)
        {
            ReportDetailsResponse reportDetailsResponse = new ReportDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from TBL_REPORT_MASTER where status=1 and product_id = " + productID + " order by report_name";
                List<ReportDetailsProperties> reportdtlList = objDbConnectionHandler.GetRecords<ReportDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (reportdtlList.Count() > 0)
                {
                    reportDetailsResponse.reportDetailsList = reportdtlList;
                    reportDetailsResponse.status.code = APIStatus.success;
                    reportDetailsResponse.status.message = "Success";
                    reportDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    reportDetailsResponse.status.code = APIStatus.no_Data_Found;
                    reportDetailsResponse.status.message = "No Data Found";
                    reportDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reportDetailsResponse.status.flag = ProcessStatus.failed;
                reportDetailsResponse.status.code = APIStatus.exception;
                reportDetailsResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getReportDetails", "".ToString(), ex.Message, null);
            }
            return reportDetailsResponse;
        }
        public CreditBuraueResponse GetCreditBuraueReport(int type)
        {
            CreditBuraueResponse creditBuraueResponse = new CreditBuraueResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string strings;
                List<CreditBuraueProperties> creditBuraueList = new List<CreditBuraueProperties>();
                //DynamicParameters param1 = new DynamicParameters();
                //param1.Add("Type", type, DbType.Int32, ParameterDirection.Input, 4);
                //param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                //objDbConnectionHandler.ExecuteNonQuery("SP_CREDIT_SCORE_DATA", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                //strings = param1.Get<string>("OutputMessage").ToString();
                //if (strings == "1")
                //{
                    if (type == 1)
                        query = "select * from cibil_data";
                    else if (type == 2)
                        query = "select * from experia_data";
                    else if (type == 3)
                        query = "select * from equifax_data";

                    creditBuraueList = objDbConnectionHandler.GetRecords<CreditBuraueProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //}
                if (creditBuraueList.Count() > 0)
                {
                    creditBuraueResponse.creditBuraueList = creditBuraueList;
                    creditBuraueResponse.status.code = APIStatus.success;
                    creditBuraueResponse.status.message = "Success";
                    creditBuraueResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    creditBuraueResponse.status.code = APIStatus.no_Data_Found;
                    creditBuraueResponse.status.message = "No Data Found";
                    creditBuraueResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                creditBuraueResponse.status.flag = ProcessStatus.failed;
                creditBuraueResponse.status.code = APIStatus.exception;
                creditBuraueResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/getCreditBuraueReport", "".ToString(), ex.Message, null);
            }
            return creditBuraueResponse;
        }
        //private LineChartResponse getDisbursementLineChartData(lineChartRequest chartRequest)
        //{
        //    LineChartResponse lineChartResponse = new LineChartResponse();
        //    List<LineChartDetails> lineChart = new List<LineChartDetails>();
        //    List<LineChartProperties> lineCharts = new List<LineChartProperties>();
        //    try
        //    {
        //        if (chartRequest.flag == 1)
        //        {
        //            if (chartRequest.productId == 0)
        //            {
        //                lineChart = dbConnectionHandler.GetRecords<LineChartDetails>("select aa.month_id,aa.week_id, aa.month_name,aa.week_name,nvl(xx.amount, 0) amount," +
        //                    "nvl(xx.count, 0) count from month_week aa left outer join (select to_char(t.disbursed_date, 'MM') Month_id,to_char(t.disbursed_date, 'W')" +
        //                    " Week_id,to_char(t.disbursed_date, 'Month') Month,'Week ' || to_char(t.disbursed_date, 'W') Week,sum(t.disbused_amount) Amount,count(*) Count" +
        //                    " from vw_disbursement_details t where  t.status_id = 6 and to_date(t.disbursed_date) between last_day(add_months(sysdate,-3))+1 and last_day(sysdate)" +
        //                    " group by to_char(t.disbursed_date, 'MM'),to_char(t.disbursed_date, 'W'),to_char(t.disbursed_date, 'Month'),'Week ' || to_char(t.disbursed_date, 'W'))" +
        //                    " xx on (aa.month_id = xx.month_id and aa.week_id = xx.week_id) where aa.month_id in (select to_number(to_char(tt.disbursed_date,'MM')) from" +
        //                    " vw_disbursement_details tt where to_date (tt.disbursed_date) between last_day(add_months(sysdate,-3))+1 and last_day(sysdate)) order by" +
        //                    " aa.month_id,aa.week_id", DbConnectionHandler.SQLMode.Query, null).ToList();
        //            }
        //            else
        //            {
        //                lineChart = dbConnectionHandler.GetRecords<LineChartDetails>("select aa.month_id,aa.week_id, aa.month_name,aa.week_name,nvl(xx.amount, 0) amount," +
        //                                       "nvl(xx.count, 0) count from month_week aa left outer join (select to_char(t.disbursed_date, 'MM') Month_id,to_char(t.disbursed_date, 'W')" +
        //                                       " Week_id,to_char(t.disbursed_date, 'Month') Month,'Week ' || to_char(t.disbursed_date, 'W') Week,sum(t.disbused_amount) Amount,count(*) Count" +
        //                                       " from vw_disbursement_details t where t.product_type= " + chartRequest.productId + " and t.status_id = 6 and to_date(t.disbursed_date) between last_day(add_months(sysdate,-3))+1 and last_day(sysdate)" +
        //                                       " group by to_char(t.disbursed_date, 'MM'),to_char(t.disbursed_date, 'W'),to_char(t.disbursed_date, 'Month'),'Week ' || to_char(t.disbursed_date, 'W'))" +
        //                                       " xx on (aa.month_id = xx.month_id and aa.week_id = xx.week_id) where aa.month_id in (select to_number(to_char(tt.disbursed_date,'MM')) from" +
        //                                       " vw_disbursement_details tt where tt.product_type=" + chartRequest.productId + " and to_date (tt.disbursed_date) between last_day(add_months(sysdate,-3))+1 and last_day(sysdate)) order by" +
        //                                       " aa.month_id,aa.week_id", DbConnectionHandler.SQLMode.Query, null).ToList();
        //            }
        //            List<LineChartDetails> months = new List<LineChartDetails>();
        //            var monthGroup = lineChart.GroupBy(a => a.Month_name).ToList();
        //            for (int i = 0; i < monthGroup.Count; i++)
        //            {
        //                months = lineChart.Where(g => g.Month_name == monthGroup[i].Key).Select(f => f).ToList();
        //                LineChartProperties lineChartItem = new LineChartProperties();
        //                lineChartItem.Name = monthGroup[i].Key;
        //                List<LineChartData> lineChartDatas = new List<LineChartData>();
        //                LineChartData LineChartDataItem = new LineChartData();
        //                for (int j = 0; j < months.Count; j++)
        //                {
        //                    LineChartDataItem = new LineChartData();
        //                    LineChartDataItem.Week = months[j].Week_Name;
        //                    LineChartDataItem.Amount = months[j].Amount;
        //                    LineChartDataItem.Count = months[j].count;
        //                    lineChartDatas.Add(LineChartDataItem);
        //                }
        //                lineChartItem.Data = lineChartDatas;
        //                lineCharts.Add(lineChartItem);
        //            }

        //        }
        //        else
        //        {
        //            lineChartResponse.Status.code = APIStatus.invalidParameter;
        //            lineChartResponse.Status.message = "Please provide a valid search option 1 - Lead Data ";
        //            lineChartResponse.Status.flag = ProcessStatus.success;
        //            return lineChartResponse;
        //        }
        //        lineChartResponse.lineChartsData = lineCharts;
        //        lineChartResponse.Status.message = lineChartResponse.lineChartsData.Count > 0 ? "Success" : "No data found";
        //        lineChartResponse.Status.code = lineChartResponse.lineChartsData.Count > 0 ? APIStatus.success : APIStatus.No_Data_Found;
        //        lineChartResponse.Status.flag = ProcessStatus.success;
        //        return lineChartResponse;
        //    }
        //    catch (Exception ex)
        //    {
        //        lineChartResponse.Status.code = APIStatus.failed;
        //        lineChartResponse.Status.message = ex.Message;
        //        lineChartResponse.Status.flag = ProcessStatus.failed;
        //        return lineChartResponse;
        //    }
        //}


        //getAccountNo

        public AccountResponse GetLoanAccountNo()
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            AccountResponse objResponse = new AccountResponse();
            try
            {
                string query = "select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=501 and t.module_id=3";
                string AccountNo = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                //return Accoun
                if (!string.IsNullOrEmpty(AccountNo))
                {
                    objResponse.AccountNo = AccountNo;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.no_Data_Found;
                    objResponse.status.message = "No Data Found";
                    objResponse.status.flag = ProcessStatus.success;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/GetAccountNo", "".ToString(), ex.Message, null);
            }
            return objResponse;
        }
        public GetReportResponse GetReportsUser(GetReportRequest request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            GetReportResponse response = new GetReportResponse();
            string query = "";
            List<GetReportProperties> result = new List<GetReportProperties>();
            try
            {
                // query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON  from role_function_details t1, function_master t2 where t1.function_id = t2.function_id and (t1.status_id =4) and t2.product_id = "+ request.ProductID +"  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id and t4.emp_code = '"+ request.UserID +"') order by t1.function_id";
                //query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON,rpm.*  from role_function_details t1, function_master t2,tbl_report_master rpm where t1.function_id = t2.function_id   and (t1.status_id = 4)  and t2.product_id = " + request.ProductID + "  and upper(t2.function_name)=upper(rpm.report_name)  and t2.product_id=rpm.product_id  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id  and t4.emp_code = '" + request.UserID + "') and rpm.status=1 order by t1.function_id";
                //query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON,rpm.*  from role_function_details t1, function_master t2,tbl_report_master rpm where t1.function_id = t2.function_id   and (t1.status_id = 1)  and t2.product_id = " + request.ProductID + "  and upper(t2.function_name)=upper(rpm.report_name)  and t2.product_id=rpm.product_id  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id  and t4.emp_code = '" + request.UserID + "') and rpm.status=1 order by t1.function_id";
                query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON,rpm.*  from role_function_details t1, function_master t2,tbl_report_master rpm where t1.function_id = t2.function_id  and t2.product_id = " + request.ProductID + "  and upper(t2.function_name)=upper(rpm.report_name)  and t2.product_id=rpm.product_id  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id  and t4.emp_code = '" + request.UserID + "') and rpm.status=1 and rpm.LMS_REPORT_FLAG=1 order by t1.function_id";

                result = objDbConnectionHandler.GetRecords<GetReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (result.Count > 0)
                {
                    response.resultset = result;
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";

                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }
                return response;

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Reports/GetReportsUser", request.ToString(), ex.Message, null);
                return response;
            }

        }
    }
}
