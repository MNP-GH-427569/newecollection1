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

namespace LMSAPI.V1.BLL
{
    public class AdhocManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public AdhocResponse AddAdhocDetails(AdhocRequest adhocRequest)
        {
            AdhocResponse adhocResponse = new AdhocResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("LoanId", adhocRequest.Loan_Id, DbType.String, ParameterDirection.Input, 25);
                param1.Add("UserId", adhocRequest.User_Id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("InputData", adhocRequest.Input_Data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("Inputcnt", adhocRequest.Input_cnt, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Adhoc_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                string[] custDetails = strings.Split('^');
                if (custDetails[1] == "1")
                {
                    adhocResponse.status.code = APIStatus.success;
                    adhocResponse.status.message = custDetails[0];
                    adhocResponse.status.flag = ProcessStatus.success;

                }
                if (custDetails[1] == "0")
                {
                    adhocResponse.status.code = APIStatus.alert;
                    adhocResponse.status.message = custDetails[0];
                    adhocResponse.status.flag = ProcessStatus.success;
                }
                if (custDetails[1] == "2")
                {
                    adhocResponse.status.code = APIStatus.failed;
                    adhocResponse.status.message = custDetails[0];
                    adhocResponse.status.flag = ProcessStatus.success;
                }
                return adhocResponse;

            }
            catch (Exception ex)
            {
                adhocResponse.status.code = APIStatus.exception;
                adhocResponse.status.message = "Internal Server Error";
                adhocResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc", adhocRequest.ToString(), ex.Message.ToString(), null);

                return adhocResponse;
            }
        }
        public AdhocChargeResponse GetChargeDetails(AdhocChargeRequest chargeRequest)
        {
            AdhocChargeResponse chargeResponse = new AdhocChargeResponse();
            try
            {
                string query = string.Empty;
                query = "select CHARGE_ID,CHARGE_CODE,CHARGE_DESCRIPTION from charge_master where FIRM_ID=" + chargeRequest.Firm_Id + " and STATUS_ID=" + chargeRequest.Status_Id + " and PRODUCT_ID= " + chargeRequest.Product_Id + " and receivable_code>0 order by CHARGE_DESCRIPTION";
                List<AdhocChargeProperties> chargeProperties = objDbConnectionHandler.GetRecords<AdhocChargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (chargeProperties != null)
                {
                    chargeResponse.chargeProperties = chargeProperties;
                    chargeResponse.status.code = APIStatus.success;
                    chargeResponse.status.message = "Success";
                    chargeResponse.status.flag = ProcessStatus.success;
                    return chargeResponse;
                }
                else
                {
                    chargeResponse.status.code = APIStatus.no_Data_Found;
                    chargeResponse.status.message = "No Data Found";
                    chargeResponse.status.flag = ProcessStatus.success;
                    return chargeResponse;
                }
            }
            catch (Exception ex)
            {
                chargeResponse.status.flag = ProcessStatus.failed;
                chargeResponse.status.code = APIStatus.exception;
                chargeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);

                return chargeResponse;
            }

        }


