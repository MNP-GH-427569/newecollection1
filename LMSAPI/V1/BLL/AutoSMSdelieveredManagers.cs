using DataAccessLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models. Properties;
using static GlobalValues.GlobalVariables;
using APIBaseClassLibrary.V1.Models.Request;
using APIBaseClassLibrary.V1.BLL;
using APIBaseClassLibrary.V1;

namespace LMSAPI.V1.BLL
{
    public class AutoSMSdelieveredManagers
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AutoSMSdeliveredResponce DueEmiSMS(AutoSMSdeliveredRequest _AutoSMSdeliveredRequest)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            AutoSMSdeliveredResponce autoSMSdeliveredResponce = new AutoSMSdeliveredResponce();
            try
            {
                string query = "";
                 query = "select t.loan_id, c.primary_phone,to_char(s.due_date, 'DD/MM/YYYY') due_date,s.installment_amount from lms_tw.LOAN_MASTER t,  lms_tw.loan_installment_dtl s,lms_tw.customer c where t.loan_status = 1 and  to_date(s.due_date) = to_date(sysdate)+3 and t.loan_id = s.loan_id  and t.product_id !='46' and t.customer_id = c.cust_id";
                //query = "select distinct substr(t.loan_id, -4) as Loan_id,p.primary_phone,p.due_date,s.installment_amount from lms_tw.LOAN_MASTER t,lms_tw.loan_installment_dtl s,lms_tw.customer c,lms_tw.Phone_Nbr p where t.loan_status = 1  and s.installment_amount between 6999 and 7000 and to_date(p.due_date) = to_date(sysdate)+3 and t.loan_id = s.loan_id and t.customer_id = c.cust_id";
                List<AutoSMSdeliveredProperties> lst = objDbConnectionHandler.GetRecords<AutoSMSdeliveredProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (lst.Count > 0)
                {
                    for (int i = 0; i <lst.Count; i++)
                    {
                        // string smsContent = "Dear Customer, Your EMI of Rs." + lst[0].installment_amount + "is due on" + lst[0].due_date + "for Manappuram Finance Loan A/C" + lst[0].loan_id + ".Kindly ensure adequate balance for the cheque / ECS clearance to avoid overdue and cheque retum charges.";
                        string smsContent = "Dear Sir/Madam, an amount of INR." + lst[i].installment_amount + " for your Manappuram vehicle loan a/c No. ending with XXXX" + lst[i].loan_id + " is due on " + Convert.ToDateTime(lst[i].due_date).ToString("DD/MM/YYYY") + " Kindly maintain sufficient balance in your bank a/c one day prior to avoid paying charges later. If your NACH Mandate is registered with us, then EMI will be deducted even if it's a holiday on EMI date.";

                        // string smsContent1 = "Dear Sir/Madam, an amount of INR." + lst[0].installment_amount + " for your Manappuram vehicle loan a/c No. ending with " + lst[0].loan_id + " is due on " + lst[0].due_date + " Kindly maintain sufficient balance in your bank a/c one day prior to avoid paying charges later. If your NACH Mandate is registered with us, then EMI will be deducted even if it'''''s a holiday on EMI date.";

                        //Console.WriteLine();
                        // smsContent = "Loan ID ="+request.Loan_id+"";
                        
                        
                        //sendSMS("8310667388", smsContent, lst[i].loan_id);
                       sendSMS(lst[i].primary_phone, smsContent, lst[i].loan_id);
                        //sendSMS("9746611535", smsContent, lst[i].loan_id);
                        //autoSMSdeliveredResponce.lst = lst;
                        
                    }
                    autoSMSdeliveredResponce.Message = "Success";
                    autoSMSdeliveredResponce.status.code = APIStatus.success;
                    autoSMSdeliveredResponce.status.message = "Mail and SMS sent to authority";
                    autoSMSdeliveredResponce.status.flag = ProcessStatus.success;

                }
                else
                {
                    autoSMSdeliveredResponce.status.code = APIStatus. no_Data_Found;
                    autoSMSdeliveredResponce.status.message = "No pending emi ";
                    autoSMSdeliveredResponce.status.flag = ProcessStatus.failed;

                }


            }
            catch (Exception ex)
            {
                autoSMSdeliveredResponce.status.flag = ProcessStatus.failed;
                autoSMSdeliveredResponce.status.code = APIStatus.exception;
                autoSMSdeliveredResponce.status.message = "Failed";
                autoSMSdeliveredResponce.status.message = ex.Message;

            }

            return autoSMSdeliveredResponce;




        }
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

            string msg = message.Replace("'", "");
            if (response == "Success")
            {
                string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status) values('" + loanid + "','" + msg +"','" + mobileNo + "',sysdate,'" + response + "')";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }
            else
            {
                string query = "insert into lms_tw.smsinsert_log (loan_id,message,mobile_no,sent_date,status,exception) values('" + loanid + "','" + msg + "','" + mobileNo + "',sysdate,'Failed','" + response + "')";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
            }



        }
    }

}
