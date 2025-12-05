using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class ExpenseEntryManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ExpenseEntryResponse ExpenseEntry(ExpenseEntryRequest request)
        {
            ExpenseEntryResponse response = new ExpenseEntryResponse();

            List<string> cmd = new List<string>();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            string trans_date = string.Empty; /*= Convert.ToDateTime(request.ExpenseEntry[i].trans_date).ToString("dd/MM/yyyy"); */
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1003 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                _CMD.Add("insert into TBL_EXPENSE_ENTRY_MST (EXCEL_ID,FIRM_ID,BRANCH_ID,ENTER_BY,ENTER_DATE,excel_name) values(" + id + "," + request.firmId + "," + request.branchId + ",'" + request.userId + "',sysdate,UPPER('" + request.excelName + "'))");

                string exception_remarks = null;
                string ex1 = null;
                string ex2 = null;
                string ex3 = null;
                string ex4 = null;
                string ex5 = null;
                string ex6 = null;
                string ex7 = null;
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_EXPENSE_ENTRY_MST where UPPER(trim(excel_name))=UPPER(trim('" + request.excelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }

                for (int i = 0; i < request.ExpenseEntry.Count(); i++)
                {

                    //int statusid = objDbConnectionHandler.ExecuteScalar<int>("select m.loan_status from  loan_master m where  m.loan_id='" + request.ExpenseEntry[i].loanId + "'", DbConnectionHandler.SQLMode.Query, null);
                    //if (statusid == 0)
                    //{
                        int status_id = 1;

                   
                    if (request.ExpenseEntry[i].description != "" || request.ExpenseEntry[i].description != "0")
                    {
                            if (request.ExpenseEntry[i].description != null)
                            {
                                int bussinesspartnerSize = request.ExpenseEntry[i].description.Length;
                                if (bussinesspartnerSize > 100)
                                {
                                    //loanCountBussinesspartner = 1;
                                    //loanDataBussinesspartner = loanDataBussinesspartner + " , " + request.chargeBulk[i].loanId;
                                    status_id = 0;
                                    ex1="DESCRIPTION character size should be less than 100";

                                }

                            }
                            else
                            {
                                status_id = 0;
                                ex1="DESCRIPTION should not be blank";
                            }
                    }
                        else
                        {
                            status_id = 0;
                        ex1="DESCRIPTION should not be blank";
                        }

                    if (request.ExpenseEntry[i].main_account == "" || request.ExpenseEntry[i].main_account ==null )
                    {
                        status_id = 0;
                        ex2="Main Account should not be blank";
                    }
                    if (request.ExpenseEntry[i].account_name == "" || request.ExpenseEntry[i].account_name == null)
                    {
                        status_id = 0;
                        ex3="Account Name should not be blank";
                    }
                    if (request.ExpenseEntry[i].sub_account != "" || request.ExpenseEntry[i].sub_account != null)
                    {
                       int sts= objDbConnectionHandler.ExecuteScalar<int>("select t.loan_status from loan_master t where t.loan_id='" + request.ExpenseEntry[i].sub_account + "'",DbConnectionHandler.SQLMode.Query,null);
                        if(sts!=0)
                        {
                            status_id = 0;
                            ex4="Invalid Loan Id";
                        }

                    }
                    else
                    {
                        status_id = 0;
                        ex4="Sub Account should not be blank";
                    }

                    
                    if (request.ExpenseEntry[i].trans_date == null || request.ExpenseEntry[i].trans_date == "" || (request.ExpenseEntry[i].debit == 0 && request.ExpenseEntry[i].credit == 0) )
                        {

                            status_id = 0;
                            string des = null;
                            if (request.ExpenseEntry[i].trans_date == null || request.ExpenseEntry[i].trans_date == "")
                            {
                                ex5="Date should not be blank ";
                            }
                            if (request.ExpenseEntry[i].debit == 0 && request.ExpenseEntry[i].credit == 0)
                            {
                            ex6="Amount should not be blank ";
                            }
                            //if ((request.ExpenseEntry[i].trans_date == null || request.ExpenseEntry[i].trans_date == "") && request.ExpenseEntry[i].debit == 0 && request.ExpenseEntry[i].credit == 0)
                            //{
                            //ex7="Date and Amount should not be blank ";
                            //}
                            //if(exception_remarks=="" || exception_remarks==null)
                            //{
                            //  exception_remarks = des;
                            //}
                            //else
                            //{
                            //  exception_remarks = exception_remarks + des;
                            //}

                    }


                        if (request.ExpenseEntry[i].trans_date != null)
                        {
                            if (request.ExpenseEntry[i].trans_date != "")
                            {
                            trans_date = request.ExpenseEntry[i].trans_date.ToString();

                            //DateTime parsedDateTime;

                            //if (DateTime.TryParseExact(trans_date, "dd/MM/yyyy",
                            //                    CultureInfo.InvariantCulture,
                            //                    DateTimeStyles.None,
                            //                    out parsedDateTime)) ;


                            //trans_date = parsedDateTime.ToString("dd/MM/yyyy");
                            }
                            

                        }
                        if(request.ExpenseEntry[i].segment_id==null || request.ExpenseEntry[i].segment_id=="")
                        {

                        string segment_id = objDbConnectionHandler.GetRecord<string>("select p.product_code from product_master p, loan_master t where t.loan_id = '" + request.ExpenseEntry[i].sub_account + "' and p.product_id = t.product_id", DbConnectionHandler.SQLMode.Query, null);
                        request.ExpenseEntry[i].segment_id = segment_id;
                        }
                    exception_remarks = ex1 + "||" + ex2 + "||" + "||" + ex3 + "||" + ex4 + "||" + ex5 + "||" + ex6 /*+ "||" + ex7*/;


                       _CMD.Add("insert into TBL_EXPENSE_ENTRY_DTL(EXCEL_ID," +
                                                                 "firm_id," +
                                                                 "branch_id," +
                                                                 "branch_name," +
                                                                 "main_account," +
                                                                 "account_name," +
                                                                 "sub_account," +
                                                                 "debit," +
                                                                 "credit," +
                                                                 "description," +
                                                                 "enter_by," +
                                                                 "enter_date," +
                                                                 "trans_date," +
                                                                 "Reference_Id," +
                                                                 "segment_id," +
                                                                 "expense_type,"+
                                                                 "expense_name,"+
                                                                 "payment_party_name,"+
                                                                 "STATUS_ID," +
                                                                 "EXCEPTION_REMARKS)" +
                                                          "values(" + id + "," +
                                                                 "" + request.firmId + "," +
                                                                 "'" + request.ExpenseEntry[i].branchId + "'," +
                                                                 "'" + request.ExpenseEntry[i].branch_name + "'," +
                                                                 "'" + request.ExpenseEntry[i].main_account + "'," +
                                                                 "'" + request.ExpenseEntry[i].account_name + "'," +
                                                                 "'" + request.ExpenseEntry[i].sub_account + "'," +
                                                                 "'" + request.ExpenseEntry[i].debit + "'," +
                                                                 "'" + request.ExpenseEntry[i].credit + "'," +
                                                                 "'" + request.ExpenseEntry[i].description + "'," +
                                                                 "'" + request.userId + "'," +
                                                                 "sysdate," +
                                                                 "to_date('" + trans_date + "','dd-mm-yyyy')," +
                                                                 "'" + request.ExpenseEntry[i].reference_id + "'," +
                                                                 "'" + request.ExpenseEntry[i].segment_id + "'," +
                                                                 "'" + request.ExpenseEntry[i].expense_type+ "'," +
                                                                 "'" + request.ExpenseEntry[i].expense_name + "'," +
                                                                 "'" + request.ExpenseEntry[i].payment_party_name + "'," +
                                                                 "'" + status_id + "'," +
                                                                 "'" + exception_remarks + "'" +
                                                            ")");
                        exception_remarks = "";
                    trans_date = "";
                    

                    //}
                    //else
                    //{
                    //    //Eresponse<ExpenseEntryResponse> res = new Eresponse<ExpenseEntryResponse>();
                    //    cmd.Add(request.ExpenseEntry[i].loanId);
                    //    response.status.code = APIStatus.success;
                    //    response.status.flag = ProcessStatus.success;
                    //}

                    //response.output_message = cmd;                    


                }
                _CMD.Add("update key_master set value=value+1 where key_id = 1003 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result>0)
                {
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("id", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("outputmessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("sp_ClosedLoan_Expense_Entry", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("outputmessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            List<ExpenseEntryProperties> expenseEntryProperties = objDbConnectionHandler.GetRecords<ExpenseEntryProperties>("select t.excel_id,t.firm_id,t.voucher_id,t.branch_id,t.branch_name,t.main_account,t.account_name,t.sub_account,t.debit,t.credit,t.description,t.enter_by,t.enter_date,t.trans_date,t.reference_id,t.segment_id,t.expense_type,t.expense_name,t.payment_party_name,t.status_id,t.exception_remarks from tbl_expense_entry_dtl t where t.excel_id=" + id, DbConnectionHandler.SQLMode.Query, null);
                            // response.outputMessage = strings;
                            response.expenseProperties = expenseEntryProperties;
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
                //if (result > 0)
                //{


                //    string strings;
                //    DynamicParameters param1 = new DynamicParameters();
                //    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                //    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                //    objDbConnectionHandler.ExecuteNonQuery("Sp_charge_bulk_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                //    strings = param1.Get<string>("OutputMessage").ToString();

                //    if (strings != "-1")
                //    {
                //        string[] custDetails = strings.Split('^');
                //        if (custDetails[1] == "1")
                //        {
                //            List<ExpenseEntryProperties> expenseProperties = objDbConnectionHandler.GetRecords<ExpenseEntryProperties>("select    	EXCEL_ID,	FIRM_ID,	BRANCH_ID	,CUST_ID,	LOAN_ID,	ACCOUNT_NO,	ACCOUNT_TYPE,	COLLECTION_AMOUNT,	ENTER_BY,	ENTER_DATE,	RECORD_NUMBER	,BUSINESS_PARTNER,	REC_PAY_CHARGECODE,	REC_PAY_AMT	,REC_PAY_DATE,	REMARK,EXCEPTION_REMARKS	as REASON,	STATUS_ID	 from TBL_CHARGE_BULK_DTL where EXCEL_ID=" + id, DbConnectionHandler.SQLMode.Query, null);
                //            // response.outputMessage = strings;
                //            response.expenseProperties = expenseProperties;
                //            response.status.code = APIStatus.success;
                //            response.status.message = "Success";
                //            response.status.flag = ProcessStatus.success;
                //        }

                //        else
                //        {

                //            response.status.code = APIStatus.exception;
                //            response.status.message = custDetails[0];
                //            response.status.flag = ProcessStatus.failed;
                //        }
                //    }
                //}

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ExpenseEntry/ExpenseEntryPost", request.ToString(), ex.Message.ToString(), null);

            }
            return response;

        }
    }
}