        public AdhocResponse AddAdhocDetailsmaker(AdhocRequest1 adhocRequest)
        {
            AdhocResponse adhocResponse = new AdhocResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                for (int i = 0; i < adhocRequest.Input_cnt; i++)
                {
                    string strings;
                    string query = "select value from KEY_MASTER t where t.firm_id='1' and t.branch_id='0' and t.module_id='4' and t.key_id='42'";
                    int id = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    DynamicParameters param1 = new DynamicParameters();
                    // strings = param1.Get<string>("inptdata").ToString();
                    string[] inputdata = adhocRequest.Input_Data.Split('~');
                    string chargeid = inputdata[0];
                    int chid = Convert.ToInt16(chargeid);
                    string[] chargeamount = inputdata[3].Split('^');
                    string amount = chargeamount[0];
                    decimal amt = Convert.ToDecimal(amount);
                    string mode = inputdata[2];
                    // int status_id = 1;
                    //for (int i = 0; i < adhocRequest.Input_cnt; i++)
                    //{

                    //if (adhocRequest.LoanId != "")
                    //{
                    //    if (adhocRequest.LoanId != null && adhocRequest.LoanId != "0")
                    //    {
                    //        decimal pending_amount = objDbConnectionHandler.GetRecord<decimal>("select nvl(sum(decode(x.payble_receivable_ind, 'C', (x.due_amount - x.amount_rcvd), -1 * (x.due_amount - x.amount_rcvd))), 0)charge_pending from loan_charge_detail x where x.LOAN_ID = '" + adhocRequest.LoanId + "' and x.charge_id='" + chid + "'", DbConnectionHandler.SQLMode.Query, null);
                    //        if (pending_amount < amt)
                    //        {
                    //            // status_id = 0;
                    //            adhocResponse.status.message += "Entered amount is greater than pending amount.;";
                    //            return adhocResponse;
                    //        }

                    //    }
                    //    else
                    //    {
                    //        // status_id = 0;
                    //        adhocResponse.status.message = "Loan ID should not be blank";
                    //    }

                    //}
                    //int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);

                    //    if (adhocRequest.LoanId != "" && chid == 15)
                    //    {
                    //        if (adhocRequest.LoanId != null && adhocRequest.LoanId != "0")
                    //        {
                    //            int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from charge_bulk_master t where t.product_id ='"+prod+"' and t.charge_id='15'", DbConnectionHandler.SQLMode.Query, null);
                    //            if (maxval < amt)
                    //            {
                    //                // status_id = 0;
                    //                adhocResponse.status.message += "Maximum Limit Exceeded;";
                    //                 return adhocResponse;
                    //        }

                    //        }
                    //        else
                    //        {
                    //            // status_id = 0;
                    //            adhocResponse.status.message = "Loan ID should not be blank";
                    //        }

                    //    }
                    if (amt < 0)
                    {
                        adhocResponse.status.message += "Amount cannot be negative;";
                        // int max = objDbConnectionHandler.ExecuteScalar<int>("update Adhoc_Collection_maker t set t.status =3 where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + adhocRequest.LoanId + "') and t.loanid ='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                        return adhocResponse;
                    }


                    int cntln = objDbConnectionHandler.ExecuteScalar<int>("select count(t.loan_id) from tbl_charge_bulk_dtl t where t.loan_id='" + adhocRequest.LoanId + "' and t.approval_status=0 and t.status_id=1 and t.rec_pay_date>'28/May/2024'", DbConnectionHandler.SQLMode.Query, null);
                    if (cntln > 0)
                    {
                        adhocResponse.status.message += "Approval is pending for this loan id in bulk upload;";
                        // int max = objDbConnectionHandler.ExecuteScalar<int>("update Adhoc_Collection_maker t set t.status =3 where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + adhocRequest.LoanId + "') and t.loanid ='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                        return adhocResponse;
                    }
                    query = "SELECT * FROM adhoc_collection_maker t WHERE t.inputdata LIKE '%" + mode + "%' and t.loanid='" + adhocRequest.LoanId + "' and t.status=2";
                    List<ReceiveProperties> receiveList = objDbConnectionHandler.GetRecords<ReceiveProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (receiveList.Count() > 0)
                    {
                        adhocResponse.status.message += "Approval is pending for this loan id;";
                        // int max = objDbConnectionHandler.ExecuteScalar<int>("update Adhoc_Collection_maker t set t.status =3 where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + adhocRequest.LoanId + "') and t.loanid ='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                        return adhocResponse;
                    }
                    int cntadhoc_lmt = objDbConnectionHandler.ExecuteScalar<int>("select count(t.charge_id) from adhoc_limit t where t.charge_id='" + chid + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (cntadhoc_lmt > 0)
                    {
                        if (adhocRequest.LoanId != "")
                        {
                            if (adhocRequest.LoanId != null && adhocRequest.LoanId != "0")
                            {
                                int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from charge_bulk_master t where  t.charge_id='" + chid + "'", DbConnectionHandler.SQLMode.Query, null);
                                if (maxval < amt)
                                {
                                    // status_id = 0;
                                    adhocResponse.status.message += "Maximum Limit Exceeded;";
                                    // int max = objDbConnectionHandler.ExecuteScalar<int>("update Adhoc_Collection_maker t set t.status =3 where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + adhocRequest.LoanId + "') and t.loanid ='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                                    return adhocResponse;
                                }

                            }
                            else
                            {
                                // status_id = 0;
                                adhocResponse.status.message = "Loan ID should not be blank";
                            }

                        }
                    }
                    decimal pending_amount = objDbConnectionHandler.ExecuteScalar<int>("SELECT nvl(sum(t.charge_amount),0) charge_amount from loan_charge_detail t where t.loan_id = '" + adhocRequest.LoanId + "' and t.charge_id='35'and t.charge_date>'28/May/2024'", DbConnectionHandler.SQLMode.Query, null);
                    if (cntadhoc_lmt > 0)
                    {
                        if (adhocRequest.LoanId != "")
                        {
                            if (adhocRequest.LoanId != null && adhocRequest.LoanId != "0")
                            {
                                int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from charge_bulk_master t where  t.charge_id='" + chid + "'", DbConnectionHandler.SQLMode.Query, null);
                                decimal totamount = pending_amount + amt;
                                if (totamount > maxval)
                                {
                                    adhocResponse.status.message += "Entered amount is greater than pending amount;";
                                    // int max = objDbConnectionHandler.ExecuteScalar<int>("update Adhoc_Collection_maker t set t.status =3 where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + adhocRequest.LoanId + "') and t.loanid ='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                                    return adhocResponse;
                                }
                            }


                            else
                            {
                                // status_id = 0;
                                adhocResponse.status.message = "Loan ID should not be blank";
                            }



                        }         //if (chid == 16)
                                  //{
                    }     //if (chid == 16)
                          //{
                          //    string legalcharge = "select t.max_limit from CHARGE_BULK_MASTER t where t.charge_id='" + adhocRequest.CasetypeID + "'";
                          //    string legal_charge = objDbConnectionHandler.GetRecord<string>(legalcharge, DbConnectionHandler.SQLMode.Query, null);
                          //    decimal legal_chid = Convert.ToDecimal(legal_charge);

                    //    if (amt < legal_chid)
                    //    {

                    //        adhocResponse.status.code = APIStatus.success;
                    //        adhocResponse.status.message += "legal charge success;";
                    //        adhocResponse.status.flag = ProcessStatus.success;
                    //        return adhocResponse;
                    //    }
                    //    else
                    //    {
                    //        adhocResponse.status.code = APIStatus.failed;
                    //        adhocResponse.status.message += "legal charge amount limit exceeds;";
                    //        adhocResponse.status.flag = ProcessStatus.failed;
                    //        return adhocResponse;
                    //    }


                    //}

                    // }
                    //if (amt > 50000)
                    //{
                    //    objDbConnectionHandler.ExecuteNonQuery("update Adhoc_Collection_maker t set t.status='0' where t.loanid='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                    //    adhocResponse.status.message = "Max amount is 50000, Max limit exceeded";
                    //}
                    param1.Add("Loanid", adhocRequest.LoanId, DbType.String, ParameterDirection.Input, 25);
                    param1.Add("Userid", adhocRequest.User_Id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("inptdata", adhocRequest.Input_Data, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("inptcnt", adhocRequest.Input_cnt, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("Entrby", adhocRequest.Enterby, DbType.String, ParameterDirection.Input, 14);
                    param1.Add("Entrby_Remrks", adhocRequest.Enterby_Remarks, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("Req_ID", id, DbType.Int32, ParameterDirection.Input, 4000);

                    //param1.Add("Attachment", adhocRequest.Attachment, DbType.CL, ParameterDirection.Input, 14);
                    // param1.Add("Attachment_Extention", adhocRequest.Attachment_Extention, DbType.String, ParameterDirection.Input, 14);
                    // param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_Adhoc_Collection_maker", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                    strings = param1.Get<string>("OutputMessage").ToString();
                    string[] custDetails = strings.Split('^');

                    List<string> CMD = new List<string>();
                    List<string> CMD1 = new List<string>();
                    DynamicParameters dynamicParameters1 = new DynamicParameters();
                    DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
                    //int result1 = objDbConnectionHandler.ExecuteNonQuery("update ADHOC_COLLECTION_MAKER t set t.req_user_status=1 where t.userid='"+ adhocRequest.User_Id+ "' t.loanid='" + adhocRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (custDetails[1] == "1")
                    {
                        byte[] Data = null;
                        try
                        {
                            // int maxv = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.charge_id in (508,509,510,511,512,513,514) and t.product_id ='" + prod + "'", DbConnectionHandler.SQLMode.Query, null);
                            // int maxval = objDbConnectionHandler.ExecuteScalar<int>("select t.max_limit from CHARGE_BULK_MASTER t where t.ledger_id='" + request.chargeBulk[i].ledger + "'and t.product_id='" + prod + "'and t.subcode='" + request.chargeBulk[i].subcode + '", DbConnectionHandler.SQLMode.Query, null);
                            if (adhocRequest.Attachment != null)
                            {
                                Data = Convert.FromBase64String(adhocRequest.Attachment);
                                dynamicParameters1.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                                CMD1.Add("update Adhoc_Collection_maker set  Attachment=:data,Attachment_Extention='" + adhocRequest.Attachment_Extention + "' where Request_ID='" + id + "' and loanid='" + adhocRequest.LoanId + "'");
                                dynamicParameterList2[0] = dynamicParameters1;
                                int result2 = objDbConnectionHandler.ExecuteNonQuery(CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);

                            }

                        }
                        catch (Exception e)
                        {
                            adhocResponse.status.code = APIStatus.invalidParameterValue;
                            adhocResponse.status.message = "Please provide a valid document";
                            adhocResponse.status.flag = ProcessStatus.failed;
                            return adhocResponse;
                        }
                        objDbConnectionHandler.ExecuteNonQuery("update KEY_MASTER t set value= value+1  where t.firm_id='1' and t.branch_id='0' and t.module_id='4' and t.key_id='42'", DbConnectionHandler.SQLMode.Query, null);


                        adhocResponse.status.code = APIStatus.success;
                        adhocResponse.status.message = custDetails[0];
                        //Response.Message = "Success";
                        adhocResponse.status.flag = ProcessStatus.success;
                    }
                    else if (custDetails[1] == "0")
                    {
                        adhocResponse.status.code = APIStatus.alert;
                        adhocResponse.status.message = custDetails[0];
                        adhocResponse.status.flag = ProcessStatus.success;
                    }
                    else if (custDetails[1] == "2")
                    {
                        adhocResponse.status.code = APIStatus.failed;
                        adhocResponse.status.message = custDetails[0];
                        adhocResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        adhocResponse.status.code = APIStatus.success;
                        adhocResponse.status.message = custDetails[0];
                        adhocResponse.status.flag = ProcessStatus.success;
                        return adhocResponse;
                    }






                }


            }
            catch (Exception ex)
            {
                adhocResponse.status.code = APIStatus.exception;
                adhocResponse.status.message = "Internal Server Error";
                adhocResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc", adhocRequest.ToString(), ex.Message.ToString(), null);


            }
            return adhocResponse;
        }
        public GetResponse GetDetails(GetRequest getRequest)
        {
            GetResponse getResponse = new GetResponse();
            try
            {
                string query = string.Empty;
                string InputData = "select t.inputdata from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + getRequest.LoanId + "') and t.loanid='" + getRequest.LoanId + "' and t.status=2";
                string Input_Data = objDbConnectionHandler.GetRecord<string>(InputData, DbConnectionHandler.SQLMode.Query, null);
                if (Input_Data != "" && Input_Data != null)
                {

                    string[] inputdata = Input_Data.Split('~');
                    string chargeid = inputdata[0];
                    string mode = inputdata[2];
                    string m = "Credit";
                    if (mode == m)
                    {
                        getResponse.status.message = "No data found";
                        getResponse.status.flag = ProcessStatus.failed;
                        return getResponse;
                    }
                }
                if (Input_Data != "" && Input_Data != null)
                {
                    string[] inputdata = Input_Data.Split('~');
                    string chargeid = inputdata[0];
                    string mode = inputdata[2];
                    int chid = Convert.ToInt16(chargeid);
                    string[] chargeamount = inputdata[3].Split('^');
                    string amount = chargeamount[0];
                    decimal amt = Convert.ToDecimal(amount);
                    getResponse.amt = amt;
                    getResponse.chid = chid;
                    getResponse.mode = mode;
                    //string m = "Debit";
                    //if (mode == m)
                    //{
                    //    getResponse.status.message = "Requested through adhoc payable";
                    //    getResponse.status.flag = ProcessStatus.failed;
                    //    return getResponse;
                    //}

                    string charge = "select t.charge_description from CHARGE_MASTER t where t.charge_id='" + chid + "'";
                    string chrg = objDbConnectionHandler.GetRecord<string>(charge, DbConnectionHandler.SQLMode.Query, null);
                    getResponse.chrge = chrg;

                }
                query = "select t.loanid, t.userid, t.inputcnt, t.enterby, t.enterby_remarks, t.entered_date, t.attachment, t.attachment_extention,t.request_id from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + getRequest.LoanId + "') and t.loanid='" + getRequest.LoanId + "' and t.status=2";
                getResponse.get = objDbConnectionHandler.GetRecords<GetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (getResponse.get.Count > 0)
                {

                    getResponse.status.code = APIStatus.success;
                    getResponse.status.message = "Success";
                    getResponse.status.flag = ProcessStatus.success;
                    return getResponse;
                }
                else
                {
                    getResponse.status.code = APIStatus.no_Data_Found;
                    getResponse.status.message = "No Data Found";
                    getResponse.status.flag = ProcessStatus.success;
                    return getResponse;
                }
            }
            catch (Exception ex)
            {
                getResponse.status.flag = ProcessStatus.failed;
                getResponse.status.code = APIStatus.exception;
                getResponse.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);

                return getResponse;
            }
        }

        public AdhocResponse Approve(ApproveRequest approveRequest)
        {
            AdhocResponse adhocResponse = new AdhocResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                // string enterby = "select t.enterby from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + approveRequest.LoanId + "') and t.loanid='" + approveRequest.LoanId + "'";
                List<string> CMD = new List<string>();
                int result = 0;
                string query = "select t.enterby from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + approveRequest.LoanId + "') and t.loanid='" + approveRequest.LoanId + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                //string query1 = "select t.req_user_status from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + approveRequest.LoanId + "') and t.loanid='" + approveRequest.LoanId + "'";
                //int req_stat = objDbConnectionHandler.ExecuteScalar<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                string InputData = "select t.inputdata from ADHOC_COLLECTION_MAKER t where t.loanid='" + approveRequest.LoanId + "'";
                string Input_Data = objDbConnectionHandler.GetRecord<string>(InputData, DbConnectionHandler.SQLMode.Query, null);
                string[] inputdata = Input_Data.Split('~');
                string mode = inputdata[2];
                //string m = "Debit";
                //if(mode==m)
                //{
                //    adhocResponse.status.message = "Requested through adhoc payable";
                //    adhocResponse.status.flag = ProcessStatus.failed;
                //    return adhocResponse;
                //}
                if (enterby.ToString() == approveRequest.User_Id.ToString())
                {
                    adhocResponse.status.message = "Maker and Author should not be same";
                    adhocResponse.status.flag = ProcessStatus.failed;
                    return adhocResponse;
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("LoanId", approveRequest.LoanId, DbType.String, ParameterDirection.Input, 25);
                param1.Add("UserId", approveRequest.User_Id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("InputData", approveRequest.Input_Data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("Inputcnt", approveRequest.Input_cnt, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("Approvedby", approveRequest.approvedby, DbType.String, ParameterDirection.Input, 14);
                param1.Add("Approved_remarks", approveRequest.approved_remarks, DbType.String, ParameterDirection.Input, 14);
                param1.Add("Req_ID", approveRequest.req_ID, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("ApprStatus", approveRequest.apprstatus, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Adhoc_Collection_Approve", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                string[] custDetails = strings.Split('^');
                if (custDetails[1] == "1")
                {
                    adhocResponse.status.code = APIStatus.success;
                    adhocResponse.status.message = custDetails[0];
                    adhocResponse.status.flag = ProcessStatus.success;

                }
                if (custDetails[1] == "0")
                {
                    adhocResponse.status.code = APIStatus.alert;
                    adhocResponse.status.message = custDetails[0];
                    adhocResponse.status.flag = ProcessStatus.success;
                }
                if (custDetails[1] == "2")
                {
                    adhocResponse.status.code = APIStatus.failed;
                    adhocResponse.status.message = custDetails[0];
                    adhocResponse.status.flag = ProcessStatus.failed;
                }

                return adhocResponse;

            }
            catch (Exception ex)
            {
                adhocResponse.status.code = APIStatus.exception;
                adhocResponse.status.message = "Internal Server Error";
                adhocResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc", approveRequest.ToString(), ex.Message.ToString(), null);

                return adhocResponse;
            }
        }

        public ViewerResponse Viewer(ViewerRequest viewerRequest)
        {
            ViewerResponse viewerResponse = new ViewerResponse();
            ViewerProperties vw = new ViewerProperties();

            try
            {
                string query = string.Empty;
                string InputData = "select t.inputdata from ADHOC_COLLECTION_MAKER t where t.loanid='" + viewerRequest.LoanId + "'";
                string Input_Data = objDbConnectionHandler.GetRecord<string>(InputData, DbConnectionHandler.SQLMode.Query, null);
                string[] inputdata = Input_Data.Split('~');
                string chargeid = inputdata[0];
                string mode = inputdata[2];
                int chid = Convert.ToInt16(chargeid);
                string[] chargeamount = inputdata[3].Split('^');
                string amount = chargeamount[0];
                decimal amt = Convert.ToDecimal(amount);
                viewerResponse.amt = amt;
                viewerResponse.chid = chid;
                viewerResponse.mode = mode;
                string charge = "select t.charge_description from CHARGE_MASTER t where t.charge_id='" + chid + "'";
                string chrg = objDbConnectionHandler.GetRecord<string>(charge, DbConnectionHandler.SQLMode.Query, null);
                viewerResponse.chrge = chrg;
                query = "select t.loanid,t.inputdata,t.userid, t.enterby, t.enterby_remarks, t.entered_date,t.approved_by,t.approved_date,t.approved_remarks,t.attachment, t.attachment_extention from ADHOC_COLLECTION_MAKER t where t.loanid='" + viewerRequest.LoanId + "'";
                viewerResponse.Viewer = objDbConnectionHandler.GetRecords<ViewerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (viewerResponse.Viewer.Count > 0)
                {

                    viewerResponse.status.code = APIStatus.success;
                    viewerResponse.status.message = "Success";
                    viewerResponse.status.flag = ProcessStatus.success;
                    return viewerResponse;
                }
                else
                {
                    viewerResponse.status.code = APIStatus.no_Data_Found;
                    viewerResponse.status.message = "No Data Found";
                    viewerResponse.status.flag = ProcessStatus.success;
                    return viewerResponse;
                }
            }
            catch (Exception ex)
            {
                viewerResponse.status.flag = ProcessStatus.failed;
                viewerResponse.status.code = APIStatus.exception;
                viewerResponse.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);


            }
            return viewerResponse;
        }

        public casetypeResponse Casetype(casetypeRequest casetypRequest)
        {
            casetypeResponse casetypResponse = new casetypeResponse();
            // ViewerProperties vw = new ViewerProperties();

            try
            {
                string query = string.Empty;
                //string InputData = "select t.inputdata from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + casetypRequest.LoanId + "') and  t.loanid='" + casetypRequest.LoanId + "'";
                //string Input_Data = objDbConnectionHandler.GetRecord<string>(InputData, DbConnectionHandler.SQLMode.Query, null);
                //string[] inputdata = Input_Data.Split('~');
                //string chargeid = inputdata[0];
                //string mode = inputdata[2];
                //int chid = Convert.ToInt16(chargeid);
                //string[] chargeamount = inputdata[3].Split('^');
                //string amount = chargeamount[0];
                //decimal amt = Convert.ToDecimal(amount);
                //casetypResponse.amt = amt;
                //casetypResponse.chid = chid;
                // viewerResponse.mode = mode;
                string charge = "select t.charge_description from CHARGE_MASTER t where t.charge_id='" + casetypRequest.CasetypeID + "'";
                string chrg = objDbConnectionHandler.GetRecord<string>(charge, DbConnectionHandler.SQLMode.Query, null);
                casetypResponse.chrge = chrg;
                string legcharge = "select t.charge_description from CHARGE_BULK_MASTER t where t.charge_id='" + casetypRequest.CasetypeID + "'";
                string lgchrg = objDbConnectionHandler.GetRecord<string>(charge, DbConnectionHandler.SQLMode.Query, null);
                int casetpid = 16;
                string ctpid = Convert.ToString(casetpid);
                if (casetypRequest.CasetypeID == ctpid)
                {
                    casetypResponse.status.code = APIStatus.success;
                    casetypResponse.status.message = "Given amount is less than limit";
                    casetypResponse.status.flag = ProcessStatus.success;
                    return casetypResponse;

                }
                //query = "select t.loanid, t.userid, t.enterby, t.enterby_remarks, t.entered_date,t.approved_by,t.approved_date,t.approved_remarks,t.attachment, t.attachment_extention from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + viewerRequest.LoanId + "') and t.loanid='" + viewerRequest.LoanId + "'";
                //casetypResponse.Viewer = objDbConnectionHandler.GetRecords<ViewerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (casetypRequest.Charge_ID == 16)
                {
                    string legalcharge = "select t.max_limit from CHARGE_BULK_MASTER t where t.charge_id='" + casetypRequest.CasetypeID + "'";
                    string legal_charge = objDbConnectionHandler.GetRecord<string>(legalcharge, DbConnectionHandler.SQLMode.Query, null);
                    decimal legal_amount = Convert.ToDecimal(legal_charge);
                    decimal pending_amount = objDbConnectionHandler.ExecuteScalar<int>("SELECT nvl(sum(t.charge_amount),0) charge_amount from loan_charge_detail t where t.loan_id ='" + casetypRequest.LoanId + "' and t.charge_id='" + casetypRequest.CasetypeID + "' and t.charge_date>'28/May/2024'", DbConnectionHandler.SQLMode.Query, null);
                    decimal totamount = pending_amount + casetypRequest.Charge_amount;
                    if (casetypRequest.Charge_amount <= legal_amount)
                    {
                        //int count = objDbConnectionHandler.ExecuteScalar<int>("select count(t.loanid)from ADHOC_COLLECTION_MAKER t where t.loanid ='" + casetypRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                        //if(count>1)
                        //{
                        //    decimal totalAmount = 0;
                        //    for (int i = 0; i < chargeamount.Length; i++)
                        //    {
                        //        string[] chargeParts = charge.Split('|');
                        //        decimal chargeAmount;
                        //        if (decimal.TryParse(chargeParts[0], out chargeAmount))
                        //        {
                        //            totalAmount += chargeAmount;
                        //        }
                        //    }

                        //    casetypResponse.amt = totalAmount;



                        if (totamount < legal_amount)
                        {

                            casetypResponse.status.code = APIStatus.success;
                            casetypResponse.status.message = "Given amount is less than limit";
                            casetypResponse.status.flag = ProcessStatus.success;
                            return casetypResponse;
                        }
                        else
                        {
                            casetypResponse.status.code = APIStatus.failed;
                            casetypResponse.status.message = "Given amount is greater than limit";
                            casetypResponse.status.flag = ProcessStatus.failed;
                            return casetypResponse;
                        }
                    }
                }
                else
                {

                    casetypResponse.status.code = APIStatus.failed;
                    casetypResponse.status.message = "Given amount is greater than limit";
                    casetypResponse.status.flag = ProcessStatus.failed;
                    return casetypResponse;

                }



                //if(casetypRequest.Charge_ID == 15)
                //{
                //    int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + casetypRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                //    string seizingcharge = "select t.max_limit from CHARGE_BULK_MASTER t where t.charge_id='15' and t.product_id='"+ prod + "'";
                //    string seizing_charge = objDbConnectionHandler.GetRecord<string>(seizingcharge, DbConnectionHandler.SQLMode.Query, null);
                //    decimal seizing_amount = Convert.ToDecimal(seizing_charge);
                //    if (casetypRequest.Charge_amount < seizing_amount)
                //    {

                //        casetypResponse.status.code = APIStatus.success;
                //        casetypResponse.status.message = "Given amount is less than limit";
                //        casetypResponse.status.flag = ProcessStatus.success;
                //        return casetypResponse;
                //    }
                //    else
                //    {
                //        casetypResponse.status.code = APIStatus.failed;
                //        casetypResponse.status.message = "Given amount is greater than limit";
                //        casetypResponse.status.flag = ProcessStatus.failed;
                //        return casetypResponse;
                //    }
                //}
            }
            catch (Exception ex)
            {
                casetypResponse.status.flag = ProcessStatus.failed;
                casetypResponse.status.code = APIStatus.exception;
                casetypResponse.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);

            }
            return casetypResponse;

        }

        public seizingResponse seizing(seizingRequest seizRequest)
        {
            seizingResponse seizResponse = new seizingResponse();
            // ViewerProperties vw = new ViewerProperties();

            try
            {
                string query = string.Empty;
                //string InputData = "select t.inputdata from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + seizRequest.LoanId + "') and t.loanid='" + seizRequest.LoanId + "'";
                //string Input_Data = objDbConnectionHandler.GetRecord<string>(InputData, DbConnectionHandler.SQLMode.Query, null);
                //string[] inputdata = Input_Data.Split('~');
                //string chargeid = inputdata[0];
                //string mode = inputdata[2];
                //int chid = Convert.ToInt16(chargeid);
                //string[] chargeamount = inputdata[3].Split('^');
                //string amount = chargeamount[0];
                //decimal amt = Convert.ToDecimal(amount);
                //casetypResponse.amt = amt;
                //casetypResponse.chid = chid;
                // viewerResponse.mode = mode;
                string charge = "select t.charge_description from CHARGE_MASTER t where t.charge_id='" + seizRequest.Charge_ID + "'";
                string chrg = objDbConnectionHandler.GetRecord<string>(charge, DbConnectionHandler.SQLMode.Query, null);
                seizResponse.chrge = chrg;
                //query = "select t.loanid, t.userid, t.enterby, t.enterby_remarks, t.entered_date,t.approved_by,t.approved_date,t.approved_remarks,t.attachment, t.attachment_extention from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + viewerRequest.LoanId + "') and t.loanid='" + viewerRequest.LoanId + "'";
                //casetypResponse.Viewer = objDbConnectionHandler.GetRecords<ViewerProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (seizRequest.Charge_ID == 15)
                {
                    decimal pending_amount = objDbConnectionHandler.ExecuteScalar<int>("SELECT nvl(sum(t.charge_amount),0) charge_amount from loan_charge_detail t where t.loan_id ='" + seizRequest.LoanId + "' and t.charge_id='" + seizRequest.Charge_ID + "' and t.charge_date>'28/May/2024'", DbConnectionHandler.SQLMode.Query, null);
                    decimal totamount = pending_amount + seizRequest.Charge_amount;
                    int prod = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + seizRequest.LoanId + "'", DbConnectionHandler.SQLMode.Query, null);
                    string seizingcharge = "select t.max_limit from CHARGE_BULK_MASTER t where t.charge_id='15' and t.product_id='" + prod + "'";
                    string seizing_charge = objDbConnectionHandler.GetRecord<string>(seizingcharge, DbConnectionHandler.SQLMode.Query, null);
                    decimal seizing_amount = Convert.ToDecimal(seizing_charge);
                    if (seizRequest.Charge_amount <= seizing_amount)
                    {
                        if (totamount < seizing_amount)
                        {

                            seizResponse.status.code = APIStatus.success;
                            seizResponse.status.message = "Given amount is less than limit";
                            seizResponse.status.flag = ProcessStatus.success;
                            return seizResponse;
                        }
                        else
                        {
                            seizResponse.status.code = APIStatus.failed;
                            seizResponse.status.message = "Given amount is greater than limit";
                            seizResponse.status.flag = ProcessStatus.failed;
                            return seizResponse;
                        }
                    }
                    else
                    {

                        seizResponse.status.code = APIStatus.failed;
                        seizResponse.status.message = "Given amount is greater than limit";
                        seizResponse.status.flag = ProcessStatus.failed;
                        return seizResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                seizResponse.status.flag = ProcessStatus.failed;
                seizResponse.status.code = APIStatus.exception;
                seizResponse.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);

            }
            return seizResponse;

        }
        public legalchargesResponse legalcharges(legalchargesRequest legalchargeRequest)
        {
            legalchargesResponse legalchargeResponse = new legalchargesResponse();
            // ViewerProperties vw = new ViewerProperties();

            try
            {
                string query = string.Empty;
                query = "select distinct t.charge_id,t.charge_description from CHARGE_BULK_MASTER t where t.charge_id not in (35,15)";
                legalchargeResponse.legal = objDbConnectionHandler.GetRecords<legalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (legalchargeResponse.legal.Count > 0)
                {

                    legalchargeResponse.status.code = APIStatus.success;
                    legalchargeResponse.status.message = "Success";
                    legalchargeResponse.status.flag = ProcessStatus.success;
                    return legalchargeResponse;
                }
                else
                {
                    legalchargeResponse.status.code = APIStatus.no_Data_Found;
                    legalchargeResponse.status.message = "No Data Found";
                    legalchargeResponse.status.flag = ProcessStatus.success;
                    return legalchargeResponse;
                }
            }
            catch (Exception ex)
            {
                legalchargeResponse.status.flag = ProcessStatus.failed;
                legalchargeResponse.status.code = APIStatus.exception;
                legalchargeResponse.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);


            }
            return legalchargeResponse;
        }

        public GetResponse Receivablegetdetails(GetRequest getRequest)
        {
            GetResponse getResponse = new GetResponse();
            try
            {
                string query = string.Empty;
                string InputData = "select t.inputdata from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + getRequest.LoanId + "') and t.loanid='" + getRequest.LoanId + "' and t.status=2";
                string Input_Data = objDbConnectionHandler.GetRecord<string>(InputData, DbConnectionHandler.SQLMode.Query, null);
                if (Input_Data != "" && Input_Data != null)
                {

                    string[] inputdata = Input_Data.Split('~');
                    string chargeid = inputdata[0];
                    string mode = inputdata[2];
                    string m = "Debit";
                    if (mode == m)
                    {
                        getResponse.status.message = "No data found";
                        getResponse.status.flag = ProcessStatus.failed;
                        return getResponse;
                    }
                }
                if (Input_Data != "" && Input_Data != null)
                {

                    string[] inputdata = Input_Data.Split('~');
                    string chargeid = inputdata[0];
                    string mode = inputdata[2];
                    int chid = Convert.ToInt16(chargeid);
                    string[] chargeamount = inputdata[3].Split('^');
                    string amount = chargeamount[0];
                    decimal amt = Convert.ToDecimal(amount);
                    getResponse.amt = amt;
                    getResponse.chid = chid;
                    getResponse.mode = mode;



                    string charge = "select t.charge_description from CHARGE_MASTER t where t.charge_id='" + chid + "'";
                    string chrg = objDbConnectionHandler.GetRecord<string>(charge, DbConnectionHandler.SQLMode.Query, null);
                    getResponse.chrge = chrg;

                }
                query = "select t.loanid, t.userid, t.inputcnt, t.enterby, t.enterby_remarks, t.entered_date, t.attachment, t.attachment_extention,t.request_id from ADHOC_COLLECTION_MAKER t where t.request_id in(select max(tt.request_id) from ADHOC_COLLECTION_MAKER tt where tt.loanid='" + getRequest.LoanId + "') and t.loanid='" + getRequest.LoanId + "' and t.status=2";
                getResponse.get = objDbConnectionHandler.GetRecords<GetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (getResponse.get.Count > 0)
                {

                    getResponse.status.code = APIStatus.success;
                    getResponse.status.message = "Success";
                    getResponse.status.flag = ProcessStatus.success;
                    return getResponse;
                }
                else
                {
                    getResponse.status.code = APIStatus.no_Data_Found;
                    getResponse.status.message = "No Data Found";
                    getResponse.status.flag = ProcessStatus.success;
                    return getResponse;
                }
            }
            catch (Exception ex)
            {
                getResponse.status.flag = ProcessStatus.failed;
                getResponse.status.code = APIStatus.exception;
                getResponse.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);

                return getResponse;
            }
        }


        public GetChrgDtlsResponse GetChrgDetails(GetChrgDtlsRequest chargeRequest)
        {
            GetChrgDtlsResponse chrgResponse = new GetChrgDtlsResponse();
            try
            {
                string query = string.Empty;
                query = "select CHARGE_ID,CHARGE_CODE,CHARGE_DESCRIPTION from CHARGE_MASTER_NEW where FIRM_ID=" + chargeRequest.Firm_Id + " and STATUS_ID=" + chargeRequest.Status_Id + " and PRODUCT_ID= " + chargeRequest.Product_Id + " and receivable_code>0 order by CHARGE_DESCRIPTION";
                List<GetChargeDtlsProperties> chargeProperties = objDbConnectionHandler.GetRecords<GetChargeDtlsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (chargeProperties != null)
                {
                    chrgResponse.GetChrgDtlsProperties = chargeProperties;
                    chrgResponse.status.code = APIStatus.success;
                    chrgResponse.status.message = "Success";
                    chrgResponse.status.flag = ProcessStatus.success;
                    return chrgResponse;
                }
                else
                {
                    chrgResponse.status.code = APIStatus.no_Data_Found;
                    chrgResponse.status.message = "No Data Found";
                    chrgResponse.status.flag = ProcessStatus.success;
                    return chrgResponse;
                }
            }
            catch (Exception ex)
            {
                chrgResponse.status.flag = ProcessStatus.failed;
                chrgResponse.status.code = APIStatus.exception;
                chrgResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Adhoc/ChargeDtls", chargeRequest.ToString(), ex.Message.ToString(), null);

                return chrgResponse;
            }

        }













    }
}

