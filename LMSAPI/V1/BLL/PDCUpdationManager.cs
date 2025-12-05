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
    public class PDCUpdationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PDCUpdationResponse GetInstNoList(string loanId)
        {
            PDCUpdationResponse pdcUpdationResponse = new PDCUpdationResponse(); 
            objDbConnectionHandler = new DbConnectionHandler();          
            try
            {              
                string query = string.Empty;                 
                query = "select t1.tenure from loan_master t1 where t1.loan_id = '" + loanId + "'";
                int instNo = objDbConnectionHandler.ExecuteScalar<int>("select t1.tenure from loan_master t1 where t1.loan_id = '" + loanId + "'", DbConnectionHandler.SQLMode.Query, null);


                string qry = "select level as instno from dual connect by level <= " + instNo + "";

                List<PDCUpdationProperties> instList = objDbConnectionHandler.GetRecords<PDCUpdationProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

                if (instList.Count() > 0)
                {
                    pdcUpdationResponse.instList = instList;
                    pdcUpdationResponse.status.code = APIStatus.success;
                    pdcUpdationResponse.status.message = "Success";
                    pdcUpdationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pdcUpdationResponse.status.code = APIStatus.no_Data_Found;
                    pdcUpdationResponse.status.message = "No Data Found";
                    pdcUpdationResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pdcUpdationResponse.status.flag = ProcessStatus.failed;
                pdcUpdationResponse.status.code = APIStatus.exception;
                pdcUpdationResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/getInstNoList", "".ToString(), ex.Message, null);

            }
            return pdcUpdationResponse;
        }
        public PDCUpdationResponse GetPDCData(string LoanID, int flag, string effectiveDt)
        {
            PDCUpdationResponse pdcDataResponse = new PDCUpdationResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query=string.Empty;
            try
            {
                string query1 = "select nvl(status_id, '0') from PDC_DTL  where LOAN_ID = '" + LoanID + "' ";
                int status_id = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);


                if (status_id == 2)
                {
                    pdcDataResponse.status.code = APIStatus.success;
                    pdcDataResponse.status.message = "Already Rejected";
                    pdcDataResponse.status.flag = ProcessStatus.failed;
                    return pdcDataResponse;
                }


                if (status_id == 1)
                {
                    pdcDataResponse.status.code = APIStatus.success;
                    pdcDataResponse.status.message = "Already Approved";
                    pdcDataResponse.status.flag = ProcessStatus.failed;
                    return pdcDataResponse;
                }


                if (flag == 0)
                    {
                        query = "select INST_NO,INSTRUMENT_NUMBER,INSTRUMMENT_DATE,BANK_ID,CHEQUE_TYPE from pdc_dtl where application_id = '" + LoanID + "'";

                    }
                    else if (flag == 2)// get pending pdc list from effective date
                    {
                        query = "select p.LOAN_ID,INST_NO, INSTRUMENT_NUMBER, INSTRUMMENT_DATE,p.bank_id, b.bank_name , case CHEQUE_TYPE when 'S' then 'Security' when 'I' then 'Installment' end as CHEQUE_TYPE from pdc_dtl p, bank_master b where application_id = '" + LoanID + "' and p.STATUS_ID in (0 ,1) and p.bank_id=b.bank_id and INSTRUMMENT_DATE>=to_date('" + effectiveDt + "','MM/dd/yyyy') ";

                    }
                    else
                    {
                        query = "select INST_NO,INSTRUMENT_NUMBER,INSTRUMMENT_DATE,BANK_ID,CHEQUE_TYPE from pdc_dtl where application_id = '" + LoanID + "'";



                    }
                
                List<PDCDataProperties> pdcData = objDbConnectionHandler.GetRecords<PDCDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                pdcDataResponse.pdcDataList = pdcData;
                pdcDataResponse.status.code = APIStatus.success;
                pdcDataResponse.status.message = "Success";
                pdcDataResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                pdcDataResponse.status.flag = ProcessStatus.failed;
                pdcDataResponse.status.code = APIStatus.exception;
                pdcDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/getPDCList", "".ToString(), ex.Message, null);
            }
            return pdcDataResponse;
        }
        public PDCUpdationResponse UpdatePDCData(PDCUpdateRequest pDCUpdateRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            PDCUpdationResponse pdcUpdationResponse = new PDCUpdationResponse();

            try
            {
                string query = "select nvl(enter_by, '0') from PDC_DTL  where LOAN_ID =  '" + pDCUpdateRequest.LOAN_ID + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == pDCUpdateRequest.MODIFIED_BY)
                {
                    pdcUpdationResponse.status.message = "Maker and Author should not be same";
                    pdcUpdationResponse.status.flag = ProcessStatus.failed;
                    return pdcUpdationResponse;
                }
               

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update pdc_dtl set status_id=" + pDCUpdateRequest.STATUS_ID + ",MODIFIED_BY = '" + pDCUpdateRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where loan_id = '" + pDCUpdateRequest.LOAN_ID + "'");
               
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    pdcUpdationResponse.status.code = APIStatus.success;
                    pdcUpdationResponse.status.message = "Success";
                    pdcUpdationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pdcUpdationResponse.status.code = APIStatus.failed;
                    pdcUpdationResponse.status.message = "Updation Failed";
                    pdcUpdationResponse.status.flag = ProcessStatus.failed;
                }
              
                }
            catch (Exception ex)
            {
                pdcUpdationResponse.status.flag = ProcessStatus.failed;
                pdcUpdationResponse.status.code = APIStatus.exception;
                pdcUpdationResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/UpdatePDCData", pDCUpdateRequest.ToString(), ex.Message, null);
            }
            return pdcUpdationResponse;
        }

        public PDCUpdationResponse AddPDC(PDCAddRequest request)
        {
            PDCUpdationResponse response = new PDCUpdationResponse();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", request.firmId, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", request.branchId, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("ModuleID", request.moduleId, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", request.inputData, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", request.userId, DbType.String, ParameterDirection.Input, 20);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("PDCUpdate", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                        response.outputMessage = strings;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }

                    else
                    {

                        response.status.code = APIStatus.exception;
                        response.status.message = custDetails[0];
                        response.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                response.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/AddPDCData", request.ToString(), ex.Message, null);
            }
            return response;
        }


        public PDCUpdationResponse GetPDCByApplication(string applicationID)
        {
            PDCUpdationResponse pdcDataResponse = new PDCUpdationResponse();
            string query;
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                query = "select t.loan_id, a.application_id, a.customer_id, a.customer_name, t.INST_NO, t.INSTRUMENT_NUMBER, t.INSTRUMMENT_DATE, t.BANK_ID, t.CHEQUE_TYPE from pdc_dtl t, loan_master a where t.loan_id=a.loan_id and  a.application_id = '" + applicationID + "'";

                List<PDCDataApplicationProperties> pdcData = objDbConnectionHandler.GetRecords<PDCDataApplicationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                pdcDataResponse.pdcApplicationList = pdcData;
                pdcDataResponse.status.code = APIStatus.success;
                pdcDataResponse.status.message = "Success";  
                pdcDataResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                pdcDataResponse.status.flag = ProcessStatus.failed;
                pdcDataResponse.status.code = APIStatus.exception;
                pdcDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/getPDCByApplication", "".ToString(), ex.Message, null);
            }
            return pdcDataResponse;
        }

        public PreviousDataResponse GetPreviousPdcDtl(string applicationID)
        {
            PreviousDataResponse objResponse = new PreviousDataResponse();
            PDCUpdationResponse objResponse1 = new PDCUpdationResponse();
            try
            {
                string query = string.Empty;
                string query2 = string.Empty;
                query = "select  t.tempcust_id from application_mst t where t.application_id='"+ applicationID + "'";
                string tempcust_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if(!string.IsNullOrEmpty(tempcust_id))
                {
                    query2 = "select  t.application_id  from application_mst t where t.tempcust_id='"+ tempcust_id + "' and t.application_id not in ('"+applicationID+"') ";
                    List<ApplicationProperties> Applist = objDbConnectionHandler.GetRecords<ApplicationProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                   if(Applist.Count>0)
                    {
                        objResponse.List = Applist;
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "Success";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "failed";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "failed";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/getPreviousApplicationDtl", "".ToString(), ex.Message, null);
            }
            return objResponse;
        }

        public ChequeResponse UpdateChequeDtl(ChequeRequest objReq)
        {
            ChequeResponse objResponse = new ChequeResponse();
            try
            {
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("curr_Application_ID", objReq.Current_Application_Id, DbType.String, ParameterDirection.Input, 20);
                param1.Add("pre_Application_ID", objReq.Previous_Application_Id, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("user_id",  objReq.User_Id, DbType.String, ParameterDirection.Input, 20);
                param1.Add("message", null, DbType.String, ParameterDirection.Output, 2000);
                param1.Add("flag", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_PDC_cheque_reuse", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                int result = param1.Get<int>("flag");
                if(result>0)
                {
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "failed";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/UpdateChequeReUse", objReq.ToString(), ex.Message, null);
            }
            return objResponse;
        }
        public ChequeResponse swappingPDC(PDCSwapRequest Request)
        {
            ChequeResponse objResponse = new ChequeResponse();
            try
            {
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("firmId", Request.firmId, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("branchId", Request.branchId, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("loanId", Request.loanId, DbType.String, ParameterDirection.Input, 25);
                param1.Add("bankId", Request.bankId, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("userId", Request.userId, DbType.String, ParameterDirection.Input, 20);
                param1.Add("productId", Request.productId, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("EffectiveDt", Request.effectiveDt, DbType.Date, ParameterDirection.Input, 20);
                param1.Add("message", null, DbType.String, ParameterDirection.Output, 2000);
                param1.Add("flag", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_pdc_swap", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                int result = param1.Get<int>("flag");
                if (result > 0)
                {
                    PDCAddRequest addRequest = new PDCAddRequest();
                    addRequest.firmId = Request.firmId;
                    addRequest.branchId = Request.branchId;
                    addRequest.inputData = Request.inputData;
                    addRequest.moduleId = Request.moduleId;
                    addRequest.userId = Request.userId;
                  //  PDCUpdationResponse dCUpdationResponse = AddPDC(addRequest);

                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                  

                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "failed";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/SwapPDC", Request.ToString(), ex.Message, null);
            }
            return objResponse;
        }
        public GetPDCByStatusResponse getbyStatus(GetPDCByStatusRequest Request)
        {
            GetPDCByStatusResponse response = new GetPDCByStatusResponse();
            string query;
            try
            {
                if (Request.flag==0)
                {
                    query = "select p.LOAN_ID,INST_NO, INSTRUMENT_NUMBER, INSTRUMMENT_DATE,p.bank_id, b.bank_name , case CHEQUE_TYPE when 'S' then 'Security' when 'I' then 'Installment' end as CHEQUE_TYPE from pdc_dtl p, bank_master b where loan_id = '" + Request.loanId + "' and p.STATUS_ID=0  and p.bank_id=b.bank_id";
                }
                else if(Request.flag == 1)
                {
                    query = "select p.LOAN_ID,INST_NO, INSTRUMENT_NUMBER, INSTRUMMENT_DATE,p.bank_id, b.bank_name , case CHEQUE_TYPE when 'S' then 'Security' when 'I' then 'Installment' end as CHEQUE_TYPE from pdc_dtl p, bank_master b where loan_id = '" + Request.loanId + "' and p.STATUS_ID=1  and p.bank_id=b.bank_id";
                }
                else
                {
                    query = "select p.LOAN_ID,INST_NO, INSTRUMENT_NUMBER, INSTRUMMENT_DATE,p.bank_id, b.bank_name , case CHEQUE_TYPE when 'S' then 'Security' when 'I' then 'Installment' end as CHEQUE_TYPE from pdc_dtl p, bank_master b where loan_id = '" + Request.loanId + "' and p.STATUS_ID=2  and p.bank_id=b.bank_id";

                }
                List<PDCDataProperties> pdcDataList = objDbConnectionHandler.GetRecords<PDCDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pdcDataList.Count() > 0)
                {
                    response.pdcDataList = pdcDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                response.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PDCUpdation/GetPDCByStatus", Request.ToString(), ex.Message, null);
            }
            return response;

        }
    }
}
