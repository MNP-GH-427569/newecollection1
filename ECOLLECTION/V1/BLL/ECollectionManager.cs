using Dapper;
using DataAccessLibrary;
using ECOLLECTION.V1.Models.Properties;
using ECOLLECTION.V1.Models.Request;
using ECOLLECTION.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using static GlobalValues.GlobalVariables;
using System.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;
using System.Linq;
using static DataAccessLibrary.DBAccessDapperHelper;

namespace ECOLLECTION.V1.BLL
{

   // ss
    public class ECollectionManager
    {
        DBAccessDapperHelper dBAccessDapperHelper;

        public ECollectionManager()
        {
            dBAccessDapperHelper = new DBAccessDapperHelper();
        }

        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public ECollectionResponse Ecollection(ECollectionRequest ecollectionRequest)
        {
            ECollectionResponse ecollectionResponse = new ECollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                string loan_id = objDbConnectionHandler.GetRecord<string>("select m.loan_id from loan_master m where m.loan_id like '%" + ecollectionRequest.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                string Query = "SELECT count(t.loan_id) FROM loan_master t WHERE t.loan_id like '" + loan_id + "'";
                //var Parameters = new DynamicParameters();
                //Parameters.Add("LoanId", ecollectionRequest.loan_id, DbType.String, ParameterDirection.Input);
                int count1 = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);

                if (count1 > 0)
                {
                    string countQuery = "SELECT count(*) FROM loan_master t WHERE t.loan_id like '" + loan_id + "' AND loan_status = 1";
                    var countParameters = new DynamicParameters();
                    countParameters.Add("LoanId", ecollectionRequest.loan_id, DbType.String, ParameterDirection.Input);
                    int count = objDbConnectionHandler.GetRecord<int>(countQuery, DbConnectionHandler.SQLMode.Query, countParameters);

                    if (count > 0)
                    {
                        string selectQuery = "SELECT t.loan_id, t.customer_id, t.customer_name, COALESCE((SELECT NVL(SUM(DECODE(lt.type, 'D', lt.amount, -1 * lt.amount)), 0) FROM loan_tran lt WHERE lt.loan_no = t.loan_id AND lt.account_no = '35703'), 0) AS Current_Due FROM loan_master t WHERE t.loan_id like '" + loan_id + "'";
                        //var selectParameters = new DynamicParameters();
                        //selectParameters.Add("LoanId", ecollectionRequest.loan_id, DbType.String, ParameterDirection.Input);
                        List<ECollectionProperties> ecollectionList = objDbConnectionHandler.GetRecords<ECollectionProperties>(selectQuery, DbConnectionHandler.SQLMode.Query, null);

                        ecollectionResponse.ecollectionList = ecollectionList;
                        ecollectionResponse.status.message = "Success";
                        ecollectionResponse.status.code = APIStatus.success;
                        ecollectionResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        string settlementQuery = "select count(*) from loan_collectiondtl t where t.settlement_amount > 2000  and t.reason_id <>7 and t.loan_id='" + ecollectionRequest.loan_id + "'";

                        int settlementCount = objDbConnectionHandler.GetRecord<int>(settlementQuery, DbConnectionHandler.SQLMode.Query, countParameters);

                        if (settlementCount > 0)
                        {
                            //string getSettlement = "select t.settlement_amount from loan_collectiondtl t where t.loan_id = @LoanId and t.settlement_amount>2000 and t.approve_ind='Y' and t.reason_id<>7 ";
                            //var settlementParams = new DynamicParameters();
                            //settlementParams.Add("@LoanId", ecollectionRequest.loan_id, DbType.String);
                            //decimal settlementValue = objDbConnectionHandler.GetRecord<decimal>(getSettlement, DbConnectionHandler.SQLMode.Query, settlementParams);


                            //string qQuery = "insert into loan_collection_tl(loan_id, final_settlement_value, loan_date)values(@LoanId, @SettlementValue, sysdate)";
                            //var insertParameters = new DynamicParameters();

                            ////string qQuery   = " insert into loan_collection_tl(loan_id, final_settlement_value,loan_date)values(@LoanId, @SettlementValue, SYSDATE)";
                            ////var insertParameters = new DynamicParameters();
                            //insertParameters.Add("@LoanId", ecollectionRequest.loan_id, DbType.String);
                            //insertParameters.Add("@SettlementValue", settlementValue, DbType.Decimal);

                            string qQuery= "insert into loan_collection_tl(loan_id, final_settlement_value, loan_date)select t.loan_id, t.settlement_amount, sysdate from loan_collectiondtl t where t.loan_id = '" + ecollectionRequest.loan_id + "' and t.settlement_amount > 2000 and t.approve_ind = 'Y' and t.reason_id <> 7";


                            int qQueryValue = objDbConnectionHandler.ExecuteNonQuery(qQuery, DbConnectionHandler.SQLMode.Query, null);

                            if(qQueryValue > 0)
                            {
                                string selectQuery = "SELECT t.loan_id, t.customer_id, t.customer_name, COALESCE((SELECT NVL(SUM(DECODE(lt.type, 'D', lt.amount, -1 * lt.amount)), 0) FROM loan_tran lt WHERE lt.loan_no = t.loan_id AND lt.account_no = '35703'), 0) AS Current_Due FROM loan_master t WHERE t.loan_id like '" + loan_id + "'";
                                //var selectParameters = new DynamicParameters();
                                //selectParameters.Add("LoanId", ecollectionRequest.loan_id, DbType.String, ParameterDirection.Input);
                                List<ECollectionProperties> ecollectionList = objDbConnectionHandler.GetRecords<ECollectionProperties>(selectQuery, DbConnectionHandler.SQLMode.Query, null);

                                ecollectionResponse.ecollectionList = ecollectionList;
                                ecollectionResponse.status.message = "Success";
                                ecollectionResponse.status.code = APIStatus.success;
                                ecollectionResponse.status.flag = ProcessStatus.success;

                            }
                            else
                            {
                                ecollectionResponse.status.message = "Inserted not Successfully";
                                ecollectionResponse.status.code = APIStatus.failed;
                                ecollectionResponse.status.flag = ProcessStatus.failed;

                            }

                        }

                      else
                      {

                        ecollectionResponse.status.message = "Account has been closed";
                        ecollectionResponse.status.code = APIStatus.success;
                        ecollectionResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
                else
                {
                    ecollectionResponse.status.message = "Enter a valid loan id";
                    ecollectionResponse.status.code = APIStatus.success;
                    ecollectionResponse.status.flag = ProcessStatus.failed;
                }
            }

            catch (Exception ex)
            {
                ecollectionResponse.status.message = ex.Message;
                ecollectionResponse.status.code = APIStatus.failed;
                ecollectionResponse.status.flag = ProcessStatus.failed;
            }

            return ecollectionResponse;
        }

        
        public PostCollectionResponse Postcollection(PostCollectionRequest postcollectionRequest)
        {
            PostCollectionResponse postcollectionResponse = new PostCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();


            try
            {

                string countQuery = "SELECT count(*) as amount_collected FROM LOAN_COLLECTION_MASTER t JOIN PAYMENT_MODE p ON t.instrument_id = p.payment_mode_id AND p.product_id = t.product_id WHERE t.loan_id like '%:LoanId' AND t.receipt_date = :ReceiptDate";
                var countParameters = new DynamicParameters();
                countParameters.Add("LoanId", postcollectionRequest.loan_id);
                countParameters.Add("ReceiptDate", DateTime.ParseExact(postcollectionRequest.receipt_date, "dd-MM-yyyy", CultureInfo.InvariantCulture));

                int count = objDbConnectionHandler.GetRecord<int>(countQuery, DbConnectionHandler.SQLMode.Query, countParameters);

                if (count > 0)
                {
                    string query1 = "SELECT t.receipt_date, t.loan_id, t.collection_amount, t.customer_name, t.trans_id FROM LOAN_COLLECTION_MASTER t WHERE t.loan_id like '%:LoanId'";
                    var selectParameters = new DynamicParameters();
                    selectParameters.Add("LoanId", postcollectionRequest.loan_id);

                    List<ECollectionProperties> ecollectionList = objDbConnectionHandler.GetRecords<ECollectionProperties>(query1, DbConnectionHandler.SQLMode.Query, selectParameters);


                    postcollectionResponse.status.message = "Already Collected";
                    postcollectionResponse.status.code = APIStatus.success;
                    postcollectionResponse.status.flag = ProcessStatus.success;

                }

                else
                {
                    postcollectionResponse.status.message = "Not Collected";
                    postcollectionResponse.status.code = APIStatus.success;
                    postcollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                postcollectionResponse.status.message = ex.Message;
                postcollectionResponse.status.code = APIStatus.failed;
                postcollectionResponse.status.flag = ProcessStatus.failed;
            }
            return postcollectionResponse;
        }

        public InsertCollectionRespose InsertData(InsertCollectionRequest obj)
        {
            DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
            InsertCollectionRespose response = new InsertCollectionRespose();
            try
            {
                string query = "insert into tbl_acc_details(loan_id,Remitter_acc_no,Remitter_acc_name,ifsc_code,utr,txn_amnt,req_dt_time,pmode,tran_id,receipt_no,enter_date) values ('"+obj.loan_id + "','" + obj.Remitter_acc_no + "','"+obj.Remitter_acc_name + "','"+obj.ifsc_code + "','"+obj.utr + "','"+obj.txn_amnt + "',to_date('"+obj.req_dt_time + "','dd-mm-yyyy'),'"+obj.pmode + "','"+obj.tran_id + "','"+obj.receipt_no + "',sysdate)";
                int result = dbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "failed";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {

                response.status.code = APIStatus.exception;
                response.status.message = "failed";
                response.status.flag = ProcessStatus.failed;
            }
            return response;        
        }


        public LoanIdResponse getloanid (LoanIdRequest obj)
        {
            DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
            LoanIdResponse Response = new LoanIdResponse();
            try
            {
                string query = "select m.loan_id from loan_master m where m.loan_id like '%"+obj.loan_id + "'";
                string Loan_id = dbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                string query1 = "select count(m.loan_id) from loan_master m where m.loan_id like '%" + obj.loan_id + "'";
                int count = dbConnectionHandler.ExecuteScalar<int>(query1, DbConnectionHandler.SQLMode.Query, null);


                if (count == 1)
                {
                    Response.loan_id = Loan_id;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.message = "Failed";
                    Response.status.code = APIStatus.failed;
                    Response.status.flag = ProcessStatus.failed;             
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.exception;
                Response.status.message = "failed";
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }
        
        public LogResponse Log(LogRequest logRequest)
        {
            LogResponse logResponse = new LogResponse();
            string logRequestString = $"{logRequest.loan_id} || {logRequest.customer_name}";

            try
            {
                if (logRequest.status == null)
                {
                    throw new Exception("Status field is null in the logRequest object.");
                }

                string query = "INSERT INTO ecollection_log (loan_id, customer_id, customer_name, receipt_number, receipt_date, collection_amount, status, log_date,PAYMENT_DTLS) " +
                               "VALUES (:loan_id, null, :customer_name, null, TO_DATE(:receipt_date, 'DD-MM-YYYY'), :collection_amount, :status, sysdate,:PAYMENT_DTLS)";

                var selectParameters = new Dapper.DynamicParameters();
                selectParameters.Add("loan_id", logRequest.loan_id, DbType.String, ParameterDirection.Input, 30);
                selectParameters.Add("customer_name", logRequest.customer_name, DbType.String, ParameterDirection.Input, 255);
                selectParameters.Add("receipt_date", logRequest.receipt_date, DbType.String, ParameterDirection.Input, 20);
                selectParameters.Add("collection_amount", logRequest.collection_amount, DbType.String, ParameterDirection.Input, 30);
                selectParameters.Add("status", logRequest.status, DbType.String, ParameterDirection.Input, 30);

                selectParameters.Add("PAYMENT_DTLS", logRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 100);

                List<ECollectionProperties> ecollectionList = objDbConnectionHandler.GetRecords<ECollectionProperties>(query, DbConnectionHandler.SQLMode.Query, selectParameters);

                logResponse.status.message = "Success";
                logResponse.status.code = APIStatus.success;
                logResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                logResponse.status.message = ex.Message;
                logResponse.status.code = APIStatus.failed;
                logResponse.status.flag = ProcessStatus.failed;


                Console.WriteLine($"Error in Log with request: {logRequestString}. Error: {ex.Message}. Stack Trace: {ex.StackTrace}");
            }

            return logResponse;
        }
        
        public InsertTokenResponse InsertToken(InsertTokenRequest obj)
        {
            DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
            InsertTokenResponse Response=new InsertTokenResponse();
            try
            {
                string query = "insert into tbl_token_updation(token_id, request, enter_date) values ('" + obj.token_id+"','Auto Updation',sysdate)";
                int result = dbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "failed";
                    Response.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex) 
            {

                Response.status.code = APIStatus.exception;
                Response.status.message = "failed";
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }
        public Post1Response Post1(Post1Request post1Request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            Post1Response post1Response = new Post1Response();
            CollectionRequest2 cl = new CollectionRequest2();


            try
            {

                string query = "SELECT count(*) FROM LOAN_COLLECTION_MASTER t WHERE t.receipt_number = '"+ post1Request.receipt_no + "' and t.loan_id like '%"+ post1Request.loan_id + "' and t.collection_amount ='"+ post1Request.Txn_amnt + "' and trunc(t.receipt_date)=to_date('" + post1Request.Req_dt_time + "' ,'dd-MM-yyyy') ";
                int count = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);

                string query11 = "select count(*) from loan_collection_master m where m.instrument_reference_no = '" + post1Request.UTR + "' and m.loan_id like '%" + post1Request.loan_id + "'";
                int count1=objDbConnectionHandler.ExecuteScalar<int>(query11,DbConnectionHandler.SQLMode.Query, null);   

                if (count > 0 || count1 > 0)
                {
                    post1Response.status.message = "Duplicate entry";
                    post1Response.status.code = APIStatus.failed;
                    post1Response.status.flag = ProcessStatus.failed;
                    if (count1 > 0) { post1Response.duplicate_count = count1; }
                    else if (count > 0) { post1Response.duplicate_count = count; }
                    

                    return post1Response;
                }

                else
                {

                    OracleDynamicParameters parm_coll = new OracleDynamicParameters();
                    DateTime sysdate = DateTime.Today;
                    string formattedSysdate = sysdate.ToString("dd-MM-yyyy");
                    post1Response.formattedSysdate = formattedSysdate.ToString();

                    parm_coll.Add("Pmode", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2, ParameterDirection.Input, post1Request.Pmode, 30);
                    string query1 = "select p.payment_mode_id from payment_mode p  where UPPER(p.payment_mode) LIKE UPPER('%NEFT%') AND p.product_id =43 ";

                    var paymode = dBAccessDapperHelper.ExecuteReaderwithOracleDynamicParameters(query1, SQLMode.Query, null);
                    parm_coll = new OracleDynamicParameters();

                    parm_coll.Add("Pmode", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2, ParameterDirection.Input, post1Request.Pmode, 30);

                    query = "select p.ledger_id from payment_mode p where UPPER(p.payment_mode) LIKE UPPER('%NEFT%') AND p.product_id =43";

                    var ledger_id = dBAccessDapperHelper.ExecuteReaderwithOracleDynamicParameters(query, SQLMode.Query, parm_coll);


                    parm_coll = new OracleDynamicParameters();

                    parm_coll.Add("ledgerid", Oracle.ManagedDataAccess.Client.OracleDbType.Int32, ParameterDirection.Input, ledger_id.Rows[0][0], 30);

                    query = "SELECT t.account_no FROM subsidary_master t WHERE parent_acc =:ledgerid AND branch_id = 0 AND firm_id = 1 AND status_id = 1 AND LOWER(account_name) LIKE LOWER('%920020037321638%') ORDER BY account_no";

                    var subledger_id = dBAccessDapperHelper.ExecuteReaderwithOracleDynamicParameters(query, SQLMode.Query, parm_coll);

                    post1Response.paymode = paymode.Rows[0][0].ToString();
                    post1Response.ledger_id = ledger_id.Rows[0][0].ToString();
                    post1Response.subledger_id = subledger_id.Rows[0][0].ToString();

                    string Query = "select count(*) from loan_collection_master where instrument_reference_no = '" + post1Request.UTR + "' and receipt_number ='" + post1Request.receipt_no + "'";

                    int instrument_reference_no = objDbConnectionHandler.ExecuteScalar<int>(Query, DbConnectionHandler.SQLMode.Query, null);

                    post1Response.duplicate_count = instrument_reference_no;
                    //if (post1Response.duplicate_count > 1)
                    //{
                    //    post1Response.status.message = "Duplicate Entry";
                    //    post1Response.status.code = APIStatus.failed;
                    //    post1Response.status.flag = ProcessStatus.failed;
                    //}
                    //else
                    //{
                        post1Response.status.message = "Success";
                        post1Response.status.code = APIStatus.success;
                        post1Response.status.flag = ProcessStatus.success;
                    //}

                }
            }
            catch (Exception ex)
            {
                post1Response.status.message = ex.Message;
                post1Response.status.code = APIStatus.failed;
                post1Response.status.flag = ProcessStatus.failed;
            }

            return post1Response;
        }

        //public Post2Response Post2(Post2Request post2Request)
        //{
        //    DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        //    Post2Response post2Response = new Post2Response();

        //    try
        //    {

        //    }

        //    catch (Exception ex)
        //    {
        //        post2Response.status.message = ex.Message;
        //        post2Response.status.code = APIStatus.failed;
        //        post2Response.status.flag = ProcessStatus.failed;
        //    }

        //    return post2Response;
        //}
        

        public ReinitiateResponse Reinitiate()
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            ReinitiateResponse reinitiateResponse = new ReinitiateResponse();

            try
            {
                string query = "SELECT * FROM ECOLLECTION_LOG WHERE status = 'Failed'";
                List<ReinitiateProperties> reinitiateList = objDbConnectionHandler.GetRecords<ReinitiateProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                foreach (var failedCase in reinitiateList)
                {
                    string query1 = "SELECT COUNT(*) FROM loan_collection_master WHERE loan_id like '%:LoanId' AND collection_amount = :CollectionAmt  ";

                    var parameters = new DynamicParameters();
                    parameters.Add(":CustId", "0", DbType.String, ParameterDirection.Input, 35);

                    parameters.Add(":LoanId", failedCase.loan_id, DbType.String, ParameterDirection.Input, 35);
                    parameters.Add(":CollectionAmt", failedCase.collection_amount, DbType.Int32, ParameterDirection.Input, 40);
                    parameters.Add(":PaymentDtls", failedCase.payment_dtls, DbType.String, ParameterDirection.Input, 500);

                    parameters.Add(":OutputMessage", null, DbType.String, ParameterDirection.Output, 100);

                    int count = objDbConnectionHandler.ExecuteScalar<int>(query1, DbConnectionHandler.SQLMode.Query, parameters);

                    if (count > 0)
                    {
                        reinitiateResponse.status.code = APIStatus.success;
                        reinitiateResponse.status.message = "Collection exists";
                        reinitiateResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {


                        objDbConnectionHandler.ExecuteNonQuery("SP_LOAN_COLLECTIONDTL", DbConnectionHandler.SQLMode.StoredProcedure, parameters);
                        string s1 = parameters.Get<string>("OutputMessage").ToString();
                        reinitiateResponse.status.code = APIStatus.failed;
                        reinitiateResponse.status.message = "Reinitiated Successfully";
                        reinitiateResponse.status.flag = ProcessStatus.failed;
                        string updateQuery = "update ecollection_log set status = 'Success' where loan_id like '%:LoanId' and collection_amount = :CollectionAmt";
                        var updateParameters = new DynamicParameters();
                        updateParameters.Add(":LoanId", failedCase.loan_id, DbType.String, ParameterDirection.Input, 35);
                        updateParameters.Add(":CollectionAmt", failedCase.collection_amount, DbType.String, ParameterDirection.Input, 35);


                        objDbConnectionHandler.ExecuteNonQuery(updateQuery, DbConnectionHandler.SQLMode.Query, updateParameters);

                    }



                }
            }
            catch (Exception ex)
            {
                reinitiateResponse.status.message = ex.Message;
                reinitiateResponse.status.code = APIStatus.failed;
                reinitiateResponse.status.flag = ProcessStatus.failed;
            }

            return reinitiateResponse;
        }
        
    }
}