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
    public class ChargeBulkUploadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ChargeBulkUploadResponse ChargeBulkUpload(ChargeBulkUploadRequest request)
        {
            ChargeBulkUploadResponse response = new ChargeBulkUploadResponse();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                _CMD.Add("insert into TBL_CHARGE_BULK_mst (EXCEL_ID,FIRM_ID,BRANCH_ID,ENTER_BY,ENTER_DATE,excel_name) values(" + id + "," + request.firmId + "," + request.branchId + ",'" + request.userId + "',sysdate,UPPER('" + request.excelName + "'))");

                string exception_remarks = null;
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_CHARGE_BULK_mst where UPPER(trim(excel_name))=UPPER(trim('" + request.excelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }

                //for (int i = 0; i < request.chargeBulk.Count(); i++)
                //{
                //    if (request.chargeBulk[i].REASON != "")
                //    {
                //        if (request.chargeBulk[i].REASON != null && request.chargeBulk[i].REASON != "0")
                //        {
                //            int reasonSize = request.chargeBulk[i].REASON.Length;

                //            if (reasonSize > 500)
                //            {
                //                loanCountReason = 1;
                //                loanDataReason = loanDataReason + " , " + request.chargeBulk[i].loanId;
                //            }
                //        }
                //        else
                //        {
                //            exception_remarks = "Reason should not be blank";
                //        }
                //    }
                //    else
                //    {
                //        exception_remarks = "Reason should not be blank";
                //    }
                //    if (request.chargeBulk[i].REMARK != "")
                //    {
                //        if (request.chargeBulk[i].REMARK != null && request.chargeBulk[i].REMARK != "0")
                //        {
                //            int remarksSize = request.chargeBulk[i].REMARK.Length;
                //            if (remarksSize > 500)
                //            {
                //                loanCountRemarks = 1;
                //                loanDataRemarks = loanDataRemarks + " , " + request.chargeBulk[i].loanId;
                //            }

                //        }
                //        else
                //        {
                //            exception_remarks = "Remarks should not be blank";
                //        }
                //    }
                //    else
                //    {
                //        exception_remarks = "Remarks should not be blank";
                //    }
                //    if (request.chargeBulk[i].BUSINESS_PARTNER != "")
                //    {
                //        if (request.chargeBulk[i].BUSINESS_PARTNER != null)
                //        {
                //            int bussinesspartnerSize = request.chargeBulk[i].BUSINESS_PARTNER.Length;
                //            if (bussinesspartnerSize > 250)
                //            {
                //                loanCountBussinesspartner = 1;
                //                loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                //            }

                //        }
                //        else
                //        {
                //            exception_remarks = "BUSINESS PARTNER should not be blank";
                //        }
                //    }
                //    else
                //    {
                //        exception_remarks = "BUSINESS PARTNER should not be blank";
                //    }


                //}
                //if (loanCountReason > 0)
                //{
                //    response.status.code = APIStatus.failed;
                //    response.status.message = "Reason character size exceeded for Loan id : " + loanDataReason + "  Maximum size should be less than 250";
                //    response.status.flag = ProcessStatus.failed;
                //    return response;
                //}
                //if (loanCountRemarks > 0)
                //{
                //    response.status.code = APIStatus.failed;
                //    response.status.message = "Remarks character size exceeded for Loan id : " + loanDataRemarks + "  Maximum size should be less than 250";
                //    response.status.flag = ProcessStatus.failed;
                //    return response;
                //}
                //if (loanCountBussinesspartner > 0)
                //{
                //    response.status.code = APIStatus.failed;
                //    response.status.message = "BUSINESS PARTNER character size exceeded for Loan id : " + loanDataBussinesspartner + "  Maximum size should be less than 250";
                //    response.status.flag = ProcessStatus.failed;
                //    return response;
                //}
                //string query_check = "select * from tbl_charge_bulk_dtl " +
                //                     "where ";
                for (int i = 0; i < request.chargeBulk.Count(); i++)
                {
                    int status_id = 1;

                    if (request.chargeBulk[i].REASON != "")
                    {
                        if (request.chargeBulk[i].REASON != null && request.chargeBulk[i].REASON != "0")
                        {
                            int reasonSize = request.chargeBulk[i].REASON.Length;

                            if (reasonSize > 500)
                            {
                                //loanCountReason = 1;
                                //loanDataReason = loanDataReason + " , " + request.chargeBulk[i].loanId;
                                status_id = 0;
                                exception_remarks = "Reason character size should be less than 250";

                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks = "Reason should not be blank";
                        }
                    }
                    else
                    {
                        status_id = 0;
                        exception_remarks = "Reason should not be blank";
                    }
                    if (request.chargeBulk[i].REMARK != "")
                    {
                        if (request.chargeBulk[i].REMARK != null && request.chargeBulk[i].REMARK != "0")
                        {
                            int remarksSize = request.chargeBulk[i].REMARK.Length;
                            if (remarksSize > 500)
                            {
                                //loanCountRemarks = 1;
                                //loanDataRemarks = loanDataRemarks + " , " + request.chargeBulk[i].loanId;
                                status_id = 0;
                                exception_remarks = "Remarks character size should be less than 250";

                            }

                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks = "Remarks should not be blank";
                        }
                    }
                    else
                    {
                        status_id = 0;
                        exception_remarks = "Remarks should not be blank";
                    }
                    if (request.chargeBulk[i].BUSINESS_PARTNER != "")
                    {
                        if (request.chargeBulk[i].BUSINESS_PARTNER != null)
                        {
                            int bussinesspartnerSize = request.chargeBulk[i].BUSINESS_PARTNER.Length;
                            if (bussinesspartnerSize > 250)
                            {
                                //loanCountBussinesspartner = 1;
                                //loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                                status_id = 0;
                                exception_remarks = "BUSINESS PARTNER character size should be less than 250";

                            }

                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks = "BUSINESS PARTNER should not be blank";
                        }
                    }
                    else
                    {
                        status_id = 0;
                        exception_remarks = "BUSINESS PARTNER should not be blank";
                    }
                    //DateTime dateTime = new DateTime();
                    //dateTime = request.chargeBulk[i].REC_PAY_DATE.Value;
                    //string month = dateTime.Month.ToString();
                    //string monthName = new DateTime(dateTime.Year,dateTime.Month,dateTime.Day).ToString("MMM", CultureInfo.InvariantCulture);
                    //string REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.Value.ToString("MM/dd/yyyy");
                    //string monthFormat = DateTime.Parse(request.chargeBulk[i].REC_PAY_DATE.Value).Month;;
                    // string REC_PAY_DATE = string.IsNullOrEmpty(request.chargeBulk[i].REC_PAY_DATE.ToString())?"": request.chargeBulk[i].REC_PAY_DATE.ToString();
                    //  string REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.HasValue ? request.chargeBulk[i].REC_PAY_DATE.Value.ToString("MM/dd/yyyy") : "";


                    // DateTime dt;
                    //REC_PAY_DATE = DateTime.ParseExact(REC_PAY_DATE, "MM/dd/yyyy", null).ToShortDateString();
                    // DateTime date = DateTime.TryParseExact(REC_PAY_DATE, "MM/dd/yyyy",CultureInfo.InvariantCulture).ToString();
                    // DateTime date = DateTime.TryParseExact(REC_PAY_DATE, "MM/dd/yyyy",null).ToString();

                    //bool valid = DateTime.TryParseExact(REC_PAY_DATE, "dd/MM/yyyy", null, DateTimeStyles.None, out dt);

                    //string REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.HasValue ? request.chargeBulk[i].REC_PAY_DATE.Value.ToString("dd/MM/yyyy") : "";

                    //string xx = valid.ToString();
                    //int status_id = 1;

                    if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_AMT == 0 || request.chargeBulk[i].REC_PAY_DATE == "")
                    {

                        status_id = 0;
                        string des = null;
                        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "")
                        {
                            des = "Date should not be blank ";
                        }
                        if (request.chargeBulk[i].REC_PAY_AMT == 0)
                        {
                            des = "Amount should not be blank ";
                        }
                        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "" && request.chargeBulk[i].REC_PAY_AMT == 0)
                        {
                            des = "Date and Amount should not be blank ";
                        }
                        exception_remarks = des;

                    }

                    string REC_PAY_DATE; //= Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy"); ;

                    if (request.chargeBulk[i].REC_PAY_DATE != null)
                    {
                        if (request.chargeBulk[i].REC_PAY_DATE != "")
                        {
                            REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.ToString();
                            //string[] dateString = transactionDate.Split('/');
                            //string enter_date0 = dateString[0].ToString() + "/" + dateString[1].ToString() + "/" + dateString[2].ToString();
                            //DateTime enter_date = Convert.ToDateTime(enter_date0);

                            //DateTime parsedDateTime;
                            //// string formattedDate;
                            //if (DateTime.TryParseExact(REC_PAY_DATE, "dd/MM/yyyy",
                            //                    CultureInfo.InvariantCulture,
                            //                    DateTimeStyles.None,
                            //                    out parsedDateTime)) ;

                            //disbursedDate = Convert.ToDateTime(enter_date).ToString("dd/MMM/yyyy");
                            //DateTime disbursedDatedummy = Convert.ToDateTime(disbursedDate,);
                            // REC_PAY_DATE = parsedDateTime.ToString("dd/MM/yyyy");

                            REC_PAY_DATE = Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy");

                        }
                        else
                        {
                            REC_PAY_DATE = "";
                        }

                    }
                    else
                    {
                        REC_PAY_DATE = "";
                    }


                    _CMD.Add("insert into tbl_charge_bulk_dtl(EXCEL_ID," +
                                                             "firm_id," +
                                                             "branch_id," +
                                                             "Cust_Id," +
                                                             "Loan_Id," +
                                                             "account_no," +
                                                             "account_type," +
                                                             "Collection_amount," +
                                                             "enter_by," +
                                                             "enter_date," +
                                                             "RECORD_NUMBER," +
                                                             "BUSINESS_PARTNER," +
                                                             "REC_PAY_CHARGECODE," +
                                                             "REC_PAY_AMT," +
                                                             "REC_PAY_DATE," +
                                                             "REMARK," +
                                                             "REASON, " +
                                                             "STATUS_ID," +
                                                             "EXCEPTION_REMARKS)" +
                                                      "values(" + id + "," +
                                                             "" + request.firmId + "," +
                                                             "" + request.branchId + "," +
                                                             "'" + request.chargeBulk[i].custId + "'," +
                                                             "'" + request.chargeBulk[i].loanId + "'," +
                                                             "" + request.chargeBulk[i].accNo + "," +
                                                             "'" + request.chargeBulk[i].accType.ToUpper() + "'," +
                                                             "" + request.chargeBulk[i].REC_PAY_AMT + "," +
                                                             "'" + request.userId + "'," +
                                                             "sysdate,'" +
                                                             request.chargeBulk[i].RECORD_NUMBER + "'," +
                                                             "'" + request.chargeBulk[i].BUSINESS_PARTNER + "'," +
                                                             "'" + request.chargeBulk[i].REC_PAY_CHARGECODE + "'," +
                                                             "'" + request.chargeBulk[i].REC_PAY_AMT + "'," +
                                                             "'" + REC_PAY_DATE + "'," +
                                                             "'" + request.chargeBulk[i].REMARK + "'," +
                                                             "'" + request.chargeBulk[i].REASON + "'," +
                                                             "'" + status_id + "'," +
                                                             "'" + exception_remarks + "'" +
                                                        ")");
                    exception_remarks = "";

                }
                _CMD.Add("update key_master set value=value+1 where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {




                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_charge_bulk_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            List<ChargeBulkProperties> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties>("select    	EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + id, DbConnectionHandler.SQLMode.Query, null);
                            // response.outputMessage = strings;
                            response.bulkProperties = bulkProperties;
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("ChargeBulkUpload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;

        }
        public ChargeBulkUploadResponse ChargeUploadMakerChecker(ChargeBulkUploadRequest1 request)
        {
            ChargeBulkUploadResponse response = new ChargeBulkUploadResponse();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            string exception_remarks = null;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                if (request.flag == 0)
                {
                    int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("insert into TBL_CHARGE_BULK_mst (EXCEL_ID,FIRM_ID,BRANCH_ID,ENTER_BY,ENTER_DATE,excel_name) values(" + id + "," + request.firmId + "," + request.branchId + ",'" + request.userId + "',sysdate,UPPER('" + request.excelName + "'))");


                    int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_CHARGE_BULK_mst where UPPER(trim(excel_name))=UPPER(trim('" + request.excelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                    if (cnt > 0)
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Same Excel Uploaded";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                    for (int i = 0; i < request.chargeBulk.Count(); i++)
                    {
                        int status_id = 1;

                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_master t where t.loan_id='" + request.chargeBulk[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                                if (count == 0)
                                {
                                    status_id = 0;
                                    exception_remarks = "Loan ID not exist";
                                }
                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks = "Loan ID should not be blank";
                            }
                        }

                        if (request.chargeBulk[i].REASON != "")
                        {
                            if (request.chargeBulk[i].REASON != null && request.chargeBulk[i].REASON != "0")
                            {
                                int reasonSize = request.chargeBulk[i].REASON.Length;

                                if (reasonSize > 500)
                                {
                                    //loanCountReason = 1;
                                    //loanDataReason = loanDataReason + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    exception_remarks = "Reason character size should be less than 250";

                                }
                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks = "Reason should not be blank";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks = "Reason should not be blank";
                        }
                        if (request.chargeBulk[i].REMARK != "")
                        {
                            if (request.chargeBulk[i].REMARK != null && request.chargeBulk[i].REMARK != "0")
                            {
                                int remarksSize = request.chargeBulk[i].REMARK.Length;
                                if (remarksSize > 500)
                                {
                                    //loanCountRemarks = 1;
                                    //loanDataRemarks = loanDataRemarks + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    exception_remarks = "Remarks character size should be less than 250";

                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks = "Remarks should not be blank";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks = "Remarks should not be blank";
                        }
                        if (request.chargeBulk[i].BUSINESS_PARTNER != "")
                        {
                            if (request.chargeBulk[i].BUSINESS_PARTNER != null)
                            {
                                int bussinesspartnerSize = request.chargeBulk[i].BUSINESS_PARTNER.Length;
                                if (bussinesspartnerSize > 250)
                                {
                                    //loanCountBussinesspartner = 1;
                                    //loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    exception_remarks = "BUSINESS PARTNER character size should be less than 250";

                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks = "BUSINESS PARTNER should not be blank";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks = "BUSINESS PARTNER should not be blank";
                        }

                        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_AMT == 0 || request.chargeBulk[i].REC_PAY_DATE == "")
                        {

                            status_id = 0;
                            string des = null;
                            if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "")
                            {
                                des = "Date should not be blank ";
                            }
                            if (request.chargeBulk[i].REC_PAY_AMT == 0)
                            {
                                des = "Amount should not be blank ";
                            }
                            if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "" && request.chargeBulk[i].REC_PAY_AMT == 0)
                            {
                                des = "Date and Amount should not be blank ";
                            }
                            exception_remarks = des;

                        }

                        string REC_PAY_DATE; //= Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy"); ;

                        if (request.chargeBulk[i].REC_PAY_DATE != null)
                        {
                            if (request.chargeBulk[i].REC_PAY_DATE != "")
                            {
                                REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.ToString();


                                REC_PAY_DATE = Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy");

                            }
                            else
                            {
                                REC_PAY_DATE = "";
                            }

                        }
                        else
                        {
                            REC_PAY_DATE = "";
                        }
                        _CMD.Add("insert into tbl_charge_bulk_dtl(EXCEL_ID," +
                                                               "firm_id," +
                                                               "branch_id," +
                                                               "Cust_Id," +
                                                               "Loan_Id," +
                                                               "account_no," +
                                                               "account_type," +
                                                               "Collection_amount," +
                                                               "enter_by," +
                                                               "enter_date," +
                                                               "RECORD_NUMBER," +
                                                               "BUSINESS_PARTNER," +
                                                               "REC_PAY_CHARGECODE," +
                                                               "REC_PAY_AMT," +
                                                               "REC_PAY_DATE," +
                                                               "REMARK," +
                                                               "REASON, " +
                                                               "STATUS_ID," +
                                                               "EXCEPTION_REMARKS," +
                                                               "APPROVAL_STATUS)" +
                                                        "values(" + id + "," +
                                                               "" + request.firmId + "," +
                                                               "" + request.branchId + "," +
                                                               "'" + request.chargeBulk[i].custId + "'," +
                                                               "'" + request.chargeBulk[i].loanId + "'," +
                                                               "" + request.chargeBulk[i].accNo + "," +
                                                               "'" + request.chargeBulk[i].accType.ToUpper() + "'," +
                                                               "" + request.chargeBulk[i].REC_PAY_AMT + "," +
                                                               "'" + request.userId + "'," +
                                                               "sysdate,'" +
                                                               request.chargeBulk[i].RECORD_NUMBER + "'," +
                                                               "'" + request.chargeBulk[i].BUSINESS_PARTNER + "'," +
                                                               "'" + request.chargeBulk[i].REC_PAY_CHARGECODE + "'," +
                                                               "'" + request.chargeBulk[i].REC_PAY_AMT + "'," +
                                                               "'" + REC_PAY_DATE + "'," +
                                                               "'" + request.chargeBulk[i].REMARK + "'," +
                                                               "'" + request.chargeBulk[i].REASON + "'," +
                                                               "'" + status_id + "'," +
                                                               "'" + exception_remarks + "'," +
                                                              "0" +
                                                          ")");
                        exception_remarks = "";



                    }
                    _CMD.Add("update key_master set value=value+1 where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3");
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    List<ChargeBulkProperties> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties>("select  distinct  	EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + id + " and APPROVAL_STATUS=0", DbConnectionHandler.SQLMode.Query, null);
                    if (bulkProperties.Count > 0)
                    {
                        // response.outputMessage = strings;
                        response.bulkProperties = bulkProperties;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }


                    else
                    {

                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {

                    //for (int i = 0; i < request.chargeBulk.Count(); i++)
                    //{
                    //    int status_id = 1;

                    //    if (request.chargeBulk[i].REASON != "")
                    //    {
                    //        if (request.chargeBulk[i].REASON != null && request.chargeBulk[i].REASON != "0")
                    //        {
                    //            int reasonSize = request.chargeBulk[i].REASON.Length;

                    //            if (reasonSize > 500)
                    //            {
                    //                //loanCountReason = 1;
                    //                //loanDataReason = loanDataReason + " , " + request.chargeBulk[i].loanId;
                    //                status_id = 0;
                    //                exception_remarks = "Reason character size should be less than 250";

                    //            }
                    //        }
                    //        else
                    //        {
                    //            status_id = 0;
                    //            exception_remarks = "Reason should not be blank";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "Reason should not be blank";
                    //    }
                    //    if (request.chargeBulk[i].REMARK != "")
                    //    {
                    //        if (request.chargeBulk[i].REMARK != null && request.chargeBulk[i].REMARK != "0")
                    //        {
                    //            int remarksSize = request.chargeBulk[i].REMARK.Length;
                    //            if (remarksSize > 500)
                    //            {
                    //                //loanCountRemarks = 1;
                    //                //loanDataRemarks = loanDataRemarks + " , " + request.chargeBulk[i].loanId;
                    //                status_id = 0;
                    //                exception_remarks = "Remarks character size should be less than 250";

                    //            }

                    //        }
                    //        else
                    //        {
                    //            status_id = 0;
                    //            exception_remarks = "Remarks should not be blank";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "Remarks should not be blank";
                    //    }
                    //    if (request.chargeBulk[i].BUSINESS_PARTNER != "")
                    //    {
                    //        if (request.chargeBulk[i].BUSINESS_PARTNER != null)
                    //        {
                    //            int bussinesspartnerSize = request.chargeBulk[i].BUSINESS_PARTNER.Length;
                    //            if (bussinesspartnerSize > 250)
                    //            {
                    //                //loanCountBussinesspartner = 1;
                    //                //loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                    //                status_id = 0;
                    //                exception_remarks = "BUSINESS PARTNER character size should be less than 250";

                    //            }

                    //        }
                    //        else
                    //        {
                    //            status_id = 0;
                    //            exception_remarks = "BUSINESS PARTNER should not be blank";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "BUSINESS PARTNER should not be blank";
                    //    }

                    //    if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_AMT == 0 || request.chargeBulk[i].REC_PAY_DATE == "")
                    //    {

                    //        status_id = 0;
                    //        string des = null;
                    //        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "")
                    //        {
                    //            des = "Date should not be blank ";
                    //        }
                    //        if (request.chargeBulk[i].REC_PAY_AMT == 0)
                    //        {
                    //            des = "Amount should not be blank ";
                    //        }
                    //        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "" && request.chargeBulk[i].REC_PAY_AMT == 0)
                    //        {
                    //            des = "Date and Amount should not be blank ";
                    //        }
                    //        exception_remarks = des;

                    //    }

                    //    string REC_PAY_DATE; //= Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy"); ;

                    //    if (request.chargeBulk[i].REC_PAY_DATE != null)
                    //    {
                    //        if (request.chargeBulk[i].REC_PAY_DATE != "")
                    //        {
                    //            REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.ToString();


                    //            REC_PAY_DATE = Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy");

                    //        }
                    //        else
                    //        {
                    //            REC_PAY_DATE = "";
                    //        }

                    //    }
                    //    else
                    //    {
                    //        REC_PAY_DATE = "";
                    //    }








                    //}
                    //// _CMD.Add("update key_master set value=value+1 where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3");
                    // int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    // if (result > 0)
                    // {

                    string maker_by = objDbConnectionHandler.GetRecord<string>("select t.enter_by from TBL_CHARGE_BULK_mst t where t.excel_id=" + request.excel_id + "", DbConnectionHandler.SQLMode.Query, null);

                    if (maker_by == request.userId)
                    {
                        response.status.message = "Author and maker should not be same";
                        return response;
                    }

                    if (request.approval_status == 1)
                    {

                        string strings;
                        DynamicParameters param1 = new DynamicParameters();
                        param1.Add("ID", request.excel_id, DbType.Int32, ParameterDirection.Input, 14);
                        param1.Add("user_id", request.userId, DbType.String, ParameterDirection.Input, 20);
                        param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                        objDbConnectionHandler.ExecuteNonQuery("Sp_charge_bulk_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                        strings = param1.Get<string>("OutputMessage").ToString();

                        if (strings != "-1")
                        {
                            string[] custDetails = strings.Split('^');
                            if (custDetails[1] == "1")
                            {
                                List<ChargeBulkProperties> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties>("select    	EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + request.excel_id, DbConnectionHandler.SQLMode.Query, null);
                                // response.outputMessage = strings;
                                response.bulkProperties = bulkProperties;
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
                    else if (request.approval_status == 2)
                    {
                        string query = "update tbl_charge_bulk_dtl set approval_status=2,approved_by='" + request.userId + "',approved_date=sysdate where EXCEL_ID =" + request.excel_id + "";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        List<ChargeBulkProperties> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties>("select    	EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + request.excel_id, DbConnectionHandler.SQLMode.Query, null);
                        // response.outputMessage = strings;
                        response.bulkProperties = bulkProperties;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;

                    }



                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ChargeBulkUpload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;

        }

        public GetUploadeddataResponse GetUploadeddata(GetUploadeddataRequest request)
        {
            GetUploadeddataResponse response = new GetUploadeddataResponse();

            if (request.flag == 1)
            {
                List<GetUploadeddataProperties> data = objDbConnectionHandler.GetRecords<GetUploadeddataProperties>("select distinct m.excel_id, m.excel_name, m.enter_by||'/'||fn_get_userdtl(m.enter_by,'EMPNAME',43)||'/'||m.enter_date enter_by from TBL_CHARGE_BULK_mst m, tbl_charge_bulk_dtl n where m.excel_id = n.excel_id and n.approval_status=0 and n.status_id=1", DbConnectionHandler.SQLMode.Query, null);

                if (data.Count > 0)
                {
                    response.Properties = data;
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "No Data Found!";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            else
            {
                List<GetAllUploadeddataProperties> data = objDbConnectionHandler.GetRecords<GetAllUploadeddataProperties>("select * from tbl_charge_bulk_dtl t where t.excel_id='" + request.excel_id + "'", DbConnectionHandler.SQLMode.Query, null);

                if (data.Count > 0)
                {
                    response.bulkdata = data;
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "No Data Found!";
                    response.status.flag = ProcessStatus.failed;
                }
            }

            return response;
        }

        public ChargeBulkUploadResponse1 ChargeUploadMakerChecker1(ChargeBulkUploadRequest2 request)
        {
            ChargeBulkUploadResponse1 response = new ChargeBulkUploadResponse1();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            string exception_remarks = null;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                if (request.flag == 0)
                {
                    int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("insert into TBL_CHARGE_BULK_mst (EXCEL_ID,FIRM_ID,BRANCH_ID,ENTER_BY,ENTER_DATE,excel_name) values(" + id + "," + request.firmId + "," + request.branchId + ",'" + request.userId + "',sysdate,UPPER('" + request.excelName + "'))");


                    int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_CHARGE_BULK_mst where UPPER(trim(excel_name))=UPPER(trim('" + request.excelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                    if (cnt > 0)
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Same Excel Uploaded";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }

                    decimal cumulative_sum = 0;
                    for (int i = 0; i < request.chargeBulk.Count(); i++)
                    {
                        int status_id = 1;

                        //if (request.chargeBulk[i].loanId != "" && request.chargeBulk[i].subcode != "")
                        //{
                        //    if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //    {
                        //        decimal pending_amount = objDbConnectionHandler.ExecuteScalar<int>("select nvl(sum(decode(x.payble_receivable_ind, 'C', (x.due_amount - x.amount_rcvd), -1 * (x.due_amount - x.amount_rcvd))), 0)charge_pending from loan_charge_detail x where x.LOAN_ID = '" + request.chargeBulk[i].loanId + "' and x.charge_id='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        if (pending_amount < request.chargeBulk[i].REC_PAY_AMT)
                        //        {
                        //            status_id = 0;
                        //            exception_remarks += "Entered amount is greater than pending amount;";
                        //        }

                        //    }
                        //    else
                        //    {
                        //        status_id = 0;
                        //        exception_remarks += "Loan ID should not be blank;";
                        //    }
                        //    // return adhocResponse;
                        //}
                        //else
                        //{
                        //    status_id = 0;
                        //    exception_remarks += "Loan ID should not be blank;";

                        //}

                        int ex_id = objDbConnectionHandler.ExecuteScalar<int>("select count(T.EXCEL_ID) from LMS_TW.TBL_CHARGE_BULK_MST t where t.excel_id='" + id + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (ex_id > 0)
                        {
                            status_id = 0;
                            exception_remarks += "Excel id already exists;";
                        }

                        int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + request.chargeBulk[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);

                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_master t where t.loan_id='" + request.chargeBulk[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                                if (count == 0)
                                {
                                    status_id = 0;
                                    exception_remarks += "Loan ID not exist;";
                                }
                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Loan ID should not be blank;";
                        }
                        // int legalsub = objDbConnectionHandler.ExecuteScalar<int>("select  t.charge_id from  charge_bulk_master t where t.ledger_id=46708 and t.product_id='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                        int sezing = 15;
                        string seiz = Convert.ToString(sezing);
                        int leg = 16;
                        string legal = Convert.ToString(leg);
                        int ledger = objDbConnectionHandler.ExecuteScalar<int>("select t.ledger_id from CHARGE_BULK_MASTER t where t.charge_code='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.product_id='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (request.chargeBulk[i].loanId != "" && request.chargeBulk[i].subcode != "" && ledger == 46708 && request.chargeBulk[i].REC_PAY_CHARGECODE != legal)
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                int maxval = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from subsidary_master t where t.account_no='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);

                                if (maxval <= 0)
                                {
                                    status_id = 0;
                                    exception_remarks += "Sub Code does not exist;";
                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID should not be blank;";
                            }
                        }

                        int ledgerchargemaster = objDbConnectionHandler.ExecuteScalar<int>("select t.ledger_id from charge_master t where t.charge_id='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.product_id='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (request.chargeBulk[i].accNo != ledgerchargemaster)

                        {
                            status_id = 0;
                            exception_remarks += "Ledger id or charge code is incorrect;";
                        }
                        if (ledger == 46708 && request.chargeBulk[i].REC_PAY_CHARGECODE != legal)
                        {
                            if (request.chargeBulk[i].loanId != "" && request.chargeBulk[i].subcode != "")
                            {
                                if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                                {
                                    int chargecode = objDbConnectionHandler.ExecuteScalar<int>("select t.charge_id from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);
                                    string chcode = Convert.ToString(chargecode);
                                    if (chcode != request.chargeBulk[i].REC_PAY_CHARGECODE)
                                    {
                                        status_id = 0;
                                        exception_remarks += "Incorrect charge code or subcode;";
                                    }

                                }
                                else
                                {
                                    status_id = 0;
                                    exception_remarks += "Loan ID should not be blank;";
                                }
                            }
                        }
                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                int count = objDbConnectionHandler.ExecuteScalar<int>("SELECT * FROM adhoc_collection_maker t WHERE t.inputdata LIKE '%Credit%' and t.loanid = '" + request.chargeBulk[i].loanId + "' and t.status = 2", DbConnectionHandler.SQLMode.Query, null);
                                if (count > 0)
                                {
                                    status_id = 0;
                                    exception_remarks += "Approval is pending for this loanid in adhoc receivable;";
                                }
                            }
                        }
                        if (request.chargeBulk[i].REC_PAY_AMT < 0)
                        {
                            status_id = 0;
                            exception_remarks += "Amount cannot be negative;";
                        }
                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                int count = objDbConnectionHandler.ExecuteScalar<int>("SELECT * FROM adhoc_collection_maker t WHERE t.inputdata LIKE '%Debit%' and t.loanid = '" + request.chargeBulk[i].loanId + "' and t.status = 2", DbConnectionHandler.SQLMode.Query, null);
                                if (count > 0)
                                {
                                    status_id = 0;
                                    exception_remarks += "Approval is pending for this loanid in adhoc payable;";
                                }
                            }
                        }

                        if (request.chargeBulk[i].REC_PAY_CHARGECODE == null && request.chargeBulk[i].REC_PAY_CHARGECODE == "0")
                        {
                            status_id = 0;
                            exception_remarks += "chargecode should not be empty;";
                        }


                        string ledgerid = Convert.ToString(request.chargeBulk[i].accNo);

                        if (ledgerid == null && ledgerid == "0")
                        {
                            status_id = 0;
                            exception_remarks += "ledgerid should not be empty;";
                        }


                        //else
                        //{
                        //    if (request.chargeBulk[i].subcode != null && request.chargeBulk[i].subcode != "")
                        //    {
                        //        status_id = 0;
                        //        exception_remarks += "No subcode for seizing;";
                        //    }
                        //}

                        //if (request.chargeBulk[i].accNo == 46708)
                        //{
                        //    if (request.chargeBulk[i].loanId != "" && request.chargeBulk[i].subcode != "")
                        //    {
                        //        if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //        {
                        //            int subcode = objDbConnectionHandler.ExecuteScalar<int>("select t.charge_id from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);
                        //            string chcode = Convert.ToString(subcode);
                        //            if (chcode != request.chargeBulk[i].REC_PAY_CHARGECODE)
                        //            {
                        //                status_id = 0;
                        //                exception_remarks += "Incorrect charge code;";
                        //            }

                        //        }
                        //        else
                        //        {
                        //            status_id = 0;
                        //            exception_remarks += "Loan ID should not be blank;";
                        //        }
                        //    }

                        //}


                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                if (ledger == 46708 && request.chargeBulk[i].REC_PAY_CHARGECODE != legal)
                                {
                                    int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);

                                    if (maxval < request.chargeBulk[i].REC_PAY_AMT)
                                    {
                                        status_id = 0;
                                        exception_remarks += "Maximum Limit Exceeded;";
                                    }
                                }
                                else
                                {
                                    if (request.chargeBulk[i].REC_PAY_CHARGECODE == seiz)
                                    {
                                        int max = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.charge_id=15", DbConnectionHandler.SQLMode.Query, null);
                                        if (max < request.chargeBulk[i].REC_PAY_AMT)
                                        {
                                            status_id = 0;
                                            exception_remarks += "Maximum Limit Exceeded;";
                                        }
                                    }
                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Loan ID should not be blank;";
                        }

                        string loan = request.chargeBulk[i].loanId;
                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                            {
                                //int totalsum = objDbConnectionHandler.ExecuteScalar<int>("select sum(t.rec_pay_amt)from tbl_charge_bulk_dtl t where t.loan_id='" + request.chargeBulk[i].loanId + "' and t.rec_pay_chargecode='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "'", DbConnectionHandler.SQLMode.Query, null);
                                //int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + request.chargeBulk[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                                //int ledger = objDbConnectionHandler.ExecuteScalar<int>("select t.ledger_id from CHARGE_BULK_MASTER t where t.charge_code='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.product_id='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                                int maxlimit = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);
                                int max = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.charge_id=15", DbConnectionHandler.SQLMode.Query, null);


                                //int maxval = objDbConnectionHandler.ExecuteScalar<int>("SELECT MAX(t.cumulative_sum) FROM ( SELECT SUM(t.rec_pay_amt) OVER (PARTITION BY loan_id ORDER BY rowid) AS cumulative_sum FROM TBL_CHARGE_BULK_DTL t WHERE loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.sub_code = '" + request.chargeBulk[i].subcode + "' AND t.excel_id ='" + id + "' ) t", DbConnectionHandler.SQLMode.Query, null);

                                //cumulative_sum = cumulative_sum + request.chargeBulk[i].REC_PAY_AMT;
                                decimal pending_amount = objDbConnectionHandler.ExecuteScalar<int>("SELECT nvl(sum(t.charge_amount),0) charge_amount from loan_charge_detail t where t.loan_id = '" + request.chargeBulk[i].loanId + "' and t.charge_id='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.charge_date>'28/May/2024'", DbConnectionHandler.SQLMode.Query, null);
                                decimal totamount = pending_amount + request.chargeBulk[i].REC_PAY_AMT;
                                if (ledger == 46708 && request.chargeBulk[i].REC_PAY_CHARGECODE != legal)
                                {
                                    if (totamount > maxlimit)
                                    {

                                        status_id = 0;
                                        exception_remarks += "Entered amount is greater than pending amount;";
                                    }
                                }
                                else
                                {
                                    if (request.chargeBulk[i].REC_PAY_CHARGECODE == seiz)
                                    {
                                        if (totamount > max)
                                        {
                                            status_id = 0;
                                            exception_remarks += "Entered amount is greater than pending amount;";
                                        }
                                    }
                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Loan ID should not be blank;";
                        }

                        //if (request.chargeBulk[i].loanId != "")
                        //{
                        //    if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //    {
                        //        //int totalsum = objDbConnectionHandler.ExecuteScalar<int>("select sum(t.rec_pay_amt)from tbl_charge_bulk_dtl t where t.loan_id='" + request.chargeBulk[i].loanId + "' and t.rec_pay_chargecode='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        //int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + request.chargeBulk[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        //int ledger = objDbConnectionHandler.ExecuteScalar<int>("select t.ledger_id from CHARGE_BULK_MASTER t where t.charge_code='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.product_id='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        int maxlimit = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        int max = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.charge_id=15", DbConnectionHandler.SQLMode.Query, null);

                        //        //int maxval = objDbConnectionHandler.ExecuteScalar<int>("SELECT MAX(t.cumulative_sum) FROM ( SELECT SUM(t.rec_pay_amt) OVER (PARTITION BY loan_id ORDER BY rowid) AS cumulative_sum FROM TBL_CHARGE_BULK_DTL t WHERE loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.sub_code = '" + request.chargeBulk[i].subcode + "' AND t.excel_id ='" + id + "' ) t", DbConnectionHandler.SQLMode.Query, null);

                        //        //cumulative_sum = cumulative_sum + request.chargeBulk[i].REC_PAY_AMT;
                        //        decimal pending_amount_requested = objDbConnectionHandler.ExecuteScalar<int>("SELECT sum(t.rec_pay_amt)charge_amount from tbl_charge_bulk_dtl t where t.loan_id ='" + request.chargeBulk[i].loanId + "' and t.rec_pay_chargecode='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.approval_status=0 and t.status_id=1", DbConnectionHandler.SQLMode.Query, null);
                        //        if (request.chargeBulk[i].REC_PAY_CHARGECODE != seiz)
                        //        {
                        //            if (pending_amount_requested > maxlimit)
                        //            {

                        //                status_id = 0;
                        //                exception_remarks += "Entered amount is greater than pending amount requested;";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (pending_amount_requested > max)
                        //            {
                        //                status_id = 0;
                        //                exception_remarks += "Entered amount is greater than pending amount requested;";
                        //            }
                        //        }

                        //    }
                        //    else
                        //    {
                        //        status_id = 0;
                        //        exception_remarks += "Loan ID should not be blank;";
                        //    }
                        //}
                        //else
                        //{
                        //    status_id = 0;
                        //    exception_remarks += "Loan ID should not be blank;";
                        //}
                        if (request.chargeBulk[i].accType != null)
                        {
                            if (request.chargeBulk[i].accType != "RECEIVABLE" && request.chargeBulk[i].accType != "PAYABLE")
                            {

                                status_id = 0;
                                exception_remarks += "Account type is incorrect;";


                            }

                        }

                        if (request.chargeBulk[i].REC_PAY_DATE != null)
                        {
                            if (request.chargeBulk[i].REC_PAY_DATE != "")
                            {
                                string Date = Convert.ToString(DateTime.Now.Date);
                                string d = objDbConnectionHandler.GetRecord<string>("select to_char(sysdate,'dd-mm-yyyy') from dual", DbConnectionHandler.SQLMode.Query, null);

                                if (request.chargeBulk[i].REC_PAY_DATE != d)
                                {
                                    status_id = 0;
                                    exception_remarks += "Entered date is not valid;";
                                }
                            }
                        }
                        if (request.chargeBulk[i].loanId != "")
                        {
                            int cntln = objDbConnectionHandler.ExecuteScalar<int>("select count(t.loan_id) from tbl_charge_bulk_dtl t where t.loan_id='" + request.chargeBulk[i].loanId + "' and t.approval_status=0 and t.status_id=1 and t.rec_pay_date>'28/May/2024'", DbConnectionHandler.SQLMode.Query, null);
                            if (cntln > 0)
                            {
                                status_id = 0;
                                exception_remarks += "Approval is pending for this loanid;";
                            }
                        }



                        //if (request.chargeBulk[i].loanId != "" && request.chargeBulk[i].subcode != "")
                        //{
                        //    if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //    {
                        //        int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.rec_pay_amt, sum(t.rec_pay_amt) over(order by rowid) as cumulative_sum from TBL_CHARGE_BULK_DTL t where loan_id = '" + request.chargeBulk[i].loanId + "' and t.rec_pay_chargecode ='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.sub_code ='" + request.chargeBulk[i].subcode + "' and t.excel_id = '"+id+"'", DbConnectionHandler.SQLMode.Query, null);
                        //        if (maxval < request.chargeBulk[i].REC_PAY_AMT)
                        //        {
                        //            status_id = 0;
                        //            exception_remarks += "Maximum Limit Exceeded;";
                        //        }

                        //    }
                        //    else
                        //    {
                        //        status_id = 0;
                        //        exception_remarks += "Loan ID should not be blank;";
                        //    }
                        //}
                        //else
                        //{
                        //    status_id = 0;
                        //    exception_remarks += "Loan ID should not be blank;";
                        //}




                        //if (request.chargeBulk[i].loanId != "")
                        //{
                        //    if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //    {
                        //        int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from charge_bulk_master t where t.product_id in (42,44,46,43,45) and t.ledger_id='" + request.chargeBulk[i].ledger + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        if (maxval > request.chargeBulk[i].REC_PAY_AMT)
                        //        {
                        //            status_id = 0;
                        //            exception_remarks = "Maximum Limit Exceeded";
                        //        }

                        //    }
                        //    else
                        //    {
                        //        status_id = 0;
                        //        exception_remarks = "Loan ID should not be blank";
                        //    }
                        //}

                        //if (request.chargeBulk[i].loanId != "")
                        //{
                        //    if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //    {
                        //        int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from charge_bulk_master t where t.product_id not in (42,43,44,45,46) and t.ledger_id='" + request.chargeBulk[i].ledger + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        if (maxval > request.chargeBulk[i].REC_PAY_AMT)
                        //        {
                        //            status_id = 0;
                        //            exception_remarks = "Maximum Limit Exceeded";
                        //        }

                        //    }
                        //    else
                        //    {
                        //        status_id = 0;
                        //        exception_remarks = "Loan ID should not be blank";
                        //    }
                        //}
                        int blocked_chrg = objDbConnectionHandler.ExecuteScalar<int>("select count(t.charge_id) from CHARGE_BULK_bloched_cg t where t.charge_id='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' ", DbConnectionHandler.SQLMode.Query, null);

                        if (request.chargeBulk[i].REC_PAY_CHARGECODE != "")
                        {
                            if (request.chargeBulk[i].REC_PAY_CHARGECODE != null)
                            {
                                if (blocked_chrg > 0)
                                {

                                    status_id = 0;
                                    exception_remarks += "This charge code is blocked through bulk upload;";
                                }


                            }

                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "charge code should not be blank;";
                        }





                        if (request.chargeBulk[i].REASON != "")
                        {
                            if (request.chargeBulk[i].REASON != null && request.chargeBulk[i].REASON != "0")
                            {
                                int reasonSize = request.chargeBulk[i].REASON.Length;

                                if (reasonSize > 500)
                                {
                                    //loanCountReason = 1;
                                    //loanDataReason = loanDataReason + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    exception_remarks += "Reason character size should be less than 250;";

                                }
                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Reason should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Reason should not be blank;";
                        }
                        if (request.chargeBulk[i].REMARK != "")
                        {
                            if (request.chargeBulk[i].REMARK != null && request.chargeBulk[i].REMARK != "0")
                            {
                                int remarksSize = request.chargeBulk[i].REMARK.Length;
                                if (remarksSize > 500)
                                {
                                    //loanCountRemarks = 1;
                                    //loanDataRemarks = loanDataRemarks + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    exception_remarks += "Remarks character size should be less than 250;";

                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Remarks should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Remarks should not be blank;";
                        }
                        if (request.chargeBulk[i].BUSINESS_PARTNER != "")
                        {
                            if (request.chargeBulk[i].BUSINESS_PARTNER != null)
                            {
                                int bussinesspartnerSize = request.chargeBulk[i].BUSINESS_PARTNER.Length;
                                if (bussinesspartnerSize > 250)
                                {
                                    //loanCountBussinesspartner = 1;
                                    //loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    exception_remarks += "BUSINESS PARTNER character size should be less than 250;";

                                }

                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "BUSINESS PARTNER should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "BUSINESS PARTNER should not be blank;";
                        }

                        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_AMT == 0 || request.chargeBulk[i].REC_PAY_DATE == "")
                        {

                            status_id = 0;
                            string des = null;
                            if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "")
                            {
                                des = "Date should not be blank ;";
                            }
                            if (request.chargeBulk[i].REC_PAY_AMT == 0)
                            {
                                des = "Amount should not be blank; ";
                            }
                            if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "" && request.chargeBulk[i].REC_PAY_AMT == 0)
                            {
                                des = "Date and Amount should not be blank;";
                            }
                            exception_remarks += des;

                        }

                        string REC_PAY_DATE; //= Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy"); ;

                        if (request.chargeBulk[i].REC_PAY_DATE != null)
                        {
                            if (request.chargeBulk[i].REC_PAY_DATE != "")
                            {
                                REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.ToString();


                                //REC_PAY_DATE = Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy");

                            }
                            else
                            {
                                REC_PAY_DATE = "";
                            }

                        }
                        else
                        {
                            REC_PAY_DATE = "";
                        }
                        _CMD.Add("insert into tbl_charge_bulk_dtl(EXCEL_ID," +
                                                               "firm_id," +
                                                               "branch_id," +
                                                               "Cust_Id," +
                                                               "Loan_Id," +
                                                               "account_no," +
                                                               "account_type," +
                                                               "Collection_amount," +
                                                               "enter_by," +
                                                               "enter_date," +
                                                               "RECORD_NUMBER," +
                                                               "BUSINESS_PARTNER," +
                                                               "REC_PAY_CHARGECODE," +
                                                               "REC_PAY_AMT," +
                                                               "REC_PAY_DATE," +
                                                               "REMARK," +
                                                               "REASON, " +
                                                               "STATUS_ID," +
                                                               "EXCEPTION_REMARKS," +
                                                               "APPROVAL_STATUS," +
                                                               "sub_code)" +
                                                        "values(" + id + "," +
                                                               "" + request.firmId + "," +
                                                               "" + request.branchId + "," +
                                                               "'" + request.chargeBulk[i].custId + "'," +
                                                               "'" + request.chargeBulk[i].loanId + "'," +
                                                               "" + request.chargeBulk[i].accNo + "," +
                                                               "'" + request.chargeBulk[i].accType.ToUpper() + "'," +
                                                               "" + request.chargeBulk[i].REC_PAY_AMT + "," +
                                                               "'" + request.userId + "'," +
                                                               "sysdate,'" +
                                                               request.chargeBulk[i].RECORD_NUMBER + "'," +
                                                               "'" + request.chargeBulk[i].BUSINESS_PARTNER + "'," +
                                                               "'" + request.chargeBulk[i].REC_PAY_CHARGECODE + "'," +
                                                               "'" + request.chargeBulk[i].REC_PAY_AMT + "'," +
                                                               "'" + REC_PAY_DATE + "'," +
                                                               "'" + request.chargeBulk[i].REMARK + "'," +
                                                               "'" + request.chargeBulk[i].REASON + "'," +
                                                               "'" + status_id + "'," +
                                                               "'" + exception_remarks + "'," +
                                                              "0" + "," +
                                                              "'" + request.chargeBulk[i].subcode + "'" +
                                                          ")");
                        exception_remarks = "";

                        //if (request.chargeBulk[i].loanId != "" && request.chargeBulk[i].subcode != "")
                        //{
                        //    if (request.chargeBulk[i].loanId != null && request.chargeBulk[i].loanId != "0")
                        //    {
                        //        int maxlimit = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);
                        //        int maxval = objDbConnectionHandler.ExecuteScalar<int>("select sum(t.rec_pay_amt) over(order by rowid) as cumulative_sum from TBL_CHARGE_BULK_DTL t where loan_id = '" + request.chargeBulk[i].loanId + "' and t.rec_pay_chargecode ='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.sub_code ='" + request.chargeBulk[i].subcode + "'order by cumulative_sum desc", DbConnectionHandler.SQLMode.Query, null);
                        //        if (maxval > maxlimit)
                        //        {
                        //            status_id = 0;
                        //            exception_remarks += "Maximum Limit Exceeded;";
                        //        }


                        //    }
                        //    else
                        //    {
                        //        status_id = 0;
                        //        exception_remarks += "Loan ID should not be blank;";
                        //    }
                        //}
                        //else
                        //{
                        //    status_id = 0;
                        //    exception_remarks += "Loan ID should not be blank;";
                        //}




                    }
                    _CMD.Add("update key_master set value=value+1 where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3");
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    //decimal cumulative_sum = 0;

                    for (int i = 0; i < request.chargeBulk.Count(); i++)
                    {
                        int status_id = 1;
                        // int result2 = objDbConnectionHandler.ExecuteNonQuery("update tbl_charge_bulk_dtl t set t.rec_pay_date=sysdate where loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.excel_id ='" + id + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (request.chargeBulk[i].loanId != "")
                        {
                            if (request.chargeBulk[i].loanId != null)
                            {
                                int s = 15;
                                string se = Convert.ToString(s);
                                int l = 16;
                                string legal = Convert.ToString(l);
                                int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + request.chargeBulk[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                                int ledger = objDbConnectionHandler.ExecuteScalar<int>("select t.ledger_id from CHARGE_BULK_MASTER t where t.charge_code='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.product_id='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                                int maxlimit = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + "'", DbConnectionHandler.SQLMode.Query, null);

                                int max = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + ledger + "'and t.product_id='" + prod + "'and t.charge_id=15", DbConnectionHandler.SQLMode.Query, null);
                                //int maxval = objDbConnectionHandler.ExecuteScalar<int>("SELECT (cumulative_sum) FROM (select sum(t.rec_pay_amt) over(order by rowid) as cumulative_sum from TBL_CHARGE_BULK_DTL t where loan_id = '" + request.chargeBulk[i].loanId + "' and t.rec_pay_chargecode ='" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' and t.sub_code ='" + request.chargeBulk[i].subcode + "' and t.excel_id='"+id+ "')subquery", DbConnectionHandler.SQLMode.Query, null);
                                //cumulative_sum = cumulative_sum + request.chargeBulk[i].REC_PAY_AMT;

                                if (ledger == 46708 && request.chargeBulk[i].REC_PAY_CHARGECODE != legal)
                                {
                                    int maxval = objDbConnectionHandler.ExecuteScalar<int>("SELECT MAX(t.cumulative_sum) FROM ( SELECT SUM(t.rec_pay_amt) OVER (PARTITION BY loan_id ORDER BY rowid) AS cumulative_sum FROM TBL_CHARGE_BULK_DTL t WHERE loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.sub_code = '" + request.chargeBulk[i].subcode + "' AND t.excel_id ='" + id + "' ) t", DbConnectionHandler.SQLMode.Query, null);
                                    if (maxval > maxlimit)
                                    {
                                        status_id = 0;
                                        int c = objDbConnectionHandler.ExecuteScalar<int>("SELECT * FROM tbl_charge_bulk_dtl t WHERE loan_id ='" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.excel_id = '" + id + "' AND t.exception_remarks LIKE '%Cumulative%' ", DbConnectionHandler.SQLMode.Query, null);
                                        if (c == 0)
                                        {
                                            exception_remarks = "Cumulative sum Exceeded";
                                            int result1 = objDbConnectionHandler.ExecuteNonQuery("update tbl_charge_bulk_dtl t set t.status_id=0,t.exception_remarks=t.exception_remarks|| '" + exception_remarks + "' where loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.excel_id ='" + id + "'", DbConnectionHandler.SQLMode.Query, null);
                                        }

                                    }
                                }
                                else
                                {
                                    if (request.chargeBulk[i].REC_PAY_CHARGECODE == se)
                                    {
                                        int maxv = objDbConnectionHandler.ExecuteScalar<int>("SELECT MAX(t.cumulative_sum) FROM ( SELECT SUM(t.rec_pay_amt) OVER (PARTITION BY loan_id ORDER BY rowid) AS cumulative_sum FROM TBL_CHARGE_BULK_DTL t WHERE loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.excel_id ='" + id + "' ) t", DbConnectionHandler.SQLMode.Query, null);
                                        if (maxv > max)
                                        {
                                            status_id = 0;
                                            int c = objDbConnectionHandler.ExecuteScalar<int>("SELECT * FROM tbl_charge_bulk_dtl t WHERE loan_id ='" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.excel_id = '" + id + "' AND t.exception_remarks LIKE '%Cumulative%' ", DbConnectionHandler.SQLMode.Query, null);
                                            if (c == 0)
                                            {

                                                exception_remarks += "Cumulative sum Exceeded;";
                                                int result1 = objDbConnectionHandler.ExecuteNonQuery("update tbl_charge_bulk_dtl t set t.status_id=0,t.exception_remarks=t.exception_remarks|| '" + exception_remarks + "' where loan_id = '" + request.chargeBulk[i].loanId + "' AND t.rec_pay_chargecode = '" + request.chargeBulk[i].REC_PAY_CHARGECODE + "' AND t.excel_id ='" + id + "'", DbConnectionHandler.SQLMode.Query, null);
                                            }
                                        }
                                    }
                                }



                            }
                            else
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID should not be blank;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Loan ID should not be blank;";
                        }
                    }

                    List<ChargeBulkProperties1> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties1>("select EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID,sub_code	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + id + " and APPROVAL_STATUS=0", DbConnectionHandler.SQLMode.Query, null);
                    if (bulkProperties.Count > 0)
                    {
                        // response.outputMessage = strings;
                        response.bulkProperties = bulkProperties;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }


                    else
                    {

                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {

                    //for (int i = 0; i < request.chargeBulk.Count(); i++)
                    //{
                    //    int status_id = 1;

                    //    if (request.chargeBulk[i].REASON != "")
                    //    {
                    //        if (request.chargeBulk[i].REASON != null && request.chargeBulk[i].REASON != "0")
                    //        {
                    //            int reasonSize = request.chargeBulk[i].REASON.Length;

                    //            if (reasonSize > 500)
                    //            {
                    //                //loanCountReason = 1;
                    //                //loanDataReason = loanDataReason + " , " + request.chargeBulk[i].loanId;
                    //                status_id = 0;
                    //                exception_remarks = "Reason character size should be less than 250";

                    //            }
                    //        }
                    //        else
                    //        {
                    //            status_id = 0;
                    //            exception_remarks = "Reason should not be blank";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "Reason should not be blank";
                    //    }
                    //    if (request.chargeBulk[i].REMARK != "")
                    //    {
                    //        if (request.chargeBulk[i].REMARK != null && request.chargeBulk[i].REMARK != "0")
                    //        {
                    //            int remarksSize = request.chargeBulk[i].REMARK.Length;
                    //            if (remarksSize > 500)
                    //            {
                    //                //loanCountRemarks = 1;
                    //                //loanDataRemarks = loanDataRemarks + " , " + request.chargeBulk[i].loanId;
                    //                status_id = 0;
                    //                exception_remarks = "Remarks character size should be less than 250";

                    //            }

                    //        }
                    //        else
                    //        {
                    //            status_id = 0;
                    //            exception_remarks = "Remarks should not be blank";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "Remarks should not be blank";
                    //    }
                    //    if (request.chargeBulk[i].BUSINESS_PARTNER != "")
                    //    {
                    //        if (request.chargeBulk[i].BUSINESS_PARTNER != null)
                    //        {
                    //            int bussinesspartnerSize = request.chargeBulk[i].BUSINESS_PARTNER.Length;
                    //            if (bussinesspartnerSize > 250)
                    //            {
                    //                //loanCountBussinesspartner = 1;
                    //                //loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                    //                status_id = 0;
                    //                exception_remarks = "BUSINESS PARTNER character size should be less than 250";

                    //            }

                    //        }
                    //        else
                    //        {
                    //            status_id = 0;
                    //            exception_remarks = "BUSINESS PARTNER should not be blank";
                    //        }
                    //    }
                    //    else
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "BUSINESS PARTNER should not be blank";
                    //    }

                    //    if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_AMT == 0 || request.chargeBulk[i].REC_PAY_DATE == "")
                    //    {

                    //        status_id = 0;
                    //        string des = null;
                    //        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "")
                    //        {
                    //            des = "Date should not be blank ";
                    //        }
                    //        if (request.chargeBulk[i].REC_PAY_AMT == 0)
                    //        {
                    //            des = "Amount should not be blank ";
                    //        }
                    //        if (request.chargeBulk[i].REC_PAY_DATE == null || request.chargeBulk[i].REC_PAY_DATE == "" && request.chargeBulk[i].REC_PAY_AMT == 0)
                    //        {
                    //            des = "Date and Amount should not be blank ";
                    //        }
                    //        exception_remarks = des;

                    //    }

                    //    string REC_PAY_DATE; //= Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy"); ;

                    //    if (request.chargeBulk[i].REC_PAY_DATE != null)
                    //    {
                    //        if (request.chargeBulk[i].REC_PAY_DATE != "")
                    //        {
                    //            REC_PAY_DATE = request.chargeBulk[i].REC_PAY_DATE.ToString();


                    //            REC_PAY_DATE = Convert.ToDateTime(request.chargeBulk[i].REC_PAY_DATE).ToString("dd/MM/yyyy");

                    //        }
                    //        else
                    //        {
                    //            REC_PAY_DATE = "";
                    //        }

                    //    }
                    //    else
                    //    {
                    //        REC_PAY_DATE = "";
                    //    }








                    //}
                    //// _CMD.Add("update key_master set value=value+1 where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3");
                    // int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    // if (result > 0)
                    // {

                    string maker_by = objDbConnectionHandler.GetRecord<string>("select t.enter_by from TBL_CHARGE_BULK_mst t where t.excel_id=" + request.excel_id + "", DbConnectionHandler.SQLMode.Query, null);

                    if (maker_by == request.userId)
                    {
                        response.status.message = "Author and maker should not be same";
                        return response;
                    }

                    if (request.approval_status == 1)
                    {

                        string strings;
                        DynamicParameters param1 = new DynamicParameters();
                        param1.Add("ID", request.excel_id, DbType.Int32, ParameterDirection.Input, 14);
                        param1.Add("user_id", request.userId, DbType.String, ParameterDirection.Input, 20);
                        param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                        objDbConnectionHandler.ExecuteNonQuery("Sp_charge_bulk_Collection_1", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                        strings = param1.Get<string>("OutputMessage").ToString();

                        //if (strings != "-1")
                        //{
                        //    string[] custDetails = strings.Split('^');
                        //    if (custDetails[1] == "1")
                        //    {
                        List<ChargeBulkProperties1> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties1>("select    	EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + request.excel_id, DbConnectionHandler.SQLMode.Query, null);
                        //        // response.outputMessage = strings;
                        response.bulkProperties = bulkProperties;
                        //        response.status.code = APIStatus.success;
                        response.status.message = param1.Get<string>("OutputMessage");
                        //        response.status.flag = ProcessStatus.success;
                        //    }

                        //    else
                        //    {

                        //        response.status.code = APIStatus.exception;
                        //        response.status.message = custDetails[0];
                        //        response.status.flag = ProcessStatus.failed;
                        //    }
                        //}
                    }
                    if (request.approval_status == 2)
                    {
                        string query = "update tbl_charge_bulk_dtl set approval_status=2,approved_by='" + request.userId + "',approved_date=sysdate where EXCEL_ID =" + request.excel_id + "";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        List<ChargeBulkProperties1> bulkProperties = objDbConnectionHandler.GetRecords<ChargeBulkProperties1>("select  EXCEL_ID,FIRM_ID,BRANCH_ID,CUST_ID,	LOAN_ID,ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID,sub_code	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + request.excel_id, DbConnectionHandler.SQLMode.Query, null);
                        // response.outputMessage = strings;
                        response.bulkProperties = bulkProperties;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;

                    }



                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ChargeBulkUpload","",ex.InnerException.Message.ToString(), null);
               // string innerExceptionMessage = ex.InnerException != null ? ex.InnerException.Message : string.Empty;
                //string errorcode = objDbConnectionHandler.InsertErrorLog("ChargeBulkUploadnew", request.ToString(), innerExceptionMessage, null);
               // string errorcode = objDbConnectionHandler.InsertErrorLog("Alert Mail", "", ex.InnerException.Message.ToString(), null);

            }
            return response;

        }
    }
}

