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
    public class NocResendManager
    {
       
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            public NocResendResponse NocResend(NocResendRequest Request)
            {
                NocResendResponse Response = new NocResendResponse();
                objDbConnectionHandler = new DbConnectionHandler();
                try
                {
                    string query = string.Empty;

                    query = "select t.loan_id,t.customer_id, t.customer_name,t.loan_amount,t.cls_dt,t.branch_name,t.state_name,t.noc_date,t.dispatched_date,t.courier_agency_name,t.pod_number,t.address_type,t.customer_address,t.remarks,t.status,t.returned_date,t.reason,t.mobile_phone from TRACK_NOC t where t.loan_id='" + Request.LOAN_ID + "' and status='Returned'and status_id=2";


                    List<NocResendProperties> List = objDbConnectionHandler.GetRecords<NocResendProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count() > 0)
                    {
                        Response.DataList = List;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.success;
                    }
                }
                catch (Exception ex)
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.exception;
                    Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NocResend/GetLoanData", Request.ToString(), ex.Message, null);

            }
            return Response;

            }
            public PostResendResponse PostRes(PostResendRequest Request)
            {
                PostResendResponse Response = new PostResendResponse();
                objDbConnectionHandler = new DbConnectionHandler();
                try
                {
                    string query = string.Empty;

                    query = "UPDATE TRACK_NOC set STATUS='' ,DISPATCHED_DATE=to_date('" + Request.DISPATCHED_DATE + "','dd-mm-yyyy') ,COURIER_AGENCY_NAME= '" + Request.COURIER_AGENCY_NAME + "' ,RESEND_POD_NUMBER ='" + Request.RESEND_POD_NUMBER + "' ,CUSTOMER_ADDRESS ='" + Request.CUSTOMER_ADDRESS + "' ,REPROCESSING_DATE=to_date('" + Request.REPROCESSING_DATE + "','dd-mm-yyyy'), STATUS_ID=1,REMARKS='"+Request.RESEND_REMARK+"' WHERE LOAN_ID='" + Request.Loan_ID + "' AND STATUS_ID=2";


                    int msg = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    if (msg == 1)
                    {

                        Response.status.code = APIStatus.success;
                        Response.status.message = "Updated Successfully";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.failed;
                    }
                }
                catch (Exception ex)
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.exception;
                    Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NocResend/PostResendDetails", Request.ToString(), ex.Message, null);
            }
                return Response;

            }



        }
    }
