using APIBaseClassLibrary.V1;
using APIBaseClassLibrary.V1.BLL;
using APIBaseClassLibrary.V1.Models.Request;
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
    public class CibilSmsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public CibilSmsResponse CibilSms(CibilSmsRequest request)
        {
            CibilSmsResponse Response = new CibilSmsResponse();

            try
            {
                string QUERY = "select count(*) submission_date from tbl_cibil_sms t where extract(month from t.submission_date) = extract(month from sysdate) and extract(year from t.submission_date) = extract(year from sysdate)";
                int submission_date = objDbConnectionHandler.GetRecord<int>(QUERY, DbConnectionHandler.SQLMode.Query, null);
                if (submission_date == 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Data not submitted yet";
                    Response.status.flag = ProcessStatus.failed;
                    return Response;
                }
                else
                {
                    string Query = "select t.no_of_days_past_due from dummycibil_data t where t.no_of_days_past_due > 0";
                    Response.lst5 = objDbConnectionHandler.GetRecords<CibilSms5Properties>(Query, DbConnectionHandler.SQLMode.Query, null);
                    if (Response.lst5.Count > 0)
                    {

                        string query11 = "select count(*) status from lms_tw.dummycibil_data t where (t.status =0 or t.status is null)";
                        int status = objDbConnectionHandler.GetRecord<int>(query11, DbConnectionHandler.SQLMode.Query, null);
                        //string query22 = "select count(*) status from lms_tw.dummycibil_data t where t.status =0";
                        //int failedstatus = objDbConnectionHandler.GetRecord<int>(query22, DbConnectionHandler.SQLMode.Query, null);
                        //if (failedstatus > 0)
                        //{
                        //    string query = "select t.new_account_no loan_id,t.cust_id,t.consumer_name,t.mobile from dummycibil_data t where t.no_of_days_past_due between 1 and 30  and t.status =0";
                        //    string query = "select lm.loan_id new_account_no, c.primary_phone mobile from lms_tw.loan_master lm, lms_tw.customer c where lm.customer_id = c.cust_id and lm.loan_id in (select distinct t.new_account_no from lms_tw.dummycibil_data t where t.no_of_days_past_due > 0  and t.status =0)";
                        //    Response.lst1 = objDbConnectionHandler.GetRecords<CibilSmsProperties1>(query, DbConnectionHandler.SQLMode.Query, null);
                        //    foreach (var item in Response.lst1)
                        //    {
                        //        string loanId = item.new_account_no;
                        //        if (loanId.Length > 10)
                        //        {
                        //            loanId = loanId.Substring(loanId.Length - 6);
                        //        }
                        //        else if (loanId.Length < 10)
                        //        {
                        //            loanId = loanId.Substring(loanId.Length - 5);
                        //        }
                        //        string smsContent = $"Dear Customer,Pl note that there is default in your loan account {loanId} which is reported to CICs.It may affect your credit score.Manappuram Finance Ltd";

                        //        string smsContent = "Dear Customer,Pl note that there is default in your loan account " + loanId + " which is reported to CICs.It may affect your credit score.Manappuram Finance Ltd";
                        //        string smsContent = "Dear Customer,Pl note that there is default in your loan account <Loan No> which is reported to CICs.It may affect your credit score.Manappuram Finance Ltd";

                        //        string smsContent = "Dear Customer note that there is default in your loan account " + loanId + " which is reported to CICs.It may affect your credit score.Manappuram Finance Ltd";
                        //        sendSMS(item.mobile, smsContent, item.new_account_no, request.submission_date, request.enter_by, request.enter_date);
                        //        string query7 = "update dummycibil_data t set t.status = 1 where t.new_account_no='" + item.new_account_no + "'";
                        //        int status = objDbConnectionHandler.ExecuteNonQuery(query7, DbConnectionHandler.SQLMode.Query, null);



                        //    }
                        //    Response.status.message = "Mail and SMS sent";
                        //    Response.status.code = APIStatus.success;
                        //    Response.status.message = "Mail and SMS sent to authority";
                        //    Response.status.flag = ProcessStatus.success;
                        //    return Response;
                        //}
                        if (status > 0)
                        {
                            string query = "select t.loan_id,t.cust_id,t.consumer_name,t.mobile,t.submission_date,t.enter_by,t.enter_date from tbl_cibil_sms t where (t.status =0 or t.status is null)";

                            //string query1 = "select lm.loan_id new_account_no, c.primary_phone mobile from lms_tw.loan_master lm, lms_tw.customer c where lm.customer_id = c.cust_id and lm.loan_id in (select distinct t.new_account_no from lms_tw.dummycibil_data t where t.no_of_days_past_due > 0 AND (t.status = 0 OR t.status IS NULL))";

                            Response.lst1 = objDbConnectionHandler.GetRecords<CibilSmsProperties1>(query, DbConnectionHandler.SQLMode.Query, null);
                            foreach (var item in Response.lst1)
                            {
                                string loanId = item.loan_id;
                                if (loanId.Length > 10)
                                {
                                    loanId = loanId.Substring(loanId.Length - 12);
                                }
                                else
                                {
                                    loanId = item.loan_id;
                                }
                                
                                string smsContent = "Dear Customer note that there is default in your loan account " + loanId + " which is reported to CICs.It may affect your credit score.Manappuram Finance Ltd";
                                sendSMS(item.mobile, smsContent, item.loan_id, item.submission_date, item.enter_by, item.enter_date);
                                //string query7 = "update dummycibil_data t set t.status = 1 where t.new_account_no='"+ item.new_account_no + "'";
                                // int status = objDbConnectionHandler.ExecuteNonQuery(query7, DbConnectionHandler.SQLMode.Query, null);
                                //sendSMS("8943985551", smsContent, item.loan_id, item.submission_date, item.enter_by, item.enter_date);



                            }
                            Response.status.message = "Mail and SMS sent";
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Mail and SMS sent to authority";
                            Response.status.flag = ProcessStatus.success;
                        }
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found ";
                        Response.status.flag = ProcessStatus.failed;

                    }
                }
             }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CibilSms/CibilSms", null, ex.Message.ToString(), null);

            }
            return Response;
        }
        void sendSMS(string mobileNo, string message, string loanid, string submission_date, string enter_by, string enter_date)
        {
            try
            {
                ApiBaseBLL baseclassobj = new ApiBaseBLL();

                SendSmsRequest request = new SendSmsRequest();
                CibilSmsRequest request1 = new CibilSmsRequest();
                request.clientID = 3;
                request.messageType = 1;
                //request.code = "039747";
                request.receipientNo = mobileNo;
                request.message = message;
                //SendSmsResponse sMSApiResponse = baseclassobj.InvokePostHttpClient<SendSmsResponse, SendSmsRequest>(request,"https://macserv.mactech.net.in/SMSAPI/api/v1/sendMessage");
                //baseclassobj.SendSMS(request);
                SMS sd = new SMS();
                if (mobileNo == null)
                {
                    DateTime sysdate = DateTime.Today;
                    string formattedSysdate = sysdate.ToString("dd-MM-yyyy");
                    string query12 = "select count(*) from lms_tw.smsinsert_log t where t.loan_id = '" + loanid + "' and t.mobile_no is null and EXTRACT(MONTH FROM t.submission_date) = EXTRACT(MONTH FROM SYSDATE) AND EXTRACT(YEAR FROM t.submission_date) = EXTRACT(YEAR FROM SYSDATE) ";
                    int count = objDbConnectionHandler.GetRecord<int>(query12, DbConnectionHandler.SQLMode.Query, null);
                    if (count == 0)
                    {
                        string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception,sms_type,submission_date,enter_date,enter_by) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,'Failed','Mobile number is not valid','Cibil Default',to_date('" + formattedSysdate + "','dd-mm-yyyy'),sysdate,'" + enter_by + "')";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    }
                    else
                    {
                        string Query7 = "update dummycibil_data t set t.status = 0 where t.new_account_no='" + loanid + "'";
                        int status = objDbConnectionHandler.ExecuteNonQuery(Query7, DbConnectionHandler.SQLMode.Query, null);
                        string query17 = "update TBL_CIBIL_SMS t set t.status = 0 where t.loan_id='" + loanid + "'";
                        int Status = objDbConnectionHandler.ExecuteNonQuery(query17, DbConnectionHandler.SQLMode.Query, null);
                    }
                }
                else
                {


                    string response = sd.SendSMS(1, mobileNo, message, 1, "039747");

                    if (response == "Success")
                    {
                        DateTime sysdate = DateTime.Today;
                        string formattedSysdate = sysdate.ToString("dd-MM-yyyy");
                        string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,sms_type,submission_date,enter_date,enter_by) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,'" + response + "','Cibil Default',to_date('" + formattedSysdate + "','dd-mm-yyyy'),sysdate,'" + enter_by + "')";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                        string query7 = "update dummycibil_data t set t.status = 1 where t.new_account_no='" + loanid + "'";
                        int status = objDbConnectionHandler.ExecuteNonQuery(query7, DbConnectionHandler.SQLMode.Query, null);
                        string query17 = "update TBL_CIBIL_SMS t set t.status = 1 where t.loan_id='" + loanid + "'";
                        int Status = objDbConnectionHandler.ExecuteNonQuery(query17, DbConnectionHandler.SQLMode.Query, null);

                    }
                    else
                    {
                        DateTime sysdate = DateTime.Today;
                        string formattedSysdate = sysdate.ToString("dd-MM-yyyy");
                        string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception,sms_type,submission_date,enter_date,enter_by) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,'Failed','" + response + "','Cibil Default',to_date('" + formattedSysdate + "','dd-mm-yyyy'),sysdate,'" + enter_by + "')";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                        string Query7 = "update dummycibil_data t set t.status = 0 where t.new_account_no='" + loanid + "'";
                        int status = objDbConnectionHandler.ExecuteNonQuery(Query7, DbConnectionHandler.SQLMode.Query, null);

                    }
                }

            }
            catch (Exception ex)
            {
                
                string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,Exception,'" + ex.InnerException.Message + "')";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                string query7 = "update dummycibil_data t set t.status = 0 where t.new_account_no='" + loanid + "'";
                int status = objDbConnectionHandler.ExecuteNonQuery(query7, DbConnectionHandler.SQLMode.Query, null);
                string errorcode = objDbConnectionHandler.InsertErrorLog("CibilSms/CibilSms", null, ex.Message.ToString(), null);


            }

        }


