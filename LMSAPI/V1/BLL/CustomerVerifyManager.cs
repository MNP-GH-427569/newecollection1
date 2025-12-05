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
    public class CustomerVerifyManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public CustomerVerifyResponse AddCustomerVerifyDetails(CustomerVerifyDataRequest customerVerifyDataRequest)
        {
            CustomerVerifyResponse customerVerifyResponse = new CustomerVerifyResponse();
            List<string> cmd = new List<string>();
            try
            {
                int count = 0;
               // count = dbConnectionHandler.GetRecord<int>("select count(*) from customer a where a.cust_id='" + customerVerifyDataRequest.custId + "'", DbConnectionHandler.SQLMode.Query, null);
                //if (count == 0)
                //{
                //    customerVerifyResponse.status.code = APIStatus.invalidParameterValue;
                //    customerVerifyResponse.status.message = "Please provide a valid customer id";
                //    customerVerifyResponse.status.flag = ProcessStatus.success;
                //    return customerVerifyResponse;
                //}
                count = dbConnectionHandler.GetRecord<int>("select count(*) from customer_verify_dtl a where a.cust_id='" + customerVerifyDataRequest.custId + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    cmd.Add("insert into customer_verify_dtl(cust_id,cust_name,source_id,name_pan,pan_match,name_bank,bank_match,pan_flag,bank_flag,status_id,verify_comments,enter_date,enter_by,verified_date,verified_by)" +
                            "values('" + customerVerifyDataRequest.custId + "', '" + customerVerifyDataRequest.CustomerName + "', " + customerVerifyDataRequest.SourecID + ", '" + customerVerifyDataRequest.PANHolderName + "'," +
                            " " + customerVerifyDataRequest.PANMatch + ", '" + customerVerifyDataRequest.BankAccountHolderName + "', " + customerVerifyDataRequest.BankMatch + ",0,0, 0,'',sysdate," +
                            "" + customerVerifyDataRequest.EnterBy + ",'','')");
                }
                else
                {
                    customerVerifyResponse.status.code = APIStatus.validationFailed;
                    customerVerifyResponse.status.message = "Already updated";
                    customerVerifyResponse.status.flag = ProcessStatus.success;
                    return customerVerifyResponse;
                }
                dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                customerVerifyResponse.status.code = APIStatus.success;
                customerVerifyResponse.status.message = "Success";
                customerVerifyResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                customerVerifyResponse.status.flag = ProcessStatus.failed;
                customerVerifyResponse.status.code = APIStatus.exception;
                customerVerifyResponse.status.message = "Internal Server Error";
                string errorcode = dbConnectionHandler.InsertErrorLog("CustomerVerify/AddCustomerMatchData", customerVerifyDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return customerVerifyResponse;
        }
        public CustomerResponse getCustomerDetails()
        {
            CustomerResponse objResponse = new CustomerResponse();
            List<string> cmd = new List<string>();
            try
            {
                string Str_Query = string.Empty;
                int count = 0;
                string str = " select  t.parmtr_value from general_parameter t where t.parmtr_id=504";
                count = dbConnectionHandler.GetRecord<int>(str, DbConnectionHandler.SQLMode.Query, null);
                Str_Query = "select  t.cust_id,t.cust_name,t.name_pan ,t.pan_match,t.bank_match,t.status_id from customer_verify_dtl t where t.PAN_MATCH <"+ count + " and t.BANK_MATCH <"+ count + "  and t.status_id=0 ";
                List<CustomerVerifyProperties> CustomerList = dbConnectionHandler.GetRecords<CustomerVerifyProperties>(Str_Query, DbConnectionHandler.SQLMode.Query, null);
                if (CustomerList.Count() > 0 )
                {
                    objResponse.CustomerList = CustomerList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }

                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No record found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = dbConnectionHandler.InsertErrorLog("CustomerVerify/GetCustomerData","", ex.Message.ToString(), null);

            }

            return objResponse;
        }
        public CustomerUpdateResponse UpdateCustomerVerifyDetails(CustomerUpdateRequest objCustReq)
        {
            CustomerUpdateResponse objresponse = new CustomerUpdateResponse();
            try
            {
                List<string> cmd = new List<string>();
                int count = dbConnectionHandler.GetRecord<int>("select count(*) from CUSTOMER_VERIFY_DTL a where a.cust_id='" + objCustReq.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    //status=1,==>approved ;status=0,==>rejected.
                    cmd.Add("update CUSTOMER_VERIFY_DTL t set t.STATUS_ID="+ objCustReq.Status+ ", t.verified_date= to_date(sysdate) , t.verified_by='" + objCustReq.VerifiedBy+ "' where t.cust_id='"+ objCustReq .CUST_ID+ "'");
                    dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    objresponse.status.code = APIStatus.success;
                    objresponse.status.message = "Success";
                    objresponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objresponse.status.code = APIStatus.failed;
                    objresponse.status.message = "The customer doesn't exist";
                    objresponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objresponse.status.code = APIStatus.failed;
                objresponse.status.message = "Internal Server Error";
                objresponse.status.flag = ProcessStatus.failed;
                string errorcode = dbConnectionHandler.InsertErrorLog("CustomerVerify/UpdateCustomer", objCustReq.ToString(), ex.Message.ToString(), null);

            }
            return objresponse;
        }
        public CustomerReportResponse  CustomerReportDetails(CustomerReportRequest objReq)
        {
            CustomerReportResponse objResponse = new CustomerReportResponse();
            try
            {
                string str_query = "select t.CUST_ID,t.FIRST_NAME,t.LAST_NAME,case t.GENDER when 'M' then 'Male' else 'Female' end gender,t.DOB,t.Mobile_Phone," +
                                   "v.verified_by, case when (v.STATUS_ID= 1) then 'Approved' when (v.STATUS_ID= 2) then 'rejected' else 'Pending to Approve' end as Status,A.APPLICATION_ID from customer t  " +
                                   "left outer  join customer_verify_dtl v on t.cust_id=v.cust_id " +
                                   "left outer join application_mst A on  v.cust_id=A.Cust_Id " +
                                   " where to_date(v.enter_date)  between to_date('"+objReq.From_Date+"') and to_date('"+objReq.To_Date+"') ";

                if (objReq.AllData==false)
                {
                    int status=0;
                    if(objReq.Pending == true)
                    {
                        status = 0;
                    }
                    else if (objReq.Approve==true)
                    {
                        status = 1;
                    }
                    else if(objReq.Reject==true)
                    {
                        status = 2;
                    }                    
                       str_query = str_query + " and v.STATUS_ID="+ status + " ";
                }
                List<CustomerReportProperties> CustomerReportList= dbConnectionHandler.GetRecords<CustomerReportProperties>(str_query, DbConnectionHandler.SQLMode.Query, null);
                if(CustomerReportList.Count() >0)
                {
                    objResponse.CustList = CustomerReportList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No records found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = dbConnectionHandler.InsertErrorLog("CustomerVerify/CustomerReport", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
    }
}

