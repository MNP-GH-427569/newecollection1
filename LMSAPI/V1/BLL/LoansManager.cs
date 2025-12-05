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
    public class LoansManager
    {
       
        public PaymentModeResponse GetPaymentModes(GeneralRequest _generalRequest,int flag)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select t.payment_mode_id,t.payment_mode,t.ledger_id from payment_mode t where (t.status_id=1 or t.status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t.payment_mode";
                else
                    query = "select t.payment_mode_id,t.payment_mode,t.ledger_id from payment_mode t where (t.status_id=1 or t.status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " and clearance_method=1 order by t.payment_mode";
                List<PaymentModeProperties> paymentModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (paymentModeList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = paymentModeList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
            }
            return paymentModeResponse;
        }
        public PaymentModeResponse GetModesOfPayment(GeneralRequest _generalRequest, int flag)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select query from tbl_query_table where q_id=31";
                else
                    query = "select query from tbl_query_table where q_id=32";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":l1", _generalRequest.FIRM_ID.ToString()).Replace(":l2", _generalRequest.PRODUCT_ID.ToString());
                List<PaymentModeProperties> paymentModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);
                if (paymentModeList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = paymentModeList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
            }
            return paymentModeResponse;
        }
        public AccountSearchResponse GetAccountList(AccountSearchRequest _accountSearchRequest)
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select account_no,account_name from account_profile t where account_no=" + _accountSearchRequest.Account_No + " order by account_name";

                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
            }
            return accountSearchResponse;
        }
        public AccountSearchResponse GetAccountList1(AccountSearchRequest _accountSearchRequest)
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 20";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":an1", _accountSearchRequest.Account_No.ToString());


                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
            }
            return accountSearchResponse;
        }
        public AccountSearchResponse GetAllAccountList(FirmRequest _firmRequest)
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t1.account_no,t1.account_name from account_profile t1,account_Status t2 where t1.account_no = t2.account_no and t2.firm_id = " + _firmRequest.FIRM_ID + " and t2.branch_id = 0 order by t1.account_name";

                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
            }
            return accountSearchResponse;
        }
        public AccountSearchResponse GetAllAccountList1(FirmRequest _firmRequest)
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=40", DbConnectionHandler.SQLMode.Query, null);
                query = query.Replace(":fi", _firmRequest.FIRM_ID.ToString());


                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
            }
            return accountSearchResponse;
        }
        public SubAccountSearchResponse GetSubAccountList(SubAccountSearchRequest _subAccountSearchRequest)
        {
            SubAccountSearchResponse subAccountSearchResponse = new SubAccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select account_no,account_name from subsidary_master t where parent_acc=" + _subAccountSearchRequest.Account_No + " and branch_id=" + _subAccountSearchRequest.Branch_ID + " and firm_id=" + _subAccountSearchRequest.Firm_ID + " order by account_name";

                List<SubAccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<SubAccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    subAccountSearchResponse.accountList = accountList;
                    subAccountSearchResponse.status.code = APIStatus.success;
                    subAccountSearchResponse.status.message = "Success";
                    subAccountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    subAccountSearchResponse.status.code = APIStatus.no_Data_Found;
                    subAccountSearchResponse.status.message = "No Data Found";
                    subAccountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                subAccountSearchResponse.status.flag = ProcessStatus.failed;
                subAccountSearchResponse.status.code = APIStatus.exception;
                subAccountSearchResponse.status.message = "Internal Server Error";
            }
            return subAccountSearchResponse;
        }
        public SubAccountSearchResponse GetListOfSubAccount(SubAccountSearchRequest _subAccountSearchRequest)
        {
            SubAccountSearchResponse subAccountSearchResponse = new SubAccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select query from tbl_query_table where q_id=33";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":an", _subAccountSearchRequest.Account_No.ToString()).Replace(":bi", _subAccountSearchRequest.Branch_ID.ToString()).Replace(":fi", _subAccountSearchRequest.Firm_ID.ToString());
                List<SubAccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<SubAccountSearchProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    subAccountSearchResponse.accountList = accountList;
                    subAccountSearchResponse.status.code = APIStatus.success;
                    subAccountSearchResponse.status.message = "Success";
                    subAccountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    subAccountSearchResponse.status.code = APIStatus.no_Data_Found;
                    subAccountSearchResponse.status.message = "No Data Found";
                    subAccountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                subAccountSearchResponse.status.flag = ProcessStatus.failed;
                subAccountSearchResponse.status.code = APIStatus.exception;
                subAccountSearchResponse.status.message = "Internal Server Error";
            }
            return subAccountSearchResponse;
        }
        public PendingCollectionResponse GetPendingCollections(LoanDataRequest _loanDataRequest)
        {
            PendingCollectionResponse pendingCollectionResponse = new PendingCollectionResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _loanDataRequest.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                query = "select a.payment_mode,sum(t.collection_amount) Collection_Amount from loan_collection_master t,payment_mode a where t.Collection_status=2 and a.payment_mode_id=t.instrument_id and t.loan_id='" + _loanDataRequest.Loan_ID + "' and t.product_id = " + productid + " and t.firm_id = " + _loanDataRequest.FIRM_ID + " group by payment_mode order by payment_mode";

                List<PendingCollectionProperties> pendingCollectionList = objDbConnectionHandler.GetRecords<PendingCollectionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendingCollectionList.Count() > 0)
                {
                    pendingCollectionResponse.pendingCollectionList = pendingCollectionList;
                    pendingCollectionResponse.status.code = APIStatus.success;
                    pendingCollectionResponse.status.message = "Success";
                    pendingCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pendingCollectionResponse.status.code = APIStatus.no_Data_Found;
                    pendingCollectionResponse.status.message = "No Data Found";
                    pendingCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pendingCollectionResponse.status.flag = ProcessStatus.failed;
                pendingCollectionResponse.status.code = APIStatus.exception;
                pendingCollectionResponse.status.message = "Internal Server Error";
            }
            return pendingCollectionResponse;
        }
        public PendingCollectionResponse GetPendingCollections1(LoanDataRequest _loanDataRequest)
        {
            PendingCollectionResponse pendingCollectionResponse = new PendingCollectionResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string productid = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=22", DbConnectionHandler.SQLMode.Query, null);
                productid=productid.Replace(":li1", _loanDataRequest.Loan_ID.ToString());
                query = "select query from tbl_query_table where q_id=23";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":li", _loanDataRequest.Loan_ID.ToString()).Replace(":pi", _loanDataRequest.Product_ID.ToString()).Replace(":fi", _loanDataRequest.FIRM_ID.ToString());

                List<PendingCollectionProperties> pendingCollectionList = objDbConnectionHandler.GetRecords<PendingCollectionProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);
                if (pendingCollectionList.Count() > 0)
                {
                    pendingCollectionResponse.pendingCollectionList = pendingCollectionList;
                    pendingCollectionResponse.status.code = APIStatus.success;
                    pendingCollectionResponse.status.message = "Success";
                    pendingCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pendingCollectionResponse.status.code = APIStatus.no_Data_Found;
                    pendingCollectionResponse.status.message = "No Data Found";
                    pendingCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pendingCollectionResponse.status.flag = ProcessStatus.failed;
                pendingCollectionResponse.status.code = APIStatus.exception;
                pendingCollectionResponse.status.message = "Internal Server Error";
            }
            return pendingCollectionResponse;
        }
        public PendingChargeResponse GetPendingCharges(LoanDataRequest _loanDataRequest)
        {
            PendingChargeResponse pendingChargeResponse = new PendingChargeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                //query = "select a.charge_id,a.charge_description charge_description,sum((t.charge_amount+t.tax_amount)-t.amount_rcvd) ChargeAmt from loan_charge_detail t,CHARGE_MASTER a where a.charge_id=t.charge_id and (t.charge_amount+t.tax_amount)-t.amount_rcvd<>0 and t.status<>0 and t.loan_id='" + _loanDataRequest.Loan_ID + "' and t.product_id = " + _loanDataRequest.Product_ID + " and t.firm_id = " + _loanDataRequest.FIRM_ID + " group by charge_description,a.charge_id order by charge_description";
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _loanDataRequest.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                query = "select a.charge_id,a.charge_description charge_description,sum(t.net_amount - t.received_amount) ChargeAmt from loan_charge_dtl t, CHARGE_MASTER a,loan_master l where a.charge_id = t.charge_id and t.application_id = l.application_id and t.net_amount - t.received_amount <> 0 and l.loan_id='" + _loanDataRequest.Loan_ID + "' and l.product_id = " + productid + " and l.firm_id = " + _loanDataRequest.FIRM_ID + " group by charge_description,a.charge_id order by charge_description";
                
                List<PendingChargeProperties> pendingChgList = objDbConnectionHandler.GetRecords<PendingChargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendingChgList.Count() > 0)
                {
                    pendingChargeResponse.pendingChgList = pendingChgList;
                    pendingChargeResponse.status.code = APIStatus.success;
                    pendingChargeResponse.status.message = "Success";
                    pendingChargeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pendingChargeResponse.status.code = APIStatus.no_Data_Found;
                    pendingChargeResponse.status.message = "No Data Found";
                    pendingChargeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pendingChargeResponse.status.flag = ProcessStatus.failed;
                pendingChargeResponse.status.code = APIStatus.exception;
                pendingChargeResponse.status.message = "Internal Server Error";
            }
            return pendingChargeResponse;
        }
        public PendingChargeResponse GetPendingCharges1(LoanDataRequest _loanDataRequest)
        {
            PendingChargeResponse pendingChargeResponse = new PendingChargeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                //query = "select a.charge_id,a.charge_description charge_description,sum((t.charge_amount+t.tax_amount)-t.amount_rcvd) ChargeAmt from loan_charge_detail t,CHARGE_MASTER a where a.charge_id=t.charge_id and (t.charge_amount+t.tax_amount)-t.amount_rcvd<>0 and t.status<>0 and t.loan_id='" + _loanDataRequest.Loan_ID + "' and t.product_id = " + _loanDataRequest.Product_ID + " and t.firm_id = " + _loanDataRequest.FIRM_ID + " group by charge_description,a.charge_id order by charge_description";
                string productid = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=22", DbConnectionHandler.SQLMode.Query, null);
                productid = productid.Replace(":li1", _loanDataRequest.Loan_ID.ToString());
                query = "select query from tbl_query_table where q_id=25";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":l1", _loanDataRequest.Loan_ID.ToString()).Replace(":pi", _loanDataRequest.Product_ID.ToString()).Replace(":fi", _loanDataRequest.FIRM_ID.ToString());
                List<PendingChargeProperties> pendingChgList = objDbConnectionHandler.GetRecords<PendingChargeProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);
                if (pendingChgList.Count() > 0)
                {
                    pendingChargeResponse.pendingChgList = pendingChgList;
                    pendingChargeResponse.status.code = APIStatus.success;
                    pendingChargeResponse.status.message = "Success";
                    pendingChargeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pendingChargeResponse.status.code = APIStatus.no_Data_Found;
                    pendingChargeResponse.status.message = "No Data Found";
                    pendingChargeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pendingChargeResponse.status.flag = ProcessStatus.failed;
                pendingChargeResponse.status.code = APIStatus.exception;
                pendingChargeResponse.status.message = "Internal Server Error";
            }
            return pendingChargeResponse;
        }
        public LoanSearchResponse GetLoanData(LoanSearchRequest loanSearchRequest)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {               
                string query = string.Empty;
                // query = "select t.loan_id loan_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + loanSearchRequest.SEARCH_DATA + "'", DbConnectionHandler.SQLMode.Query, null);
                    query = "select t.BRANCH_ID,t.loan_id loan_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.APPLICATION_ID from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + productid + " order by t.customer_name";
                }
                else
                {
                    query = "select t.BRANCH_ID,t.loan_id loan_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.APPLICATION_ID from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                List<LoanSearchProperties> loanDataList = objDbConnectionHandler.GetRecords<LoanSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;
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
            }
            return loanSearchResponse;
        }
        public LoanSearchResponse GetDataOfLoan(LoanSearchRequest loanSearchRequest)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                // query = "select t.loan_id loan_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    string productid = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=8", DbConnectionHandler.SQLMode.Query, null);
                    productid = productid.Replace(":l1", loanSearchRequest.SEARCH_DATA.ToString());
                    query = "select query from tbl_query_table where q_id=9";
                }
                else
                {
                    query = "select query from tbl_query_table where q_id=10";
                }
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":st", loanSearchRequest.SEARCH_TYPE.ToString()).Replace(":sd", loanSearchRequest.SEARCH_DATA.ToString()).Replace(":l2", loanSearchRequest.FIRM_ID.ToString()).Replace(":l3", loanSearchRequest.PRODUCT_ID.ToString());
                List<LoanSearchProperties> loanDataList = objDbConnectionHandler.GetRecords<LoanSearchProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;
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
            }
            return loanSearchResponse;
        }
        public InstallmentPendingResponse GetPendingInstallments(LoanDataRequest _loanDataRequest)
        {
            InstallmentPendingResponse installmentPendingResponse = new InstallmentPendingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //GetDateManager getDateManager = new GetDateManager();
                //getDateManager.getDateDetails()

                DateTime curdate = Convert.ToDateTime(_loanDataRequest.Cur_Date);
               // DateTime curdate = objDbConnectionHandler.GetRecord<DateTime>("select to_date(date1) from get_date", DbConnectionHandler.SQLMode.Query, null);
                string curDate1 = curdate.ToString("dd/MM/yyyy");// Convert.ToDateTime(curdate);
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _loanDataRequest.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                query = "select installment_no, installment_amount,due_Date, principal_amount, interest_amount,service_amount,VAP_AMOUNT,LATE_FEE-LATE_FEE_RCVD+fn_Overdue('" + _loanDataRequest.Loan_ID + "',to_date('" + curDate1 + "', 'dd/MM/yyyy'),installment_no) Over_Due,PRINCIPAL_RCVD+INTEREST_RCVD as COLLECTED_AMOUNT,PRINCIPAL_AMOUNT+ACTUAL_INTEREST+fn_Overdue('" + _loanDataRequest.Loan_ID + "',to_date('" + curDate1 + "', 'dd/MM/yyyy'),installment_no)-(PRINCIPAL_RCVD+INTEREST_RCVD)+LATE_FEE-LATE_FEE_RCVD net_due from loan_installment_dtl t where t.loan_id='" + _loanDataRequest.Loan_ID + "' and t.product_id = " + productid + " and t.firm_id = " + _loanDataRequest.FIRM_ID + " and to_date(t.c_due_date) <= to_date(last_day(to_date('" + curDate1 + "', 'dd/MM/yyyy'))) and PRINCIPAL_AMOUNT-PRINCIPAL_RCVD+ACTUAL_INTEREST-INTEREST_RCVD<>0 order by installment_no";


                List<InstallmentPendingProperties> pendingInstlList = objDbConnectionHandler.GetRecords<InstallmentPendingProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendingInstlList.Count() > 0)
                {
                    installmentPendingResponse.installmentPendingList = pendingInstlList;
                    installmentPendingResponse.status.code = APIStatus.success;
                    installmentPendingResponse.status.message = "Success";
                    installmentPendingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    installmentPendingResponse.status.code = APIStatus.no_Data_Found;
                    installmentPendingResponse.status.message = "No Data Found";
                    installmentPendingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                installmentPendingResponse.status.flag = ProcessStatus.failed;
                installmentPendingResponse.status.code = APIStatus.exception;
                installmentPendingResponse.status.message = "Internal Server Error";
            }
            return installmentPendingResponse;
        }
        public InstallmentPendingResponse GetPendingInstallments1(LoanDataRequest _loanDataRequest)
        {
            InstallmentPendingResponse installmentPendingResponse = new InstallmentPendingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //GetDateManager getDateManager = new GetDateManager();
                //getDateManager.getDateDetails()

                DateTime curdate = Convert.ToDateTime(_loanDataRequest.Cur_Date);
                // DateTime curdate = objDbConnectionHandler.GetRecord<DateTime>("select to_date(date1) from get_date", DbConnectionHandler.SQLMode.Query, null);
                string curDate1 = curdate.ToString("dd/MM/yyyy");// Convert.ToDateTime(curdate);
                string productid = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=22", DbConnectionHandler.SQLMode.Query, null);
                productid = productid.Replace(":li1", _loanDataRequest.Loan_ID.ToString());
                query = "select query from tbl_query_table where q_id=26";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":li", _loanDataRequest.Loan_ID.ToString()).Replace(":dt", _loanDataRequest.Cur_Date.ToString()).Replace(":pi", _loanDataRequest.Product_ID.ToString()).Replace(":fi", _loanDataRequest.FIRM_ID.ToString());


                List<InstallmentPendingProperties> pendingInstlList = objDbConnectionHandler.GetRecords<InstallmentPendingProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendingInstlList.Count() > 0)
                {
                    installmentPendingResponse.installmentPendingList = pendingInstlList;
                    installmentPendingResponse.status.code = APIStatus.success;
                    installmentPendingResponse.status.message = "Success";
                    installmentPendingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    installmentPendingResponse.status.code = APIStatus.no_Data_Found;
                    installmentPendingResponse.status.message = "No Data Found";
                    installmentPendingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                installmentPendingResponse.status.flag = ProcessStatus.failed;
                installmentPendingResponse.status.code = APIStatus.exception;
                installmentPendingResponse.status.message = "Internal Server Error";
            }
            return installmentPendingResponse;
        }
        public LoanOutstandingResponse GetLoanOutstandingDetails(LoanDataRequest _loanDataRequest)
        {
            LoanOutstandingResponse loanOutstandingResponse = new LoanOutstandingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                int productid = objDbConnectionHandler.GetRecord<int>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _loanDataRequest.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                string loanData = objDbConnectionHandler.GetRecord<string>("select  fn_LoanDetails_wv('" + _loanDataRequest.Loan_ID + "'," + productid + "," + _loanDataRequest.FIRM_ID + ","+ _loanDataRequest.WAIVER_AMOUNT +") from dual", DbConnectionHandler.SQLMode.Query, null);
               
                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('^');
                    List<LoanOutstandingProperties> loanOutstandingList = new List<LoanOutstandingProperties>();
                    LoanOutstandingProperties loanOutstandingProperties = new LoanOutstandingProperties();
                    loanOutstandingProperties.CUST_NAME = loanDetails[0];
                    loanOutstandingProperties.LOAN_AMT =Convert.ToDecimal(loanDetails[1]);
                    loanOutstandingProperties.LOAN_DATE =Convert.ToDateTime(loanDetails[2]);
                    loanOutstandingProperties.LOAN_BALANCE =Convert.ToDecimal(loanDetails[3]);
                    loanOutstandingProperties.DEBTORS_BALANCE = Convert.ToDecimal(loanDetails[4]);
                    loanOutstandingProperties.DUE_NO =Convert.ToInt32(loanDetails[5]);
                    loanOutstandingProperties.ADVANCE_AMT = Convert.ToDecimal(loanDetails[6]);
                    loanOutstandingProperties.AMOUNTPENDING_CLEARANCE = Convert.ToDecimal(loanDetails[7]);
                    loanOutstandingProperties.CHARGES_PENDING =Convert.ToDecimal(loanDetails[8]);
                    loanOutstandingProperties.CHARGE_RECEIVED =Convert.ToDecimal(loanDetails[9]);
                    loanOutstandingProperties.LATEFEE_PENDING =Convert.ToDecimal(loanDetails[10]);
                    loanOutstandingProperties.LATEFEE_RECEIVED = Convert.ToDecimal(loanDetails[11]);
                    loanOutstandingProperties.NOOF_BOUNCES = Convert.ToInt32(loanDetails[12]);
                    loanOutstandingProperties.BOUNCECHARGE_PENDING = Convert.ToDecimal(loanDetails[13]);
                    loanOutstandingProperties.BOUNCECHARGE_RECEIVED = Convert.ToDecimal(loanDetails[14]);
                    loanOutstandingProperties.LOAN_CLASSIFICATION = loanDetails[15];
                    loanOutstandingProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[16]);
                    loanOutstandingProperties.PRE_CLOSURE_CHARGES = Convert.ToDecimal(loanDetails[17]);
                    loanOutstandingProperties.SETTLEMENT_STATUS = Convert.ToInt32(loanDetails[18]);
                    loanOutstandingList.Add(loanOutstandingProperties);
                    loanOutstandingResponse.loanOutstandingList = loanOutstandingList;
                    loanOutstandingResponse.status.code = APIStatus.success;
                    loanOutstandingResponse.status.message = "Success";
                    loanOutstandingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanOutstandingResponse.status.code = APIStatus.no_Data_Found;
                    loanOutstandingResponse.status.message = "No Data Found";
                    loanOutstandingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanOutstandingResponse.status.flag = ProcessStatus.failed;
                loanOutstandingResponse.status.code = APIStatus.exception;
                loanOutstandingResponse.status.message = "Internal Server Error";
            }
            return loanOutstandingResponse;
        }
        public LoanOutstandingResponse GetLoanOutstandingDetails1(LoanDataRequest _loanDataRequest)
        {
            LoanOutstandingResponse loanOutstandingResponse = new LoanOutstandingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string productid = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=22", DbConnectionHandler.SQLMode.Query, null);
                productid = productid.Replace(":li1", _loanDataRequest.Loan_ID.ToString());
                string loanData = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=30", DbConnectionHandler.SQLMode.Query, null);
                string excuter = objDbConnectionHandler.GetRecord<string>(loanData, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":li", _loanDataRequest.Loan_ID.ToString()).Replace(":pi", _loanDataRequest.Product_ID.ToString()).Replace(":fi", _loanDataRequest.FIRM_ID.ToString()).Replace(":wa", _loanDataRequest.WAIVER_AMOUNT.ToString());
                if (excuter != null)
                {
                    string[] loanDetails = excuter.Split('^');
                    List<LoanOutstandingProperties> loanOutstandingList = new List<LoanOutstandingProperties>();
                    LoanOutstandingProperties loanOutstandingProperties = new LoanOutstandingProperties();
                    loanOutstandingProperties.CUST_NAME = loanDetails[0];
                    loanOutstandingProperties.LOAN_AMT = Convert.ToDecimal(loanDetails[1]);
                    loanOutstandingProperties.LOAN_DATE = Convert.ToDateTime(loanDetails[2]);
                    loanOutstandingProperties.LOAN_BALANCE = Convert.ToDecimal(loanDetails[3]);
                    loanOutstandingProperties.DEBTORS_BALANCE = Convert.ToDecimal(loanDetails[4]);
                    loanOutstandingProperties.DUE_NO = Convert.ToInt32(loanDetails[5]);
                    loanOutstandingProperties.ADVANCE_AMT = Convert.ToDecimal(loanDetails[6]);
                    loanOutstandingProperties.AMOUNTPENDING_CLEARANCE = Convert.ToDecimal(loanDetails[7]);
                    loanOutstandingProperties.CHARGES_PENDING = Convert.ToDecimal(loanDetails[8]);
                    loanOutstandingProperties.CHARGE_RECEIVED = Convert.ToDecimal(loanDetails[9]);
                    loanOutstandingProperties.LATEFEE_PENDING = Convert.ToDecimal(loanDetails[10]);
                    loanOutstandingProperties.LATEFEE_RECEIVED = Convert.ToDecimal(loanDetails[11]);
                    loanOutstandingProperties.NOOF_BOUNCES = Convert.ToInt32(loanDetails[12]);
                    loanOutstandingProperties.BOUNCECHARGE_PENDING = Convert.ToDecimal(loanDetails[13]);
                    loanOutstandingProperties.BOUNCECHARGE_RECEIVED = Convert.ToDecimal(loanDetails[14]);
                    loanOutstandingProperties.LOAN_CLASSIFICATION = loanDetails[15];
                    loanOutstandingProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[16]);
                    loanOutstandingProperties.PRE_CLOSURE_CHARGES = Convert.ToDecimal(loanDetails[17]);
                    loanOutstandingProperties.SETTLEMENT_STATUS = Convert.ToInt32(loanDetails[18]);
                    loanOutstandingList.Add(loanOutstandingProperties);
                    loanOutstandingResponse.loanOutstandingList = loanOutstandingList;
                    loanOutstandingResponse.status.code = APIStatus.success;
                    loanOutstandingResponse.status.message = "Success";
                    loanOutstandingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanOutstandingResponse.status.code = APIStatus.no_Data_Found;
                    loanOutstandingResponse.status.message = "No Data Found";
                    loanOutstandingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanOutstandingResponse.status.flag = ProcessStatus.failed;
                loanOutstandingResponse.status.code = APIStatus.exception;
                loanOutstandingResponse.status.message = "Internal Server Error";
            }
            return loanOutstandingResponse;
        }
        public PendingClearanceResponse GetPendingClearanceList(PendingClearanceRequest _pendingClearanceRequest)
        {
            PendingClearanceResponse pendingClearanceResponse = new PendingClearanceResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (_pendingClearanceRequest.SEARCH_DATA == string.Empty || _pendingClearanceRequest.SEARCH_TYPE == string.Empty)
                    query = "select a.payment_mode, t.collection_amount Collection_Amount,t.LOAN_ID,t.RECEIPT_DATE,collection_id from loan_collection_master t, payment_mode a where t.Collection_status = 2 and a.payment_mode_id = t.instrument_id and to_date(receipt_date)=to_date(" + _pendingClearanceRequest.RECEIPT_DATE + ")  and a.payment_mode_id=" + _pendingClearanceRequest.PAYMENT_MODE_ID + " order by a.payment_mode";
                else
                    query = "select a.payment_mode, t.collection_amount Collection_Amount,t.LOAN_ID,t.RECEIPT_DATE,collection_id from loan_collection_master t, payment_mode a where t.Collection_status = 2 and a.payment_mode_id = t.instrument_id and to_date(receipt_date)=to_date(" + _pendingClearanceRequest.RECEIPT_DATE + ")  and a.payment_mode_id=" + _pendingClearanceRequest.PAYMENT_MODE_ID + " order by  a.payment_mode"; 
                List<PendingClearanceProperties> pendingClearanceList = objDbConnectionHandler.GetRecords<PendingClearanceProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendingClearanceList.Count() > 0)
                {
                    pendingClearanceResponse.pendingClearanceList = pendingClearanceList;
                    pendingClearanceResponse.status.code = APIStatus.success;
                    pendingClearanceResponse.status.message = "Success";
                    pendingClearanceResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pendingClearanceResponse.status.code = APIStatus.no_Data_Found;
                    pendingClearanceResponse.status.message = "No Data Found";
                    pendingClearanceResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pendingClearanceResponse.status.flag = ProcessStatus.failed;
                pendingClearanceResponse.status.code = APIStatus.exception;
                pendingClearanceResponse.status.message = "Internal Server Error";
            }
            return pendingClearanceResponse;
        }
        public AccountSearchResponse GetAccounts()
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select account_no,account_name from accounts_general t where rptstatus_id=1 order by account_name";

                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getAccounts", "", ex.Message.ToString(), null);

            }
            return accountSearchResponse;
        }
        public AccountSearchResponse GetAccounts1()
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query =objDbConnectionHandler.GetRecord<string>( "select query from tbl_query_table where q_id=21",DbConnectionHandler.SQLMode.Query,null);

                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getAccounts1", "", ex.Message.ToString(), null);

            }
            return accountSearchResponse;
        }
    }
}