public LoanCountResponse LoanCount(LoanCountRequest request)
        {
            LoanCountResponse Response = new LoanCountResponse();

            try
            {

                string query = "select count(*) loan_id from lms_tw.loan_master lm where lm.loan_id in (select distinct t.new_account_no from lms_tw.dummycibil_data t where t.no_of_days_past_due > 0 and t.status is null or t.status =0)";
                Response.LoanCountList = objDbConnectionHandler.GetRecords<LoanCountProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                
                 
                
            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }



        public SearchResponse Search(SearchRequest request)
        {
            SearchResponse Response = new SearchResponse();

            try
            {
                string query1 = "select count(*) status from lms_tw.dummycibil_data t where (t.status =0 or t.status is null)";
                int status = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                //string query2 = "select count(*) status from dummycibil_data t where t.status =0";
                //int failedstatus = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                //if (failedstatus > 0)
                //{
                //    // string query = "select t.new_account_no loan_id,t.cust_id,t.consumer_name,t.mobile from dummycibil_data t where t.no_of_days_past_due between 1 and 30  and t.status =0";
                //    string query = "select lm.loan_id, lm.customer_id cust_id, c.primary_phone mobile,lm.customer_name consumer_name from lms_tw.loan_master lm, lms_tw.customer c where lm.customer_id = c.cust_id and lm.loan_id in (select distinct t.new_account_no from lms_tw.dummycibil_data t where t.no_of_days_past_due > 0  and t.status =0)";
                //    Response.lst = objDbConnectionHandler.GetRecords<CibilSmsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //    Response.status.code = APIStatus.success;
                //    Response.status.message = "Success";
                //    Response.status.flag = ProcessStatus.success;
                //    return Response;
                //}
               

                    if (status >0)
                    {

                        // string query = "select t.new_account_no loan_id,t.cust_id,t.consumer_name,t.mobile from dummycibil_data t where t.no_of_days_past_due between 1 and 30 ";
                        string query = "select lm.loan_id, lm.customer_name consumer_name, lm.customer_id cust_id, c.primary_phone mobile from lms_tw.loan_master lm, lms_tw.customer c where lm.customer_id = c.cust_id and lm.loan_id in (select distinct t.new_account_no from lms_tw.dummycibil_data t where t.no_of_days_past_due > 0 AND (t.status = 0 OR t.status IS NULL))";
                        Response.lst = objDbConnectionHandler.GetRecords<CibilSmsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;


                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Cibil sms already sent for this month";
                        Response.status.flag = ProcessStatus.success;
                    }
                
            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }


        public DashboardResponse Dashboard(DashboardRequest request)
        {
            DashboardResponse Response = new DashboardResponse();

            try
            {
                string query = "select t.loan_id,l.customer_id,l.customer_name,p.product_name,t.mobile_no,t.sent_date,t.status,t.exception from smsinsert_log t join loan_master l on t.loan_id = l.loan_id join product_master p on p.product_id = l.product_id where t.sms_type = 'Cibil Default'";
                Response.dashlist = objDbConnectionHandler.GetRecords<DashboardProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;

            if (Response.dashlist == null )
                { 
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }

        public DashboardReportssResponse DashboardReport(DashboardReportRequest request)
        {
            DashboardReportssResponse Response = new DashboardReportssResponse();

            try
            {

                if (request.flag == 1)
                {
                    string query = "SELECT t.enter_by, TO_CHAR(t.enter_date, 'DD-MON-YYYY') AS enter_date, COUNT(*) AS loan_id, TO_CHAR(t.sent_date, 'MON') AS month FROM smsinsert_log t WHERE t.sms_type = 'Cibil Default' AND t.status = 'Success' GROUP BY t.enter_by, TO_CHAR(t.enter_date, 'DD-MON-YYYY'), TO_CHAR(t.sent_date, 'MON')";
                    Response.dashreportlist = objDbConnectionHandler.GetRecords<DashboardReportssProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                if (request.flag == 2)
                {
                    string query1 = "select count(*) loan_id from smsinsert_log t where to_date(t.sent_date) between to_date('" + request.from_date + "', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') and t.sms_type ='Cibil Default' and t.status ='Success'";
                    Response.dashreportlist = objDbConnectionHandler.GetRecords<DashboardReportssProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                }
                if (Response.dashreportlist == null)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }


        public ReportssResponse Report(ReportRequest request)
        {
            ReportssResponse Response = new ReportssResponse();

            try
            {
                string query = "select distinct t.enter_by, to_char(t.enter_date) enter_date, lms_tw.fn_get_userdtl(t.enter_by, 'EMPNAME', 43) AS enter_name,to_char(t.sent_date,'MON') month from lms_tw.smsinsert_log t where t.sms_type = 'Cibil Default' and t.status = 'Success' ";
                Response.reportlist = objDbConnectionHandler.GetRecords<ReportssProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (Response.reportlist == null)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }

        public InsertResponse Insert(InsertRequest request)
        {
            InsertResponse Response = new InsertResponse();
           List<string> cmd = new List<string>(); 

            try
            {
               string query2 = "SELECT COUNT(*) FROM tbl_cibil_sms t WHERE EXTRACT(MONTH FROM t.submission_date) = EXTRACT(MONTH FROM SYSDATE) AND EXTRACT(YEAR FROM t.submission_date) = EXTRACT(YEAR FROM SYSDATE)";
                int count = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);

                if (count > 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Sms trigger is in progress.Please wait!";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
                cmd.Add("delete from TBL_CIBIL_SMS t");
                cmd.Add("insert into TBL_CIBIL_SMS (loan_id, cust_id, consumer_name, mobile, submission_date, enter_by, enter_date) (select lm.loan_id,lm.customer_id, lm.customer_name, c.primary_phone,to_date( '" + request.submission_date + "','dd-mm-yyyy'), '" + request.enter_by + "', sysdate from lms_tw.loan_master lm, lms_tw.customer c where lm.customer_id = c.cust_id and lm.loan_id in (select distinct t.new_account_no from lms_tw.dummycibil_data t where t.no_of_days_past_due > 0 AND (t.status = 0 OR t.status IS NULL)))");

                //string query = "insert into TBL_CIBIL_SMS (loan_id,cust_id,consumer_name,mobile,submission_date,enter_by,enter_date) values ('" + lstt[0].loan_id + "','" + item.cust_id + "','" + item.consumer_name + "','" + item.mobile + "','"+item.submission_date+"','"+item.enter_by+"',sysdate)";
                int result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);


                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;
            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }
    }
}
    
