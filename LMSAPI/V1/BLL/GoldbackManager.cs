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
    public class GoldbackManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public GoldbackResponse Goldback(GoldbackRequest goldbackRequest)
        {
            GoldbackResponse goldbackResponse = new GoldbackResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            int success_flag = 0;
            
            try
            {

                string query2 = "select nvl(sum(l.collection_amount),0) from loan_collection_master l where l.loan_id = '" + goldbackRequest.Loan_Id + "' and l.installment_purpose='Part Prepayment-Gold Backed Scheme' and l.collection_status=1";
                decimal amount = objDbConnectionHandler.GetRecord<decimal>(query2, DbConnectionHandler.SQLMode.Query, null);
                string query1 = "SELECT t.pledge_val AS pledge_value FROM MANA0809.TBL_TW_LOAN_MST t WHERE t.loan_no='" + goldbackRequest.Loan_Id + "'";
                decimal MMR_AMOUNT = objDbConnectionHandler.GetRecord<decimal>(query1, DbConnectionHandler.SQLMode.Query, null);

                if (amount != MMR_AMOUNT)
                {
                    goldbackResponse.status.message = "Total Collection Amount Must Be Equal To MMR Amount For Rescheduling";
                    goldbackResponse.status.code = APIStatus.success;
                    goldbackResponse.status.flag = ProcessStatus.failed;
                    return goldbackResponse;

                }








                string query = " select count(t.loan_id) from LOAN_MASTER t where t.product_id = 11 and t.scheme_id in(126,127,128)  and t.loan_id='" + goldbackRequest.Loan_Id + "'";

                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);



                if (count > 0)
                {
                    int InstallmntPaid = objDbConnectionHandler.GetRecord<int>("SELECT COUNT(*) FROM loan_installment_dtl l WHERE l.processed_date IS NOT NULL and l.loan_id='" + goldbackRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string Frequency = objDbConnectionHandler.GetRecord<string>("  SELECT CASE WHEN a.repayment_method = 4 THEN 'Half Yearly' WHEN a.repayment_method = 3 THEN 'Quarterly' ELSE 'Monthly' END from  loan_master a WHERE a.loan_id= '" + goldbackRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (Frequency == "Monthly" && InstallmntPaid >= 3)
                    {
                        success_flag = 1;
                    }
                    else if (Frequency == "Half Yearly" && InstallmntPaid >= 1 || Frequency == "Quarterly" && InstallmntPaid >= 1)
                    {
                        success_flag = 1;
                    }

                   if (success_flag == 1)
                    {

                         query1 = string.Empty;
                        query1 = "SELECT t.loan_id, t.customer_id, t.customer_name, t.loan_date, t.loan_amount, COALESCE((SELECT COUNT(*) FROM loan_installment_dtl l WHERE l.processed_date IS NOT NULL and l.loan_id='" + goldbackRequest.Loan_Id + "'), 0) as No_of_installments_paid, COALESCE((SELECT nvl(sum(decode(type, 'D', amount, -1 * amount)), 0) FROM loan_tran lt WHERE lt.loan_no = '" + goldbackRequest.Loan_Id + "' and lt.account_no = '35703'), 0) as Current_Due, (SELECT min(x.due_date) FROM loan_installment_dtl x where x.processed_date is null and x.loan_id='"+  goldbackRequest.Loan_Id + "')as Duedate, COALESCE((SELECT CASE WHEN a.repayment_frequency = 4 THEN 'Half Yearly' WHEN a.repayment_frequency = 3 THEN 'Quarterly' ELSE 'Monthly' END FROM loan_parameters a join loan_master l on a.application_id = l.application_id WHERE l.loan_id = '" + goldbackRequest.Loan_Id + "'), 'NULL') AS Repayment_Frequency, COALESCE((SELECT p.inst_amount FROM loan_parameters p join loan_master l on l.application_id = p.application_id WHERE l.loan_id = '" + goldbackRequest.Loan_Id + "'), 0) as Installment_Amount, 'FARM EQUIPMENTS' AS Product_name, 'GOLD BACK TRACTOR' AS Scheme_name, COALESCE((SELECT t.pledge_val AS pledge_value FROM MANA0809.TBL_TW_LOAN_MST t WHERE t.loan_no = '" + goldbackRequest.Loan_Id + "'), 0) as MMR_Amount,(SELECT CASE WHEN p.emi_type = 1 THEN 'Structured' ELSE 'Unstructured' END AS emi_type FROM CV_LOS.LOAN_PARAMETERS p JOIN loan_master l ON l.application_id = p.application_id WHERE l.loan_id = '" + goldbackRequest.Loan_Id + "') as emi_type FROM loan_master t WHERE t.loan_id = '" + goldbackRequest.Loan_Id + "'";
                        List<GoldbackProperties> goldbackListRqstSearch = objDbConnectionHandler.GetRecords<GoldbackProperties>(query1, DbConnectionHandler.SQLMode.Query, null);

                        if (goldbackListRqstSearch.Count > 0)
                        {


                            goldbackResponse.goldbackListRqstSearch = goldbackListRqstSearch;
                            goldbackResponse.status.message = "Success";
                            goldbackResponse.status.code = APIStatus.success;
                            goldbackResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            
                            goldbackResponse.status.message = "Failed";
                            goldbackResponse.status.code = APIStatus.success;
                            goldbackResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        goldbackResponse.status.message = "Minimum 3 billing should be completed for Monthly Repayment or minimum 1 billing for Quaterly and Halfyearly ";
                        goldbackResponse.status.code = APIStatus.failed;
                        goldbackResponse.status.flag = ProcessStatus.success;
                    }
                      

                }
                else
                {
                    goldbackResponse.status.message = " Enter The Valid Loan Id ";
                    goldbackResponse.status.code = APIStatus.success;
                    goldbackResponse.status.flag = ProcessStatus.failed;
                }

            }

            catch (Exception ex)
            {
                goldbackResponse.status.message = ex.Message;
                goldbackResponse.status.code = APIStatus.failed;
                goldbackResponse.status.flag = ProcessStatus.failed;
            }
            return goldbackResponse;
        }


        public InstallmentGBMakerGetResponse InstallmentGBChekerGet(InstallmentGBMakerGetRequest Request)
        {
            InstallmentGBMakerGetResponse response = new InstallmentGBMakerGetResponse();
            try
            {
                string query2 = "select t.loan_id, t.receipt_date, t.receipt_number, t.collection_amount, t.instrument_id, t.instrument_reference_no, t.instrument_date, t.paid_by, t.installment_remarks, t.installment_purpose, t.subaccount_no, t.enter_by, t.entered_date, t.actual_mmr, t.balance_mmr, p.ledger_id,t.value_date, l.branch_id,l.product_id  from LOAN_COLLECTION_REQUEST_GB t left join payment_mode p on p.payment_mode_id=t.instrument_id and p.product_id=43 join loan_master l on l.loan_id=t.loan_id where t.loan_id='" + Request.Loan_Id+ "' and t.status_id=0 and t.approved_by is null and t.coll_id in(select max(coll_id) from LOAN_COLLECTION_REQUEST_GB where loan_id='" + Request.Loan_Id + "' and status_id=0 and approved_by is null )";
                // decimal mmr = objDbConnectionHandler.GetRecord<decimal>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<InstallmentGBMakerGetProperties> goldbackList = objDbConnectionHandler.GetRecords<InstallmentGBMakerGetProperties>(query2, DbConnectionHandler.SQLMode.Query, null);

                if (goldbackList.Count > 0)
                {

                    response.List = goldbackList;
                    response.status.message = "Success";
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.message = "No data found";
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                response.status.message = ex.Message;
                response.status.code = APIStatus.failed;
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }

        public GoldTractorResponse GoldTractor(GoldTractorRequest goldtractorRequest)
        {
            GoldTractorResponse goldtractorResponse = new GoldTractorResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                if(goldtractorRequest.CURRENT_DUE>0)
                {

                    goldtractorResponse.status.message = "Rescheduling cannot be Request Because of overdue";
                    goldtractorResponse.status.code = APIStatus.success;
                    goldtractorResponse.status.flag = ProcessStatus.failed;
                    return goldtractorResponse;
                }

                

                //string query2 = "select sum(l.collection_amount) from loan_collection_master l where l.loan_id = '"+ goldtractorRequest .Loan_Id+ "' and l.installment_purpose='Part Prepayment-Gold Backed Scheme'";
                //string amount = objDbConnectionHandler.GetRecord<string>(query2, DbConnectionHandler.SQLMode.Query, null);
                //if (amount != goldtractorRequest.MMR_AMOUNT)
                //{
                //    goldtractorResponse.status.message = "Collection Amount Must Be Equal To MMR Amount";
                //    goldtractorResponse.status.code = APIStatus.success;
                //    goldtractorResponse.status.flag = ProcessStatus.failed;
                //    return goldtractorResponse;

                //}



                string query1 = "select count(*) from goldbacktractor g where g.loan_id = '" + goldtractorRequest.Loan_Id + "' and g.approved_by is not null";
                int count1 = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (count1 >= 1)
                {
                    //string query2 = "SELECT t.pledge_val AS pledge_value FROM MANA0809.TBL_TW_LOAN_MST t WHERE t.loan_no='" + goldtractorRequest.Loan_Id + "'";
                    //decimal mmr = objDbConnectionHandler.GetRecord<decimal>(query1, DbConnectionHandler.SQLMode.Query, null);

                    goldtractorResponse.status.message = "Rescheduling limit exceeded ";
                    goldtractorResponse.status.code = APIStatus.success;
                    goldtractorResponse.status.flag = ProcessStatus.failed;
                    return goldtractorResponse;

                }
               

                //string query2 = "select count(*) from goldbacktractor g where g.loan_id = '" + goldtractorRequest.Loan_Id + "' and g.status=0";
                //int count2 = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                //if (count2 > 0)
                //{
                //    goldtractorResponse.status.message = "Already Requested ";
                //    goldtractorResponse.status.code = APIStatus.success;
                //    goldtractorResponse.status.flag = ProcessStatus.failed;
                //    return goldtractorResponse;
                //}
                else
                {
                    string query3 = "select * from key_master k where k.firm_id=1 and k.branch_id=0 and k.module_id=0 and k.key_id=137";
                    int count3 = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);
                    if (count3 > 0)
                    {
                        string RescheduleId = objDbConnectionHandler.GetRecord<string>("select k.value from key_master k where k.firm_id=1  and k.branch_id=0 and k.module_id=0 and k.key_id=137", DbConnectionHandler.SQLMode.Query, null);




                        int result = 0;
                        DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                        DynamicParameters dynamicParameters = new DynamicParameters();
                        List<String> CMD = new List<string>();

                        CMD.Add("INSERT INTO goldbacktractor (loan_id, customer_id, customer_name, loan_date, loan_amount, no_of_installment_paid, current_due, due_date, repayment_frequency, installment_amount, product_name, scheme_name, mmr_amount, emi_type, effective_date, treatment_details, additional_charges, reason, remarks, transaction_date,STATUS,REQUESTED_BY,REQUESTED_DATE,RESCHEDULE_ID) VALUES ('" + goldtractorRequest.Loan_Id + "','" + goldtractorRequest.CUSTOMER_ID + "','" + goldtractorRequest.CUSTOMER_NAME + "',trunc(TO_DATE('" + goldtractorRequest.LOAN_DATE + "', 'dd-mm-yyyy')), '" + goldtractorRequest.LOAN_AMOUNT + "','" + goldtractorRequest.NO_OF_INSTALLMENTS_PAID + "','" + goldtractorRequest.CURRENT_DUE + "', trunc(TO_DATE('" + goldtractorRequest.Duedate + "', 'dd-mm-yyyy')), '" + goldtractorRequest.REPAYMENT_FREQUENCY + "','" + goldtractorRequest.INSTALLMENT_AMOUNT + "','" + goldtractorRequest.PRODUCT_NAME + "','" + goldtractorRequest.SCHEME_NAME + "','" + goldtractorRequest.MMR_AMOUNT + "','" + goldtractorRequest.emi_type + "', trunc(TO_DATE('" + goldtractorRequest.effective_date + "', 'dd-mm-yyyy')), '" + goldtractorRequest.TREATMENT_DETAILS + "','" + goldtractorRequest.ADDITIONAL_CHARGES + "','" + goldtractorRequest.REASON + "','" + goldtractorRequest.REMARKS + "', trunc(TO_DATE('" + goldtractorRequest.TRANSACTION_DATE + "', 'dd-mm-yyyy')),0,'" + goldtractorRequest.requested_by + "',sysdate,"+ RescheduleId + ")");
                        dynamicParameters.Add("image", Convert.FromBase64String(goldtractorRequest.APPROVAL_ATTACHMENT), DbType.Binary, ParameterDirection.Input);
                        CMD.Add("update goldbacktractor set approval_attachment =:image  where loan_id ='" + goldtractorRequest.Loan_Id + "'");
                        dynamicParameterList[0] = dynamicParameters;
                        result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);

                        string querry = "update key_master k set k.value=k.value+1 where k.firm_id=1 and k.branch_id=0 and k.module_id=0 and k.key_id=137";
                       objDbConnectionHandler.ExecuteNonQuery(querry, DbConnectionHandler.SQLMode.Query, null);


                        if (result > 0)
                        {
                            goldtractorResponse.status.message = "Requested Successfully";
                            goldtractorResponse.status.code = APIStatus.success;
                            goldtractorResponse.status.flag = ProcessStatus.success;

                        }
                        else
                        {
                            goldtractorResponse.status.message = "Failed";
                            goldtractorResponse.status.code = APIStatus.failed;
                            goldtractorResponse.status.flag = ProcessStatus.failed;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                goldtractorResponse.status.message = ex.Message;
                goldtractorResponse.status.code = APIStatus.failed;
                goldtractorResponse.status.flag = ProcessStatus.failed;
            }

            return goldtractorResponse;
        }
        public CollectionResponse AddInstCollection(CollectionRequestAprGb _collectionRequest)
        {
            ReceivedCashPaymentResponse _ReceivedCashPaymentResponse = new ReceivedCashPaymentResponse();
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            // string paymntdtl = objPassword.DecryptPassword(_collectionRequest.PAYMENT_DTLS);
            try
            {
                string requested_by = objDbConnectionHandler.GetRecord<string>("select ENTER_BY from LOAN_COLLECTION_REQUEST_GB g where g.loan_id = '" + _collectionRequest.LOAN_ID + "' and g.status_id=0 and g.coll_id in(select max(t.coll_id) from LOAN_COLLECTION_REQUEST_GB t where t.loan_id = '" + _collectionRequest.LOAN_ID + "' and t.status_id=0)", DbConnectionHandler.SQLMode.Query, null);

                if (requested_by == _collectionRequest.Approved_by)
                {
                    collectionResponse.status.message = "Author And Maker Couldn't Be Same";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.flag = ProcessStatus.failed;
                    return collectionResponse;
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("Flag", _collectionRequest.Flag, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Loan_Collectiondtl_Gb", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {

                        collectionResponse.outputMessage = "Success";
                        collectionResponse.status.code = APIStatus.success;
                        collectionResponse.status.message = custDetails[0] + " - " + custDetails[2];
                        collectionResponse.status.flag = ProcessStatus.success;


                    }
                    else
                    {

                        collectionResponse.status.code = APIStatus.exception;
                        collectionResponse.status.message = custDetails[0];
                        collectionResponse.status.flag = ProcessStatus.failed;
                    }


                }
            }
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }
        public CollectionResponse AddInstCollection(CollectionRequestGB _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            // string paymntdtl = objPassword.DecryptPassword(_collectionRequest.PAYMENT_DTLS);
            try
            {

                string query1 = "  select count(*) from LOAN_COLLECTION_REQUEST_GB t where t.loan_id='"+ _collectionRequest.LOAN_ID+"' and t.status_id=0 and t.approved_by is null";
                int count = objDbConnectionHandler.ExecuteScalar<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    collectionResponse.outputMessage = "Already Requested";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Already Requested";
                    collectionResponse.status.flag = ProcessStatus.failed;
                    return collectionResponse;
                }
                string statusquery = "select count(*) from loan_master t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.loan_status=0";
                int count_status = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status > 0)
                {
                    collectionResponse.outputMessage = "Success";
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Loan is Closed";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                statusquery = "select count(*) from loan_collectiondtl t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.approved_date is null ";
                int count_status_settle = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status_settle > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.alert;
                    collectionResponse.status.message = "Loan A/C Closure request is already entered ,so cannot permit the collection";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;
                }
                statusquery = "select count(*) from LOANCANCELLATION_REQUEST t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and t.approved_on is null ";
                int count_status_cancel = objDbConnectionHandler.ExecuteScalar<int>(statusquery, DbConnectionHandler.SQLMode.Query, null);
                if (count_status_cancel > 0)
                {
                    collectionResponse.outputMessage = "Alert";
                    collectionResponse.status.code = APIStatus.alert;
                    collectionResponse.status.message = "Loan Cancellation request is already entered ,so cannot permit the collection";
                    collectionResponse.status.flag = ProcessStatus.success;
                    return collectionResponse;

                }
                int coll_id = objDbConnectionHandler.GetRecord<int>("select k.value from key_master k where k.firm_id=1  and k.branch_id=0 and k.module_id=2 and k.key_id=138", DbConnectionHandler.SQLMode.Query, null);


                string query = "INSERT INTO LOAN_COLLECTION_REQUEST_GB (firm_id, branch_id, loan_id, receipt_date, receipt_number, instrument_reference_no, instrument_date, installment_remarks, collection_amount, instrument_id, paid_by, installment_purpose, subaccount_no, enter_by, entered_date, status_id, actual_mmr, balance_mmr, coll_id,value_date) VALUES ('" + _collectionRequest.FirmId + "', '" + _collectionRequest.BranchId + "', '" + _collectionRequest.LOAN_ID + "', TO_DATE('" + _collectionRequest.ReceiptDate + "', 'dd-mm-yyyy'), '" + _collectionRequest.ReceiptNumber + "', '" + _collectionRequest.InstrumentReferenceNo + "', to_date('" + _collectionRequest.InstrumentDate + "', 'dd-mm-yyyy'), '" + _collectionRequest.InstallmentRemarks + "', '" + _collectionRequest.CollectionAmount + "', '" + _collectionRequest.InstrumentId + "', '" + _collectionRequest.PaidBy + "', '" + _collectionRequest.InstallmentPurpose + "', '" + _collectionRequest.SubaccountNo + "', '" + _collectionRequest.EnterBy + "', sysdate, 0, '" + _collectionRequest.ActualMmr + "', '" + _collectionRequest.BalanceMmr + "', " + coll_id + ",to_date('" + _collectionRequest.value_dt + "', 'dd-mm-yyyy'))";
                
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    collectionResponse.status.flag = ProcessStatus.success;
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Requested Successfully";
                    string querry = "update key_master k set k.value=k.value+1 where k.firm_id=1 and k.branch_id=0 and k.module_id=2 and k.key_id=138";
                     objDbConnectionHandler.ExecuteNonQuery(querry, DbConnectionHandler.SQLMode.Query, null);
                }
                else
                {
                    collectionResponse.status.flag = ProcessStatus.failed;
                    collectionResponse.status.code = APIStatus.success;
                    collectionResponse.status.message = "Failed";
                }

            }
            catch (Exception ex)
            {
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("GBCollection1", _collectionRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionResponse;
        }


        public GbSearchApprovalResponse Goldapproval(GoldbackRequest goldbackRequest)
        {
            GbSearchApprovalResponse goldbackResponse = new GbSearchApprovalResponse();
            objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                


                //string query = "SELECT COUNT(t.loan_id) FROM goldbacktractor t WHERE t.status=0 AND t.loan_id = '"+ goldbackRequest .Loan_Id+ "'";

                //int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);



                //if (count > 0)
                //{

                    string query1 = string.Empty;
                    query1 = "select * from goldbacktractor t where t.loan_id='" + goldbackRequest.Loan_Id + "' and t.status=0 and t.reschedule_id in(select max(tt.reschedule_id) from goldbacktractor tt where tt.loan_id='" + goldbackRequest.Loan_Id + "' and t.status=0)";

                    List<ApprovalProperties> goldbackList = objDbConnectionHandler.GetRecords<ApprovalProperties>(query1, DbConnectionHandler.SQLMode.Query, null);

                    if (goldbackList.Count > 0)
                    {

                        goldbackResponse.goldbackList = goldbackList;
                        goldbackResponse.status.message = "Success";
                        goldbackResponse.status.code = APIStatus.success;
                        goldbackResponse.status.flag = ProcessStatus.success;
                    }
                else
                {
                   
                    goldbackResponse.status.message = "No data found";
                    goldbackResponse.status.code = APIStatus.failed;
                    goldbackResponse.status.flag = ProcessStatus.success;
                }
                //}
                //else
                //{


                //    string query3 = "SELECT COUNT(t.loan_id) FROM goldbacktractor t WHERE  t.status=2 AND t.loan_id = '" + goldbackRequest.Loan_Id + "'";

                //    int count3 = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);


                //    if (count3 > 0)
                //    {

                //        goldbackResponse.status.message = " Loan Id Rejected Please Request Again...! ";
                //        goldbackResponse.status.code = APIStatus.success;
                //        goldbackResponse.status.flag = ProcessStatus.failed;
                //    }

                //    else
                //    {
                //        goldbackResponse.status.message = " Loan Id not Requested ";
                //        goldbackResponse.status.code = APIStatus.success;
                //        goldbackResponse.status.flag = ProcessStatus.failed;
                //    }

                



            }

            catch (Exception ex)
            {
                goldbackResponse.status.message = ex.Message;
                goldbackResponse.status.code = APIStatus.failed;
                goldbackResponse.status.flag = ProcessStatus.failed;
            }
            return goldbackResponse;
        }




        public GoldTractorResponse GoldTractorApproval(GoldTractorRequestt goldtractorRequest)
        {
            GoldTractorResponse goldtractorResponse = new GoldTractorResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string[] str;
            decimal tenure2=0;
            decimal rate=0;

            try
            {

                string requested_by = objDbConnectionHandler.GetRecord<string>("select g.requested_by from GOLDBACKTRACTOR g where g.loan_id = '" + goldtractorRequest.Loan_Id + "'and g.status=0", DbConnectionHandler.SQLMode.Query, null);

                if (requested_by == goldtractorRequest.approved_by)
                {
                    goldtractorResponse.status.message = "Author And Maker Couldn't Be Same";
                    goldtractorResponse.status.code = APIStatus.success;
                    goldtractorResponse.status.flag = ProcessStatus.failed;
                    return goldtractorResponse;
                }

                

                    string query1 = "select count(g.loan_id) from goldbacktractor g where g.loan_id = '" + goldtractorRequest.Loan_Id + "' and g.status in(0,1)";

                    int count = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                    if (count > 0)
                    {



                      //string tenuret = objDbConnectionHandler.GetRecord<string>("SELECT COUNT(*) FROM loan_installment_dtl l WHERE l.processed_date IS NULL AND l.loan_id ='" + goldtractorRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    decimal emi = objDbConnectionHandler.GetRecord<decimal>("select lm.inst_amount from loan_parameters lm join loan_master l on lm.application_id=l.application_id where l.loan_id='" + goldtractorRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);


                    string query4 = "select * from table(Restructure_Data1(1,0,3,'" + goldtractorRequest.Loan_Id + "^3^" + emi + "^^'))";
                    List<ReschedulingProperties> reScheduleListt = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
                    if (reScheduleListt.Count() > 0)
                    {
                         str = reScheduleListt[0].OUTPUT_STRING.Split('~');
                         tenure2 = Convert.ToDecimal(str[0]);
                         rate = objDbConnectionHandler.GetRecord<decimal>("  select lm.interest_rate from loan_master lm  where lm.loan_id='" + goldtractorRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);

                    }
                            string branchid = objDbConnectionHandler.GetRecord<string>("select l.branch_id from loan_master l where l.loan_id = '" + goldtractorRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);

                            // emi = objDbConnectionHandler.GetRecord<decimal>("select lm.inst_amount from loan_parameters lm join loan_master l on lm.application_id=l.application_id where l.loan_id='"+ goldtractorRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);


                            string InputData = ""+goldtractorRequest.Loan_Id+"^3^^"+ tenure2 + "^"+ emi + "^3^^"+ goldtractorRequest.REMARKS+ "";



                            string strings;
                            DynamicParameters param1 = new DynamicParameters();
                            param1.Add("FirmID",1, DbType.Int32, ParameterDirection.Input);
                            param1.Add("BranchID",branchid, DbType.Int32, ParameterDirection.Input);
                            param1.Add("ModuleID", 1, DbType.Int32, ParameterDirection.Input);
                            param1.Add("InputData", InputData, DbType.String, ParameterDirection.Input);
                            param1.Add("UserID", goldtractorRequest.approved_by, DbType.String, ParameterDirection.Input);
                            param1.Add("tenuret", tenure2, DbType.Int32, ParameterDirection.Input);
                            param1.Add("Ratet", rate, DbType.Decimal, ParameterDirection.Input);
                            param1.Add("Chrgt", goldtractorRequest.ADDITIONAL_CHARGES, DbType.Decimal, ParameterDirection.Input);
                            param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output,1000);


                            objDbConnectionHandler.ExecuteNonQuery("RESTRUCTURING_GBT", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                            strings = param1.Get<string>("OutputMessage").ToString();
                            if (strings.Count() > 0)
                            {

                                int result = 0;

                                List<String> CMD = new List<string>();

                                CMD.Add("update goldbacktractor g set g.status = 1,g.approved_date = sysdate,g.approved_by='" + goldtractorRequest.approved_by + "',g.APPROVE_REJECT_REMARKS='" + goldtractorRequest.approved_reject_remarks + "' where g.loan_id ='" + goldtractorRequest.Loan_Id + "' and  g.reschedule_id='" + goldtractorRequest .RESCHEDULE_ID+ "' ");

                                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);



                                if (result > 0)
                                {
                                    goldtractorResponse.status.message = "Approved Successfully";
                                    goldtractorResponse.status.code = APIStatus.success;
                                    goldtractorResponse.status.flag = ProcessStatus.success;
                                }
                                else
                                {
                                    goldtractorResponse.status.message = "Requested Failed";
                                    goldtractorResponse.status.code = APIStatus.failed;
                                    goldtractorResponse.status.flag = ProcessStatus.failed;
                                }
                            }

                        
                    }
                    else
                    {

                        string query2 = "select count(g.loan_id) from goldbacktractor g where g.loan_id = '" + goldtractorRequest.Loan_Id + "' and g.status =2";

                        int count2 = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (count2 > 0)
                        {
                            goldtractorResponse.status.message = "Loan Id  is Rejected Please Request Again";
                            goldtractorResponse.status.code = APIStatus.success;
                            goldtractorResponse.status.flag = ProcessStatus.failed;
                        }
                        else
                        {
                            goldtractorResponse.status.message = "Loan Id Not Requested";
                            goldtractorResponse.status.code = APIStatus.success;
                            goldtractorResponse.status.flag = ProcessStatus.failed;

                        }


                    }
                

            }
            catch (Exception ex)
            {
                goldtractorResponse.status.message = ex.Message;
                goldtractorResponse.status.code = APIStatus.failed;
                goldtractorResponse.status.flag = ProcessStatus.failed;
            }

            return goldtractorResponse;
        }



        public GoldTractorResponse GoldTractorReject(GoldTractorRequestt goldtractorRequest)
        {
            GoldTractorResponse goldtractorResponse = new GoldTractorResponse();
            objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                string query = "select count(g.loan_id)from goldbacktractor g where g.loan_id = '" + goldtractorRequest.Loan_Id + "' and status = 0";
                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {





                    int result = 0;

                    List<String> CMD = new List<string>();

                    CMD.Add("update goldbacktractor g set g.status=2,g.APPROVE_REJECT_REMARKS='" + goldtractorRequest.approved_reject_remarks + "' where g.loan_id ='" + goldtractorRequest.Loan_Id + "' and  g.reschedule_id='" + goldtractorRequest.RESCHEDULE_ID + "'");




                    result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);


                    if (result > 0)
                    {
                        goldtractorResponse.status.message = "Rejected Successfully";
                        goldtractorResponse.status.code = APIStatus.success;
                        goldtractorResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        goldtractorResponse.status.message = "Request Failed";
                        goldtractorResponse.status.code = APIStatus.failed;
                        goldtractorResponse.status.flag = ProcessStatus.failed;
                    }

                }

                else
                {
                    string query2 = "select count(g.loan_id)from goldbacktractor g where g.loan_id = '" + goldtractorRequest.Loan_Id + "' and status = 2";
                    int count2 = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                    if (count2 > 0)
                    {
                        goldtractorResponse.status.message = "Loan Id Already Rejected..!";
                        goldtractorResponse.status.code = APIStatus.success;
                        goldtractorResponse.status.flag = ProcessStatus.failed;
                    }
                    //else
                    //{
                    //    goldtractorResponse.status.message = "Loan Id Not Approved";
                    //    goldtractorResponse.status.code = APIStatus.success;
                    //    goldtractorResponse.status.flag = ProcessStatus.failed;
                    //}

                }
            }
            catch (Exception ex)
            {
                goldtractorResponse.status.message = ex.Message;
                goldtractorResponse.status.code = APIStatus.failed;
                goldtractorResponse.status.flag = ProcessStatus.failed;
            }

            return goldtractorResponse;
        }
    



       public GoldTractorRepaymentResponse GoldTractorRepayment(GoldTractorRepaymentRequestt goldtractorrepaymentRequest)
       {
            GoldTractorRepaymentResponse goldtractorrepaymentResponse = new GoldTractorRepaymentResponse();
            objDbConnectionHandler = new DbConnectionHandler();

              try
              {

                    //string loanid = objDbConnectionHandler.GetRecord<string>("select l.loan_id from loan_master l where l.loan_id='"+ goldtractorrepaymentRequest .Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string customer_name = objDbConnectionHandler.GetRecord<string>("select l.customer_name from loan_master l where l.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    //string LoanAmt = objDbConnectionHandler.GetRecord<string>("select l.loan_amount from loan_master l where l.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string TotalTenure = objDbConnectionHandler.GetRecord<string>("select l.tenure from loan_master l where l.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string EmiAmt = objDbConnectionHandler.GetRecord<string>("select l.installment_amount from loan_installment_dtl l where l.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string MaturityDt = objDbConnectionHandler.GetRecord<string>("SELECT TO_CHAR(MAX(TO_DATE(l.due_date, 'DD/MM/YYYY')), 'DD/MM/YYYY') FROM loan_installment_dtl l WHERE l.loan_id ='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string LoanDt = objDbConnectionHandler.GetRecord<string>("select TO_CHAR(MAX(TO_DATE(l.loan_date, 'DD/MM/YYYY')), 'DD/MM/YYYY') from loan_master l where l.loan_id ='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string CrrntDt = objDbConnectionHandler.GetRecord<string>("SELECT TO_CHAR(SYSDATE, 'DD/MM/YYYY') FROM dual", DbConnectionHandler.SQLMode.Query, null);


                    string intStartDate = objDbConnectionHandler.GetRecord<string>("SELECT t.int_start_date FROM loan_parameters t JOIN loan_master a ON a.application_id = t.application_id WHERE a.loan_id='"+ goldtractorrepaymentRequest .Loan_Id+ "'", DbConnectionHandler.SQLMode.Query, null);
                    string nwdt = intStartDate.Substring(1, 10);
                    intStartDate = nwdt;
                    string tenure = objDbConnectionHandler.GetRecord<string>("SELECT COUNT(*) FROM loan_installment_dtl l WHERE l.processed_date IS NULL AND l.loan_id ='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string intrstrate = objDbConnectionHandler.GetRecord<string>("select l.interest_rate from loan_master l where l.loan_id ='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string schemeid = objDbConnectionHandler.GetRecord<string>("select l.scheme_id from loan_master l where l.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string applicationid = objDbConnectionHandler.GetRecord<string>("select l.application_id from loan_parameters l join loan_master lm  on lm.application_id=l.application_id where lm.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                    string branchid = objDbConnectionHandler.GetRecord<string>("select l.branch_id from loan_master l where l.loan_id = '" + goldtractorrepaymentRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);

                //string query1 = "select fn_settlementValuewithValueDt('" + goldtractorrepaymentRequest.Loan_Id + "',sysdate) from dual";
                //string settlementamount = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);




                //string query3 = "select * from table(Restructure_Data1('1', '173', '1','" + goldtractorrepaymentRequest.Loan_Id + "^2^" + tenure + "^null^Keep No of Balance installments same^'))";
                //List<ReschedulingProperties> reScheduleList = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query3, DbConnectionHandler.SQLMode.Query, null);
                //if (reScheduleList.Count() > 0)
                //{
                //    string[] str = reScheduleList[0].OUTPUT_STRING.Split('~');
                //    decimal tenure2 = Convert.ToDecimal(str[0]);


                //string query1 = "SELECT l.closing_balance FROM loan_installment_dtl l WHERE l.loan_id = '" + goldtractorrepaymentRequest.Loan_Id + "' AND l.processed_date = (SELECT MAX(li.processed_date) FROM loan_installment_dtl li WHERE loan_id ='" + goldtractorrepaymentRequest.Loan_Id + "')";
                //int ClosingBalance = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                //string query2 = "select sum(lc.collection_amount) from loan_collection_master lc where lc.installment_purpose='Part Prepayment-Gold Backed Scheme' and lc.loan_id='" + goldtractorrepaymentRequest.Loan_Id + "'";
                //int mmramount = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                //int settlementamount = ClosingBalance - mmramount;


                string query1 = "select sum(decode(type,'D',amount,-amount)) from loan_tran t where t.account_no=35701 and t.loan_no='"+ goldtractorrepaymentRequest .Loan_Id+ "'";
                int settlementamount = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);

               

                //string tenuredtl = "'1^' || '" + tenure + "' || '^1~*" + applicationid + "*' || '" + goldtractorrepaymentRequest.Loan_Id + "' ^ || '2^' || " + tenure + " ^ || '" + customer_name + "' ^ || " + settlementamount + " ^ || TO_DATE('" + LoanDt + "', 'MM/DD/YYYY HH24:MI:SS') ^ || " + tenure + " ^ || " + intrstrate + " ^ || SYSDATE ^ || SYSDATE ^ || " + tenure + " ^ || " + intrstrate + " ^ || " + EmiAmt + " ^ || '0^' || TO_DATE('" + MaturityDt + "', 'MM/DD/YYYY HH24:MI:SS') ^ || 'Equated Installments/Rentals' ^ || NULL ^ || NULL ^ || NULL ^ || NULL ^ || '0.00^' || NULL ^ || '785^' || 'Charge Separately^' || NULL ^ || 'Moratorium Reduction^' || '33'";
                //string tenuredtl = objDbConnectionHandler.GetRecord<string>("SELECT '1^' || '" + tenure + "' || '^1~*" + applicationid + "* || '"+ goldtractorrepaymentRequest .Loan_Id+ "'^ || '2^' || "+tenure+"^ || "+customer_name+"^ || "+ settlementamount + "^ || "+LoanDt+"^ || "+tenure+"^ || "+intrstrate+ "^ || sysdate^ || sysdate^ || "+tenure+"^ || "+intrstrate+"^ || "+EmiAmt+"^ || '0^' || "+ MaturityDt + "^ || 'Equated Installments/Rentals'^ || null^ || null^ || null^ || null^ ||  '0.00^' ||  null^ || '785^' || 'Charge Seperately^' || null^ || 'Morotorium Reduction^' ||^33  AS TENURE_DTLS FROM dual", DbConnectionHandler.SQLMode.Query, null);

                string tenuredtl = "1^" + tenure + "^1~*" + applicationid + "*" + goldtractorrepaymentRequest.Loan_Id + "^2^" + tenure + "^" + customer_name + "^" + settlementamount + "^" + LoanDt + "^" + tenure + "^" + intrstrate + "^"+ CrrntDt + "^" + CrrntDt + "^" + tenure + "^" + intrstrate + "^" + EmiAmt + "^0^" + MaturityDt + "^Equated Installments/Rentals^null^null^null^null^0.00^null^null^Charge Separately^null^Moratorium Reduction^^33";
                

                string query = "SELECT * FROM table(fn_inst_schedule_nww(" + settlementamount + "," + tenure + "," + intrstrate + ",'" + tenuredtl + "'," + schemeid + ", TO_DATE('" + intStartDate + "', 'MM/DD/YYYY')))";
                List<GoldTracterRepaymentProperties> repaymentList = objDbConnectionHandler.GetRecords<GoldTracterRepaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);    

                    if (repaymentList.Count() > 0)
                    {
                        goldtractorrepaymentResponse.repaymentList = repaymentList;
                        goldtractorrepaymentResponse.status.code = APIStatus.success;
                        goldtractorrepaymentResponse.status.message = "Success";
                        goldtractorrepaymentResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        goldtractorrepaymentResponse.status.code = APIStatus.no_Data_Found;
                        goldtractorrepaymentResponse.status.message = "No Data Found";
                        goldtractorrepaymentResponse.status.flag = ProcessStatus.failed;
                    }

                
              }
              catch (Exception ex)
              {
                    goldtractorrepaymentResponse.status.flag = ProcessStatus.failed;
                    goldtractorrepaymentResponse.status.code = APIStatus.exception;
                    goldtractorrepaymentResponse.status.message = "Internal Server Error";

              }
                return goldtractorrepaymentResponse;
       }




        public RepayResponse RepayGetdata(RepayGrequest goldtractorRequest)
        {
            RepayResponse goldtractorResponse = new RepayResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
               


                decimal tenure = objDbConnectionHandler.GetRecord<decimal>(" select lm.tenure from  loan_master lm  where lm.loan_id='" + goldtractorRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);

                //string query3 = "select * from table(Restructure_Data1('1', '173', '1','" + goldtractorRequest.Loan_Id + "^2^" + tenure + "^null^Keep No of Balance installments same^'))";
                //List<ReschedulingProperties> reScheduleList = objDbConnectionHandler.GetRecords<ReschedulingProperties>(query3, DbConnectionHandler.SQLMode.Query, null);
                //if (reScheduleList.Count() > 0)
                //{
                //    string[] str = reScheduleList[0].OUTPUT_STRING.Split('~');
                //    decimal tenure2 = Convert.ToDecimal(str[0]);
                //    goldtractorResponse.tenure = tenure2;
                    string query4 = "select c.primary_phone, c.name, c.dob, ca.house_name, ca.address_line_4, l.disbursed_amount, l.customer_irr, l.interest_rate rate, lp.adv_inst, l.loan_amount, COALESCE((SELECT CASE WHEN a.repayment_frequency = 4 THEN 'Half Yearly' WHEN a.repayment_frequency = 3 THEN 'Quarterly' ELSE 'Monthly' END FROM loan_parameters a join loan_master l on a.application_id = l.application_id WHERE l.loan_id ='" + goldtractorRequest.Loan_Id + "'), 'NULL') AS Repayment_Frequency from customer c, loan_master l, customer_address ca, loan_parameters lp where l.customer_id = c.cust_id and ca.cust_id = l.customer_id and lp.application_id = l.application_id and l.loan_id = '" + goldtractorRequest.Loan_Id + "' and ca.is_primary_address = 'Y'";
                    List<RepayProperties> repayList = objDbConnectionHandler.GetRecords<RepayProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
                    if (repayList.Count > 0)
                    {
                        goldtractorResponse.repayList = repayList;
                        goldtractorResponse.tenure = tenure;
                        goldtractorResponse.status.message = "Success";
                        goldtractorResponse.status.code = APIStatus.success;
                        goldtractorResponse.status.flag = ProcessStatus.success;

                    }

                   else
                   {
                        goldtractorResponse.status.message = "Failed ";
                        goldtractorResponse.status.code = APIStatus.success;
                        goldtractorResponse.status.flag = ProcessStatus.failed;
                   }

                
            }
            catch (Exception ex)
            {
                goldtractorResponse.status.message = ex.Message;
                goldtractorResponse.status.code = APIStatus.failed;
                goldtractorResponse.status.flag = ProcessStatus.failed;
            }

            return goldtractorResponse;
        }










        public GoldTractorResponse InstallmentConfirm(InstallmentRequest installmentrqst)
        {
            GoldTractorResponse goldbackResponse = new GoldTractorResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            int success_flag = 0;

            try
            {

                //if (installmentrqst.flag == 1)
                //{



                    //if (installmentrqst.installment_purpose == "Part Prepayment-Gold Backed Scheme")
                    //{
                    int schemeid = objDbConnectionHandler.GetRecord<int>("SELECT l.scheme_id FROM loan_master l WHERE l.loan_id='" + installmentrqst.LOAN_ID + "' and l.product_id=11", DbConnectionHandler.SQLMode.Query, null);

                    if ( schemeid == 126 || schemeid == 127 || schemeid == 128)
                    {

                        string query2 = "SELECT nvl(t.pledge_val,0)  FROM MANA0809.TBL_TW_LOAN_MST t WHERE t.loan_no='" + installmentrqst.LOAN_ID + "'";
                        decimal mmramount = objDbConnectionHandler.GetRecord<decimal>(query2, DbConnectionHandler.SQLMode.Query, null);

                        string query1 = "select nvl(sum(l.collection_amount),0) from loan_collection_master l where l.loan_id = '" + installmentrqst.LOAN_ID + "' and l.installment_purpose='Part Prepayment-Gold Backed Scheme' and l.collection_status=1";
                        decimal colamount = objDbConnectionHandler.GetRecord<decimal>(query1, DbConnectionHandler.SQLMode.Query, null);

                        decimal differ = mmramount - colamount;
                        goldbackResponse.actual_mmr = mmramount;
                        goldbackResponse.balance_mmr = differ;

                        goldbackResponse.status.message = "1";
                        goldbackResponse.status.code = APIStatus.success;
                        goldbackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {

                        goldbackResponse.status.message = "2";
                        goldbackResponse.status.code = APIStatus.failed;
                        goldbackResponse.status.flag = ProcessStatus.failed;




                    }
                //}else if(installmentrqst.flag == 2)
                //{
                //    string query1 = "select sum(l.collection_amount) from loan_collection_master l where l.loan_id = '" + installmentrqst.LOAN_ID + "' and l.installment_purpose='Part Prepayment-Gold Backed Scheme'";
                //    string colamount = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);

                //    string query2 = "SELECT t.pledge_val  FROM MANA0809.TBL_TW_LOAN_MST t WHERE t.loan_no='" + installmentrqst.LOAN_ID + "'";
                //    decimal mmramount = objDbConnectionHandler.GetRecord<decimal>(query2, DbConnectionHandler.SQLMode.Query, null);
                //    if ( installmentrqst.amount> mmramount)
                //    {
                //        goldbackResponse.status.message = "Collection Amount shouldn't exceed  MMR Amount";
                //        goldbackResponse.status.code = APIStatus.success;
                //        goldbackResponse.status.flag = ProcessStatus.failed;
                //        return goldbackResponse;

                //    }
                //    else if(installmentrqst.amount<=0)
                //    {
                //        goldbackResponse.status.message = "Collection Amount shouldn't be Zero";
                //        goldbackResponse.status.code = APIStatus.success;
                //        goldbackResponse.status.flag = ProcessStatus.failed;
                //    }
                //}
                //else if(installmentrqst.flag == 3)
                //{

                //}
                //}
                //else
                //{

                //}


            }
            catch (Exception ex)
            {
                goldbackResponse.status.message = ex.Message;
                goldbackResponse.status.code = APIStatus.failed;
                goldbackResponse.status.flag = ProcessStatus.failed;
            }
            return goldbackResponse;
        }



    }
}



