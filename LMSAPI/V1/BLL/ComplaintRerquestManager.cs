using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class ComplaintRerquestManager
    {
          public SRtypeResponse ServiveRequestType()
          {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            SRtypeResponse functionResponse = new SRtypeResponse();
            try
            {
                string query = string.Empty;
                string qry = "select to_char(t.id) id, t.requesttype requesttype from service_request_type t";
                List<SRTypeProperties> SRTypeList = objDbConnectionHandler.GetRecords<SRTypeProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (SRTypeList.Count() > 0)
                {
                    functionResponse.SRTypeList = SRTypeList;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ComplaintRequest/ServiveRequestType", "", ex.Message.ToString(), null);

            }
            return functionResponse;
        }
        public SRsubTypeResponse subreqtype(SRsubTypeRequest SRsubTypeRequest)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            SRsubTypeResponse functionResponse = new SRsubTypeResponse();
            try
            {
                string query = string.Empty;
                string qry = "select to_char(t.id) id,to_char(t.typeid) typeid,to_char(t.tat) tat,t.subtype subtype from service_request_subtype t where t.typeid=" + SRsubTypeRequest.typeid;
                List<SRsubTypeProperties> SRTypeList = objDbConnectionHandler.GetRecords<SRsubTypeProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (SRTypeList.Count() > 0)
                {
                    functionResponse.SRsublist = SRTypeList;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ComplaintRequest/ServiveSubRequestType", SRsubTypeRequest.ToString(), ex.Message.ToString(), null);

            }
            return functionResponse;
        }
        public RequestChanelResponse RequestChaneltype()
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            RequestChanelResponse functionResponse = new RequestChanelResponse();
            try
            {
                string query = string.Empty;
                string qry = "select to_char(T.ID)id,T.CHANEL_TYPE type from request_chanel T where status=1";
                List<RequestChanelProperties> List = objDbConnectionHandler.GetRecords<RequestChanelProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    functionResponse.ChannelList = List;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ComplaintRequest/RequestChanelType", "", ex.Message.ToString(), null);

            }
            return functionResponse;
        }
        public CRPostResponse ComplaintRequestPost(SRPostRequest request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            CRPostResponse response = new CRPostResponse();
            try
            {
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("LoanId", request.LoanId, DbType.String, ParameterDirection.Input, 200);
                param1.Add("UserID", request.UserID, DbType.String, ParameterDirection.Input,200);
                param1.Add("RequestData", request.RequestData, DbType.String, ParameterDirection.Input,2000);
                param1.Add("ErrorStatus", null, DbType.Int32, ParameterDirection.Output);
                param1.Add("ErrorMessage", null, DbType.String, ParameterDirection.Output, 2000);
                param1.Add("typeid", request.typeId, DbType.Int32, ParameterDirection.Input);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Complaint_Request", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                string strings = param1.Get<string>("ErrorMessage").ToString();

                

                response.outputFlag = param1.Get<Int32>("ErrorStatus").ToString();
                response.outputMessage = strings;
                if(response.outputFlag == "0")
                {
                    response.status.code= APIStatus.success;
                    response.status.message = strings;
                    response.status.code = APIStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = strings;
                    response.status.code = APIStatus.failed;
                }
                
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        public RequestClosureResponse closuretype(requestClosureRequest requestClosureRequest)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            RequestClosureResponse functionResponse = new RequestClosureResponse();
            try
            {
                string query = string.Empty;
                string qry = "select to_char(t.loan_id) loan_id,t.request_id,to_char(t.ACTUAL_REQUEST_DATE) ACTUAL_REQUEST_DATE,to_char(t.EXPECTED_REQUEST_DATE) EXPECTED_REQUEST_DATE,to_char(t.request_date) request_date,to_char(e.customer_name) customer_name,to_char(e.customer_id) customer_id,to_char(w.requesttype) requesttype,to_char(q.subtype) subtype from COMPLAINT_REQUEST t,Loan_Master e,service_request_type w,service_request_subtype q where e.loan_id = t.loan_id and w.id = t.service_type and q.id = t.sub_type and t.status = '0' and t.request_id = '" + requestClosureRequest.request_id+ "'";
                List<RequestClosureProperties> closureTypeList = objDbConnectionHandler.GetRecords<RequestClosureProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (closureTypeList.Count() > 0)
                {
                    functionResponse.ClosureList = closureTypeList;
                    functionResponse.status.code = APIStatus.success;
                    functionResponse.status.message = "Success";
                    functionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    functionResponse.status.code = APIStatus.no_Data_Found;
                    functionResponse.status.message = "No Data Found";
                    functionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                functionResponse.status.flag = ProcessStatus.failed;
                functionResponse.status.code = APIStatus.exception;
                functionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ComplaintRequest/RequestClosureType", requestClosureRequest.ToString(), ex.Message.ToString(), null);

            }
            return functionResponse;
        }
    }
}
