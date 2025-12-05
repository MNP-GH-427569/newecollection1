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
    public class DueDateChangeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public DueDateChangeResponse DueDateChange(DueDateChangeRequest dueDateChangeRequest)
        {
            DueDateChangeResponse dueDateChangeResponse = new DueDateChangeResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("LoanId", dueDateChangeRequest.LOAN_NO, DbType.String, ParameterDirection.Input, 25);
                param1.Add("CurrentDueDate", Convert.ToInt32(dueDateChangeRequest.CURRENT_DUE_DATE), DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProposedDueDate", Convert.ToInt32(dueDateChangeRequest.PROPOSED_DUE_DATE), DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("Reason", dueDateChangeRequest.REASON, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", dueDateChangeRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_due_datechange", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                dueDateChangeResponse.outputMessage = strings;
                dueDateChangeResponse.status.code = APIStatus.success;
                dueDateChangeResponse.status.message = "Success";
                dueDateChangeResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange", dueDateChangeRequest.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }
        public DueDateChangeResponse GetEMIDay(EMIDayGetRequest _EMIDayGetRequest)
        {
            DueDateChangeResponse dueDateChangeResponse = new DueDateChangeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                int emiday = objDbConnectionHandler.ExecuteScalar<int>("select emi_day from loan_master t where t.loan_id='" + _EMIDayGetRequest.Loan_ID + "' and t.product_id = " + _EMIDayGetRequest.Product_ID + " and t.firm_id = " + _EMIDayGetRequest.FIRM_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (emiday > 0)
                {
                    dueDateChangeResponse.EMI_DAY = emiday;
                    dueDateChangeResponse.status.code = APIStatus.success;
                    dueDateChangeResponse.status.message = "Success";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueDateChangeResponse.status.code = APIStatus.no_Data_Found;
                    dueDateChangeResponse.status.message = "No Data Found";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/getEMIDay", _EMIDayGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }
        public DueDateChangeGapDaysResponse DueDateChangeGapDays(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysResponse dueDateChangeResponse = new DueDateChangeGapDaysResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string data = objDbConnectionHandler.GetRecord<string>("select fn_DueDateChangeGapDays('" + request.LOAN_ID + "'," + request.DUE_DATE + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                if (data != null)
                {
                    string[] DueData = data.Split('|');
                    dueDateChangeResponse.Gap_Days_Interest = Convert.ToDecimal(DueData[0]);
                    dueDateChangeResponse.Next_Due_Date = Convert.ToDateTime(DueData[1]);
                    dueDateChangeResponse.Gap_Days = Convert.ToDecimal(DueData[2]);
                    dueDateChangeResponse.status.code = APIStatus.success;
                    dueDateChangeResponse.status.message = "Success";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueDateChangeResponse.status.code = APIStatus.no_Data_Found;
                    dueDateChangeResponse.status.message = "No Data Found";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDays", request.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }

        public DueDateChangePostResponse DueDateChangePost(DueDateChangePostRequest request)
        {
            DueDateChangePostResponse response = new DueDateChangePostResponse();
            List<DueDateChangeDocumentProperties> documentList = new List<DueDateChangeDocumentProperties>();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string[] loanDetails = request.input_data.Split('^');
                if (loanDetails[0] == "1")
                {
                    string query = "select count(*) from  DUEDATECHANGE_REQUEST t where  t.loan_id='" + request.loan_id + "' and STATUS_ID =2 ";
                    int app = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (app > 0)
                    {
                        response.outputMessage = "Success";
                        response.status.code = APIStatus.alert;
                        response.status.message = "Already entered  Due Date Change Request,can you approve the same";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                }
                if (loanDetails[0] == "2" || loanDetails[0] == "3")
                {
                    string query = "select nvl(requested_by,'0') from DUEDATECHANGE_REQUEST where loan_id='" + request.loan_id+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.User_id)
                    {
                        response.status.code = APIStatus.alert;
                        response.status.message = "Maker and Author should not be same";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                }
                if (loanDetails[0] == "5" || loanDetails[0] == "6")
                {
                    string query = "select nvl(requested_by,'0') from DUEDATECHANGE_CANCEL_REQUEST where loan_id='" + request.loan_id+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.User_id)
                    {
                        response.status.code = APIStatus.alert;
                        response.status.message = "Maker and Author should not be same";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }

                string strings = "";
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", request.firm_id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", request.branch_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("PrdID", request.product_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", request.input_data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", request.User_id, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_duedate_change", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                int result = 0;
                List<string> CMD = new List<string>();
                if (request.flag == 1)
                {
                    if (loanDetails[0] == "1")
                    {
                        if (request.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update DUEDATECHANGE_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + request.attachement_Ext + "',ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' where loan_id ='" + request.loan_id + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                    if (loanDetails[0] == "4")
                    {
                        if (request.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update DUEDATECHANGE_CANCEL_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + request.attachement_Ext + "',ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' where loan_id ='" + request.loan_id + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                }
                else if (request.flag == 0 && request.attachement!=null && (loanDetails[0] == "1" || loanDetails[0] == "4"))
                {
                    int documentNo = 0;

                    DueDateChangeDocumentProperties document_dtl = new DueDateChangeDocumentProperties();
                    GeneralDataManager generalDataManager = new GeneralDataManager();
                    string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + request.loan_id+"'", DbConnectionHandler.SQLMode.Query, null);
                    //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                    int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);
                    if (loanDetails[0] == "1")
                    {
                        documentNo = int.Parse(request.product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 143, request.product_id));
                        CMD.Add("update DUEDATECHANGE_REQUEST set ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + request.loan_id + "'");
                       string query= generalDataManager.UpdateKeyValue(1, 0, 3, 143, request.product_id);
                        CMD.Add(query);
                    }
                    else if (loanDetails[0] == "4")
                    {
                        documentNo = int.Parse(request.product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 145, request.product_id));
                        CMD.Add("update DUEDATECHANGE_CANCEL_REQUEST set ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + request.loan_id + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 145, request.product_id);
                        CMD.Add(query);
                    }
                    objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    document_dtl.ApplicationId = Convert.ToInt32(application_id);
                    document_dtl.DocumentNo = documentNo;
                    document_dtl.Extension = request.attachement_Ext;
                    try
                    {
                        document_dtl.Data = Convert.FromBase64String(request.attachement);
                    }
                    catch (Exception ex)
                    {
                        response.status.code = APIStatus.invalidParameterValue;
                        response.status.message = "Please provide a valid document format[should be base64] ";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                    documentList.Add(document_dtl);

                    for (int k1 = 0; k1 < documentList.Count; k1++)
                    {
                        DueDateChangeDocumentProperties applicationDocumentMongo = documentList[k1];
                        if (Docflag == 0)
                        {
                            UpdateDocuments(1, applicationDocumentMongo, loanDetails[0]);
                        }

                    }

                }
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    strings = custDetails[0];
                    string condition = custDetails[1];
                    if (condition == "0")
                    {
                        response.outputMessage = "Alert";
                        response.status.code = APIStatus.alert;
                    }
                    if (condition == "1")
                    {
                        response.outputMessage = "Success";
                        response.status.code = APIStatus.success;
                    }
                    if (condition == "2")
                    {
                        response.outputMessage = "Failed";
                        response.status.code = APIStatus.failed;
                    }
                    response.status.message = strings;
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.outputMessage = "Failed";
                    response.status.code = APIStatus.exception;
                    response.status.message = strings;
                    response.status.flag = ProcessStatus.success;
                }



            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangePost", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        public DueDateChangeGetApprovalResponse DueDateChangeGetApproval(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    loan_id     " +
                        " ,product_id " +
                        " ,branch_id   " +
                        " ,customer_id   " +
                        " ,customer_name   " +
                        " ,to_char(loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,loan_amount   " +
                        " ,installment_paid   " +
                        " ,current_due   " +
                        " ,to_char(due_date,'dd/MM/yyyy')   due_date   " +
                        " ,due_day   " +
                        " ,gap_days_interest   " +
                        " ,to_char(next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,additional_charges   " +
                        " ,to_char(transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,treatment_details   " +
                        " ,GAP_DAYS_INTEREST_TREATMENT " +
                        " ,installment_amount   " +
                        " ,attachement   " +
                        " ,attachement_ext   " +
                        " ,attachement_type   " +
                        " ,attachementname   attachementName" +
                        " ,reason   " +
                        " ,comments   " +
                        " ,REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,REQUESTED_ON REQUESTED_ON   " +
                        " ,due_date_change_id " +
                        " ,document_id " +
                        " from DUEDATECHANGE_REQUEST WHERE loan_id = '" + request.loan_id + "' and approved_by is null and status_id =2 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                DueDateChangeDocumentProperties dueDateChangeDocument = new DueDateChangeDocumentProperties();
                

                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        dueDateChangeDocument = Get(loanDataList[0].document_id);
                        if (dueDateChangeDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = dueDateChangeDocument.Data;
                            loanDataList[0].attachement_Ext = dueDateChangeDocument.Extension;
                        }
                    }
                    

                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change request found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGetApproval", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        #region Get Document MONGO DB

        private DueDateChangeDocumentProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            DueDateChangeDocumentProperties applicationDocument = new DueDateChangeDocumentProperties();
           
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    applicationDocument = mongoDbConnectionHandler.Select<DueDateChangeDocumentProperties>("DueDateChange_Documents", "DocumentNo", DocumentNo);
                }
            
            return applicationDocument;
        }

        private DueDateChangeDocumentProperties GetCancelled(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            DueDateChangeDocumentProperties applicationDocument = new DueDateChangeDocumentProperties();
           
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    applicationDocument = mongoDbConnectionHandler.Select<DueDateChangeDocumentProperties>("DueDateChange_Cancel_Documents	", "DocumentNo", DocumentNo);
                }
           
            
            return applicationDocument;
        }


        #endregion

        public DueDateChangeGetApprovalResponse GetDueDateChangeCancelRequest(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    loan_id     " +
                        " ,product_id " +
                        " ,branch_id   " +
                        " ,customer_id   " +
                        " ,customer_name   " +
                        " ,to_char(loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,loan_amount   " +
                        " ,installment_paid   " +
                        " ,current_due   " +
                        " ,to_char(due_date,'dd/MM/yyyy')   due_date   " +
                        " ,due_day   " +
                        " ,gap_days_interest   " +
                        " ,to_char(next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,additional_charges   " +
                        " ,to_char(transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,treatment_details   " +
                        " ,GAP_DAYS_INTEREST_TREATMENT " +
                        " ,installment_amount   " +
                        " ,attachement   " +
                        " ,attachement_ext   " +
                        " ,attachement_type   " +
                        " ,attachementname   attachementName" +
                        " ,reason   " +
                        " ,comments   " +
                        " ,REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,REQUESTED_ON REQUESTED_ON   " +
                        " ,due_date_change_id " +
                        " ,document_id " +
                        " from DUEDATECHANGE_REQUEST WHERE loan_id = '" + request.loan_id + "' and approved_by is not null and status_id =1 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                DueDateChangeDocumentProperties dueDateChangeDocumentProperties = new DueDateChangeDocumentProperties();
                

                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        dueDateChangeDocumentProperties = Get(loanDataList[0].document_id);

                        if (dueDateChangeDocumentProperties == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = dueDateChangeDocumentProperties.Data;
                            loanDataList[0].attachement_Ext = dueDateChangeDocumentProperties.Extension;
                        }
                    }
                   
                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change details found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/GetDueDateChangeCancelRequest", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        public DueDateChangeGetApprovalResponse GetDueDateChangeCancelApproval(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    a.loan_id     " +
                        " ,a.product_id " +
                        " ,a.branch_id   " +
                        " ,a.customer_id   " +
                        " ,a.customer_name   " +
                        " ,to_char(a.loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,a.loan_amount   " +
                        " ,a.installment_paid   " +
                        " ,a.current_due   " +
                        " ,to_char(a.due_date,'dd/MM/yyyy')   due_date   " +
                        " ,a.due_day   " +
                        " ,a.gap_days_interest   " +
                        " ,to_char(a.next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,a.gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,a.additional_charges   " +
                        " ,to_char(a.transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(a.rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,a.treatment_details   " +
                        " ,a.GAP_DAYS_INTEREST_TREATMENT " +
                        " ,a.installment_amount   " +
                        " ,a.attachement   " +
                        " ,a.attachement_ext   " +
                        " ,a.attachement_type   " +
                        " ,a.attachementname   attachementName" +
                        " ,a.reason   " +
                        " ,a.comments   " +
                        " ,a.REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,a.REQUESTED_ON REQUESTED_ON   " +
                        " ,a.due_date_change_id "+
                        " ,a.due_date_change_cancel_id " +
                        " ,a.document_id "+
                        " from DUEDATECHANGE_CANCEL_REQUEST a, DUEDATECHANGE_REQUEST b  WHERE a.loan_id = '" + request.loan_id + "' "+
                        " and a.due_date_change_id = b. due_date_change_id and a.loan_id =b.loan_id  and a.approved_by is  null and a.status_id =2 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                DueDateChangeDocumentProperties dueDateChangeDocument = new DueDateChangeDocumentProperties();
                

                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        dueDateChangeDocument = GetCancelled(loanDataList[0].document_id);

                        if (dueDateChangeDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = dueDateChangeDocument.Data;
                            loanDataList[0].attachement_Ext = dueDateChangeDocument.Extension;
                        }
                    }
                    
                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change cancel request found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/GetDueDateChangeCancelApproval", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public DueDateChangeGapDaysResponse DueDateChangeGapDaysInterest(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysResponse dueDateChangeResponse = new DueDateChangeGapDaysResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string data = objDbConnectionHandler.GetRecord<string>("select fn_DueDateChangeGapDaysWithdt('" + request.LOAN_ID + "',"+request.DUE_DAY+", to_date('" + request.DUE_DATE + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (data != null)
                {
                    string[] DueData = data.Split('|');
                    dueDateChangeResponse.Gap_Days_Interest = Convert.ToDecimal(DueData[0]);
                    dueDateChangeResponse.Next_Due_Date = Convert.ToDateTime(DueData[1]);
                    dueDateChangeResponse.Gap_Days = Convert.ToDecimal(DueData[2]);
                    dueDateChangeResponse.status.code = APIStatus.success;
                    dueDateChangeResponse.status.message = "Success";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueDateChangeResponse.status.code = APIStatus.no_Data_Found;
                    dueDateChangeResponse.status.message = "No Data Found";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDaysInterest", request.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }
        public DueDateChangeGapDaysInterestResponse DueDateChangeGapDaysInterestDate(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysInterestResponse response = new DueDateChangeGapDaysInterestResponse();
            List<DueDateChangeGapDaysInterestProperties> properties = new List<DueDateChangeGapDaysInterestProperties>();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                query = "select to_char(duedate,'dd/MM/yyyy')  duedate  from table(fn_duedatechangegapdates('" + request.LOAN_ID + "'," + request.DUE_DAY + "))";
                properties = objDbConnectionHandler.GetRecords<DueDateChangeGapDaysInterestProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (properties.Count > 0)
                {
                    response.DateList = properties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDaysInterestDate", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        public BlkDueDateChangePostResponse BulkDueDateChangePost(BlkDueDateChangePostRequest request)
        {
            List<string> _CMD = new List<string>();
            int status_id=0;
            string Remark = "";
            decimal GAP_DAYS_INTEREST_AMOUNT = 0;
            //string Next_Due_Date="";
            int Gap_Days_Interest = 0;
            string strings = "";
            BlkDueDateChangePostResponse response = new BlkDueDateChangePostResponse();
            //List<DueDateChangeDocumentProperties> documentList = new List<DueDateChangeDocumentProperties>();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1009 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                objDbConnectionHandler.ExecuteNonQuery("insert into XL_DueDate_TBL (excel_id,excel_name,excel_date,ENTERED_BY) values(" + id + ",UPPER('" + request.excel_name + "'),sysdate,'" + request.entered_by + "')", DbConnectionHandler.SQLMode.Query, null);

                int i = 0;
                for (i = 0; i < request.DueDateBulk.Count(); i++)
                {
                    //var NEXT_DUE_DATE = "";
                    //NEXT_DUE_DATE = request.DueDateBulk[i].Next_Due_Date.ToShortDateString(); /*request.DueDateBulk[i].Next_Due_Date.ToShortDateString(),'dd / MM / yyyy');*/

                     
                    if (request.flag == 1)
                    {
                        string query = "select count(*) from  DUEDATECHANGE_REQUEST t where  t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "' and STATUS_ID =2 ";
                        int app = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (app > 0)
                        {
                            response.outputMessage = "Success";
                            response.status.code = APIStatus.alert;
                            response.status.message = "Already entered  Due Date Change Request";
                            Remark = "Already entered  Due Date Change Request";
                            status_id = 0;
                            response.status.flag = ProcessStatus.success;

                        }

                        else
                        {

                            var nxt_dt = objDbConnectionHandler.GetRecord<string>("select date_format_change('" + request.DueDateBulk[i].Next_Due_Date + "','DDMMYYYY') from dual", DbConnectionHandler.SQLMode.Query, null);

                            DateTime start = Convert.ToDateTime(nxt_dt);
                            string end = objDbConnectionHandler.GetRecord<string>("select to_char( min(x.due_date),'dd/MM/yyyy') from loan_installment_dtl x where x.installment_no in (select min(installment_no) from loan_installment_dtl where  to_date(due_date) >= to_date(sysdate)   and loan_id ='" + request.DueDateBulk[i].LOAN_ID + "') and to_date(x.due_date) >= to_date(sysdate)   and x.loan_id = '" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                            if (end != null)
                            {
                               



                                var cur_dt = objDbConnectionHandler.GetRecord<string>("select date_format_change('" + end + "','DDMMYYYY') from dual", DbConnectionHandler.SQLMode.Query, null);

                                DateTime end1 = Convert.ToDateTime(cur_dt);
                                var diffMonths = (start.Month + start.Year * 12) - (end1.Month + end1.Year * 12);

                                if (diffMonths <= 2)
                                {



                                    var nxt_dt1 = Convert.ToDateTime(nxt_dt).Day;/*Convert.ToDateTime(request.DueDateBulk[i].Next_Due_Date);*/ /*Convert.ToDateTimerequest.DueDateBulk[i].Next_Due_Date;*/
                                                                                                                                               //DateTime nxt_dt1 = DateTime.ParseExact(request.DueDateBulk[i].Next_Due_Date, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                                                                                                                                               //DateTime nxt_dt2 = DateTime.ParseExact(DateTime.Now.ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);



                                    int loanID = objDbConnectionHandler.GetRecord<int>("select  count(*) from loan_master t where t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                                    if (loanID == 1)
                                    {
                                        if (request.DueDateBulk[i].ADDITIONAL_CHARGES != 0 || request.DueDateBulk[i].ADDITIONAL_CHARGES == 0)
                                        {



                                            if (request.DueDateBulk[i].TREATMENT_DETAILS != null)
                                            {
                                                if (request.DueDateBulk[i].REASON != null)
                                                {
                                                    if (request.DueDateBulk[i].GAP_DAYS_INTEREST_TREATMENT != null)
                                                    {









                                                        if (nxt_dt1.ToString() == request.DueDateBulk[i].DUE_DAY.ToString())
                                                        {
                                                            var v = DateTime.Now.ToString("dd / MMM / yyyy"); //Convert.ToDateTime(DateTime.Today).Date.ToString("dd/MMM/yyyy");
                                                            var v1 = nxt_dt;

                                                            if (Convert.ToDateTime(v1) > Convert.ToDateTime(v))
                                                            {
                                                                if (request.DueDateBulk[i].DUE_DAY != 5 && request.DueDateBulk[i].DUE_DAY != 10 && Convert.ToInt32(nxt_dt1) != 5 && Convert.ToInt32(nxt_dt1) != 10)
                                                                {
                                                                    string data = objDbConnectionHandler.GetRecord<string>("select fn_DueDateChangeGapDaysWithdt('" + request.DueDateBulk[i].LOAN_ID + "'," + request.DueDateBulk[i].DUE_DAY + ", to_date('" + nxt_dt + "','dd / MM / yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);


                                                                    if (data != null)
                                                                    {
                                                                        string[] DueData = data.Split('|');
                                                                        GAP_DAYS_INTEREST_AMOUNT = Convert.ToDecimal(DueData[0]);
                                                                        //Next_Due_Date = Convert.ToDateTime(DueData[1]).ToString();
                                                                        Gap_Days_Interest = Convert.ToInt32(DueData[2]);
                                                                        response.status.code = APIStatus.success;
                                                                        response.status.message = "Success";
                                                                        response.status.flag = ProcessStatus.success;
                                                                    }
                                                                    else
                                                                    {
                                                                        response.status.code = APIStatus.no_Data_Found;
                                                                        response.status.message = "No Data Found";
                                                                        response.status.flag = ProcessStatus.success;
                                                                        Remark = "No Data Found";
                                                                        status_id = 0;
                                                                    }

                                                                    int BRANCH_ID = objDbConnectionHandler.GetRecord<int>(" select t.branch_id from loan_master t where t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                                                                    string CUSTOMER_ID = objDbConnectionHandler.GetRecord<string>(" select t.customer_id from loan_master t where t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                                                                    string CUSTOMER_NAME = objDbConnectionHandler.GetRecord<string>(" select t.CUSTOMER_NAME from loan_master t where t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                                                                    string LOAN_DATE = objDbConnectionHandler.GetRecord<string>(" select to_char(t.loan_date,'dd/MM/yyyy') from loan_master t where t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                                                                    int LOAN_AMOUNT = objDbConnectionHandler.GetRecord<int>(" select t.loan_amount from loan_master t where t.loan_id='" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                                                                    string DUE_DATE = objDbConnectionHandler.GetRecord<string>("select to_char( min(x.due_date),'dd/MM/yyyy') from loan_installment_dtl x where x.installment_no in (select min(installment_no) from loan_installment_dtl where  to_date(due_date) >= to_date(sysdate)   and loan_id ='" + request.DueDateBulk[i].LOAN_ID + "') and to_date(x.due_date) >= to_date(sysdate)   and x.loan_id = '" + request.DueDateBulk[i].LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);


                                                                    int INSTALLMENT_PAID = objDbConnectionHandler.GetRecord<int>("select count(*)  from loan_installment_dtl x where loan_id = '" + request.DueDateBulk[i].LOAN_ID + "' and x.processed_date is not null", DbConnectionHandler.SQLMode.Query, null);

                                                                    int CURRENT_DUE = objDbConnectionHandler.GetRecord<int>("select nvl(sum(decode(type, 'D', amount, -1 * amount)),0) from loan_tran  where loan_no = '" + request.DueDateBulk[i].LOAN_ID + "' and account_no = 35703", DbConnectionHandler.SQLMode.Query, null);


                                                                    var TRANSACTION_DATE = DateTime.Now.ToString("dd / MM / yyyy");

                                                                    var RESCHEDULING_EFFECTIVE_DATE = DateTime.Now.ToString("dd / MM / yyyy");

                                                                    int INSTALLMENT_AMOUNT = objDbConnectionHandler.GetRecord<int>(" select distinct t.installment_amount from loan_installment_dtl t where loan_id = '" + request.DueDateBulk[i].LOAN_ID + "' and t.installment_no='" + INSTALLMENT_PAID + "'", DbConnectionHandler.SQLMode.Query, null);



                                                                    //string input_data = request.flag + "^" + request.DueDateBulk[i].LOAN_ID + "^" + request.DueDateBulk[i].PRODUCT_ID + "^" + BRANCH_ID + "^" + CUSTOMER_ID + "^" + CUSTOMER_NAME + "^" + LOAN_DATE + "^" + LOAN_AMOUNT + "^" + INSTALLMENT_PAID + "^" + CURRENT_DUE + "^" + DUE_DATE + "^" + request.DueDateBulk[i].DUE_DAY + "^" + Gap_Days_Interest + "^" + request.DueDateBulk[i].Next_Due_Date + "^" + GAP_DAYS_INTEREST_AMOUNT + "^" + request.DueDateBulk[i].ADDITIONAL_CHARGES + "^" + TRANSACTION_DATE + "^" + RESCHEDULING_EFFECTIVE_DATE + "^" +  request.DueDateBulk[i].TREATMENT_DETAILS + "^" + INSTALLMENT_AMOUNT + "^" + request.DueDateBulk[i].REASON + "^" + request.DueDateBulk[i].COMMENTS + "^" + request.DueDateBulk[i].GAP_DAYS_INTEREST_TREATMENT + "^";
                                                                    string input_data = request.flag + "^" + request.DueDateBulk[i].LOAN_ID + "^" + request.DueDateBulk[i].PRODUCT_ID + "^" + BRANCH_ID + "^" + CUSTOMER_ID + "^" + CUSTOMER_NAME + "^" + LOAN_DATE + "^" + LOAN_AMOUNT + "^" + INSTALLMENT_PAID + "^" + CURRENT_DUE + "^" + DUE_DATE + "^" + request.DueDateBulk[i].DUE_DAY + "^" + Gap_Days_Interest + "^" + request.DueDateBulk[i].Next_Due_Date + "^" + GAP_DAYS_INTEREST_AMOUNT + "^" + request.DueDateBulk[i].ADDITIONAL_CHARGES + "^" + TRANSACTION_DATE + "^" + RESCHEDULING_EFFECTIVE_DATE + "^" + request.DueDateBulk[i].GAP_DAYS_INTEREST_TREATMENT + "^" + INSTALLMENT_AMOUNT + "^" + request.DueDateBulk[i].REASON + "^" + request.DueDateBulk[i].COMMENTS + "^" + request.DueDateBulk[i].TREATMENT_DETAILS + "^";

                                                                    strings = "";
                                                                    DynamicParameters param1 = new DynamicParameters();
                                                                    param1.Add("FirmID", request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 14);
                                                                    param1.Add("BranchID", BRANCH_ID, DbType.Int32, ParameterDirection.Input);
                                                                    param1.Add("PrdID", request.DueDateBulk[i].PRODUCT_ID, DbType.Int32, ParameterDirection.Input);
                                                                    param1.Add("InputData", input_data, DbType.String, ParameterDirection.Input, 4000);
                                                                    param1.Add("UserID", request.entered_by, DbType.String, ParameterDirection.Input, 1000);
                                                                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                                                                    objDbConnectionHandler.ExecuteNonQuery("sp_duedate_change", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                                                                    strings = param1.Get<string>("OutputMessage").ToString();


                                                                    if (strings != "-1")
                                                                    {
                                                                        string[] custDetails = strings.Split('^');
                                                                        strings = custDetails[0];
                                                                        string condition = custDetails[1];
                                                                        if (condition == "0")
                                                                        {
                                                                            response.outputMessage = "Alert";
                                                                            response.status.code = APIStatus.alert;
                                                                            Remark = "Not sufficient balance in customer account to adjust charges";
                                                                            status_id = 0;
                                                                        }
                                                                        if (condition == "1")
                                                                        {
                                                                            //response.outputMessage = "Success";
                                                                            //response.status.code = APIStatus.success;
                                                                            //Remark = "Success";
                                                                            //status_id = 1;

                                                                            //string input_data2 = 2 + "^" + response.DueDateList[j].LOAN_ID + "^ 43 ^" + appList[k].BRANCH_ID + "^" + appList[k].CUSTOMER_ID + "^" + appList[k].CUSTOMER_NAME + "^" + appList[k].LOAN_DATE + "^" + appList[k].LOAN_AMOUNT + "^" + appList[k].INSTALLMENT_PAID + "^" + appList[k].CURRENT_DUE + "^" + appList[k].DUE_DATE + "^" + response.DueDateList[j].DUE_DAY + "^" + appList[k].Gap_Days_Interest + "^" + response.DueDateList[j].Next_Due_Date + "^" + appList[k].gap_days_interest_amount + "^" + response.DueDateList[j].ADDITIONAL_CHARGES + "^" + appList[k].TRANSACTION_DATE + "^" + appList[k].RESCHEDULING_EFFECTIVE_DATE + "^" + response.DueDateList[j].TREATMENT_DETAILS + "^" + appList[k].INSTALLMENT_AMOUNT + "^" + response.DueDateList[j].REASON + "^" + null + "^" + response.DueDateList[j].GAP_DAYS_INTEREST_TREATMENT + "^";
                                                                            //string input_data2 = 2 + "^" + response.DueDateList[j].LOAN_ID + "^" + response.appList[k].BRANCH_ID + "^ 43 ^"  + response.appList[k].CUSTOMER_ID + "^" + response.appList[k].CUSTOMER_NAME + "^" + response.appList[k].LOAN_DATE + "^" + response.appList[k].LOAN_AMOUNT + "^" + response.appList[k].INSTALLMENT_PAID + "^" + response.appList[k].CURRENT_DUE + "^" + response.appList[k].DUE_DATE + "^" + response.DueDateList[j].DUE_DAY + "^" + response.appList[k].Gap_Days_Interest + "^" + response.DueDateList[j].Next_Due_Date + "^" + response.appList[k].gap_days_interest_amount + "^" + response.DueDateList[j].ADDITIONAL_CHARGES + "^" + response.appList[k].TRANSACTION_DATE + "^" + response.appList[k].RESCHEDULING_EFFECTIVE_DATE + "^" + response.DueDateList[j].TREATMENT_DETAILS + "^" + response.appList[k].INSTALLMENT_AMOUNT + "^" + response.DueDateList[j].REASON + "^" + null + "^" + response.DueDateList[j].GAP_DAYS_INTEREST_TREATMENT + "^";

                                                                            //string input_data2 = 2 + "^" + request.DueDateBulk[i].LOAN_ID + "^" + request.DueDateBulk[i].PRODUCT_ID + "^" + BRANCH_ID + "^" + CUSTOMER_ID + "^" + CUSTOMER_NAME + "^" + LOAN_DATE + "^" + LOAN_AMOUNT + "^" + INSTALLMENT_PAID + "^" + CURRENT_DUE + "^" + DUE_DATE + "^" + request.DueDateBulk[i].DUE_DAY + "^" + Gap_Days_Interest + "^" + request.DueDateBulk[i].Next_Due_Date + "^" + GAP_DAYS_INTEREST_AMOUNT + "^" + request.DueDateBulk[i].ADDITIONAL_CHARGES + "^" + TRANSACTION_DATE + "^" + RESCHEDULING_EFFECTIVE_DATE + "^" + request.DueDateBulk[i].TREATMENT_DETAILS + "^" + INSTALLMENT_AMOUNT + "^" + request.DueDateBulk[i].REASON + "^" + request.DueDateBulk[i].COMMENTS + "^" + request.DueDateBulk[i].GAP_DAYS_INTEREST_TREATMENT + "^";
                                                                            string input_data2 = 2 + "^" + request.DueDateBulk[i].LOAN_ID + "^" + request.DueDateBulk[i].PRODUCT_ID + "^" + BRANCH_ID + "^" + CUSTOMER_ID + "^" + CUSTOMER_NAME + "^" + LOAN_DATE + "^" + LOAN_AMOUNT + "^" + INSTALLMENT_PAID + "^" + CURRENT_DUE + "^" + DUE_DATE + "^" + request.DueDateBulk[i].DUE_DAY + "^" + Gap_Days_Interest + "^" + request.DueDateBulk[i].Next_Due_Date + "^" + GAP_DAYS_INTEREST_AMOUNT + "^" + request.DueDateBulk[i].ADDITIONAL_CHARGES + "^" + TRANSACTION_DATE + "^" + RESCHEDULING_EFFECTIVE_DATE + "^" + request.DueDateBulk[i].GAP_DAYS_INTEREST_TREATMENT + "^" + INSTALLMENT_AMOUNT + "^" + request.DueDateBulk[i].REASON + "^" + null + "^" + request.DueDateBulk[i].TREATMENT_DETAILS + "^";


                                                                            strings = "";
                                                                            param1 = new DynamicParameters();
                                                                            param1.Add("FirmID", request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 14);
                                                                            param1.Add("BranchID", BRANCH_ID, DbType.Int32, ParameterDirection.Input);
                                                                            param1.Add("PrdID", request.DueDateBulk[i].PRODUCT_ID, DbType.Int32, ParameterDirection.Input);
                                                                            param1.Add("InputData", input_data2, DbType.String, ParameterDirection.Input, 4000);
                                                                            param1.Add("UserID", request.entered_by, DbType.String, ParameterDirection.Input, 1000);
                                                                            param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                                                                            objDbConnectionHandler.ExecuteNonQuery("sp_duedate_change", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                                                                            strings = param1.Get<string>("OutputMessage").ToString();


                                                                            if (strings != "-1")
                                                                            {
                                                                                custDetails = strings.Split('^');
                                                                                strings = custDetails[0];
                                                                                condition = custDetails[1];
                                                                                if (condition == "0")
                                                                                {
                                                                                    response.outputMessage = "Alert";
                                                                                    response.status.code = APIStatus.alert;
                                                                                    Remark = "Not sufficient balance in customer account to adjust charges";
                                                                                    status_id = 0;
                                                                                }
                                                                                if (condition == "1")
                                                                                {
                                                                                    response.outputMessage = "Success";
                                                                                    response.status.code = APIStatus.success;
                                                                                    Remark = "Success";
                                                                                    status_id = 1;
                                                                                }
                                                                                if (condition == "2")
                                                                                {
                                                                                    response.outputMessage = "Failed";
                                                                                    response.status.code = APIStatus.failed;
                                                                                }
                                                                                response.status.message = strings;
                                                                                response.status.flag = ProcessStatus.success;
                                                                            }
                                                                            else
                                                                            {
                                                                                response.outputMessage = "Failed";
                                                                                response.status.code = APIStatus.exception;
                                                                                response.status.message = strings;
                                                                                response.status.flag = ProcessStatus.success;
                                                                                Remark = "Entered data is wrong";
                                                                                status_id = 0;

                                                                            }



                                                                        }
                                                                        if (condition == "2")
                                                                        {
                                                                            response.outputMessage = "Failed";
                                                                            response.status.code = APIStatus.failed;
                                                                        }
                                                                        response.status.message = strings;
                                                                        response.status.flag = ProcessStatus.success;
                                                                    }
                                                                    else
                                                                    {
                                                                        response.outputMessage = "Failed";
                                                                        response.status.code = APIStatus.exception;
                                                                        response.status.message = strings;
                                                                        response.status.flag = ProcessStatus.success;
                                                                        Remark = "Entered data is wrong";
                                                                        status_id = 0;

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    Remark = " 5 and 10 are Not Allowd for Due Day and Next Due Date";
                                                                    status_id = 0;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                Remark = "Enter a valid Next due date";
                                                                status_id = 0;
                                                            }

                                                        }
                                                        else
                                                        {
                                                            Remark = "Due day and Day in next due date are not same";
                                                            status_id = 0;
                                                        }


                                                    }
                                                    else
                                                    {
                                                        Remark = "ENTER GAP DAYS INTEREST TREATMENT";
                                                        status_id = 0;

                                                    }



                                                }
                                                else
                                                {
                                                    Remark = "ENTER REASON";
                                                    status_id = 0;

                                                }


                                            }
                                            else
                                            {
                                                Remark = "ENTER TREATMENT DETAILS";
                                                status_id = 0;

                                            }
                                        }
                                        else
                                        {
                                            Remark = "ENTER ADDITIONAL CHARGES";
                                            status_id = 0;
                                        }




                                    }
                                    else
                                    {
                                        Remark = "Enter a valid Loan ID";
                                        status_id = 0;

                                    }
                                }
                                else
                                {
                                    Remark = "next due date is two months greater than current due date";
                                    status_id = 0;

                                }
                            }
                            else
                            {
                                Remark = "Due date is matured";
                                status_id = 0;

                            }






                        }
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.message = "No Data Found";
                        response.status.flag = ProcessStatus.failed;
                        Remark = "No Data Found";
                        status_id = 0;

                    }
                    _CMD.Add("insert into BULKDUEDATECHANGEPOST(LOAN_ID,DUE_DAY,NEXT_DUE_DATE,ADDITIONAL_CHARGES,GAP_DAYS_INTEREST_TREATMENT,TREATMENT_DETAILS,REASON,EX_ID,STATUS_ID,REMARK) values('" + request.DueDateBulk[i].LOAN_ID + "','" + request.DueDateBulk[i].DUE_DAY + "','" + request.DueDateBulk[i].Next_Due_Date + "','" + request.DueDateBulk[i].ADDITIONAL_CHARGES + "','"+ request.DueDateBulk[i].GAP_DAYS_INTEREST_TREATMENT + "','"+ request.DueDateBulk[i].TREATMENT_DETAILS + "','"+ request.DueDateBulk[i].REASON + "'," + id + ","+ status_id + ",'" + Remark + "')");
                    

                }

                objDbConnectionHandler.ExecuteNonQuery("update key_master set value=value+1 where key_id = 1009 and PRODUCT_ID = 43", DbConnectionHandler.SQLMode.Query, null);


                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    List<duedateBulkUploadProperties> DueDateList = objDbConnectionHandler.GetRecords<duedateBulkUploadProperties>("select distinct t.LOAN_ID,t.DUE_DAY,t.NEXT_DUE_DATE,t.ADDITIONAL_CHARGES,t.GAP_DAYS_INTEREST_TREATMENT,t.TREATMENT_DETAILS,t.REASON,EX_ID,t.STATUS_ID,t.REMARK from BULKDUEDATECHANGEPOST t where t.EX_ID = " + id + "", DbConnectionHandler.SQLMode.Query, null);
                    response.outputMessage = strings;
                    response.DueDateList = DueDateList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;

                    //for(int j=0; j < response.DueDateList.Count; j++)
                    //  {
                    //      var st_id =  objDbConnectionHandler.GetRecord<int>("select t.status_id  from BULKDUEDATECHANGEPOST t where t.loan_id="+ response.DueDateList[j].LOAN_ID + "and EX_ID="+ id + "", DbConnectionHandler.SQLMode.Query, null);

                    //      if(st_id == 1)
                    //      {
                    //          List<app_bulkProperties> appList = objDbConnectionHandler.GetRecords<app_bulkProperties>("select t.BRANCH_ID,t.CUSTOMER_ID,t.CUSTOMER_NAME,t.LOAN_DATE,t.LOAN_AMOUNT,t.INSTALLMENT_PAID,t.CURRENT_DUE,t.DUE_DATE,t.Gap_Days_Interest,t.gap_days_interest_amount,t.TRANSACTION_DATE,t.RESCHEDULING_EFFECTIVE_DATE,t.INSTALLMENT_AMOUNT,t.comments from DUEDATECHANGE_REQUEST t where t.loan_id=" + response.DueDateList[j].LOAN_ID + "", DbConnectionHandler.SQLMode.Query, null);
                    //          for (int k = 0; k < appList.Count; k++)
                    //          {
                    //              int p_id = 43;
                    //              string input_data2 = 2 + "^" + response.DueDateList[j].LOAN_ID + "^ 43 ^" + appList[k].BRANCH_ID + "^" + appList[k].CUSTOMER_ID + "^" + appList[k].CUSTOMER_NAME + "^" + appList[k].LOAN_DATE + "^" + appList[k].LOAN_AMOUNT + "^" + appList[k].INSTALLMENT_PAID + "^" + appList[k].CURRENT_DUE + "^" + appList[k].DUE_DATE + "^" + response.DueDateList[j].DUE_DAY + "^" + appList[k].Gap_Days_Interest + "^" + response.DueDateList[j].Next_Due_Date + "^" + appList[k].gap_days_interest_amount + "^" + response.DueDateList[j].ADDITIONAL_CHARGES + "^" + appList[k].TRANSACTION_DATE + "^" + appList[k].RESCHEDULING_EFFECTIVE_DATE + "^" + response.DueDateList[j].TREATMENT_DETAILS + "^" + appList[k].INSTALLMENT_AMOUNT + "^" + response.DueDateList[j].REASON + "^"+null+"^" + response.DueDateList[j].GAP_DAYS_INTEREST_TREATMENT + "^";
                    //              //string input_data2 = 2 + "^" + response.DueDateList[j].LOAN_ID + "^" + response.appList[k].BRANCH_ID + "^ 43 ^"  + response.appList[k].CUSTOMER_ID + "^" + response.appList[k].CUSTOMER_NAME + "^" + response.appList[k].LOAN_DATE + "^" + response.appList[k].LOAN_AMOUNT + "^" + response.appList[k].INSTALLMENT_PAID + "^" + response.appList[k].CURRENT_DUE + "^" + response.appList[k].DUE_DATE + "^" + response.DueDateList[j].DUE_DAY + "^" + response.appList[k].Gap_Days_Interest + "^" + response.DueDateList[j].Next_Due_Date + "^" + response.appList[k].gap_days_interest_amount + "^" + response.DueDateList[j].ADDITIONAL_CHARGES + "^" + response.appList[k].TRANSACTION_DATE + "^" + response.appList[k].RESCHEDULING_EFFECTIVE_DATE + "^" + response.DueDateList[j].TREATMENT_DETAILS + "^" + response.appList[k].INSTALLMENT_AMOUNT + "^" + response.DueDateList[j].REASON + "^" + null + "^" + response.DueDateList[j].GAP_DAYS_INTEREST_TREATMENT + "^";

                    //              string strings = "";
                    //              DynamicParameters param1 = new DynamicParameters();
                    //              param1.Add("FirmID", request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 14);
                    //              param1.Add("BranchID", appList[0].BRANCH_ID, DbType.Int32, ParameterDirection.Input);
                    //              param1.Add("PrdID", p_id, DbType.Int32, ParameterDirection.Input);
                    //              param1.Add("InputData", input_data2, DbType.String, ParameterDirection.Input, 4000);
                    //              param1.Add("UserID", request.entered_by, DbType.String, ParameterDirection.Input, 1000);
                    //              param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                    //              objDbConnectionHandler.ExecuteNonQuery("sp_duedate_change", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    //              strings = param1.Get<string>("OutputMessage").ToString();


                    //              if (strings != "-1")
                    //              {
                    //                  string[] custDetails = strings.Split('^');
                    //                  strings = custDetails[0];
                    //                  string condition = custDetails[1];
                    //                  if (condition == "0")
                    //                  {
                    //                      response.outputMessage = "Alert";
                    //                      response.status.code = APIStatus.alert;
                    //                      Remark = "Not sufficient balance in customer account to adjust charges";
                    //                      status_id = 0;
                    //                  }
                    //                  if (condition == "1")
                    //                  {
                    //                      response.outputMessage = "Success";
                    //                      response.status.code = APIStatus.success;
                    //                      Remark = "Success";
                    //                      status_id = 1;
                    //                  }
                    //                  if (condition == "2")
                    //                  {
                    //                      response.outputMessage = "Failed";
                    //                      response.status.code = APIStatus.failed;
                    //                  }
                    //                  response.status.message = strings;
                    //                  response.status.flag = ProcessStatus.success;
                    //              }
                    //              else
                    //              {
                    //                  response.outputMessage = "Failed";
                    //                  response.status.code = APIStatus.exception;
                    //                  response.status.message = strings;
                    //                  response.status.flag = ProcessStatus.success;
                    //                  Remark = "Entered data is wrong";
                    //                  status_id = 0;

                    //              }
                    //          }
                    //      }
                    //}

                }
                else
                {
                    response.status.code = APIStatus.exception;
                    response.status.message = "failed";
                    response.status.flag = ProcessStatus.failed;
                }


            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/BulkDueDateChangePost", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        
        public xlDueDateBulkUploadResponse xlcheckDueDateBulkUpload(xlDueDateBulkUploadRequest request)
        {
            xlDueDateBulkUploadResponse response = new xlDueDateBulkUploadResponse();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from XL_DueDate_TBL where UPPER(trim(excel_name))=UPPER(trim('" + request.excel_name + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.outputMessage = "Same Excel Uploaded";
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }


            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/XlcheckDueDateBulkUpload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }

        #region "Image writing MongoDB"
        /// <summary>
        /// Add or Modify Application Documents
        /// </summary>
        /// <param name="transactionType">1- Add 2--Update</param>
        /// <param name="applicationDocumentProperties"> Application Document Object</param>
        private int UpdateDocuments(int transactionType, DueDateChangeDocumentProperties applicationDocumentProperties,string loanDetails)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    if(loanDetails=="1")
                    {
                        mongoDbConnectionHandler.Insert("DueDateChange_Documents", applicationDocumentProperties);

                    }
                    else if(loanDetails=="4")
                    {
                        mongoDbConnectionHandler.Insert("DueDateChange_Cancel_Documents	", applicationDocumentProperties);
                    }
                }
                //else
                //{
                //    mongoDbConnectionHandler.Update("DueDateChange_Documents", applicationDocumentProperties, "DocumentNo", applicationDocumentProperties.DocumentNo);
                //}
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;





        }



        #endregion



        public DueDateChangeGapDaysInterestResponse Capitalize(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysInterestResponse response = new DueDateChangeGapDaysInterestResponse();
            List<DueDateChangeGapDaysInterestProperties> properties = new List<DueDateChangeGapDaysInterestProperties>();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                query = "select to_char(duedate,'dd/MM/yyyy')  duedate  from table(fn_duedatechangegapdates('" + request.LOAN_ID + "'," + request.DUE_DAY + "))";
                properties = objDbConnectionHandler.GetRecords<DueDateChangeGapDaysInterestProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (properties.Count > 0)
                {
                    response.DateList = properties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDaysInterestDate", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }




        public DueDateChangeGapDaysResponse Chargeseperately(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysResponse dueDateChangeResponse = new DueDateChangeGapDaysResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string data = objDbConnectionHandler.GetRecord<string>("select fn_DueDateChangeGapDaysWithdt('" + request.LOAN_ID + "'," + request.DUE_DAY + ", to_date('" + request.DUE_DATE + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (data != null)
                {
                    string[] DueData = data.Split('|');
                    dueDateChangeResponse.Gap_Days_Interest = Convert.ToDecimal(DueData[0]);
                    dueDateChangeResponse.Next_Due_Date = Convert.ToDateTime(DueData[1]);
                    dueDateChangeResponse.Gap_Days = Convert.ToDecimal(DueData[2]);
                    dueDateChangeResponse.status.code = APIStatus.success;
                    dueDateChangeResponse.status.message = "Success";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueDateChangeResponse.status.code = APIStatus.no_Data_Found;
                    dueDateChangeResponse.status.message = "No Data Found";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDaysInterest", request.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }


        public DueDateChangeGetApprovalResponse nointerest(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    loan_id     " +
                        " ,product_id " +
                        " ,branch_id   " +
                        " ,customer_id   " +
                        " ,customer_name   " +
                        " ,to_char(loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,loan_amount   " +
                        " ,installment_paid   " +
                        " ,current_due   " +
                        " ,to_char(due_date,'dd/MM/yyyy')   due_date   " +
                        " ,due_day   " +
                        " ,gap_days_interest   " +
                        " ,to_char(next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,additional_charges   " +
                        " ,to_char(transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,treatment_details   " +
                        " ,GAP_DAYS_INTEREST_TREATMENT " +
                        " ,installment_amount   " +
                        " ,attachement   " +
                        " ,attachement_ext   " +
                        " ,attachement_type   " +
                        " ,attachementname   attachementName" +
                        " ,reason   " +
                        " ,comments   " +
                        " ,REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,REQUESTED_ON REQUESTED_ON   " +
                        " ,due_date_change_id " +
                        " ,document_id " +
                        " from DUEDATECHANGE_REQUEST WHERE loan_id = '" + request.loan_id + "' and approved_by is not null and status_id =1 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                DueDateChangeDocumentProperties dueDateChangeDocumentProperties = new DueDateChangeDocumentProperties();


                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        dueDateChangeDocumentProperties = Get(loanDataList[0].document_id);

                        if (dueDateChangeDocumentProperties == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = dueDateChangeDocumentProperties.Data;
                            loanDataList[0].attachement_Ext = dueDateChangeDocumentProperties.Extension;
                        }
                    }

                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change details found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/nointerest", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }



       

    }
}
