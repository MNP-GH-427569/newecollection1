using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class collection_settManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public LoanDetailsResponse GetLoanDetail_s(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDtlsResponse = new LoanDetailsResponse();
            try
            {
               
                    int status = objDbConnectionHandler.GetRecord<int>("select t.loan_status from loan_master t where t.loan_id ='" + _loanGetDataRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (status == 0)
                    {


                        string query = string.Empty;
                        string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDetail_sett('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                        if (loanData != null)
                        {
                            string[] loanDetails = loanData.Split('|');
                            List<LoandetailsProperties> loanDetailsList = new List<LoandetailsProperties>();
                            LoandetailsProperties loanDetailsProperties = new LoandetailsProperties();
                            loanDetailsProperties.NEXT_INSTALLMENT = Convert.ToDecimal(loanDetails[0]);
                            loanDetailsProperties.LATE_FEE = Convert.ToDecimal(loanDetails[1]);
                            loanDetailsProperties.OTHER_CHARGES = Convert.ToDecimal(loanDetails[2]);
                            loanDetailsProperties.CURRENT_DUE = Convert.ToDecimal(loanDetails[3]);
                            loanDetailsProperties.AMT_TO_BE_PAID = Convert.ToDecimal(loanDetails[4]);
                            loanDetailsProperties.DUE_DATE = Convert.ToDateTime(loanDetails[5]);
                            //loanDetailsProperties.DUE_DATE = Convert.ToDateTime(DateTime.ParseExact(loanDetails[5], "dd-MMM-yyyy", CultureInfo.InvariantCulture));
                            loanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                            loanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(loanDetails[7]);
                            loanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(loanDetails[8]);
                            loanDetailsList.Add(loanDetailsProperties);

                            loanDtlsResponse.loanDetailsList = loanDetailsList;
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
                    else
                    {
                        loanDtlsResponse.status.code = APIStatus.no_Data_Found;
                        loanDtlsResponse.status.flag = ProcessStatus.failed;
                        loanDtlsResponse.status.message = "this loan id is not Applicable ";


                    }
                
                
            }
            catch (Exception ex)
            {
                loanDtlsResponse.status.flag = ProcessStatus.failed;
                loanDtlsResponse.status.code = APIStatus.exception;
                loanDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("collection_sett/getLoanDetail_sett", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDtlsResponse;
        }

        public InstallmentDtlResponse GetCustomerDetails_s(CustomerGetRequest _customerGetRequest)
        {
            InstallmentDtlResponse customerDetailsResponse = new InstallmentDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                
                    int status = objDbConnectionHandler.GetRecord<int>("select t.loan_status from loan_master t where t.loan_id ='" + _customerGetRequest.LOGIN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (status == 0)
                    {


                        string query = string.Empty;
                        string loanData = objDbConnectionHandler.GetRecord<string>("select fn_collection_sch_sett('" + _customerGetRequest.LOGIN_ID + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                        if (loanData != null)
                        {
                            string[] loanDetails = loanData.Split('^');
                            List<InstallmentDtlProperties> loanDetailsList = new List<InstallmentDtlProperties>();
                            InstallmentDtlProperties loanDetailsProperties = new InstallmentDtlProperties();
                            loanDetailsProperties.mx_inst = Convert.ToDecimal(loanDetails[0]);
                            loanDetailsProperties.mx_Tenure = Convert.ToDecimal(loanDetails[1]);
                            loanDetailsProperties.Balance = Convert.ToDecimal(loanDetails[2]);
                            loanDetailsList.Add(loanDetailsProperties);
                            customerDetailsResponse.instDetailsList = loanDetailsList;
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
                        customerDetailsResponse.status.flag = ProcessStatus.failed;
                        customerDetailsResponse.status.message = "this loan id is not Applicable ";

                    }
                
                
            }
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("collection_sett/getInstDetails_sett", _customerGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return customerDetailsResponse;
        }
        public CollectionResponse AddInstCollection_s(CollectionRequest _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                int status = objDbConnectionHandler.GetRecord<int>("select t.loan_status from loan_master t where t.loan_id ='" + _collectionRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (status == 0)
                {


                    //string statusquery = "select count(*) from loan_master t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.loan_status=0";
                    //int count_status = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                    //if (count_status > 0)
                    //{
                    //    collectionResponse.outputMessage = "Success";
                    //    collectionResponse.status.code = APIStatus.success;
                    //    collectionResponse.status.message = "Loan is Closed";
                    //    collectionResponse.status.flag = ProcessStatus.success;
                    //    return collectionResponse;
                    //}
                    //statusquery = "select count(*) from loan_collectiondtl t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.approved_date is null ";
                    //int count_status_settle = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                    //if (count_status_settle > 0)
                    //{
                    //    collectionResponse.outputMessage = "Alert";
                    //    collectionResponse.status.code = APIStatus.alert;
                    //    collectionResponse.status.message = "Loan A/C Closure request is already entered ,so cannot permit the collection";
                    //    collectionResponse.status.flag = ProcessStatus.success;
                    //    return collectionResponse;
                    //}
                    //statusquery = "select count(*) from LOANCANCELLATION_REQUEST t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.approved_on is null ";
                    //int count_status_cancel = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                    //if (count_status_cancel > 0)
                    //{
                    //    collectionResponse.outputMessage = "Alert";
                    //    collectionResponse.status.code = APIStatus.alert;
                    //    collectionResponse.status.message = "Loan Cancellation request is already entered ,so cannot permit the collection";
                    //    collectionResponse.status.flag = ProcessStatus.success;
                    //    return collectionResponse;
                    //}
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                    param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                    param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_loan_CollectionDtl_sett", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            collectionResponse.outputMessage = "Success";
                            collectionResponse.status.code = APIStatus.success;
                            collectionResponse.status.message = custDetails[0] + " - " + custDetails[2];
                            collectionResponse.status.flag = ProcessStatus.success;
                        }

                        else
                        {

                            collectionResponse.status.code = APIStatus.exception;
                            collectionResponse.status.message = custDetails[0];
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                }
                else
                {
                    collectionResponse.status.code = APIStatus.no_Data_Found;
                    collectionResponse.status.flag = ProcessStatus.failed;
                    collectionResponse.status.message = "this loan id is not Applicable ";


                }
            }
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("collection_sett", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
    }
}
