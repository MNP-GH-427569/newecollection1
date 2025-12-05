using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class LoanClosureCancellationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public LoanClosureCancellationResponse GetLoanData(LoanSearchRequest loanSearchRequest)
        {
            LoanClosureCancellationResponse loanSearchResponse = new LoanClosureCancellationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    query = "select t.loan_id loan_id, t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name, t.tenure, t.interest_rate, t.DISBURSED_AMOUNT, t.loan_status LoanStatus from loan_master t left join loan_classification_master c on c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0), customer a, branch_master b where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "APPLICATION_ID")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and "+ loanSearchRequest.SEARCH_TYPE +" like ('%"+loanSearchRequest.SEARCH_DATA +"%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "CUSTOMER_ID")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and "+ loanSearchRequest.SEARCH_TYPE +" like ('%"+loanSearchRequest.SEARCH_DATA +"%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "MOBILE_PHONE")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and "+ loanSearchRequest.SEARCH_TYPE +" like ('%"+loanSearchRequest.SEARCH_DATA+"%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "PRIMARY_PHONE")
                {
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and "+ loanSearchRequest.SEARCH_TYPE +" like ('%"+loanSearchRequest.SEARCH_DATA+"%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                }
                else
                {
                    //    if(loanSearchRequest.FUNCTION_ID ==75)
                    //    //query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    //    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status  LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    //}
                    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%"+loanSearchRequest.SEARCH_DATA +"%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";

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
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/getLoanDataaftersettlement", loanSearchRequest.ToString(), ex.Message, null);

            }
            return loanSearchResponse;
        }
        public LoanClosureCancellationResponse GetLoanData1(LoanSearchRequest loanSearchRequest)
        {
            LoanClosureCancellationResponse loanSearchResponse = new LoanClosureCancellationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 14";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "APPLICATION_ID")
                {
                    query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 15";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "CUSTOMER_ID")
                {
                    query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 16";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "MOBILE_PHONE")
                {
                    query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 17";
                }
                else if (loanSearchRequest.SEARCH_TYPE == "PRIMARY_PHONE")
                {
                    query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 18";
                }
                else
                {
                    //    if(loanSearchRequest.FUNCTION_ID ==75)
                    //    //query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    //    query = "select t.branch_id,t.loan_id loan_id,t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name,t.tenure,t.interest_rate,t.DISBURSED_AMOUNT,t.loan_status  LoanStatus from loan_master t,customer a, branch_master b,loan_classification_master c where a.cust_id = t.customer_id  and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "  order by t.customer_name";
                    //}
                    query = "select QUERY from TBL_QUERY_TABLE where Q_ID = 19";
                }
                string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                excuter = excuter.Replace(":st1", loanSearchRequest.SEARCH_TYPE).Replace(":sd1", loanSearchRequest.SEARCH_DATA).Replace(":f1", loanSearchRequest.FIRM_ID.ToString());
                List<CustLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustLoanProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);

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
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/getLoanDataaftersettlement1", loanSearchRequest.ToString(), ex.Message, null);

            }
            return loanSearchResponse;
        }

        public getLoanClosureCancellationDataResponse getLoanClosureCancellationData(LoanClosureCancellationRequest request)
        {
            getLoanClosureCancellationDataResponse response = new getLoanClosureCancellationDataResponse();

            try
            {
                string query = "select count (*) from LOAN_CLOSURE_CANCELDTL t where status=1 and t.loan_id='" + request.LOAN_ID + "'";
                int count = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    response.outputMessage = "Success";
                    response.status.code = APIStatus.success;
                    response.status.message = "Loan closure cancellation is already approved";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                    query = "select count (*) from LOAN_CLOSURE_CANCELDTL t where status=2 and t.loan_id='" + request.LOAN_ID + "'";
                    int count1 = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (count1 > 0)
                    {
                        response.outputMessage = "Success";
                        response.status.code = APIStatus.success;
                        response.status.message = "Already entered  closure cancellation request,can you approve the same";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                    
                        query = "select firm_id FIRM_ID " +
                              " , loan_id LoanID " +
                              " , branch_id   BRANCH_ID " +
                              " , settlement_amount CollectionAmount" +
                              " , FINAL_SETTLEMENT_VALUE  final_amount" +
                              " , value_date  ReceiptDate " +
                              " , TRANS_ID    transID" +
                              " , CLOSURE_ID  ReceptNo" +
                              " , 'Loan A/C Closure' account_type " +
                              " , loan_date " +
                              " , customer_id  cust_id " +
                              " , customer_name cust_name " +
                              " , loan_amount " +
                              " , installment_paid " +
                              " , total_installment " +
                              " , unpaid_installment " +
                              " , principal_outstanding " +
                              " , interest_on_above " +
                              " , balance_on_account " +
                              " , overdue_interest " +
                              " , other_charges " +
                              " , waiver_amount " +
                              " , remarks  Action " +
                              " , reason_id " +
                              " , enter_date " +
                              " , enter_by " +
                              " , approved_date " +
                              " , approved_by " +
                              " , attachement " +
                              " , approve_ind " +
                              " , attachement_ext " +
                              " , attachement_type " +
                              " ,attachementname " +
                              " , ENTER_BY REQUESTED_BY " +
                              " , ENTER_DATE REQUESTED_ON " +
                              " ,LEGALLY_IND Legally " +
                              " , SETTLEMENT_IND        SettlementFlag " +
                              " , ADDITIONAL_CHARGE     AdditionalCharge " +
                              " ,CHARGE_TAX_AMOUNT      TaxAmount" +
                              " ,CHARGE_TAXABLE_AMOUNT  TaxableAmount " +
                              " , document_id " +
                              "from loan_collectiondtl  where loan_id='" + request.LOAN_ID + "' and FIRM_ID = " + request.FIRM_ID + " and BRANCH_ID =" + request.BRANCH_ID + " and APPROVED_BY is not null and nvl(APPROVE_IND,'N') ='Y'";
                        List<LoanClosureCancellationGetProperties> SettlementList = objDbConnectionHandler.GetRecords<LoanClosureCancellationGetProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                   

                    if (SettlementList.Count() > 0)
                    {
                        if (SettlementList[0].ATTACHEMENT == null)
                        {
                            loanClosureDocument = Get(SettlementList[0].document_id);
                            if (loanClosureDocument == null)
                            {
                                SettlementList[0].ATTACHEMENT = null;
                                SettlementList[0].attachement_Ext = null;
                            }
                            else
                            {
                                SettlementList[0].ATTACHEMENT = loanClosureDocument.Data;
                                SettlementList[0].attachement_Ext = loanClosureDocument.Extension;
                            }
                        }
                            response.SettlementList = SettlementList;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                            response.status.code = APIStatus.no_Data_Found;
                            response.status.message = "No Data Found";
                            response.status.flag = ProcessStatus.failed;
                    }
                    
                }
            }         
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/getLoanClosureCancellationData", request.ToString(), ex.Message, null);

            }
            return response;
        }

        #region Get Document MONGO DB

        private LoanClosureDocumentProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
            
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    loanClosureDocument = mongoDbConnectionHandler.Select<LoanClosureDocumentProperties>("LoanClosure_Documents", "DocumentNo", DocumentNo);
                }
            
            return loanClosureDocument;
        }

        #endregion


        public PostLoanClosureCancellationDataResponse PostLoanClosureCancellation(PostLoanCancellationRequest request)
        {
            PostLoanClosureCancellationDataResponse response = new PostLoanClosureCancellationDataResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                if(request.Flag==0)
                {
                    int already_cancel_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOAN_CLOSURE_CANCELDTL where CLOSURE_ID=" + request.CLOSURE_ID + " and loan_id='" + request.LOAN_ID +"' and approved_by is null and status=2",DbConnectionHandler.SQLMode.Query,null);
                    if(already_cancel_count>0)
                    {
                        response.outputMessage = "Failed";
                        response.status.code = APIStatus.failed;
                        response.status.message = "The Loan A/C is already requested for cancellation";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                    int already_cancel_count1 = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOAN_CLOSURE_CANCELDTL where CLOSURE_ID=" + request.CLOSURE_ID + " and loan_id='" + request.LOAN_ID + "' and approved_by is not null ", DbConnectionHandler.SQLMode.Query, null);
                    if (already_cancel_count1 > 0)
                    {
                        response.outputMessage = "Failed";
                        response.status.code = APIStatus.failed;
                        response.status.message = "The Loan A/C  closure cancellation request is  already Approved/Rejected";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }
                if (request.Flag == 1)
                {
                    string query = "select nvl(ENTER_BY,'0') from LOAN_CLOSURE_CANCELDTL where CLOSURE_CANCELLATIONID='" + request.CLOSURE_ID + "' and loan_id='" + request.LOAN_ID+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.ENTERED_BY)
                    {
                        response.status.message = "Maker and Author should not be same";
                        response.outputMessage = "Failed";
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        return response;
                    }
                    int already_cancel_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOAN_CLOSURE_CANCELDTL where CLOSURE_CANCELLATIONID=" + request.CLOSURE_ID + " and loan_id='" + request.LOAN_ID +"' and approved_by is not null and status =1", DbConnectionHandler.SQLMode.Query, null);
                    if (already_cancel_count > 0)
                    {
                        response.outputMessage = "Failed";
                        response.status.code = APIStatus.failed;
                        response.status.message = "The Loan A/C  closure cancellation is already approved";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }
                if (request.Flag == 2)
                {
                    string query = "select nvl(ENTER_BY,'0') from LOAN_CLOSURE_CANCELDTL where CLOSURE_CANCELLATIONID=" + request.CLOSURE_ID + " and loan_id='" + request.LOAN_ID+"'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.ENTERED_BY)
                    {
                        response.status.message = "Maker and Author should not be same";
                        response.outputMessage = "Failed";
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        return response;
                    }
                    int already_cancel_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOAN_CLOSURE_CANCELDTL where CLOSURE_CANCELLATIONID=" + request.CLOSURE_ID + " and loan_id='" + request.LOAN_ID + "' and approved_by is not null and status =0", DbConnectionHandler.SQLMode.Query, null);
                    if (already_cancel_count > 0)
                    {
                        response.outputMessage = "Failed";
                        response.status.code = APIStatus.failed;
                        response.status.message = "The Loan A/C  closure cancellation request is already Rejected";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }

                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", request.LOAN_ID, DbType.String, ParameterDirection.Input, 25);
                param1.Add("ClosureId", request.CLOSURE_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("EnteredBy", request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Remark_id", request.REMARKS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("remark_Text", request.REMARKS_TEXT, DbType.String, ParameterDirection.Input, 500);
                param1.Add("Flag", request.Flag,DbType.Int32, ParameterDirection.Input);
                param1.Add("ReceiptHandling", request.RECEIPT_HANDLING, DbType.String, ParameterDirection.Input);
                param1.Add("CANCELLATION_DATE", request.CANCELLATION_DATE, DbType.String, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_settlement_cancel", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                string  output = param1.Get<string>("OutputMessage").ToString();
                response.outputMessage = "Success";
                response.status.code = APIStatus.success;
                response.status.message = output;
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/PostLoanClosureCancellation", request.ToString(), ex.Message, null);

            }
            return response;
        }

        public getLoanClosureCancellationDataApprovalResponse getLoanClosureCancellationDataforApproval(LoanClosureCancellationRequest request)
        {
            getLoanClosureCancellationDataApprovalResponse response = new getLoanClosureCancellationDataApprovalResponse();

            try
            {
                //string query = "select loan_id " +
                //       " , product_id " +
                //       " , firm_id " +
                //       " , branch_id " +
                //       " , loan_date " +
                //       " , value_date " +
                //       " , customer_id  cust_id " +
                //       " ,customer_name cust_name " +
                //       " , loan_amount " +
                //       " , installment_paid " +
                //       " , total_installment " +
                //       " , unpaid_installment " +
                //       " , principal_outstanding " +
                //       " , interest_on_above " +
                //       " , balance_on_account " +
                //       " , overdue_interest " +
                //       " , other_charges " +
                //       " , settlement_amount " +
                //       " , waiver_amount " +
                //       " , remarks " +
                //       " , reason_id " +
                //       " , enter_date " +
                //       " , enter_by " +
                //       " , approved_date " +
                //       " , approved_by " +
                //       " , attachement " +
                //       " , approve_ind " +
                //       " , attachement_ext " +
                //       " , attachement_type " +
                //       " ,attachementname " +
                //       " from loan_collectiondtl where loan_id='" + request.LOAN_ID + "' and FIRM_ID = " + request.FIRM_ID + " and PRODUCT_ID = " + request.PRODUCT_ID + " and BRANCH_ID =" + request.BRANCH_ID + " and APPROVED_BY is not null";

                //List<SettlementtDtlProperties> SettlementList = objDbConnectionHandler.GetRecords<SettlementtDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                string query = "select a.firm_id FIRM_ID " +
                               " ,a.loan_id LoanID "+
                               " , a.branch_id   BRANCH_ID " +
                               " , b.settlement_amount Amount" +
                               " , b.FINAL_SETTLEMENT_VALUE final_amount "+
                               " , b.value_date  ReceiptDate " +
                               " , b.TRANS_ID    transID" +
                               " , a.CLOSURE_ID  receipt_number" +
                               " , 'Loan A/C Closure' account_type " +
                               " , b.loan_date " +
                               " , b.customer_id  cust_id " +
                               " , b.customer_name cust_name " +
                               " , b.loan_amount " +
                               " , b.installment_paid " +
                               " , b.total_installment " +
                               " , b.unpaid_installment " +
                               " , b.principal_outstanding " +
                               " , b.interest_on_above " +
                               " , b.balance_on_account " +
                               " , b.overdue_interest " +
                               " , b.other_charges " +
                               " , b.waiver_amount " +
                               " , a.remarks   remarks " +
                               " ,to_char(a.CANCELLATION_DATE,'dd/MM/yyyy') CANCELLATION_DATE "+
                               " ,a.CLOSURE_CANCELLATIONID closure_cancellation_id " +
                               " ,a.reason_id " +
                               " ,a.remarks " +
                               " ,a.RECEIPT_HANDLING " +
                               " ,a.ENTER_BY REQUESTED_BY " +
                               " , fn_Get_UserDtl(a.ENTER_BY,'EMPNAME') REQUESTED_NAME " +
                               " ,a.ENTER_DATE REQUESTED_ON " +
                               " , b.LEGALLY_IND Legally " +
                               " ,b.SETTLEMENT_IND         SettlementFlag " +
                               " ,b.ADDITIONAL_CHARGE      AdditionalCharge " +
                               " ,b.CHARGE_TAX_AMOUNT      TaxAmount" +
                               " ,b.CHARGE_TAXABLE_AMOUNT  TaxableAmount " +
                               "from LOAN_CLOSURE_CANCELDTL a,loan_collectiondtl b  where a.closure_id =b.closure_id and a.loan_id=b.loan_id and a.loan_id='" + request.LOAN_ID + "' and a.FIRM_ID = " + request.FIRM_ID + " and a.PRODUCT_ID = " + request.Product_ID + " and a.APPROVED_BY is  null";
                List<LoanClosureCancellationApprovalProperties> SettlementList = objDbConnectionHandler.GetRecords<LoanClosureCancellationApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (SettlementList.Count() > 0)
                {
                    response.SettlementList = SettlementList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Closure cancellation request are not found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/getLoanClosureCancellationDataforApproval", request.ToString(), ex.Message, null);

            }
            return response;
        }

        public getLoanClosureCancellationTerminationviewerResponse getLoanClosureCancellationTerminationviewer(LoanClosureCancellationRequest request)
        {
            getLoanClosureCancellationTerminationviewerResponse response = new getLoanClosureCancellationTerminationviewerResponse();

            try
            {

                string query = "select * from table(closure_termination_viewer(" + request.FIRM_ID + "," + request.BRANCH_ID + "," + request.Product_ID + ",'" + request.LOAN_ID + "'))";
                List<getLoanClosureCancellationTerminationviewerProperties> SettlementList = objDbConnectionHandler.GetRecords<getLoanClosureCancellationTerminationviewerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
               

                query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
                          " from LOAN_COLL_WAIVERBIFURICATION t " +
                          " where t.loan_id = '" + request.LOAN_ID + "' order by charge_id ";
                List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, charge_rate  ChargeRate ,to_char(computed_on,'dd/MM/yyyy') ComputedOn, " +
                        " amount  Amount ,total_charge_amount TotalChargedAmount , tax_amount TaxAmount ,taxable_amount TaxableAmount" +
                   " from LOAN_COLL_CHARGE_DETAIL t " +
                   " where t.loan_id ='" + request.LOAN_ID+"'";
                List<loansettleadditionalchargeProperties> loanchargelist = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (SettlementList.Count() > 0)
                {
                    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                    int document_id = objDbConnectionHandler.ExecuteScalar<int>("select document_id from loan_collectiondtl where loan_id='" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    loanClosureDocument = Get(document_id);
                    if(loanClosureDocument==null)
                    {
                        SettlementList[0].ATTACHEMENT = null;
                        SettlementList[0].attachement_Ext = null;
                    }
                    else
                    {
                        SettlementList[0].ATTACHEMENT = loanClosureDocument.Data;
                        SettlementList[0].attachement_Ext = loanClosureDocument.Extension;
                    }

                    response.SettlementList = SettlementList;
                    response.loanDataList = loanDetailsList;
                    response.loanChargeList = loanchargelist;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/getLoanClosureCancellationTerminationviewer", request.ToString(), ex.Message, null);

            }
            return response;
        }
        public getLoanClosureCancellationTerminationviewerResponse1 getLoanClosureCancellationTerminationviewer1(LoanClosureCancellationRequest request)
        {
            getLoanClosureCancellationTerminationviewerResponse1 response = new getLoanClosureCancellationTerminationviewerResponse1();

            try
            {

                string query = "select * from table(closure_termination_viewer1(" + request.FIRM_ID + "," + request.BRANCH_ID + "," + request.Product_ID + ",'" + request.LOAN_ID + "'))";
                List<getLoanClosureCancellationTerminationviewerProperties1> SettlementList = objDbConnectionHandler.GetRecords<getLoanClosureCancellationTerminationviewerProperties1>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
                          " from LOAN_COLL_WAIVERBIFURICATION t " +
                          " where t.loan_id = '" + request.LOAN_ID + "'  order by charge_id ";
                List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, charge_rate  ChargeRate ,to_char(computed_on,'dd/MM/yyyy') ComputedOn, " +
                        " amount  Amount ,total_charge_amount TotalChargedAmount , tax_amount TaxAmount ,taxable_amount TaxableAmount" +
                   " from LOAN_COLL_CHARGE_DETAIL t " +
                   " where t.loan_id = '" + request.LOAN_ID + "'";
                List<loansettleadditionalchargeProperties> loanchargelist = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (SettlementList.Count() > 0)
                {
                    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();
                    int document_id = objDbConnectionHandler.ExecuteScalar<int>("select document_id from loan_collectiondtl where loan_id='" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    loanClosureDocument = Get(document_id);
                    if (loanClosureDocument == null)
                    {
                        SettlementList[0].ATTACHEMENT = null;
                        SettlementList[0].attachement_Ext = null;
                    }
                    else
                    {
                        SettlementList[0].ATTACHEMENT = loanClosureDocument.Data;
                        SettlementList[0].attachement_Ext = loanClosureDocument.Extension;
                    }

                    response.SettlementList = SettlementList;
                    response.loanDataList = loanDetailsList;
                    response.loanChargeList = loanchargelist;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClosureCancellation/getLoanClosureCancellationTerminationviewer1", request.ToString(), ex.Message, null);
            }
            return response;
        }

    }
}
