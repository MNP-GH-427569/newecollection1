using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mail;
using DataAccessLibrary;
namespace LMSAPI.V1.BLL
{
    public class MailManager
    {
       
        AppConfiguration appConfiguration = new AppConfiguration();
        public void SendMail(string Subject, String MailData, string mailTo)
        {
            MailMessage mail = new MailMessage();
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
            SmtpServer.Credentials = new System.Net.NetworkCredential(appConfiguration.Mailusername,appConfiguration.Mailpwd);
            //SmtpServer.EnableSsl = true;
            SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
            SmtpServer.Send(mail);
        }
       
        //string MailData;
        //MailData = "<html> ";

        //MailData = MailData + "Hi " + data.UserName;
        //MailData = MailData + "<br/> " + txtMailBody.Text;
        //MailData = MailData + "</html>";
        //SendMail("Customer Limit in Trade", MailData, data.Email);
    }
}
