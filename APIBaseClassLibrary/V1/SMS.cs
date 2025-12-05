using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace APIBaseClassLibrary.V1
{
    public class SMS
    {
        public SMS()
        {
        }

        public string SendSMS(int ClientID, string ReceipientNo, string Message, int MsgType, string code)
        {
            string end = "";
            string str = "";
            int num = 0;
            if (code != "039747")
            {
                end = "INVALID CODE";
            }
            else
            {
                if (ClientID == 1)
                {
                    str = string.Concat(new string[] { "https://bankalerts.sinfini.com/api/web2sms.php?workingkey=A11e4fa241d38a3e4f0aedf7de630cbe3&sender=CVFINC&to=", ReceipientNo, "&message=", HttpUtility.UrlEncode(Message), "&type=xml" });
                    num = 1;
                }
                //if (ClientID != 2)
                //{
                //    end = "INVALID CLIENT CODE";
                //}
                else
                {
                    //str = string.Concat(new string[] { "http://bankalerts.sinfini.com/api/web2sms.php?workingkey=A8311e0c103f22402156349b66568a3d2&sender=MAFILG&to=", ReceipientNo, "&message=", HttpUtility.UrlEncode(Message), "&type=xml" });
                    str = string.Concat(new string[] { "https://api-alerts.kaleyra.com/v4/?api_key=Adaf7ffc05b19db6307d96667a6f09153&sender=MAAFIN&method=sms&to=", ReceipientNo, " &message=", HttpUtility.UrlEncode(Message), "&type=xml" });

                    num = 1;
                }
                
                if (num == 1)
                {
                    try
                    {
                        HttpWebResponse response = (HttpWebResponse)WebRequest.Create(str).GetResponse();
                        Stream responseStream = response.GetResponseStream();
                        StreamReader streamReader = new StreamReader(responseStream);
                        end = streamReader.ReadToEnd();
                        response.Close();
                        responseStream.Close();
                        streamReader.Close();
                       
                        end= "Success";
                    }
                    catch (Exception exception)
                    {
                        end = exception.Message;
                    }
                }
            }
            return end;
        }
    }
}
