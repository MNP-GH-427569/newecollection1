using APIBaseClassLibrary.V1;
using APIBaseClassLibrary.V1.BLL;
using APIBaseClassLibrary.V1.Models.Request;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;
using static LMSAPI.V1.Models.Properties.ExceptionMailProperties;

namespace LMSAPI.V1.BLL
{
    public class ExceptionMailManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ExceptionMailResponse EmailandSMS(ExceptionMailRequest request)
        {
           // DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            ExceptionMailResponse Response = new ExceptionMailResponse();
            MailManager1 mailManager = new MailManager1();
            try
            {
                List<string> _CMD = new List<string>();
                DataTable dt = new DataTable();
                DataTable dts = new DataTable();
                string body_n = "";
                List<GetMailReportsProperties> queryitems = new List<GetMailReportsProperties>();
                List<GetGroupProperties> groups = new List<GetGroupProperties>();
                List<EmailListProperties> lists = new List<EmailListProperties>();
                List<MobileListProperties> mobilelist= new List<MobileListProperties>();
                List<EmailCCListProperties> CCList = new List<EmailCCListProperties>();
                
                for (int m = 0; m < request.inputdata.Count; m++)
                {
                    int i = 0;

                    request.groups = objDbConnectionHandler.GetRecords<GetGroupProperties>("select t.group_id groupid ,t.group_name groupname from lms_tw.TBL_NOTIFY_GROUP t where t.status = 1 and t.group_id = 9", DbConnectionHandler.SQLMode.Query, null);
                    for (int j = 0; j < request.groups.Count; j++)
                    {
                        request.querys = objDbConnectionHandler.GetRecords<GetMailQueryProperties>("select t.query_descr query,t.header header from lms_tw.TBL_NOTIFICATION_DATA t where t.status = 1 and t.group_id = " + request.groups[j].groupid + "", DbConnectionHandler.SQLMode.Query, null);

                        for ( i = 0; i < request.querys.Count/*resultset.Length*/; i++)
                        {
                            if (request.querys[i].query.Contains(":r1"))
                            {
                                string Loan_id = request.inputdata[m].Loan_id;
                                int collectionid= request.inputdata[m].collection_id;
                                request.querys[i].query = request.querys[i].query.Replace(":r1", Loan_id).Replace(":c1", collectionid.ToString());


                            }
                            dt = objDbConnectionHandler.ExecuteDataSet(request.querys[i].query).Tables[0];

                            if (dt.Rows.Count > 0)
                            {
                                request.list2 = objDbConnectionHandler.GetRecords<DetailsProperties>(request.querys[i].query, DbConnectionHandler.SQLMode.Query, null);
                                string qry = "select max(c.state_id)state_id from lms_tw.loan_master t,lms_tw.customer_address c where t.customer_id=c.cust_id and t.loan_id='" + request.inputdata[m].Loan_id+"' and t.product_id="+request.inputdata[m].Product_id+"";

                                int state_id=objDbConnectionHandler.GetRecord<int>(qry, DbConnectionHandler.SQLMode.Query, null);
                                int branch_id = objDbConnectionHandler.GetRecord<int>("select t.branch_id from lms_tw.loan_master t where t.loan_id='" + request.inputdata[m].Loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

                                int product_status = objDbConnectionHandler.GetRecord<int>("select count(*) product_status from lms_tw.loan_master t where t.loan_id='" + request.inputdata[m].Loan_id + "' and t.product_id in (43,11,42) ", DbConnectionHandler.SQLMode.Query, null);

                                //dts.Merge(dt);
                                string bodyn = ExporttoHtml(request.list2);
                                body_n += bodyn;


                                request.lists = objDbConnectionHandler.GetRecords<EmailListProperties>("select t.email_id email from lms_tw.NOTIFY_LIST_tbl t where t.group_id=" + request.groups[j].groupid + " and t.status = 1 and t.product_id=" + request.inputdata[m].Product_id + " and branch_id="+ branch_id + "", DbConnectionHandler.SQLMode.Query, null);

                                if (request.lists.Count == 0 && product_status>0)
                                {
                                    CCList = objDbConnectionHandler.GetRecords<EmailCCListProperties>("select t.email_id email from lms_tw.tbl_notify_list  t where t.type=3 and  t.group_id=" + request.groups[j].groupid + " and t.status = 1 and t.product_id=" + request.inputdata[m].Product_id + " and state_id=" + state_id + "", DbConnectionHandler.SQLMode.Query, null);
                                    for (int k = 0; k < CCList.Count; k++)
                                    {
                                        string subject = request.groups[j].groupname;


                                        //string body = ConvertDataTableToHTML(dts);
                                        string body = body_n;


                                        string to = CCList[k].email;

                                        // mailManager.SendMail(subject, body, to);
                                        mailManager.SendCCEMails(request.inputdata[m].Loan_id,subject, body, to, state_id, request.inputdata[m].Product_id); //for some cases cc mails need to send as To




                                        // DataTable dt = new DataTable();
                                        //dt = objDbConnectionHandler.ExecuteDataSet(lists[i]).Tables[0]; 

                                        //string file;
                                        //file = ExportDataSetToExcel(dt);
                                        //GetReportsProperties queryitem = new GetReportsProperties() { resultset = file };
                                        //queryitems.Add(queryitem);
                                    }
                                }
                                else
                                {


                                    for (int k = 0; k < request.lists.Count; k++)
                                    {
                                        string subject = request.groups[j].groupname;


                                        //string body = ConvertDataTableToHTML(dts);
                                        string body = body_n;


                                        string to = request.lists[k].email;

                                        // mailManager.SendMail(subject, body, to);
                                        mailManager.SendEMails(request.inputdata[m].Loan_id,subject, body, to, state_id, request.inputdata[m].Product_id);




                                        // DataTable dt = new DataTable();
                                        //dt = objDbConnectionHandler.ExecuteDataSet(lists[i]).Tables[0]; 

                                        //string file;
                                        //file = ExportDataSetToExcel(dt);
                                        //GetReportsProperties queryitem = new GetReportsProperties() { resultset = file };
                                        //queryitems.Add(queryitem);
                                    }
                                }
                                string lon = request.inputdata[m].Loan_id;

                                mobilelist = objDbConnectionHandler.GetRecords<MobileListProperties>("select t.PRIMARY_PHONE from lms_tw.NOTIFY_LIST_tbl t where t.group_id = " + request.groups[j].groupid + " and t.status=1 and t.product_id=" + request.inputdata[m].Product_id + " and branch_id=" + branch_id + "", DbConnectionHandler.SQLMode.Query, null);

                                if (mobilelist.Count > 0)
                                {


                                    //string query = "select t.PRIMARY_PHONE from NOTIFY_LIST_tbl t where t.group_id = " + request.groups[j].groupid + " and t.status=1";//mobile number
                                    //string mobileNo = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                                    string query = string.Empty;
                                    query = "select t.CUSTOMER_NAME from lms_tw.loan_master t where t.loan_id = '" + request.inputdata[m].Loan_id + "'";
                                    string cust_name = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                                    //string smsContent = "Thank you for making payment of Rs" + request.Loan_id+ " To your loan A/C No. " + request.Loan_id + ". Manappuram Asset Finance Ltd";
                                    //Console.WriteLine();
                                    string smsContent = "Dear Team,Loan account No:" + request.inputdata[m].Loan_id + ",Customer Name:" + cust_name + " was Bounced.Please contact the customer and immediately collect the EMI.- Manappuram Finance Limited";
                                    //Console.WriteLine();
                                    // smsContent = "Loan ID ="+request.Loan_id+"";
                                    for (i = 0; i < mobilelist.Count; i++)
                                    {
                                        sendSMS(mobilelist[i].PRIMARY_PHONE, smsContent, lon);
                                        //sendSMS("9544972259", smsContent, lon);
                                    }
                                    body_n = "";
                                    Response.status.code = APIStatus.success;
                                    Response.status.message = "Mail and SMS sent to authority";
                                    Response.status.flag = ProcessStatus.success;
                                }
                                i = 6;
                            }
                        }
                        







                    }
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

        public SmsAndMailResponse EmailandSMS1(SmsAndMailRequest request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            SmsAndMailResponse Response = new SmsAndMailResponse();
            MailManager1 mailManager = new MailManager1();
            try
            {

                List<MsgProperties> mailPropoerties = objDbConnectionHandler.GetRecords<MsgProperties>("select tt.loan_id,tt.collection_amount,tt.product_id,tt.collection_id from lms_tw.tbl_bulk_realisation_dtl t, lms_tw.loan_collection_master tt,lms_tw.loan_master lm where t.excel_id =  " + request.excel_id + "  and t.loan_id = tt.loan_id and lm.loan_id=t.loan_id and lm.loan_amount>=100000 and tt.collection_id = t.collection_id and t.status_id=1 and tt.collection_status=0", DbConnectionHandler.SQLMode.Query, null);
                for (int i = 0; i < mailPropoerties.Count; i++)
                {
                    ExceptionMailRequest mail_request = new ExceptionMailRequest();

                    //mail_request.inputdata[0].Loan_id = mailPropoerties[i].loan_id;
                    //mail_request.inputdata[0].Amount = mailPropoerties[i].collection_amount;
                    //mail_request.inputdata[0].collection_id = mailPropoerties[i].collection_id;
                    //mail_request.inputdata[0].Product_id = mailPropoerties[i].product_id;

                    //mng.EmailandSMS(mail_request);

                    // Initialize inputdata[0] if it's null
                    if (mail_request.inputdata == null)
                    {
                        mail_request.inputdata = new List<MailRequest>();
                    }

                    mail_request.inputdata.Add(new MailRequest
                    {
                        Loan_id = mailPropoerties[i].loan_id,
                        Amount = mailPropoerties[i].collection_amount,
                        collection_id = mailPropoerties[i].collection_id,
                        Product_id = mailPropoerties[i].product_id
                    });

                    EmailandSMS(mail_request);

                    Response.status.flag = ProcessStatus.success;
                    Response.status.code = APIStatus.success;       
                    Response.status.message = "Mail and SMS sent to authority";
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

        public SmsAndMailResponse PenalSendSMS(SmsAndMailRequest request)
        {
            SmsAndMailResponse Response = new SmsAndMailResponse();
            List< PenalMobileListProperties > mobilelist = objDbConnectionHandler.GetRecords<PenalMobileListProperties>("select t.loan_id, c.primary_phone from lms_tw.loan_master t, lms_tw.customer c where t.customer_id = c.cust_id and t.loan_status = 1 and c.primary_phone is not null and t.loan_id not in (select tt.loan_id from PENALSMSINSERT_LOG tt where tt.status_cnt = 1)", DbConnectionHandler.SQLMode.Query, null);

            if (mobilelist.Count > 0)
            {


                //string smsContent = "Dear Partner,As per Company Policy borrower is liable to pay penal charges at 1.5% pm on delayed EMI plus Interest for defaulted period at loan IRR.MAFIL";
                string smsContent = "Dear Customer,Default in EMI payment will attract penal charges of 1.5% pm on delayed EMI plus interest for defaulted period at loan IRR.MAFIL";
                //Console.WriteLine();
                // smsContent = "Loan ID ="+request.Loan_id+"";
                for (int i = 0; i < mobilelist.Count; i++)
                {
                    //sendSMS(mobilelist[i].PRIMARY_PHONE, smsContent, lon);
                    PenalsendSMS(mobilelist[i].PRIMARY_PHONE, smsContent, mobilelist[i].LOAN_ID);
                }
                Response.status.code = APIStatus.success;
                Response.status.message = "Mail and SMS sent to authority";
                Response.status.flag = ProcessStatus.success;
            }
            return Response;
        }

        public SmsAndMailResponse PenalSendSMS_partner(SmsAndMailRequest request)
        {
            SmsAndMailResponse Response = new SmsAndMailResponse();
            List<PenalPartnerMobileListProperties> mobilelist = objDbConnectionHandler.GetRecords<PenalPartnerMobileListProperties>("select * from vw_penal_partner t where t.dsa_code not in(select tt.dsa_code from PENAL_partnerSMSINSERT_LOG tt where tt.status_cnt=1)", DbConnectionHandler.SQLMode.Query, null);

            if (mobilelist.Count > 0)
            {


                string smsContent = "Dear Partner,As per Company Policy borrower is liable to pay penal charges at 1.5% pm on delayed EMI plus Interest for defaulted period at loan IRR.MAFIL";
                //string smsContent = "Dear Customer,Default in EMI payment will attract penal charges of 1.5% pm on delayed EMI plus interest for defaulted period at loan IRR.MAFIL";
                //Console.WriteLine();
                // smsContent = "Loan ID ="+request.Loan_id+"";
                for (int i = 0; i < mobilelist.Count; i++)
                {
                    //sendSMS(mobilelist[i].PRIMARY_PHONE, smsContent, lon);
                    PenalsendSMSpartner(mobilelist[i].CONTACTNO, smsContent, mobilelist[i].DSA_CODE, mobilelist[i].DSA_NAME);
                }
                Response.status.code = APIStatus.success;
                Response.status.message = "Mail and SMS sent to authority";
                Response.status.flag = ProcessStatus.success;
            }
            return Response;
        }

        public SmsAndMailResponse AutoSendMailSms()
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            SmsAndMailResponse Response = new SmsAndMailResponse();
            MailManager1 mailManager = new MailManager1();
            List<AutoMsgProperties> list = new List<AutoMsgProperties>();
            try
            {
                List<AutoMsgProperties> AutomailPropoerties = objDbConnectionHandler.GetRecords<AutoMsgProperties>("select m.excel_id excelid from lms_tw.TBL_BULK_REALISATION_MASTER m where to_date(m.enter_date)=to_date(sysdate)", DbConnectionHandler.SQLMode.Query, null);

                for (int j = 0; j < AutomailPropoerties.Count; j++)
                {



                    List<MsgProperties> mailPropoerties = objDbConnectionHandler.GetRecords<MsgProperties>("select tt.loan_id,tt.collection_amount,tt.product_id,tt.collection_id from lms_tw.tbl_bulk_realisation_dtl t, lms_tw.loan_collection_master tt,lms_tw.loan_master lm where t.excel_id = " + AutomailPropoerties[j].excelid + "  and t.loan_id = tt.loan_id and lm.loan_id=t.loan_id and lm.loan_amount>=100000 and tt.collection_id = t.collection_id and t.status_id=1 and tt.collection_status=0", DbConnectionHandler.SQLMode.Query, null);
                    for (int i = 0; i < mailPropoerties.Count; i++)
                    {
                        ExceptionMailRequest mail_request = new ExceptionMailRequest();

                        mail_request.inputdata[0].Loan_id = mailPropoerties[i].loan_id;
                        //mail_request.inputdata[0].Amount = mailPropoerties[i].collection_amount;
                        //mail_request.inputdata[0].collection_id = mailPropoerties[i].collection_id;
                        //mail_request.inputdata[0].Product_id = mailPropoerties[i].product_id;

                       // mng.EmailandSMS(mail_request);

                        // Initialize inputdata[0] if it's null
                        if (mail_request.inputdata == null)
                        {
                            mail_request.inputdata = new List<MailRequest>();
                        }

                        mail_request.inputdata.Add(new MailRequest
                        {
                            Loan_id = mailPropoerties[i].loan_id,
                            Amount = mailPropoerties[i].collection_amount,
                            collection_id = mailPropoerties[i].collection_id,
                            Product_id = mailPropoerties[i].product_id
                        });

                        EmailandSMS(mail_request);

                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Mail and SMS sent to authority";
                    }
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
        public static string ConvertDataTableToHTML(DataTable dt, string header)
        {
            string html = "<b><h4>" + header + "</h4></b> ";
            //add header row
            html += " <table border = 1>";
            html += "<tr> <th>";
            for (int i = 0; i < dt.Columns.Count; i++)
                html += "<td><th>" + dt.Columns[i].ColumnName + "</th></td>";
            html += "</th></tr>";
            //add rows
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                html += "<tr><td>";
                for (int j = 0; j < dt.Columns.Count; j++)
                    html += "<td><th>" + dt.Rows[i][j].ToString() + "</th></td>";
                html += "</td></tr>";

            }
            html += "</table>";
            html += "<br>";
            return html;
        }

        public static string ExporttoHtml(List<DetailsProperties> dealerLetters)
        {
            //string figures = NumberToWords.ConvertAmount(dealerLetters);
            //string html = "<b><h4>" + "BOUNCED LOAN" + "</h4></b> ";
            // html += " <tr> <th><div style='margin: 0 12 %; '>";
            // html += "<tr><th><br><br> <tr><th><div style='text - align: left; margin - left: 11 %; '> Date : " + DateTime.Now + " </div>";
            string html = "<tr><th><br><br><p align='right'> <tr><th> Date : " + DateTime.Now + " </p>";

            //html += "<tr><th> <p> <tr><th> To,  <tr><th> <br> <br> <tr><th>  Dealer Name :   <b> " + dealerLetters[0].customer_name + " </b> <br> ";
            //html += "<tr><th> Dealer Code :  <b> <td><th> " + dealerLetters[0].installment_amount + "  </b></th></td>  <br>";
            //html += "<tr><th> Dealer Address: <b> <td><th> " + dealerLetters[0].loan_amount + " </b></th></td> <br> ";
            //html += "<tr><th> </p>";
            //html += "<tr><th> <p>";
            //html += "<tr><th> Sub: Payment Confirmation";
            //html += "<tr><th> <br><br>";
            html += "<tr><th> Dear Team, <b><td><th> </p>"; //" + dealerLetters[0].loan_id + " </b></th></td>";
            html += "<tr><th> </p>";
            html += "<tr><th> <p>";
            html += "<tr><th>The below mentioned loan was bounced Please contact to the customer and immediately collect the EMI. <b><td><th>  </p>";// + dealerLetters[0].SETTLEMENT_REMARKS + " </b> </th></td>  <br>"; //, <b><td><th> " + figures + " </b>,by NEFT";
            html += "<tr><th> Loan No -  <b> <td><th>" + dealerLetters[0].loan_id + " </b> </th></td> </p> Customer Name – <b> <td><th>" + dealerLetters[0].customer_name + " </b> </th></td>  </p> Loan Amount – <b> <td><th>" + dealerLetters[0].loan_amount + " </b> </th></td>  </p> EMI Amount –";
            html += " <b> <tr><th> <td><th>" + dealerLetters[0].installment_amount + " </b> </th></td>  </p> Due date – <b> <td><th>" + dealerLetters[0].due_date + " </b> </th></td>  </p> Bounce Reason : <b> <td><th>" + dealerLetters[0].SETTLEMENT_REMARKS + " </b></th></td> ";//, for the delivery of the vehicle.";
            html += "<tr><th><p>Regards, </p></th></tr>";
            html += "<tr><th> <p>Manappuram Vehicle Finance LTD.</p></th></tr>";
            //html += "<tr><th> Kindy take up for vehicle registration and share the vehicle number to this email ID ";
            //html += "<tr><th> email ID: <a href='twrc@manappuram.com'>twrc@manappuram.com</a>";
            //html += "<tr><th> Kindly acknowledge the Payment.";
            //html += "<tr><th> </p>";
            //html += "<tr><th> <p>";
            //html += "<tr><th> Your’s Faithfully,<br><br>";
            //// html += "<tr><th> Bijesh KP <br>";
            //html += "<tr><th> Manappuram Finance Limited <br>";
            //html += "<tr><th> Head Operations <br>";
            //html += "<tr><th> <img src='https://online.manappuram.com/images/manappuram-finance-logo2x.png' width='150' height='50'> <br>";
            ////html += "<tr><th> <img src='https://gen.mactech.net.in/two-wheeler/assets/img/logo.png' width='150' height='50'> <br>";
            //html += "<tr><th> </p>";
            //html += "<tr><th> <p>";
            //html += "<tr><th> If any further clarification required against payment, please send email to";
            //html += "<tr><th> email to: <a href='twdis@manappuram.com'>twdis@manappuram.com</a> within 10Days from the payment date";

            //html += "<tr><th> </p>";
            //html += "<tr><th> <br>";
            //html += "<tr><th> </div>";
            //html += "<tr><th> </body>";
            return html;
        }
        //private string ExportDataSetToExcel(DataTable ds)
        //{
        //    try
        //    {
        //        string AppLocation = "";
        //        AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
        //        AppLocation = Path.Combine(Directory.GetCurrentDirectory(), "Files"); //AppLocation.Replace("file:\\", "");
        //                                                                              // string file = AppLocation + "\\DataFile.xlsb";
        //        string file = AppLocation + "\\DataFile_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xlsx";
        //        using (XLWorkbook wb = new XLWorkbook())
        //        {
        //            wb.Worksheets.Add(ds);
        //            wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            wb.Style.Font.Bold = true;
        //            wb.SaveAs(file);
        //        }
        //        return file;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }



        //}
        //public class NumberToWords
        //{
        //    private static String[] units = { "Zero", "One", "Two", "Three",
        //"Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven",
        //"Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
        //"Seventeen", "Eighteen", "Nineteen" };
        //    private static String[] tens = { "", "", "Twenty", "Thirty", "Forty",
        //"Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        //    List<GetMailQueryProperties> dealerLetters1 = new List<GetMailQueryProperties>();
        //    //double amount = 
        //    public static String ConvertAmount(List<GetMailQueryProperties> dealerLetters)
        //    {
        //        string words = "";
        //        try
        //        {
        //            Int64 amount_int = (Int64)dealerLetters[0].query[5];
        //            Int64 amount_dec = (Int64)Math.Round((dealerLetters[0].query[5] - (decimal)(amount_int)) * 100);
        //            if (amount_dec == 0)
        //            {
        //                //return Convert(amount_int) + " Only.";
        //                words = Convert(amount_int) + " Only.";
        //                return words;
        //            }
        //            else
        //            {
        //                //return Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
        //                words = Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
        //                return words;
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            // TODO: handle exception  
        //        }
        //        return words;
        //    }

        //    public static String Convert(Int64 i)
        //    {
        //        if (i < 20)
        //        {
        //            return units[i];
        //        }
        //        if (i < 100)
        //        {
        //            return tens[i / 10] + ((i % 10 > 0) ? " " + Convert(i % 10) : "");
        //        }
        //        if (i < 1000)
        //        {
        //            return units[i / 100] + " Hundred"
        //                    + ((i % 100 > 0) ? " And " + Convert(i % 100) : "");
        //        }
        //        if (i < 100000)
        //        {
        //            return Convert(i / 1000) + " Thousand "
        //            + ((i % 1000 > 0) ? " " + Convert(i % 1000) : "");
        //        }
        //        if (i < 10000000)
        //        {
        //            return Convert(i / 100000) + " Lakh "
        //                    + ((i % 100000 > 0) ? " " + Convert(i % 100000) : "");
        //        }
        //        if (i < 1000000000)
        //        {
        //            return Convert(i / 10000000) + " Crore "
        //                    + ((i % 10000000 > 0) ? " " + Convert(i % 10000000) : "");
        //        }
        //        return Convert(i / 1000000000) + " Arab "
        //                + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
        //    }
        //}

        //    public ExceptionMailResponse KycDtl1(ExceptionMailRequest req)
        //    {
        //        ExceptionMailResponse objResponse = new ExceptionMailResponse();
        //        string query = string.Empty;


        //        try
        //        {

        //           // req.lists = objDbConnectionHandler.GetRecords<MobileListProperties>("select t.email_id email from TBL_NOTIFY_LIST t where t.group_id=" + request.groups[j].groupid + " and t.status = 1", DbConnectionHandler.SQLMode.Query, null);
        //            int firmid = objDbConnectionHandler.GetRecord<int>("select t.group_id groupid ,t.group_name groupname from TBL_NOTIFY_GROUP t where t.status = 1 and t.group_id = 9", DbConnectionHandler.SQLMode.Query, null);
        //            if (firmid == 4)
        //            {
        //                string lon = _collectionRequest.LOAN_ID;
        //                string res = lon.Substring(lon.Length - 4);
        //                string query = "select t.PRIMARY_PHONE from customer t where t.CUST_ID='" + _collectionRequest.CUST_ID + "'";
        //                string mobileNo = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

        //                string smsContent = "Thank you for making payment of Rs" + _collectionRequest.COLLECTION_AMT + " To your loan A/C No. " + res + ". Manappuram Asset Finance Ltd";

        //                sendSMS(mobileNo, smsContent, lon);
        //            }

        //            objResponse.outputMessage = "Success";
        //            objResponse.status.code = APIStatus.success;
        //            //collectionResponse.status.message = custDetails[0] + " - " + custDetails[2];
        //            objResponse.status.flag = ProcessStatus.success;
        //            else
        //            {

        //                objResponse.Status.code = APIStatus.No_Data_Found;
        //                objResponse.Status.message = "Failed";
        //                objResponse.Status.flag = ProcessStatus.success;
        //                return objResponse;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            objResponse.Status.code = APIStatus.failed;
        //            objResponse.Status.message = ex.Message;
        //            objResponse.Status.flag = ProcessStatus.failed;
        //        }
        //        return objResponse;
        //    }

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

        void PenalsendSMS(string mobileNo, string message, string loanid)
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
            string response = sd.SendSMS(1, mobileNo, message, 1, "039747");
            
            if (response == "Success")
            {
                string query = "insert into PENALSMSINSERT_LOG (loan_id,message,mobile_no,sent_date,status,STATUS_CNT) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,'" + response + "',1)";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }
            else
            {
                string query = "insert into PENALSMSINSERT_LOG (loan_id,message,mobile_no,sent_date,status,exception,STATUS_CNT) values('" + loanid + "','" + message + "','" + mobileNo + "',sysdate,Failed,'" + response + "',0)";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }


        }

        void PenalsendSMSpartner(string mobileNo, string message, string dsa_code,string dsa_name)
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
            string response = sd.SendSMS(1, mobileNo, message, 1, "039747");

            if (response == "Success")
            {
                string query = "insert into PENAL_partnerSMSINSERT_LOG (dsa_code,dsa_name,message,mobile_no,sent_date,status,STATUS_CNT) values('" + dsa_code + "','"+ dsa_name+"','" + message + "','" + mobileNo + "',sysdate,'" + response + "',1)";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }
            else
            {
                string query = "insert into PENAL_partnerSMSINSERT_LOG (dsa_code,dsa_name,message,mobile_no,sent_date,status,STATUS_CNT) values('" + dsa_code + "','" + dsa_name + "','" + message + "','" + mobileNo + "',sysdate,Failed,'" + response + "',0)";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }


        }
    }

}
