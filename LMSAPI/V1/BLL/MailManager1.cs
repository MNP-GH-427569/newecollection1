using DataAccessLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using static LMSAPI.V1.Models.Properties.ExceptionMailProperties;

namespace LMSAPI.V1.BLL
{
    public class MailManager1
    {


        AppConfiguration appConfiguration = new AppConfiguration();
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();


        public void SendMail(string Subject, String MailData, string mailTo)
        {
            try
            {


                MailMessage mail = new MailMessage();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                SmtpClient SmtpServer = new SmtpClient(appConfiguration.SmtpServer);
                mail.From = new MailAddress(appConfiguration.MailAddress);
                string toMailAddresses = mailTo;
                foreach (var address in toMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mail.To.Add(address);
                }

                //string ccMailAddresses = ConfigurationManager.AppSettings["MailCcAddresses"];
                //foreach (var address in ccMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                //{
                //    mail.CC.Add(address);
                //}

                //string bccMailAddresses = ConfigurationManager.AppSettings["MailBccAddresses"];
                //foreach (var address in bccMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                //{
                //    mail.Bcc.Add(address);
                //}
                mail.Subject = Subject;
                mail.Body = MailData;
                mail.IsBodyHtml = true;
                //SmtpServer.Port = 25;
                SmtpServer.Credentials = new System.Net.NetworkCredential(appConfiguration.Mailusername, appConfiguration.Mailpwd);
                SmtpServer.EnableSsl = true;
                SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                SmtpServer.Send(mail);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void SendMail(string Subject, String MailData, string mailTo, string attachfile)
        {
            try
            {
                MailMessage mail = new MailMessage();
                Attachment data = new Attachment(attachfile);
                mail.Attachments.Add(data);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                SmtpClient SmtpServer = new SmtpClient(appConfiguration.SmtpServer);
                //mail.From = new MailAddress(appconfig.MailAddress);
                mail.From = new MailAddress(appConfiguration.MailAddress);
                string toMailAddresses = mailTo;
                foreach (var address in toMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mail.To.Add(address);
                }
                mail.Subject = Subject;
                mail.Body = MailData;
                mail.IsBodyHtml = true;
                //SmtpServer.Port = 25;
                SmtpServer.Host = appConfiguration.SmtpServer;
                SmtpServer.Credentials = new System.Net.NetworkCredential(appConfiguration.Mailusername, appConfiguration.Mailpwd);

                SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;

                SmtpServer.Send(mail);


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public void SendMailTat(string Subject, String MailData, string mailTo)
        {
            MailMessage mail = new MailMessage();
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            SmtpClient SmtpServer = new SmtpClient(appConfiguration.SmtpServer);
            mail.From = new MailAddress(appConfiguration.MailAddress);
            string toMailAddresses = mailTo;
            foreach (var address in toMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
            {
                mail.To.Add(address);
            }

            //string ccMailAddresses = ConfigurationManager.AppSettings["MailCcAddresses"];
            //foreach (var address in ccMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
            //{
            //    mail.CC.Add(address);
            //}

            //string bccMailAddresses = ConfigurationManager.AppSettings["MailBccAddresses"];
            //foreach (var address in bccMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
            //{
            //    mail.Bcc.Add(address);
            //}
            mail.Subject = Subject;
            mail.Body = MailData;
            mail.IsBodyHtml = true;
            //SmtpServer.Port = 25;
            SmtpServer.Credentials = new System.Net.NetworkCredential(appConfiguration.Mailusername, appConfiguration.Mailpwd);
            SmtpServer.EnableSsl = true;
            SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
            SmtpServer.Send(mail);

        }




        //string MailData;
        //MailData = "<html> ";

        //MailData = MailData + "Hi " + data.UserName;
        //MailData = MailData + "<br/> " + txtMailBody.Text;
        //MailData = MailData + "</html>";
        //SendMail("Customer Limit in Trade", MailData, data.Email);


        public void SendEMails(string loan_id,string subject, String mailData, string mailTo,int state_id,int product_id)
        {
            // var log1 = new LogWriter().WriteLog(" START SendEMail ");
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


            try
            {
                SmtpClient client = new SmtpClient()
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    UseDefaultCredentials = false,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential("vehiclefinance@manappuram.com", "VHef@998"),
                    TargetName = "STARTTLS/smtp.office365.com",
                    EnableSsl = true
                };
                //log1 = new LogWriter().WriteLog(" SmtpClient ");
                //log1 = new LogWriter().WriteLog(JsonConvert.SerializeObject(client));
                {

                    MailMessage message = new MailMessage()
                    {
                        From = new MailAddress("vehiclefinance@manappuram.com"),
                        //Subject = "test mail",
                        Subject = subject,
                        IsBodyHtml = true,
                        Body = mailData,
                        BodyEncoding = System.Text.Encoding.UTF8,
                        SubjectEncoding = System.Text.Encoding.UTF8,

                    };
                    List<EmailListProperties> emailNewCCs = new List<EmailListProperties>();
                    emailNewCCs = dbConnectionHandler.GetRecords<EmailListProperties>("select t.email_id email from lms_tw.tbl_notify_list t where t.group_id = 9 and t.type = 3 and t.product_id=" + product_id + " and state_id=" + state_id + "", DbConnectionHandler.SQLMode.Query, null);
                    string emailCC = string.Empty;
                    string email = string.Empty;
                    int i = 0;
                    while (i < emailNewCCs.Count)
                    {
                        //emailCC = emailNewCCs[i].EMAIL_ID;
                        email = emailNewCCs[i].email;
                        emailCC += email + ";";
                        i++;
                    }
                    //log1 = new LogWriter().WriteLog(" mailTo ");
                    //log1 = new LogWriter().WriteLog(emailCC);
                    //message.To.Add(new MailAddress(mailTo));
                    //log1 = new LogWriter().WriteLog(" CC ");
                    //log1 = new LogWriter().WriteLog(emailCC);
                    // string ccMailAddresses = "riya.joy@macomsolutions.com;akhila.at@macomsolutions.com";
                    foreach (var address in emailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        message.CC.Add(address);
                    }

                    message.To.Add(new MailAddress(mailTo));
                    //log1 = new LogWriter().WriteLog(" mailTo ");
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    client.Send(message);

                    string mailId = "To:" + message.To + "Cc:" + message.CC;  // Concatenate message.To and message.CC
                                                                              // mailData = mailData.Replace("'", "");

                    objDbConnectionHandler.ExecuteNonQuery("insert into mail_insert_log (loan_id,mail_date,mail_id,mail_output_message) values('" + loan_id + "',sysdate,'" + mailId + "','SUCCESS')", DbConnectionHandler.SQLMode.Query, null);




                }
            }
            catch (Exception ex) 
            {
                
                string errorcode = objDbConnectionHandler.InsertErrorLog("Alert Mail","", ex.InnerException.Message.ToString(), null);
                objDbConnectionHandler.ExecuteNonQuery("insert into mail_insert_log (loan_id,mail_date,mail_output_message) values('" + loan_id + "',sysdate,'FAILED')", DbConnectionHandler.SQLMode.Query, null);

            }
        }


        public void SendCCEMails(string loan_id,string subject, String mailData, string mailTo, int state_id, int product_id)
        {
            // var log1 = new LogWriter().WriteLog(" START SendEMail ");
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                SmtpClient client = new SmtpClient()
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    UseDefaultCredentials = false,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential("vehiclefinance@manappuram.com", "VHef@998"),
                    TargetName = "STARTTLS/smtp.office365.com",
                    EnableSsl = true
                };
                //log1 = new LogWriter().WriteLog(" SmtpClient ");
                //log1 = new LogWriter().WriteLog(JsonConvert.SerializeObject(client));
                {

                    MailMessage message = new MailMessage()
                    {
                        From = new MailAddress("vehiclefinance@manappuram.com"),
                        //Subject = "test mail",
                        Subject = subject,
                        IsBodyHtml = true,
                        Body = mailData,
                        BodyEncoding = System.Text.Encoding.UTF8,
                        SubjectEncoding = System.Text.Encoding.UTF8,

                    };
                    //List<EmailListProperties> emailNewCCs = new List<EmailListProperties>();
                    //emailNewCCs = dbConnectionHandler.GetRecords<EmailListProperties>("select t.email_id email from lms_tw.tbl_notify_list t where t.group_id = 9 and t.type = 3 and t.product_id=" + product_id + " and state_id=" + state_id + "", DbConnectionHandler.SQLMode.Query, null);
                    //string emailCC = string.Empty;
                    //string email = string.Empty;
                    //int i = 0;
                    //while (i < emailNewCCs.Count)
                    //{
                    //    //emailCC = emailNewCCs[i].EMAIL_ID;
                    //    email = emailNewCCs[i].email;
                    //    emailCC += email + ";";
                    //    i++;
                    //}
                    //log1 = new LogWriter().WriteLog(" mailTo ");
                    //log1 = new LogWriter().WriteLog(emailCC);
                    //message.To.Add(new MailAddress(mailTo));
                    //log1 = new LogWriter().WriteLog(" CC ");
                    //log1 = new LogWriter().WriteLog(emailCC);
                    // string ccMailAddresses = "riya.joy@macomsolutions.com;akhila.at@macomsolutions.com";
                    //foreach (var address in emailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    //{
                    //    message.CC.Add(address);
                    //}

                    message.To.Add(new MailAddress(mailTo));
                    //log1 = new LogWriter().WriteLog(" mailTo ");
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    client.Send(message);

                    string mailId = "To:" + message.To + "Cc:" + message.CC;  // Concatenate message.To and message.CC
                   // mailData = mailData.Replace("'", "");

                    objDbConnectionHandler.ExecuteNonQuery("insert into lms_tw.mail_insert_log (loan_id,mail_date,mail_id,mail_output_message) values('" + loan_id+"',sysdate,'"+ mailId+"','SUCCESS')", DbConnectionHandler.SQLMode.Query, null);



                }
            }
            catch (Exception ex)
            {

                string errorcode = objDbConnectionHandler.InsertErrorLog("Alert Mail", "", ex.InnerException.Message.ToString(), null);
                objDbConnectionHandler.ExecuteNonQuery("insert into lms_tw.mail_insert_log (loan_id,mail_date,mail_output_message) values('" + loan_id + "',sysdate,'FAILED')", DbConnectionHandler.SQLMode.Query, null);


            }
        }

    }
}
