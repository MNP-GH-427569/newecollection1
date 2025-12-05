using APIBaseClassLibrary.V1;
using APIBaseClassLibrary.V1.BLL;
using APIBaseClassLibrary.V1.Models.Request;
using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static GlobalValues.GlobalVariables;
using static LMSAPI.V1.Models.Properties.ExceptionMailProperties;
//using SMSRequest = APIBaseClassLibrary.V1.Models.Request.SMSRequest;

namespace LMSAPI.V1.BLL
{
    public class CollectionManager1
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        AppConfiguration c = new AppConfiguration();
        PassswordUtility objPassword = new PassswordUtility();


        public LoanDetailsResponse GetLoanDetails(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDtlsResponse = new LoanDetailsResponse();
            try
            {

                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDetailsWithDate('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",'" + _loanGetDataRequest.valueDt + "') from dual", DbConnectionHandler.SQLMode.Query, null);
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
                    //   loanDetailsProperties.DUE_DATE = Convert.ToDateTime(DateTime.ParseExact(loanDetails[5], "dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    loanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    loanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(loanDetails[7]);
                    loanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(loanDetails[8]);
                    loanDetailsProperties.InstallmentAmount = Convert.ToDecimal(loanDetails[9]);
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
            catch (Exception ex)
            {
                loanDtlsResponse.status.flag = ProcessStatus.failed;
                loanDtlsResponse.status.code = APIStatus.exception;
                loanDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanDetails", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDtlsResponse;
        }
        public LoanDetailsResponse GetLoanDetail(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDtlsResponse = new LoanDetailsResponse();
            try
            {
                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDetail('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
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
                    //   loanDetailsProperties.DUE_DATE = Convert.ToDateTime(DateTime.ParseExact(loanDetails[5], "dd-MMM-yyyy", CultureInfo.InvariantCulture));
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
            catch (Exception ex)
            {
                loanDtlsResponse.status.flag = ProcessStatus.failed;
                loanDtlsResponse.status.code = APIStatus.exception;
                loanDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanDetail", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDtlsResponse;
        }
        //mortgage
        public LoanDetailsResponse MortgaeGetLoanDtls(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDtlsResponse = new LoanDetailsResponse();
            List<LoandetailsProperties> loanDetailsList = new List<LoandetailsProperties>();
            LoandetailsProperties loanDetailsProperties = new LoandetailsProperties();
            decimal NEXT_INSTALLMENT = 0, LATE_FEE = 0, OTHER_CHARGES = 0, CURRENT_DUE = 0, AMT_TO_BE_PAID = 0, SETTLEMENT_VALUE = 0, OUTSTANDING_BALANCE = 0, ACC_INTEREST = 0;
            try
            {
                List<string> cmd = new List<string>();
                string query = string.Empty;
                int applicationId = objDbConnectionHandler.GetRecord<int>("select l.application_id from loan_master l, application_mst a where l.loan_id='" + _loanGetDataRequest.LOAN_ID + "' and l.application_id=a.application_id and loan_status<>0", DbConnectionHandler.SQLMode.Query, null);
                cmd = objDbConnectionHandler.GetRecords<string>("select l.loan_id from loan_master l, application_mst a where l.application_Id=" + applicationId + " and l.application_id=a.application_id and loan_status<>0", DbConnectionHandler.SQLMode.Query, null);
                if (cmd.Count() > 0)
                {

                    for (int i = 0; i < cmd.Count(); i++)
                    {
                        string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDetails('" + cmd[i] + "'," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                        if (loanData != null)
                        {
                            string[] loanDetails = loanData.Split('|');

                            NEXT_INSTALLMENT = NEXT_INSTALLMENT + Convert.ToDecimal(loanDetails[0]);
                            LATE_FEE = LATE_FEE + Convert.ToDecimal(loanDetails[1]);
                            OTHER_CHARGES = OTHER_CHARGES + Convert.ToDecimal(loanDetails[2]);
                            CURRENT_DUE = CURRENT_DUE + Convert.ToDecimal(loanDetails[3]);
                            AMT_TO_BE_PAID = AMT_TO_BE_PAID + Convert.ToDecimal(loanDetails[4]);
                            loanDetailsProperties.DUE_DATE = Convert.ToDateTime(loanDetails[5]);
                            SETTLEMENT_VALUE = SETTLEMENT_VALUE + Convert.ToDecimal(loanDetails[6]);
                            OUTSTANDING_BALANCE = OUTSTANDING_BALANCE + Convert.ToDecimal(loanDetails[7]);
                            ACC_INTEREST = ACC_INTEREST + Convert.ToDecimal(loanDetails[8]);
                        }
                    }

                    loanDetailsProperties.NEXT_INSTALLMENT = NEXT_INSTALLMENT;
                    loanDetailsProperties.LATE_FEE = LATE_FEE;
                    loanDetailsProperties.OTHER_CHARGES = OTHER_CHARGES;
                    loanDetailsProperties.CURRENT_DUE = CURRENT_DUE;
                    loanDetailsProperties.AMT_TO_BE_PAID = AMT_TO_BE_PAID;
                    loanDetailsProperties.SETTLEMENT_VALUE = SETTLEMENT_VALUE;
                    loanDetailsProperties.OUTSTANDING_BALANCE = OUTSTANDING_BALANCE;
                    loanDetailsProperties.ACC_INTEREST = ACC_INTEREST;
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
            catch (Exception ex)
            {
                loanDtlsResponse.status.flag = ProcessStatus.failed;
                loanDtlsResponse.status.code = APIStatus.exception;
                loanDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/MgetLoanDetails", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDtlsResponse;
        }
        public CollectionResponse AddInstCollection(CollectionRequest _collectionRequest)
        {
            ReceivedCashPaymentResponse _ReceivedCashPaymentResponse = new ReceivedCashPaymentResponse();
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            // string paymntdtl = objPassword.DecryptPassword(_collectionRequest.PAYMENT_DTLS);
            try
            {
                string statusquery = "select count(*) from loan_master t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.loan_status=0";
                int count_status = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status > 0)
                {
                    collectionResponse.outputMessage = "Success";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Loan is Closed";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                statusquery = "select count(*) from loan_collectiondtl t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.approved_date is null ";
                int count_status_settle = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status_settle > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.alert;
                    collectionResponse.status.message = "Loan A/C Closure request is already entered ,so cannot permit the collection";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                statusquery = "select count(*) from LOANCANCELLATION_REQUEST t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.approved_on is null ";
                int count_status_cancel = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status_cancel > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.alert;
                    collectionResponse.status.message = "Loan Cancellation request is already entered ,so cannot permit the collection";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;

                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_loan_CollectionDtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {

                        string query = "";
                        //query = "select m.loan_id,s.primary_phone,c.collection_amount, p.payment_modes,c.receipt_date,c.receipt_number from lms_tw.payment_mode p,lms_tw.loan_master m,lms_tw.loan_collection_master c,lms_tw.customer s where c.collection_status = 1 and to_date(c.receipt_date) = to_date(sysdate) and m.loan_id = c.loan_id and c.product_id = m.product_id and m.customer_id = s.cust_id and p.payment_mode_id = c.instrument_id and p.product_id = m.product_id  and m.product_id!='46' and c.trans_id= 15970685";

                        query = "select m.loan_id,s.primary_phone,c.collection_amount,to_char(c.receipt_date, 'DD/MM/YYYY') receipt_date,c.receipt_date,c.receipt_number from lms_tw.payment_mode p,lms_tw.loan_master m,lms_tw.loan_collection_master c,lms_tw.customer s where c.collection_status = 1  and to_date(c.receipt_date) = to_date(sysdate) and m.loan_id = c.loan_id and c.product_id = m.product_id and m.customer_id = s.cust_id and p.payment_mode_id = c.instrument_id and p.product_id = m.product_id  and m.product_id!='46' and c.trans_id=" + custDetails[2] + "";
                        List<ReceivedCashPaymentProperties> lst = objDbConnectionHandler.GetRecords<ReceivedCashPaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (lst.Count > 0)
                        {

                            string smsContent = "Dear Customer, We have received " + lst[0].payment_modes + " payment of Rs." + lst[0].collection_amount + " towards your Manappuram Finance Loan a/c no.XXXX" + lst[0].loan_id + " on " + Convert.ToDateTime(lst[0].receipt_date).ToString("DD/MM/YYYY") + " against receipt number " + lst[0].receipt_number + "-Manappuram Finance ltd. ";
                            // string smsContent = "Dear Customer, We have received Cheque payment of Rs." + lst[0].collection_amount + " towards your Manappuram Finance Loan a/c no.XXXX" + lst[0].loan_id + " on " + lst[0].receipt_date + " against receipt number " + lst[0].receipt_number + "-Manappuram Finance ltd ";                            //sendSMS("9446467652", smsContent, lst[0].loan_id);
                            //sendSMS(lst[0].primary_phone, smsContent, lst[0].loan_id);
                            sendSMS("8310667388'", smsContent, lst[0].loan_id);

                            _ReceivedCashPaymentResponse.message = "Mail and SMS sent";
                            _ReceivedCashPaymentResponse.status.code = APIStatus.success;
                            _ReceivedCashPaymentResponse.status.message = "Mail and SMS sent to authority";
                            _ReceivedCashPaymentResponse.status.flag = ProcessStatus.success;


                        }
                        else
                        {
                            _ReceivedCashPaymentResponse.status.code = APIStatus.no_Data_Found;
                            _ReceivedCashPaymentResponse.status.message = "No pending emi ";
                            _ReceivedCashPaymentResponse.status.flag = ProcessStatus.failed;

                        }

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
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }

        public ReceivedCashPaymentResponse AutoSMSBulckcollection(ReceivedCashPaymentRequest _ReceivedCashPaymentRequest)
        {

            ReceivedCashPaymentResponse _ReceivedCashPaymentResponse = new ReceivedCashPaymentResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "";


                // query = "select m.loan_id,s.primary_phone,c.collection_amount, p.payment_modes,c.receipt_date,c.receipt_number from lms_tw.payment_mode p,lms_tw.loan_master m,lms_tw.loan_collection_master c,lms_tw.customer s where c.collection_status = 1 and m.loan_id = c.loan_id and c.product_id = m.product_id and m.customer_id = s.cust_id and p.payment_mode_id = c.instrument_id and p.product_id = m.product_id and p.payment_mode_id in (1,2,63,64,67)";
                query = "select m.loan_id, s.primary_phone, c.collection_amount, p.payment_modes, to_char(c.receipt_date,'DD/MM/YYYY')receipt_date, c.receipt_number from lms_tw.payment_mode p, lms_tw.loan_master m, lms_tw.loan_collection_master c, lms_tw.customer s, lms_tw.tbl_bulk_inst_collection t where c.collection_status = 1 and to_date(c.receipt_date) = to_date(sysdate) and t.loan_id = c.loan_id and m.loan_id = t.loan_id and c.receipt_number= t.receiptno and t.status_id = 1 and m.loan_id = c.loan_id and m.customer_id = s.cust_id and p.payment_mode_id = c.instrument_id and p.product_id = m.product_id and m.product_id != '46' and t.excel_id =" + _ReceivedCashPaymentRequest.excelid + "";
                List<ReceivedCashPaymentProperties> lst = objDbConnectionHandler.GetRecords<ReceivedCashPaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (lst.Count > 0)
                {
                    for (int i = 0; i < lst.Count; i++)
                    {

                        // string smsContent = "Dear Customer, We have received " + lst[0].payment_modes + " payment of Rs." + lst[0].collection_amount + " towards your Manappuram Finance Loan a/c no.XXXX" + lst[0].loan_id + " on " + lst[0].receipt_date + " against receipt number " + lst[0].receipt_number + "-Manappuram Finance ltd ";
                        string smsContent = "Dear Customer, We have received " + lst[i].payment_modes + " payment of Rs." + lst[i].collection_amount + " towards your Manappuram Finance Loan a/c no.XXXX" + lst[i].loan_id + " on " + lst[i].receipt_date + " against receipt number " + lst[i].receipt_number + "-Manappuram Finance ltd ";
                        //string smsContent = "Dear customer, We have received " + lst[0].payment_modes + " payment of Rs. " + lst[0].collection_amount + " towards your Manappuram Finance Loan a/c no. " + lst[0].loan_id + " on " + lst[0].receipt_date + " against receipt number " + lst[0].receipt_number + " Manappuram finance ltd";

                        //sendSMS("8310667388", smsContent, lst[i].loan_id);
                        sendSMS(lst[i].primary_phone, smsContent, lst[i].loan_id);


                    }


                }
                else
                {
                    _ReceivedCashPaymentResponse.message = "No pending emi";
                    _ReceivedCashPaymentResponse.status.code = APIStatus.no_Data_Found;
                    _ReceivedCashPaymentResponse.status.message = "No pending emi ";
                    _ReceivedCashPaymentResponse.status.flag = ProcessStatus.failed;
                    return _ReceivedCashPaymentResponse;

                }




                _ReceivedCashPaymentResponse.message = "SMS sent";
                _ReceivedCashPaymentResponse.status.code = APIStatus.success;
                _ReceivedCashPaymentResponse.status.message = "SMS sent to authority";
                _ReceivedCashPaymentResponse.status.flag = ProcessStatus.success;


            }
            catch (Exception ex)
            {
                _ReceivedCashPaymentResponse.status.flag = ProcessStatus.failed;
                _ReceivedCashPaymentResponse.status.code = APIStatus.exception;
                _ReceivedCashPaymentResponse.status.message = "Failed";
                _ReceivedCashPaymentResponse.status.message = ex.Message;

            }

            return _ReceivedCashPaymentResponse;
        }


        public VwChequeInHandResponse VwChequeInHand(VwChequeInHandRequest Request)
        {

            VwChequeInHandResponse Response = new VwChequeInHandResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "";


                query = " select amount from vw_chequeinhand t where t.ref_id='" + Request.loan_id + "'";
                decimal amnt = objDbConnectionHandler.GetRecord<decimal>(query, DbConnectionHandler.SQLMode.Query, null);
                if (amnt == 0)
                {
                    Response.status.message = "Success";
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;

                }
                else
                {
                    Response.status.message = "Amount is pending on Cheque In Hand Account!";
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Amount is pending on Cheque In Hand Account!";
                    Response.status.flag = ProcessStatus.failed;
                    return Response;

                }


            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Failed";
                Response.status.message = ex.Message;

            }

            return Response;
        }

        public PenalChargeResponse PenalCharge(PenalChargeRequest Request)
        {

            PenalChargeResponse Response = new PenalChargeResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "";


                query = "select fn_penalCharges('" + Request.loan_id + "') from dual";
                string penal = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (penal == null)
                {
                    Response.Pena_charge = "0||0";
                    Response.status.message = "Failed";
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Failed";
                    Response.status.flag = ProcessStatus.failed;

                }
                else
                {
                    Response.Pena_charge = penal;
                    Response.status.message = "Success";
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                    return Response;

                }


            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Failed";
                Response.status.message = ex.Message;

            }

            return Response;
        }

        public CollectionResponse SettlementPost(SettlementRequest settlementRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", settlementRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", settlementRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", settlementRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", settlementRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_settlementdtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                        collectionResponse.outputMessage = strings;
                        collectionResponse.status.code = APIStatus.success;
                        collectionResponse.status.message = "Success";
                        collectionResponse.status.flag = ProcessStatus.success;
                        #region refund
                        List<string> cmd = new List<string>();
                        DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                        DynamicParameters dynamicParameters = new DynamicParameters();
                        dynamicParameters.Add("image", Convert.FromBase64String(settlementRequest.attachement), DbType.Binary, ParameterDirection.Input);
                        cmd.Add("insert into TBL_LOAN_SETLLEMENT_DTL (loan_id,attachement,collectionid) values('" + settlementRequest.LOAN_ID + "',  :image " + "," + custDetails[2] + ")");
                        dynamicParameterList[0] = dynamicParameters;
                        int result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        if (settlementRequest.COLLECTION_AMT < 0)
                        {
                            int acctno = objDbConnectionHandler.ExecuteNonQuery("select fn_accountname(9," + settlementRequest.PRODUCT_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                            int refund = objDbConnectionHandler.ExecuteNonQuery("insert into transaction_detail(firm_id,branch_id,module_id,transno,ref_id,account_no,type,amount,tra_dt,pay_mode,value_dt,descr,userid,trans_id,contra_no,narration) " +
                                                                                "values(1,1,1,0,'" + settlementRequest.LOAN_ID + "'," + acctno + ",'D'," + settlementRequest.COLLECTION_AMT + ",sysdate,'TR',sysdate,null,null,null,null,null ", DbConnectionHandler.SQLMode.Query, null);
                        }

                        #endregion
                    }

                    else
                    {

                        collectionResponse.status.code = APIStatus.exception;
                        collectionResponse.status.message = custDetails[0];
                        collectionResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/SettlementPost", settlementRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public CollectionResponse SettlementSavePost(SettlementSaveRequest settlementRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string productid = string.Empty;
                productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + settlementRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

                int alert_flag_ind = 0;
                List<string> CMD = new List<string>();
                string statusquery = "select count(*) from loan_master t where t.loan_id='" + settlementRequest.loan_id + "' and t.loan_status=0";
                int count_status = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Loan is Closed";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                string statusquery1 = "select fn_validate_request('" + settlementRequest.loan_id + "','LOAN_A/C_CLOSURE') from dual ";
                string message = objDbConnectionHandler.GetRecord<string>(statusquery1, DbConnectionHandler.SQLMode.Query, null);
                if (message != "sucess")
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = message;
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                string query = "select count (*) from LOAN_COLLECTIONDTL t where UPPER(t.approve_ind)='Y' and t.loan_id='" + settlementRequest.loan_id + "'";
                int count = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Loan is Already settled";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                else
                {
                    query = "select count (*) from LOAN_COLLECTIONDTL t where upper(nvl(t.approve_ind,'N'))!='Y' and t.loan_id='" + settlementRequest.loan_id + "'";
                    int count1 = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (count1 > 0)
                    {
                        query = "select decode(t.approve_ind,'N',1,0) app from LOAN_COLLECTIONDTL t where  t.loan_id='" + settlementRequest.loan_id + "'";
                        int app = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (app != 1)
                        {
                            collectionResponse.outputMessage = "Alert";
                            collectionResponse.status.code = APIStatus.alert;
                            collectionResponse.status.message = "Already entered settlement,can you approve the same";
                            collectionResponse.status.flag = ProcessStatus.success;
                            return collectionResponse;
                        }
                        else
                        {
                            if (settlementRequest.final_amount >= 0)
                            {

                                if (settlementRequest.reason_id == "1")
                                {
                                    decimal sales_price = 0;
                                    string qu = "select nvl(sum(t.collection_amount),0) from loan_collection_master t  where t.loan_id ='" + settlementRequest.loan_id + "' and upper(t.installment_purpose)=upper('Asset Sale') and collection_status =1";
                                    decimal assetsaleamt = objDbConnectionHandler.ExecuteScalar<decimal>(qu, DbConnectionHandler.SQLMode.Query, null);
                                    if (settlementRequest.reason_field_name_value != "")
                                    {
                                        sales_price = Convert.ToDecimal(settlementRequest.reason_field_name_value);
                                    }
                                    if (assetsaleamt <= 0)
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Repo Sale ,So Asset Sales Price Cannot be zero, Please enter the Asset Sales Price . ";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                    if (sales_price <= 0)
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Repo Sale ,So Sales Price Cannot be zero ";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                    if (sales_price != assetsaleamt)
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Repo Sale ,So Sales Price and Asset Sale  Amount should be match.Asset Sale  Amount is " + assetsaleamt;
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }
                                if (settlementRequest.settlement_amount == settlementRequest.waiveramount)
                                {
                                    if (settlementRequest.final_amount == 0)
                                    {
                                        if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                        {
                                            collectionResponse.outputMessage = "Alert";
                                            collectionResponse.status.code = APIStatus.alert;
                                            collectionResponse.status.message = "This is waiver case,So Settlement Flag should be Yes and Legally Flag should be No";
                                            collectionResponse.status.flag = ProcessStatus.success;
                                            return collectionResponse;
                                        }
                                    }
                                    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }
                                //int shortfalllegalflag = 0;
                                //for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                //{
                                //    if (settlementRequest.loanDataList[i].ClosureChargeAmount != "0" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0.00")
                                //    {
                                //        shortfalllegalflag = shortfalllegalflag + 1;
                                //    }
                                //}
                                //if (shortfalllegalflag == 1)
                                //{

                                //    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                //    {
                                //        collectionResponse.outputMessage = "Alert";
                                //        collectionResponse.status.code = APIStatus.alert;
                                //        collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                                //        collectionResponse.status.flag = ProcessStatus.success;
                                //        return collectionResponse;
                                //    }
                                //}
                                if (settlementRequest.waiveramount > 0)
                                {
                                    if (settlementRequest.settlement_amount != settlementRequest.waiveramount)
                                    {

                                        if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                        {
                                            collectionResponse.outputMessage = "Alert";
                                            collectionResponse.status.code = APIStatus.alert;
                                            collectionResponse.status.message = "This have waiver Amount ,So Settlement Flag should be No and Legally Flag should be Yes";
                                            collectionResponse.status.flag = ProcessStatus.success;
                                            return collectionResponse;
                                        }
                                    }
                                }
                                if (settlementRequest.waiveramount == 0)
                                {
                                    if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is shortfall case ,So Settlement Flag should be No and Legally Flag should be Yes";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }


                            }

                            if (settlementRequest.final_amount < 0)
                            {
                                if (settlementRequest.waiveramount > 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "In Refund case waive off  cannot be permit ";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                int shotfallcount = 0;
                                if (settlementRequest.loanDataList != null)
                                    for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                    {
                                        if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                        {
                                            shotfallcount = shotfallcount + 1;
                                        }
                                        if (settlementRequest.loanDataList[i].ChargeName == "Debtors Balance" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                        {
                                            shotfallcount = shotfallcount + 1;
                                        }
                                    }
                                if (shotfallcount > 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "In Refund case cannot waived the amount against Principal amount and Debtors Balance";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                if (settlementRequest.Legally == "Yes")
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Refund case ,So Legal flag should be No";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }
                            int shotfallcount1 = 0;
                            int shotfallcount1ind = 0;
                            if (settlementRequest.loanDataList != null)
                                for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                {
                                    if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount1 = shotfallcount1 + 1;
                                        shotfallcount1ind = shotfallcount1ind + 1;
                                    }
                                    if (settlementRequest.loanDataList[i].ChargeName == "Fore Closure Penalty(Inclusive of Tax)" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount1 = shotfallcount1 + 1;
                                    }
                                }
                            if (shotfallcount1ind == 1)
                            {
                                if (shotfallcount1 == 1)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "Not allowing principal amount waive off only, please waive off in Fore Closure Penalty also";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }

                            }

                            //if (settlementRequest.final_amount < 0)
                            //{
                            //    int shotfallcountref = 0;
                            //    if (settlementRequest.loanDataList != null)
                            //        for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            //        {
                            //            if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                            //            {
                            //                shotfallcountref = shotfallcountref + 1;
                            //            }

                            //        }
                            //    if (shotfallcountref > 0)
                            //    {
                            //        collectionResponse.outputMessage = "Alert";
                            //        collectionResponse.status.code = APIStatus.alert;
                            //        collectionResponse.status.message = "It is  Refund case ,when waived the principal amount it goes to loss on sale, Are you sure you want to Confirm?";
                            //        collectionResponse.status.flag = ProcessStatus.success;
                            //        return collectionResponse;
                            //    }
                            //}
                            int closure_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_COLLECTIONDTL_HIS select * from LOAN_COLLECTIONDTL where loan_id ='" + settlementRequest.loan_id + "'");
                            CMD.Add("DELETE from LOAN_COLLECTIONDTL where loan_id ='" + settlementRequest.loan_id + "'");
                            CMD.Add("insert into LOAN_COLLECTIONDTL(loan_id   " +
                                                                         " ,product_id " +
                                                                         " ,firm_id " +
                                                                         " ,branch_id " +
                                                                         " ,loan_date " +
                                                                         " ,value_date " +
                                                                         " ,customer_id " +
                                                                         " ,customer_name " +
                                                                         " ,loan_amount " +
                                                                         " ,installment_paid " +
                                                                         " ,total_installment " +
                                                                         " ,unpaid_installment " +
                                                                         " ,principal_outstanding " +
                                                                         " ,interest_on_above " +
                                                                         " ,balance_on_account " +
                                                                         " ,overdue_interest " +
                                                                         " ,other_charges " +
                                                                         " ,settlement_amount " +
                                                                         " ,FINAL_SETTLEMENT_VALUE " +
                                                                         " ,waiver_amount " +
                                                                         " ,Remarks " +
                                                                         " ,reason_id " +
                                                                         " ,enter_date " +
                                                                         " ,enter_by    " +
                                                                         " ,LEGALLY_IND " +
                                                                         " ,SETTLEMENT_IND " +
                                                                         " ,ADDITIONAL_CHARGE " +
                                                                         " ,CHARGE_TAX_AMOUNT " +
                                                                         " ,CHARGE_TAXABLE_AMOUNT " +
                                                                         " ," + settlementRequest.reason_value_field_name +
                                                                         " ,CLOSURE_ID )  " +
                                                               " values (  '" + settlementRequest.loan_id + "'" +
                                                                           ",'" + productid + "'" +
                                                                           ",'" + settlementRequest.firm_id + "'" +
                                                                           ",'" + settlementRequest.branch_id + "'" +
                                                                           ",to_date('" + settlementRequest.loan_date + "','dd/MM/yyyy')" +
                                                                           ",to_date('" + settlementRequest.value_date + "','dd/MM/yyyy')" +
                                                                           ",'" + settlementRequest.cust_id + "'" +
                                                                           ",'" + settlementRequest.cust_name + "'" +
                                                                           ",'" + settlementRequest.loan_amount + "'" +
                                                                           ",'" + settlementRequest.installment_paid + "'" +
                                                                           ",'" + settlementRequest.total_installment + "'" +
                                                                           ",'" + settlementRequest.unpaid_installment + "'" +
                                                                           ",'" + settlementRequest.principal_outstanding + "'" +
                                                                           ",'" + settlementRequest.interest_on_above + "'" +
                                                                           ",'" + settlementRequest.balance_on_account + "'" +
                                                                           ",'" + settlementRequest.overdue_interest + "'" +
                                                                           ",'" + settlementRequest.other_charges + "'" +
                                                                           ",'" + settlementRequest.settlement_amount + "'" +
                                                                           ",'" + settlementRequest.final_amount + "'" +
                                                                           ",'" + settlementRequest.waiveramount + "'" +
                                                                           ",'" + settlementRequest.remarks + "'" +
                                                                           ",'" + settlementRequest.reason_id + "'" +
                                                                           " ,sysdate " +
                                                                           " ,'" + settlementRequest.enter_by + "'" +
                                                                           " ,'" + settlementRequest.Legally + "'" +
                                                                           " ,'" + settlementRequest.SettlementFlag + "'" +
                                                                           " ,'" + settlementRequest.AdditionalCharge + "'" +
                                                                           " ,'" + settlementRequest.TaxAmount + "'" +
                                                                           " ,'" + settlementRequest.TaxableAmount + "'" +
                                                                           " ,'" + settlementRequest.reason_field_name_value + "'" +
                                                                           " ," + closure_id + ")");
                            //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("update key_master set value=value+1 where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3");
                            DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                            DynamicParameters dynamicParameters = new DynamicParameters();
                            int result = 0;
                            if (settlementRequest.attachement != null)
                            {
                                if (settlementRequest.flag == 1)
                                {
                                    dynamicParameters.Add("image", Convert.FromBase64String(settlementRequest.attachement), DbType.Binary, ParameterDirection.Input);
                                    CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + settlementRequest.attachement_Ext + "',ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                    dynamicParameterList[0] = dynamicParameters;
                                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                                }
                                else if (settlementRequest.flag == 0)
                                {
                                    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                                    GeneralDataManager generalDataManager = new GeneralDataManager();
                                    List<LoanClosureDocumentProperties> documentList = new List<LoanClosureDocumentProperties>();
                                    string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + settlementRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                                    //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                                    int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);

                                    int documentNo = int.Parse(settlementRequest.Product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id)));
                                    CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                    string doc = generalDataManager.UpdateKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id));
                                    CMD.Add(doc);

                                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                                    loanClosureDocument.ApplicationId = Convert.ToInt32(application_id);
                                    loanClosureDocument.DocumentNo = documentNo;
                                    loanClosureDocument.Extension = settlementRequest.attachement_Ext;
                                    try
                                    {
                                        loanClosureDocument.Data = Convert.FromBase64String(settlementRequest.attachement);
                                    }
                                    catch (Exception ex)
                                    {
                                        collectionResponse.status.code = APIStatus.invalidParameterValue;
                                        collectionResponse.status.message = "Please provide a valid document format[should be base64] ";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                    documentList.Add(loanClosureDocument);

                                    for (int k1 = 0; k1 < documentList.Count; k1++)
                                    {
                                        LoanClosureDocumentProperties loanClosureDocumentMongo = documentList[k1];
                                        if (Docflag == 0)
                                        {
                                            UpdateDocuments(1, loanClosureDocumentMongo);
                                        }

                                    }

                                }

                            }


                            else
                            {
                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            }
                            #region waiverbifurication
                            CMD.Clear();

                            // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_COLL_WAIVERBIFURICAT_HIS select * from LOAN_COLL_WAIVERBIFURICATION where loan_id ='" + settlementRequest.loan_id + "' ");
                            CMD.Add("DELETE from LOAN_COLL_WAIVERBIFURICATION where loan_id ='" + settlementRequest.loan_id + "'");

                            for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            {
                                CMD.Add("insert into LOAN_COLL_WAIVERBIFURICATION(loan_id " +
                                                                                  " ,product_id                " +
                                                                                  " ,firm_id                   " +
                                                                                  " ,branch_id                 " +
                                                                                  " ,closure_id                " +
                                                                                  " ,charge_id                 " +
                                                                                  " ,charge_name               " +
                                                                                  " ,Charge_amount             " +
                                                                                  " ,closure_waived_amount     " +
                                                                                  " ,enter_date                 " +
                                                                                  " ,enter_by                  )" +
                                                                         "values('" + settlementRequest.loan_id + "','" +
                                                                                   productid + "','" +
                                                                                   settlementRequest.firm_id + "','" +
                                                                                   settlementRequest.branch_id + "','" +
                                                                                   closure_id + "','" +
                                                                                   settlementRequest.loanDataList[i].ChargeId + "','" +
                                                                                   settlementRequest.loanDataList[i].ChargeName + "','" +
                                                                                   settlementRequest.loanDataList[i].ChargeAmount + "','" +
                                                                                   settlementRequest.loanDataList[i].ClosureChargeAmount + "'," +
                                                                                   "sysdate '" +
                                                                                   settlementRequest.enter_by + "')");
                            }

                            int result0 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            #endregion
                            #region additionalcharge
                            CMD.Clear();
                            // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL_HIS select * from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "' ");
                            CMD.Add("DELETE from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "'");

                            for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            {
                                CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL(loan_id " +
                                                                                  " ,product_id                " +
                                                                                  " ,firm_id                   " +
                                                                                  " ,branch_id                 " +
                                                                                  " ,closure_id                " +
                                                                                  " ,charge_id                 " +
                                                                                  " ,charge_name               " +
                                                                                  " ,charge_rate               " +
                                                                                  " ,computed_on                " +
                                                                                  " ,amount                     " +
                                                                                  " ,total_charge_amount        " +
                                                                                  " ,tax_amount                 " +
                                                                                  " ,taxable_amount             " +
                                                                                  " ,enter_date                 " +
                                                                                  " ,enter_by                  )" +
                                                                         "values('" + settlementRequest.loan_id + "','" +
                                                                                   productid + "','" +
                                                                                   settlementRequest.firm_id + "','" +
                                                                                   settlementRequest.branch_id + "','" +
                                                                                   closure_id + "','" +
                                                                                   settlementRequest.loanChargeList[i].ChargeId + "','" +
                                                                                   settlementRequest.loanChargeList[i].ChargeName + "','" +
                                                                                   settlementRequest.loanChargeList[i].ChargeRate + "','" +
                                                                                   settlementRequest.loanChargeList[i].ComputedOn + "'," +
                                                                                   settlementRequest.loanChargeList[i].Amount + "'," +
                                                                                   settlementRequest.loanChargeList[i].TotalChargedAmount + "'," +
                                                                                   settlementRequest.loanChargeList[i].TaxAmount + "'," +
                                                                                   settlementRequest.loanChargeList[i].TaxableAmount + "'," +
                                                                                   "sysdate '" +
                                                                                   settlementRequest.enter_by + "')");
                            }

                            int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            #endregion
                            if (result > 0)
                            {
                                collectionResponse.outputMessage = "Success";
                                collectionResponse.status.code = APIStatus.success;
                                collectionResponse.status.message = "Successfully Requested for settlement";
                                collectionResponse.status.flag = ProcessStatus.success;
                            }
                            else
                            {

                                collectionResponse.status.code = APIStatus.failed;
                                collectionResponse.status.message = "Failed";
                                collectionResponse.status.flag = ProcessStatus.failed;
                            }
                        }
                    }
                    else
                    {
                        if (settlementRequest.settlement_amount == settlementRequest.waiveramount)
                        {
                            if (settlementRequest.final_amount == 0)
                            {
                                if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is waiver case,So Settlement Flag should be Yes and Legally Flag should be No";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }

                            if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }

                        }
                        if (settlementRequest.final_amount >= 0) //loss on sale case
                        {
                            if (settlementRequest.reason_id == "1")
                            {
                                decimal sales_price = 0;

                                string qu = "select nvl(sum(t.collection_amount),0) from loan_collection_master t  where t.loan_id ='" + settlementRequest.loan_id + "' and upper(t.installment_purpose)=upper('Asset Sale') and collection_status =1 ";
                                decimal assetsaleamt = objDbConnectionHandler.ExecuteScalar<decimal>(qu, DbConnectionHandler.SQLMode.Query, null);
                                if (settlementRequest.reason_field_name_value != "")
                                {
                                    sales_price = Convert.ToDecimal(settlementRequest.reason_field_name_value);
                                }
                                if (assetsaleamt <= 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Repo Sale ,So Asset Sales Price Cannot be zero Please enter the Asset Sale Price";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                if (sales_price <= 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Repo Sale ,So Sales Price Cannot be zero ";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                if (sales_price != assetsaleamt)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Repo Sale ,So Sales Price and Asset Sale  Amount should be match.Asset Sale  Amount is" + assetsaleamt;
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }
                            //int shortfalllegalflag = 0;
                            //for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            //{
                            //    if (settlementRequest.loanDataList[i].ClosureChargeAmount != "0" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0.00")
                            //    {
                            //        shortfalllegalflag = shortfalllegalflag + 1;
                            //    }
                            //}
                            //if (settlementRequest.waiveramount != 0)
                            //{

                            //    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                            //    {
                            //        collectionResponse.outputMessage = "Alert";
                            //        collectionResponse.status.code = APIStatus.alert;
                            //        collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                            //        collectionResponse.status.flag = ProcessStatus.success;
                            //        return collectionResponse;
                            //    }
                            //}
                            if (settlementRequest.waiveramount > 0)
                            {
                                if (settlementRequest.settlement_amount != settlementRequest.waiveramount)
                                {

                                    if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This have waiver Amount ,So Settlement Flag should be No and Legally Flag should be Yes";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }
                            }
                            if (settlementRequest.waiveramount == 0)
                            {
                                if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is shortfall case ,So Settlement Flag should be No and Legally Flag should be Yes";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }
                            //if (settlementRequest.waiveramount > 0)
                            //{
                            //    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                            //    {
                            //        collectionResponse.outputMessage = "Alert";
                            //        collectionResponse.status.code = APIStatus.alert;
                            //        collectionResponse.status.message = "This have waiver Amount ,So Settlement Flag should be Yes and Legally Flag should be No";
                            //        collectionResponse.status.flag = ProcessStatus.success;
                            //        return collectionResponse;
                            //    }
                            //}
                        }



                        if (settlementRequest.final_amount < 0) // refund case
                        {
                            if (settlementRequest.waiveramount > 0)
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "In Refund case waive off  cannot be permit ";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }
                            int shotfallcount = 0;
                            if (settlementRequest.loanDataList != null)
                                for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                {
                                    if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount = shotfallcount + 1;
                                    }
                                    if (settlementRequest.loanDataList[i].ChargeName == "Debtors Balance" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount = shotfallcount + 1;
                                    }
                                }
                            if (shotfallcount > 0)
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "In Refund case cannot waived the amount against Principal amount and Debtors Balance";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }
                            if (settlementRequest.Legally == "Yes")
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "This is Refund case ,So Legal flag should be No";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }
                        }
                        int shotfallcount1 = 0;
                        int shotfallcount1ind = 0;
                        if (settlementRequest.loanDataList != null)
                            for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            {
                                if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                {
                                    shotfallcount1 = shotfallcount1 + 1;
                                    shotfallcount1ind = shotfallcount1ind + 1;
                                }
                                if (settlementRequest.loanDataList[i].ChargeName == "Fore Closure Penalty(Inclusive of Tax)" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                {
                                    shotfallcount1 = shotfallcount1 + 1;
                                }
                            }
                        if (shotfallcount1ind == 1)
                        {
                            if (shotfallcount1 == 1)
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "Not allowing principal amount waive off only, please waive off in Fore Closure Penalty also";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }

                        }

                        int closure_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        CMD.Add("insert into LOAN_COLLECTIONDTL(loan_id   " +
                                                                        " ,product_id " +
                                                                        " ,firm_id " +
                                                                        " ,branch_id " +
                                                                        " ,loan_date " +
                                                                        " ,value_date " +
                                                                        " ,customer_id " +
                                                                        " ,customer_name " +
                                                                        " ,loan_amount " +
                                                                        " ,installment_paid " +
                                                                        " ,total_installment " +
                                                                        " ,unpaid_installment " +
                                                                        " ,principal_outstanding " +
                                                                        " ,interest_on_above " +
                                                                        " ,balance_on_account " +
                                                                        " ,overdue_interest " +
                                                                        " ,other_charges " +
                                                                        " ,settlement_amount " +
                                                                        " ,FINAL_SETTLEMENT_VALUE " +
                                                                        " ,waiver_amount " +
                                                                        " ,Remarks " +
                                                                        " ,reason_id " +
                                                                        " ,enter_date " +
                                                                        " ,enter_by " +
                                                                        " ,LEGALLY_IND " +
                                                                        " ,SETTLEMENT_IND " +
                                                                        " ,ADDITIONAL_CHARGE " +
                                                                        " ,CHARGE_TAX_AMOUNT " +
                                                                        " ,CHARGE_TAXABLE_AMOUNT " +
                                                                        " ," + settlementRequest.reason_value_field_name +
                                                                        " ,closure_id)  " +
                                                              " values (  '" + settlementRequest.loan_id + "'" +
                                                                          ",'" + productid + "'" +
                                                                          ",'" + settlementRequest.firm_id + "'" +
                                                                          ",'" + settlementRequest.branch_id + "'" +
                                                                          ",to_date('" + settlementRequest.loan_date + "','dd/MM/yyyy')" +
                                                                          ",to_date('" + settlementRequest.value_date + "','dd/MM/yyyy')" +
                                                                          ",'" + settlementRequest.cust_id + "'" +
                                                                          ",'" + settlementRequest.cust_name + "'" +
                                                                          ",'" + settlementRequest.loan_amount + "'" +
                                                                          ",'" + settlementRequest.installment_paid + "'" +
                                                                          ",'" + settlementRequest.total_installment + "'" +
                                                                          ",'" + settlementRequest.unpaid_installment + "'" +
                                                                          ",'" + settlementRequest.principal_outstanding + "'" +
                                                                          ",'" + settlementRequest.interest_on_above + "'" +
                                                                          ",'" + settlementRequest.balance_on_account + "'" +
                                                                          ",'" + settlementRequest.overdue_interest + "'" +
                                                                          ",'" + settlementRequest.other_charges + "'" +
                                                                          ",'" + settlementRequest.settlement_amount + "'" +
                                                                          ",'" + settlementRequest.final_amount + "'" +
                                                                          ",'" + settlementRequest.waiveramount + "'" +
                                                                          ",'" + settlementRequest.remarks + "'" +
                                                                          ",'" + settlementRequest.reason_id + "'" +
                                                                          ",sysdate " +
                                                                          ",'" + settlementRequest.enter_by + "'" +
                                                                          " ,'" + settlementRequest.Legally + "'" +
                                                                          " ,'" + settlementRequest.SettlementFlag + "'" +
                                                                          " ,'" + settlementRequest.AdditionalCharge + "'" +
                                                                          " ,'" + settlementRequest.TaxAmount + "'" +
                                                                          " ,'" + settlementRequest.TaxableAmount + "'" +
                                                                          " ,'" + settlementRequest.reason_field_name_value + "'" +
                                                                           " ," + closure_id + ")");
                        //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        CMD.Add("update key_master set value=value+1 where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3");
                        DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                        DynamicParameters dynamicParameters = new DynamicParameters();
                        int result = 0;
                        if (settlementRequest.attachement != null)
                        {
                            if (settlementRequest.flag == 1)
                            {
                                dynamicParameters.Add("image", Convert.FromBase64String(settlementRequest.attachement), DbType.Binary, ParameterDirection.Input);
                                CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENT =:image  ,ATTACHEMENT_EXT='" + settlementRequest.attachement_Ext + "',ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                dynamicParameterList[0] = dynamicParameters;
                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                            }
                            else if (settlementRequest.flag == 0)
                            {

                                LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                                GeneralDataManager generalDataManager = new GeneralDataManager();
                                List<LoanClosureDocumentProperties> documentList = new List<LoanClosureDocumentProperties>();
                                string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + settlementRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                                //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);

                                int documentNo = int.Parse(settlementRequest.Product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id)));
                                CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                string doc = generalDataManager.UpdateKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id));
                                CMD.Add(doc);

                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                                loanClosureDocument.ApplicationId = Convert.ToInt32(application_id);
                                loanClosureDocument.DocumentNo = documentNo;
                                loanClosureDocument.Extension = settlementRequest.attachement_Ext;
                                try
                                {
                                    loanClosureDocument.Data = Convert.FromBase64String(settlementRequest.attachement);
                                }
                                catch (Exception ex)
                                {
                                    collectionResponse.status.code = APIStatus.invalidParameterValue;
                                    collectionResponse.status.message = "Please provide a valid document format[should be base64] ";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                documentList.Add(loanClosureDocument);

                                for (int k1 = 0; k1 < documentList.Count; k1++)
                                {
                                    LoanClosureDocumentProperties loanClosureDocumentMongo = documentList[k1];
                                    if (Docflag == 0)
                                    {
                                        UpdateDocuments(1, loanClosureDocumentMongo);
                                    }

                                }

                            }


                        }
                        else
                        {
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        }

                        #region waiverbifurication
                        CMD.Clear();
                        // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                        for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                        {
                            CMD.Add("insert into LOAN_COLL_WAIVERBIFURICATION(loan_id " +
                                                                              " ,product_id                " +
                                                                              " ,firm_id                   " +
                                                                              " ,branch_id                 " +
                                                                              " ,closure_id                " +
                                                                              " ,charge_id                 " +
                                                                              " ,charge_name               " +
                                                                              " ,Charge_amount             " +
                                                                              " ,closure_waived_amount     " +
                                                                              " ,enter_date                 " +
                                                                              " ,enter_by                  )" +
                                                                     "values('" + settlementRequest.loan_id + "','" +
                                                                               productid + "','" +
                                                                               settlementRequest.firm_id + "','" +
                                                                               settlementRequest.branch_id + "','" +
                                                                               closure_id + "','" +
                                                                               settlementRequest.loanDataList[i].ChargeId + "','" +
                                                                               settlementRequest.loanDataList[i].ChargeName + "','" +
                                                                               settlementRequest.loanDataList[i].ChargeAmount + "','" +
                                                                               settlementRequest.loanDataList[i].ClosureChargeAmount + "'," +
                                                                               "sysdate, '" +
                                                                               settlementRequest.enter_by + "')");
                        }

                        int result0 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        #endregion
                        #region additionalcharge
                        CMD.Clear();
                        // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        //CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL_HIS select * from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "' ");
                        //CMD.Add("DELETE from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "'");

                        for (int i = 0; i < settlementRequest.loanChargeList.Count(); i++)
                        {
                            CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL(loan_id " +
                                                                              " ,product_id                " +
                                                                              " ,firm_id                   " +
                                                                              " ,branch_id                 " +
                                                                              " ,closure_id                " +
                                                                              " ,charge_id                 " +
                                                                              " ,charge_name               " +
                                                                              " ,charge_rate               " +
                                                                              " ,computed_on                " +
                                                                              " ,amount                     " +
                                                                              " ,total_charge_amount        " +
                                                                              " ,tax_amount                 " +
                                                                              " ,taxable_amount             " +
                                                                              " ,enter_date                 " +
                                                                              " ,enter_by                  )" +
                                                                     "values('" + settlementRequest.loan_id + "','" +
                                                                               productid + "','" +
                                                                               settlementRequest.firm_id + "','" +
                                                                               settlementRequest.branch_id + "','" +
                                                                               closure_id + "','" +
                                                                               settlementRequest.loanChargeList[i].ChargeId + "','" +
                                                                               settlementRequest.loanChargeList[i].ChargeName + "','" +
                                                                               settlementRequest.loanChargeList[i].ChargeRate + "', to_date('" +
                                                                               settlementRequest.loanChargeList[i].ComputedOn + "','dd/MM/yyyy') ,'" +
                                                                               settlementRequest.loanChargeList[i].Amount + "','" +
                                                                               settlementRequest.loanChargeList[i].TotalChargedAmount + "','" +
                                                                               settlementRequest.loanChargeList[i].TaxAmount + "','" +
                                                                               settlementRequest.loanChargeList[i].TaxableAmount + "'," +
                                                                               "sysdate, '" +
                                                                               settlementRequest.enter_by + "')");
                        }

                        int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        #endregion
                        if (result > 0)
                        {
                            collectionResponse.outputMessage = "Success";
                            collectionResponse.status.code = APIStatus.success;
                            collectionResponse.status.message = "Successfully Requested for Settlement";
                            collectionResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {

                            collectionResponse.status.code = APIStatus.failed;
                            collectionResponse.status.message = "Failed";
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                List<string> CMD = new List<string>();
                CMD.Clear();
                CMD.Add("DELETE from LOAN_COLLECTIONDTL where loan_id ='" + settlementRequest.loan_id + "'");
                CMD.Add("DELETE from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "'");
                CMD.Add("DELETE from LOAN_COLL_WAIVERBIFURICATION where loan_id ='" + settlementRequest.loan_id + "'");
                int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/SettlementSavePost", settlementRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public CollectionGetApprovalResponse GetSettlementDtlForApproval(settlementApprovalgetRequest request)
        {
            CollectionGetApprovalResponse response = new CollectionGetApprovalResponse();
            string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
            // string query = "select* from LOAN_COLLECTIONDTL where loan_id='" + request.loan_id + "' and FIRM_ID = " + request.firm_id + " and PRODUCT_ID = " + request.Product_id + " and BRANCH_ID ="+request.branch_id + " and APPROVED_BY is null";
            string query = "select loan_id " +
      " , product_id " +
      " , firm_id " +
      " , branch_id " +
      " , to_char(loan_date,'dd/MM/yyyy')  loan_date" +
      " , to_char(value_date,'dd/MM/yyyy') value_date " +
      " , customer_id  cust_id " +
      " , customer_name cust_name " +
      " , loan_amount " +
      " , installment_paid " +
      " , total_installment " +
      " , unpaid_installment " +
      " , principal_outstanding " +
      " , interest_on_above " +
      " , balance_on_account " +
      " , overdue_interest " +
      " , other_charges " +
      " , settlement_amount " +
      " ,FINAL_SETTLEMENT_VALUE  final_amount" +
      " , waiver_amount " +
      " , remarks " +
      " , reason_id " +
      " , enter_date " +
      " , enter_by " +
      " , approved_date " +
      " , approved_by " +
      " , attachement " +
      " , approve_ind " +
      " , attachement_ext " +
      " , attachement_type " +
      " , attachementname " +
     " ,  ENTER_BY REQUESTED_BY " +
     " ,  fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME " +
     " ,  ENTER_DATE REQUESTED_ON " +
     " , LEGALLY_IND Legally " +
     " , SETTLEMENT_IND SettlementFlag " +
     " , ADDITIONAL_CHARGE AdditionalCharge " +
     " ,CHARGE_TAX_AMOUNT  TaxAmount" +
     " ,CHARGE_TAXABLE_AMOUNT  TaxableAmount " +
     " ,SALES_PRICE " +
     " ,document_id " +
     ",FORE_CLOSURE_PERCENT" +
      " from loan_collectiondtl where loan_id='" + request.loan_id + "' and FIRM_ID = " + request.firm_id + " and PRODUCT_ID = " + productid + " and BRANCH_ID =" + request.branch_id + " and APPROVED_BY is null";

            List<SettlementtDtlProperties> SettlementList = objDbConnectionHandler.GetRecords<SettlementtDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);



            query = "select  1 slno,t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
                      " from LOAN_COLL_WAIVERBIFURICATION t " +
                      " where t.loan_id = '" + request.loan_id + "' and t.charge_name!='Total' " +
                      " union all " +
                      "select  999 slno,t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
                      " from LOAN_COLL_WAIVERBIFURICATION t " +
                      " where t.loan_id = '" + request.loan_id + "' and t.charge_name ='Total' order by slno";
            List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

            query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, charge_rate  ChargeRate ,to_char(computed_on,'dd/MM/yyyy') ComputedOn, " +
                    " amount  Amount ,total_charge_amount TotalChargedAmount , tax_amount TaxAmount ,taxable_amount TaxableAmount" +
               " from LOAN_COLL_CHARGE_DETAIL t " +
               " where t.loan_id = '" + request.loan_id + "'";
            List<loansettleadditionalchargeProperties> loanchargelist = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
            string queryy = "select t.lan_linked_app_id from loan_master t  where t.loan_id ='" + request.loan_id + "' ";
            object linkedloanid = objDbConnectionHandler.ExecuteScalar<object>(queryy, DbConnectionHandler.SQLMode.Query, null);
            if (linkedloanid == null)
            {
                string queryy1 = "select t.loan_id loanid  from loan_master t  where t.lan_linked_app_id ='" + request.loan_id + "' ";
                // object linkedloanid = objDbConnectionHandler.ExecuteNonQuery<object>(queryy1, DbConnectionHandler.SQLMode.Query, null);
                List<linkedloanProperties> linkedloanlist = objDbConnectionHandler.GetRecords<linkedloanProperties>(queryy1, DbConnectionHandler.SQLMode.Query, null);

                for (int i = 0; i < linkedloanlist.Count; i++)
                {
                    if (i == 0)
                    {
                        linkedloanid = linkedloanlist[i].loanid;
                    }
                    else
                    {
                        linkedloanid = linkedloanid + "," + linkedloanlist[i].loanid;
                    }

                }

            }
            if (linkedloanid != null)
            {
                SettlementList[0].linkedloanid = linkedloanid.ToString();
            }
            if (SettlementList.Count() > 0)
            {
                if (SettlementList[0].ATTACHEMENT == null)
                {
                    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();

                    loanClosureDocument = Get(SettlementList[0].document_id);
                    if (loanClosureDocument == null)
                    {
                        SettlementList[0].ATTACHEMENT = null;
                        SettlementList[0].attachement_Ext = null;
                    }
                    else
                    {
                        SettlementList[0].ATTACHEMENT = loanClosureDocument.Data;
                        SettlementList[0].attachement_Ext = loanClosureDocument.Extension;
                    }
                }


                response.SettlementList = SettlementList;
                response.loanDataList = loanDetailsList;
                response.loanChargeList = loanchargelist;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            else
            {
                response.status.code = APIStatus.no_Data_Found;
                response.status.message = "Loan A/C Closure Request details not found";
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }


        #region Get Document MONGO DB

        private LoanClosureDocumentProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();

            int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
            if (Docflag == 0)
            {
                loanClosureDocument = mongoDbConnectionHandler.Select<LoanClosureDocumentProperties>("LoanClosure_Documents", "DocumentNo", DocumentNo);
            }

            return loanClosureDocument;
        }

        #endregion

        public CollectionApprovalResponse SettlementDtlApprovalPost(settlementApprovalRequest request)
        {
            CollectionApprovalResponse collectionResponse = new CollectionApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<string> CMD = new List<string>();
                int result = 0;
                string query = "select nvl(enter_by,'0') from LOAN_COLLECTIONDTL where loan_id='" + request.loan_id + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == request.User_id)
                {
                    collectionResponse.status.message = "Maker and Author should not be same";
                    collectionResponse.status.flag = ProcessStatus.failed;
                    return collectionResponse;
                }
                /// if(request.flag==1)
                // {
                //    CMD.Add("update LOAN_COLLECTIONDTL set APPROVE_IND ='Y' , APPROVED_BY ='" + request.User_id + "' ,  APPROVED_DATE =sysdate  where loan_id ='" + request.loan_id + "' and product_id = " + request.Product_id);
                //}
                //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                //if (result > 0)
                //{
                if (request.flag == 1)
                {
                    string strings;

                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("CustId", request.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                    param1.Add("LoanId", request.loan_id, DbType.String, ParameterDirection.Input);
                    param1.Add("CollectionAmt", request.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("WaiverAmt", request.waiveramount, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("AdditionalCharge", request.AdditionalCharges, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("PaymentDtls", request.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_Loan_SettlementWaiverDtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {

                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {

                            #region refund
                            if (request.attachement != null)
                            {
                                List<string> cmd = new List<string>();
                                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                                DynamicParameters dynamicParameters = new DynamicParameters();
                                dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                                cmd.Add("insert into TBL_LOAN_SETLLEMENT_DTL (loan_id,attachement,collectionid) values('" + request.loan_id + "',:image," + custDetails[2] + ")");
                                dynamicParameterList[0] = dynamicParameters;
                                result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                            }
                            //if (settlementRequest.COLLECTION_AMT < 0)
                            //{
                            //    int acctno = objDbConnectionHandler.ExecuteNonQuery("select fn_accountname(9," + settlementRequest.PRODUCT_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                            //    int refund = objDbConnectionHandler.ExecuteNonQuery("insert into transaction_detail(firm_id,branch_id,module_id,transno,ref_id,account_no,type,amount,tra_dt,pay_mode,value_dt,descr,userid,trans_id,contra_no,narration) " +
                            //                                                        "values(1,1,1,0," + settlementRequest.LOAN_ID + "," + acctno + ",'D'," + settlementRequest.COLLECTION_AMT + ",sysdate,'TR',sysdate,null,null,null,null,null ", DbConnectionHandler.SQLMode.Query, null);
                            //}

                            #endregion

                            if (request.firm_id == "4")
                            {
                                string lon = request.loan_id;
                                string res = lon.Substring(lon.Length - 4);
                                string query1 = "select t.PRIMARY_PHONE from customer t where t.CUST_ID='" + request.CUST_ID + "'";
                                string mobileNo = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);

                                string smsContent = "Thank you for closing your loan A/C No." + res + " on " + DateTime.Now + " by paying Rs " + request.COLLECTION_AMT + " (last paid amount). Manappuram Asset Finance Ltd";

                                sendSMS(mobileNo, smsContent, lon);
                            }


                            collectionResponse.outputMessage = "Successfully Updated";
                            collectionResponse.status.code = APIStatus.success;
                            collectionResponse.status.message = custDetails[0];
                            collectionResponse.status.flag = ProcessStatus.success;
                        }
                        if (custDetails[1] == "0")
                        {
                            collectionResponse.outputMessage = custDetails[0];
                            collectionResponse.status.code = APIStatus.failed;
                            collectionResponse.status.message = strings;
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }


                    }
                    else
                    {
                        collectionResponse.outputMessage = "Failed";
                        collectionResponse.status.code = APIStatus.failed;
                        collectionResponse.status.message = strings;
                        collectionResponse.status.flag = ProcessStatus.failed;
                    }
                }

                if (request.flag == 2)
                {
                    string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                    CMD.Add("update LOAN_COLLECTIONDTL set APPROVE_IND ='N' , APPROVED_BY ='" + request.User_id + "' ,  APPROVED_DATE =sysdate  where loan_id ='" + request.loan_id + "' and product_id = " + productid);
                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        collectionResponse.outputMessage = "Successfully Rejected";
                        collectionResponse.status.code = APIStatus.success;
                        collectionResponse.status.message = "Loan closure rejected successfully";
                        collectionResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        collectionResponse.outputMessage = "Failed";
                        collectionResponse.status.code = APIStatus.failed;
                        collectionResponse.status.message = "Failed";
                        collectionResponse.status.flag = ProcessStatus.failed;
                    }

                }

            }

            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/SettlementDtlApprovalPost", request.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public CollectionBulkResponse BulkInstallment(CollectionBulkRequest request)
        {
            CollectionBulkResponse response = new CollectionBulkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string customerid;
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                string exception_remarks = "";


                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_bulk_inst_collection where UPPER(trim(excel_name))=UPPER(trim('" + request.ExcelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.alert;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;

                    return response;
                }

                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 119 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                for (int i = 0; i < request.collections.Count(); i++)
                {
                    int status_id = 1;

                    if (request.collections[i].InstrumentReferenceNumber == "" || request.collections[i].InstrumentReferenceNumber == null)
                    {
                        status_id = 0;
                        exception_remarks = "InstrumentReferenceNumber should not be blank";
                    }
                    else
                    {
                        int instrumentRefnosize = request.collections[i].InstrumentReferenceNumber.Length;

                        if (instrumentRefnosize > 250)
                        {
                            status_id = 0;
                            exception_remarks = "InstrumentReferenceNumber should not be exceed more than 250";
                            request.collections[i].InstrumentReferenceNumber = request.collections[i].InstrumentReferenceNumber.Substring(0, 249);
                        }
                    }
                    if (request.collections[i].ReceiptPurpose == "" || request.collections[i].ReceiptPurpose == null)
                    {
                        status_id = 0;
                        exception_remarks = "ReceiptPurpose should not be blank";
                    }
                    else
                    {
                        int receiptPurposesize = request.collections[i].ReceiptPurpose.Length;

                        if (receiptPurposesize > 20)
                        {
                            status_id = 0;
                            exception_remarks = "ReceiptPurpose should not be exceed more than 20";
                            request.collections[i].ReceiptPurpose = request.collections[i].ReceiptPurpose.Substring(0, 19);
                        }
                    }
                    if (request.collections[i].Status != "" && request.collections[i].Status != null)
                    {
                        int statussize = request.collections[i].Status.Length;

                        if (statussize > 20)
                        {
                            status_id = 0;
                            exception_remarks = "Status should not be exceed more than 20";
                            request.collections[i].Status = "";
                        }
                    }
                    if (request.collections[i].BounceCancelReason != "" && request.collections[i].BounceCancelReason != null)
                    {
                        int bouncecancelreasonsize = request.collections[i].BounceCancelReason.Length;

                        if (bouncecancelreasonsize > 20)
                        {
                            status_id = 0;
                            exception_remarks = "BounceCancelReason should not be exceed more than 20";
                            request.collections[i].BounceCancelReason = "";
                        }
                    }
                    if (request.collections[i].custId == null)
                    {
                        customerid = "999";
                    }
                    else
                    {
                        customerid = request.collections[i].custId;
                    }
                    string transactionDate;
                    DateTime parsedDateTime;
                    if (request.collections[i].TRANSACTIONDATE != null)
                    {
                        if (request.collections[i].TRANSACTIONDATE != "")
                        {
                            string transactionDate1 = request.collections[i].TRANSACTIONDATE.ToString();

                            //string transactionDate2 = transactionDate1.Substring(0, 10);




                            //if (DateTime.TryParseExact(transactionDate2, "yyyy-MM-dd",
                            //                    CultureInfo.InvariantCulture,
                            //                    DateTimeStyles.None,
                            //                    out parsedDateTime)) ;


                            //transactionDate = parsedDateTime.ToString("dd/MMM/yyyy");
                            transactionDate = Convert.ToDateTime(request.collections[i].TRANSACTIONDATE).ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            transactionDate = "";
                        }
                    }
                    else
                    {
                        transactionDate = "";
                    }
                    string depositeDate;

                    if (request.collections[i].DEPOSITDATE != "")
                    {
                        if (request.collections[i].DEPOSITDATE != null)
                        {
                            //string depositeDate1 = request.collections[i].DEPOSITDATE.ToString();
                            //string depositeDate2 = depositeDate1.Substring(0, 10);

                            //DateTime parsedDateTime1;
                            //if (DateTime.TryParseExact(depositeDate2, "yyyy-MM-dd",
                            //                    CultureInfo.InvariantCulture,
                            //                    DateTimeStyles.None,
                            //                    out parsedDateTime1)) ;

                            //depositeDate = parsedDateTime1.ToString("dd/MMM/yyyy");
                            depositeDate = Convert.ToDateTime(request.collections[i].DEPOSITDATE).ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            depositeDate = "";
                        }
                    }
                    else
                    {
                        depositeDate = "";
                    }

                    string paymentdl = request.paymentmodeId + "^" +
                                       request.ledgerId + "^" +
                                       request.subledgerId + "^" +
                                       request.collections[i].InstrumentReferenceNumber + "^" +
                                       Convert.ToDateTime(request.valueDt).ToString("dd/MMM/yyyy") + "^" +
                                       request.firmId + "^" +
                                       request.branchId + "^" +
                                       request.userId + "^" +
                                       transactionDate + "^" +
                                       request.collections[i].ReceiptNo + "^" +
                                       depositeDate + "^" +
                                       request.collections[i].ReceiptPurpose + "^" +
                                       request.collections[i].Status + "^" +
                                       request.collections[i].Remarks + "^" +
                                       "0^" + request.collections[i].Remarks + "";
                    string TRANSACTIONDATE = request.collections[i].TRANSACTIONDATE;
                    TRANSACTIONDATE = request.collections[i].TRANSACTIONDATE;

                    string DEPOSITDATE = request.collections[i].TRANSACTIONDATE;


                    if (request.paymentmodeId != 63 && request.paymentmodeId != 82)
                    {
                        string qry_check = "select count(*) from tbl_bulk_inst_collection " +
                                            "where LOAN_ID = '" + request.collections[i].loanId + "' " +
                                            "and collection_amt = " + request.collections[i].collAmt + " " +
                                            "and INSTRUMENTREFERENCE = '" + request.collections[i].InstrumentReferenceNumber + "' " +
                                            "and status_id = 1 and RECEIPTNO='" + request.collections[i].ReceiptNo + "'";
                        int check_count = objDbConnectionHandler.ExecuteScalar<int>(qry_check, DbConnectionHandler.SQLMode.Query, null);

                        if (check_count > 0)
                        {
                            status_id = 0;
                            exception_remarks = "Already collected data";
                        }
                    }
                    if (transactionDate == "" || request.collections[i].collAmt == 0 || depositeDate == "")
                    {
                        status_id = 0;
                        string des = null;
                        if (transactionDate == "" || depositeDate == "")
                        {
                            des = "Date should not be blank ";
                        }
                        if (request.collections[i].collAmt == 0)
                        {
                            des = "Amount should not be blank ";
                        }
                        if (request.collections[i].TRANSACTIONDATE == null && request.collections[i].collAmt == 0)
                        {

                            des = "Date and Amount should not be blank ";
                        }

                        exception_remarks = des;
                    }
                    else
                    {
                        if (transactionDate.ToString() == "01/Jan/0001")
                        {
                            exception_remarks = "Invalid date format";
                            status_id = 0;
                        }

                        if (depositeDate.ToString() == "01/Jan/0001")
                        {
                            exception_remarks = "Invalid date format";
                            status_id = 0;
                        }
                    }
                    _CMD.Add("insert into tbl_bulk_inst_collection(EXCEL_ID," +
                                                                   "FIRM_ID," +
                                                                   "BRANCH_ID," +
                                                                   "CUST_ID," +
                                                                   "LOAN_ID," +
                                                                   "collection_amt," +
                                                                   "payment_dtl," +
                                                                   "ENTER_BY," +
                                                                   "ENTER_DATE," +
                                                                   "INSTRUMENTREFERENCE," +
                                                                   "RECEIPTNO," +
                                                                   "LOANACCOUNTNUMBER," +
                                                                   "PAYMENTMODE," +
                                                                   "RECEIPTPURPOSE," +
                                                                   "STATUS," +
                                                                   "BOUNCECANCELREASON," +
                                                                   "BOUNCECANCELDATE," +
                                                                   "REMARKS," +
                                                                   "DEPOSITDATE," +
                                                                   "RECORDNO," +
                                                                   "TRANSACTIONDATE," +
                                                                   "ACCNUMBER," +
                                                                   "excel_name," +
                                                                   "STATUS_ID," +
                                                                   "EXCEPTION_REMARKS) " +
                                                           "values(" + id + "," +
                                                                   "" + request.firmId + "," +
                                                                   "" + request.branchId + "," +
                                                                   "'" + customerid + "'," +
                                                                   "'" + request.collections[i].loanId + "'," +
                                                                   "" + request.collections[i].collAmt + "," +
                                                                   "'" + paymentdl + "'," +
                                                                   "'" + request.userId + "'," +
                                                                   "sysdate," +
                                                                   "'" + request.collections[i].InstrumentReferenceNumber + "'," +
                                                                   "'" + request.collections[i].ReceiptNo + "'," +
                                                                   "'" + request.collections[i].LoanAccountNumber + "'," +
                                                                   "'" + request.collections[i].PaymentMode + "'," +
                                                                   "'" + request.collections[i].ReceiptPurpose + "'," +
                                                                   "'" + request.collections[i].Status + "'," +
                                                                   "'" + request.collections[i].BounceCancelReason + "'," +
                                                                   "'" + request.collections[i].BounceCancelDate + "'," +
                                                                   "'" + request.collections[i].Remarks + "'," +
                                                                   "'" + depositeDate + "'," +
                                                                   "'" + request.collections[i].RECORDNO + "'," +
                                                                   "'" + transactionDate + "'," +
                                                                   "'" + request.collections[i].ACCNO + "'," +
                                                                   "'" + request.ExcelName + "'," +
                                                                   "" + status_id + "," +
                                                                   "'" + exception_remarks + "')");
                    //

                    exception_remarks = "";
                }
                _CMD.Add("update key_master set value=value+1 where key_id = 119 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_insta_bulk_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            List<CollectionBulkPropoerties> bulkPropoerties = objDbConnectionHandler.GetRecords<CollectionBulkPropoerties>("select * from TBL_BULK_INST_COLLECTION where EXCEL_ID=" + id + "", DbConnectionHandler.SQLMode.Query, null);
                            // response.outputMessage = strings;

                            response.bulkPropoerties = bulkPropoerties;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.status.flag = ProcessStatus.success;
                        }

                        else
                        {

                            response.status.code = APIStatus.exception;
                            response.status.message = custDetails[0];
                            response.status.flag = ProcessStatus.failed;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/BulkCollection", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public LoanSearchResponse GetLoanData(string loanid, int firmid, int productid)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string prodid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + loanid + "'", DbConnectionHandler.SQLMode.Query, null);
                //if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                //{
                query = "select t.loan_id loan_id, t.customer_name customer_name, t.customer_id, a.primary_phone primary_phone, t.loan_amount loan_amount," +
                    " t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master  b,loan_classification_master c" +
                    " where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and t.loan_id='" + loanid + "' and t.firm_id = " + firmid + " and t.product_id = " + prodid + " order by t.customer_name";
                //}
                //else
                //{
                //    query = "select t.loan_id loan_id, t.customer_name customer_name, t.customer_id,a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanData", "", ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }
        public InstallmentDtlResponse GetCustomerDetails(CustomerGetRequest _customerGetRequest)
        {
            InstallmentDtlResponse customerDetailsResponse = new InstallmentDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_collection_sch('" + _customerGetRequest.LOGIN_ID + "') from dual", DbConnectionHandler.SQLMode.Query, null);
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
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getInstDetails", _customerGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return customerDetailsResponse;
        }
        public InstallmentDtlResponse MortgageGetCustomerDetails(CustomerGetRequest _customerGetRequest)
        {
            InstallmentDtlResponse customerDetailsResponse = new InstallmentDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            List<InstallmentDtlProperties> loanDetailsList = new List<InstallmentDtlProperties>();
            InstallmentDtlProperties loanDetailsProperties = new InstallmentDtlProperties();
            decimal mx_inst = 0, mx_Tenure = 0, Balance = 0;
            try
            {
                List<string> cmd = new List<string>();
                string query = string.Empty;
                int applicationId = objDbConnectionHandler.GetRecord<int>("select l.application_id from loan_master l, application_mst a where l.loan_id='" + _customerGetRequest.LOGIN_ID + "' and l.application_id=a.application_id and loan_status<>0", DbConnectionHandler.SQLMode.Query, null);
                cmd = objDbConnectionHandler.GetRecords<string>("select l.loan_id from loan_master l, application_mst a where l.application_Id=" + applicationId + " and l.application_id=a.application_id and loan_status<>0", DbConnectionHandler.SQLMode.Query, null);
                if (cmd.Count() > 0)
                {
                    for (int i = 0; i < cmd.Count(); i++)
                    {
                        string loanData = objDbConnectionHandler.GetRecord<string>("select fn_collection_sch('" + cmd[i] + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                        if (loanData != null)
                        {
                            string[] loanDetails = loanData.Split('^');
                            mx_inst = mx_inst + Convert.ToDecimal(loanDetails[0]);
                            mx_Tenure = mx_Tenure + Convert.ToDecimal(loanDetails[1]);
                            Balance = Balance + Convert.ToDecimal(loanDetails[2]);
                        }
                    }
                    loanDetailsProperties.mx_inst = mx_inst;
                    loanDetailsProperties.mx_Tenure = mx_Tenure;
                    loanDetailsProperties.Balance = Balance;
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
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/MgetInstDetails", _customerGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return customerDetailsResponse;
        }
        public LoanDetailsResponse GetLoanDtls(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select fn_PendingClearance('" + _loanGetDataRequest.LOAN_ID + "') from dual";
                decimal pendind_amt = objDbConnectionHandler.ExecuteScalar<decimal>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendind_amt > 0)
                {
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Please clear the unrealized collection";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                    return loanDetailsResponse;
                }
                query = "select to_char(max(tra_dt),'dd/Mon/yyyy') from loan_tran where loan_no = '" + _loanGetDataRequest.LOAN_ID + "' ";
                DateTime tra_dt = objDbConnectionHandler.ExecuteScalar<DateTime>(query, DbConnectionHandler.SQLMode.Query, null);
                DateTime value_dt = Convert.ToDateTime(_loanGetDataRequest.valueDt);
                if (tra_dt > value_dt)
                {
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Last transaction date is " + tra_dt.ToString("dd/MMM/yyyy") + ". So please select a value date higher than " + tra_dt.ToString("dd/MMM/yyyy");
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                    return loanDetailsResponse;
                }
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_forclosureDtls('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",to_date('" + _loanGetDataRequest.valueDt + "', 'dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('|');
                    List<LoandataProperties> loanDetailsList = new List<LoandataProperties>();
                    LoandataProperties loanDataProperties = new LoandataProperties();
                    loanDataProperties.TOTAL_PRINCIPLE = Convert.ToDecimal(loanDetails[0]);
                    loanDataProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[1]);
                    loanDataProperties.TOTAL_INTEREST = Convert.ToDecimal(loanDetails[2]);
                    loanDataProperties.TOTAL_OVERDUE = Convert.ToDecimal(loanDetails[3]);
                    loanDataProperties.TOTAL_OTHER_CHARGES = Convert.ToDecimal(loanDetails[4]);
                    loanDataProperties.Forclosureamount = Convert.ToDecimal(loanDetails[5]);
                    loanDataProperties.LateFee = Convert.ToDecimal(loanDetails[3]);
                    loanDataProperties.TOTAL_OUTSTANDING = Convert.ToDecimal(loanDetails[17]);
                    loanDataProperties.TOTAL_PAYABLE = Convert.ToDecimal(loanDetails[11]);
                    string qu = "select nvl(sum(t.collection_amount),0) from loan_collection_master t  where t.loan_id ='" + _loanGetDataRequest.LOAN_ID + "' and t.installment_purpose='Asset Sale' and collection_status =1";
                    decimal assetsaleamt = objDbConnectionHandler.ExecuteScalar<decimal>(qu, DbConnectionHandler.SQLMode.Query, null);
                    loanDataProperties.asset_sale_price = assetsaleamt;

                    string queryy = "select t.lan_linked_app_id from loan_master t  where t.loan_id ='" + _loanGetDataRequest.LOAN_ID + "' ";
                    object linkedloanid = objDbConnectionHandler.ExecuteScalar<object>(queryy, DbConnectionHandler.SQLMode.Query, null);
                    if (linkedloanid == null)
                    {
                        string queryy1 = "select t.loan_id loanid  from loan_master t  where to_char (t.lan_linked_app_id )='" + _loanGetDataRequest.LOAN_ID + "' ";
                        // object linkedloanid = objDbConnectionHandler.ExecuteNonQuery<object>(queryy1, DbConnectionHandler.SQLMode.Query, null);
                        List<linkedloanProperties> linkedloanlist = objDbConnectionHandler.GetRecords<linkedloanProperties>(queryy1, DbConnectionHandler.SQLMode.Query, null);

                        for (int i = 0; i < linkedloanlist.Count; i++)
                        {
                            if (i == 0)
                            {
                                linkedloanid = linkedloanlist[i].loanid;
                            }
                            else
                            {
                                linkedloanid = linkedloanid + "," + linkedloanlist[i].loanid;
                            }

                        }

                    }
                    if (linkedloanid != null)
                    {
                        loanDataProperties.linkedloanid = linkedloanid.ToString();
                    }




                    //loanDataProperties.TOTAL_PAYABLE = Convert.ToDecimal(loanDetails[0]);
                    ////loanDataProperties.TOTAL_PRINCIPLE = Convert.ToDecimal(loanDetails[1]);
                    //loanDataProperties.TOTAL_INTEREST = Convert.ToDecimal(loanDetails[2]);
                    //loanDataProperties.TOTAL_OVERDUE = Convert.ToDecimal(loanDetails[3]);
                    ////loanDataProperties.TOTAL_OTHER_CHARGES = Convert.ToDecimal(loanDetails[4]);
                    //loanDataProperties.TOTAL_OUTSTANDING = Convert.ToDecimal(loanDetails[5]);
                    ////loanDataProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    //loanDataProperties.Forclosureamount = Convert.ToDecimal(loanDetails[7]);
                    //loanDataProperties.LateFee = Convert.ToDecimal(loanDetails[8]);
                    //loanDataProperties.Total = Convert.ToDecimal(loanDetails[9]);
                    loanDataProperties.waiver_amount = objDbConnectionHandler.GetRecord<decimal>("select nvl(a.wiver_amt,0) from loan_waiver_dtl a where a.loan_id ='" + _loanGetDataRequest.LOAN_ID + "' and a.firm_id =" + _loanGetDataRequest.FIRM_ID, DbConnectionHandler.SQLMode.Query, null);
                    loanDetailsList.Add(loanDataProperties);
                    loanDetailsResponse.loanDataList = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanSettleDtls", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }
        public LoanDetailsResponse GetForclosureDtl(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_forclosureDtls('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (loanData != null)
                {
                    //return nvl(FuturePrincipleDue,0) || '|' || nvl(PrincipleDueEmi,0) || '|' ||  nvl(InterestDuePeriod,0) || '|' || nvl(ChargePaid,0) || '|' || nvl(ChargeDue,0) || '|' || nvl(ForcloserCharge,0) || '|' || nvl(UnrealizedReceipt,0) || '|' || nvl(latePaymentFeeCharge,0)|| '|' || NVL(latepaymentinterestcharge,0)|| '|' ||nvl(chequecharge,0)|| '|' || nvl(othercharge,0)|| '|' || nvl(pendinginstallment,0)|| '|' || nvl(refund,0)|| '|' || nvl(wavieramt,0)|| '|' || nvl(totalreceivable,0)|| '|' || nvl(perdayintrst,0);
                    string[] loanDetails = loanData.Split('|');
                    List<ForeclosurePropoerties> loanDetailsList = new List<ForeclosurePropoerties>();
                    ForeclosurePropoerties loanDataProperties = new ForeclosurePropoerties();
                    loanDataProperties.future_principle_due = Convert.ToDecimal(loanDetails[0]);
                    loanDataProperties.principle_due_on_emi = Convert.ToDecimal(loanDetails[1]);
                    loanDataProperties.intrest_due_gap_period = Convert.ToDecimal(loanDetails[2]);
                    loanDataProperties.charges_paid = Convert.ToDecimal(loanDetails[3]);
                    loanDataProperties.charge_due = Convert.ToDecimal(loanDetails[4]);
                    loanDataProperties.forcloser_charges = Convert.ToDecimal(loanDetails[5]);
                    loanDataProperties.unrealized_receipts = Convert.ToDecimal(loanDetails[6]);

                    loanDataProperties.latePaymentFeeCharge = Convert.ToDecimal(loanDetails[7]);
                    loanDataProperties.latepaymentinterestcharge = Convert.ToDecimal(loanDetails[8]);
                    loanDataProperties.chequecharge = Convert.ToDecimal(loanDetails[9]);
                    //loanDataProperties.othercharge = Convert.ToDecimal(loanDetails[10]);
                    loanDataProperties.othercharge = Convert.ToDecimal(loanDetails[20]);
                    loanDataProperties.pendinginstallment = Convert.ToDecimal(loanDetails[11]);
                    loanDataProperties.refund = Convert.ToDecimal(loanDetails[12]);
                    loanDataProperties.wavieramt = Convert.ToDecimal(loanDetails[13]);
                    loanDataProperties.totalreceivable = Convert.ToDecimal(loanDetails[14]);
                    loanDataProperties.perdayintrst = Convert.ToDecimal(loanDetails[15]);
                    loanDataProperties.IntrstTill = Convert.ToDecimal(loanDetails[16]);
                    loanDataProperties.TotalOutstanding = Convert.ToDecimal(loanDetails[17]);
                    loanDataProperties.Foreclosurechargepercentage = loanDetails[19].ToString();

                    loanDetailsList.Add(loanDataProperties);
                    loanDetailsResponse.foreclosures = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getForclosureDtls", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }
        public InstCollectionResponse addForclosureDtl(FloreclousreRequest request)
        {
            InstCollectionResponse response = new InstCollectionResponse();
            List<string> cmd = new List<string>();
            try
            {
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_forclosure_dtl where loan_id='" + request.loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    cmd.Add("insert into tbl_forclosure_dtl(loan_id,future_principle_due,  principle_due_on_emi  , intrest_due_gap_period, charges_paid ,charge_due, forcloser_charges , unrealized_receipts,  enter_by  ,enter_date) " +
                        "values('" + request.loanId + "'," + request.future_principle_due + "," + request.principle_due_on_emi + "," + request.intrest_due_gap_period + "," + request.charges_paid + "," + request.charge_due + "," + request.forcloser_charges + "," + request.unrealized_receipts + "," + request.userId + ",sysdate)");
                }
                else
                {
                    cmd.Add("update tbl_forclosure_dtl set future_principle_due=" + request.future_principle_due + ", principle_due_on_emi=" + request.principle_due_on_emi + "," +
                        " intrest_due_gap_period=" + request.intrest_due_gap_period + ", charges_paid=" + request.charges_paid + ", charge_due=" + request.charge_due + ", forcloser_charges=" + request.forcloser_charges + ", unrealized_receipts=" + request.unrealized_receipts + ", MODIFIED_BY=" + request.userId + ", MODIFIED_DATE =sysdate where loan_id='" + request.loanId + "'");
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);


                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/AddForclosureDtls", request.ToString(), ex.Message.ToString(), null);

                return response;
            }
            return response;

        }
        public LoanDetailsResponse MortgageGetLoanDtls(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            List<LoandataProperties> loanDetailsList = new List<LoandataProperties>();
            LoandataProperties loanDataProperties = new LoandataProperties();
            try
            {
                decimal TOTAL_PAYABLE = 0, TOTAL_PRINCIPLE = 0, TOTAL_INTEREST = 0, TOTAL_OVERDUE = 0, TOTAL_OTHER_CHARGES = 0, TOTAL_OUTSTANDING = 0, SETTLEMENT_VALUE = 0;
                List<string> cmd = new List<string>();
                string query = string.Empty;
                int applicationId = objDbConnectionHandler.GetRecord<int>("select l.application_id from loan_master l, application_mst a where l.loan_id='" + _loanGetDataRequest.LOAN_ID + "' and l.application_id=a.application_id and loan_status<>0", DbConnectionHandler.SQLMode.Query, null);
                cmd = objDbConnectionHandler.GetRecords<string>("select l.loan_id from loan_master l, application_mst a where l.application_Id=" + applicationId + " and l.application_id=a.application_id and loan_status<>0", DbConnectionHandler.SQLMode.Query, null);
                if (cmd.Count() > 0)
                {

                    for (int i = 0; i < cmd.Count(); i++)
                    {
                        string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDataDtls(" + cmd[i] + "," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                        if (loanData != null)
                        {
                            string[] loanDetails = loanData.Split('|');

                            TOTAL_PAYABLE = TOTAL_PAYABLE + Convert.ToDecimal(loanDetails[0]);
                            TOTAL_PRINCIPLE = TOTAL_PRINCIPLE + Convert.ToDecimal(loanDetails[1]);
                            TOTAL_INTEREST = TOTAL_INTEREST + Convert.ToDecimal(loanDetails[2]);
                            TOTAL_OVERDUE = TOTAL_OVERDUE + Convert.ToDecimal(loanDetails[3]);
                            TOTAL_OTHER_CHARGES = TOTAL_OTHER_CHARGES + Convert.ToDecimal(loanDetails[4]);
                            TOTAL_OUTSTANDING = TOTAL_OUTSTANDING + Convert.ToDecimal(loanDetails[5]);
                            SETTLEMENT_VALUE = SETTLEMENT_VALUE + Convert.ToDecimal(loanDetails[6]);
                        }
                    }
                    loanDataProperties.TOTAL_PAYABLE = TOTAL_PAYABLE;
                    loanDataProperties.TOTAL_PRINCIPLE = TOTAL_PRINCIPLE;
                    loanDataProperties.TOTAL_INTEREST = TOTAL_INTEREST;
                    loanDataProperties.TOTAL_OVERDUE = TOTAL_OVERDUE;
                    loanDataProperties.TOTAL_OTHER_CHARGES = TOTAL_OTHER_CHARGES;
                    loanDataProperties.TOTAL_OUTSTANDING = TOTAL_OUTSTANDING;
                    loanDataProperties.SETTLEMENT_VALUE = SETTLEMENT_VALUE;
                    loanDetailsList.Add(loanDataProperties);
                    loanDetailsResponse.loanDataList = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/MgetLoanSettleDtls", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }
        public CheckDealerResponse CheckDealerOrCustomer(CheckDealerRequest request)
        {
            CheckDealerResponse response = new CheckDealerResponse();
            try
            {
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from disbursement_details t, dealer_master d where t.loan_id='" + request.LOAN_ID + "'  and d.dealer_id=t.disbursed_to and d.status_id=1", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/IsDealer", request.ToString(), ex.Message.ToString(), null);

            }
            return response;

        }
        public LoanDetailsResponse GetInterestDtl(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_interestCertificate('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (loanData != null)
                {

                    string[] loanDetails = loanData.Split('|');
                    List<InterestCertificateProperties> loanDetailsList = new List<InterestCertificateProperties>();
                    InterestCertificateProperties loanDataProperties = new InterestCertificateProperties();
                    loanDataProperties.principal = Convert.ToDecimal(loanDetails[0]);
                    loanDataProperties.interest = Convert.ToDecimal(loanDetails[1]);
                    loanDataProperties.interestOnlyInstallment = loanDetails[2];
                    loanDataProperties.propertyValue = Convert.ToDecimal(loanDetails[3]);
                    loanDataProperties.fromyr = loanDetails[4];
                    loanDataProperties.toyr = loanDetails[5];
                    loanDataProperties.typeflag = Convert.ToInt32(loanDetails[6]);
                    loanDataProperties.principalAmt = loanDetails[7];
                    loanDataProperties.interestAmt = loanDetails[8];
                    loanDataProperties.valueAmt = loanDetails[9];
                    loanDataProperties.productName = loanDetails[10];

                    // string coapplicant = objDbConnectionHandler.ExecuteScalar<string>("select t.customer_name from loan_applicants_dtl t where t.application_id =(select application_id from loan_master a where a.loan_id = " + _loanGetDataRequest.LOAN_ID + ") and t.applicant_type = 'C'", DbConnectionHandler.SQLMode.Query, null);

                    loanDetailsList.Add(loanDataProperties);
                    loanDetailsResponse.certificateProperties = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;

                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getInterestCertificate", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }
        public getLoanSettleWaiverBifuricationResponse getLoanSettleWaiverBifurication(LoanGetDataRequest _loanGetDataRequest)
        {
            getLoanSettleWaiverBifuricationResponse loanDetailsResponse = new getLoanSettleWaiverBifuricationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select  * " +
                                              " from table(closure_waiver_bifurication(" + _loanGetDataRequest.FIRM_ID + "," + _loanGetDataRequest.Product_ID + ",'" + _loanGetDataRequest.LOAN_ID + "',to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy')))";

                //string query = string.Empty;
                //query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, sum(t.charge_amount)  ChargeAmount" +
                //        " from loan_charge_detail t "+
                //        " where t.loan_id = "+_loanGetDataRequest.LOAN_ID+
                //        " and nvl(t.amount_rcvd,0) = 0 "+
                //        " group by t.charge_id,t.charge_name";
                List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                decimal TotalChargeAmount = 0;
                for (int i = 0; i < loanDetailsList.Count(); i++)
                {
                    decimal chargeamount = Convert.ToDecimal(loanDetailsList[i].ChargeAmount);
                    TotalChargeAmount = TotalChargeAmount + chargeamount;
                }
                WaiverBifuricationProperties loanDataProperties4 = new WaiverBifuricationProperties();
                loanDataProperties4.ChargeName = "Total";
                loanDataProperties4.ChargeAmount = TotalChargeAmount;
                loanDetailsList.Add(loanDataProperties4);
                //string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDataDtls(" + _loanGetDataRequest.LOAN_ID + "," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (loanDetailsList != null)
                {
                    //string[] loanDetails = loanData.Split('|');
                    ////List<WaiverBifuricationProperties> loanDetailsList = new List<WaiverBifuricationProperties>();
                    //WaiverBifuricationProperties loanDataProperties = new WaiverBifuricationProperties();
                    //loanDataProperties.ChargeName = "Current Month Payment Interest";
                    //loanDataProperties.ChargeAmount = Convert.ToDecimal(loanDetails[2]);
                    //loanDetailsList.Add(loanDataProperties);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[2]);

                    //WaiverBifuricationProperties loanDataProperties1 = new WaiverBifuricationProperties();
                    //loanDataProperties1.ChargeName = "Principal";
                    //loanDataProperties1.ChargeAmount = Convert.ToDecimal(loanDetails[1]);
                    //loanDetailsList.Add(loanDataProperties1);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[1]);

                    ////WaiverBifuricationProperties loanDataProperties1 = new WaiverBifuricationProperties();
                    ////loanDataProperties1.ChargeName = "Overdue";
                    ////loanDataProperties1.ChargeAmount = Convert.ToDecimal(loanDetails[3]);
                    ////loanDetailsList.Add(loanDataProperties1);
                    ////TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[3]);

                    //WaiverBifuricationProperties loanDataProperties2 = new WaiverBifuricationProperties();
                    //loanDataProperties2.ChargeName = "LateFee Interest";
                    //loanDataProperties2.ChargeAmount = Convert.ToDecimal(loanDetails[8]);
                    //loanDetailsList.Add(loanDataProperties2);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[8]);

                    //WaiverBifuricationProperties loanDataProperties3 = new WaiverBifuricationProperties();
                    //loanDataProperties3.ChargeName = "Fore Closure Penalty(Inclusive of Tax)";
                    //loanDataProperties3.ChargeAmount = Convert.ToDecimal(loanDetails[7]);
                    //loanDetailsList.Add(loanDataProperties3);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[7]);

                    //WaiverBifuricationProperties loanDataProperties4 = new WaiverBifuricationProperties();
                    //loanDataProperties4.ChargeName = "Total";
                    //loanDataProperties4.ChargeAmount = TotalChargeAmount;
                    //loanDetailsList.Add(loanDataProperties4);

                    #region
                    // loanDataProperties.TOTAL_PAYABLE = Convert.ToDecimal(loanDetails[0]);
                    //  loanDataProperties.TOTAL_PRINCIPLE = Convert.ToDecimal(loanDetails[1]);
                    //loanDataProperties.TOTAL_INTEREST = Convert.ToDecimal(loanDetails[2]);
                    //loanDataProperties.TOTAL_OVERDUE = Convert.ToDecimal(loanDetails[3]);
                    // loanDataProperties.TOTAL_OTHER_CHARGES = Convert.ToDecimal(loanDetails[4]);
                    //loanDataProperties.TOTAL_OUTSTANDING = Convert.ToDecimal(loanDetails[5]);
                    //loanDataProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    //loanDataProperties.Forclosureamount = Convert.ToDecimal(loanDetails[7]);
                    //loanDataProperties.LateFee = Convert.ToDecimal(loanDetails[8]);
                    //loanDataProperties.Total = Convert.ToDecimal(loanDetails[9]);
                    //loanDataProperties.waiver_amount = objDbConnectionHandler.GetRecord<decimal>("select nvl(a.wiver_amt,0) from loan_waiver_dtl a where a.loan_id =" + _loanGetDataRequest.LOAN_ID + " and a.firm_id =" + _loanGetDataRequest.FIRM_ID, DbConnectionHandler.SQLMode.Query, null);
                    //loanDetailsList.Add(loanDataProperties);
                    #endregion

                    loanDetailsResponse.loanDataList = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }

                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanSettleWaiverBifurication", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }
        public getLoanSettleWaiverBifuricationResponse getLoanSettleWaiverBifurication1(LoanGetDataRequest1 _loanGetDataRequest)
        {
            getLoanSettleWaiverBifuricationResponse loanDetailsResponse = new getLoanSettleWaiverBifuricationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select  * " +
                                              " from table(closure_waiver_bifurication1(" + _loanGetDataRequest.FIRM_ID + "," + _loanGetDataRequest.Product_ID + ",'" + _loanGetDataRequest.LOAN_ID + "',to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy'),'" + _loanGetDataRequest.fore_percent + "'))";

                //string query = string.Empty;
                //query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, sum(t.charge_amount)  ChargeAmount" +
                //        " from loan_charge_detail t "+
                //        " where t.loan_id = "+_loanGetDataRequest.LOAN_ID+
                //        " and nvl(t.amount_rcvd,0) = 0 "+
                //        " group by t.charge_id,t.charge_name";
                List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                decimal TotalChargeAmount = 0;
                for (int i = 0; i < loanDetailsList.Count(); i++)
                {
                    decimal chargeamount = Convert.ToDecimal(loanDetailsList[i].ChargeAmount);
                    TotalChargeAmount = TotalChargeAmount + chargeamount;
                }
                WaiverBifuricationProperties loanDataProperties4 = new WaiverBifuricationProperties();
                loanDataProperties4.ChargeName = "Total";
                loanDataProperties4.ChargeAmount = TotalChargeAmount;
                loanDetailsList.Add(loanDataProperties4);
                //string loanData = objDbConnectionHandler.GetRecord<string>("select fn_LoanDataDtls(" + _loanGetDataRequest.LOAN_ID + "," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (loanDetailsList != null)
                {
                    //string[] loanDetails = loanData.Split('|');
                    ////List<WaiverBifuricationProperties> loanDetailsList = new List<WaiverBifuricationProperties>();
                    //WaiverBifuricationProperties loanDataProperties = new WaiverBifuricationProperties();
                    //loanDataProperties.ChargeName = "Current Month Payment Interest";
                    //loanDataProperties.ChargeAmount = Convert.ToDecimal(loanDetails[2]);
                    //loanDetailsList.Add(loanDataProperties);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[2]);

                    //WaiverBifuricationProperties loanDataProperties1 = new WaiverBifuricationProperties();
                    //loanDataProperties1.ChargeName = "Principal";
                    //loanDataProperties1.ChargeAmount = Convert.ToDecimal(loanDetails[1]);
                    //loanDetailsList.Add(loanDataProperties1);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[1]);

                    ////WaiverBifuricationProperties loanDataProperties1 = new WaiverBifuricationProperties();
                    ////loanDataProperties1.ChargeName = "Overdue";
                    ////loanDataProperties1.ChargeAmount = Convert.ToDecimal(loanDetails[3]);
                    ////loanDetailsList.Add(loanDataProperties1);
                    ////TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[3]);

                    //WaiverBifuricationProperties loanDataProperties2 = new WaiverBifuricationProperties();
                    //loanDataProperties2.ChargeName = "LateFee Interest";
                    //loanDataProperties2.ChargeAmount = Convert.ToDecimal(loanDetails[8]);
                    //loanDetailsList.Add(loanDataProperties2);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[8]);

                    //WaiverBifuricationProperties loanDataProperties3 = new WaiverBifuricationProperties();
                    //loanDataProperties3.ChargeName = "Fore Closure Penalty(Inclusive of Tax)";
                    //loanDataProperties3.ChargeAmount = Convert.ToDecimal(loanDetails[7]);
                    //loanDetailsList.Add(loanDataProperties3);
                    //TotalChargeAmount = TotalChargeAmount + Convert.ToDecimal(loanDetails[7]);

                    //WaiverBifuricationProperties loanDataProperties4 = new WaiverBifuricationProperties();
                    //loanDataProperties4.ChargeName = "Total";
                    //loanDataProperties4.ChargeAmount = TotalChargeAmount;
                    //loanDetailsList.Add(loanDataProperties4);

                    #region
                    // loanDataProperties.TOTAL_PAYABLE = Convert.ToDecimal(loanDetails[0]);
                    //  loanDataProperties.TOTAL_PRINCIPLE = Convert.ToDecimal(loanDetails[1]);
                    //loanDataProperties.TOTAL_INTEREST = Convert.ToDecimal(loanDetails[2]);
                    //loanDataProperties.TOTAL_OVERDUE = Convert.ToDecimal(loanDetails[3]);
                    // loanDataProperties.TOTAL_OTHER_CHARGES = Convert.ToDecimal(loanDetails[4]);
                    //loanDataProperties.TOTAL_OUTSTANDING = Convert.ToDecimal(loanDetails[5]);
                    //loanDataProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    //loanDataProperties.Forclosureamount = Convert.ToDecimal(loanDetails[7]);
                    //loanDataProperties.LateFee = Convert.ToDecimal(loanDetails[8]);
                    //loanDataProperties.Total = Convert.ToDecimal(loanDetails[9]);
                    //loanDataProperties.waiver_amount = objDbConnectionHandler.GetRecord<decimal>("select nvl(a.wiver_amt,0) from loan_waiver_dtl a where a.loan_id =" + _loanGetDataRequest.LOAN_ID + " and a.firm_id =" + _loanGetDataRequest.FIRM_ID, DbConnectionHandler.SQLMode.Query, null);
                    //loanDetailsList.Add(loanDataProperties);
                    #endregion

                    loanDetailsResponse.loanDataList = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }

                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }
        public getLoanSettleAdditionalChargeResponse getLoanSettleAdditionalChargeDetails(SettlmentChargeRequest _loanGetDataRequest)
        {
            getLoanSettleAdditionalChargeResponse loanDetailsResponse = new getLoanSettleAdditionalChargeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select  ChargeId, " +
                               " ChargeName, " +
                               " ChargeRate, " +
                               " to_char(ComputedOn,'dd/MM/yyyy')  ComputedOn, " +
                               " Amount, " +
                               " TotalChargedAmount, " +
                               " TaxAmount, " +
                               " TaxableAmount, " +
                               " LoanState, " +
                               " CustState, " +
                               " gstrate, " +
                               " gststatus, " +
                               " cessrate, " +
                               " cessstatus " +
                               " from table(settlment_additional_charges(" + _loanGetDataRequest.FIRM_ID + "," + _loanGetDataRequest.BranchID + "," + _loanGetDataRequest.Product_ID + ",'" + _loanGetDataRequest.InputData + "'))";
                List<loansettleadditionalchargeProperties> reScheduleList = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                if (reScheduleList != null)
                {

                    loanDetailsResponse.AdditionalChargeList = reScheduleList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanSettleAdditionalChargeDetails", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDetailsResponse;
        }


        #region "Image writing MongoDB"
        /// <summary>
        /// Add or Modify Application Documents
        /// </summary>
        /// <param name="transactionType">1- Add 2--Update</param>
        /// <param name="applicationDocumentProperties"> Application Document Object</param>
        private int UpdateDocuments(int transactionType, LoanClosureDocumentProperties loanClosureDocument)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    mongoDbConnectionHandler.Insert("LoanClosure_Documents", loanClosureDocument);
                }
                //else
                //{
                //    mongoDbConnectionHandler.Update("DueDateChange_Documents", applicationDocumentProperties, "DocumentNo", applicationDocumentProperties.DocumentNo);
                //}
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;
        }
        #endregion

        void sendSMS(string mobileNo, string message, string loanid)
        {
            ApiBaseBLL baseclassobj = new ApiBaseBLL();

            SendSmsRequest request = new SendSmsRequest();
            request.clientID = 3;
            request.messageType = 1;
            //request.code = "039747";
            request.receipientNo = mobileNo;
            request.message = message;
            //SendSmsResponse sMSApiResponse = baseclassobj.InvokePostHttpClient<SendSmsResponse, SendSmsRequest>(request,"https://macserv.mactech.net.in/SMSAPI/api/v1/sendMessage");

            //baseclassobj.SendSMS(request);
            SMS sd = new SMS();
            try
            {
                string response = sd.SendSMS(1, mobileNo, message, 1, "039747");
                if (response == "Success")
                {
                    string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,'" + response + "')";
                    int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                }
                else
                {
                    string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,Failed,'" + response + "')";
                    int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                }
            }
            catch (Exception ex)
            {
                string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,Exception,'" + ex.Message + "')";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }



        }
        public CollectionResponse SettlementSavePost1(SettlementSaveRequest1 settlementRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string productid = string.Empty;
                productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + settlementRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

                int alert_flag_ind = 0;
                List<string> CMD = new List<string>();
                string statusquery = "select count(*) from loan_master t where t.loan_id='" + settlementRequest.loan_id + "' and t.loan_status=0";
                int count_status = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Loan is Closed";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                string statusquery1 = "select fn_validate_request('" + settlementRequest.loan_id + "','LOAN_A/C_CLOSURE') from dual ";
                string message = objDbConnectionHandler.GetRecord<string>(statusquery1, DbConnectionHandler.SQLMode.Query, null);
                if (message != "sucess")
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = message;
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                string query = "select count (*) from LOAN_COLLECTIONDTL t where UPPER(t.approve_ind)='Y' and t.loan_id='" + settlementRequest.loan_id + "'";
                int count = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Loan is Already settled";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                else
                {
                    query = "select count (*) from LOAN_COLLECTIONDTL t where upper(nvl(t.approve_ind,'N'))!='Y' and t.loan_id='" + settlementRequest.loan_id + "'";
                    int count1 = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (count1 > 0)
                    {
                        query = "select decode(t.approve_ind,'N',1,0) app from LOAN_COLLECTIONDTL t where  t.loan_id='" + settlementRequest.loan_id + "'";
                        int app = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (app != 1)
                        {
                            collectionResponse.outputMessage = "Alert";
                            collectionResponse.status.code = APIStatus.alert;
                            collectionResponse.status.message = "Already entered settlement,can you approve the same";
                            collectionResponse.status.flag = ProcessStatus.success;
                            return collectionResponse;
                        }
                        else
                        {
                            if (settlementRequest.final_amount >= 0)
                            {

                                if (settlementRequest.reason_id == "1")
                                {
                                    decimal sales_price = 0;
                                    string qu = "select nvl(sum(t.collection_amount),0) from loan_collection_master t  where t.loan_id ='" + settlementRequest.loan_id + "' and upper(t.installment_purpose)=upper('Asset Sale') and collection_status =1";
                                    decimal assetsaleamt = objDbConnectionHandler.ExecuteScalar<decimal>(qu, DbConnectionHandler.SQLMode.Query, null);
                                    if (settlementRequest.reason_field_name_value != "")
                                    {
                                        sales_price = Convert.ToDecimal(settlementRequest.reason_field_name_value);
                                    }
                                    if (assetsaleamt <= 0)
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Repo Sale ,So Asset Sales Price Cannot be zero, Please enter the Asset Sales Price . ";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                    if (sales_price <= 0)
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Repo Sale ,So Sales Price Cannot be zero ";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                    if (sales_price != assetsaleamt)
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Repo Sale ,So Sales Price and Asset Sale  Amount should be match.Asset Sale  Amount is " + assetsaleamt;
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }
                                if (settlementRequest.firm_id != "4")
                                {
                                    if (settlementRequest.settlement_amount == settlementRequest.waiveramount)//commented for asset
                                    {
                                        if (settlementRequest.final_amount == 0)
                                        {
                                            if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                            {
                                                collectionResponse.outputMessage = "Alert";
                                                collectionResponse.status.code = APIStatus.alert;
                                                collectionResponse.status.message = "This is waiver case,So Settlement Flag should be Yes and Legally Flag should be No";
                                                collectionResponse.status.flag = ProcessStatus.success;
                                                return collectionResponse;
                                            }
                                        }
                                        if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                        {
                                            collectionResponse.outputMessage = "Alert";
                                            collectionResponse.status.code = APIStatus.alert;
                                            collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                                            collectionResponse.status.flag = ProcessStatus.success;
                                            return collectionResponse;
                                        }
                                    }
                                }
                                //int shortfalllegalflag = 0;
                                //for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                //{
                                //    if (settlementRequest.loanDataList[i].ClosureChargeAmount != "0" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0.00")
                                //    {
                                //        shortfalllegalflag = shortfalllegalflag + 1;
                                //    }
                                //}
                                //if (shortfalllegalflag == 1)
                                //{

                                //    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                //    {
                                //        collectionResponse.outputMessage = "Alert";
                                //        collectionResponse.status.code = APIStatus.alert;
                                //        collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                                //        collectionResponse.status.flag = ProcessStatus.success;
                                //        return collectionResponse;
                                //    }
                                //}
                                if (settlementRequest.firm_id != "4")
                                {
                                    if (settlementRequest.waiveramount > 0)//commented for asset
                                    {
                                        if (settlementRequest.settlement_amount != settlementRequest.waiveramount)
                                        {

                                            if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                            {
                                                collectionResponse.outputMessage = "Alert";
                                                collectionResponse.status.code = APIStatus.alert;
                                                collectionResponse.status.message = "This have waiver Amount ,So Settlement Flag should be No and Legally Flag should be Yes";
                                                collectionResponse.status.flag = ProcessStatus.success;
                                                return collectionResponse;
                                            }
                                        }
                                    }
                                }
                                if (settlementRequest.firm_id != "4")
                                {
                                    if (settlementRequest.waiveramount == 0)//commented for asset
                                    {
                                        if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                        {
                                            collectionResponse.outputMessage = "Alert";
                                            collectionResponse.status.code = APIStatus.alert;
                                            collectionResponse.status.message = "This is shortfall case ,So Settlement Flag should be No and Legally Flag should be Yes";
                                            collectionResponse.status.flag = ProcessStatus.success;
                                            return collectionResponse;
                                        }
                                    }
                                }

                            }

                            if (settlementRequest.final_amount < 0)
                            {
                                if (settlementRequest.waiveramount > 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "In Refund case waive off  cannot be permit ";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                int shotfallcount = 0;
                                if (settlementRequest.loanDataList != null)
                                    for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                    {
                                        if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                        {
                                            shotfallcount = shotfallcount + 1;
                                        }
                                        if (settlementRequest.loanDataList[i].ChargeName == "Debtors Balance" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                        {
                                            shotfallcount = shotfallcount + 1;
                                        }
                                    }
                                if (shotfallcount > 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "In Refund case cannot waived the amount against Principal amount and Debtors Balance";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                if (settlementRequest.firm_id != "4")
                                {
                                    if (settlementRequest.Legally == "Yes")//commented for asset
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is Refund case ,So Legal flag should be No";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }
                            }
                            int shotfallcount1 = 0;
                            int shotfallcount1ind = 0;
                            if (settlementRequest.loanDataList != null)
                                for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                {
                                    if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount1 = shotfallcount1 + 1;
                                        shotfallcount1ind = shotfallcount1ind + 1;
                                    }
                                    if (settlementRequest.loanDataList[i].ChargeName == "Fore Closure Penalty(Inclusive of Tax)" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount1 = shotfallcount1 + 1;
                                    }
                                }
                            if (shotfallcount1ind == 1)
                            {
                                if (shotfallcount1 == 1)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "Not allowing principal amount waive off only, please waive off in Fore Closure Penalty also";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }

                            //if (settlementRequest.final_amount < 0)
                            //{
                            //    int shotfallcountref = 0;
                            //    if (settlementRequest.loanDataList != null)
                            //        for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            //        {
                            //            if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                            //            {
                            //                shotfallcountref = shotfallcountref + 1;
                            //            }

                            //        }
                            //    if (shotfallcountref > 0)
                            //    {
                            //        collectionResponse.outputMessage = "Alert";
                            //        collectionResponse.status.code = APIStatus.alert;
                            //        collectionResponse.status.message = "It is  Refund case ,when waived the principal amount it goes to loss on sale, Are you sure you want to Confirm?";
                            //        collectionResponse.status.flag = ProcessStatus.success;
                            //        return collectionResponse;
                            //    }
                            //}
                            int closure_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_COLLECTIONDTL_HIS select * from LOAN_COLLECTIONDTL where loan_id ='" + settlementRequest.loan_id + "'");
                            CMD.Add("DELETE from LOAN_COLLECTIONDTL where loan_id ='" + settlementRequest.loan_id + "'");
                            CMD.Add("insert into LOAN_COLLECTIONDTL(loan_id   " +
                                                                         " ,product_id " +
                                                                         " ,firm_id " +
                                                                         " ,branch_id " +
                                                                         " ,loan_date " +
                                                                         " ,value_date " +
                                                                         " ,customer_id " +
                                                                         " ,customer_name " +
                                                                         " ,loan_amount " +
                                                                         " ,installment_paid " +
                                                                         " ,total_installment " +
                                                                         " ,unpaid_installment " +
                                                                         " ,principal_outstanding " +
                                                                         " ,interest_on_above " +
                                                                         " ,balance_on_account " +
                                                                         " ,overdue_interest " +
                                                                         " ,other_charges " +
                                                                         " ,settlement_amount " +
                                                                         " ,FINAL_SETTLEMENT_VALUE " +
                                                                         " ,waiver_amount " +
                                                                         " ,Remarks " +
                                                                         " ,reason_id " +
                                                                         " ,enter_date " +
                                                                         " ,enter_by    " +
                                                                         " ,LEGALLY_IND " +
                                                                         " ,SETTLEMENT_IND " +
                                                                         " ,ADDITIONAL_CHARGE " +
                                                                         " ,CHARGE_TAX_AMOUNT " +
                                                                         " ,CHARGE_TAXABLE_AMOUNT " +
                                                                         " ," + settlementRequest.reason_value_field_name +
                                                                         " ,CLOSURE_ID,FORE_CLOSURE_PERCENT )  " +
                                                               " values (  '" + settlementRequest.loan_id + "'" +
                                                                           ",'" + productid + "'" +
                                                                           ",'" + settlementRequest.firm_id + "'" +
                                                                           ",'" + settlementRequest.branch_id + "'" +
                                                                           ",to_date('" + settlementRequest.loan_date + "','dd/MM/yyyy')" +
                                                                           ",to_date('" + settlementRequest.value_date + "','dd/MM/yyyy')" +
                                                                           ",'" + settlementRequest.cust_id + "'" +
                                                                           ",'" + settlementRequest.cust_name + "'" +
                                                                           ",'" + settlementRequest.loan_amount + "'" +
                                                                           ",'" + settlementRequest.installment_paid + "'" +
                                                                           ",'" + settlementRequest.total_installment + "'" +
                                                                           ",'" + settlementRequest.unpaid_installment + "'" +
                                                                           ",'" + settlementRequest.principal_outstanding + "'" +
                                                                           ",'" + settlementRequest.interest_on_above + "'" +
                                                                           ",'" + settlementRequest.balance_on_account + "'" +
                                                                           ",'" + settlementRequest.overdue_interest + "'" +
                                                                           ",'" + settlementRequest.other_charges + "'" +
                                                                           ",'" + settlementRequest.settlement_amount + "'" +
                                                                           ",'" + settlementRequest.final_amount + "'" +
                                                                           ",'" + settlementRequest.waiveramount + "'" +
                                                                           ",'" + settlementRequest.remarks + "'" +
                                                                           ",'" + settlementRequest.reason_id + "'" +
                                                                           " ,sysdate " +
                                                                           " ,'" + settlementRequest.enter_by + "'" +
                                                                           " ,'" + settlementRequest.Legally + "'" +
                                                                           " ,'" + settlementRequest.SettlementFlag + "'" +
                                                                           " ,'" + settlementRequest.AdditionalCharge + "'" +
                                                                           " ,'" + settlementRequest.TaxAmount + "'" +
                                                                           " ,'" + settlementRequest.TaxableAmount + "'" +
                                                                           " ,'" + settlementRequest.reason_field_name_value + "'" +
                                                                           " ," + closure_id + "," + settlementRequest.fore_percent + ")");
                            //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("update key_master set value=value+1 where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3");
                            DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                            DynamicParameters dynamicParameters = new DynamicParameters();
                            int result = 0;
                            if (settlementRequest.attachement != null)
                            {
                                if (settlementRequest.flag == 1)
                                {
                                    dynamicParameters.Add("image", Convert.FromBase64String(settlementRequest.attachement), DbType.Binary, ParameterDirection.Input);
                                    CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + settlementRequest.attachement_Ext + "',ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                    dynamicParameterList[0] = dynamicParameters;
                                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                                }
                                else if (settlementRequest.flag == 0)
                                {
                                    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                                    GeneralDataManager generalDataManager = new GeneralDataManager();
                                    List<LoanClosureDocumentProperties> documentList = new List<LoanClosureDocumentProperties>();
                                    string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + settlementRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                                    //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                                    int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);

                                    int documentNo = int.Parse(settlementRequest.Product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id)));
                                    CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                    string doc = generalDataManager.UpdateKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id));
                                    CMD.Add(doc);

                                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                                    loanClosureDocument.ApplicationId = Convert.ToInt32(application_id);
                                    loanClosureDocument.DocumentNo = documentNo;
                                    loanClosureDocument.Extension = settlementRequest.attachement_Ext;
                                    try
                                    {
                                        loanClosureDocument.Data = Convert.FromBase64String(settlementRequest.attachement);
                                    }
                                    catch (Exception ex)
                                    {
                                        collectionResponse.status.code = APIStatus.invalidParameterValue;
                                        collectionResponse.status.message = "Please provide a valid document format[should be base64] ";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                    documentList.Add(loanClosureDocument);

                                    for (int k1 = 0; k1 < documentList.Count; k1++)
                                    {
                                        LoanClosureDocumentProperties loanClosureDocumentMongo = documentList[k1];
                                        if (Docflag == 0)
                                        {
                                            UpdateDocuments(1, loanClosureDocumentMongo);
                                        }

                                    }

                                }

                            }


                            else
                            {
                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            }
                            #region waiverbifurication
                            CMD.Clear();
                            // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_COLL_WAIVERBIFURICAT_HIS select * from LOAN_COLL_WAIVERBIFURICATION where loan_id ='" + settlementRequest.loan_id + "' ");
                            CMD.Add("DELETE from LOAN_COLL_WAIVERBIFURICATION where loan_id ='" + settlementRequest.loan_id + "'");

                            for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            {
                                CMD.Add("insert into LOAN_COLL_WAIVERBIFURICATION(loan_id " +
                                                                                  " ,product_id                " +
                                                                                  " ,firm_id                   " +
                                                                                  " ,branch_id                 " +
                                                                                  " ,closure_id                " +
                                                                                  " ,charge_id                 " +
                                                                                  " ,charge_name               " +
                                                                                  " ,Charge_amount             " +
                                                                                  " ,closure_waived_amount     " +
                                                                                  " ,enter_date                 " +
                                                                                  " ,enter_by                  )" +
                                                                         "values('" + settlementRequest.loan_id + "','" +
                                                                                   productid + "','" +
                                                                                   settlementRequest.firm_id + "','" +
                                                                                   settlementRequest.branch_id + "','" +
                                                                                   closure_id + "','" +
                                                                                   settlementRequest.loanDataList[i].ChargeId + "','" +
                                                                                   settlementRequest.loanDataList[i].ChargeName + "','" +
                                                                                   settlementRequest.loanDataList[i].ChargeAmount + "','" +
                                                                                   settlementRequest.loanDataList[i].ClosureChargeAmount + "'," +
                                                                                   "sysdate '" +
                                                                                   settlementRequest.enter_by + "')");
                            }

                            int result0 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            #endregion
                            #region additionalcharge
                            CMD.Clear();
                            // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL_HIS select * from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "' ");
                            CMD.Add("DELETE from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "'");

                            for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            {
                                CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL(loan_id " +
                                                                                  " ,product_id                " +
                                                                                  " ,firm_id                   " +
                                                                                  " ,branch_id                 " +
                                                                                  " ,closure_id                " +
                                                                                  " ,charge_id                 " +
                                                                                  " ,charge_name               " +
                                                                                  " ,charge_rate               " +
                                                                                  " ,computed_on                " +
                                                                                  " ,amount                     " +
                                                                                  " ,total_charge_amount        " +
                                                                                  " ,tax_amount                 " +
                                                                                  " ,taxable_amount             " +
                                                                                  " ,enter_date                 " +
                                                                                  " ,enter_by                  )" +
                                                                         "values('" + settlementRequest.loan_id + "','" +
                                                                                   productid + "','" +
                                                                                   settlementRequest.firm_id + "','" +
                                                                                   settlementRequest.branch_id + "','" +
                                                                                   closure_id + "','" +
                                                                                   settlementRequest.loanChargeList[i].ChargeId + "','" +
                                                                                   settlementRequest.loanChargeList[i].ChargeName + "','" +
                                                                                   settlementRequest.loanChargeList[i].ChargeRate + "','" +
                                                                                   settlementRequest.loanChargeList[i].ComputedOn + "'," +
                                                                                   settlementRequest.loanChargeList[i].Amount + "'," +
                                                                                   settlementRequest.loanChargeList[i].TotalChargedAmount + "'," +
                                                                                   settlementRequest.loanChargeList[i].TaxAmount + "'," +
                                                                                   settlementRequest.loanChargeList[i].TaxableAmount + "'," +
                                                                                   "sysdate '" +
                                                                                   settlementRequest.enter_by + "')");
                            }

                            int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            #endregion
                            if (result > 0)
                            {
                                collectionResponse.outputMessage = "Success";
                                collectionResponse.status.code = APIStatus.success;
                                collectionResponse.status.message = "Successfully Requested for settlement";
                                collectionResponse.status.flag = ProcessStatus.success;
                            }
                            else
                            {

                                collectionResponse.status.code = APIStatus.failed;
                                collectionResponse.status.message = "Failed";
                                collectionResponse.status.flag = ProcessStatus.failed;
                            }
                        }
                    }
                    else
                    {
                        if (settlementRequest.firm_id != "4")
                        {
                            if (settlementRequest.settlement_amount == settlementRequest.waiveramount)//commented for asset
                            {
                                if (settlementRequest.final_amount == 0)
                                {
                                    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is waiver case,So Settlement Flag should be Yes and Legally Flag should be No";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }

                                if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }

                            }
                        }
                        if (settlementRequest.final_amount >= 0) //loss on sale case
                        {
                            if (settlementRequest.reason_id == "1")
                            {
                                decimal sales_price = 0;

                                string qu = "select nvl(sum(t.collection_amount),0) from loan_collection_master t  where t.loan_id ='" + settlementRequest.loan_id + "' and upper(t.installment_purpose)=upper('Asset Sale') and collection_status =1 ";
                                decimal assetsaleamt = objDbConnectionHandler.ExecuteScalar<decimal>(qu, DbConnectionHandler.SQLMode.Query, null);
                                if (settlementRequest.reason_field_name_value != "")
                                {
                                    sales_price = Convert.ToDecimal(settlementRequest.reason_field_name_value);
                                }
                                if (assetsaleamt <= 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Repo Sale ,So Asset Sales Price Cannot be zero Please enter the Asset Sale Price";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                if (sales_price <= 0)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Repo Sale ,So Sales Price Cannot be zero ";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                if (sales_price != assetsaleamt)
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Repo Sale ,So Sales Price and Asset Sale  Amount should be match.Asset Sale  Amount is" + assetsaleamt;
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }
                            //int shortfalllegalflag = 0;
                            //for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            //{
                            //    if (settlementRequest.loanDataList[i].ClosureChargeAmount != "0" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0.00")
                            //    {
                            //        shortfalllegalflag = shortfalllegalflag + 1;
                            //    }
                            //}
                            //if (settlementRequest.waiveramount != 0)
                            //{

                            //    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                            //    {
                            //        collectionResponse.outputMessage = "Alert";
                            //        collectionResponse.status.code = APIStatus.alert;
                            //        collectionResponse.status.message = "This is shortfall case,So Settlement Flag should be Yes and Legally Flag should be No";
                            //        collectionResponse.status.flag = ProcessStatus.success;
                            //        return collectionResponse;
                            //    }
                            //}
                            if (settlementRequest.firm_id != "4")
                            {
                                if (settlementRequest.waiveramount > 0)//commented for asset
                                {
                                    if (settlementRequest.settlement_amount != settlementRequest.waiveramount)
                                    {

                                        if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                        {
                                            collectionResponse.outputMessage = "Alert";
                                            collectionResponse.status.code = APIStatus.alert;
                                            collectionResponse.status.message = "This have waiver Amount ,So Settlement Flag should be No and Legally Flag should be Yes";
                                            collectionResponse.status.flag = ProcessStatus.success;
                                            return collectionResponse;
                                        }
                                    }
                                }
                            }
                            if (settlementRequest.firm_id != "4")
                            {
                                if (settlementRequest.waiveramount == 0)//commented for asset
                                {
                                    if (settlementRequest.SettlementFlag != "No" && settlementRequest.Legally != "Yes")
                                    {
                                        collectionResponse.outputMessage = "Alert";
                                        collectionResponse.status.code = APIStatus.alert;
                                        collectionResponse.status.message = "This is shortfall case ,So Settlement Flag should be No and Legally Flag should be Yes";
                                        collectionResponse.status.flag = ProcessStatus.success;
                                        return collectionResponse;
                                    }
                                }
                            }
                            //if (settlementRequest.waiveramount > 0)
                            //{
                            //    if (settlementRequest.SettlementFlag != "Yes" && settlementRequest.Legally != "No")
                            //    {
                            //        collectionResponse.outputMessage = "Alert";
                            //        collectionResponse.status.code = APIStatus.alert;
                            //        collectionResponse.status.message = "This have waiver Amount ,So Settlement Flag should be Yes and Legally Flag should be No";
                            //        collectionResponse.status.flag = ProcessStatus.success;
                            //        return collectionResponse;
                            //    }
                            //}
                        }



                        if (settlementRequest.final_amount < 0) // refund case
                        {
                            if (settlementRequest.waiveramount > 0)
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "In Refund case waive off  cannot be permit ";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }
                            int shotfallcount = 0;
                            if (settlementRequest.loanDataList != null)
                                for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                                {
                                    if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount = shotfallcount + 1;
                                    }
                                    if (settlementRequest.loanDataList[i].ChargeName == "Debtors Balance" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                    {
                                        shotfallcount = shotfallcount + 1;
                                    }
                                }
                            if (shotfallcount > 0)
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "In Refund case cannot waived the amount against Principal amount and Debtors Balance";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }
                            if (settlementRequest.firm_id != "4")
                            {
                                if (settlementRequest.Legally == "Yes")//commented for asset
                                {
                                    collectionResponse.outputMessage = "Alert";
                                    collectionResponse.status.code = APIStatus.alert;
                                    collectionResponse.status.message = "This is Refund case ,So Legal flag should be No";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                            }
                        }
                        int shotfallcount1 = 0;
                        int shotfallcount1ind = 0;
                        if (settlementRequest.loanDataList != null)
                            for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                            {
                                if (settlementRequest.loanDataList[i].ChargeName == "Principal Amount" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                {
                                    shotfallcount1 = shotfallcount1 + 1;
                                    shotfallcount1ind = shotfallcount1ind + 1;
                                }
                                if (settlementRequest.loanDataList[i].ChargeName == "Fore Closure Penalty(Inclusive of Tax)" && settlementRequest.loanDataList[i].ClosureChargeAmount != "0")
                                {
                                    shotfallcount1 = shotfallcount1 + 1;
                                }
                            }
                        if (shotfallcount1ind == 1)
                        {
                            if (shotfallcount1 == 1)
                            {
                                collectionResponse.outputMessage = "Alert";
                                collectionResponse.status.code = APIStatus.alert;
                                collectionResponse.status.message = "Not allowing principal amount waive off only, please waive off in Fore Closure Penalty also";
                                collectionResponse.status.flag = ProcessStatus.success;
                                return collectionResponse;
                            }

                        }

                        int closure_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        CMD.Add("insert into LOAN_COLLECTIONDTL(loan_id   " +
                                                                        " ,product_id " +
                                                                        " ,firm_id " +
                                                                        " ,branch_id " +
                                                                        " ,loan_date " +
                                                                        " ,value_date " +
                                                                        " ,customer_id " +
                                                                        " ,customer_name " +
                                                                        " ,loan_amount " +
                                                                        " ,installment_paid " +
                                                                        " ,total_installment " +
                                                                        " ,unpaid_installment " +
                                                                        " ,principal_outstanding " +
                                                                        " ,interest_on_above " +
                                                                        " ,balance_on_account " +
                                                                        " ,overdue_interest " +
                                                                        " ,other_charges " +
                                                                        " ,settlement_amount " +
                                                                        " ,FINAL_SETTLEMENT_VALUE " +
                                                                        " ,waiver_amount " +
                                                                        " ,Remarks " +
                                                                        " ,reason_id " +
                                                                        " ,enter_date " +
                                                                        " ,enter_by " +
                                                                        " ,LEGALLY_IND " +
                                                                        " ,SETTLEMENT_IND " +
                                                                        " ,ADDITIONAL_CHARGE " +
                                                                        " ,CHARGE_TAX_AMOUNT " +
                                                                        " ,CHARGE_TAXABLE_AMOUNT " +
                                                                        " ," + settlementRequest.reason_value_field_name +
                                                                        " ,closure_id,FORE_CLOSURE_PERCENT)  " +
                                                              " values (  '" + settlementRequest.loan_id + "'" +
                                                                          ",'" + productid + "'" +
                                                                          ",'" + settlementRequest.firm_id + "'" +
                                                                          ",'" + settlementRequest.branch_id + "'" +
                                                                          ",to_date('" + settlementRequest.loan_date + "','dd/MM/yyyy')" +
                                                                          ",to_date('" + settlementRequest.value_date + "','dd/MM/yyyy')" +
                                                                          ",'" + settlementRequest.cust_id + "'" +
                                                                          ",'" + settlementRequest.cust_name + "'" +
                                                                          ",'" + settlementRequest.loan_amount + "'" +
                                                                          ",'" + settlementRequest.installment_paid + "'" +
                                                                          ",'" + settlementRequest.total_installment + "'" +
                                                                          ",'" + settlementRequest.unpaid_installment + "'" +
                                                                          ",'" + settlementRequest.principal_outstanding + "'" +
                                                                          ",'" + settlementRequest.interest_on_above + "'" +
                                                                          ",'" + settlementRequest.balance_on_account + "'" +
                                                                          ",'" + settlementRequest.overdue_interest + "'" +
                                                                          ",'" + settlementRequest.other_charges + "'" +
                                                                          ",'" + settlementRequest.settlement_amount + "'" +
                                                                          ",'" + settlementRequest.final_amount + "'" +
                                                                          ",'" + settlementRequest.waiveramount + "'" +
                                                                          ",'" + settlementRequest.remarks + "'" +
                                                                          ",'" + settlementRequest.reason_id + "'" +
                                                                          ",sysdate " +
                                                                          ",'" + settlementRequest.enter_by + "'" +
                                                                          " ,'" + settlementRequest.Legally + "'" +
                                                                          " ,'" + settlementRequest.SettlementFlag + "'" +
                                                                          " ,'" + settlementRequest.AdditionalCharge + "'" +
                                                                          " ,'" + settlementRequest.TaxAmount + "'" +
                                                                          " ,'" + settlementRequest.TaxableAmount + "'" +
                                                                          " ,'" + settlementRequest.reason_field_name_value + "'" +
                                                                           " ," + closure_id + "," + settlementRequest.fore_percent + ")");
                        //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        CMD.Add("update key_master set value=value+1 where key_id = 127 and firm_id = 1 and branch_id = 0 and module_id = 3");
                        DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                        DynamicParameters dynamicParameters = new DynamicParameters();
                        int result = 0;
                        if (settlementRequest.attachement != null)
                        {
                            if (settlementRequest.flag == 1)
                            {
                                dynamicParameters.Add("image", Convert.FromBase64String(settlementRequest.attachement), DbType.Binary, ParameterDirection.Input);
                                CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENT =:image  ,ATTACHEMENT_EXT='" + settlementRequest.attachement_Ext + "',ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                dynamicParameterList[0] = dynamicParameters;
                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                            }
                            else if (settlementRequest.flag == 0)
                            {

                                LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                                GeneralDataManager generalDataManager = new GeneralDataManager();
                                List<LoanClosureDocumentProperties> documentList = new List<LoanClosureDocumentProperties>();
                                string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + settlementRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                                //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);

                                int documentNo = int.Parse(settlementRequest.Product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id)));
                                CMD.Add("update LOAN_COLLECTIONDTL set ATTACHEMENTNAME='" + settlementRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + settlementRequest.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + settlementRequest.loan_id + "'");
                                string doc = generalDataManager.UpdateKeyValue(1, 0, 3, 147, Convert.ToInt32(settlementRequest.Product_id));
                                CMD.Add(doc);

                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                                loanClosureDocument.ApplicationId = Convert.ToInt32(application_id);
                                loanClosureDocument.DocumentNo = documentNo;
                                loanClosureDocument.Extension = settlementRequest.attachement_Ext;
                                try
                                {
                                    loanClosureDocument.Data = Convert.FromBase64String(settlementRequest.attachement);
                                }
                                catch (Exception ex)
                                {
                                    collectionResponse.status.code = APIStatus.invalidParameterValue;
                                    collectionResponse.status.message = "Please provide a valid document format[should be base64] ";
                                    collectionResponse.status.flag = ProcessStatus.success;
                                    return collectionResponse;
                                }
                                documentList.Add(loanClosureDocument);

                                for (int k1 = 0; k1 < documentList.Count; k1++)
                                {
                                    LoanClosureDocumentProperties loanClosureDocumentMongo = documentList[k1];
                                    if (Docflag == 0)
                                    {
                                        UpdateDocuments(1, loanClosureDocumentMongo);
                                    }

                                }

                            }


                        }
                        else
                        {
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        }

                        #region waiverbifurication
                        CMD.Clear();
                        // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                        for (int i = 0; i < settlementRequest.loanDataList.Count(); i++)
                        {
                            CMD.Add("insert into LOAN_COLL_WAIVERBIFURICATION(loan_id " +
                                                                              " ,product_id                " +
                                                                              " ,firm_id                   " +
                                                                              " ,branch_id                 " +
                                                                              " ,closure_id                " +
                                                                              " ,charge_id                 " +
                                                                              " ,charge_name               " +
                                                                              " ,Charge_amount             " +
                                                                              " ,closure_waived_amount     " +
                                                                              " ,enter_date                 " +
                                                                              " ,enter_by                  )" +
                                                                     "values('" + settlementRequest.loan_id + "','" +
                                                                               productid + "','" +
                                                                               settlementRequest.firm_id + "','" +
                                                                               settlementRequest.branch_id + "','" +
                                                                               closure_id + "','" +
                                                                               settlementRequest.loanDataList[i].ChargeId + "','" +
                                                                               settlementRequest.loanDataList[i].ChargeName + "','" +
                                                                               settlementRequest.loanDataList[i].ChargeAmount + "','" +
                                                                               settlementRequest.loanDataList[i].ClosureChargeAmount + "'," +
                                                                               "sysdate, '" +
                                                                               settlementRequest.enter_by + "')");
                        }

                        int result0 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        #endregion
                        #region additionalcharge
                        CMD.Clear();
                        // int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        //CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL_HIS select * from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "' ");
                        //CMD.Add("DELETE from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "'");

                        for (int i = 0; i < settlementRequest.loanChargeList.Count(); i++)
                        {
                            CMD.Add("insert into LOAN_COLL_CHARGE_DETAIL(loan_id " +
                                                                              " ,product_id                " +
                                                                              " ,firm_id                   " +
                                                                              " ,branch_id                 " +
                                                                              " ,closure_id                " +
                                                                              " ,charge_id                 " +
                                                                              " ,charge_name               " +
                                                                              " ,charge_rate               " +
                                                                              " ,computed_on                " +
                                                                              " ,amount                     " +
                                                                              " ,total_charge_amount        " +
                                                                              " ,tax_amount                 " +
                                                                              " ,taxable_amount             " +
                                                                              " ,enter_date                 " +
                                                                              " ,enter_by                  )" +
                                                                     "values('" + settlementRequest.loan_id + "','" +
                                                                               productid + "','" +
                                                                               settlementRequest.firm_id + "','" +
                                                                               settlementRequest.branch_id + "','" +
                                                                               closure_id + "','" +
                                                                               settlementRequest.loanChargeList[i].ChargeId + "','" +
                                                                               settlementRequest.loanChargeList[i].ChargeName + "','" +
                                                                               settlementRequest.loanChargeList[i].ChargeRate + "', to_date('" +
                                                                               settlementRequest.loanChargeList[i].ComputedOn + "','dd/MM/yyyy') ,'" +
                                                                               settlementRequest.loanChargeList[i].Amount + "','" +
                                                                               settlementRequest.loanChargeList[i].TotalChargedAmount + "','" +
                                                                               settlementRequest.loanChargeList[i].TaxAmount + "','" +
                                                                               settlementRequest.loanChargeList[i].TaxableAmount + "'," +
                                                                               "sysdate, '" +
                                                                               settlementRequest.enter_by + "')");
                        }

                        int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        #endregion
                        if (result > 0)
                        {
                            collectionResponse.outputMessage = "Success";
                            collectionResponse.status.code = APIStatus.success;
                            collectionResponse.status.message = "Successfully Requested for Settlement";
                            collectionResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {

                            collectionResponse.status.code = APIStatus.failed;
                            collectionResponse.status.message = "Failed";
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                List<string> CMD = new List<string>();
                CMD.Clear();
                CMD.Add("DELETE from LOAN_COLLECTIONDTL where loan_id ='" + settlementRequest.loan_id + "'");
                CMD.Add("DELETE from LOAN_COLL_CHARGE_DETAIL where loan_id ='" + settlementRequest.loan_id + "'");
                CMD.Add("DELETE from LOAN_COLL_WAIVERBIFURICATION where loan_id ='" + settlementRequest.loan_id + "'");
                int result1 = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/SettlementDtlApprovalPost", settlementRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public CollectionApprovalResponse SettlementDtlApprovalPost1(settlementApprovalRequest1 request)
        {
            CollectionApprovalResponse collectionResponse = new CollectionApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<string> CMD = new List<string>();
                int result = 0;
                string query = "select nvl(enter_by,'0') from LOAN_COLLECTIONDTL where loan_id='" + request.loan_id + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == request.User_id)
                {
                    collectionResponse.status.message = "Maker and Author should not be same";
                    collectionResponse.status.flag = ProcessStatus.failed;
                    return collectionResponse;
                }
                /// if(request.flag==1)
                // {
                //    CMD.Add("update LOAN_COLLECTIONDTL set APPROVE_IND ='Y' , APPROVED_BY ='" + request.User_id + "' ,  APPROVED_DATE =sysdate  where loan_id ='" + request.loan_id + "' and product_id = " + request.Product_id);
                //}
                //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                //if (result > 0)
                //{
                if (request.flag == 1)
                {
                    string strings;

                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("CustId", request.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                    param1.Add("LoanId", request.loan_id, DbType.String, ParameterDirection.Input, 25);
                    param1.Add("CollectionAmt", request.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("WaiverAmt", request.waiveramount, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("AdditionalCharge", request.AdditionalCharges, DbType.Decimal, ParameterDirection.Input);
                    param1.Add("PaymentDtls", request.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("fore_percent", request.FORE_CLOSURE_PERCENT, DbType.Int64, ParameterDirection.Input, 40);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_Loan_SettlementWaiverDtl_1", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {

                            #region refund
                            if (request.attachement != null)
                            {
                                List<string> cmd = new List<string>();
                                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                                DynamicParameters dynamicParameters = new DynamicParameters();
                                dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                                cmd.Add("insert into TBL_LOAN_SETLLEMENT_DTL (loan_id,attachement,collectionid) values('" + request.loan_id + "',  :image " + "," + custDetails[2] + ")");
                                dynamicParameterList[0] = dynamicParameters;
                                result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                            }
                            //if (settlementRequest.COLLECTION_AMT < 0)
                            //{
                            //    int acctno = objDbConnectionHandler.ExecuteNonQuery("select fn_accountname(9," + settlementRequest.PRODUCT_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                            //    int refund = objDbConnectionHandler.ExecuteNonQuery("insert into transaction_detail(firm_id,branch_id,module_id,transno,ref_id,account_no,type,amount,tra_dt,pay_mode,value_dt,descr,userid,trans_id,contra_no,narration) " +
                            //                                                        "values(1,1,1,0," + settlementRequest.LOAN_ID + "," + acctno + ",'D'," + settlementRequest.COLLECTION_AMT + ",sysdate,'TR',sysdate,null,null,null,null,null ", DbConnectionHandler.SQLMode.Query, null);
                            //}

                            #endregion

                            if (request.firm_id == "4")
                            {
                                string lon = request.loan_id;
                                string res = lon.Substring(lon.Length - 4);
                                string query1 = "select t.PRIMARY_PHONE from customer t where t.CUST_ID='" + request.CUST_ID + "'";
                                string mobileNo = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);

                                string smsContent = "Thank you for closing your loan A/C No." + res + " on " + DateTime.Now + " by paying Rs " + request.COLLECTION_AMT + " (last paid amount). Manappuram Asset Finance Ltd";

                                sendSMS(mobileNo, smsContent, lon);
                            }


                            collectionResponse.outputMessage = "Successfully Updated";
                            collectionResponse.status.code = APIStatus.success;
                            collectionResponse.status.message = custDetails[0];
                            collectionResponse.status.flag = ProcessStatus.success;
                        }
                        if (custDetails[1] == "0")
                        {
                            collectionResponse.outputMessage = custDetails[0];
                            collectionResponse.status.code = APIStatus.failed;
                            collectionResponse.status.message = strings;
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }


                    }
                    else
                    {
                        collectionResponse.outputMessage = "Failed";
                        collectionResponse.status.code = APIStatus.failed;
                        collectionResponse.status.message = strings;
                        collectionResponse.status.flag = ProcessStatus.failed;
                    }
                }

                if (request.flag == 2)
                {
                    string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                    CMD.Add("update LOAN_COLLECTIONDTL set APPROVE_IND ='N' , APPROVED_BY ='" + request.User_id + "' ,  APPROVED_DATE =sysdate  where loan_id ='" + request.loan_id + "' and product_id = " + productid);
                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        collectionResponse.outputMessage = "Successfully Rejected";
                        collectionResponse.status.code = APIStatus.success;
                        collectionResponse.status.message = "Loan closure rejected successfully";
                        collectionResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        collectionResponse.outputMessage = "Failed";
                        collectionResponse.status.code = APIStatus.failed;
                        collectionResponse.status.message = "Failed";
                        collectionResponse.status.flag = ProcessStatus.failed;
                    }

                }

            }

            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/SettlementDtlApprovalPost1", request.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public LoanDetailsResponse GetForclosureDtl1(LoanGetDataRequest1 _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select fn_forclosureDtls1('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",to_date('" + _loanGetDataRequest.valueDt + "','dd/MM/yyyy')," + _loanGetDataRequest.fore_percent + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                if (loanData != null)
                {
                    //return nvl(FuturePrincipleDue,0) || '|' || nvl(PrincipleDueEmi,0) || '|' ||  nvl(InterestDuePeriod,0) || '|' || nvl(ChargePaid,0) || '|' || nvl(ChargeDue,0) || '|' || nvl(ForcloserCharge,0) || '|' || nvl(UnrealizedReceipt,0) || '|' || nvl(latePaymentFeeCharge,0)|| '|' || NVL(latepaymentinterestcharge,0)|| '|' ||nvl(chequecharge,0)|| '|' || nvl(othercharge,0)|| '|' || nvl(pendinginstallment,0)|| '|' || nvl(refund,0)|| '|' || nvl(wavieramt,0)|| '|' || nvl(totalreceivable,0)|| '|' || nvl(perdayintrst,0);
                    string[] loanDetails = loanData.Split('|');
                    List<ForeclosurePropoerties> loanDetailsList = new List<ForeclosurePropoerties>();
                    ForeclosurePropoerties loanDataProperties = new ForeclosurePropoerties();
                    loanDataProperties.future_principle_due = Convert.ToDecimal(loanDetails[0]);
                    loanDataProperties.principle_due_on_emi = Convert.ToDecimal(loanDetails[1]);
                    loanDataProperties.intrest_due_gap_period = Convert.ToDecimal(loanDetails[2]);
                    loanDataProperties.charges_paid = Convert.ToDecimal(loanDetails[3]);
                    loanDataProperties.charge_due = Convert.ToDecimal(loanDetails[4]);
                    loanDataProperties.forcloser_charges = Convert.ToDecimal(loanDetails[5]);
                    loanDataProperties.unrealized_receipts = Convert.ToDecimal(loanDetails[6]);

                    loanDataProperties.latePaymentFeeCharge = Convert.ToDecimal(loanDetails[7]);
                    loanDataProperties.latepaymentinterestcharge = Convert.ToDecimal(loanDetails[8]);
                    loanDataProperties.chequecharge = Convert.ToDecimal(loanDetails[9]);
                    //loanDataProperties.othercharge = Convert.ToDecimal(loanDetails[10]);
                    loanDataProperties.othercharge = Convert.ToDecimal(loanDetails[20]);
                    loanDataProperties.pendinginstallment = Convert.ToDecimal(loanDetails[11]);
                    loanDataProperties.refund = Convert.ToDecimal(loanDetails[12]);
                    loanDataProperties.wavieramt = Convert.ToDecimal(loanDetails[13]);
                    loanDataProperties.totalreceivable = Convert.ToDecimal(loanDetails[14]);
                    loanDataProperties.perdayintrst = Convert.ToDecimal(loanDetails[15]);
                    loanDataProperties.IntrstTill = Convert.ToDecimal(loanDetails[16]);
                    loanDataProperties.TotalOutstanding = Convert.ToDecimal(loanDetails[17]);
                    loanDataProperties.Foreclosurechargepercentage = loanDetails[19].ToString();

                    loanDetailsList.Add(loanDataProperties);
                    loanDetailsResponse.foreclosures = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getForclosureDtls1", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);
            }
            return loanDetailsResponse;

        }

        public CollectionResponse AddInstCollectionClosedAccess(CollectionRequest _collectionRequest)
        {
            ReceivedCashPaymentResponse _ReceivedCashPaymentResponse = new ReceivedCashPaymentResponse();
            CollectionResponse collectionResponse = new CollectionResponse();

            objDbConnectionHandler = new DbConnectionHandler();
            // string paymntdtl = objPassword.DecryptPassword(_collectionRequest.PAYMENT_DTLS);
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_loan_CollectionDtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {

                        string query = "";
                        //query = "select m.loan_id,s.primary_phone,c.collection_amount, p.payment_modes,c.receipt_date,c.receipt_number from lms_tw.payment_mode p,lms_tw.loan_master m,lms_tw.loan_collection_master c,lms_tw.customer s where c.collection_status = 1 and to_date(c.receipt_date) = to_date(sysdate) and m.loan_id = c.loan_id and c.product_id = m.product_id and m.customer_id = s.cust_id and p.payment_mode_id = c.instrument_id and p.product_id = m.product_id  and m.product_id!='46' and c.trans_id= 15970685";

                        query = "select m.loan_id,s.primary_phone,c.collection_amount,to_char(c.receipt_date, 'DD/MM/YYYY') receipt_date,c.receipt_date,c.receipt_number from lms_tw.payment_mode p,lms_tw.loan_master m,lms_tw.loan_collection_master c,lms_tw.customer s where c.collection_status = 1  and to_date(c.receipt_date) = to_date(sysdate) and m.loan_id = c.loan_id and c.product_id = m.product_id and m.customer_id = s.cust_id and p.payment_mode_id = c.instrument_id and p.product_id = m.product_id  and m.product_id!='46' and c.trans_id=" + custDetails[2] + "";
                        List<ReceivedCashPaymentProperties> lst = objDbConnectionHandler.GetRecords<ReceivedCashPaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (lst.Count > 0)
                        {

                            string smsContent = "Dear Customer, We have received " + lst[0].payment_modes + " payment of Rs." + lst[0].collection_amount + " towards your Manappuram Finance Loan a/c no.XXXX" + lst[0].loan_id + " on " + Convert.ToDateTime(lst[0].receipt_date).ToString("DD/MM/YYYY") + " against receipt number " + lst[0].receipt_number + "-Manappuram Finance ltd. ";
                            // string smsContent = "Dear Customer, We have received Cheque payment of Rs." + lst[0].collection_amount + " towards your Manappuram Finance Loan a/c no.XXXX" + lst[0].loan_id + " on " + lst[0].receipt_date + " against receipt number " + lst[0].receipt_number + "-Manappuram Finance ltd ";                            //sendSMS("9446467652", smsContent, lst[0].loan_id);
                            //sendSMS(lst[0].primary_phone, smsContent, lst[0].loan_id);
                           // sendSMS("8310667388", smsContent, lst[0].loan_id);

                            _ReceivedCashPaymentResponse.message = "Mail and SMS sent";
                            _ReceivedCashPaymentResponse.status.code = APIStatus.success;
                            _ReceivedCashPaymentResponse.status.message = "Mail and SMS sent to authority";
                            _ReceivedCashPaymentResponse.status.flag = ProcessStatus.success;


                        }
                        else
                        {
                            _ReceivedCashPaymentResponse.status.code = APIStatus.no_Data_Found;
                            _ReceivedCashPaymentResponse.status.message = "No pending emi ";
                            _ReceivedCashPaymentResponse.status.flag = ProcessStatus.failed;

                        }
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
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
    }
}










//public ExceptionMailResponse EmailandSMS(ExceptionMailRequest request)
//{
//    // DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

//    ExceptionMailResponse Response = new ExceptionMailResponse();
//    MailManager1 mailManager = new MailManager1();
//    try
//    {
//        List<string> _CMD = new List<string>();
//        DataTable dt = new DataTable();
//        DataTable dts = new DataTable();
//        string body_n = "";
//        List<GetMailReportsProperties> queryitems = new List<GetMailReportsProperties>();
//        List<GetGroupProperties> groups = new List<GetGroupProperties>();
//        List<EmailListProperties> lists = new List<EmailListProperties>();
//        List<MobileListProperties> mobilelist = new List<MobileListProperties>();
//        List<EmailCCListProperties> CCList = new List<EmailCCListProperties>();

//        for (int m = 0; m < request.inputdata.Count; m++)
//        {
//            int i = 0;

//            request.groups = objDbConnectionHandler.GetRecords<GetGroupProperties>("select t.group_id groupid ,t.group_name groupname from lms_tw.TBL_NOTIFY_GROUP t where t.status = 1 and t.group_id = 9", DbConnectionHandler.SQLMode.Query, null);
//            for (int j = 0; j < request.groups.Count; j++)
//            {
//                request.querys = objDbConnectionHandler.GetRecords<GetMailQueryProperties>("select t.query_descr query,t.header header from lms_tw.TBL_NOTIFICATION_DATA t where t.status = 1 and t.group_id = " + request.groups[j].groupid + "", DbConnectionHandler.SQLMode.Query, null);

//                for (i = 0; i < request.querys.Count/*resultset.Length*/; i++)
//                {
//                    if (request.querys[i].query.Contains(":r1"))
//                    {
//                        string Loan_id = request.inputdata[m].Loan_id;
//                        int collectionid = request.inputdata[m].collection_id;
//                        request.querys[i].query = request.querys[i].query.Replace(":r1", Loan_id).Replace(":c1", collectionid.ToString());


//                    }
//                    dt = objDbConnectionHandler.ExecuteDataSet(request.querys[i].query).Tables[0];

//                    if (dt.Rows.Count > 0)
//                    {
//                        request.list2 = objDbConnectionHandler.GetRecords<DetailsProperties>(request.querys[i].query, DbConnectionHandler.SQLMode.Query, null);
//                        string qry = "select max(c.state_id)state_id from lms_tw.loan_master t,lms_tw.customer_address c where t.customer_id=c.cust_id and t.loan_id='" + request.inputdata[m].Loan_id + "' and t.product_id=" + request.inputdata[m].Product_id + "";

//                        int state_id = objDbConnectionHandler.GetRecord<int>(qry, DbConnectionHandler.SQLMode.Query, null);
//                        int branch_id = objDbConnectionHandler.GetRecord<int>("select t.branch_id from lms_tw.loan_master t where t.loan_id='" + request.inputdata[m].Loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

//                        int product_status = objDbConnectionHandler.GetRecord<int>("select count(*) product_status from lms_tw.loan_master t where t.loan_id='" + request.inputdata[m].Loan_id + "' and t.product_id in (43,11,42) ", DbConnectionHandler.SQLMode.Query, null);

//                        //dts.Merge(dt);
//                        string bodyn = ExporttoHtml(request.list2);
//                        body_n += bodyn;


//                        request.lists = objDbConnectionHandler.GetRecords<EmailListProperties>("select t.email_id email from lms_tw.NOTIFY_LIST_tbl t where t.group_id=" + request.groups[j].groupid + " and t.status = 1 and t.product_id=" + request.inputdata[m].Product_id + " and branch_id=" + branch_id + "", DbConnectionHandler.SQLMode.Query, null);

//                        if (request.lists.Count == 0 && product_status > 0)
//                        {
//                            CCList = objDbConnectionHandler.GetRecords<EmailCCListProperties>("select t.email_id email from lms_tw.tbl_notify_list  t where t.type=3 and  t.group_id=" + request.groups[j].groupid + " and t.status = 1 and t.product_id=" + request.inputdata[m].Product_id + " and state_id=" + state_id + "", DbConnectionHandler.SQLMode.Query, null);
//                            for (int k = 0; k < CCList.Count; k++)
//                            {
//                                string subject = request.groups[j].groupname;


//                                //string body = ConvertDataTableToHTML(dts);
//                                string body = body_n;


//                                string to = CCList[k].email;

//                                // mailManager.SendMail(subject, body, to);
//                                mailManager.SendCCEMails(request.inputdata[m].Loan_id, subject, body, to, state_id, request.inputdata[m].Product_id); //for some cases cc mails need to send as To




//                                // DataTable dt = new DataTable();
//                                //dt = objDbConnectionHandler.ExecuteDataSet(lists[i]).Tables[0]; 

//                                //string file;
//                                //file = ExportDataSetToExcel(dt);
//                                //GetReportsProperties queryitem = new GetReportsProperties() { resultset = file };
//                                //queryitems.Add(queryitem);
//                            }
//                        }
//                        else
//                        {


//                            for (int k = 0; k < request.lists.Count; k++)
//                            {
//                                string subject = request.groups[j].groupname;


//                                //string body = ConvertDataTableToHTML(dts);
//                                string body = body_n;


//                                string to = request.lists[k].email;

//                                // mailManager.SendMail(subject, body, to);
//                                mailManager.SendEMails(request.inputdata[m].Loan_id, subject, body, to, state_id, request.inputdata[m].Product_id);




//                                // DataTable dt = new DataTable();
//                                //dt = objDbConnectionHandler.ExecuteDataSet(lists[i]).Tables[0]; 

//                                //string file;
//                                //file = ExportDataSetToExcel(dt);
//                                //GetReportsProperties queryitem = new GetReportsProperties() { resultset = file };
//                                //queryitems.Add(queryitem);
//                            }
//                        }
//                        string lon = request.inputdata[m].Loan_id;

//                        mobilelist = objDbConnectionHandler.GetRecords<MobileListProperties>("select t.PRIMARY_PHONE from lms_tw.NOTIFY_LIST_tbl t where t.group_id = " + request.groups[j].groupid + " and t.status=1 and t.product_id=" + request.inputdata[m].Product_id + " and branch_id=" + branch_id + "", DbConnectionHandler.SQLMode.Query, null);

//                        if (mobilelist.Count > 0)
//                        {


//                            //string query = "select t.PRIMARY_PHONE from NOTIFY_LIST_tbl t where t.group_id = " + request.groups[j].groupid + " and t.status=1";//mobile number
//                            //string mobileNo = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
//                            string query = string.Empty;
//                            query = "select t.CUSTOMER_NAME from lms_tw.loan_master t where t.loan_id = '" + request.inputdata[m].Loan_id + "'";
//                            string cust_name = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
//                            //string smsContent = "Thank you for making payment of Rs" + request.Loan_id+ " To your loan A/C No. " + request.Loan_id + ". Manappuram Asset Finance Ltd";
//                            //Console.WriteLine();
//                            string smsContent = "Dear Team,Loan account No:" + request.inputdata[m].Loan_id + ",Customer Name:" + cust_name + " was Bounced.Please contact the customer and immediately collect the EMI.- Manappuram Finance Limited";
//                            //Console.WriteLine();
//                            // smsContent = "Loan ID ="+request.Loan_id+"";
//                            for (i = 0; i < mobilelist.Count; i++)
//                            {
//                                sendSMS(mobilelist[i].PRIMARY_PHONE, smsContent, lon);
//                                //sendSMS("9544972259", smsContent, lon);
//                            }
//                            body_n = "";
//                            Response.status.code = APIStatus.success;
//                            Response.status.message = "Mail and SMS sent to authority";
//                            Response.status.flag = ProcessStatus.success;
//                        }
//                        i = 6;
//                    }
//                }








//            }
//        }

//    }

//    catch (Exception ex)
//    {
//        Response.status.flag = ProcessStatus.failed;
//        Response.status.code = APIStatus.exception;
//        Response.status.message = "Failed";
//        Response.status.message = ex.Message;
//    }
//    return Response;

//    //public static string ExporttoHtml(List<DetailsProperties> dealerLetters)
//    //{
//    //    //string figures = NumberToWords.ConvertAmount(dealerLetters);
//    //    //string html = "<b><h4>" + "BOUNCED LOAN" + "</h4></b> ";
//    //    // html += " <tr> <th><div style='margin: 0 12 %; '>";
//    //    // html += "<tr><th><br><br> <tr><th><div style='text - align: left; margin - left: 11 %; '> Date : " + DateTime.Now + " </div>";
//    //    string html = "<tr><th><br><br><p align='right'> <tr><th> Date : " + DateTime.Now + " </p>";

//    //    //html += "<tr><th> <p> <tr><th> To,  <tr><th> <br> <br> <tr><th>  Dealer Name :   <b> " + dealerLetters[0].customer_name + " </b> <br> ";
//    //    //html += "<tr><th> Dealer Code :  <b> <td><th> " + dealerLetters[0].installment_amount + "  </b></th></td>  <br>";
//    //    //html += "<tr><th> Dealer Address: <b> <td><th> " + dealerLetters[0].loan_amount + " </b></th></td> <br> ";
//    //    //html += "<tr><th> </p>";
//    //    //html += "<tr><th> <p>";
//    //    //html += "<tr><th> Sub: Payment Confirmation";
//    //    //html += "<tr><th> <br><br>";
//    //    html += "<tr><th> Dear Team, <b><td><th> </p>"; //" + dealerLetters[0].loan_id + " </b></th></td>";
//    //    html += "<tr><th> </p>";
//    //    html += "<tr><th> <p>";
//    //    html += "<tr><th>The below mentioned loan was bounced Please contact to the customer and immediately collect the EMI. <b><td><th>  </p>";// + dealerLetters[0].SETTLEMENT_REMARKS + " </b> </th></td>  <br>"; //, <b><td><th> " + figures + " </b>,by NEFT";
//    //    html += "<tr><th> Loan No -  <b> <td><th>" + dealerLetters[0].loan_id + " </b> </th></td> </p> Customer Name – <b> <td><th>" + dealerLetters[0].customer_name + " </b> </th></td>  </p> Loan Amount – <b> <td><th>" + dealerLetters[0].loan_amount + " </b> </th></td>  </p> EMI Amount –";
//    //    html += " <b> <tr><th> <td><th>" + dealerLetters[0].installment_amount + " </b> </th></td>  </p> Due date – <b> <td><th>" + dealerLetters[0].due_date + " </b> </th></td>  </p> Bounce Reason : <b> <td><th>" + dealerLetters[0].SETTLEMENT_REMARKS + " </b></th></td> ";//, for the delivery of the vehicle.";
//    //    html += "<tr><th><p>Regards, </p></th></tr>";
//    //    html += "<tr><th> <p>Manappuram Vehicle Finance LTD.</p></th></tr>";
//    //    //html += "<tr><th> Kindy take up for vehicle registration and share the vehicle number to this email ID ";
//    //    //html += "<tr><th> email ID: <a href='twrc@manappuram.com'>twrc@manappuram.com</a>";
//    //    //html += "<tr><th> Kindly acknowledge the Payment.";
//    //    //html += "<tr><th> </p>";
//    //    //html += "<tr><th> <p>";
//    //    //html += "<tr><th> Your’s Faithfully,<br><br>";
//    //    //// html += "<tr><th> Bijesh KP <br>";
//    //    //html += "<tr><th> Manappuram Finance Limited <br>";
//    //    //html += "<tr><th> Head Operations <br>";
//    //    //html += "<tr><th> <img src='https://online.manappuram.com/images/manappuram-finance-logo2x.png' width='150' height='50'> <br>";
//    //    ////html += "<tr><th> <img src='https://gen.mactech.net.in/two-wheeler/assets/img/logo.png' width='150' height='50'> <br>";
//    //    //html += "<tr><th> </p>";
//    //    //html += "<tr><th> <p>";
//    //    //html += "<tr><th> If any further clarification required against payment, please send email to";
//    //    //html += "<tr><th> email to: <a href='twdis@manappuram.com'>twdis@manappuram.com</a> within 10Days from the payment date";

//    //    //html += "<tr><th> </p>";
//    //    //html += "<tr><th> <br>";
//    //    //html += "<tr><th> </div>";
//    //    //html += "<tr><th> </body>";
//    //    return html;
//    //}
//    ////private string ExportDataSetToExcel(DataTable ds)
//    ////{
//    ////    try
//    ////    {
//    ////        string AppLocation = "";
//    ////        AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
//    ////        AppLocation = Path.Combine(Directory.GetCurrentDirectory(), "Files"); //AppLocation.Replace("file:\\", "");
//    ////                                                                              // string file = AppLocation + "\\DataFile.xlsb";
//    ////        string file = AppLocation + "\\DataFile_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xlsx";
//    ////        using (XLWorkbook wb = new XLWorkbook())
//    ////        {
//    ////            wb.Worksheets.Add(ds);
//    ////            wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
//    ////            wb.Style.Font.Bold = true;
//    ////            wb.SaveAs(file);
//    ////        }
//    ////        return file;
//    ////    }
//    ////    catch (Exception)
//    ////    {

//    ////        throw;
//    ////    }



//    ////}
//    ////public class NumberToWords
//    ////{
//    ////    private static String[] units = { "Zero", "One", "Two", "Three",
//    ////"Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven",
//    ////"Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
//    ////"Seventeen", "Eighteen", "Nineteen" };
//    ////    private static String[] tens = { "", "", "Twenty", "Thirty", "Forty",
//    ////"Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

//    ////    List<GetMailQueryProperties> dealerLetters1 = new List<GetMailQueryProperties>();
//    ////    //double amount = 
//    ////    public static String ConvertAmount(List<GetMailQueryProperties> dealerLetters)
//    ////    {
//    ////        string words = "";
//    ////        try
//    ////        {
//    ////            Int64 amount_int = (Int64)dealerLetters[0].query[5];
//    ////            Int64 amount_dec = (Int64)Math.Round((dealerLetters[0].query[5] - (decimal)(amount_int)) * 100);
//    ////            if (amount_dec == 0)
//    ////            {
//    ////                //return Convert(amount_int) + " Only.";
//    ////                words = Convert(amount_int) + " Only.";
//    ////                return words;
//    ////            }
//    ////            else
//    ////            {
//    ////                //return Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
//    ////                words = Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
//    ////                return words;
//    ////            }
//    ////        }
//    ////        catch (Exception e)
//    ////        {
//    ////            // TODO: handle exception  
//    ////        }
//    ////        return words;
//    ////    }

//    ////    public static String Convert(Int64 i)
//    ////    {
//    ////        if (i < 20)
//    ////        {
//    ////            return units[i];
//    ////        }
//    ////        if (i < 100)
//    ////        {
//    ////            return tens[i / 10] + ((i % 10 > 0) ? " " + Convert(i % 10) : "");
//    ////        }
//    ////        if (i < 1000)
//    ////        {
//    ////            return units[i / 100] + " Hundred"
//    ////                    + ((i % 100 > 0) ? " And " + Convert(i % 100) : "");
//    ////        }
//    ////        if (i < 100000)
//    ////        {
//    ////            return Convert(i / 1000) + " Thousand "
//    ////            + ((i % 1000 > 0) ? " " + Convert(i % 1000) : "");
//    ////        }
//    ////        if (i < 10000000)
//    ////        {
//    ////            return Convert(i / 100000) + " Lakh "
//    ////                    + ((i % 100000 > 0) ? " " + Convert(i % 100000) : "");
//    ////        }
//    ////        if (i < 1000000000)
//    ////        {
//    ////            return Convert(i / 10000000) + " Crore "
//    ////                    + ((i % 10000000 > 0) ? " " + Convert(i % 10000000) : "");
//    ////        }
//    ////        return Convert(i / 1000000000) + " Arab "
//    ////                + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
//    ////    }
//    ////}

//    ////    public ExceptionMailResponse KycDtl1(ExceptionMailRequest req)
//    ////    {
//    ////        ExceptionMailResponse objResponse = new ExceptionMailResponse();
//    ////        string query = string.Empty;


//    ////        try
//    ////        {

//    ////           // req.lists = objDbConnectionHandler.GetRecords<MobileListProperties>("select t.email_id email from TBL_NOTIFY_LIST t where t.group_id=" + request.groups[j].groupid + " and t.status = 1", DbConnectionHandler.SQLMode.Query, null);
//    ////            int firmid = objDbConnectionHandler.GetRecord<int>("select t.group_id groupid ,t.group_name groupname from TBL_NOTIFY_GROUP t where t.status = 1 and t.group_id = 9", DbConnectionHandler.SQLMode.Query, null);
//    ////            if (firmid == 4)
//    ////            {
//    ////                string lon = _collectionRequest.LOAN_ID;
//    ////                string res = lon.Substring(lon.Length - 4);
//    ////                string query = "select t.PRIMARY_PHONE from customer t where t.CUST_ID='" + _collectionRequest.CUST_ID + "'";
//    ////                string mobileNo = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

//    ////                string smsContent = "Thank you for making payment of Rs" + _collectionRequest.COLLECTION_AMT + " To your loan A/C No. " + res + ". Manappuram Asset Finance Ltd";

//    ////                sendSMS(mobileNo, smsContent, lon);
//    ////            }

//    ////            objResponse.outputMessage = "Success";
//    ////            objResponse.status.code = APIStatus.success;
//    ////            //collectionResponse.status.message = custDetails[0] + " - " + custDetails[2];
//    ////            objResponse.status.flag = ProcessStatus.success;
//    ////            else
//    ////            {

//    ////                objResponse.Status.code = APIStatus.No_Data_Found;
//    ////                objResponse.Status.message = "Failed";
//    ////                objResponse.Status.flag = ProcessStatus.success;
//    ////                return objResponse;
//    ////            }
//    ////        }
//    ////        catch (Exception ex)
//    ////        {
//    ////            objResponse.Status.code = APIStatus.failed;
//    ////            objResponse.Status.message = ex.Message;
//    ////            objResponse.Status.flag = ProcessStatus.failed;
//    ////        }
//    ////        return objResponse;
//    ////    }

//    //void sendSMS(string mobileNo, string message, string loanid)
//    //{
//    //    ApiBaseBLL baseclassobj = new ApiBaseBLL();

//    //    SendSmsRequest request = new SendSmsRequest();
//    //    request.clientID = 3;
//    //    request.messageType = 1;
//    //    //request.code = "039747";
//    //    request.receipientNo = mobileNo;
//    //    request.message = message;
//    //    //SendSmsResponse sMSApiResponse = baseclassobj.InvokePostHttpClient<SendSmsResponse, SendSmsRequest>(request,"https://macserv.mactech.net.in/SMSAPI/api/v1/sendMessage");
//    //    //baseclassobj.SendSMS(request);
//    //    SMS sd = new SMS();
//    //    string response = sd.SendSMS(1, mobileNo, message, 1, "039747");
//    //    if (response == "Success")
//    //    {
//    //        string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,'" + response + "')";
//    //        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
//    //    }
//    //    else
//    //    {
//    //        string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,Failed,'" + response + "')";
//    //        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
//    //    }


//    //}
//}

