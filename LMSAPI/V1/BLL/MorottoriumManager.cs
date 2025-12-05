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
    public class MorottoriumManager
    {
        public BranchMasterResponse GetBranchData(FirmRequest _firmRequest)
        {
            BranchMasterResponse branchMasterResponse = new BranchMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select distinct t.branch_id branch_id, b.branch_name branch_name from loan_master t, branch_master b,tbl_morotorium d where d.loan_id=t.loan_id and d.status=2 and t.loan_status <> 0 and b.branch_id = t.branch_id and t.firm_id = " + _firmRequest.FIRM_ID + " order by b.branch_name";

                List<BranchMasterProperties> branchList = objDbConnectionHandler.GetRecords<BranchMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    branchMasterResponse.branchList = branchList;
                    branchMasterResponse.status.code = APIStatus.success;
                    branchMasterResponse.status.message = "Success";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    branchMasterResponse.status.code = APIStatus.no_Data_Found;
                    branchMasterResponse.status.message = "No Data Found";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                branchMasterResponse.status.flag = ProcessStatus.failed;
                branchMasterResponse.status.code = APIStatus.exception;
                branchMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getBranchData", _firmRequest.ToString(), ex.Message, null);

            }
            return branchMasterResponse;
        }
        public MorottoriumResponse GetMorottoriumData(int branchID,int firmID)
        {
            MorottoriumResponse morottoriumResponse = new MorottoriumResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            if (firmID == 0)
            {
                morottoriumResponse.status.flag = ProcessStatus.failed;
                morottoriumResponse.status.code = APIStatus.invalidParameterValue;
                morottoriumResponse.status.message = "invalid firm id";
                return morottoriumResponse;
            }         
            try
            {
                string query = string.Empty;
                query = "select t.loan_id loan_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,d.MOROTORIUM_FROM,d.MOROTORIUM_TO,d.REASON from loan_master t,customer a, branch_master b,loan_classification_master c,tbl_morotorium d where d.loan_id=t.loan_id and d.status=2 and a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = t.LOAN_CLASSIFICATION_ID and  t.firm_id = " + firmID + " and t.branch_id = " + branchID + "  order by t.customer_name";

                List<MorottoriumProperties> morotoriumDataList = objDbConnectionHandler.GetRecords<MorottoriumProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (morotoriumDataList.Count() > 0)
                {
                    morottoriumResponse.morotoriumDataList = morotoriumDataList;
                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Success";
                    morottoriumResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    morottoriumResponse.status.code = APIStatus.no_Data_Found;
                    morottoriumResponse.status.message = "No Data Found";
                    morottoriumResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                morottoriumResponse.status.flag = ProcessStatus.failed;
                morottoriumResponse.status.code = APIStatus.exception;
                morottoriumResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getMorottoriumData", "".ToString(), ex.Message, null);
            }
            return morottoriumResponse;

        }
        public LoanOutstandingResponse MoratoriumRequest(MorotoriumRequest request)
        {
            LoanOutstandingResponse loanOutstandingResponse = new LoanOutstandingResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select  fn_LoanDetailsNew('" + request.Loan_ID + "'," + request.Product_ID + "," + request.FIRM_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('^');
                    List<LoanOutstandingProperties> loanOutstandingList = new List<LoanOutstandingProperties>();
                    LoanOutstandingProperties loanOutstandingProperties = new LoanOutstandingProperties();
                    loanOutstandingProperties.CUST_NAME = loanDetails[0];
                    loanOutstandingProperties.LOAN_AMT = Convert.ToDecimal(loanDetails[1]);
                    loanOutstandingProperties.LOAN_DATE = Convert.ToDateTime(loanDetails[2]);
                    loanOutstandingProperties.LOAN_BALANCE = Convert.ToDecimal(loanDetails[3]);
                    loanOutstandingProperties.DEBTORS_BALANCE = Convert.ToDecimal(loanDetails[4]);
                    loanOutstandingProperties.DUE_NO = Convert.ToInt32(loanDetails[5]);
                    loanOutstandingProperties.ADVANCE_AMT = Convert.ToDecimal(loanDetails[6]);
                    loanOutstandingProperties.AMOUNTPENDING_CLEARANCE = Convert.ToDecimal(loanDetails[7]);
                    loanOutstandingProperties.CHARGES_PENDING = Convert.ToDecimal(loanDetails[8]);
                    loanOutstandingProperties.CHARGE_RECEIVED = Convert.ToDecimal(loanDetails[9]);
                    loanOutstandingProperties.LATEFEE_PENDING = Convert.ToDecimal(loanDetails[10]);
                    loanOutstandingProperties.LATEFEE_RECEIVED = Convert.ToDecimal(loanDetails[11]);
                    loanOutstandingProperties.NOOF_BOUNCES = Convert.ToInt32(loanDetails[12]);
                    loanOutstandingProperties.BOUNCECHARGE_PENDING = Convert.ToDecimal(loanDetails[13]);
                    loanOutstandingProperties.BOUNCECHARGE_RECEIVED = Convert.ToDecimal(loanDetails[14]);
                    loanOutstandingProperties.LOAN_CLASSIFICATION = loanDetails[15];
                    loanOutstandingProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[16]);
                    //loanOutstandingProperties.PRE_CLOSURE_CHARGES = Convert.ToDecimal(loanDetails[17]);
                    //loanOutstandingProperties.SETTLEMENT_STATUS = Convert.ToInt32(loanDetails[18]);
                    loanOutstandingList.Add(loanOutstandingProperties);
                    loanOutstandingResponse.loanOutstandingList = loanOutstandingList;
                    loanOutstandingResponse.status.code = APIStatus.success;
                    loanOutstandingResponse.status.message = "Success";
                    loanOutstandingResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanOutstandingResponse.status.code = APIStatus.no_Data_Found;
                    loanOutstandingResponse.status.message = "No Data Found";
                    loanOutstandingResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanOutstandingResponse.status.flag = ProcessStatus.failed;
                loanOutstandingResponse.status.code = APIStatus.exception;
                loanOutstandingResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/GetMoratoriumRequest", request.ToString(), ex.Message, null);
            }
            return loanOutstandingResponse;
        }
        public MorottoriumPostResponse AdMorottorium(MorottoriumPostRequest morottoriumPostRequest)
        {
            MorottoriumPostResponse morottoriumPostResponse = new MorottoriumPostResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                
                string strings="";
                DynamicParameters param1 = new DynamicParameters();

                if (morottoriumPostRequest.DEC_REASON == "")
                {
                    string morotorium_to = Convert.ToDateTime(morottoriumPostRequest.MORATORIUM_TO).ToString("dd/MM/yyyy");
                    string morotorium_from = Convert.ToDateTime(morottoriumPostRequest.MORATORIUM_FROM).ToString("dd/MM/yyyy");


                    param1.Add("FirmId", morottoriumPostRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 2);
                    param1.Add("LoanId", morottoriumPostRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 25);
                    param1.Add("BranchId", morottoriumPostRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                    param1.Add("ModuleId", morottoriumPostRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 2);
                    param1.Add("InputData", morotorium_from + "^" + morotorium_to + "^" + morottoriumPostRequest.REASON_FOR_MORATORIUM + "^" + morottoriumPostRequest.MORATORIUM_DAYS, DbType.String, ParameterDirection.Input, 1000);
                    param1.Add("Status", morottoriumPostRequest.STATUS, DbType.Int32, ParameterDirection.Input, 1);
                    param1.Add("UserId", morottoriumPostRequest.USER_ID, DbType.String, ParameterDirection.Input, 4);
                    param1.Add("REMARKS", morottoriumPostRequest.REMARKS, DbType.String, ParameterDirection.Input, 40);
                   
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("sp_morotorium", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    morottoriumPostResponse.message = param1.Get<string>("OutputMessage").ToString();
                    morottoriumPostResponse.errorStatus = "0";
                }
                else
                {
                    List<string> cmd = new List<string>();
                    cmd.Add("update TBL_MOROTORIUM set DEC_REASON = '" + morottoriumPostRequest.DEC_REASON + "' where LOAN_ID='" + morottoriumPostRequest.LOAN_ID + "' ");
                    objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    morottoriumPostResponse.errorStatus = "0";
                    morottoriumPostResponse.message = "Success";
                }

                if (strings != "-1")
                {
                    morottoriumPostResponse.message = strings;
                    morottoriumPostResponse.status.code = APIStatus.success;
                    morottoriumPostResponse.status.message = "Success";
                    morottoriumPostResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    morottoriumPostResponse.message = strings;
                    morottoriumPostResponse.status.code = APIStatus.exception;
                    morottoriumPostResponse.status.message = "Failed";
                    morottoriumPostResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                morottoriumPostResponse.status.flag = ProcessStatus.failed;
                morottoriumPostResponse.status.code = APIStatus.exception;
                morottoriumPostResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/AdMorottorium", morottoriumPostRequest.ToString(), ex.Message, null);
            }
            return morottoriumPostResponse;

        }
        public MorottoriumGetResponse GetMorottoriumDetails(MorottoriumGetRequest morottoriumDataRequest)
        {
            MorottoriumGetResponse morottoriumResponse = new MorottoriumGetResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            if (morottoriumDataRequest.firmID == 0)
            {

                morottoriumResponse.message = "invalid firm id";
                return morottoriumResponse;
            }
            try
            {
                string query = string.Empty;
                // to_char(t.loan_date,'dd/MM/yyyy')


                query = "select t.loan_id loan_id, t.customer_name customer_name, a.primary_phone primary_phone, to_char(t.loan_amount) loan_amount, " +
                    " to_char(t.loan_date,'yyyy-MM-dd')  loan_date, c.description classification, b.branch_name branch_name," +
                    "  to_char(d.MOROTORIUM_FROM,'yyyy-MM-dd') MOROTORIUM_FROM, to_char(d.MOROTORIUM_TO,'yyyy-MM-dd')  MOROTORIUM_TO,to_char(MOROTORIUM_DAYS) MOROTORIUM_DAYS,d.REASON from loan_master t,customer a, branch_master b,loan_classification_master c," +
                    "tbl_morotorium d where d.loan_id=t.loan_id and d.status=" + morottoriumDataRequest.STATUS + " and a.cust_id = t.customer_id and t.loan_status <> 0 and" +
                    " b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,'0') and  t.firm_id = " + morottoriumDataRequest.firmID + " and t.APPLICATION_ID = " + morottoriumDataRequest.APPLICATION_ID + "  order by t.customer_name";

                List<MorotoriumDetailsProperties> morotoriumDataList = objDbConnectionHandler.GetRecords<MorotoriumDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (morotoriumDataList.Count() > 0)
                {
                    morottoriumResponse.morotoriumDataList = morotoriumDataList;

                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Success";
                    morottoriumResponse.status.flag = ProcessStatus.success;

                }
                else
                {

                    morottoriumResponse.message = "No Data Found";

                }
            }
            catch (Exception ex)
            {

                morottoriumResponse.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getMorottoriumDetails", morottoriumDataRequest.ToString(), ex.Message, null);
            }
            return morottoriumResponse;
        }
        public MorottoriumPostResponse SaveMorottorium(MorottoriumSaveRequest morottoriumSaveRequest)
        {
            MorottoriumPostResponse morottoriumPostResponse = new MorottoriumPostResponse();
            List<string> CMD = new List<string>();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                
                string strings = "";
                DynamicParameters param1 = new DynamicParameters();
                if (morottoriumSaveRequest.FLAG == "0")
                {
                    string query = "select count(*) from  LOAN_MOROTTORIUMDTL t where  t.loan_id='" + morottoriumSaveRequest.LOAN_ID + "' and STATUS =2 ";
                    int app = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (app > 0)
                    {
                        morottoriumPostResponse.message = "Success";
                        morottoriumPostResponse.status.code = APIStatus.success;
                        morottoriumPostResponse.status.message = "Already entered  Morottorium Request,can you approve the same";
                        morottoriumPostResponse.status.flag = ProcessStatus.success;
                        return morottoriumPostResponse;
                    }
                }
                if (morottoriumSaveRequest.LOAN_ID != "")
                {
                    string input_data = morottoriumSaveRequest.CUSTOMER_NAME + "^" + morottoriumSaveRequest.TRANSACTION_DATE + "^" + morottoriumSaveRequest.RESHEDULING_EFFECTIVE_DATE + "^" + morottoriumSaveRequest.INSTALLMENT_PLAN + "^" + morottoriumSaveRequest.FREQUENCY + "^" + morottoriumSaveRequest.TREATMENT_TYPE + "^" + morottoriumSaveRequest.NO_OF_INSTALLMENT + "^" + morottoriumSaveRequest.CHARGES + "^" + morottoriumSaveRequest.TREATMENT_DETAILS + "^" + morottoriumSaveRequest.INSTALLMENT_AMOUNT + "^" + morottoriumSaveRequest.REASON + "^" +morottoriumSaveRequest.morottorium_id;
                    param1.Add("FirmId", morottoriumSaveRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 2);
                    param1.Add("LoanId", morottoriumSaveRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 25);
                    param1.Add("BranchId", morottoriumSaveRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                    param1.Add("ProductId", morottoriumSaveRequest.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 2);
                    param1.Add("InputData", input_data, DbType.String, ParameterDirection.Input, 2000);
                    param1.Add("Status", morottoriumSaveRequest.FLAG, DbType.Int32, ParameterDirection.Input, 1);
                    param1.Add("UserId", morottoriumSaveRequest.USER_ID, DbType.String, ParameterDirection.Input, 20);
                    param1.Add("morottoriumId",null, DbType.Int32, ParameterDirection.Input, 40);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("sp_savemorotorium", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    morottoriumPostResponse.message = param1.Get<string>("OutputMessage").ToString();
                    morottoriumPostResponse.errorStatus = "0";
                    string[] custDetails = strings.Split('^');
                   

                      if(morottoriumSaveRequest.STATUS==1)
                      { 
                        
                        

                            DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                            DynamicParameters dynamicParameters = new DynamicParameters();
                            int result = 0;
                            if (morottoriumSaveRequest.FLAG == "0")
                            {
                                if (morottoriumSaveRequest.attachement != null)
                                {
                                    dynamicParameters.Add("image", Convert.FromBase64String(morottoriumSaveRequest.attachement), DbType.Binary, ParameterDirection.Input);
                                    CMD.Add("update LOAN_MOROTTORIUMDTL set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + morottoriumSaveRequest.attachement_Ext + "',ATTACHEMENTNAME='" + morottoriumSaveRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + morottoriumSaveRequest.attachement_type + "' where loan_id ='" + morottoriumSaveRequest.LOAN_ID + "'");
                                    dynamicParameterList[0] = dynamicParameters;
                                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                                }
                            }
                            if (morottoriumSaveRequest.FLAG == "3")
                            {
                                if (morottoriumSaveRequest.attachement != null)
                                {
                                    dynamicParameters.Add("image", Convert.FromBase64String(morottoriumSaveRequest.attachement), DbType.Binary, ParameterDirection.Input);
                                    CMD.Add("update LOAN_MOROTTORIUM_CANCELDTL set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + morottoriumSaveRequest.attachement_Ext + "',ATTACHEMENTNAME='" + morottoriumSaveRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + morottoriumSaveRequest.attachement_type + "' where loan_id ='" + morottoriumSaveRequest.LOAN_ID + "'");
                                    dynamicParameterList[0] = dynamicParameters;
                                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                                }
                            }
                        

                        

                      }
                       else if(morottoriumSaveRequest.STATUS==0 && morottoriumSaveRequest.attachement!=null && (morottoriumSaveRequest.FLAG=="0" || morottoriumSaveRequest.FLAG=="3"))
                       {
                            int documentNo = 0;

                            MorottoriumDocumentProperties document_dtl = new MorottoriumDocumentProperties();
                            List<MorottoriumDocumentProperties> documentList = new List<MorottoriumDocumentProperties>();
                            GeneralDataManager generalDataManager = new GeneralDataManager();
                            string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + morottoriumSaveRequest.LOAN_ID+"'", DbConnectionHandler.SQLMode.Query, null);
                            //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                            int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);

                            if(morottoriumSaveRequest.FLAG=="0")
                            {
                                documentNo = int.Parse(morottoriumSaveRequest.PRODUCT_ID.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 139, morottoriumSaveRequest.PRODUCT_ID));
                                CMD.Add("update LOAN_MOROTTORIUMDTL set ATTACHEMENTNAME='" + morottoriumSaveRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + morottoriumSaveRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "' where loan_id ='" + morottoriumSaveRequest.LOAN_ID + "'");
                                string query=generalDataManager.UpdateKeyValue(1, 0, 3, 139, morottoriumSaveRequest.PRODUCT_ID);
                                CMD.Add(query);
                            }
                            else if(morottoriumSaveRequest.FLAG=="3")
                            {
                                documentNo = int.Parse(morottoriumSaveRequest.PRODUCT_ID.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 146, morottoriumSaveRequest.PRODUCT_ID));
                                CMD.Add("update LOAN_MOROTTORIUM_CANCELDTL set ATTACHEMENTNAME='" + morottoriumSaveRequest.attachementName + "' ,  ATTACHEMENT_TYPE ='" + morottoriumSaveRequest.attachement_type + "' , DOCUMENT_ID ='" + documentNo + "' where loan_id ='" + morottoriumSaveRequest.LOAN_ID + "'");
                                string query=generalDataManager.UpdateKeyValue(1, 0, 3, 146, morottoriumSaveRequest.PRODUCT_ID);
                                CMD.Add(query);
                            }

                            objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                            document_dtl.ApplicationId = Convert.ToInt32(application_id);
                            document_dtl.DocumentNo = documentNo;
                            document_dtl.Extension = morottoriumSaveRequest.attachement_Ext;
                            try
                            {
                                document_dtl.Data = Convert.FromBase64String(morottoriumSaveRequest.attachement);
                            }
                            catch (Exception ex)
                            {
                                morottoriumPostResponse.status.code = APIStatus.invalidParameterValue;
                                morottoriumPostResponse.status.message = "Please provide a valid document format[should be base64] ";
                                morottoriumPostResponse.status.flag = ProcessStatus.success;
                                return morottoriumPostResponse;
                            }
                            documentList.Add(document_dtl);

                            for (int k1 = 0; k1 < documentList.Count; k1++)
                            {
                                MorottoriumDocumentProperties morottoriumDocumentMongo = documentList[k1];
                                if (Docflag == 0)
                                {
                                    UpdateDocuments(1, morottoriumDocumentMongo,morottoriumSaveRequest.FLAG);
                                }


                            }
                           
                       }
                    if (strings != "-1")
                    {
                        if (custDetails[1] == "1")
                        {
                            morottoriumPostResponse.message = "Success";
                            morottoriumPostResponse.status.code = APIStatus.success;
                            morottoriumPostResponse.status.message = custDetails[0];
                            morottoriumPostResponse.status.flag = ProcessStatus.success;
                        }
                        if (custDetails[1] == "0")
                        {
                            morottoriumPostResponse.message = "Success";
                            morottoriumPostResponse.status.code = APIStatus.alert;
                            morottoriumPostResponse.status.message = custDetails[0];
                            morottoriumPostResponse.status.flag = ProcessStatus.success;
                        }
                        
                    }
                    else
                    {
                        morottoriumPostResponse.message = "Failed";
                        morottoriumPostResponse.status.code = APIStatus.exception;
                        morottoriumPostResponse.status.message = custDetails[0];
                        morottoriumPostResponse.status.flag = ProcessStatus.success;
                    }

                }
                else
                {
                    morottoriumPostResponse.message = "Success";
                    morottoriumPostResponse.status.code = APIStatus.success;
                    morottoriumPostResponse.status.message = "Please select the Loan";
                    morottoriumPostResponse.status.flag = ProcessStatus.success;
                }


            }
            catch (Exception ex)
            {
                morottoriumPostResponse.status.flag = ProcessStatus.failed;
                morottoriumPostResponse.status.code = APIStatus.exception;
                morottoriumPostResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/SaveMorottorium", morottoriumSaveRequest.ToString(), ex.Message, null);
            }
            return morottoriumPostResponse;

        }
        public getMorottoriumDataforEntryResponse getMorottoriumDataforEntry(getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            getMorottoriumDataforEntryResponse morottoriumResponse = new getMorottoriumDataforEntryResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            if (morottoriumDataRequest.firm_id == 0)
            {
                morottoriumResponse.status.code = APIStatus.failed;
                morottoriumResponse.status.message = "invalid firm id";
                morottoriumResponse.status.flag = ProcessStatus.failed;
                return morottoriumResponse;
            }
            try
            {
                string query = string.Empty;
                // to_char(t.loan_date,'dd/MM/yyyy')

                int prod_id = objDbConnectionHandler.GetRecord<int>("select t.product_id from loan_master t where  t.loan_id= '" + morottoriumDataRequest.loan_id + "' ",DbConnectionHandler.SQLMode.Query,null);

                query = "select t.loan_id loan_id, t.customer_name CustName,a.INST_AMOUNT installment_amount,b.repayment_frequency_descr frequency   from loan_master  t ,loan_parameters a,los_repayment_frequency b" +
                    " where a.application_id=t.application_id and a.repayment_frequency=b.id  and t.firm_id = '" + morottoriumDataRequest.firm_id + "' and t.loan_id = '" + morottoriumDataRequest.loan_id + "' and t.product_id= '"+ prod_id +"'";

                List<getMorottoriumDataforEntryPrperties> morotoriumDataList = objDbConnectionHandler.GetRecords<getMorottoriumDataforEntryPrperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (morotoriumDataList.Count() > 0)
                {
                    morottoriumResponse.morotoriumDataList = morotoriumDataList;

                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Success";
                    morottoriumResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "No Data Found";
                    morottoriumResponse.status.flag = ProcessStatus.success;
                    morottoriumResponse.message = "Failed";

                }
            }
            catch (Exception ex)
            {

                morottoriumResponse.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getMorottoriumDataforEntry", morottoriumDataRequest.ToString(), ex.Message, null);
            }
            return morottoriumResponse;
        }
        public getMorottoriumDataforApprovalResponse getMorottoriumDataforApproval(getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            getMorottoriumDataforApprovalResponse morottoriumResponse = new getMorottoriumDataforApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            if (morottoriumDataRequest.firm_id == 0)
            {
                morottoriumResponse.status.code = APIStatus.failed;
                morottoriumResponse.status.flag = ProcessStatus.failed;
                morottoriumResponse.status.message = "invalid firm id";
                return morottoriumResponse;
            }
            try
            {
                string query = "select loan_id     "+
                               " ,product_id " +
                               " ,firm_id" +
                               " ,branch_id" +
                               " ,to_char(loan_date,'dd/MM/yyyy') loan_date" +
                               " ,to_char(transaction_date,'dd/MM/yyyy') transaction_date" +
                               " ,to_char(rescheduling_effective_date,'dd/MM/yyyy') rescheduling_effective_date" +
                               " ,customer_id" +
                               " ,customer_name" +
                               " ,installment_plan" +
                               " ,frequency" +
                               " ,treatment_type" +
                               " ,no_of_installments" +
                               " ,additional_charges" +
                               " ,treatment_details" +
                               " ,installment_amount" +
                               " ,reason_code" +
                               " ,morottorium_id" +
                               " , attachement " +
                               " , attachement_ext " +
                               " , attachement_type " +
                               " , attachementname " +
                               " , ENTER_BY REQUESTED_BY " +
                               " , fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME " +
                               " , ENTER_DATE REQUESTED_ON " +
                               " , document_id " +
                              " from LOAN_MOROTTORIUMDTL where loan_id ='" + morottoriumDataRequest.loan_id + "' and product_id=" + morottoriumDataRequest.product_id + " and firm_id =" + morottoriumDataRequest.firm_id + " and APPROVED_BY is null and STATUS=2 " ;
                List<getMorottoriumDataforApprovalPrperties> morotoriumDataList = objDbConnectionHandler.GetRecords<getMorottoriumDataforApprovalPrperties>(query, DbConnectionHandler.SQLMode.Query, null);

                MorottoriumDocumentProperties morottoriumDocument = new MorottoriumDocumentProperties();
               

                if (morotoriumDataList.Count() > 0)
                {
                    if (morotoriumDataList[0].ATTACHEMENT == null)
                    {
                        morottoriumDocument = Get(morotoriumDataList[0].document_id);
                        if (morottoriumDocument == null)
                        {
                            morotoriumDataList[0].ATTACHEMENT = null;
                            morotoriumDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            morotoriumDataList[0].ATTACHEMENT = morottoriumDocument.Data;
                            morotoriumDataList[0].attachement_Ext = morottoriumDocument.Extension;
                        }
                    }
                   
                    morottoriumResponse.morotoriumDataList = morotoriumDataList;
                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Success";
                    morottoriumResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    morottoriumResponse.status.code = APIStatus.failed;
                    morottoriumResponse.status.flag = ProcessStatus.failed;
                    morottoriumResponse.status.message = "Loan Id is not requested for Morottorium";
                    return morottoriumResponse;
                }
            }
            catch (Exception ex)
            {

                morottoriumResponse.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getMorottoriumDataforApproval", morottoriumDataRequest.ToString(), ex.Message, null);
            }
            return morottoriumResponse;
        }

        #region Get Document MONGO DB

        private MorottoriumDocumentProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            MorottoriumDocumentProperties morottoriumDocument = new MorottoriumDocumentProperties();
            
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    morottoriumDocument = mongoDbConnectionHandler.Select<MorottoriumDocumentProperties>("Morottorium_Documents", "DocumentNo", DocumentNo);
                }
            
            return morottoriumDocument;
        }

        private MorottoriumDocumentProperties GetCancelled(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            MorottoriumDocumentProperties morottoriumDocument = new MorottoriumDocumentProperties();
            
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    morottoriumDocument = mongoDbConnectionHandler.Select<MorottoriumDocumentProperties>("Morottorium_Cancel_Documents", "DocumentNo", DocumentNo);
                }
           
            return morottoriumDocument;
        }

        #endregion

        public MorottoriumPostResponse PostMorottoriumApproval(PostMorottoriumApprovalRequest morottoriumSaveRequest)
        {
            MorottoriumPostResponse morottoriumPostResponse = new MorottoriumPostResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                
                string strings = "";
                DynamicParameters param1 = new DynamicParameters();
                //flag=0 Request
                //Flag =1 Approval
                //Flag =2 Reject
                if(morottoriumSaveRequest.flag ==1 || morottoriumSaveRequest.flag == 2)
                {
                    string query = "select nvl(ENTER_BY,'0') from LOAN_MOROTTORIUMDTL where MOROTTORIUM_ID='" + morottoriumSaveRequest.morottorium_id+"'" ;
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == morottoriumSaveRequest.UserId)
                    {
                        morottoriumPostResponse.status.message = "Maker and Author should not be same";
                        morottoriumPostResponse.message = "Failed";
                        morottoriumPostResponse.status.flag = ProcessStatus.failed;
                        morottoriumPostResponse.status.code = APIStatus.failed;
                        return morottoriumPostResponse;
                    }
                }
                if (morottoriumSaveRequest.flag == 4 || morottoriumSaveRequest.flag == 5)
                {
                    string query = "select nvl(ENTER_BY,'0') from LOAN_MOROTTORIUM_CANCELDTL where loan_id='" + morottoriumSaveRequest.loan_id+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == morottoriumSaveRequest.UserId)
                    {
                        morottoriumPostResponse.status.message = "Maker and Author should not be same";
                        morottoriumPostResponse.message = "Failed";
                        morottoriumPostResponse.status.flag = ProcessStatus.failed;
                        morottoriumPostResponse.status.code = APIStatus.failed;
                        return morottoriumPostResponse;
                    }
                }
                if (morottoriumSaveRequest.loan_id != "")
                {
                    param1.Add("FirmId", morottoriumSaveRequest.firm_id, DbType.Int32, ParameterDirection.Input, 2);
                    param1.Add("LoanId", morottoriumSaveRequest.loan_id, DbType.String, ParameterDirection.Input, 25);
                    param1.Add("BranchId", morottoriumSaveRequest.branch_id, DbType.Int32, ParameterDirection.Input, 4);
                    param1.Add("ProductId", morottoriumSaveRequest.product_id, DbType.Int32, ParameterDirection.Input, 2);
                    param1.Add("InputData", null, DbType.String, ParameterDirection.Input, 2000);
                    param1.Add("Status", morottoriumSaveRequest.flag, DbType.Int32, ParameterDirection.Input, 1);
                    param1.Add("UserId", morottoriumSaveRequest.UserId, DbType.String, ParameterDirection.Input, 4);
                    param1.Add("morottoriumId", morottoriumSaveRequest.morottorium_id, DbType.Int32, ParameterDirection.Input, 40);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("sp_savemorotorium", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();
                    string[] custDetails = strings.Split('^');

                    morottoriumPostResponse.message = param1.Get<string>("OutputMessage").ToString();
                    morottoriumPostResponse.errorStatus = "0";
                    if (custDetails[1] == "1")
                    {
                        morottoriumPostResponse.message = "Success";
                        morottoriumPostResponse.status.code = APIStatus.success;
                        morottoriumPostResponse.status.message = custDetails[0];
                        morottoriumPostResponse.status.flag = ProcessStatus.success;
                    }
                    else if(custDetails[1] == "0")
                    {
                        morottoriumPostResponse.message = "Success";
                        morottoriumPostResponse.status.code = APIStatus.alert;
                        morottoriumPostResponse.status.message = custDetails[0];
                        morottoriumPostResponse.status.flag = ProcessStatus.failed;
                    }
                    else
                    {
                        morottoriumPostResponse.message = "Failed" ;
                        morottoriumPostResponse.status.code = APIStatus.exception;
                        morottoriumPostResponse.status.message = strings;
                        morottoriumPostResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    morottoriumPostResponse.message = "Success";
                    morottoriumPostResponse.status.code = APIStatus.success;
                    morottoriumPostResponse.status.message = "Please select the Loan";
                    morottoriumPostResponse.status.flag = ProcessStatus.success;
                }


            }
            catch (Exception ex)
            {
                morottoriumPostResponse.status.flag = ProcessStatus.failed;
                morottoriumPostResponse.status.code = APIStatus.exception;
                morottoriumPostResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/PostMorottoriumApproval", morottoriumSaveRequest.ToString(), ex.Message, null);
            }
            return morottoriumPostResponse;

        }

        public getMorottoriumDataforApprovalResponse getMorottoriumCancelDataforRequest(getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            getMorottoriumDataforApprovalResponse morottoriumResponse = new getMorottoriumDataforApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            if (morottoriumDataRequest.firm_id == 0)
            {
                morottoriumResponse.status.code = APIStatus.failed;
                morottoriumResponse.status.flag = ProcessStatus.failed;
                morottoriumResponse.status.message = "invalid firm id";
                return morottoriumResponse;
            }

            try
            {
                string query1 = "select nvl(STATUS, '0') from loan_morottorium_canceldtl  where LOAN_ID = '" + morottoriumDataRequest.loan_id + "' ";
                int status_id = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);


                if (status_id == 1)
                {
                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Morotorium cancel is already approved, Cannot request again";
                    morottoriumResponse.status.flag = ProcessStatus.failed;
                    return morottoriumResponse;
                }

                string query = "select loan_id     " +
                               " ,product_id " +
                               " ,firm_id" +
                               " ,branch_id" +
                               " ,to_char(loan_date,'dd/MM/yyyy') loan_date" +
                               " ,to_char(transaction_date,'dd/MM/yyyy') transaction_date" +
                               " ,to_char(rescheduling_effective_date,'dd/MM/yyyy') rescheduling_effective_date" +
                               " ,customer_id" +
                               " ,customer_name" +
                               " ,installment_plan" +
                               " ,frequency" +
                               " ,treatment_type" +
                               " ,no_of_installments" +
                               " ,additional_charges" +
                               " ,treatment_details" +
                               " ,installment_amount" +
                               " ,reason_code" +
                               " ,morottorium_id" +
                               " , attachement " +
                               " , attachement_ext " +
                               " , attachement_type " +
                               " , attachementname " +
                               " , ENTER_BY REQUESTED_BY " +
                               " , fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME " +
                               " , ENTER_DATE REQUESTED_ON " +
                               " , document_id " +
                              " from LOAN_MOROTTORIUMDTL where loan_id ='" + morottoriumDataRequest.loan_id + "' and product_id=" + morottoriumDataRequest.product_id + " and firm_id =" + morottoriumDataRequest.firm_id + " and APPROVED_BY is not null and STATUS=1 ";
                List<getMorottoriumDataforApprovalPrperties> morotoriumDataList = objDbConnectionHandler.GetRecords<getMorottoriumDataforApprovalPrperties>(query, DbConnectionHandler.SQLMode.Query, null);

                MorottoriumDocumentProperties morottoriumDocument = new MorottoriumDocumentProperties();
                
                if (morotoriumDataList.Count() > 0)
                {
                    if (morotoriumDataList[0].ATTACHEMENT == null)
                    {
                        morottoriumDocument = Get(morotoriumDataList[0].document_id);
                        if (morottoriumDocument == null)
                        {
                            morotoriumDataList[0].ATTACHEMENT = null;
                            morotoriumDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            morotoriumDataList[0].ATTACHEMENT = morottoriumDocument.Data;
                            morotoriumDataList[0].attachement_Ext = morottoriumDocument.Extension;
                        }
                    }
                   
                    morottoriumResponse.morotoriumDataList = morotoriumDataList;
                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Success";
                    morottoriumResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    morottoriumResponse.status.code = APIStatus.failed;
                    morottoriumResponse.status.flag = ProcessStatus.failed;
                    morottoriumResponse.status.message = "Moratorium request details are not found";
                }
            }
            catch (Exception ex)
            {


                morottoriumResponse.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getMorottoriumCancelDataforRequest", morottoriumDataRequest.ToString(), ex.Message, null);
            }
            return morottoriumResponse;
        }

        public getMorottoriumDataforApprovalResponse getMorottoriumCancelDataforApproval(getMorottoriumDataforEntryRequest morottoriumDataRequest)
        {
            getMorottoriumDataforApprovalResponse morottoriumResponse = new getMorottoriumDataforApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            if (morottoriumDataRequest.firm_id == 0)
            {

                morottoriumResponse.status.code = APIStatus.failed;
                morottoriumResponse.status.flag = ProcessStatus.failed;
                morottoriumResponse.status.message = "invalid firm id";
                return morottoriumResponse;
            }
            try
            {
                string query = "select loan_id     " +
                               " ,product_id " +
                               " ,firm_id" +
                               " ,branch_id" +
                               " ,to_char(loan_date,'dd/MM/yyyy') loan_date" +
                               " ,to_char(transaction_date,'dd/MM/yyyy') transaction_date" +
                               " ,to_char(rescheduling_effective_date,'dd/MM/yyyy') rescheduling_effective_date" +
                               " ,customer_id" +
                               " ,customer_name" +
                               " ,installment_plan" +
                               " ,frequency" +
                               " ,treatment_type" +
                               " ,no_of_installments" +
                               " ,additional_charges" +
                               " ,treatment_details" +
                               " ,installment_amount" +
                               " ,reason_code" +
                               " ,morottorium_id" +
                               " , attachement " +
                               " , attachement_ext " +
                               " , attachement_type " +
                               " , attachementname " +
                               " , ENTER_BY REQUESTED_BY " +
                               " , fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME " +
                               " , ENTER_DATE REQUESTED_ON " +
                               " , document_id " +
                              " from LOAN_MOROTTORIUM_CANCELDTL  where loan_id ='" + morottoriumDataRequest.loan_id + "' and product_id=" + morottoriumDataRequest.product_id + " and firm_id =" + morottoriumDataRequest.firm_id + " and APPROVED_BY is  null and STATUS=2 ";
                List<getMorottoriumDataforApprovalPrperties> morotoriumDataList = objDbConnectionHandler.GetRecords<getMorottoriumDataforApprovalPrperties>(query, DbConnectionHandler.SQLMode.Query, null);

                MorottoriumDocumentProperties morottoriumDocument = new MorottoriumDocumentProperties();
                

                if (morotoriumDataList.Count() > 0)
                {
                    if(morotoriumDataList[0].ATTACHEMENT==null)
                    {
                        morottoriumDocument = GetCancelled(morotoriumDataList[0].document_id);
                        if (morottoriumDocument == null)
                        {
                            morotoriumDataList[0].ATTACHEMENT = null;
                            morotoriumDataList[0].attachement_Ext = null;
                        }
                        else
                        {
                            morotoriumDataList[0].ATTACHEMENT = morottoriumDocument.Data;
                            morotoriumDataList[0].attachement_Ext = morottoriumDocument.Extension;
                        }
                    }
                   
                    morottoriumResponse.morotoriumDataList = morotoriumDataList;
                    morottoriumResponse.status.code = APIStatus.success;
                    morottoriumResponse.status.message = "Success";
                    morottoriumResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    morottoriumResponse.status.code = APIStatus.failed;
                    morottoriumResponse.status.flag = ProcessStatus.failed;
                    morottoriumResponse.status.message = "Moratorium cancel request details are not found";
                }
            }
            catch (Exception ex)
            {

                morottoriumResponse.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MorottoriumApproval/getMorottoriumCancelDataforApproval", morottoriumDataRequest.ToString(), ex.Message, null);
            }
            return morottoriumResponse;
        }


        #region "Image writing MongoDB"
        /// <summary>
        /// Add or Modify Application Documents
        /// </summary>
        /// <param name="transactionType">1- Add 2--Update</param>
        /// <param name="applicationDocumentProperties"> Application Document Object</param>
        private int UpdateDocuments(int transactionType, MorottoriumDocumentProperties morottoriumDocumentProperties, string flag)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    if(flag=="0")
                    {
                        mongoDbConnectionHandler.Insert("Morottorium_Documents", morottoriumDocumentProperties);
                    }
                    else if (flag == "3")
                    {
                        mongoDbConnectionHandler.Insert("Morottorium_Cancel_Documents", morottoriumDocumentProperties);
                    }

                }
                //else
                //{
                //    mongoDbConnectionHandler.Update("Morottorium_Documents", morottoriumDocumentProperties, "DocumentNo", morottoriumDocumentProperties.DocumentNo);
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

    }

}

