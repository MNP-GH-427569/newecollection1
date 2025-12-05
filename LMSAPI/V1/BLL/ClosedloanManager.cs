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
    public class ClosedloanManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public ClosedloandetailResponse GetClosedloanDetail(ClosedloanGetdetailRequest closedloanGetdetailRequest)
        {
            ClosedloandetailResponse closedloandetailResponse = new ClosedloandetailResponse();
            try
            {
                string query = string.Empty;
                string closedloanData = objDbConnectionHandler.GetRecord<string>("select fn_ClosedLoanDetail('" + closedloanGetdetailRequest.LOAN_ID + "'," + closedloanGetdetailRequest.TYPE_ID + ",to_date('" + closedloanGetdetailRequest.valueDt + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (closedloanData != null)
                {
                    string[] closedloanDetails = closedloanData.Split('|');
                    List<ClosedloandetailProperties> Closedloanlist = new List<ClosedloandetailProperties>();
                    ClosedloandetailProperties closedloanDetailsProperties = new ClosedloandetailProperties();
                    closedloanDetailsProperties.NEXT_INSTALLMENT = Convert.ToDecimal(closedloanDetails[0]);
                    closedloanDetailsProperties.LATE_FEE = Convert.ToDecimal(closedloanDetails[1]);
                    closedloanDetailsProperties.OTHER_CHARGES = Convert.ToDecimal(closedloanDetails[2]);
                    closedloanDetailsProperties.CURRENT_DUE = Convert.ToDecimal(closedloanDetails[3]);
                    closedloanDetailsProperties.AMT_TO_BE_PAID = Convert.ToDecimal(closedloanDetails[4]);
                    closedloanDetailsProperties.DUE_DATE = Convert.ToDateTime(closedloanDetails[5]);
                    //   closedloanDetailsProperties.DUE_DATE = Convert.ToDateTime(DateTime.ParseExact(closedloanDetails[5], "dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    closedloanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(closedloanDetails[6]);
                    closedloanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(closedloanDetails[7]);
                    closedloanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(closedloanDetails[8]);
                    closedloanDetailsProperties.PendingAmount = Convert.ToDecimal(closedloanDetails[9]);
                    Closedloanlist.Add(closedloanDetailsProperties);

                    closedloandetailResponse.Closedloanlist = Closedloanlist;
                    closedloandetailResponse.status.code = APIStatus.success;
                    closedloandetailResponse.status.message = "Success";
                    closedloandetailResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    closedloandetailResponse.status.code = APIStatus.no_Data_Found;
                    closedloandetailResponse.status.message = "No Data Found";
                    closedloandetailResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                closedloandetailResponse.status.flag = ProcessStatus.failed;
                closedloandetailResponse.status.code = APIStatus.exception;
                closedloandetailResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Closedloan/GetClosedloanDetail", closedloanGetdetailRequest.ToString(), ex.Message.ToString(), null);

            }
            return closedloandetailResponse;
        }
        public ClosedloandetailResponse GetClosedloanDetail1(ClosedloanGetdetailRequest closedloanGetdetailRequest)
        {
            ClosedloandetailResponse closedloandetailResponse = new ClosedloandetailResponse();
            try
            {
                string query = string.Empty;
                 query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=35", DbConnectionHandler.SQLMode.Query, null);
                query = query.Replace(":li", closedloanGetdetailRequest.LOAN_ID.ToString()).Replace(":ti", closedloanGetdetailRequest.TYPE_ID.ToString()).Replace(":vd", closedloanGetdetailRequest.valueDt.ToString());
                string closedloanData = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (closedloanData != null)
                {
                    string[] closedloanDetails = closedloanData.Split('|');
                    List<ClosedloandetailProperties> Closedloanlist = new List<ClosedloandetailProperties>();
                    ClosedloandetailProperties closedloanDetailsProperties = new ClosedloandetailProperties();
                    closedloanDetailsProperties.NEXT_INSTALLMENT = Convert.ToDecimal(closedloanDetails[0]);
                    closedloanDetailsProperties.LATE_FEE = Convert.ToDecimal(closedloanDetails[1]);
                    closedloanDetailsProperties.OTHER_CHARGES = Convert.ToDecimal(closedloanDetails[2]);
                    closedloanDetailsProperties.CURRENT_DUE = Convert.ToDecimal(closedloanDetails[3]);
                    closedloanDetailsProperties.AMT_TO_BE_PAID = Convert.ToDecimal(closedloanDetails[4]);
                    closedloanDetailsProperties.DUE_DATE = Convert.ToDateTime(closedloanDetails[5]);
                    //   closedloanDetailsProperties.DUE_DATE = Convert.ToDateTime(DateTime.ParseExact(closedloanDetails[5], "dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    closedloanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(closedloanDetails[6]);
                    closedloanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(closedloanDetails[7]);
                    closedloanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(closedloanDetails[8]);
                    closedloanDetailsProperties.PendingAmount = Convert.ToDecimal(closedloanDetails[9]);
                    Closedloanlist.Add(closedloanDetailsProperties);

                    closedloandetailResponse.Closedloanlist = Closedloanlist;
                    closedloandetailResponse.status.code = APIStatus.success;
                    closedloandetailResponse.status.message = "Success";
                    closedloandetailResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    closedloandetailResponse.status.code = APIStatus.no_Data_Found;
                    closedloandetailResponse.status.message = "No Data Found";
                    closedloandetailResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                closedloandetailResponse.status.flag = ProcessStatus.failed;
                closedloandetailResponse.status.code = APIStatus.exception;
                closedloandetailResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Closedloan/GetClosedloanDetails1", closedloanGetdetailRequest.ToString(), ex.Message.ToString(), null);

            }
            return closedloandetailResponse;
        }
        public CollectionResponse ClosedloanCollection(CollectionRequest _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                if (_collectionRequest.Flag == "1")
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
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("Flag", _collectionRequest.Flag, DbType.String, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Closedloan_Collectiondtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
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
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Closedloan/ClosedloanCollection", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public CollectionResponse ClosedloanCollection1(CollectionRequest _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string statusquery;
                if (_collectionRequest.Flag == "1")
                {
                   // string statusquery = "select QUERY from TBL_QUERY_TABLE where Q_ID = 11";
                  //  string excuter = objDbConnectionHandler.GetRecord<string>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                    string excuter = objDbConnectionHandler.GetRecord<string>("select QUERY from TBL_QUERY_TABLE where Q_ID = 11", DbConnectionHandler.SQLMode.Query, null);
                    excuter = excuter.Replace(":l1", _collectionRequest.LOAN_ID.ToString());
                    int count_status = objDbConnectionHandler.ExecuteScalar<int>(excuter, DbConnectionHandler.SQLMode.Query, null);

                    if (count_status > 0)
                    {
                        collectionResponse.outputMessage = "Success";
                        collectionResponse.status.code = APIStatus.success;
                        collectionResponse.status.message = "Loan is Closed";
                        collectionResponse.status.flag = ProcessStatus.success;
                        return collectionResponse;
                    }
                     statusquery = "select QUERY from TBL_QUERY_TABLE where Q_ID = 12";
                    string excuter1 = objDbConnectionHandler.GetRecord<string>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                    excuter1 = excuter1.Replace(":l1", _collectionRequest.LOAN_ID.ToString());
                    int count_status_settle = objDbConnectionHandler.ExecuteScalar<int>(excuter1, DbConnectionHandler.SQLMode.Query, null);
                    if (count_status_settle > 0)
                    {
                        collectionResponse.outputMessage = "Alert";
                        collectionResponse.status.code = APIStatus.alert;
                        collectionResponse.status.message = "Loan A/C Closure request is already entered ,so cannot permit the collection";
                        collectionResponse.status.flag = ProcessStatus.success;
                        return collectionResponse;
                    }
                    statusquery = "select QUERY from TBL_QUERY_TABLE where Q_ID = 13";
                    string excuter2 = objDbConnectionHandler.GetRecord<string>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                    excuter2 = excuter2.Replace(":l1", _collectionRequest.LOAN_ID.ToString());
                    int count_status_cancel = objDbConnectionHandler.ExecuteScalar<int>(excuter2, DbConnectionHandler.SQLMode.Query, null);
                    if (count_status_cancel > 0)
                    {
                        collectionResponse.outputMessage = "Alert";
                        collectionResponse.status.code = APIStatus.alert;
                        collectionResponse.status.message = "Loan Cancellation request is already entered ,so cannot permit the collection";
                        collectionResponse.status.flag = ProcessStatus.success;
                        return collectionResponse;
                    }
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("Flag", _collectionRequest.Flag, DbType.String, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Closedloan_Collectiondtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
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
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Closedloan/ClosedloanCollection1", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public GetClosedLoanTerminationviewerResponse GetClosedLoanTerminationviewer(LoanClosureCancellationRequest request)
        {
            GetClosedLoanTerminationviewerResponse response = new GetClosedLoanTerminationviewerResponse();

            try
            {
                 
                string query = "select * from table(closure_termination_viewr(" + request.FIRM_ID + "," + request.BRANCH_ID + "," + request.Product_ID + ",'" + request.LOAN_ID + "'))";
                List<GetClosedLoanTerminationviewerProperties> Terminationviewerlist = objDbConnectionHandler.GetRecords<GetClosedLoanTerminationviewerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
           " from LOAN_COLL_WAIVERBIFURICATION t " +
           " where t.loan_id = '" + request.LOAN_ID + "'  order by charge_id ";
                List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, charge_rate  ChargeRate ,to_char(computed_on,'dd/MM/yyyy') ComputedOn, " +
                        " amount  Amount ,total_charge_amount TotalChargedAmount , tax_amount TaxAmount ,taxable_amount TaxableAmount" +
                   " from LOAN_COLL_CHARGE_DETAIL t " +
                   " where t.loan_id = '" + request.LOAN_ID+"'";
                List<loansettleadditionalchargeProperties> loanchargelist = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (Terminationviewerlist.Count() > 0)
                {
                    response.Terminationviewerlist = Terminationviewerlist;
                    response.loanDataList = loanDetailsList;
                    response.loanChargeList = loanchargelist;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Closedloan/GetClosedLoanTerminationviewer", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        public JsuitCostConfirmationResponse JsuitCostConfirmation(JsuitCostConfirmationRequest request)
        {
            JsuitCostConfirmationResponse response = new JsuitCostConfirmationResponse();

            try
            {

                string query = " select count(*) from mavef_legal.lgl_settlementconfirmation t where t.loan_no='"+request.LOAN_ID+"' and t.status=1";
                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
               

                if (count > 0)
                {
                    query = " select t.legal_reason from mavef_legal.lgl_settlementconfirmation t where t.loan_no='" + request.LOAN_ID + "' and t.status=1";
                    response.remarks = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                    response.count = count;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.count = count;
                    response.remarks = null;
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Closedloan/GetClosedLoanTerminationviewer", request.ToString(), ex.Message.ToString(), null);

            }
            return response; 
        }
    }
}
