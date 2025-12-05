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
    public class NocTrackManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public NocTrackResponse NocNew(NocTrackRequest Request)
        {
            NocTrackResponse Response = new NocTrackResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*)from TRACK_NOC t where t.loan_id='" + Request.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Already Updated !";
                    Response.status.flag = ProcessStatus.success;
                    return Response;


                }

                string query = string.Empty;

                query = "select distinct t.loan_id,t.customer_id,t.customer_name,t.loan_amount,t.cls_dt,mobile_phone,b.branch_name,s.state_name,n.noc_date from loan_master     t,customer_address        a,branch_master   b,state_master    s,tbl_noc_release n where t.loan_id='" + Request.Loan_ID + "' and t.customer_id = a.cust_id and t.branch_id =b.branch_id and  a.state_id = s.state_id and t.loan_id =n.loan_id";

                List<NocTrackProperties> List = objDbConnectionHandler.GetRecords<NocTrackProperties>(query, DbConnectionHandler.SQLMode.Query, null);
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
                string error = objDbConnectionHandler.InsertErrorLog("NocTrack/NewTrack", Request.ToString(), ex.Message, null);

            }
            return Response;
        }
        public PostNocResponse PosNocTrack(PostNocRequest Request)
        {
            string query = "INSERT INTO TRACK_NOC(LOAN_ID, CUSTOMER_ID, CUSTOMER_NAME, MOBILE_PHONE, LOAN_AMOUNT,CLS_DT, BRANCH_NAME, STATE_NAME, NOC_DATE, DISPATCHED_DATE, COURIER_AGENCY_NAME, POD_NUMBER, ADDRESS_TYPE, CUSTOMER_ADDRESS, REMARKS,status_ID) VALUES('" + Request.Loan_ID + "','" + Request.CUSTOMER_ID + "','" + Request.CUSTOMER_NAME + "','" + Request.MOBILE_PHONE + "','" + Request.LOAN_AMOUNT + "',to_date('" + Request.CLS_DT + "','dd-mm-yyyy'),'" + Request.BRANCH_NAME + "','" + Request.STATE_NAME + "',to_date('" + Request.NOC_DATE + "','dd-mm-yyyy'),to_date('" + Request.DISPATCHED_DATE + "','dd-mm-yyyy'),'" + Request.COURIER_AGENCY_NAME + "','" + Request.POD_NUMBER + "','" + Request.ADDRESS_TYPE + "','" + Request.CUSTOMER_ADDRESS + "','" + Request.REMARKS + "',1)";
            int result;
            PostNocResponse Response = new PostNocResponse();
            try
            {


                result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);


                if (result > 0)
                {

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No inserted";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NocTrack/PostNewNocTrack", Request.ToString(), ex.Message, null);
            }
            return Response;

        }
        public NocCustAddressResponse NoccustAddress(NocCustAddressRequest Request)
        {
            NocCustAddressResponse Response = new NocCustAddressResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t.house_name||','||t.address_line_2||','||t.address_line_3||','||t.address_line_4||','||t.pincode as customer_address from customer_address t where t.cust_id = '" + Request.Cust_ID + "'and t.address_type ='" + Request.Address_Type + "'";

                Response.customer_address = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NocTrack/GetCustAddress", Request.ToString(), ex.Message, null);
            }
            return Response;
        }


    }


}
