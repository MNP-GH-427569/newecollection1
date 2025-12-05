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
    public class NocRecieveManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public NocRecieveResponse NocRec(NocRecieveRequest Request)
        {
            NocRecieveResponse Response = new NocRecieveResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t.loan_id,t.customer_id,t.customer_name,t.loan_amount,MOBILE_PHONE,t.cls_dt,t.branch_name,t.state_name,t.noc_date,t.dispatched_date,t.courier_agency_name,t.pod_number,t.address_type,t.customer_address,t.remarks from TRACK_NOC t where t.loan_id='" + Request.LOAN_ID + "' and status_ID=1";


                List<NocRecieveProperties> List = objDbConnectionHandler.GetRecords<NocRecieveProperties>(query, DbConnectionHandler.SQLMode.Query, null);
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
                string error = objDbConnectionHandler.InsertErrorLog("NocRecieve/GetLoanDetails", Request.ToString(), ex.Message, null);

            }
            return Response;
        }

        public PostRecieveResponse PostRec(PostRecieveRequest Request)
        {
            PostRecieveResponse Response = new PostRecieveResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "UPDATE TRACK_NOC set STATUS='" + Request.STATUS + "' ,RETURNED_DATE=to_date('" + Request.RETURNED_DATE + "','dd-mm-yyyy') ,REASON= '" + Request.REASON + "' ,RECIEVED_REMARKS ='" + Request.REMARKS + "' ,STATUS_ID=2 WHERE LOAN_ID='" + Request.Loan_ID + "' AND STATUS_ID=1";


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
                string error = objDbConnectionHandler.InsertErrorLog("NocRecieve/PostRecieveDetails", Request.ToString(), ex.Message, null);

            }
            return Response;
        }
    }

}
