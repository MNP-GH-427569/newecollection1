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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.Dynamic;
using System.Xml;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace LMSAPI.V1.BLL
{
    public class BureauCheckmanager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CibilResponse GetBureauColor(CibilRequest objRequest)
        {
            int creditScore = 0;
            int overdue = 0;
            Boolean ispaymentHistory = false;
            List<string> HistoryValue = new List<string>();
            Regex rgx = new Regex("[a-zA-Z1-9]");

            CibilResponse objResponse = new CibilResponse();
            try
            {
               if(objRequest.BureauScore=="0" && string.IsNullOrEmpty(Convert.ToString( objRequest.jsonContent)))
                {
                objResponse.colour = "Blue";
                objResponse.status.flag = ProcessStatus.success;
                objResponse.status.code = APIStatus.success;
                objResponse.status.message = "success";
                return objResponse;
                }
                //Regex rgx_number_series = new Regex("[001-999]");
                if (objRequest.flag==1)
                {
                    creditScore = Convert.ToInt32(objRequest.BureauScore);
                    if (creditScore > 0)
                    {
                        if (!string.IsNullOrEmpty(objRequest.jsonContent.ToString()))
                        {
                            string req = objRequest.jsonContent.ToString();
                            List<string> payment =new List<string>();         
                            SampleCibil data = JsonConvert.DeserializeObject<SampleCibil>(req);
                            List<string> paymentHistory = new List<string>();
                            if(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account!=null)
                            {
                                for(int i = 0;i< data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account.Count;i++)
                                {
                                    if (!string.IsNullOrEmpty(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.AmountOverdue))
                                    {
                                        overdue = int.Parse(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.AmountOverdue);
                                        break;
                                    }
                                    if(!string.IsNullOrEmpty(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory1))
                                    {
                                        //if (!string.IsNullOrEmpty(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory1))
                                        //{
                                            if(rgx.IsMatch(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory1))
                                            {
                                                //ispaymentHistory = true;
                                                //break;
                                                // consider the values SUB,DBT,LSS   (exclude XXX,STD,SMA ) 
                                                
                                                string payment_value = data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory1;
                                                if (payment_value.Contains("SUB") || payment_value.Contains("DBT") || payment_value.Contains("LSS"))
                                                {
                                                    ispaymentHistory = true;
                                                    break;
                                                }

                                            }
                                            else 
                                            {
                                                Int32 value = Convert.ToInt32(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory1);                                            
                                                if (value>000 && 999 >value )
                                                {
                                                    ispaymentHistory = true;
                                                    break;
                                                }

                                            }
                                        //}
                                    }
                                    else
                                    {
                                        if(!string.IsNullOrEmpty(data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory2))
                                        {
                                            string payment_value = data.cibilApplicationNoResponse.data.envelope.body.executeXMLStringResponse.executeXMLStringResult.dcResponse.contextData.field[0].applicants.applicant.dsCibilBureau.response.cibilBureauResponse.bureauResponseXml.creditReport.account[i].Account_NonSummary_Segment_Fields.PaymentHistory2;
                                            if (payment_value.Contains("SUB") || payment_value.Contains("DBT") || payment_value.Contains("LSS"))
                                            {
                                                ispaymentHistory = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }

                    }
                        else
                        {
                            objResponse.status.flag = ProcessStatus.failed;
                            objResponse.status.code = APIStatus.failed;
                            objResponse.status.message = "json Response is null";
                            return objResponse;
                        }
                    }
                }
                else if(objRequest.flag == 2)
                {
                    if (!string.IsNullOrEmpty(objRequest.jsonContent.ToString()))
                    {
                        string req = objRequest.jsonContent.ToString();
                        creditScore = Convert.ToInt32(objRequest.BureauScore);
                        if (creditScore > 0)
                        {
                            EuifaxResponse equifaxRes = JsonConvert.DeserializeObject<EuifaxResponse>(req);
                            List<string> paymentHistory = new List<string>();
                            for (int i = 0; i < equifaxRes.inquiryResponse.reportData.accountDetails[0].history48Months.Length; i++)
                            {
                                for (int j = 0; j < equifaxRes.inquiryResponse.reportData.accountDetails[0].history48Months[i].paymentStatus.Length; j++)
                                    if (!string.IsNullOrEmpty(equifaxRes.inquiryResponse.reportData.accountDetails[0].history48Months[j].paymentStatus))
                                    {
                                        if (rgx.IsMatch(equifaxRes.inquiryResponse.reportData.accountDetails[0].history48Months[j].paymentStatus[j].ToString()))
                                        {
                                            ispaymentHistory = true;
                                            break;
                                        }
                                    }
                            }

                                //if (!string.IsNullOrEmpty(equifaxRes.status))
                                //{
                                //    creditScore = equifaxRes.data.inquiryResponse.reportData.score.value;
                                //}
                                //else
                                //{
                                //    objResponse.status.flag = ProcessStatus.failed;
                                //    objResponse.status.code = APIStatus.failed;
                                //    objResponse.status.message = "json Response is null";
                                //    return objResponse;
                                //}
                            }
                    }
                }
              
                if (Convert.ToInt32(creditScore) >= 650 && overdue == 0&& ispaymentHistory==false)
                {
                    objResponse.colour = "Green";
                }
                else if (Convert.ToInt32(creditScore) <= 649 && Convert.ToInt32(creditScore) >= 500 && overdue == 0 && ispaymentHistory == false)
                {
                    objResponse.colour = "Orange";
                }
                else if (Convert.ToInt32(creditScore) <= 499 && Convert.ToInt32(creditScore) >= 100 && overdue == 0 && ispaymentHistory == false)
                {
                    objResponse.colour = "Red";
                }
                else if (Convert.ToInt32(creditScore) >= 100 && (overdue != 0 || ispaymentHistory == true))
                {
                    objResponse.colour = "Red";
                }
                else if (Convert.ToInt32(creditScore) ==-1)
                {
                    objResponse.colour = "Black";
                }
                else if(Convert.ToInt32(creditScore)==0)
                {
                    objResponse.colour = "Blue";
                }

                    objResponse.status.flag = ProcessStatus.success;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "success";
                    return objResponse;
               
            }
            catch (Exception ex)
            {
                if (Convert.ToInt32(creditScore) >= 650 && overdue == 0 && ispaymentHistory == false)
                {
                    objResponse.colour = "Green";
                }
                else if (Convert.ToInt32(creditScore) <= 649 && Convert.ToInt32(creditScore) >= 500 && overdue == 0 && ispaymentHistory == false)
                {
                    objResponse.colour = "Orange";
                }
                else if (Convert.ToInt32(creditScore) <= 499 && Convert.ToInt32(creditScore) >= 100 && overdue == 0 && ispaymentHistory == false)
                {
                    objResponse.colour = "Red";
                }
                else if (Convert.ToInt32(creditScore) >= 100 && (overdue != 0 || ispaymentHistory == true))
                {
                    objResponse.colour = "Red";
                }
                else if (Convert.ToInt32(creditScore) < 100)
                {
                    objResponse.colour = "Black";
                }

                //List<string> _CMD = new List<string>();
                //_CMD.Add("insert into tbl_cibil_error(error_msg, tra_dt ) values('"+ ex .Message+ " ',sysdate)");
                //int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                objResponse.status.flag = ProcessStatus.success;
                objResponse.status.code = APIStatus.success;
                objResponse.status.message = "success";
                return objResponse;

            }
            return objResponse;
        }




        //public string GetBureauColor(string BureauScore, int flag, string[] HistoryValue)
        //{
        //    CibilResponse objResponse = new CibilResponse();
           
        //        int overdue = 0;
        //        //if (BureauScore == null)
        //        //{
        //        //    objResponse.status.flag = ProcessStatus.failed;
        //        //    objResponse.status.code = APIStatus.failed;
        //        //    objResponse.status.message = "null parameters";
        //        //}

        //        if (flag == 1) //cibil
        //        {
        //            int count = HistoryValue.Count;
        //            for (int i = 0; i < count; i++)
        //            {
        //                int chunkSize = 3;
        //                int stringLength = HistoryValue[i].PaymentHistory.Length;
        //                for (int j = 0; j < stringLength; j += chunkSize)
        //                {
        //                    if (j + chunkSize > stringLength) chunkSize = stringLength - j;
        //                    List<string> arr = new List<string>();
        //                    for (int k = 1; k <= 18; k++)
        //                    {
        //                        overdue = overdue + Convert.ToInt32(ObjReq.HistoryValue[i].PaymentHistory.Substring(j, chunkSize));
        //                    }
        //                }
        //            }
        //        }
        //        else if (flag == 2)//equifax
        //        {
        //            string str = string.Empty;
        //            int cnt = HistoryValue.Count;
        //            for (int i = 0; i < cnt; i++)
        //            {
        //                str = str + HistoryValue[i].PaymentHistory + "+";
        //            }
        //            string[] arr = str.Split("+");
        //            for (int i = 0; i < arr.Length; i++)
        //            {
        //                if (!string.IsNullOrEmpty(arr[i]))
        //                {
        //                    overdue = overdue + Convert.ToInt32(arr[i]);
        //                }
        //            }
        //        }
        //        if (Convert.ToInt32(BureauScore) >= 650 && overdue == 0)
        //        {
        //            objResponse.colour = "Green";
        //        }
        //        else if (Convert.ToInt32(BureauScore) <= 649 && Convert.ToInt32(BureauScore) >= 500 && overdue == 0)
        //        {
        //            objResponse.colour = "Orange";
        //        }
        //        else if (Convert.ToInt32(BureauScore) <= 499 && Convert.ToInt32(BureauScore) >= 100 && overdue == 0)
        //        {
        //            objResponse.colour = "Red";
        //        }
        //        else if (Convert.ToInt32(BureauScore) >= 100 && overdue != 0)
        //        {
        //            objResponse.colour = "Red";
        //        }
        //        else if (Convert.ToInt32(BureauScore) < 100)
        //        {
        //            objResponse.colour = "No colour";
        //        }
        //        objResponse.status.flag = ProcessStatus.success;
        //        objResponse.status.code = APIStatus.success;
        //        objResponse.status.message = "success"; 
        //}
    }
}
