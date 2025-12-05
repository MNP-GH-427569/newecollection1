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
using System.Globalization;
using static LMSAPI.V1.Models.Properties.ExceptionMailProperties;

namespace LMSAPI.V1.BLL
{
    public class InstrumentRealisationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            
        public InstrumentRealisationResponse GetPendingClearanceList(PendingClearanceRequest _pendingClearanceRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            InstrumentRealisationResponse instrumentRealisationResponse = new InstrumentRealisationResponse();
            try
            {
                List<PendingClearanceProperties> pendingClearanceList = loansManager.GetPendingClearanceList(_pendingClearanceRequest).pendingClearanceList;
              

                if (pendingClearanceList.Count() > 0)
                {
                    instrumentRealisationResponse.pendingClearanceList = pendingClearanceList;
                    instrumentRealisationResponse.status.code = APIStatus.success;
                    instrumentRealisationResponse.status.message = "Success";
                    instrumentRealisationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instrumentRealisationResponse.status.code = APIStatus.no_Data_Found;
                    instrumentRealisationResponse.status.message = "No Data Found";
                    instrumentRealisationResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instrumentRealisationResponse.status.flag = ProcessStatus.failed;
                instrumentRealisationResponse.status.code = APIStatus.exception;
                instrumentRealisationResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentRealisation/getPendingClearanceList", _pendingClearanceRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrumentRealisationResponse;
        }     
        public InstrumentRealisationResponse AddInstrumentRealisation(InstrumentRealisationRequest _instrumentRealisationRequest)
        {
            InstrumentRealisationResponse instrumentRealisationResponse = new InstrumentRealisationResponse();
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();               
                param1.Add("FirmID", _instrumentRealisationRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _instrumentRealisationRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _instrumentRealisationRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanDetails", _instrumentRealisationRequest.LOAN_DETAILS, DbType.String, ParameterDirection.Input, 2000);
                param1.Add("UserID", _instrumentRealisationRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output,4000);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Loan_Realization", DbConnectionHandler.SQLMode.StoredProcedure, param1);           
                strings = param1.Get<string>("OutputMessage").ToString();
                string[] custDetails = strings.Split('^');
                instrumentRealisationResponse.outputMessage = strings;
                instrumentRealisationResponse.status.code = APIStatus.success;
                instrumentRealisationResponse.status.message = custDetails[0];
                instrumentRealisationResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                instrumentRealisationResponse.status.flag = ProcessStatus.failed;
                instrumentRealisationResponse.status.code = APIStatus.exception;
                instrumentRealisationResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentRealisation", _instrumentRealisationRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrumentRealisationResponse;
        }
       public BulkRealisationResponse BulkInstrumentRealisation(InstrumentBulkRealisationRequest request)
        {
            BulkRealisationResponse response = new BulkRealisationResponse();
            ExceptionMailManager mng = new ExceptionMailManager();
            //1#63#16-12-2019#618~811~86^
            //c/b#instrumentId#instrumentdate#loanId~collectionId~collectionAmount^
            try
            {
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_bulk_realisation_master where UPPER(trim(excel_name))=UPPER(trim('" + request.ExcelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }
                if (request.paymentId == null)
                {
                    response.status.code = APIStatus.alert;
                    response.status.message = "Mode of Payment is required";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int type;
                string clearanceDt;
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 123 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                _CMD.Add("insert into tbl_bulk_realisation_master(EXCEL_ID,	" +
                                                                 "FIRM_ID	," +
                                                                 "BRANCH_ID	," +
                                                                 "ENTER_BY,	" +
                                                                 "ENTER_DATE," +
                                                                 "excel_name)" +
                                                         "values(" + id + "," +
                                                                 "" + request.FIRM_ID + "," +
                                                                 "" + request.BRANCH_ID + "," +
                                                                 "'" + request.USER_ID + "'," +
                                                                 "sysdate," +
                                                                 "'" + request.ExcelName + "')");
                for (int i = 0; i < request.realisationRequest.Count(); i++)
                {
                    if (request.realisationRequest[i].collectionType == "C")
                    {
                        type = 1;
                        // clearanceDt = Convert.ToDateTime(request.realisationRequest[i].effectiveDt).ToString("dd/MM/yyyy");
                        // clearanceDt = request.realisationRequest[i].effectiveDt;
                        clearanceDt= Convert.ToDateTime(request.realisationRequest[i].effectiveDt).ToString("dd/MM/yyyy");

                    }
                    else
                    {
                         clearanceDt = Convert.ToDateTime(request.realisationRequest[i].bounceCancelDt).ToString("dd/MM/yyyy");
                        //clearanceDt = request.realisationRequest[i].bounceCancelDt;
                        type = 2;
                    }
                    string effectiveDt = request.realisationRequest[i].effectiveDt;
                    effectiveDt = request.realisationRequest[i].effectiveDt;

                    string bounceCancelDt = request.realisationRequest[i].bounceCancelDt;
                    bounceCancelDt = request.realisationRequest[i].bounceCancelDt;
                    string instrumentDate;
                    string clearanceDate;
                   if ( request.realisationRequest[i].instrumentDt!=null)
                    {
                        // instrumentDate = request.realisationRequest[i].instrumentDt.ToString();
                        instrumentDate= Convert.ToDateTime(request.realisationRequest[i].instrumentDt).ToString("dd/MM/yyyy");
                        //string[] dateString = transactionDate.Split('/');
                        //string enter_date0 = dateString[0].ToString() + "/" + dateString[1].ToString() + "/" + dateString[2].ToString();
                        //DateTime enter_date = Convert.ToDateTime(enter_date0);

                        DateTime parsedDateTime;
                        // string formattedDate;
                        if (DateTime.TryParseExact(instrumentDate, "dd/MM/yyyy",
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out parsedDateTime)) ;

                        //disbursedDate = Convert.ToDateTime(enter_date).ToString("dd/MMM/yyyy");
                        //DateTime disbursedDatedummy = Convert.ToDateTime(disbursedDate,);
                        // instrumentDate = parsedDateTime.ToString("dd/MMM/yyyy");
                        instrumentDate = Convert.ToDateTime(request.realisationRequest[i].instrumentDt).ToString("dd/MM/yyyy");
                    }
                   else
                    {
                        instrumentDate = "";
                    }
                    if (clearanceDt != null)
                    {
                        clearanceDate = clearanceDt.ToString();
                        //string[] dateString = transactionDate.Split('/');
                        //string enter_date0 = dateString[0].ToString() + "/" + dateString[1].ToString() + "/" + dateString[2].ToString();
                        //DateTime enter_date = Convert.ToDateTime(enter_date0);

                        DateTime parsedDateTime1;
                        // string formattedDate;
                        if (DateTime.TryParseExact(clearanceDate, "dd/MM/yyyy",
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out parsedDateTime1)) ;

                        //disbursedDate = Convert.ToDateTime(enter_date).ToString("dd/MMM/yyyy");
                        //DateTime disbursedDatedummy = Convert.ToDateTime(disbursedDate,);
                        // clearanceDate = parsedDateTime1.ToString("dd/MMM/yyyy");
                        clearanceDt = Convert.ToDateTime(request.realisationRequest[i].effectiveDt).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        clearanceDate = "";
                    }

                    // string loanDtls = type + "#" + request.paymentId + "#" + Convert.ToDateTime(request.realisationRequest[i].instrumentDt).ToString("dd/MM/yyyy") + "#" + request.realisationRequest[i].loanId + "~" + request.realisationRequest[i].collectionId + "~" + request.realisationRequest[i].collectionAmt + "~"+ request.realisationRequest[i].reasonCode+ "~"+ clearanceDt + "^";

                    string loanDtls = type + "#" + request.paymentId + "#" + instrumentDate + "#" + request.realisationRequest[i].loanId + "~" + request.realisationRequest[i].collectionId + "~" + request.realisationRequest[i].collectionAmt + "~" + request.realisationRequest[i].reasonCode + "~" + clearanceDate + "^";
                    string qry_check = "select count(*) from tbl_bulk_realisation_dtl " +
                                                           "where LOAN_ID = '" + request.realisationRequest[i].loanId + "' " +
                                                           "and COLLECTION_AMT = " + request.realisationRequest[i].collectionAmt + " " +
                                                           "and receiptno = '" + request.realisationRequest[i].receiptNo + "'" +
                                                           "and status_id = 1 ";
                    int check_count = objDbConnectionHandler.ExecuteScalar<int>(qry_check, DbConnectionHandler.SQLMode.Query, null);
                    int status_id = 2;
                    string exception_remarks = "";
                    if (check_count > 0)
                    {
                        status_id = 0;
                        exception_remarks = "Already collected data";
                    }                    // _CMD.Add("insert into tbl_bulk_realisation_dtl( EXCEL_ID,	CUST_ID	,LOAN_ID,	COLLECTION_AMT,	COLLECTION_ID,	LOAN_DTL,	EFFECTIVE_DATE,	RECEIPTNO,	PAYMENTMODE,	REMARKS,	STATUS_ID,	REASON_CODE,	EXCEPTION_REMARKS	,instrument_reference_no, receipt_purpose,bounce_cancel_date,deposit_bank_acc ) " +
                    // "values(" + id + ",'" + request.realisationRequest[i].custId + "','" + request.realisationRequest[i].loanId + "'," + request.realisationRequest[i].collectionAmt + "," + request.realisationRequest[i].collectionId + ",'" + loanDtls + "','" + Convert.ToDateTime(request.realisationRequest[i].effectiveDt).ToString("dd/MMM/yyyy") + "','" + request.realisationRequest[i].receiptNo + "','" + request.paymentId + "','" + request.realisationRequest[i].remarks + "',0,'" + request.realisationRequest[i].reasonCode + "','','"+ request.realisationRequest[i].instruRefNo + "','"+ request.realisationRequest[i].receiptPurpose + "','"+ Convert.ToDateTime(request.realisationRequest[i].bounceCancelDt).ToString("dd/MMM/yyyy") + "','"+ request.realisationRequest[i].depositBankAcc + "')");

                    if (request.realisationRequest[i].effectiveDt == null || request.realisationRequest[i].collectionAmt == 0)
                    {
                        status_id = 0;                    
                        string des = null;
                        if (request.realisationRequest[i].effectiveDt == null)
                        {
                            des = "Date should not be blank ";
                        }

                        if (request.realisationRequest[i].collectionAmt == 0)
                        {
                            des = "Amount should not be blank ";
                        }
                        if (request.realisationRequest[i].effectiveDt == null && request.realisationRequest[i].collectionAmt == 0)
                        {
                            des = "Date and Amount should not be blank ";
                        }
                        exception_remarks = des;
                    }
                    //Already commented//
                    //string qry_checks = "select count(*) from loan_collection_master " +
                    //                                          "where LOAN_ID = '" + request.realisationRequest[i].loanId + "' " +
                    //                                          "and INSTRUMENT_REFERENCE_NO = '" + request.realisationRequest[i].instruRefNo + "'";
                    //int check_counts = objDbConnectionHandler.ExecuteScalar<int>(qry_checks, DbConnectionHandler.SQLMode.Query, null);
                    ////int status_id = 1;
                    ////string exception_remarks = "";
                    //if (check_count > 0)
                    //{
                    //    status_id = 0;
                    //    exception_remarks = "Already collected data";
                    //}
                    //Already commented//
                    _CMD.Add("insert into tbl_bulk_realisation_dtl( EXCEL_ID,	" +
                                                                    "CUST_ID	," +
                                                                    "LOAN_ID,	" +
                                                                    "COLLECTION_AMT,	" +
                                                                    "COLLECTION_ID,	" +
                                                                    "LOAN_DTL,	" +
                                                                    "EFFECTIVE_DATE,	" +
                                                                    "TRANSACTION_DATE,  " +
                                                                    "RECEIPTNO,	" +
                                                                    "PAYMENTMODE,	" +
                                                                    "REMARKS,	" +
                                                                    "STATUS_ID,	" +
                                                                    "REASON_CODE,	" +
                                                                    "EXCEPTION_REMARKS	," +
                                                                    "instrument_reference_no, " +
                                                                    "receipt_purpose," +
                                                                    "bounce_cancel_date," +
                                                                    "deposit_bank_acc ) " +
                                                            "values(" + id + "," +
                                                                    "'" + request.realisationRequest[i].custId + "'," +
                                                                    "'" + request.realisationRequest[i].loanId + "'," +
                                                                    "" + request.realisationRequest[i].collectionAmt + "," +
                                                                    "" + request.realisationRequest[i].collectionId + "," +
                                                                    "'" + loanDtls + "'," +
                                                                    "to_date('" + effectiveDt + "','dd/MM/yyyy')," +
                                                                    "to_date(sysdate,'dd/MM/yyyy')," +
                                                                    "'" + request.realisationRequest[i].receiptNo + "'," +
                                                                    "'" + request.paymentId + "'," +
                                                                    "'" + request.realisationRequest[i].remarks + "'," +
                                                                    "" + status_id + "," +
                                                                    "'" + request.realisationRequest[i].reasonCode + "'," +
                                                                    "'" + exception_remarks + "'," +
                                                                    "'" + request.realisationRequest[i].instruRefNo + "'," +
                                                                    "'" + request.realisationRequest[i].receiptPurpose + "'," +
                                                                    "to_date('" + bounceCancelDt + "','dd/MM/yyyy')," +
                                                                    "'" + request.realisationRequest[i].depositBankAcc + "')");

                    exception_remarks = "";


                }
                _CMD.Add("update key_master set value=value+1 where key_id = 123 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("sp_realisation_bulk", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            //  List<BulkRealisationProperties> bulkPropoerties = objDbConnectionHandler.GetRecords<BulkRealisationProperties>("select m.EXCEL_ID,m.FIRM_ID,m.BRANCH_ID, a.CUST_ID, a.LOAN_ID,      a.COLLECTION_AMT,   a.COLLECTION_ID,  a.LOAN_DTL, a.EFFECTIVE_DATE,  a.RECEIPTNO,  a.PAYMENTMODE,  a.REMARKS, a.STATUS_ID,  t.REASON_NAME,    a.EXCEPTION_REMARKS from TBL_BULK_REALISATION_MASTER m,tbl_bulk_realisation_dtl a left outer join  reason_master t on  t.REASON_CODE =a.REASON_CODE where m.EXCEL_ID = " + id + " and a.EXCEL_ID=m.EXCEL_ID "
                            List<BulkRealisationProperties> bulkPropoerties = objDbConnectionHandler.GetRecords<BulkRealisationProperties>("select m.EXCEL_ID,  m.FIRM_ID,   m.BRANCH_ID, a.CUST_ID,  a.LOAN_ID,      a.COLLECTION_AMT,   a.COLLECTION_ID,      a.LOAN_DTL, to_char(a.EFFECTIVE_DATE,'MM/dd/yyyy') EFFECTIVE_DATE,   a.RECEIPTNO,     p.payment_mode PAYMENTMODE,   a.REMARKS,     a.STATUS_ID,   t.REASON_NAME,    t.reason_code,   a.instrument_reference_no,   a.EXCEPTION_REMARKS, m.enter_by from   TBL_BULK_REALISATION_MASTER m, payment_mode p ,tbl_bulk_realisation_dtl a left outer join reason_master t on t.REASON_CODE = a.REASON_CODE where m.EXCEL_ID = " + id + "  and a.EXCEL_ID = m.EXCEL_ID  and p.payment_mode_id = a.paymentmode and p.product_id=43", DbConnectionHandler.SQLMode.Query, null);

                            response.BulkRealisations = bulkPropoerties;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.status.flag = ProcessStatus.success;

                            //List<MsgProperties> mailPropoerties = objDbConnectionHandler.GetRecords<MsgProperties>("select tt.loan_id,tt.collection_amount,tt.product_id,tt.collection_id from lms_tw.tbl_bulk_realisation_dtl t, lms_tw.loan_collection_master tt,lms_tw.loan_master lm where t.excel_id =  " + id + "  and t.loan_id = tt.loan_id and lm.loan_id=t.loan_id and lm.loan_amount>=100000 and tt.collection_id = t.collection_id and t.status_id=1 and tt.collection_status=0", DbConnectionHandler.SQLMode.Query, null);
                            //for (int i = 0; i < mailPropoerties.Count; i++)
                            //{
                            //    ExceptionMailRequest mail_request = new ExceptionMailRequest();

                            //    //mail_request.inputdata[0].Loan_id = mailPropoerties[i].loan_id;
                            //    //mail_request.inputdata[0].Amount = mailPropoerties[i].collection_amount;
                            //    //mail_request.inputdata[0].collection_id = mailPropoerties[i].collection_id;
                            //    //mail_request.inputdata[0].Product_id = mailPropoerties[i].product_id;

                            //    //mng.EmailandSMS(mail_request);

                            //    // Initialize inputdata[0] if it's null
                            //    if (mail_request.inputdata == null)
                            //    {
                            //        mail_request.inputdata = new List<MailRequest>(); 
                            //    }

                            //    mail_request.inputdata.Add(new MailRequest
                            //    {
                            //        Loan_id = mailPropoerties[i].loan_id,
                            //        Amount = mailPropoerties[i].collection_amount,
                            //        collection_id = mailPropoerties[i].collection_id,
                            //        Product_id = mailPropoerties[i].product_id
                            //    });

                            //    mng.EmailandSMS(mail_request);
                            //}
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentRealisation/BulkRealisation", request.ToString(), ex.Message.ToString(), null);

            }
            return response;



        }
    }
}
