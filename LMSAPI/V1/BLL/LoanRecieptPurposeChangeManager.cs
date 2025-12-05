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
    public class LoanRecieptPurposeChangeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public LoanRecieptPurposeChangeResponse LoanRecieptPurposeChange(LoanRecieptPurposeChangeRequest request)
        {
            LoanRecieptPurposeChangeResponse Response = new LoanRecieptPurposeChangeResponse();

            try
            {

                if (request.flag == 1)
                {
                    string query = "select t.loan_id, t.customer_name, l.collection_amount, case when l.collection_status = 0 then 'Bounced' when l.collection_status = 1 then 'Cleared' when l.collection_status = 2 then 'Unrealized' end collection_status, l.receipt_date collection_date,l.installment_purpose purpose from loan_master t join loan_collection_master l on t.loan_id = l.loan_id where l.collection_id ='" + request.collection_id + "' and t.loan_status =1";
                    Response.LoanRecieptList = objDbConnectionHandler.GetRecords<LoanRecieptPurposeChangeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (Response.LoanRecieptList == null || Response.LoanRecieptList.Count == 0)
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No Data Found";
                        
                    }
                    else
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                    }
                }
                if (request.flag == 2)
                {
                    string Query = "select t.loan_id, t.customer_name, l.collection_amount, case when l.collection_status = 0 then 'Bounced' when l.collection_status = 1 then 'Cleared' when l.collection_status = 2 then 'Unrealized' end collection_status, l.receipt_date collection_date,l.installment_purpose purpose from loan_master t join loan_collection_master l on t.loan_id = l.loan_id where l.trans_id ='" + request.trans_id + "' and t.loan_status =1";
                    Response.LoanRecieptList = objDbConnectionHandler.GetRecords<LoanRecieptPurposeChangeProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                    if (Response.LoanRecieptList == null || Response.LoanRecieptList.Count == 0)
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No Data Found";

                    }
                    else
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                    }
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
            }
            return Response;
        }

        public PurposeUpdateResponse PurposeUpdate(PurposeUpdateRequest request)
        {
            PurposeUpdateResponse Response = new PurposeUpdateResponse();

            try
            {
                if (request.flag == 1)
                {
                    string Query = "insert into loan_collection_master_his (select * from loan_collection_master t where t.collection_id ='"+request.collection_id+"')";
                    int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);

                    string query = "update loan_collection_master t set t.installment_purpose='" + request.purpose + "' where t.collection_id='" + request.collection_id + "'";
                    int cnt = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    Response.status.flag = ProcessStatus.success;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                }

                if (request.flag == 2)
                {
                    string Query = "insert into loan_collection_master_his (select * from loan_collection_master t where t.trans_id ='" + request.trans_id + "')";
                    int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);

                    string query = "update loan_collection_master t set t.installment_purpose='" + request.purpose + "' where t.trans_id='" + request.trans_id + "'";
                    int cnt = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    Response.status.flag = ProcessStatus.success;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PurposeUpdate", request.ToString(), ex.Message, null);

            }
            return Response;
        }


        public LoanRecieptInsertResponse LoanRecieptInsert(LoanRecieptInsertRequest request)
        {
            LoanRecieptInsertResponse Response = new LoanRecieptInsertResponse();

            try
            {
                string Query1 = "select COUNT(*) FROM tbl_loan_reciept T WHERE T.LOAN_ID='" + request.loan_id + "'";
                int count = objDbConnectionHandler.GetRecord<int>(Query1, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {

                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Reason Already Changed/Requested";
                    return Response;

                }
                if (request.flag == 1)
                {
                    string Query = "insert into tbl_loan_reciept (collection_id , loan_id , customer_name , collection_amount , reciept_status , collection_date , purpose,remark,enter_by,enter_name,enter_date,status) values ('" + request.collection_id + "','" + request.loan_id + "','" + request.customer_name + "','" + request.collection_amount + "','" + request.reciept_status + "',to_date('" + request.collection_date + "','dd-mm-yyyy'),'" + request.purpose + "','"+request.remark+ "','" + request.enter_by + "','" + request.enter_name + "',sysdate,1)";
                    int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);
                    Response.status.flag = ProcessStatus.success;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                }

                if (request.flag == 2)
                {
                    string Query = "insert into tbl_loan_reciept (trans_id , loan_id , customer_name , collection_amount , reciept_status , collection_date , purpose,remark,enter_by,enter_name,enter_date,status) values ('" + request.trans_id + "','" + request.loan_id + "','" + request.customer_name + "','" + request.collection_amount + "','" + request.reciept_status + "',to_date('" + request.collection_date + "','dd-mm-yyyy'),'" + request.purpose + "','" + request.remark + "','" + request.enter_by + "','" + request.enter_name + "',sysdate,1)";
                    int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);
                    Response.status.flag = ProcessStatus.success;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanRecieptInsert", request.ToString(), ex.Message, null);

            }
            return Response;
        }


        public GetLoanRecieptResponse GetLoanReciept(GetLoanRecieptRequest request)
        {
            GetLoanRecieptResponse Response = new GetLoanRecieptResponse();

            try
            {
                if (request.flag == 1)
                {
                    string Query = "select t.loan_id,t.customer_name,t.collection_amount,t.reciept_status,t.collection_date,t.purpose,t.remark,t.enter_by,l.installment_purpose,t.enter_name,t.enter_date from tbl_loan_reciept t join loan_collection_master l on t.loan_id = l.loan_id where l.collection_id='" + request.collection_id + "' and t.status=1";
                    Response.GetLoanRecieptList = objDbConnectionHandler.GetRecords<GetLoanRecieptProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                    if (Response.GetLoanRecieptList == null || Response.GetLoanRecieptList.Count == 0)
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No Data Found";
                    }
                    else
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";

                    }
                }
                if (request.flag == 2)
                {
                    string Query1 = "select t.loan_id,t.customer_name,t.collection_amount,t.reciept_status,t.collection_date,t.purpose,t.remark,t.enter_by,l.installment_purpose,t.enter_name,t.enter_date from tbl_loan_reciept t join loan_collection_master l on t.loan_id = l.loan_id where l.trans_id='" + request.trans_id + "' and t.status=1";
                    Response.GetLoanRecieptList = objDbConnectionHandler.GetRecords<GetLoanRecieptProperties>(Query1, DbConnectionHandler.SQLMode.Query, null);
                    if (Response.GetLoanRecieptList == null || Response.GetLoanRecieptList.Count == 0)
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No Data Found";
                    }
                    else
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";

                    }
                }

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }

        public LoanRecieptDropdownResponse LoanRecieptDropdown(LoanRecieptDropdownRequest request)
        {
            LoanRecieptDropdownResponse Response = new LoanRecieptDropdownResponse();

            try
            {
                string Query1 = "select t.reason from loan_reciept_reason t where t.status = 1";
                Response.LoanRecieptDropdownList = objDbConnectionHandler.GetRecords<LoanRecieptDropdownProperties>(Query1, DbConnectionHandler.SQLMode.Query, null);
                Response.status.flag = ProcessStatus.success;
                Response.status.code = APIStatus.success;
                Response.status.message = "Success";

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";

            }
            return Response;
        }

        public ConfirmResponse Confirm(ConfirmRequest request)
        {
            ConfirmResponse Response = new ConfirmResponse();

            try
            {
                string requested_by = objDbConnectionHandler.GetRecord<string>("select g.enter_by from tbl_loan_reciept g where g.collection_id = '" + request.collection_id + "'and g.status=1", DbConnectionHandler.SQLMode.Query, null);

                if (requested_by == request.approved_by)
                {
                    Response.status.message = "Author And Maker Couldn't Be Same";
                    Response.status.code = APIStatus.success;
                    Response.status.flag = ProcessStatus.failed;
                    return Response;
                }
                if (request.flag == 1)
                {
                    if (request.aprst == 1)
                    {
                        string Query = "insert into loan_collection_master_his (select * from loan_collection_master t where t.collection_id ='" + request.collection_id + "')";
                        int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);

                        string query = "update loan_collection_master t set t.installment_purpose='" + request.purpose + "' where t.collection_id='" + request.collection_id + "'";
                        int cnt = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);


                        string query1 = " update tbl_loan_reciept t set t.approved_by = '" + request.approved_by + "' ,t.approved_name = '" + request.approved_name + "' ,t.approved_date = sysdate,t.status=2, t.approved_remark = '" + request.approved_remark + "' where t.collection_id ='" + request.collection_id + "'";
                        int result1 = objDbConnectionHandler.ExecuteNonQuery(query1, DbConnectionHandler.SQLMode.Query, null);

                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                    }
                    else
                    {
                        string query1 = " update tbl_loan_reciept t set t.approved_by = '" + request.approved_by + "' ,t.approved_name = '" + request.approved_name + "' ,t.approved_date = sysdate,t.status=3, t.approved_remark = '" + request.approved_remark + "' where t.collection_id ='" + request.collection_id + "'";
                        int result1 = objDbConnectionHandler.ExecuteNonQuery(query1, DbConnectionHandler.SQLMode.Query, null);

                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                    }
                }

                if (request.flag == 2)
                {
                    if (request.aprst == 1)
                    {
                        string Query = "insert into loan_collection_master_his (select * from loan_collection_master t where t.TRANS_ID ='" + request.trans_id + "')";
                        int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);

                        string query = "update loan_collection_master t set t.installment_purpose='" + request.purpose + "' where t.TRANS_ID='" + request.trans_id + "'";
                        int cnt = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);


                        string query1 = " update tbl_loan_reciept t set t.approved_by = '" + request.approved_by + "' ,t.approved_name = '" + request.approved_name + "' ,t.approved_date = sysdate,t.status=2, t.approved_remark = '" + request.approved_remark + "' where t.trans_id ='" + request.trans_id + "'";
                        int result1 = objDbConnectionHandler.ExecuteNonQuery(query1, DbConnectionHandler.SQLMode.Query, null);

                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                    }
                    else
                    {
                        string query1 = " update tbl_loan_reciept t set t.approved_by = '" + request.approved_by + "' ,t.approved_name = '" + request.approved_name + "' ,t.approved_date = sysdate,t.status=3, t.approved_remark = '" + request.approved_remark + "' where t.trans_id ='" + request.trans_id + "'";
                        int result1 = objDbConnectionHandler.ExecuteNonQuery(query1, DbConnectionHandler.SQLMode.Query, null);

                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                    }
                }
            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Collection Confirm", request.ToString(), ex.Message, null);

            }
            return Response;

        }
    }
}
