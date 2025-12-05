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
    public class DDFRepaymentManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public DDFRepaymentResponse getLoanData(DDFRepaymentRequest request)
        {

            DDFRepaymentResponse ddfResponse = new DDFRepaymentResponse();
            //objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                int product_id = objDbConnectionHandler.GetRecord<int>("select t.product_id from loan_master t where t.loan_id='" + request.Loan_Id+ "'", DbConnectionHandler.SQLMode.Query, null);

                if (product_id == 46)
                {
                    string query = string.Empty;

                    query = "select   max(t.disbursed_date) Disbursemnet_date, min(m.due_date) First_due_date, max(m.due_date) Last_due_date,l.Tenure,l.loan_amount from LOAN_MASTER l, DISBURSEMENT_DETAILS t, LOAN_INSTALLMENT_DTL m where l.loan_id = m.loan_id and l.loan_id = t.loan_id and l.loan_id = '" + request.Loan_Id + "' and l.product_id = " + request.PRODUCT_ID + " group by t.disbursed_date,l.Tenure,l.loan_amount";

                    List<DDFRepaymentProperties> loanDataList = objDbConnectionHandler.GetRecords<DDFRepaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                    if (loanDataList.Count() > 0)
                    {
                        ddfResponse.list = loanDataList;

                        ddfResponse.status.code = APIStatus.success;
                        ddfResponse.status.message = "Success";
                        ddfResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        ddfResponse.status.code = APIStatus.no_Data_Found;
                        ddfResponse.status.message = "Loan Details Not Found";
                        ddfResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    ddfResponse.status.message = "Enter a Valid LOAN ID";
                }
            }
            catch (Exception ex)
            {
                ddfResponse.status.flag = ProcessStatus.failed;
                ddfResponse.status.code = APIStatus.exception;
                ddfResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/getDDFLoanData", request.ToString(), ex.Message.ToString(), null);

            }
            return ddfResponse;
        }


        public GetDDFRepaymentScheduleResponse GetRepaymentScheduleData(GetDDFRepaymentScheduleRequest getDDFRepaymentScheduleRequest)
        {
            //objDbConnectionHandler = new DbConnectionHandler();
            List<string> CMD = new List<string>();
            CMD.Clear();
            GetDDFRepaymentScheduleResponse ddfRepaymentScheduleResponse = new GetDDFRepaymentScheduleResponse();

            DDFRepaymentManager ddfRepaymentManager = new DDFRepaymentManager();
            try
            {
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_DDF t where t.loan_id = '" + getDDFRepaymentScheduleRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                //int loan_status = objDbConnectionHandler.GetRecord<int>(" select l.loan_status from loan_master l where l.loan_id ='" + getDDFRepaymentScheduleRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                int product_id = objDbConnectionHandler.GetRecord<int>("select t.product_id from loan_master t where t.loan_id='" + getDDFRepaymentScheduleRequest.Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);

                if (count > 0)
                {
                    ddfRepaymentScheduleResponse.outputMessage = "Already exist";
                }
                else if(product_id != 46)
                {
                    ddfRepaymentScheduleResponse.outputMessage = "Enetr a valid Loan ID";

                }
                //else if (loan_status == 0)
                //{
                //    ddfRepaymentScheduleResponse.outputMessage = "Loan is closed";
                //}

                else if (getDDFRepaymentScheduleRequest.ROI != 0)
                {
                    if (getDDFRepaymentScheduleRequest.ROI >= 14 && getDDFRepaymentScheduleRequest.ROI <= 18)
                    {
                        string query = "select t.*  from table(fn_dd_inst_schedule('" + getDDFRepaymentScheduleRequest.Loan_Id + "','" + getDDFRepaymentScheduleRequest.ROI + "')) t";

                        List<GetDDFRepaymentScheduleProperties> ddfrepaymentschList = objDbConnectionHandler.GetRecords<GetDDFRepaymentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (ddfrepaymentschList.Count() > 0)
                        {

                            int DDF_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1004 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                            int DDF_BATCH_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1008 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                            int i;
                            for (i = 0; i < ddfrepaymentschList.Count; i++)
                            {
                                // int DDF_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1004 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                                CMD.Add("insert into  TBL_ddf(Ddf_Id, Installment_No,Due_Date,Installment_Amount,Principal_Amount,Interest_Amount,Openingbalance,Closingbalance,Interestdetails,Ddf_Date,DDF_BATCH_ID,IRR,LOAN_ID)values(" + DDF_id + "," + ddfrepaymentschList[i].INSTALLMENT_NO + ",'" + Convert.ToDateTime(ddfrepaymentschList[i].DUE_DATE).ToString("dd/MMM/yyyy") + "','" + ddfrepaymentschList[i].INSTALLMENT_AMOUNT + "','" + ddfrepaymentschList[i].PRINCIPAL_AMOUNT + "','" + ddfrepaymentschList[i].INTEREST_AMOUNT + "','" + ddfrepaymentschList[i].OPENINGBALANCE + "','" + ddfrepaymentschList[i].CLOSINGBALANCE + "','" + ddfrepaymentschList[i].INTERESTDETAILS + "',sysdate,'" + DDF_BATCH_ID + "','" + getDDFRepaymentScheduleRequest.ROI + "','" + getDDFRepaymentScheduleRequest.Loan_Id + "')");
                                CMD.Add("update key_master set value=value+1 where key_id = 1004 and PRODUCT_ID = 46");
                                DDF_id++;
                            }
                            CMD.Add("update key_master set value=value+1 where key_id = 1008 and PRODUCT_ID = 46");

                            int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        }
                        if (ddfrepaymentschList.Count() > 0)
                        {
                            ddfRepaymentScheduleResponse.ddfList = ddfrepaymentschList;
                            ddfRepaymentScheduleResponse.status.code = APIStatus.success;
                            ddfRepaymentScheduleResponse.status.message = "Success";
                            ddfRepaymentScheduleResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            ddfRepaymentScheduleResponse.status.code = APIStatus.no_Data_Found;
                            ddfRepaymentScheduleResponse.status.message = "No Data Found";
                            ddfRepaymentScheduleResponse.status.flag = ProcessStatus.success;
                        }


                    }
                    else
                    {
                        ddfRepaymentScheduleResponse.outputMessage = "Enter a Valid IRR";

                    }

                }
                else if(getDDFRepaymentScheduleRequest.ROI == 0)
                {

                    ddfRepaymentScheduleResponse.outputMessage = " IRR cannot be null";
                }

                //else
                //{
                //string query = "select t.*  from table(fn_dd_inst_schedule('" + getDDFRepaymentScheduleRequest.Loan_Id + "','" + getDDFRepaymentScheduleRequest.ROI + "')) t";

                //List<GetDDFRepaymentScheduleProperties> ddfrepaymentschList = objDbConnectionHandler.GetRecords<GetDDFRepaymentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //if (ddfrepaymentschList.Count() > 0)
                //{

                //    int DDF_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1004 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                //    int DDF_BATCH_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1008 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                //    int i;
                //    for (i = 0; i < ddfrepaymentschList.Count; i++)
                //    {
                //        // int DDF_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1004 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                //        CMD.Add("insert into  TBL_ddf(Ddf_Id, Installment_No,Due_Date,Installment_Amount,Principal_Amount,Interest_Amount,Openingbalance,Closingbalance,Interestdetails,Ddf_Date,DDF_BATCH_ID,IRR,LOAN_ID)values(" + DDF_id + "," + ddfrepaymentschList[i].INSTALLMENT_NO + ",'" + Convert.ToDateTime(ddfrepaymentschList[i].DUE_DATE).ToString("dd/MMM/yyyy") + "','" + ddfrepaymentschList[i].INSTALLMENT_AMOUNT + "','" + ddfrepaymentschList[i].PRINCIPAL_AMOUNT + "','" + ddfrepaymentschList[i].INTEREST_AMOUNT + "','" + ddfrepaymentschList[i].OPENINGBALANCE + "','" + ddfrepaymentschList[i].CLOSINGBALANCE + "','" + ddfrepaymentschList[i].INTERESTDETAILS + "',sysdate,'" + DDF_BATCH_ID + "','" + getDDFRepaymentScheduleRequest.ROI + "','" + getDDFRepaymentScheduleRequest.Loan_Id + "')");
                //        CMD.Add("update key_master set value=value+1 where key_id = 1004 and PRODUCT_ID = 46");
                //        DDF_id++;
                //    }
                //    CMD.Add("update key_master set value=value+1 where key_id = 1008 and PRODUCT_ID = 46");

                //    int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                //}
                //if (ddfrepaymentschList.Count() > 0)
                //{
                //    ddfRepaymentScheduleResponse.ddfList = ddfrepaymentschList;
                //    ddfRepaymentScheduleResponse.status.code = APIStatus.success;
                //    ddfRepaymentScheduleResponse.status.message = "Success";
                //    ddfRepaymentScheduleResponse.status.flag = ProcessStatus.success;
                //}
                //else
                //{
                //    ddfRepaymentScheduleResponse.status.code = APIStatus.no_Data_Found;
                //    ddfRepaymentScheduleResponse.status.message = "No Data Found";
                //    ddfRepaymentScheduleResponse.status.flag = ProcessStatus.success;
                //}
                //}


            }
            catch (Exception ex)
            {
                ddfRepaymentScheduleResponse.status.flag = ProcessStatus.failed;
                ddfRepaymentScheduleResponse.status.code = APIStatus.exception;
                ddfRepaymentScheduleResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/GetDDFRepaymentSchedule", getDDFRepaymentScheduleRequest.ToString(), ex.Message.ToString(), null);

            }
            return ddfRepaymentScheduleResponse;
        }

        public GetDDFgetAllLoanResponse getAllLoanData(GetDDFgetAllLoanRequest request)
        {

            GetDDFgetAllLoanResponse ddfResponse = new GetDDFgetAllLoanResponse();
            //objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                // query = "select   max(t.disbursed_date) Disbursemnet_date, min(m.due_date) First_due_date, max(m.due_date) Last_due_date,l.Tenure,l.loan_amount, d.IRR INTEREST_RATE from LOAN_MASTER l, DISBURSEMENT_DETAILS t, LOAN_INSTALLMENT_DTL m, TBL_DDF d where l.loan_id = m.loan_id and l.loan_id = t.loan_id and l.loan_id=d.LOAN_ID and l.loan_id = " + request.Loan_Id + " and l.product_id = " + request.PRODUCT_ID + " group by t.disbursed_date,l.Tenure,l.loan_amount,d.irr";
                //query = "select max(t.disbursed_date) Disbursemnet_date, min(m.due_date) First_due_date, max(m.due_date) Last_due_date, l.Tenure, l.loan_amount, d.DDF_DATE, d.IRR INTEREST_RATE from LOAN_MASTER l, DISBURSEMENT_DETAILS t, LOAN_INSTALLMENT_DTL m, TBL_DDF d where l.loan_id = m.loan_id and l.loan_id = t.loan_id and l.loan_id = d.LOAN_ID and l.loan_id ='" + request.Loan_Id + "' and l.product_id = '" + request.PRODUCT_ID + "' and d.ddf_date in(select max(d.ddf_date) from TBL_DDF d) group by t.disbursed_date, l.Tenure, l.loan_amount, d.irr, d.DDF_DATE";
                query = "select max(t.disbursed_date) Disbursemnet_date, min(m.due_date) First_due_date, max(m.due_date) Last_due_date, l.Tenure, l.loan_amount, d.DDF_DATE, d.IRR INTEREST_RATE from LOAN_MASTER l, DISBURSEMENT_DETAILS t, LOAN_INSTALLMENT_DTL m, TBL_DDF d where l.loan_id = m.loan_id and l.loan_id = t.loan_id and l.loan_id = d.LOAN_ID and l.loan_id ='" + request.Loan_Id + "' and l.product_id = '" + request.PRODUCT_ID + "'  group by t.disbursed_date, l.Tenure, l.loan_amount, d.irr, d.DDF_DATE";

                List<GetDDFgetAllLoanProperties> AllloanDataList = objDbConnectionHandler.GetRecords<GetDDFgetAllLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                if (AllloanDataList.Count() > 0)
                {
                    ddfResponse.AllList = AllloanDataList;

                    ddfResponse.status.code = APIStatus.success;
                    ddfResponse.status.message = "Success";
                    ddfResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    ddfResponse.status.code = APIStatus.no_Data_Found;
                    ddfResponse.status.message = "Loan Details Not Found";
                    ddfResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                ddfResponse.status.flag = ProcessStatus.failed;
                ddfResponse.status.code = APIStatus.exception;
                ddfResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/getDDFAllLoanData", request.ToString(), ex.Message.ToString(), null);

            }
            return ddfResponse;
        }
        public DDFExistingRepaymentResponse GetDDFExistingRepayment(DDFExistingRepaymentRequest request)
        {

            DDFExistingRepaymentResponse ddfResponse = new DDFExistingRepaymentResponse();
            //objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select  t.installment_no,t.due_date,t.installment_amount,t.principal_amount,t.interest_amount,t.OPENINGBALANCE,t.CLOSINGBALANCE,t.INTERESTDETAILS from TBL_DDF t where t.loan_id=" + request.Loan_Id + "";

                List<DDFExistingRepaymentProperties> loanDataList = objDbConnectionHandler.GetRecords<DDFExistingRepaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                if (loanDataList.Count() > 0)
                {
                    ddfResponse.list = loanDataList;

                    ddfResponse.status.code = APIStatus.success;
                    ddfResponse.status.message = "Success";
                    ddfResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    ddfResponse.status.code = APIStatus.no_Data_Found;
                    ddfResponse.status.message = "Loan Details Not Found";
                    ddfResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                ddfResponse.status.flag = ProcessStatus.failed;
                ddfResponse.status.code = APIStatus.exception;
                ddfResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/GetDDFExistingRepayment", request.ToString(), ex.Message.ToString(), null);

            }
            return ddfResponse;
        }
        public xlBulkUploadResponse xlcheckBulkUpload(xlBulkUploadRequest request)
        {
            xlBulkUploadResponse response = new xlBulkUploadResponse();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from XL_DDF_TBL where UPPER(trim(excel_name))=UPPER(trim('" + request.excel_name + "'))", DbConnectionHandler.SQLMode.Query, null);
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/xlcheckBulkUpload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public ddfBulkUploadResponse ddfBulkUpload(ddfBulkUploadRequest request)
        {
            ddfBulkUploadResponse response = new ddfBulkUploadResponse();
            List<string> _CMD = new List<string>();
            List<string> _CMD1 = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
           
            int result=0;

            try
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1006 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

               // _CMD.Add("insert into XL_DDF_TBL (excel_id,excel_name,excel_date,ENTERED_BY) values(" + id + ",UPPER('" + request.excel_name + "'),sysdate,'"+ request.entered_by + "'");
                objDbConnectionHandler.ExecuteNonQuery("insert into XL_DDF_TBL (excel_id,excel_name,excel_date,ENTERED_BY) values(" + id + ",UPPER('" + request.excel_name + "'),sysdate,'" + request.entered_by + "')", DbConnectionHandler.SQLMode.Query, null);

                int status_id;
                int i = 0;
                for (i = 0; i < request.ddfBulk.Count(); i++)
                {
                    string Remarks = string.Empty;


                    if (request.ddfBulk[i].Loan_Id != "")
                    {
                        int product_id = objDbConnectionHandler.GetRecord<int>("select t.product_id from loan_master t where t.loan_id='" + request.ddfBulk[i].Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                        //int loan_status= objDbConnectionHandler.GetRecord<int>(" select l.loan_status from loan_master l where l.loan_id ='" + request.ddfBulk[i].Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (product_id == 46)
                        {
                           
                               int cnt = objDbConnectionHandler.GetRecord<int>("select  count(*)  from TBL_DDF t where t.loan_id='" + request.ddfBulk[i].Loan_Id + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (cnt > 0)
                            {
                                status_id = 0;
                                Remarks = " loan_id is Already exist";
                            }
                            //else if(loan_status==0)
                            //{
                            //    status_id = 0;

                            //    Remarks = " Loan is closed";

                            //}
                            else
                            {
                                status_id = 1;
                            }

                        }
                        else
                        {
                            status_id = 0;
                            Remarks = "Enter a valid loan_id";
                        }
                    }
                    else
                    {
                        status_id = 0;
                        Remarks = "Loan_id cannot be null";
                    }
                    if (request.ddfBulk[i].irr != 0)
                    {
                        if (request.ddfBulk[i].irr >= 14 && request.ddfBulk[i].irr <= 18)
                        {
                            

                        }
                        else
                        {
                            status_id = 0;
                            Remarks = "Enter a valid IRR";
                        }

                    }
                    else
                    {
                        status_id = 0;
                        Remarks = " IRR cannot be null";
                    }

                    string query0 = string.Empty;

                    query0 = "select  max(t.disbursed_date) Disbursemnet_date, min(m.due_date) First_due_date, max(m.due_date) Last_due_date,l.Tenure,l.loan_amount from LOAN_MASTER l, DISBURSEMENT_DETAILS t, LOAN_INSTALLMENT_DTL m where l.loan_id = m.loan_id and l.loan_id = t.loan_id and l.loan_id = '" + request.ddfBulk[i].Loan_Id + "' and l.product_id = 46 group by t.disbursed_date,l.Tenure,l.loan_amount";

                    List<DDFRepaymentProperties> loanDataList = objDbConnectionHandler.GetRecords<DDFRepaymentProperties>(query0, DbConnectionHandler.SQLMode.Query, null);
                    int sl_no = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1007 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    int j = 0;

                    for (j = 0; j < loanDataList.Count(); j++)
                    {
                        objDbConnectionHandler.ExecuteNonQuery("insert into ddf_bulk_tbl(sl_no, loan_id, disbursemnet_date, first_due_date, last_due_date, irr, tenure, loanamount, remarks,excel_id,STATUS_ID,TRANSATION_DATE)values(" + sl_no + ",'" + request.ddfBulk[i].Loan_Id + "','" + Convert.ToDateTime(loanDataList[j].DISBURSEMNET_DATE).ToString("dd/MMM/yyyy") + "','" + Convert.ToDateTime(loanDataList[j].FIRST_DUE_DATE).ToString("dd/MMM/yyyy") + "','" + Convert.ToDateTime(loanDataList[j].LAST_DUE_DATE).ToString("dd/MMM/yyyy") + "'," + request.ddfBulk[i].irr + "," + loanDataList[j].TENURE + "," + loanDataList[j].LOAN_AMOUNT + ",'" + Remarks + "'," + id + "," + status_id + ",sysdate)", DbConnectionHandler.SQLMode.Query, null);

                        //_CMD1.Add("insert into ddf_bulk_tbl(sl_no, loan_id, disbursemnet_date, first_due_date, last_due_date, irr, tenure, loanamount, remarks,excel_id,STATUS_ID,TRANSATION_DATE)values(" + sl_no + ",'" + request.ddfBulk[i].Loan_Id + "','" + Convert.ToDateTime(loanDataList[j].DISBURSEMNET_DATE).ToString("dd/MMM/yyyy") + "','" + Convert.ToDateTime(loanDataList[j].FIRST_DUE_DATE).ToString("dd/MMM/yyyy") + "','" + Convert.ToDateTime(loanDataList[j].LAST_DUE_DATE).ToString("dd/MMM/yyyy") + "'," + request.ddfBulk[i].irr + "," + loanDataList[j].TENURE + "," + loanDataList[j].LOAN_AMOUNT + ",'" + Remarks + "'," + id + "," + status_id + ",sysdate)");
                        // _CMD1.Add("insert into ddf_bulk_tbl(sl_no, loan_id, disbursemnet_date, first_due_date, last_due_date, irr, tenure, loanamount, remarks,excel_id,STATUS_ID,TRANSATION_DATE)values(" + sl_no + ",'" + request.ddfBulk[i].Loan_Id + "',to_date('" + loanDataList[j].DISBURSEMNET_DATE + "','mm/dd/yyyy'), to_date('" + loanDataList[j].FIRST_DUE_DATE + "','mm/dd/yyyy'),to_date('" + loanDataList[j].LAST_DUE_DATE + "','mm/dd/yyyy')," + request.ddfBulk[i].irr + "," + loanDataList[j].TENURE + "," + loanDataList[j].LOAN_AMOUNT + ",'" + Remarks + "'," + id + "," + status_id + ",sysdate)");

                        //_CMD.Add("update key_master set value=value+1 where key_id = 1007 and PRODUCT_ID = 46");
                        objDbConnectionHandler.ExecuteNonQuery("update key_master set value=value+1 where key_id = 1007 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                    }
                   // objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                }

                    List<ddfparamsProperties> param = objDbConnectionHandler.GetRecords<ddfparamsProperties>("select t.loan_id,t.irr  from  ddf_bulk_tbl t where t.status_id=1 and t.excel_id="+id, DbConnectionHandler.SQLMode.Query, null);

                    for (int k = 0; k < param.Count(); k++)
                    {
                        string query3 = "select t.*  from table(fn_dd_inst_schedule('" + param[k].Loan_Id + "','" + param[k].irr + "')) t";

                        List<GetDDFRepaymentScheduleProperties> ddfrepaymentschList = objDbConnectionHandler.GetRecords<GetDDFRepaymentScheduleProperties>(query3, DbConnectionHandler.SQLMode.Query, null);
                        if (ddfrepaymentschList.Count() > 0)
                        {

                            int DDF_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1004 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                            int DDF_BATCH_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1008 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                            int q;
                            for (q = 0; q < ddfrepaymentschList.Count; q++)
                            {
                                // int DDF_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 1004 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                                _CMD.Add("insert into  TBL_ddf(Ddf_Id, Installment_No,Due_Date,Installment_Amount,Principal_Amount,Interest_Amount,Openingbalance,Closingbalance,Interestdetails,Ddf_Date,DDF_BATCH_ID,IRR,LOAN_ID)values(" + DDF_id + "," + ddfrepaymentschList[q].INSTALLMENT_NO + ",'" + Convert.ToDateTime(ddfrepaymentschList[q].DUE_DATE).ToString("dd/MMM/yyyy") + "','" + ddfrepaymentschList[q].INSTALLMENT_AMOUNT + "','" + ddfrepaymentschList[q].PRINCIPAL_AMOUNT + "','" + ddfrepaymentschList[q].INTEREST_AMOUNT + "','" + ddfrepaymentschList[q].OPENINGBALANCE + "','" + ddfrepaymentschList[q].CLOSINGBALANCE + "','" + ddfrepaymentschList[q].INTERESTDETAILS + "',sysdate,'" + DDF_BATCH_ID + "','" + param[k].irr + "','" + param[k].Loan_Id + "')");
                                _CMD.Add("update key_master set value=value+1 where key_id = 1004 and PRODUCT_ID = 46");
                                DDF_id++;
                            }

                            objDbConnectionHandler.ExecuteNonQuery("update key_master set value=value+1 where key_id = 1008 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                        }
                    }
                    objDbConnectionHandler.ExecuteNonQuery("update key_master set value=value+1 where key_id = 1006 and PRODUCT_ID = 46", DbConnectionHandler.SQLMode.Query, null);
                     result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    

                
                if (result > 0)
                {
                    List<ddfBulkUploadProperties> bulklist = objDbConnectionHandler.GetRecords<ddfBulkUploadProperties>("select distinct t.sl_no, t.loan_id, t.disbursemnet_date, t.first_due_date, t.last_due_date, t.irr, t.tenure, t.loanamount, t.remarks, t.status_id,t.TRANSATION_DATE,t.excel_id from ddf_bulk_tbl t where t.excel_id = " + id, DbConnectionHandler.SQLMode.Query, null);
                    // response.outputMessage = strings;
                    response.bulklist = bulklist;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;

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
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/ddfBulkUpload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public GetDDFResponse GetDDFdetails(GetDDFRequest request)
        {

            GetDDFResponse ddfResponse = new GetDDFResponse();
            //objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (request.flag == 0)
                {
                    query = "select * from ddf_view l where  l.loan_date between to_date('"+request.From_date+"') and to_date('"+request.To_date+ "')order by l.loan_id";

                }
                else if(request.flag==1)
                {
                    query= "select * from ddf_view l where  l.loan_date between to_date('" + request.From_date + "') and to_date('" + request.To_date + "') and l.partner_name='"+request.partner_name+ "'order by l.loan_id";

                }


                List<GetDDFdetailsProperties> GetDDFList = objDbConnectionHandler.GetRecords<GetDDFdetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                    if (GetDDFList.Count() > 0)
                    {
                        ddfResponse.getlist = GetDDFList;

                        ddfResponse.status.code = APIStatus.success;
                        ddfResponse.status.message = "Success";
                        ddfResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        ddfResponse.status.code = APIStatus.no_Data_Found;
                        ddfResponse.status.message = "No data";
                        ddfResponse.status.flag = ProcessStatus.success;
                  }
            }
            catch (Exception ex)
            {
                ddfResponse.status.flag = ProcessStatus.failed;
                ddfResponse.status.code = APIStatus.exception;
                ddfResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DDFRepaymentSchedule/GetDDFdetails", request.ToString(), ex.Message.ToString(), null);

            }
            return ddfResponse;
        }

    }
}
