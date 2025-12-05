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
    public class CollectionReversalBulkUploadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CollectionReversalBulkUploadResponse CollectionReversalBulkUpload(CollectionRevBulkUploadRequest request)
        {
            CollectionReversalBulkUploadResponse response = new CollectionReversalBulkUploadResponse();
            List<string> _CMD = new List<string>();
            try
            {

                int cnt1 = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_COLLECTION_REV_BULK_DTL where UPPER(trim(excel_name))=UPPER(trim('" + request.ExcelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt1 > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                for (int i = 0; i < request.CollectionReversalBulk.Count(); i++)
                {

                    string TransactionValueDate = request.CollectionReversalBulk[i].TransactionValueDate;
                    string DepositDate = request.CollectionReversalBulk[i].DepositDate;
                    string BounceCancelDate = request.CollectionReversalBulk[i].BounceCancelDate;
                    int status_id = 1;
                    string exception_remarks = "";

                    //string qry_check = "select count(*) from TBL_COLLECTION_REV_BULK_DTL " +
                    //                   "where LOAN_ID = '" + request.CollectionReversalBulk[i].LoanId + "' " +
                    //                   "and COLLECTION_AMOUNT = " + request.CollectionReversalBulk[i].CollectionAmt + " " +
                    //                   "and INSTRUMENT_REF_NO = '" + request.CollectionReversalBulk[i].InstrumentReferenceNo + "'";
                    //int check_count = objDbConnectionHandler.ExecuteScalar<int>(qry_check, DbConnectionHandler.SQLMode.Query, null);

                    //if (check_count > 0)
                    //{
                    //    status_id = 0;
                    //    exception_remarks = "Already collected data";
                    //}


                    if (request.CollectionReversalBulk[i].TransactionValueDate == null || request.CollectionReversalBulk[i].CollectionAmt == 0)
                    {
                        status_id = 0;
                        string des = null;
                        if (request.CollectionReversalBulk[i].TransactionValueDate == null)
                        {
                            des = "Date should not be blank ";
                        }
                        if (request.CollectionReversalBulk[i].CollectionAmt == 0)
                        {
                            des = "Amount should not be blank ";
                        }
                        if (request.CollectionReversalBulk[i].TransactionValueDate == null && request.CollectionReversalBulk[i].CollectionAmt == 0)
                        {
                            des = "Date and Amount should not be blank ";
                        }
                        exception_remarks = des;
                    }
                    _CMD.Add("insert into TBL_COLLECTION_REV_BULK_DTL(excel_id " +
                                                                     " ,firm_id                   " +
                                                                     " ,branch_id                 " +
                                                                     " ,record_number             " +
                                                                     " ,loan_id                   " +
                                                                     " ,TRANS_ID                  " +
                                                                     " ,loan_account_no           " +
                                                                     " ,receipt_no                " +
                                                                     " ,instrument_ref_no         " +
                                                                     " ,payment_mode              " +
                                                                     " ,transaction_date          " +
                                                                     " ,depositdate               " +
                                                                     " ,collection_amount         " +
                                                                     " ,receipt_purpose           " +
                                                                     " ,bounce_cancel_reason      " +
                                                                     " ,bounce_cancel_date        " +
                                                                     " ,deposit_acct_no           " +
                                                                     " ,remark                    " +
                                                                     " ,status                    " +
                                                                     " ,enter_by                  " +
                                                                     " ,enter_date                " +
                                                                     " ,excel_name                " +
                                                                     " ,STATUS_ID                 " +
                                                                     " ,STATUS_ID_REMARKS        )" +
                                                            "values(" + id + ",'" +
                                                                      request.FIRM_ID + "','" +
                                                                      request.BRANCH_ID + "','" +
                                                                      request.CollectionReversalBulk[i].RecordNo + "','" +
                                                                      request.CollectionReversalBulk[i].LoanId + "','" +
                                                                      request.CollectionReversalBulk[i].TransId + "','" +
                                                                      request.CollectionReversalBulk[i].LoanAcctNo + "','" +
                                                                      request.CollectionReversalBulk[i].ReceiptNo + "','" +
                                                                      request.CollectionReversalBulk[i].InstrumentReferenceNo + "','" +
                                                                      request.CollectionReversalBulk[i].PaymentMode + "',sysdate,to_date('" +
                                                                      DepositDate + "','dd/MM/yyyy'),'" +
                                                                      request.CollectionReversalBulk[i].CollectionAmt + "','" +
                                                                      request.CollectionReversalBulk[i].ReceiptPurpose + "','" +
                                                                      request.CollectionReversalBulk[i].BounceCancelReason + "',to_date('" +
                                                                      BounceCancelDate + "','dd/MM/yyyy'),'" +
                                                                      request.CollectionReversalBulk[i].DepositBankAcctNo + "','" +
                                                                      request.CollectionReversalBulk[i].Remarks + "','" +
                                                                      request.CollectionReversalBulk[i].Status + "','" +
                                                                      request.EnterBy + "'," +
                                                                      "sysdate ," +
                                                                      "'" + request.ExcelName + "'," +
                                                                      "" + status_id + "," +
                                                                      "'" + exception_remarks + "') ");
                }
                // string query;
                _CMD.Add("update key_master set value=value+1 where key_id = 118 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {

                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("id", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 2000);
                    objDbConnectionHandler.ExecuteNonQuery("sp_bulk_cancel", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                    string strings = param1.Get<string>("OutputMessage").ToString();
                    string[] output = strings.Split('^');
                    if (output[1] == "1")
                    {
                        List<CollectionReversalBulkPropoerties> bulkProperties = objDbConnectionHandler.GetRecords<CollectionReversalBulkPropoerties>("select  excel_id  " +
                                                                                                                                                        ", firm_id  " +
                                                                                                                                                        ", branch_id " +
                                                                                                                                                        ", record_number " +
                                                                                                                                                        ", cust_id " +
                                                                                                                                                        ", loan_id " +
                                                                                                                                                        ", loan_account_no " +
                                                                                                                                                        ", receipt_no " +
                                                                                                                                                        ", instrument_ref_no " +
                                                                                                                                                        ", payment_mode " +
                                                                                                                                                        ", to_char(transaction_date,'dd/MM/yyyy') as transaction_date" +
                                                                                                                                                        ", depositdate " +
                                                                                                                                                        ", collection_amount " +
                                                                                                                                                        ", receipt_purpose " +
                                                                                                                                                        ", bounce_cancel_reason " +
                                                                                                                                                        ", bounce_cancel_date " +
                                                                                                                                                        ", deposit_acct_no " +
                                                                                                                                                        ", remark " +
                                                                                                                                                        ", status_id " +
                                                                                                                                                        ", enter_by " +
                                                                                                                                                        ", enter_date" +
                                                                                                                                                        ", trans_id " +
                                                                                                                                                       ", status " +
                                                                                                                                                        ", status_id_remarks  from TBL_COLLECTION_REV_BULK_DTL  where EXCEL_ID=" + id, DbConnectionHandler.SQLMode.Query, null);

                        response.bulkProperties = bulkProperties;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }

                    //string query = "Update TBL_COLLECTION_REV_BULK_DTL set REVERSAL_STATUS_ID = 'N' ,status_id = 1  , status_id_remarks ='Loan Id/Trans Id is not provided' " +
                    //               "where EXCEL_ID=" + id + " " +
                    //               "and (to_char(loan_id) is null  " +
                    //               "or to_char(trans_id) =0)";
                    //object ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                    // #region already reversed cases checking
                    //get success list from the same excel
                    //string qry = "select * from TBL_COLLECTION_REV_BULK_DTL  " +
                    //             "where EXCEL_ID=" + id + " " +
                    //             "and to_char(loan_id) is not null " +
                    //             "and trans_id !=0 ";

                    //List<CollectionReversalBulkPropoerties> excel_list0 = objDbConnectionHandler.GetRecords<CollectionReversalBulkPropoerties>(qry, DbConnectionHandler.SQLMode.Query, null);
                    //int count = excel_list0.Count;
                    //for (int i = 0; i < count; i++)
                    //{
                    //query = "select count(*) from  TBL_COLLECTION_REV_BULK_DTL  " +
                    //        "where EXCEL_ID !=" + id + " " +
                    //        "and to_char(loan_id) = " + excel_list0[i].loan_id + " " +
                    //        "and  trans_id = " + excel_list0[i].trans_id + " " +
                    //        "and REVERSAL_STATUS_ID != 'N'";
                    //int reversed = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    //if (reversed > 0)
                    //{
                    //    query = "Update TBL_COLLECTION_REV_BULK_DTL set REVERSAL_STATUS_ID = 'Y', status_id = 1 , status_id_remarks ='Loan Id/Trans Id is already reversed ' " +
                    //            "where EXCEL_ID =" + id + " " +
                    //            "and to_char(loan_id) = " + excel_list0[i].loan_id +
                    //            "and  trans_id = " + excel_list0[i].trans_id;
                    //    ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    //}
                    //query = "select count(*) from  TBL_COLLECTION_REV_BULK_DTL  " +
                    //        "where EXCEL_ID =" + id + " " +
                    //        "and to_char(loan_id) = " + excel_list0[i].loan_id + " " +
                    //        "and  trans_id = " + excel_list0[i].trans_id + " " +
                    //        "and REVERSAL_STATUS_ID != 'N'";
                    //int same_reversed = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    //if (same_reversed > 0)
                    //{
                    //    query = "Update TBL_COLLECTION_REV_BULK_DTL set REVERSAL_STATUS_ID = 'Y', status_id = 1 , status_id_remarks ='Loan Id/Trans Id is already reversed ' " +
                    //            "where EXCEL_ID =" + id + " " +
                    //            "and to_char(loan_id) = " + excel_list0[i].loan_id + "" +
                    //            "and  trans_id = " + excel_list0[i].trans_id+ " " +
                    //            "and record_number != (select min(record_number from TBL_COLLECTION_REV_BULK_DTL " +
                    //                                  "where EXCEL_ID =" + id + " " +
                    //                                  "and to_char(loan_id) = " + excel_list0[i].loan_id + "" +
                    //                                  "and  trans_id = " + excel_list0[i].trans_id + ")";
                    //    ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    //}

                    //if (excel_list0[i].payment_mode == "CHEQUE")
                    //{
                    //    query = "select count(*) from LOAN_COLLECTION_MASTER t " +
                    //            "where t.Loan_Id=" + excel_list0[i].loan_id + " " +
                    //            "and t.ACTUAL_TRANS_ID= " + excel_list0[i].trans_id + "" +
                    //            "and t.collection_status =1";
                    //    int cleared = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    //    if (cleared > 0)
                    //    {
                    //        query = "Update TBL_COLLECTION_REV_BULK_DTL set REVERSAL_STATUS_ID = 'Y', status_id = 1 , status_id_remarks ='Cheque is already cleared ' " +
                    //                "where EXCEL_ID =" + id + " " +
                    //                "and to_char(loan_id) = " + excel_list0[i].loan_id + "" +
                    //                "and  trans_id = " + excel_list0[i].trans_id;
                    //        ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    //    }
                    //}


                    // }
                    // #endregion
                    //#region already reversed cases checking

                    //            query = "Update TBL_COLLECTION_REV_BULK_DTL set REVERSAL_STATUS_ID = 'Y', status_id = 1 , status_id_remarks ='Transaction Id is empty' where EXCEL_ID =" + id + " and  trans_id  is null ";
                    //            ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    //#endregion
                    //List<CollectionReversalBulkPropoerties> excel_list = objDbConnectionHandler.GetRecords<CollectionReversalBulkPropoerties>("select * from TBL_COLLECTION_REV_BULK_DTL  where EXCEL_ID=" + id + " and to_char(loan_id) is not null and trans_id !=0 and nvl(REVERSAL_STATUS_ID,'N') != 'Y'  ", DbConnectionHandler.SQLMode.Query, null);

                    //int cnt = excel_list.Count;
                    //string strings = null;
                    //for (int i = 0; i < cnt; i++)
                    //{

                    //    DynamicParameters param1 = new DynamicParameters();
                    //    param1.Add("LoanID", excel_list[i].loan_id, DbType.String, ParameterDirection.Input, 14);
                    //    param1.Add("dt", Convert.ToDateTime(excel_list[i].transaction_date), DbType.Date, ParameterDirection.Input);
                    //    param1.Add("tranid1", excel_list[i].trans_id, DbType.Int32, ParameterDirection.Input);
                    //    param1.Add("Empcode", request.EnterBy, DbType.String, ParameterDirection.Input);
                    //    param1.Add("Status", null, DbType.String, ParameterDirection.Output, 500);
                    //    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    //    objDbConnectionHandler.ExecuteNonQuery("collection_rev_acc_bulk", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    //    strings = param1.Get<string>("Status").ToString();
                    //    string outmsg = null;
                    //    if (param1.Get<string>("OutputMessage") != null)
                    //    {
                    //        outmsg = param1.Get<string>("OutputMessage");
                    //    }
                    //    // outmsg = param1.Get<string>("OutputMessage");


                    //    //if (strings == "-1")
                    //    //{

                    //    //    query = "Update TBL_COLLECTION_REV_BULK_DTL set status_id=1 ,REVERSAL_STATUS_ID = 'N', status_id_remarks ='" + outmsg + "'  where  EXCEL_ID=" + id + " and  loan_id = " + excel_list[i].loan_id + " and trans_id = " + excel_list[i].trans_id;
                    //    //    ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);


                    //    //}
                    //    //else
                    //    //{
                    //    //    string TransactionValueDate = request.CollectionReversalBulk[i].TransactionValueDate;

                    //    //    //query = "Update TBL_COLLECTION_REV_BULK_DTL set status_id=0 ,REVERSAL_STATUS_ID = 'Y' ,status_id_remarks ='" + outmsg + "'  where   EXCEL_ID=" + id + " and   loan_id = " + excel_list[i].loan_id + " and trans_id = " + excel_list[i].trans_id;
                    //    //    //ot = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    //    //    int reqId = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 81 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    //    //    string query2 = " insert into Loan_Collection_Reversal (Branch_Id, Firm_Id, Loan_Id,  Trans_Id, Trans_Date, Amount, Requested_By, Requested_On, status, product_id, request_id, APPROVED_BY, APPROVED_ON)" +
                    //    //        " values(" + request.BRANCH_ID + "," + request.FIRM_ID + ",'" + excel_list[i].loan_id + "'," + excel_list[i].trans_id + ",to_date('" + TransactionValueDate + "','dd/MM/yyyy')," + excel_list[i].collection_amount + ",'" + request.EnterBy + "',sysdate,1," + request.PRODUCT_ID + "," + reqId + ",'" + request.EnterBy + "',sysdate)";

                    //    //    int ot2 = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                    //    //    ot = objDbConnectionHandler.ExecuteNonQuery("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 81", DbConnectionHandler.SQLMode.Query, null);



                    //    //}

                    //}


                    //List<CollectionReversalBulkPropoerties> bulkProperties = objDbConnectionHandler.GetRecords<CollectionReversalBulkPropoerties>("select  excel_id  "+
                    //                                                                                                                                    ", firm_id  " +
                    //                                                                                                                                    ", branch_id " +
                    //                                                                                                                                    ", record_number " +
                    //                                                                                                                                    ", cust_id " +
                    //                                                                                                                                    ", loan_id " +
                    //                                                                                                                                    ", loan_account_no " +
                    //                                                                                                                                    ", receipt_no " +
                    //                                                                                                                                    ", instrument_ref_no " +
                    //                                                                                                                                    ", payment_mode " +
                    //                                                                                                                                    ", to_char(transaction_date, 'dd/MM/yyyy') as transaction_date " +
                    //                                                                                                                                    ", to_char(depositdate, 'dd/MM/yyyy') as depositdate " +
                    //                                                                                                                                    ", collection_amount " +
                    //                                                                                                                                    ", receipt_purpose " +
                    //                                                                                                                                    ", bounce_cancel_reason " +
                    //                                                                                                                                    ", to_char(bounce_cancel_date, 'dd/MM/yyyy') as bounce_cancel_date " +
                    //                                                                                                                                    ", deposit_acct_no " +
                    //                                                                                                                                    ", remark " +
                    //                                                                                                                                    ", status_id " +
                    //                                                                                                                                    ", enter_by " +
                    //                                                                                                                                    ", to_char(enter_date, 'dd/MM/yyyy') " +
                    //                                                                                                                                    ", trans_id " +
                    //                                                                                                                                    ", status " +
                    //                                                                                                                                    ", status_id_remarks  from TBL_COLLECTION_REV_BULK_DTL  where EXCEL_ID=" + id, DbConnectionHandler.SQLMode.Query, null);


                }

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversalBulkUpload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
    }
}
