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

namespace LMSAPI.V1.BLL
{
    public class ReschedulingManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public ReschedulingResponse GetLoanData(LoanSearchRequest loanSearchRequest)
        {
            ReschedulingResponse loanSearchResponse = new ReschedulingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    //query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    query = "select t.branch_id, t.loan_id loan_id, t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name, t.tenure, t.interest_rate, t.DISBURSED_AMOUNT, t.loan_status LoanStatus from loan_master t left join loan_classification_master c on c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0), customer a, branch_master b where a.cust_id = t.customer_id and b.branch_id = t.branch_id and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " order by t.customer_name";

                }
                else if (loanSearchRequest.SEARCH_TYPE == "APPLICATION_ID")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "CUSTOMER_ID")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "MOBILE_PHONE")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "PRIMARY_PHONE")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                //else if (loanSearchRequest.SEARCH_TYPE == "Payment_Ref_No")
                //{
                //    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c,PAYMENT_VIEWER p where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and p." + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and p.loan_id=t.loan_id and  t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                //}
                else
                {
                    //    if(loanSearchRequest.FUNCTION_ID ==75)
                    //    //query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    //    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status  LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    //}
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";

                }
                List<CustLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                //for (int i = 0; i < loanDataList.Count; i++)
                //{
                //    string LoanBalance = "0";
                //    string qryLoanBalance = "select sum(w.principal_amount - w.principal_rcvd) as LoanBalance from loan_installment_dtl w where w.loan_id = '" + loanDataList[i].LOAN_ID.ToString() + "' and to_date(w.c_due_date) > to_date(lms_GET_DATE)";
                //    LoanBalance = objDbConnectionHandler.GetRecord<string>(qryLoanBalance, DbConnectionHandler.SQLMode.Query, null);

                //    string DebtorsBalance = "0";
                //    string qryDebtBalance = "select sum(w.principal_amount + w.actual_interest - w.principal_rcvd - w.interest_rcvd) as DebtorsBalance from loan_installment_dtl w where w.loan_id = '" + loanDataList[i].LOAN_ID.ToString() + "' and to_date(w.c_due_date) <= to_date(lms_GET_DATE) ";
                //    DebtorsBalance = objDbConnectionHandler.GetRecord<string>(qryDebtBalance, DbConnectionHandler.SQLMode.Query, null);

                //    string maturityDate = "";
                //    string qryMaturityDate = "select max(due_date) as maturityDate from loan_installment_dtl where loan_id = '" + loanDataList[i].LOAN_ID.ToString() + "'";
                //    maturityDate = objDbConnectionHandler.GetRecord<string>(qryMaturityDate, DbConnectionHandler.SQLMode.Query, null);

                //    loanDataList[i].Maturity_Date = maturityDate;
                //    loanDataList[i].Net_Outstanding = Convert.ToDecimal(LoanBalance) + Convert.ToDecimal(DebtorsBalance);


                //}
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;

                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "Loan Details Not Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getLoanData", loanSearchRequest.ToString(), ex.Message, null);

            }
            return loanSearchResponse;
        }
        public ReschedulingResponse getRescheduledetails(ReschedulingRequest _rescheduleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ReschedulingResponse reScheduleResponse = new ReschedulingResponse();

            try
            {
                string query = "select * from table(Restructure_Data1(" + _rescheduleRequest.FIRM_ID + "," + _rescheduleRequest.branch_id + "," + _rescheduleRequest.module_id + ",'" + _rescheduleRequest.inputdata + "'))";
                List<ReschedulingProperties> reScheduleList = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (reScheduleList.Count() > 0)
                {
                    string[] str = reScheduleList[0].OUTPUT_STRING.Split('~');
                    reScheduleResponse.TENURE = Convert.ToDecimal(str[0]);
                    reScheduleResponse.ROI = Convert.ToDecimal(str[1]);
                    reScheduleResponse.EMI_AMOUNT = Convert.ToDecimal(str[2]);
                    reScheduleResponse.status.code = APIStatus.success;
                    reScheduleResponse.status.message = "Success";
                    reScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    reScheduleResponse.status.code = APIStatus.no_Data_Found;
                    reScheduleResponse.status.message = "No Data Found";
                    reScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reScheduleResponse.status.flag = ProcessStatus.failed;
                reScheduleResponse.status.code = APIStatus.exception;
                reScheduleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getRescheduledetails", _rescheduleRequest.ToString(), ex.Message, null);
            }
            return reScheduleResponse;
        }
        public ReschedulingResponse getRestructuringSchedule(ReschedulingRequest _rescheduleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ReschedulingResponse reScheduleResponse = new ReschedulingResponse();

            try
            {
                string query = "select * from table(Restructure_schedule(" + _rescheduleRequest.FIRM_ID + "," + _rescheduleRequest.branch_id + "," + _rescheduleRequest.module_id + ",'" + _rescheduleRequest.inputdata + "'))";
                List<ReschedulingProperties> reScheduleList = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (reScheduleList.Count() > 0)
                {
                    reScheduleResponse.instScheduleList = reScheduleList;
                    reScheduleResponse.status.code = APIStatus.success;
                    reScheduleResponse.status.message = "Success";
                    reScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    reScheduleResponse.status.code = APIStatus.no_Data_Found;
                    reScheduleResponse.status.message = "No Data Found";
                    reScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reScheduleResponse.status.flag = ProcessStatus.failed;
                reScheduleResponse.status.code = APIStatus.exception;
                reScheduleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getRestructuringSchedule", _rescheduleRequest.ToString(), ex.Message, null);
            }
            return reScheduleResponse;
        }
        public ReschedulingResponse AddRescheduling(ReschedulingInputRequest _reschedinpRequest)
        {
            ReschedulingResponse reschResponse = new ReschedulingResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string[] loanDetails = _reschedinpRequest.inputdata.Split('^');
                if (loanDetails[5] == "2" || loanDetails[5] == "3")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from RESTRUCTURING_REQUEST where loan_id='" + _reschedinpRequest.LoanID+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _reschedinpRequest.userid)
                    {
                        reschResponse.status.message = "Maker and Author should not be same"; 
                        reschResponse.status.flag = ProcessStatus.failed;
                        return reschResponse;
                    }
                }
                if (loanDetails[5] == "5" || loanDetails[5] == "6")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from RESTRUCTURING_CANCEL_REQUEST where loan_id='" + _reschedinpRequest.LoanID + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _reschedinpRequest.userid)
                    {
                        reschResponse.status.message = "Maker and Author should not be same";
                        reschResponse.status.flag = ProcessStatus.failed;
                        return reschResponse;
                    }
                }
                string strings = "";
                string input_data = _reschedinpRequest.inputdata + _reschedinpRequest.Reason;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _reschedinpRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", _reschedinpRequest.branch_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("ModuleID", _reschedinpRequest.module_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", input_data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", _reschedinpRequest.userid, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("RESTRUCTURING", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                int result = 0;
                List<string> CMD = new List<string>();

                if (_reschedinpRequest.flag == 1)
                {
                    if (loanDetails[5] == "1")
                    {
                        if (_reschedinpRequest.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(_reschedinpRequest.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update RESTRUCTURING_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + _reschedinpRequest.attachement_Ext + "',ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' where loan_id ='" + _reschedinpRequest.LoanID + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                    if (loanDetails[5] == "4")
                    {
                        if (_reschedinpRequest.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(_reschedinpRequest.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update RESTRUCTURING_CANCEL_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + _reschedinpRequest.attachement_Ext + "',ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' where loan_id ='" + _reschedinpRequest.LoanID + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                }
                else if (_reschedinpRequest.flag == 0 && _reschedinpRequest.attachement != null && (loanDetails[5] == "1" || loanDetails[5] == "4"))
                {
                    int documentNo = 0;
                    ReschedulingDocumentProperties reschedulingDocumentProperties = new ReschedulingDocumentProperties();
                    List<ReschedulingDocumentProperties> reschedule_List = new List<ReschedulingDocumentProperties>();
                    GeneralDataManager generalDataManager = new GeneralDataManager();

                    string application_Id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + _reschedinpRequest.LoanID+"'", DbConnectionHandler.SQLMode.Query, null);
                    int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);
                    int product_id = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + _reschedinpRequest.LoanID+"'", DbConnectionHandler.SQLMode.Query, null);
                    if (loanDetails[5] == "1")
                    {
                        documentNo = int.Parse(product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 148, product_id));
                        CMD.Add("update RESTRUCTURING_REQUEST set  ATTACHEMENTNAME = '" + _reschedinpRequest.attachementName + "', ATTACHEMENT_TYPE = '" + _reschedinpRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "'  where loan_id = '" + _reschedinpRequest.LoanID + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 148, product_id);
                        CMD.Add(query);
                    }
                    else if (loanDetails[5] == "4")
                    {
                        documentNo = int.Parse(product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 149, product_id));
                        CMD.Add("update RESTRUCTURING_CANCEL_REQUEST set  ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "'  where loan_id = '" + _reschedinpRequest.LoanID + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 149, product_id);
                        CMD.Add(query);
                    }
                    objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    reschedulingDocumentProperties.ApplicationId = Convert.ToInt32(application_Id);
                    reschedulingDocumentProperties.DocumentNo = documentNo;
                    reschedulingDocumentProperties.Extension = _reschedinpRequest.attachement_Ext;

                    try
                    {
                        reschedulingDocumentProperties.Data = Convert.FromBase64String(_reschedinpRequest.attachement);
                    }
                    catch (Exception ex)
                    {
                        reschResponse.status.code = APIStatus.invalidParameterValue;
                        reschResponse.status.message = "Please provide a valid document format[should be base64] ";
                        reschResponse.status.flag = ProcessStatus.success;
                        return reschResponse;
                    }

                    reschedule_List.Add(reschedulingDocumentProperties);

                    for (int k1 = 0; k1 < reschedule_List.Count; k1++)
                    {
                        ReschedulingDocumentProperties rescheduleDocumentMongo = reschedule_List[k1];
                        if (Docflag == 0)
                        {
                            UpdateDocuments(1, rescheduleDocumentMongo, loanDetails[5]);
                        }


                    }


                }

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                        reschResponse.outputMessage = "Success";
                        reschResponse.status.code = APIStatus.success;
                        reschResponse.status.message = custDetails[0];
                        reschResponse.status.flag = ProcessStatus.success;
                    }
                    if (custDetails[1] == "0")
                    {
                        reschResponse.outputMessage = "Success";
                        reschResponse.status.code = APIStatus.alert;
                        reschResponse.status.message = custDetails[0];
                        reschResponse.status.flag = ProcessStatus.success;
                    }

                }
                else
                {
                    reschResponse.outputMessage = "Failed";
                    reschResponse.status.code = APIStatus.exception;
                    reschResponse.status.message = strings;
                    reschResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reschResponse.status.flag = ProcessStatus.failed;
                reschResponse.status.code = APIStatus.exception;
                reschResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling", _reschedinpRequest.ToString(), ex.Message, null);
            }
            return reschResponse;
        }
        public ReschedulingResponse getLoansForApproval()
        {
            ReschedulingResponse loanSearchResponse = new ReschedulingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //query = "select t.LOAN_ID,t.CUSTOMER_NAME,t.LOAN_AMOUNT,a.proposed_tenure PROPOSED_TENURE,a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI,RESCHEDULE_MODE from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id   and a.status_id = 1 order by t.CUSTOMER_NAME";
                query = "select t.LOAN_ID,t.CUSTOMER_NAME,t.LOAN_AMOUNT from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id   and a.status_id = 1 order by t.CUSTOMER_NAME";
                List<CustLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "No Data Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getLoansForApproval", "".ToString(), ex.Message, null);
            }
            return loanSearchResponse;
        }
        public ReschedulingResponse getLoanDetailsForApproval(ReschedulingGetRequest _reschedinpRequest)
        {
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();
            ReschedulingResponse loanSearchResponse = new ReschedulingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t.CUSTOMER_NAME, " +
                        " t.LOAN_AMOUNT,to_char(t.LOAN_DATE,'dd/MM/yyyy')  LOAN_DATE,t.TENURE,t.INTEREST_RATE, " +
                        " a.outstanding,t.LOAN_ID,reschedule_mode,a.proposed_tenure PROPOSED_TENURE," +
                        " a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI, " +
                        " a.REMARKS, to_char(a.maturity_date, 'dd/MM/yyyy') maturity_date, " +
                        " (select to_char(due_date,'dd/MM/yyyy') from loan_installment_dtl where loan_id = '" + _reschedinpRequest.loan_id + "' and installment_no=1) emi_date,  " +
                        " a.FREQUENCY  frequency , to_char(a.DUE_DATE,'dd/MM/yyyy')  due_date, a.RATE_TYPE  rate_type, a.ANCHOR_TYPE  anchor_type, a.INSTALLMENT_AMOUNT installment_amount, " +
                        " a.attachement " +
                        "  ,a.ANCHOR_RATE " +
                        " , a.attachement_ext " +
                        " , a.attachement_type " +
                        " , a.attachementname  attachementName" +
                        " , to_char(a.TRANSACTION_DATE,'dd/MM/yyyy')	 TRANSACTION_DATE" +
                        " , to_char(a.RESCHEDULING_EFFECTIVE_DATE,'dd/MM/yyyy')	RESCHEDULING_EFFECTIVE_DATE" +
                        " , a.ADDITIONAL_CHARGES	" +
                        " , a.TREATMENT_DETAILS	" +
                        " , a.REASON  	" +
                        " , to_char(a.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE  	" +
                        " , a.INSTALLMENT_PLAN " +
                        " , a.REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , a.REQUESTED_ON REQUESTED_ON " +
                        " , a.PROPOSED_VALUE proposed " +
                        " , a.DOCUMENT_ID " +
                        " from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id and t.loan_id = '" + _reschedinpRequest.loan_id + "' and status_id =2";
                List<CustRescheduleLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustRescheduleLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        reschedulingDocument = Get(loanDataList[0].document_id);

                        if (reschedulingDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                            loanDataList[0].attachement_Ext = reschedulingDocument.Extension;
                        }
                    }


                    loanSearchResponse.RescheduleDataList = loanDataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "There is no request against this loanid";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getLoanDetailsForApproval", _reschedinpRequest.ToString(), ex.Message, null);
            }
            return loanSearchResponse;
        }

        #region Get Document Mongo DB
        private ReschedulingDocumentProperties Get(int document_id)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();
            
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);

                if (Docflag == 0)
                {
                    reschedulingDocument = mongoDbConnectionHandler.Select<ReschedulingDocumentProperties>("Reschedule_Documents", "DocumentNo", document_id);

                }
                
            return reschedulingDocument;
        }

        private ReschedulingDocumentProperties GetCancelled(int document_id)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();
           
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);

                if (Docflag == 0)
                {
                    reschedulingDocument = mongoDbConnectionHandler.Select<ReschedulingDocumentProperties>("RescheduleCancel_Documents", "DocumentNo", document_id);

                }
                
           
            return reschedulingDocument;
        }

        #endregion
        public LoadReschedulingResponse ReschedulingLoadDetails(GeneralRequest request)
        {
            LoadReschedulingResponse loadReshedulingResponse = new LoadReschedulingResponse();

            try
            {
                //RestructuringMode
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 150;
                commonMasterRequest.FIRM_ID = request.FIRM_ID;

                loadReshedulingResponse.restructuringModeList = new GeneralManager().GetCommonMasterData(commonMasterRequest).commonDataList;
                //SearchBy
                commonMasterRequest.COMMON_DATA_TYPE_ID = 7;
                commonMasterRequest.FIRM_ID = request.FIRM_ID;
                loadReshedulingResponse.searchByList = new GeneralManager().GetCommonMasterData(commonMasterRequest).commonDataList;

                if (loadReshedulingResponse.restructuringModeList != null)
                {
                    loadReshedulingResponse.status.code = APIStatus.success;
                    loadReshedulingResponse.status.message = "Success";
                    loadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    loadReshedulingResponse.status.message = "No Data Found";
                    loadReshedulingResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                loadReshedulingResponse.status.code = APIStatus.exception;
                loadReshedulingResponse.status.message = "Internal Server Error";
                loadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/ReschedulingLoadDetails", request.ToString(), ex.Message, null);


            }
            return loadReshedulingResponse;
        }
        public getRescheduledetailsForEntryResponse getRescheduledetailsForEntry(getRescheduledetailsForEntryRequest request)
        {
            getRescheduledetailsForEntryResponse loadReshedulingResponse = new getRescheduledetailsForEntryResponse();

            try
            {
                string query = "select * from table(Rescheduling_data_entry(" + request.firm_id + ", " + request.branch_id + ", " + request.product_id + ", '" + request.loan_id  +"'))";
                //string query = "select t.loan_id loan_id, t.customer_name CustName,a.INST_AMOUNT installment_amount,b.repayment_frequency_descr frequency,to_char(sysdate,'dd/MM/yyyy') due_date , 'PRIME LENDING RATE' anchor_type, c.interest_rate_type rate_type   from loan_master  t ,loan_parameters a,los_repayment_frequency b , los_int_rate_type c" +
                //  " where a.application_id=t.application_id and a.repayment_frequency=b.id and a.int_rate_type=c.id  and t.firm_id = " + request.firm_id + " and t.loan_id = " + request.loan_id + " and t.product_id=" + request.product_id;

                List<getRescheduledetailsForEntryProperties> Reschedulelist = objDbConnectionHandler.GetRecords<getRescheduledetailsForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (Reschedulelist != null)
                {
                    loadReshedulingResponse.RescheduleList = Reschedulelist;
                    loadReshedulingResponse.status.code = APIStatus.success;
                    loadReshedulingResponse.status.message = "Success";
                    loadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    loadReshedulingResponse.status.message = "No Data Found";
                    loadReshedulingResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                loadReshedulingResponse.status.code = APIStatus.exception;
                loadReshedulingResponse.status.message = "Internal Server Error";
                loadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getRescheduledetailsForEntry", request.ToString(), ex.Message, null);


            }
            return loadReshedulingResponse;
        }
        public getReschedulecancelForEntryResponse getReschedulecancelForEntry(getReschedulecancelForEntryRequest request)
        {
            getReschedulecancelForEntryResponse loadReshedulingResponse = new getReschedulecancelForEntryResponse();
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();

            try
            {
                string query = "select t.CUSTOMER_NAME, " +
                        " t.LOAN_AMOUNT,to_char(t.LOAN_DATE,'dd/MM/yyyy')  LOAN_DATE,t.TENURE,t.INTEREST_RATE, " +
                        " a.outstanding,t.LOAN_ID,reschedule_mode,a.proposed_tenure PROPOSED_TENURE," +
                        " a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI, " +
                        " a.REMARKS, to_char(a.MATURITY_DATE,'dd/MM/yyyy') maturity_date, " +
                        " a.EMI_DATE emi_date,  " +
                        " a.FREQUENCY  frequency , to_char(a.DUE_DATE,'dd/MM/yyyy')  due_date, a.RATE_TYPE  rate_type, a.ANCHOR_TYPE  anchor_type, a.INSTALLMENT_AMOUNT installment_amount, " +
                        " a.attachement " +
                        "  ,a.ANCHOR_RATE " +
                        " , a.attachement_ext " +
                        " , a.attachement_type " +
                        " , a.attachementname  attachementName" +
                        " , to_char(a.TRANSACTION_DATE,'dd/MM/yyyy')	 TRANSACTION_DATE" +
                        " , to_char(a.RESCHEDULING_EFFECTIVE_DATE,'dd/MM/yyyy')	RESCHEDULING_EFFECTIVE_DATE" +
                        " , a.ADDITIONAL_CHARGES	" +
                        " , a.TREATMENT_DETAILS	" +
                        " , a.REASON  	" +
                        " , to_char(a.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE  	" +
                        " , a.INSTALLMENT_PLAN " +
                        " , a.REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , a.REQUESTED_ON REQUESTED_ON " +
                        " , a.PROPOSED_VALUE proposed " +
                        " , a.RESCHEDULING_ID "+
                        " , a.DOCUMENT_ID " +
                        " from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id and t.loan_id = '" + request.loan_id + "' and a.approved_by is not null and status_id=1";
                List<getReschedulecancelForEntryProperties> loanDataList = objDbConnectionHandler.GetRecords<getReschedulecancelForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                

                if (loanDataList.Count() > 0)
                {
                    if(loanDataList[0].ATTACHEMENT==null)
                    {
                        reschedulingDocument = Get(loanDataList[0].document_id);
                        if (reschedulingDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                            loanDataList[0].attachement_Ext = reschedulingDocument.Extension;
                        }
                    }
                    
                    //loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                    //loanDataList[0].attachement_Ext = reschedulingDocument.Extension;

                    loadReshedulingResponse.RescheduleList = loanDataList;
                    loadReshedulingResponse.status.code = APIStatus.success;
                    loadReshedulingResponse.status.message = "Success";
                    loadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    loadReshedulingResponse.status.message = "Rescheduling details are not found";
                    loadReshedulingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                loadReshedulingResponse.status.code = APIStatus.exception;
                loadReshedulingResponse.status.message = "Internal Server Error";
                loadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getReschedulecancelForEntry", request.ToString(), ex.Message, null);


            }
            return loadReshedulingResponse;
        }
      
        public getReschedulecancelForEntryResponse getReschedulecancelForApproval(getReschedulecancelForEntryRequest request)
        {
            getReschedulecancelForEntryResponse loadReshedulingResponse = new getReschedulecancelForEntryResponse();
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();

            try
            {
                string query = "select t.CUSTOMER_NAME, " +
                        " t.LOAN_AMOUNT,to_char(t.LOAN_DATE,'dd/MM/yyyy')  LOAN_DATE,t.TENURE,t.INTEREST_RATE, " +
                        " a.outstanding,t.LOAN_ID,reschedule_mode,a.proposed_tenure PROPOSED_TENURE," +
                        " a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI, " +
                        " a.REMARKS, a.MATURITY_DATE maturity_date, " +
                        " a.EMI_DATE emi_date,  " +
                        " a.FREQUENCY  frequency , to_char(a.DUE_DATE,'dd/MM/yyyy')  due_date, a.RATE_TYPE  rate_type, a.ANCHOR_TYPE  anchor_type, a.INSTALLMENT_AMOUNT installment_amount, " +
                        " a.attachement " +
                        "  ,a.ANCHOR_RATE " +
                        " , a.attachement_ext " +
                        " , a.attachement_type " +
                        " , a.attachementname  attachementName" +
                        " , to_char(a.TRANSACTION_DATE,'dd/MM/yyyy')	 TRANSACTION_DATE" +
                        " , to_char(a.RESCHEDULING_EFFECTIVE_DATE,'dd/MM/yyyy')	RESCHEDULING_EFFECTIVE_DATE" +
                        " , a.ADDITIONAL_CHARGES	" +
                        " , a.TREATMENT_DETAILS	" +
                        " , a.REASON  	" +
                        " , to_char(a.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE  	" +
                        " , a.INSTALLMENT_PLAN " +
                        " , a.REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , a.REQUESTED_ON REQUESTED_ON " +
                        " , a.PROPOSED_VALUE proposed " +
                        " , a.RESCHEDULING_ID " +
                        " , a.DOCUMENT_ID " +
                        " from LOAN_MASTER t, RESTRUCTURING_CANCEL_REQUEST a where a.loan_id = t.loan_id and t.loan_id = '" + request.loan_id + "' and a.approved_by is null and status_id=2";
                List<getReschedulecancelForEntryProperties> loanDataList = objDbConnectionHandler.GetRecords<getReschedulecancelForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

               


                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        reschedulingDocument = GetCancelled(loanDataList[0].document_id);

                        if (reschedulingDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                            loanDataList[0].attachement_Ext = reschedulingDocument.Extension;
                        }
                    }
                    
                    loadReshedulingResponse.RescheduleList = loanDataList;
                    loadReshedulingResponse.status.code = APIStatus.success;
                    loadReshedulingResponse.status.message = "Success";
                    loadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    loadReshedulingResponse.status.message = "Rescheduling cancel request details are not found";
                    loadReshedulingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                loadReshedulingResponse.status.code = APIStatus.exception;
                loadReshedulingResponse.status.message = "Internal Server Error";
                loadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getReschedulecancelForApproval", request.ToString(), ex.Message, null);


            }
            return loadReshedulingResponse;
        }


        private int UpdateDocuments(int transactionType, ReschedulingDocumentProperties reschedulingDocumentProperties,string loanDetails)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    if(loanDetails=="1")
                    {
                        mongoDbConnectionHandler.Insert("Reschedule_Documents", reschedulingDocumentProperties);
                    }
                    else if(loanDetails=="4")
                    {
                        mongoDbConnectionHandler.Insert("RescheduleCancel_Documents", reschedulingDocumentProperties);
                    }
                }
                //else
                //{
                //    mongoDbConnectionHandler.Update("Reschedule_Documents", reschedulingDocumentProperties, "DocumentNo", reschedulingDocumentProperties.DocumentNo);
                //}
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;
        }


        public ReschedulingEmiLoadDtlResponse ReschedulingEmiLoadDetails(ReschedulingEmiLoadDtlRequest request)
        {
            ReschedulingEmiLoadDtlResponse emiloadReshedulingResponse = new ReschedulingEmiLoadDtlResponse();

            try
            {
                //RestructuringMode
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 150;
                commonMasterRequest.FIRM_ID = request.FIRM_ID;

                emiloadReshedulingResponse.emirestructuringModeList = new GeneralManager().GetCommonMasterData(commonMasterRequest).commonDataList;
                //SearchBy
                commonMasterRequest.COMMON_DATA_TYPE_ID = 7;
                commonMasterRequest.FIRM_ID = request.FIRM_ID;
                emiloadReshedulingResponse.emisearchByList = new GeneralManager().GetCommonMasterData(commonMasterRequest).commonDataList;

                if (emiloadReshedulingResponse.emirestructuringModeList != null)
                {
                    emiloadReshedulingResponse.status.code = APIStatus.success;
                    emiloadReshedulingResponse.status.message = "Success";
                    emiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    emiloadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    emiloadReshedulingResponse.status.message = "No Data Found";
                    emiloadReshedulingResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                emiloadReshedulingResponse.status.code = APIStatus.exception;
                emiloadReshedulingResponse.status.message = "Internal Server Error";
                emiloadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/ReschedulingEmiLoadDetails", request.ToString(), ex.Message, null);


            }
            return emiloadReshedulingResponse;
        }




        public ReschedulingROILoadDtlResponse ReschedulingROILoadDetails(ReschedulingROILoadDtlRequest request)
        {
            ReschedulingROILoadDtlResponse roiloadReshedulingResponse = new ReschedulingROILoadDtlResponse();

            try
            {
                //RestructuringMode
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 150;
                commonMasterRequest.FIRM_ID = request.FIRM_ID;

                roiloadReshedulingResponse.roirestructuringModeList = new GeneralManager().GetCommonMasterData(commonMasterRequest).commonDataList;
                //SearchBy
                commonMasterRequest.COMMON_DATA_TYPE_ID = 7;
                commonMasterRequest.FIRM_ID = request.FIRM_ID;
                roiloadReshedulingResponse.roisearchByList = new GeneralManager().GetCommonMasterData(commonMasterRequest).commonDataList;

                if (roiloadReshedulingResponse.roirestructuringModeList != null)
                {
                    roiloadReshedulingResponse.status.code = APIStatus.success;
                    roiloadReshedulingResponse.status.message = "Success";
                    roiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roiloadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    roiloadReshedulingResponse.status.message = "No Data Found";
                    roiloadReshedulingResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                roiloadReshedulingResponse.status.code = APIStatus.exception;
                roiloadReshedulingResponse.status.message = "Internal Server Error";
                roiloadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/ReschedulingROILoadDetails", request.ToString(), ex.Message, null);


            }
            return roiloadReshedulingResponse;
        }


        public getEmiReschedulecancelForEntryResponse getEmiReschedulecancelForEntry(getEmiReschedulecancelForEntryRequest request)
        {
            getEmiReschedulecancelForEntryResponse emiloadReshedulingResponse = new getEmiReschedulecancelForEntryResponse();
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();

            try
            {
                string query = "select t.CUSTOMER_NAME, " +
                        " t.LOAN_AMOUNT,to_char(t.LOAN_DATE,'dd/MM/yyyy')  LOAN_DATE,t.TENURE,t.INTEREST_RATE, " +
                        " a.outstanding,t.LOAN_ID,reschedule_mode,a.proposed_tenure PROPOSED_TENURE," +
                        " a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI, " +
                        " a.REMARKS, to_char(a.MATURITY_DATE,'dd/MM/yyyy') maturity_date, " +
                        " a.EMI_DATE emi_date,  " +
                        " a.FREQUENCY  frequency , to_char(a.DUE_DATE,'dd/MM/yyyy')  due_date, a.RATE_TYPE  rate_type, a.ANCHOR_TYPE  anchor_type, a.INSTALLMENT_AMOUNT installment_amount, " +
                        " a.attachement " +
                        "  ,a.ANCHOR_RATE " +
                        " , a.attachement_ext " +
                        " , a.attachement_type " +
                        " , a.attachementname  attachementName" +
                        " , to_char(a.TRANSACTION_DATE,'dd/MM/yyyy')	 TRANSACTION_DATE" +
                        " , to_char(a.RESCHEDULING_EFFECTIVE_DATE,'dd/MM/yyyy')	RESCHEDULING_EFFECTIVE_DATE" +
                        " , a.ADDITIONAL_CHARGES	" +
                        " , a.TREATMENT_DETAILS	" +
                        " , a.REASON  	" +
                        " , to_char(a.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE  	" +
                        " , a.INSTALLMENT_PLAN " +
                        " , a.REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , a.REQUESTED_ON REQUESTED_ON " +
                        " , a.PROPOSED_VALUE proposed " +
                        " , a.RESCHEDULING_ID " +
                        " , a.DOCUMENT_ID " +
                        " from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id and t.loan_id = '" + request.loan_id + "' and a.approved_by is not null and status_id=1";
                List<getEmiReschedulecancelForEntryProperties> loanDataList = objDbConnectionHandler.GetRecords<getEmiReschedulecancelForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        reschedulingDocument = Get(loanDataList[0].document_id);
                        if (reschedulingDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                            loanDataList[0].attachement_Ext = reschedulingDocument.Extension;
                        }
                    }

                    //loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                    //loanDataList[0].attachement_Ext = reschedulingDocument.Extension;

                    emiloadReshedulingResponse.emiRescheduleList = loanDataList;
                    emiloadReshedulingResponse.status.code = APIStatus.success;
                    emiloadReshedulingResponse.status.message = "Success";
                    emiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    emiloadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    emiloadReshedulingResponse.status.message = "Rescheduling details are not found";
                    emiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                emiloadReshedulingResponse.status.code = APIStatus.exception;
                emiloadReshedulingResponse.status.message = "Internal Server Error";
                emiloadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getEmiReschedulecancelForEntry", request.ToString(), ex.Message, null);


            }
            return emiloadReshedulingResponse;
        }

        public getROIReschedulecancelForEntryResponse getROIReschedulecancelForEntry(getROIReschedulecancelForEntryRequest request)
        {
            getROIReschedulecancelForEntryResponse roiloadReshedulingResponse = new getROIReschedulecancelForEntryResponse();
            ReschedulingDocumentProperties reschedulingDocument = new ReschedulingDocumentProperties();

            try
            {
                string query = "select t.CUSTOMER_NAME, " +
                        " t.LOAN_AMOUNT,to_char(t.LOAN_DATE,'dd/MM/yyyy')  LOAN_DATE,t.TENURE,t.INTEREST_RATE, " +
                        " a.outstanding,t.LOAN_ID,reschedule_mode,a.proposed_tenure PROPOSED_TENURE," +
                        " a.proposed_roi PROPOSED_ROI,a.proposed_emi PROPOSED_EMI, " +
                        " a.REMARKS, to_char(a.MATURITY_DATE,'dd/MM/yyyy') maturity_date, " +
                        " a.EMI_DATE emi_date,  " +
                        " a.FREQUENCY  frequency , to_char(a.DUE_DATE,'dd/MM/yyyy')  due_date, a.RATE_TYPE  rate_type, a.ANCHOR_TYPE  anchor_type, a.INSTALLMENT_AMOUNT installment_amount, " +
                        " a.attachement " +
                        "  ,a.ANCHOR_RATE " +
                        " , a.attachement_ext " +
                        " , a.attachement_type " +
                        " , a.attachementname  attachementName" +
                        " , to_char(a.TRANSACTION_DATE,'dd/MM/yyyy')	 TRANSACTION_DATE" +
                        " , to_char(a.RESCHEDULING_EFFECTIVE_DATE,'dd/MM/yyyy')	RESCHEDULING_EFFECTIVE_DATE" +
                        " , a.ADDITIONAL_CHARGES	" +
                        " , a.TREATMENT_DETAILS	" +
                        " , a.REASON  	" +
                        " , to_char(a.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE  	" +
                        " , a.INSTALLMENT_PLAN " +
                        " , a.REQUESTED_BY REQUESTED_BY " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " +
                        " , a.REQUESTED_ON REQUESTED_ON " +
                        " , a.PROPOSED_VALUE proposed " +
                        " , a.RESCHEDULING_ID " +
                        " , a.DOCUMENT_ID " +
                        " from LOAN_MASTER t, Restructuring_Request a where a.loan_id = t.loan_id and t.loan_id = '" + request.loan_id + "' and a.approved_by is not null and status_id=1";
                List<getROIReschedulecancelForEntryProperties> loanDataList = objDbConnectionHandler.GetRecords<getROIReschedulecancelForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (loanDataList.Count() > 0)
                {
                    if (loanDataList[0].ATTACHEMENT == null)
                    {
                        reschedulingDocument = Get(loanDataList[0].document_id);
                        if (reschedulingDocument == null)
                        {
                            loanDataList[0].ATTACHEMENT = null;
                            loanDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                            loanDataList[0].attachement_Ext = reschedulingDocument.Extension;
                        }
                    }

                    //loanDataList[0].ATTACHEMENT = reschedulingDocument.Data;
                    //loanDataList[0].attachement_Ext = reschedulingDocument.Extension;

                    roiloadReshedulingResponse.roiRescheduleList = loanDataList;
                    roiloadReshedulingResponse.status.code = APIStatus.success;
                    roiloadReshedulingResponse.status.message = "Success";
                    roiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roiloadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    roiloadReshedulingResponse.status.message = "Rescheduling details are not found";
                    roiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                roiloadReshedulingResponse.status.code = APIStatus.exception;
                roiloadReshedulingResponse.status.message = "Internal Server Error";
                roiloadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getROIReschedulecancelForEntry", request.ToString(), ex.Message, null);


            }
            return roiloadReshedulingResponse;
        }
        public getEmiRescheduledetailsForEntryResponse getEmiRescheduledetailsForEntry(getEmiRescheduledetailsForEntryRequest request)
        {
            getEmiRescheduledetailsForEntryResponse emiloadReshedulingResponse = new getEmiRescheduledetailsForEntryResponse();

            try
            {
                string query = "select * from table(Rescheduling_data_entry(" + request.firm_id + ", " + request.branch_id + ", " + request.product_id + ", '" + request.loan_id + "'))";
                //string query = "select t.loan_id loan_id, t.customer_name CustName,a.INST_AMOUNT installment_amount,b.repayment_frequency_descr frequency,to_char(sysdate,'dd/MM/yyyy') due_date , 'PRIME LENDING RATE' anchor_type, c.interest_rate_type rate_type   from loan_master  t ,loan_parameters a,los_repayment_frequency b , los_int_rate_type c" +
                //  " where a.application_id=t.application_id and a.repayment_frequency=b.id and a.int_rate_type=c.id  and t.firm_id = " + request.firm_id + " and t.loan_id = " + request.loan_id + " and t.product_id=" + request.product_id;

                List<getEmiRescheduledetailsForEntryProperties> Reschedulelist = objDbConnectionHandler.GetRecords<getEmiRescheduledetailsForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (Reschedulelist != null)
                {
                    emiloadReshedulingResponse.EmiRescheduleList = Reschedulelist;
                    emiloadReshedulingResponse.status.code = APIStatus.success;
                    emiloadReshedulingResponse.status.message = "Success";
                    emiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    emiloadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    emiloadReshedulingResponse.status.message = "No Data Found";
                    emiloadReshedulingResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                emiloadReshedulingResponse.status.code = APIStatus.exception;
                emiloadReshedulingResponse.status.message = "Internal Server Error";
                emiloadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getEmiRescheduledetailsForEntry", request.ToString(), ex.Message, null);


            }
            return emiloadReshedulingResponse;
        }


        public getROIRescheduledetailsForEntryResponse getROIRescheduledetailsForEntry(getROIRescheduledetailsForEntryRequest request)
        {
            getROIRescheduledetailsForEntryResponse roiloadReshedulingResponse = new getROIRescheduledetailsForEntryResponse();

            try
            {
                string query = "select * from table(Rescheduling_data_entry(" + request.firm_id + ", " + request.branch_id + ", " + request.product_id + ", '" + request.loan_id + "'))";
                //string query = "select t.loan_id loan_id, t.customer_name CustName,a.INST_AMOUNT installment_amount,b.repayment_frequency_descr frequency,to_char(sysdate,'dd/MM/yyyy') due_date , 'PRIME LENDING RATE' anchor_type, c.interest_rate_type rate_type   from loan_master  t ,loan_parameters a,los_repayment_frequency b , los_int_rate_type c" +
                //  " where a.application_id=t.application_id and a.repayment_frequency=b.id and a.int_rate_type=c.id  and t.firm_id = " + request.firm_id + " and t.loan_id = " + request.loan_id + " and t.product_id=" + request.product_id;

                List<getROIRescheduledetailsForEntryProperties> Reschedulelist = objDbConnectionHandler.GetRecords<getROIRescheduledetailsForEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (Reschedulelist != null)
                {
                    roiloadReshedulingResponse.RoiRescheduleList = Reschedulelist;
                    roiloadReshedulingResponse.status.code = APIStatus.success;
                    roiloadReshedulingResponse.status.message = "Success";
                    roiloadReshedulingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roiloadReshedulingResponse.status.code = APIStatus.no_Data_Found;
                    roiloadReshedulingResponse.status.message = "No Data Found";
                    roiloadReshedulingResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                roiloadReshedulingResponse.status.code = APIStatus.exception;
                roiloadReshedulingResponse.status.message = "Internal Server Error";
                roiloadReshedulingResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getROIRescheduledetailsForEntry", request.ToString(), ex.Message, null);


            }
            return roiloadReshedulingResponse;
        }



        public EmiReschedulingResponse EmiloanRescheduling(EmiReschedulingInputRequest _reschedinpRequest)
        {
            EmiReschedulingResponse emireschResponse = new EmiReschedulingResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string[] loanDetails = _reschedinpRequest.inputdata.Split('^');
                if (loanDetails[5] == "2" || loanDetails[5] == "3")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from RESTRUCTURING_REQUEST where loan_id='" + _reschedinpRequest.LoanID + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _reschedinpRequest.userid)
                    {
                        emireschResponse.status.message = "Maker and Author should not be same";
                        emireschResponse.status.flag = ProcessStatus.failed;
                        return emireschResponse;
                    }
                }
                if (loanDetails[5] == "5" || loanDetails[5] == "6")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from RESTRUCTURING_CANCEL_REQUEST where loan_id='" + _reschedinpRequest.LoanID + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _reschedinpRequest.userid)
                    {
                        emireschResponse.status.message = "Maker and Author should not be same";
                        emireschResponse.status.flag = ProcessStatus.failed;
                        return emireschResponse;
                    }
                }
                string strings = "";
                string input_data = _reschedinpRequest.inputdata + _reschedinpRequest.Reason;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _reschedinpRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", _reschedinpRequest.branch_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("ModuleID", _reschedinpRequest.module_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", input_data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", _reschedinpRequest.userid, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("RESTRUCTURING", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                int result = 0;
                List<string> CMD = new List<string>();

                if (_reschedinpRequest.flag == 1)
                {
                    if (loanDetails[5] == "1")
                    {
                        if (_reschedinpRequest.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(_reschedinpRequest.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update RESTRUCTURING_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + _reschedinpRequest.attachement_Ext + "',ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' where loan_id ='" + _reschedinpRequest.LoanID + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                    if (loanDetails[5] == "4")
                    {
                        if (_reschedinpRequest.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(_reschedinpRequest.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update RESTRUCTURING_CANCEL_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + _reschedinpRequest.attachement_Ext + "',ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' where loan_id ='" + _reschedinpRequest.LoanID + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                }
                else if (_reschedinpRequest.flag == 0 && _reschedinpRequest.attachement != null && (loanDetails[5] == "1" || loanDetails[5] == "4"))
                {
                    int documentNo = 0;
                    ReschedulingDocumentProperties reschedulingDocumentProperties = new ReschedulingDocumentProperties();
                    List<ReschedulingDocumentProperties> reschedule_List = new List<ReschedulingDocumentProperties>();
                    GeneralDataManager generalDataManager = new GeneralDataManager();

                    string application_Id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + _reschedinpRequest.LoanID + "'", DbConnectionHandler.SQLMode.Query, null);
                    int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);
                    int product_id = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + _reschedinpRequest.LoanID + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (loanDetails[5] == "1")
                    {
                        documentNo = int.Parse(product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 148, product_id));
                        CMD.Add("update RESTRUCTURING_REQUEST set  ATTACHEMENTNAME = '" + _reschedinpRequest.attachementName + "', ATTACHEMENT_TYPE = '" + _reschedinpRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "'  where loan_id = '" + _reschedinpRequest.LoanID + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 148, product_id);
                        CMD.Add(query);
                    }
                    else if (loanDetails[5] == "4")
                    {
                        documentNo = int.Parse(product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 149, product_id));
                        CMD.Add("update RESTRUCTURING_CANCEL_REQUEST set  ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "'  where loan_id = '" + _reschedinpRequest.LoanID + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 149, product_id);
                        CMD.Add(query);
                    }
                    objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    reschedulingDocumentProperties.ApplicationId = Convert.ToInt32(application_Id);
                    reschedulingDocumentProperties.DocumentNo = documentNo;
                    reschedulingDocumentProperties.Extension = _reschedinpRequest.attachement_Ext;

                    try
                    {
                        reschedulingDocumentProperties.Data = Convert.FromBase64String(_reschedinpRequest.attachement);
                    }
                    catch (Exception ex)
                    {
                        emireschResponse.status.code = APIStatus.invalidParameterValue;
                        emireschResponse.status.message = "Please provide a valid document format[should be base64] ";
                        emireschResponse.status.flag = ProcessStatus.success;
                        return emireschResponse;
                    }

                    reschedule_List.Add(reschedulingDocumentProperties);

                    for (int k1 = 0; k1 < reschedule_List.Count; k1++)
                    {
                        ReschedulingDocumentProperties rescheduleDocumentMongo = reschedule_List[k1];
                        if (Docflag == 0)
                        {
                            UpdateDocuments(1, rescheduleDocumentMongo, loanDetails[5]);
                        }


                    }


                }

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                        emireschResponse.outputMessage = "Success";
                        emireschResponse.status.code = APIStatus.success;
                        emireschResponse.status.message = custDetails[0];
                        emireschResponse.status.flag = ProcessStatus.success;
                    }
                    if (custDetails[1] == "0")
                    {
                        emireschResponse.outputMessage = "Success";
                        emireschResponse.status.code = APIStatus.alert;
                        emireschResponse.status.message = custDetails[0];
                        emireschResponse.status.flag = ProcessStatus.success;
                    }

                }
                else
                {
                    emireschResponse.outputMessage = "Failed";
                    emireschResponse.status.code = APIStatus.exception;
                    emireschResponse.status.message = strings;
                    emireschResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                emireschResponse.status.flag = ProcessStatus.failed;
                emireschResponse.status.code = APIStatus.exception;
                emireschResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling", _reschedinpRequest.ToString(), ex.Message, null);
            }
            return emireschResponse;
        }


        public ROIReschedulingResponse RoiloanRescheduling(ROIReschedulingInputRequest _reschedinpRequest)
        {
            ROIReschedulingResponse roireschResponse = new ROIReschedulingResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string[] loanDetails = _reschedinpRequest.inputdata.Split('^');
                if (loanDetails[5] == "2" || loanDetails[5] == "3")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from RESTRUCTURING_REQUEST where loan_id='" + _reschedinpRequest.LoanID + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _reschedinpRequest.userid)
                    {
                        roireschResponse.status.message = "Maker and Author should not be same";
                        roireschResponse.status.flag = ProcessStatus.failed;
                        return roireschResponse;
                    }
                }
                if (loanDetails[5] == "5" || loanDetails[5] == "6")
                {
                    string query = "select nvl(REQUESTED_BY,'0') from RESTRUCTURING_CANCEL_REQUEST where loan_id='" + _reschedinpRequest.LoanID + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _reschedinpRequest.userid)
                    {
                        roireschResponse.status.message = "Maker and Author should not be same";
                        roireschResponse.status.flag = ProcessStatus.failed;
                        return roireschResponse;
                    }
                }
                string strings = "";
                string input_data = _reschedinpRequest.inputdata + _reschedinpRequest.Reason;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _reschedinpRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", _reschedinpRequest.branch_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("ModuleID", _reschedinpRequest.module_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", input_data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", _reschedinpRequest.userid, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("RESTRUCTURING", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                int result = 0;
                List<string> CMD = new List<string>();

                if (_reschedinpRequest.flag == 1)
                {
                    if (loanDetails[5] == "1")
                    {
                        if (_reschedinpRequest.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(_reschedinpRequest.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update RESTRUCTURING_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + _reschedinpRequest.attachement_Ext + "',ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' where loan_id ='" + _reschedinpRequest.LoanID + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                    if (loanDetails[5] == "4")
                    {
                        if (_reschedinpRequest.attachement != null)
                        {
                            dynamicParameters.Add("image", Convert.FromBase64String(_reschedinpRequest.attachement), DbType.Binary, ParameterDirection.Input);
                            CMD.Add("update RESTRUCTURING_CANCEL_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + _reschedinpRequest.attachement_Ext + "',ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' where loan_id ='" + _reschedinpRequest.LoanID + "'");
                            dynamicParameterList[0] = dynamicParameters;
                            result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        }
                    }
                }
                else if (_reschedinpRequest.flag == 0 && _reschedinpRequest.attachement != null && (loanDetails[5] == "1" || loanDetails[5] == "4"))
                {
                    int documentNo = 0;
                    ReschedulingDocumentProperties reschedulingDocumentProperties = new ReschedulingDocumentProperties();
                    List<ReschedulingDocumentProperties> reschedule_List = new List<ReschedulingDocumentProperties>();
                    GeneralDataManager generalDataManager = new GeneralDataManager();

                    string application_Id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + _reschedinpRequest.LoanID + "'", DbConnectionHandler.SQLMode.Query, null);
                    int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);
                    int product_id = objDbConnectionHandler.ExecuteScalar<int>("select t.product_id from loan_master t where t.loan_id='" + _reschedinpRequest.LoanID + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (loanDetails[5] == "1")
                    {
                        documentNo = int.Parse(product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 148, product_id));
                        CMD.Add("update RESTRUCTURING_REQUEST set  ATTACHEMENTNAME = '" + _reschedinpRequest.attachementName + "', ATTACHEMENT_TYPE = '" + _reschedinpRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "'  where loan_id = '" + _reschedinpRequest.LoanID + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 148, product_id);
                        CMD.Add(query);
                    }
                    else if (loanDetails[5] == "4")
                    {
                        documentNo = int.Parse(product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 149, product_id));
                        CMD.Add("update RESTRUCTURING_CANCEL_REQUEST set  ATTACHEMENTNAME='" + _reschedinpRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + _reschedinpRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "'  where loan_id = '" + _reschedinpRequest.LoanID + "'");
                        string query = generalDataManager.UpdateKeyValue(1, 0, 3, 149, product_id);
                        CMD.Add(query);
                    }
                    objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    reschedulingDocumentProperties.ApplicationId = Convert.ToInt32(application_Id);
                    reschedulingDocumentProperties.DocumentNo = documentNo;
                    reschedulingDocumentProperties.Extension = _reschedinpRequest.attachement_Ext;

                    try
                    {
                        reschedulingDocumentProperties.Data = Convert.FromBase64String(_reschedinpRequest.attachement);
                    }
                    catch (Exception ex)
                    {
                        roireschResponse.status.code = APIStatus.invalidParameterValue;
                        roireschResponse.status.message = "Please provide a valid document format[should be base64] ";
                        roireschResponse.status.flag = ProcessStatus.success;
                        return roireschResponse;
                    }

                    reschedule_List.Add(reschedulingDocumentProperties);

                    for (int k1 = 0; k1 < reschedule_List.Count; k1++)
                    {
                        ReschedulingDocumentProperties rescheduleDocumentMongo = reschedule_List[k1];
                        if (Docflag == 0)
                        {
                            UpdateDocuments(1, rescheduleDocumentMongo, loanDetails[5]);
                        }


                    }


                }

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                        roireschResponse.outputMessage = "Success";
                        roireschResponse.status.code = APIStatus.success;
                        roireschResponse.status.message = custDetails[0];
                        roireschResponse.status.flag = ProcessStatus.success;
                    }
                    if (custDetails[1] == "0")
                    {
                        roireschResponse.outputMessage = "Success";
                        roireschResponse.status.code = APIStatus.alert;
                        roireschResponse.status.message = custDetails[0];
                        roireschResponse.status.flag = ProcessStatus.success;
                    }

                }
                else
                {
                    roireschResponse.outputMessage = "Failed";
                    roireschResponse.status.code = APIStatus.exception;
                    roireschResponse.status.message = strings;
                    roireschResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roireschResponse.status.flag = ProcessStatus.failed;
                roireschResponse.status.code = APIStatus.exception;
                roireschResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling", _reschedinpRequest.ToString(), ex.Message, null);
            }
            return roireschResponse;
        }

        public EmiReschedulingResponse getEmiRescheduledetails(EmiReschedulingRequest _rescheduleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            EmiReschedulingResponse emireScheduleResponse = new EmiReschedulingResponse();

            try
            {
                string query = "select * from table(Restructure_Data1(" + _rescheduleRequest.FIRM_ID + "," + _rescheduleRequest.branch_id + "," + _rescheduleRequest.module_id + ",'" + _rescheduleRequest.inputdata + "'))";
                List<ReschedulingProperties> emireScheduleList = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (emireScheduleList.Count() > 0)
                {
                    string[] str = emireScheduleList[0].OUTPUT_STRING.Split('~');
                    emireScheduleResponse.TENURE = Convert.ToDecimal(str[0]);
                    emireScheduleResponse.ROI = Convert.ToDecimal(str[1]);
                    emireScheduleResponse.EMI_AMOUNT = Convert.ToDecimal(str[2]);
                    emireScheduleResponse.status.code = APIStatus.success;
                    emireScheduleResponse.status.message = "Success";
                    emireScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    emireScheduleResponse.status.code = APIStatus.no_Data_Found;
                    emireScheduleResponse.status.message = "No Data Found";
                    emireScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                emireScheduleResponse.status.flag = ProcessStatus.failed;
                emireScheduleResponse.status.code = APIStatus.exception;
                emireScheduleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getEmiRescheduledetails", _rescheduleRequest.ToString(), ex.Message, null);
            }
            return emireScheduleResponse;
        }
        public ROIReschedulingResponse getROIRescheduledetails(ROIReschedulingRequest _rescheduleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ROIReschedulingResponse roireScheduleResponse = new ROIReschedulingResponse();

            try
            {
                string query = "select * from table(Restructure_Data1(" + _rescheduleRequest.FIRM_ID + "," + _rescheduleRequest.branch_id + "," + _rescheduleRequest.module_id + ",'" + _rescheduleRequest.inputdata + "'))";
                List<ReschedulingProperties> roireScheduleList = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (roireScheduleList.Count() > 0)
                {
                    string[] str = roireScheduleList[0].OUTPUT_STRING.Split('~');
                    roireScheduleResponse.TENURE = Convert.ToDecimal(str[0]);
                    roireScheduleResponse.ROI = Convert.ToDecimal(str[1]);
                    roireScheduleResponse.EMI_AMOUNT = Convert.ToDecimal(str[2]);
                    roireScheduleResponse.status.code = APIStatus.success;
                    roireScheduleResponse.status.message = "Success";
                    roireScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roireScheduleResponse.status.code = APIStatus.no_Data_Found;
                    roireScheduleResponse.status.message = "No Data Found";
                    roireScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roireScheduleResponse.status.flag = ProcessStatus.failed;
                roireScheduleResponse.status.code = APIStatus.exception;
                roireScheduleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRescheduling/getROIRescheduledetails", _rescheduleRequest.ToString(), ex.Message, null);
            }
            return roireScheduleResponse;
        }
    }
}
