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
    public class CollectionManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanDtlsResponse GetLoanDetails(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDtlsResponse loanDtlsResponse = new LoanDtlsResponse();
            try
            {

                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDtls('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('|');
                    List<LoanDtlsProperties> loanDetailsList = new List<LoanDtlsProperties>();
                    LoanDtlsProperties loanDetailsProperties = new LoanDtlsProperties();
                    loanDetailsProperties.NEXT_INSTALLMENT = Convert.ToDecimal(loanDetails[0]);
                    loanDetailsProperties.LATE_FEE = Convert.ToDecimal(loanDetails[1]);
                    loanDetailsProperties.OTHER_CHARGES = Convert.ToDecimal(loanDetails[2]);
                    loanDetailsProperties.CURRENT_DUE = Convert.ToDecimal(loanDetails[3]);
                    loanDetailsProperties.AMT_TO_BE_PAID = Convert.ToDecimal(loanDetails[4]);
                    loanDetailsProperties.DUE_DATE = Convert.ToDateTime(loanDetails[5]);
                    loanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    loanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(loanDetails[7]);
                    loanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(loanDetails[8]);
                    loanDetailsProperties.BOUNCE_CHARGES = Convert.ToDecimal(loanDetails[9]);
                    loanDetailsProperties.FUTURE_PRINCIPAL = Convert.ToDecimal(loanDetails[10]);
                    loanDetailsList.Add(loanDetailsProperties);
                    loanDtlsResponse.loandtlsList = loanDetailsList;
                    loanDtlsResponse.status.code = APIStatus.success;
                    loanDtlsResponse.status.message = "Success";
                    loanDtlsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDtlsResponse.status.code = APIStatus.no_Data_Found;
                    loanDtlsResponse.status.message = "No Data Found";
                    loanDtlsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDtlsResponse.status.flag = ProcessStatus.failed;
                loanDtlsResponse.status.code = APIStatus.exception;
                loanDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection/getLoanDetails", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDtlsResponse;
        }
        public CollectionResponse AddInstCollection(CollectionRequest _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_loan_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');

                    //SMSDataRequest smsRequest = new SMSDataRequest();
                    //SMSDataManager sMSDataManager = new SMSDataManager();
                    //SMSDataResponse sMSDataResponse = new SMSDataResponse();
                    //smsRequest.MobileNo = custDetails[2];
                    //smsRequest.FirmId = 1;
                    //smsRequest.SMSId = 3;
                    //smsRequest.LoanID = Convert.ToString(_instCollectionRequest.LOAN_ID);
                    //smsRequest.CustomerID = _instCollectionRequest.CUST_ID;
                    //smsRequest.CustomerName = custDetails[1];
                    //smsRequest.TraDt = "01/AUG/1947";
                    //smsRequest.Amount = _instCollectionRequest.COLLECTION_AMT;
                    //sMSDataResponse = sMSDataManager.sendSMS(smsRequest);

                    collectionResponse.outputMessage = strings;
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Success";
                    collectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionResponse.outputMessage = strings;
                    collectionResponse.status.code = APIStatus.exception;
                    collectionResponse.status.message = "Failed";
                    collectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public LoanSearchResponse GetLoanData(LoanSearchRequest loanSearchRequest)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + loanSearchRequest.SEARCH_DATA + "'", DbConnectionHandler.SQLMode.Query, null);
                    query = "select t.loan_id loan_id,t.customer_id,t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date from loan_master t,customer a where a.cust_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + productid + " order by t.customer_name";
                }
                else
                {
                    query = "select t.loan_id loan_id,t.customer_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date from loan_master t,customer a where a.cust_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                //if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                //{
                //    query = "select t.loan_id loan_id,t.customer_id,t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date from loan_master t,customer a where a.cust_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                //}
                //else
                //{
                //    query = "select t.loan_id loan_id,t.customer_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date from loan_master t,customer a where a.cust_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                //}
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection/getLoanData", loanSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }

        public CollectionResponse AddInstCollectionMfn(CollectionRequest _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_loan_Collection_lms", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');

                    //SMSDataRequest smsRequest = new SMSDataRequest();
                    //SMSDataManager sMSDataManager = new SMSDataManager();
                    //SMSDataResponse sMSDataResponse = new SMSDataResponse();
                    //smsRequest.MobileNo = custDetails[2];
                    //smsRequest.FirmId = 1;
                    //smsRequest.SMSId = 3;
                    //smsRequest.LoanID = Convert.ToString(_instCollectionRequest.LOAN_ID);
                    //smsRequest.CustomerID = _instCollectionRequest.CUST_ID;
                    //smsRequest.CustomerName = custDetails[1];
                    //smsRequest.TraDt = "01/AUG/1947";
                    //smsRequest.Amount = _instCollectionRequest.COLLECTION_AMT;
                    //sMSDataResponse = sMSDataManager.sendSMS(smsRequest);

                    collectionResponse.outputMessage = strings;
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Success";
                    collectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionResponse.outputMessage = strings;
                    collectionResponse.status.code = APIStatus.exception;
                    collectionResponse.status.message = "Failed";
                    collectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection/AddInstCollectionMfn", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
    }
}
