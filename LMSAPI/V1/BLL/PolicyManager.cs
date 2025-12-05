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
namespace LMSAPI.V1.BLL
{
    public class PolicyManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PolicyResponse GetPolicies(GeneralRequest _generalRequest,int flag)
        {
            PolicyResponse policyResponse = new PolicyResponse();            
            string query = string.Empty;
            try
            {
                if (flag==1)
                    query = "select POLICY_ID,policy_type as POLICY_NAME from policy_mst where (status_id = 1 or status_id = 3)  and FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by POLICY_type";
                
                List<PolicyProperties> policyList = objDbConnectionHandler.GetRecords<PolicyProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (policyList.Count() > 0)
                {
                    policyResponse.policyList = policyList;
                    policyResponse.status.code = APIStatus.success;
                    policyResponse.status.message = "Success";
                    policyResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    policyResponse.status.code = APIStatus.no_Data_Found;
                    policyResponse.status.message = "No Data Found";
                    policyResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                policyResponse.status.flag = ProcessStatus.failed;
                policyResponse.status.code = APIStatus.exception;
                policyResponse.status.message = "Internal Server Error";
            }
            return policyResponse;
        }
        public PolicyResponse AddFormFieldRangeDetails(PolicyRequest _policyRequest)
        {
           
            objDbConnectionHandler = new DbConnectionHandler();

            PolicyResponse policyResponse = new PolicyResponse();
            try
            {
                int policy_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 50 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                int policy_Dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 51 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 50");
                _CMD.Add("update key_master set value = value+" + _policyRequest.POLICY_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 ");
                _CMD.Add("insert into policy_master(FIRM_ID,POLICY_ID,POLICY_NAME,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _policyRequest.FIRM_ID + "," + policy_id + ",'" + _policyRequest.POLICY_NAME + "'," + _policyRequest.STATUS_ID + ",'" + _policyRequest.ENTERED_BY + "',sysdate)");

                for (int count = 0; count <= _policyRequest.POLICY_DETAILS.Count() - 1; count++)
                {
                    _CMD.Add("insert into policy_details(FIRM_ID,POLICY_DETAILS_ID,POLICY_ID,FIELD_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _policyRequest.FIRM_ID + "," + policy_Dtls_id + "," + policy_id + "," + _policyRequest.STATUS_ID + ",'" + _policyRequest.ENTERED_BY + "',sysdate)");
                    policy_Dtls_id += 1;
                }














                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    policyResponse.status.code = APIStatus.success;
                    policyResponse.status.message = "Success";
                    policyResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    policyResponse.status.code = APIStatus.failed;
                    policyResponse.status.message = "Insertion Failed";
                    policyResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                policyResponse.status.flag = ProcessStatus.failed;
                policyResponse.status.code = APIStatus.exception;
                policyResponse.status.message = "Internal Server Error";
            }
            return policyResponse;
        }
        //public FormFieldRangeResponse UpdateFormFieldRangeDetails(FormFieldRangeRequest _formFieldRangeRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();

        //    FormFieldRangeResponse formFieldRangeResponse = new FormFieldRangeResponse();
        //    if (_formFieldRangeRequest.FIELD_ID == 0)
        //    {
        //        formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        formFieldRangeResponse.status.code = APIStatus.invalidParameterValue;
        //        formFieldRangeResponse.status.message = "invalid field id";
        //        return formFieldRangeResponse;
        //    }
        //    if (_formFieldRangeRequest.MODIFIED_BY == string.Empty)
        //    {
        //        formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        formFieldRangeResponse.status.code = APIStatus.invalidParameterValue;
        //        formFieldRangeResponse.status.message = "Please enter Modified By";
        //        return formFieldRangeResponse;
        //    }
        //    try
        //    {

        //        int form_field_range_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 50 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

        //        List<string> _CMD = new List<string>();
        //        _CMD.Clear();
        //        _CMD.Add("insert into FORM_FIELD_RANGE_DTLS_HIS select * from FORM_FIELD_RANGE_DTLS where FIELD_ID = " + _formFieldRangeRequest.FIELD_ID + "");
        //        _CMD.Add("Delete from FORM_FIELD_RANGE_DTLS where FIELD_ID = " + _formFieldRangeRequest.FIELD_ID + "");
        //        _CMD.Add("update key_master set value = value+" + _formFieldRangeRequest.RANGE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 50");
        //        for (int count = 0; count <= _formFieldRangeRequest.RANGE_DETAILS.Count() - 1; count++)
        //        {
        //            _CMD.Add("insert into FORM_FIELD_RANGE_DTLS(FIRM_ID,FIELD_ID,FORM_FIELD_RANGE_ID,TYPE_ID,RANGE_FROM,RANGE_TO,STATUS_ID,MODIFIED_BY,MODIFIED_DATE)values(" + _formFieldRangeRequest.FIRM_ID + "," + _formFieldRangeRequest.FIELD_ID + "," + form_field_range_id + "," + _formFieldRangeRequest.RANGE_DETAILS[count].TYPE_ID + "," + _formFieldRangeRequest.RANGE_DETAILS[count].RANGE_FROM + "," + _formFieldRangeRequest.RANGE_DETAILS[count].RANGE_TO + "," + _formFieldRangeRequest.STATUS_ID + ",'" + _formFieldRangeRequest.MODIFIED_BY + "',sysdate)");
        //            form_field_range_id += 1;
        //        }
        //        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        if (result > 0)
        //        {
        //            formFieldRangeResponse.status.code = APIStatus.success;
        //            formFieldRangeResponse.status.message = "Success";
        //            formFieldRangeResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            formFieldRangeResponse.status.code = APIStatus.failed;
        //            formFieldRangeResponse.status.message = "Insertion Failed";
        //            formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        formFieldRangeResponse.status.code = APIStatus.exception;
        //        formFieldRangeResponse.status.message = ex.Message;
        //    }
        //    return formFieldRangeResponse;
        //}
        //public FormFieldRangeResponse DeleteFormFieldRangeDetails(FormFieldRangeRequest _formFieldRangeRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    FormFieldRangeResponse formFieldRangeResponse = new FormFieldRangeResponse();
        //    if (_formFieldRangeRequest.FIELD_ID == 0)
        //    {
        //        formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        formFieldRangeResponse.status.code = APIStatus.invalidParameterValue;
        //        formFieldRangeResponse.status.message = "invalid field id";
        //        return formFieldRangeResponse;
        //    }
        //    if (_formFieldRangeRequest.MODIFIED_BY == string.Empty)
        //    {
        //        formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        formFieldRangeResponse.status.code = APIStatus.invalidParameterValue;
        //        formFieldRangeResponse.status.message = "Please enter Modified By";
        //        return formFieldRangeResponse;
        //    }
        //    try
        //    {
        //        List<string> _CMD = new List<string>();
        //        _CMD.Clear();
        //        _CMD.Add("insert into FORM_FIELD_RANGE_DTLS_HIS select * from FORM_FIELD_RANGE_DTLS where FIELD_ID = " + _formFieldRangeRequest.FIELD_ID + "");
        //        _CMD.Add("update FORM_FIELD_RANGE_DTLS set STATUS_ID = " + _formFieldRangeRequest.STATUS_ID + ",MODIFIED_BY = '" + _formFieldRangeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where FIELD_ID = " + _formFieldRangeRequest.FIELD_ID + "");
        //        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        if (result > 0)
        //        {
        //            formFieldRangeResponse.status.code = APIStatus.success;
        //            formFieldRangeResponse.status.message = "Success";
        //            formFieldRangeResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            formFieldRangeResponse.status.code = APIStatus.failed;
        //            formFieldRangeResponse.status.message = "Deletion Failed";
        //            formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        formFieldRangeResponse.status.flag = ProcessStatus.failed;
        //        formFieldRangeResponse.status.code = APIStatus.exception;
        //        formFieldRangeResponse.status.message = ex.Message;
        //    }
        //    return formFieldRangeResponse;
        //}


        public PolicyChkResponse GetPOlicyChkDetails(PolicyInputRequest _policyInputRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            PolicyChkResponse policyChkResponse = new PolicyChkResponse();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("policy_id", _policyInputRequest.POLICY_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("input_details", _policyInputRequest.INPUT_DETAILS, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("productid", _policyInputRequest.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);

                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("PROC_POLICY_DEVIATION", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();           
                if (strings != string.Empty)
                {
                    string[] data = strings.Split('^');
                    policyChkResponse.OutputValue = Convert.ToString(data[0]);
                    policyChkResponse.DESCR = Convert.ToString(data[1]); 

                    policyChkResponse.status.code = APIStatus.success;
                    policyChkResponse.status.message = "Success";
                    policyChkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    policyChkResponse.status.code = APIStatus.no_Data_Found;
                    policyChkResponse.status.message = "No Data Found";
                    policyChkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                policyChkResponse.status.flag = ProcessStatus.failed;
                policyChkResponse.status.code = APIStatus.exception;
                policyChkResponse.status.message = "Internal Server Error";
            }
            return policyChkResponse;
        }
        //public PolicyChkResponse GetPOlicyDetails(PolicyDataRequest _policyDataRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    PolicyChkResponse policyChkResponse = new PolicyChkResponse();
        //    try
        //    {
        //        string data = objDbConnectionHandler.GetRecord<string>("select fn_policy_chk('" + _policyDataRequest.INPUT_DETAILS + "')  from dual", DbConnectionHandler.SQLMode.Query, null);

        //        if (data != string.Empty)
        //        {
        //            policyChkResponse.DESCR = data;
        //            policyChkResponse.status.code = APIStatus.success;
        //            policyChkResponse.status.message = "Success";
        //            policyChkResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            policyChkResponse.status.code = APIStatus.no_Data_Found;
        //            policyChkResponse.status.message = "No Data Found";
        //            policyChkResponse.status.flag = ProcessStatus.success;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        policyChkResponse.status.flag = ProcessStatus.failed;
        //        policyChkResponse.status.code = APIStatus.exception;
        //        policyChkResponse.status.message = ex.Message;
        //    }
        //    return policyChkResponse;
        //}
        public UserSMSEmailResponse UserSendSMS(UserSMSEmailRequest _userSMSEmailRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            UserSMSEmailResponse userSMSEmailResponse = new UserSMSEmailResponse();
            try
            {
                string query = "select t1.function_id,t2.role_id,t3.user_id,t4.contactno,t4.emailid from notification_mst t1,role_function_details t2,user_role_details t3,user_master t4 where t1.to_function_id = t2.function_id and t2.role_id = t3.role_id and t3.user_id = t4.user_id and t1.FIRM_ID = " + _userSMSEmailRequest.FIRM_ID + " order by t3.user_id";
                SMSRequest smsRequest = new SMSRequest();
                SMSManager sMSManager = new SMSManager();
                
                List<UserSMSEmailProperties> userSMSEmailList = objDbConnectionHandler.GetRecords<UserSMSEmailProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                foreach (UserSMSEmailProperties userSMSEmailProperties in userSMSEmailList)
                {
                    smsRequest = new SMSRequest();

                    smsRequest.Message = _userSMSEmailRequest.Message;
                    smsRequest.mobileNo = userSMSEmailProperties.CONTACTNO;
                    smsRequest.accountType = GlobalValues.GlobalVariables.Constants.SMSAccMode.normal;
                    smsRequest.FIRM_ID = _userSMSEmailRequest.FIRM_ID;
                    string smsResponse = sMSManager.SendSMS(smsRequest);
                    if (smsResponse != string.Empty)
                    {
                        List<string> _CMD = new List<string>();
                        _CMD.Clear();
                        int smslogid = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 64 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 64");
                        _CMD.Add("insert into SMSLOG(FIRM_ID,SMSLOG_ID,SMS_DATE,SMS_MESSAGE,SMS_MOBILE_NO,SMS_OUTPUT_MESSAGE,ENTERED_BY,ENTERED_DATE)values(" + _userSMSEmailRequest.FIRM_ID + "," + smslogid + ",sysdate,'" + _userSMSEmailRequest.Message + "','" + userSMSEmailProperties.CONTACTNO + "','" + smsResponse + "', '" + _userSMSEmailRequest.ENTERED_BY + "',sysdate)");
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);                        
                    }                   
                }
                userSMSEmailResponse.status.code = APIStatus.success;
                userSMSEmailResponse.status.message = "Success";
                userSMSEmailResponse.status.flag = ProcessStatus.success;               
            }
            catch (Exception ex)
            {
                userSMSEmailResponse.status.flag = ProcessStatus.failed;
                userSMSEmailResponse.status.code = APIStatus.exception;
                userSMSEmailResponse.status.message = "Internal Server Error";
            }
            return userSMSEmailResponse;
        }
        public UserSMSEmailResponse UserSendEmailDetails(UserSMSEmailRequest _userSMSEmailRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            UserSMSEmailResponse userSMSEmailResponse = new UserSMSEmailResponse();
            try
            {
                string query = "select t1.to_function_id,t2.role_id,t3.user_id,t4.contactno,t4.emailid from notification_mst t1,role_function_details t2,user_role_details t3,user_master t4 where t1.to_function_id = t2.function_id and t2.role_id = t3.role_id and t3.user_id = t4.user_id and t1.FIRM_ID = " + _userSMSEmailRequest.FIRM_ID + " order by t3.user_id";
                SMSRequest smsRequest = new SMSRequest();
                SMSManager sMSManager = new SMSManager();               
                List<UserSMSEmailProperties> userSMSEmailList = objDbConnectionHandler.GetRecords<UserSMSEmailProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                foreach (UserSMSEmailProperties userSMSEmailProperties in userSMSEmailList)
                {
                    smsRequest = new SMSRequest();

                    smsRequest.Message = _userSMSEmailRequest.Message;
                    smsRequest.mobileNo = userSMSEmailProperties.CONTACTNO;
                    smsRequest.accountType = GlobalValues.GlobalVariables.Constants.SMSAccMode.normal;
                    smsRequest.FIRM_ID = _userSMSEmailRequest.FIRM_ID;
                    string smsResponse = sMSManager.SendSMS(smsRequest);
                    if (smsResponse != string.Empty)
                    {
                        List<string> _CMD = new List<string>();
                        _CMD.Clear();
                        int smslogid = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 64 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 64");
                        _CMD.Add("insert into SMSLOG(FIRM_ID,SMSLOG_ID,SMS_DATE,SMS_MESSAGE,SMS_MOBILE_NO,SMS_OUTPUT_MESSAGE,ENTERED_BY,ENTERED_DATE)values(" + _userSMSEmailRequest.FIRM_ID + "," + smslogid + ",sysdate,'" + _userSMSEmailRequest.Message + "','" + userSMSEmailProperties.CONTACTNO + "','" + smsResponse + "', '" + _userSMSEmailRequest.ENTERED_BY + "',sysdate)");
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    }
                }
                userSMSEmailResponse.status.code = APIStatus.success;
                userSMSEmailResponse.status.message = "Success";
                userSMSEmailResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                userSMSEmailResponse.status.flag = ProcessStatus.failed;
                userSMSEmailResponse.status.code = APIStatus.exception;
                userSMSEmailResponse.status.message = "Internal Server Error";
            }
            return userSMSEmailResponse;
        }
        public PolicyChkResponse GetPOlicyChkDtls(PolicyInputRequest _policyInputRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            PolicyChkResponse policyChkResponse = new PolicyChkResponse();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("policy_id", _policyInputRequest.POLICY_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("input_details", _policyInputRequest.INPUT_DETAILS, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("productid", _policyInputRequest.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);

                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("PROC_POLICY_DEVIATION_TEMP", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != string.Empty)
                {
                    string[] data = strings.Split('^');
                    policyChkResponse.OutputValue = Convert.ToString(data[0]);
                    policyChkResponse.DESCR = Convert.ToString(data[1]);

                    policyChkResponse.status.code = APIStatus.success;
                    policyChkResponse.status.message = "Success";
                    policyChkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    policyChkResponse.status.code = APIStatus.no_Data_Found;
                    policyChkResponse.status.message = "No Data Found";
                    policyChkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                policyChkResponse.status.flag = ProcessStatus.failed;
                policyChkResponse.status.code = APIStatus.exception;
                policyChkResponse.status.message = "Internal Server Error";
            }
            return policyChkResponse;
        }
    }
}
