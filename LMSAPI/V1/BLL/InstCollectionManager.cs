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
    public class InstCollectionManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       
        public CommonMasterReponse GetSearchData(int firmID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            try
            {
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 7;
                commonMasterRequest.FIRM_ID = firmID;
                //commonMasterRequest.PRODUCT_ID = productID;
                List<CommonMasterProperties> searchList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                if (searchList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = searchList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getSearchData", "", ex.Message.ToString(), null);

            }
            return commonMasterReponse;
        }
        public CommonMasterReponse GetDataFromSearch(int firmID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            try
            {
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 7;
                commonMasterRequest.FIRM_ID = firmID;
                //commonMasterRequest.PRODUCT_ID = productID;
                List<CommonMasterProperties> searchList = generalManager.GetDataFromCommonMaster(commonMasterRequest).commonDataList;
                if (searchList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = searchList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/GetDataFromSearch", "", ex.Message.ToString(), null);

            }
            return commonMasterReponse;
        }
        public InstCollectionResponse GetLoanData(LoanSearchRequest _loanSearchRequest,GeneralRequest _generalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();

            LoansManager loansManager = new LoansManager();
            if (_loanSearchRequest.SEARCH_TYPE == string.Empty || _loanSearchRequest.SEARCH_DATA == string.Empty)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.invalidParameterValue;
                instCollectionResponse.status.message = "Please enter search type and search data";
                return instCollectionResponse;
            }
            try
            {              
                List<LoanSearchProperties> loanDataList = loansManager.GetLoanData(_loanSearchRequest).loanDataList;
            
                List<PaymentModeProperties> paymentmodeList = loansManager.GetPaymentModes(_generalRequest,1).paymentModeList;


                SubAccountSearchRequest subAccountSearchRequest = new SubAccountSearchRequest();
                List<SubAccountSearchProperties> subaccountList = loansManager.GetListOfSubAccount(subAccountSearchRequest).accountList;



                if (paymentmodeList.Count() > 0 && loanDataList!=null)
                {
                    instCollectionResponse.loanDataList = loanDataList;
                    instCollectionResponse.paymentModeList = paymentmodeList;                  
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.status.code = APIStatus.no_Data_Found;
                    instCollectionResponse.status.message = "No Data Found";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getLoanData", _loanSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return instCollectionResponse;
        }
        public InstCollectionResponse GetDataOfLoan(LoanSearchRequest _loanSearchRequest, GeneralRequest _generalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();

            LoansManager loansManager = new LoansManager();
            if (_loanSearchRequest.SEARCH_TYPE == string.Empty || _loanSearchRequest.SEARCH_DATA == string.Empty)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.invalidParameterValue;
                instCollectionResponse.status.message = "Please enter search type and search data";
                return instCollectionResponse;
            }
            try
            {
                List<LoanSearchProperties> loanDataList = loansManager.GetDataOfLoan(_loanSearchRequest).loanDataList;

                List<PaymentModeProperties> paymentmodeList = loansManager.GetModesOfPayment(_generalRequest, 1).paymentModeList;


                SubAccountSearchRequest subAccountSearchRequest = new SubAccountSearchRequest();
                List<SubAccountSearchProperties> subaccountList = loansManager.GetListOfSubAccount(subAccountSearchRequest).accountList;



                if (paymentmodeList.Count() > 0 && loanDataList != null)
                {
                    instCollectionResponse.loanDataList = loanDataList;
                    instCollectionResponse.paymentModeList = paymentmodeList;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.status.code = APIStatus.no_Data_Found;
                    instCollectionResponse.status.message = "No Data Found";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getDataOfLoan", _loanSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return instCollectionResponse;
        }
        public InstCollectionResponse GetLoanDetails(LoanDataRequest _loanDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            try
            {
                List<PendingCollectionProperties> pendingCollList = loansManager.GetPendingCollections(_loanDataRequest).pendingCollectionList;

                List<PendingChargeProperties> pendingChgList = loansManager.GetPendingCharges(_loanDataRequest).pendingChgList;

                List<InstallmentPendingProperties> instPendingList = loansManager.GetPendingInstallments(_loanDataRequest).installmentPendingList;

                List<LoanOutstandingProperties> outstandingData = loansManager.GetLoanOutstandingDetails(_loanDataRequest).loanOutstandingList;

                if (pendingCollList != null || pendingChgList != null || instPendingList != null || outstandingData != null)
                {
                    instCollectionResponse.instPendingList = instPendingList;
                    instCollectionResponse.pendingCollList = pendingCollList;
                    instCollectionResponse.pendingChgList = pendingChgList;
                    instCollectionResponse.outstandingData = outstandingData;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.status.code = APIStatus.no_Data_Found;
                    instCollectionResponse.status.message = "No Data Found";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getLoanDetails", _loanDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return instCollectionResponse;
        }
        public InstCollectionResponse GetLoanDetails1(LoanDataRequest _loanDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            try
            {
                List<PendingCollectionProperties> pendingCollList = loansManager.GetPendingCollections1(_loanDataRequest).pendingCollectionList;

                List<PendingChargeProperties> pendingChgList = loansManager.GetPendingCharges1(_loanDataRequest).pendingChgList;

                List<InstallmentPendingProperties> instPendingList = loansManager.GetPendingInstallments1(_loanDataRequest).installmentPendingList;

                List<LoanOutstandingProperties> outstandingData = loansManager.GetLoanOutstandingDetails1(_loanDataRequest).loanOutstandingList;

                if (pendingCollList != null || pendingChgList != null || instPendingList != null || outstandingData != null)
                {
                    instCollectionResponse.instPendingList = instPendingList;
                    instCollectionResponse.pendingCollList = pendingCollList;
                    instCollectionResponse.pendingChgList = pendingChgList;
                    instCollectionResponse.outstandingData = outstandingData;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.status.code = APIStatus.no_Data_Found;
                    instCollectionResponse.status.message = "No Data Found";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getLoanDetails1", _loanDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return instCollectionResponse;
        }
        public AccountSearchResponse GetAccountList(AccountSearchRequest _accountSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            try
            {
                List<AccountSearchProperties> accountList = loansManager.GetAccountList(_accountSearchRequest).accountList;
               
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getAccountDetails", _accountSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return accountSearchResponse;
        }
        public AccountSearchResponse GetAccountList1(AccountSearchRequest _accountSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            try
            {
                List<AccountSearchProperties> accountList = loansManager.GetAccountList1(_accountSearchRequest).accountList;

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
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getAccountDetails1", _accountSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return accountSearchResponse;
        }

        public SubAccountSearchResponse GetSubAccountList(SubAccountSearchRequest _subAccountSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            SubAccountSearchResponse subAccountSearchResponse = new SubAccountSearchResponse();
            try
            {
                List<SubAccountSearchProperties> subAccountList = loansManager.GetSubAccountList(_subAccountSearchRequest).accountList;

                if (subAccountList!=null)
                {
                    subAccountSearchResponse.accountList = subAccountList;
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getSubAccountDetails", _subAccountSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return subAccountSearchResponse;
        }
        public EmployeeResponse GetEmployeeName(EmployeeRequest _employeeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            EmployeeResponse employeeResponse = new EmployeeResponse();
            try
            {
                string empName = objDbConnectionHandler.GetRecord<string>("select getEmployeeName('" + _employeeRequest.USER_ID + "',"+ _employeeRequest .Product_ID+ ") empName from dual", DbConnectionHandler.SQLMode.Query, null);

                if (empName != "-1")
                {
                    employeeResponse.empName = empName;
                    employeeResponse.status.code = APIStatus.success;
                    employeeResponse.status.message = "Success";
                    employeeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    employeeResponse.status.code = APIStatus.no_Data_Found;
                    employeeResponse.status.message = "No Data Found";
                    employeeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                employeeResponse.status.flag = ProcessStatus.failed;
                employeeResponse.status.code = APIStatus.exception;
                employeeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getEmployeeName", _employeeRequest.ToString(), ex.Message.ToString(), null);

            }
            return employeeResponse;
        }
        public EmployeeResponse GetEmployeeName1(EmployeeRequest _employeeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            EmployeeResponse employeeResponse = new EmployeeResponse();
            try
            {
                string query = "select query from tbl_query_table where q_id=36";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":ui", _employeeRequest.USER_ID.ToString()).Replace(":pi", _employeeRequest.Product_ID.ToString());
                
                string empName = objDbConnectionHandler.GetRecord<string>(excuter, DbConnectionHandler.SQLMode.Query, null);

                if (empName != "-1")
                {
                    employeeResponse.empName = empName;
                    employeeResponse.status.code = APIStatus.success;
                    employeeResponse.status.message = "Success";
                    employeeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    employeeResponse.status.code = APIStatus.no_Data_Found;
                    employeeResponse.status.message = "No Data Found";
                    employeeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                employeeResponse.status.flag = ProcessStatus.failed;
                employeeResponse.status.code = APIStatus.exception;
                employeeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getEmployeeName1", _employeeRequest.ToString(), ex.Message.ToString(), null);

            }
            return employeeResponse;
        }
        public InstCollectionResponse AddInstCollection(InstCollectionRequest _instCollectionRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();         
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();             
                param1.Add("FirmID", _instCollectionRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _instCollectionRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _instCollectionRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanIdDetails", _instCollectionRequest.LOAN_ID_DETAILS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("TotalReceived", _instCollectionRequest.TOTAL_RECEIVED, DbType.Decimal, ParameterDirection.Input);
                param1.Add("InstrumentType", _instCollectionRequest.INSTRUMENT_TYPE, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("Ledger", _instCollectionRequest.LEDGER, DbType.Int32, ParameterDirection.Input, 8);
                param1.Add("Subledger", _instCollectionRequest.SUB_LEDGER, DbType.Int32, ParameterDirection.Input, 8);
                param1.Add("InstrumentReference", _instCollectionRequest.INSTRUMENT_REFERENCE, DbType.String, ParameterDirection.Input, 40);
                param1.Add("InstrumentDate", _instCollectionRequest.INSTRUMENT_DATE, DbType.String, ParameterDirection.Input, 21);
                param1.Add("ChargeDetails", _instCollectionRequest.CHARGE_DETAILS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("PaymentDetails", _instCollectionRequest.PAYMENT_DETAILS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("LoanDetails", _instCollectionRequest.LOAN_DETAILS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", _instCollectionRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("WaivAmt", _instCollectionRequest.WAIVER_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("WaivDesc", _instCollectionRequest.WAIVER_DESCR, DbType.String, ParameterDirection.Input, 500);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output,4000);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Loan_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);               
                strings = param1.Get<string>("OutputMessage").ToString();
                string[] data = strings.Split('^');
                instCollectionResponse.outputMessage = Convert.ToString(data[0]);
                instCollectionResponse.outputFlag = Convert.ToInt32(data[1]);
                instCollectionResponse.status.code = APIStatus.success;
                instCollectionResponse.status.message = "Success";
                instCollectionResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection", _instCollectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return instCollectionResponse;
        }
        public InstCollectionResponse AddTopUp(TopupRequest _topupRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();              
                param1.Add("FirmID", _topupRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _topupRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _topupRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", _topupRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("SettlementValue", _topupRequest.SETTLEMENT_VALUE, DbType.Decimal, ParameterDirection.Input);
                param1.Add("TopUpAmount", _topupRequest.TOP_UP_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("InstrumentType", _topupRequest.INSTRUMENT_TYPE, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("Ledger", _topupRequest.LEDGER, DbType.Int32, ParameterDirection.Input, 8);
                param1.Add("Subledger", _topupRequest.SUB_LEDGER, DbType.Int32, ParameterDirection.Input, 8);
                param1.Add("InstrumentDate", _topupRequest.INSTRUMENT_DATE, DbType.String, ParameterDirection.Input,11);
                param1.Add("InstrumentReference", _topupRequest.INSTRUMENT_REFERENCE, DbType.String, ParameterDirection.Input, 40);
                param1.Add("PaymentDetails", _topupRequest.PAYMENT_DETAILS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", _topupRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output,4000);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Loan_TopUp", DbConnectionHandler.SQLMode.StoredProcedure, param1);                
                strings = param1.Get<string>("OutputMessage").ToString();
                instCollectionResponse.outputMessage = strings;
                instCollectionResponse.status.code = APIStatus.success;
                instCollectionResponse.status.message = "Success";
                instCollectionResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("FleetDetails", _topupRequest.ToString(), ex.Message.ToString(), null);

            }
            return instCollectionResponse;
        }
        public LoanSearchResponse GetLoanDataDetails(LoanSearchRequest _loanSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();

            if (_loanSearchRequest.SEARCH_TYPE == string.Empty || _loanSearchRequest.SEARCH_DATA == string.Empty)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.invalidParameterValue;
                loanSearchResponse.status.message = "Please enter search type and search data";
                return loanSearchResponse;
            }
            try
            {
                string query = string.Empty;
               // string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _loanSearchRequest.SEARCH_DATA + "'", DbConnectionHandler.SQLMode.Query, null);
                query = "select t.loan_id loan_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = t.LOAN_CLASSIFICATION_ID and " + _loanSearchRequest.SEARCH_TYPE + " like upper('%" + _loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + _loanSearchRequest.FIRM_ID + " and t.product_id = " + _loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/getLoanDataDetails", _loanSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }
        public LoanSearchResponse GetDetailsOfLoanData(LoanSearchRequest _loanSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();

            if (_loanSearchRequest.SEARCH_TYPE == string.Empty || _loanSearchRequest.SEARCH_DATA == string.Empty)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.invalidParameterValue;
                loanSearchResponse.status.message = "Please enter search type and search data";
                return loanSearchResponse;
            }
            try
            {
                string query = string.Empty;
                // string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _loanSearchRequest.SEARCH_DATA + "'", DbConnectionHandler.SQLMode.Query, null);
                query = "select query from tbl_query_table where q_id=4";
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":st", _loanSearchRequest.SEARCH_TYPE.ToString()).Replace(":sd", _loanSearchRequest.SEARCH_DATA.ToString()).Replace(":l1", _loanSearchRequest.FIRM_ID.ToString()).Replace(":l2", _loanSearchRequest.PRODUCT_ID.ToString());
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstallmentCollection/GetDetailsOfLoanData", _loanSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }
    }
}
