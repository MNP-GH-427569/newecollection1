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
    public class VoucherUploadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public VoucherUploadReqResponse VoucherUploadRequestManager(VoucherUploadReqRequest request)
        {
            VoucherUploadReqResponse response = new VoucherUploadReqResponse();
            List<VoucherUploadProperties> list = new List<VoucherUploadProperties>();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            string strings = string.Empty;
            decimal amount = 0;
            string type = string.Empty;
            int status_id = 1;
            //int loanCountReason             = 0
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10004 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                _CMD.Add("insert into TBL_VOUCHER_BULK_MST (EXCEL_ID,FIRM_ID,BRANCH_ID,ENTER_BY,ENTER_DATE,excel_name,status) values(" + id + "," + request.firmid + "," + request.branchid + ",'" + request.userId + "',sysdate,UPPER('" + request.excelName + "'),1)");

                string exception_remarks = null;
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_VOUCHER_BULK_MST where UPPER(trim(excel_name))=UPPER(trim('" + request.excelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }


                for (int i = 0; i < request.voucher_bulk.Count(); i++)
                {
                    
                    if (request.voucher_bulk[i].loan_id != "")
                    {
                        if (request.voucher_bulk[i].loan_id != null && request.voucher_bulk[i].loan_id != "0")
                        {
                            int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_master t where t.loan_id='" + request.voucher_bulk[i].loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (count == 0)
                            {
                                status_id = 0;
                                exception_remarks = "Loan ID not exist;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks+= "Loan ID should not be blank;";
                        }
                    }

                    if (request.voucher_bulk[i].account_no != 0)
                    {
                        int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from account_profile t where t.ACCOUNT_NO='" + request.voucher_bulk[i].account_no + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (count == 0)
                        {
                            status_id = 0;
                            exception_remarks+= "Accound number does not exist;";
                        }
                    }

                    if (request.voucher_bulk[i].SUB_ACCOUNT_NO != 0)
                    {
                        int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from subsidary_master t where t.ACCOUNT_NO='" + request.voucher_bulk[i].SUB_ACCOUNT_NO + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (count == 0)
                        {
                            status_id = 0;
                            exception_remarks += "Sub Account number does not exist;";
                        }
                    }

                    if (request.voucher_bulk[i].descr != ""|| request.voucher_bulk[i].SUB_DESC!="")
                    {
                        if (request.voucher_bulk[i].descr != null && request.voucher_bulk[i].descr != "0"|| request.voucher_bulk[i].SUB_DESC != null && request.voucher_bulk[i].SUB_DESC != "0")
                        {
                            int reasonSize = request.voucher_bulk[i].descr.Length;

                            if (reasonSize > 500)
                            {
                                status_id = 0;
                                exception_remarks += "Description character size should be less than 250;";

                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Description should not be blank;";
                        }
                    }
                    else
                    {
                        status_id = 0;
                        exception_remarks += "Description should not be blank;";
                    }

                    //if (request.voucher_bulk[i].SUB_ACCOUNT_NO != 0)
                    //{
                    //    if (request.voucher_bulk[i].SUB_AMOUNT == 0)
                    //    {
                    //        status_id = 0;
                    //        exception_remarks = "Sub Amount should not be blank";
                    //    }
                    //}


                        if (request.voucher_bulk[i].credit_amount == 0 && request.voucher_bulk[i].debit_amount == 0)
                    {
                        status_id = 0;
                        exception_remarks += "Both Amount should not be blank;";
                    }
                    else if (request.voucher_bulk[i].debit_amount != 0 && request.voucher_bulk[i].credit_amount == 0)
                    {
                        
                        amount = request.voucher_bulk[i].debit_amount;
                        type = "D";
                    }
                    else if (request.voucher_bulk[i].credit_amount != 0 && request.voucher_bulk[i].debit_amount == 0)
                    {
                        
                        amount = request.voucher_bulk[i].credit_amount;
                        type = "C";
                    }
                    else
                    {
                        status_id = 0;
                        exception_remarks += "Should only be present in credit or debit;";
                    }

                    if (request.voucher_bulk[i].value_dt == null || request.voucher_bulk[i].value_dt == "")
                    {

                        status_id = 0;
                        string des = null;

                        des = "Date should not be blank;";


                        exception_remarks += des;

                    }

                    string val_date;

                    if (request.voucher_bulk[i].value_dt != null)
                    {
                        if (request.voucher_bulk[i].value_dt != "")
                        {
                            //val_date = request.voucher_bulk[i].value_dt.ToString();

                            //DateTime parsedDateTime;
                            //if (DateTime.TryParseExact(val_date, "dd/MM/yyyy",
                            //                    CultureInfo.InvariantCulture,
                            //                    DateTimeStyles.None,
                            //                    out parsedDateTime)) ;

                            val_date = Convert.ToDateTime(request.voucher_bulk[i].value_dt).ToString("dd/MM/yyyy");

                            //val_date = parsedDateTime.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            val_date = "";
                        }

                    }
                    else
                    {
                        val_date = "";
                    }
                    //if(Convert.ToDateTime(val_date) >= System.DateTime.Now )
                    //{
                    //    status_id = 0;
                    //    exception_remarks = "Future date not allowed for value date";

                    //}

                    // int vouch_id = objDbConnectionHandler.ExecuteScalar<int>("select vouch_id  from mavef.transid_detail WHERE branch_id=0 AND firm_id=" + request.firmid + "", DbConnectionHandler.SQLMode.Query, null);
                    _CMD.Add("insert into tbl_Voucher_bulk_dtl(excel_id," +
                                                             "firm_id," +
                                                             "branch_id," +
                                                             "module_id," +
                                                             "loan_id," +
                                                             "account_no," +
                                                             "type," +
                                                             "amount," +
                                                             "pay_mode," +
                                                             "value_dt," +
                                                             "descr," +
                                                             "user_id," +
                                                             "status," +
                                                             "entered_date," +
                                                             "VOUCHE_ID," +
                                                             "EXCEPTION_REMARKS," +
                                                             "remarks,"+ "SUB_ACCOUNT_NO,"+ "SUB_DESC)" +
                                                      "values(" + id + "," +
                                                             "'" + request.firmid + "'," +
                                                             "'" + request.branchid + "'," +
                                                             "1," +
                                                             "'" + request.voucher_bulk[i].loan_id + "'," +
                                                             "'" + request.voucher_bulk[i].account_no + "'," +
                                                             "'" + type + "'," + 
                                                             "'" + amount + "'," +
                                                             "'TR'," +
                                                             "to_date('" + val_date + "','dd/MM/yyyy')," +
                                                             "'" + request.voucher_bulk[i].descr + "'," +
                                                             "'" + request.userId + "'," +
                                                             "'" + status_id + "'," +
                                                             "sysdate," +
                                                               "'" + request.voucher_bulk[i].voucher_id + "'," +
                                                             "'" + exception_remarks + "'," +
                                                             "'" + request.voucher_bulk[i].remarks + "',"+ request.voucher_bulk[i].SUB_ACCOUNT_NO+",'"+ request.voucher_bulk[i].SUB_DESC+"')");
                    exception_remarks = "";

                }
                _CMD.Add("update key_master set value=value+1 where key_id = 10004 and firm_id = 0 and branch_id = 0 and module_id = 3");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {

                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("id", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);

                    objDbConnectionHandler.ExecuteNonQuery("sp_voucher_upload", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {

                            response.success_list = objDbConnectionHandler.GetRecords<VoucherUploadProperties>("select t.loan_id, t.account_no,SUB_ACCOUNT_NO,SUB_DESC, t.type, t.amount, t.pay_mode, trunc(t.value_dt)value_dt, t.descr, t.user_id, t.narration, t.status, trunc(t.entered_date)entered_date, t.remarks, t.vouche_id, t.exception_remarks,t.SUB_ACCOUNT_NO,t.SUB_DESC,t.SUB_TYPE,SUB_AMOUNT from tbl_Voucher_bulk_dtl t where t.excel_id = " + id + " and t.status = 2", DbConnectionHandler.SQLMode.Query, null);
                            response.failed_list = objDbConnectionHandler.GetRecords<VoucherUploadProperties>("select t.loan_id, t.account_no,SUB_ACCOUNT_NO,SUB_DESC, t.type, t.amount, t.pay_mode, trunc(t.value_dt)value_dt, t.descr, t.user_id, t.narration, t.status, trunc(t.entered_date)entered_date, t.remarks, t.vouche_id, t.exception_remarks,t.SUB_ACCOUNT_NO,t.SUB_DESC,t.SUB_TYPE,SUB_AMOUNT from tbl_Voucher_bulk_dtl t where t.excel_id = " + id + " and t.status = 0", DbConnectionHandler.SQLMode.Query, null);
                            response.status.code = APIStatus.success;
                            response.status.message = custDetails[0];
                            response.status.flag = ProcessStatus.success;
                        }

                        else
                        {
                            response.failed_list = objDbConnectionHandler.GetRecords<VoucherUploadProperties>("select t.loan_id, t.account_no,SUB_ACCOUNT_NO,SUB_DESC, t.type, t.amount, t.pay_mode, trunc(t.value_dt)value_dt, t.descr, t.user_id, t.narration, t.status, trunc(t.entered_date)entered_date, t.remarks, t.vouche_id, t.exception_remarks from tbl_Voucher_bulk_dtl t where t.excel_id = " + id + " and t.status = 0", DbConnectionHandler.SQLMode.Query, null);
                            response.status.code = APIStatus.exception;
                            response.status.message = custDetails[0];
                            response.status.flag = ProcessStatus.failed;
                        }

                    }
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("VoucherUpload", request.ToString(), ex.Message.ToString(), null);
            }
            return response;

        }
    }
}
