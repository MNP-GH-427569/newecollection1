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
    public class KnockOffManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public SearchLoanResponse GetLoanDetails(SearchLoanRequest objReq)
        {
            SearchLoanResponse objResponse = new SearchLoanResponse();
            try
            {
                SearchLoanResponse objResponse1 = new SearchLoanResponse();
                string query = "select t.loan_id,t.customer_id,t.customer_name,t.loan_date,t.loan_amount from loan_master t  where t.loan_id='" + objReq.Loan_ID + "'";
                objResponse1 = objDbConnectionHandler.GetRecord<SearchLoanResponse>(query, DbConnectionHandler.SQLMode.Query, null);
                if (!string.IsNullOrEmpty(objResponse1.Customer_id))
                {
                    objResponse = objResponse1;
                    string cust_id = objResponse1.Customer_id;
                    string qry1 = string.Empty;
                    if (objReq.type == 1)
                        qry1 = "select t.loan_id,t.loan_date,t.loan_amount,t.customer_id,t.customer_name from loan_master t where t.loan_id='" + objReq.Loan_ID + "'";
                    else
                        qry1 = "select t.loan_id,t.loan_date,t.loan_amount,t.customer_id,t.customer_name from loan_master t where t.customer_id='" + cust_id + "' and t.loan_status=1 and t.loan_id not in('" + objReq.Loan_ID + "')";
                    List<LoanIDProperties> LoanIdList = objDbConnectionHandler.GetRecords<LoanIDProperties>(qry1, DbConnectionHandler.SQLMode.Query, null);
                    if (LoanIdList.Count > 0)
                    {
                        objResponse.LoanList = LoanIdList;
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "Success";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "No other Loans found for the customer";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No Data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetLoanDetails", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }

        public KnockOffResponse GetBalanceDtl(SearchLoanRequest objReq)
        {
            KnockOffResponse objResponse = new KnockOffResponse();
            try
            {
                int loan_status = objDbConnectionHandler.ExecuteScalar<int>("select t.loan_status   from loan_master t where t.loan_id='"+objReq.Loan_ID+"'", DbConnectionHandler.SQLMode.Query, null);
                if (loan_status == 0 || loan_status == 9)
                {
                    int accNo = 0;
                    accNo = objDbConnectionHandler.ExecuteScalar<int>("select t.account_no   from accounts_general t where t.id=135 and t.product_id=43", DbConnectionHandler.SQLMode.Query, null);
                    string query = "select sum(decode(type,'C',amount,amount*-1)) from transaction_detail t where t.ref_id = '" + objReq.Loan_ID + "'  and t.account_no = " + accNo + " ";
                    //string query = "select sum(decode(type,'C',amount,amount*-1)) from loan_tran t where t.loan_no = '" + objReq.Loan_ID + "'  and t.account_no = " + accNo + " ";

                    decimal amount = 0;
                    amount = objDbConnectionHandler.ExecuteScalar<decimal>(query, DbConnectionHandler.SQLMode.Query, null);
                    objResponse.amount = amount;
                    if (amount < 1)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Cannot Transfer Loan Amount";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                    else
                    {
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "Success";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    int accNo = 0;
                    accNo = objDbConnectionHandler.ExecuteScalar<int>("select t.account_no   from accounts_general t where t.id=9 and t.product_id=43", DbConnectionHandler.SQLMode.Query, null);
                    string query = "select sum(decode(type,'C',amount,amount*-1)) from loan_tran t where t.loan_no = '" + objReq.Loan_ID + "'  and t.account_no = " + accNo + " ";
                    decimal amount = 0;
                    amount = objDbConnectionHandler.ExecuteScalar<decimal>(query, DbConnectionHandler.SQLMode.Query, null);
                    objResponse.amount = amount;
                    if (amount < 1)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Cannot Transfer Loan Amount";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                    else
                    {
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "Success";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetLoanAmount", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }


       
        public KnockOffGetResponse GetRequestData(SearchLoanRequest objReq)
        {
            KnockOffGetResponse objResponse = new KnockOffGetResponse();
            try
            {
                string query = " select t.req_no as Req_ID,t.loanid_from,l.loan_date loan_Date1,l.loan_amount loan_amount1, t.loanid_to,l2.loan_date loan_date2," +
                                " l2.loan_amount loan_amount2, t.amount knockoff_amount, t.cust_id,c.name,t.requested_date" +
                                " from knockoff_mst t, loan_master l, loan_master l2, customer c where t.cust_id = c.cust_id" +
                                " and l2.loan_id = t.loanid_to and l.loan_id = t.loanid_from and t.status = 2 and t.loanid_from = '"+objReq.Loan_ID+"'";
                List<KnockOffGetProperties> GetList= objDbConnectionHandler.GetRecords<KnockOffGetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if(GetList.Count>0)
                {
                    objResponse.KonockOffList = GetList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public SearchLoanResponse GetLoanDtlRefund(SearchLoanRequest objReq)
        {
            SearchLoanResponse objResponse = new SearchLoanResponse();
            try
            {
                string query = "select t.loan_id,t.customer_id,t.customer_name,t.loan_date,t.loan_amount from loan_master t  where t.loan_id='" + objReq.Loan_ID + "'";
                objResponse = objDbConnectionHandler.GetRecord<SearchLoanResponse>(query, DbConnectionHandler.SQLMode.Query, null);
                if (!string.IsNullOrEmpty(objResponse.Customer_id))
                {
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No Data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetRefundLoanDetails", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public LoanKnockOffPayableResponse GetPayables(LoanNoSearchRequest objReq)
        {
            LoanKnockOffPayableResponse objResponse = new LoanKnockOffPayableResponse();
            try
            {
                int accNo = 0;
                accNo = objDbConnectionHandler.ExecuteScalar<int>("select t.account_no   from accounts_general t where t.id=9 and t.product_id=" + objReq.ProductID + "", DbConnectionHandler.SQLMode.Query, null);
                decimal reqAmt = objDbConnectionHandler.ExecuteScalar<decimal>("select sum(nvl(AMOUNT,0)) from knockoff_mst where LOANID_FROM='" + objReq.Loan_ID + "' and status = 2", DbConnectionHandler.SQLMode.Query, null);

                string query = "select sum(decode(type, 'C', amount, amount * -1))as amount,t1.account_name from loan_tran t,accounts_general t1 where t.account_no = t1.account_no and t.loan_no = '" + objReq.Loan_ID + "'  and t.account_no = " + accNo + " and  t1.product_id = " + objReq.ProductID + " group by t1.account_name";
                List<KnowOffPayableProperties> payableList = objDbConnectionHandler.GetRecords<KnowOffPayableProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payableList.Count() > 0)
                {
                    objResponse.amount = reqAmt;
                    objResponse.knockOffPayablesList = payableList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.no_Data_Found;
                    objResponse.status.message = "NO receivable details ";
                    objResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetPayables", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public LoanKnockOffReceivableResponse GetReceivables(LoanNoSearchRequest objReq)
        {
            LoanKnockOffReceivableResponse loanKnockOffReceivableResponse = new LoanKnockOffReceivableResponse();
            try
            {
                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from knockoff_mst where LOANID_TO = '" + objReq.Loan_ID + "' and status in(2,3)", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    string query = "(select 1 AS priority_id,t.installment_no as ref_id, "+
                        " to_date(t.due_date)traDt,(nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0))+(nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0))  as balance,"+
                        " 'INTEREST/PRINCIPAL AMT PENDING' as charge_name,500 as charge_id,0 as gstRate,"+
                        " 0 as CessRate,(nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0))+(nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0)) as ChargeAmt "+
                        " from loan_installment_dtl t  " +
                        " where t.loan_id = '" + objReq.Loan_ID + "' "+
                        " and to_date(t.due_date)<=to_date(sysdate)"+
                        " and (nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0)) + (nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0)) > 0  " +
                        " union all "+
                        " select 3 AS priority_id, t.collection_id as ref_id, "+
                        " to_date(a.receipt_date)traDt,nvl(t.bounce_charge, 0) - nvl(t.amt_rcvd, 0) as balance,"+
                        " 'CHEQUE BOUNCE CHARGE' as charge_name," +
                        " c.charge_id as charge_id,c.gst_rate as gstRate,fn_getCess(t.loan_id) as CessRate,"+
                        " nvl(t.bounce_charge, 0) - nvl(t.amt_rcvd, 0) as ChargeAmt "+
                        " from collection_bounce_chargedtl t,loan_collection_master a, CHARGE_MASTER C "+
                        " where a.collection_id = t.collection_id AND   t.loan_id = '" + objReq.Loan_ID + "' "+
                        " and a.product_id = c.product_id AND C.CHARGE_ID = 25  and nvl(t.bounce_charge,0) -nvl(t.amt_rcvd, 0) > 0 " +
                        " UNION ALL select t1.priority_id,t.trans_id as ref_id,to_date(t.charge_date)traDt,"+
                        " nvl(t.charge_amount, 0) - nvl(t.amount_rcvd, 0) as balance,t1.charge_description as charge_name,"+
                        " t.charge_id,t1.gst_rate as gstRate,fn_getCess(t.loan_id) as CessRate,"+
                        " t.charge_amount as ChargeAmt "+
                        " from loan_charge_detail t,charge_master t1 "+
                        " where t.charge_id = t1.charge_id and  t.loan_id = '" + objReq.Loan_ID + "' and t1.product_id = " + objReq.ProductID + " and nvl(t.charge_amount, 0) - nvl(t.amount_rcvd, 0)>0)  order by priority_id,traDt";
                    //"(select 1 AS priority_id, "+
                    //              " t.installment_no as ref_id,to_date(t.due_date)traDt, "+  //Future knock off commented
                    //              " (nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0))+(nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0))  as balance, "+
                    //              " 'INTEREST/PRINCIPAL AMT PENDING' as charge_name,500 as charge_id,0 as gstRate, "+
                    //              " 0 as CessRate,(nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0))+(nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0)) as ChargeAmt "+
                    //              " from loan_installment_dtl t  " +
                    //              " where t.loan_id = '" + objReq.Loan_ID + "' "+
                    //              " and to_date(t.due_date)<=to_date(sysdate)+30 and (nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0)) + (nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0)) > 0  " +
                    //               " union all "+

                    //string query = 
                    //             "( select 3 AS priority_id, t.collection_id as ref_id,to_date(a.receipt_date)traDt,nvl(t.bounce_charge, 0) - nvl(t.amt_rcvd, 0) as balance,'CHEQUE BOUNCE CHARGE' as charge_name," +
                    //             "c.charge_id as charge_id,c.gst_rate as gstRate,fn_getCess(t.loan_id) as CessRate,nvl(t.bounce_charge, 0) - nvl(t.amt_rcvd, 0) as ChargeAmt from collection_bounce_chargedtl t,loan_collection_master a, CHARGE_MASTER C where a.collection_id = t.collection_id AND   t.loan_id = '" + objReq.Loan_ID + "' and a.product_id = c.product_id AND C.CHARGE_ID = 25  and nvl(t.bounce_charge,0) -nvl(t.amt_rcvd, 0) > 0 " +
                    //             " UNION ALL select t1.priority_id,t.trans_id as ref_id,to_date(t.charge_date)traDt,nvl(t.charge_amount, 0) - nvl(t.amount_rcvd, 0) as balance,t1.charge_description as charge_name,t.charge_id,t1.gst_rate as gstRate,fn_getCess(t.loan_id) as CessRate,t.charge_amount as ChargeAmt from loan_charge_detail t,charge_master t1 where t.charge_id = t1.charge_id and  t.loan_id = '" + objReq.Loan_ID + "' and t1.product_id = " + objReq.ProductID + " and nvl(t.charge_amount, 0) - nvl(t.amount_rcvd, 0)>0)  order by priority_id,traDt";
                    List<KnowOffReceivableProperties> receivableList = objDbConnectionHandler.GetRecords<KnowOffReceivableProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (receivableList.Count() > 0)
                    {
                        loanKnockOffReceivableResponse.knockOffReceivablesList = receivableList;
                        string queryy1 = "select t.loan_id loanid  from loan_master t  where t.lan_linked_app_id ='" + objReq.Loan_ID + "' ";
                        // object linkedloanid = objDbConnectionHandler.ExecuteNonQuery<object>(queryy1, DbConnectionHandler.SQLMode.Query, null);
                        List<linkedloanProperties> linkedloanlist = objDbConnectionHandler.GetRecords<linkedloanProperties>(queryy1, DbConnectionHandler.SQLMode.Query, null);
                        string linkedloans = null;
                        for (int i = 0; i < linkedloanlist.Count; i++)
                        {

                            int linkedloan_lpa = 0;
                            query = " select t.dpd from finnone_od_extract t where t.APPLICATION_ID = (select application_id from loan_master a where a.loan_id = '" + linkedloanlist[i].loanid + "')";
                            linkedloan_lpa = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                            if (linkedloan_lpa > 90)
                            {
                                linkedloans = linkedloans + "," + linkedloanlist[i].loanid;

                            }

                        }
                        if (linkedloans != null)
                        {
                            loanKnockOffReceivableResponse.status.code = APIStatus.alreadyExist;
                            loanKnockOffReceivableResponse.status.message = "Linked Loan " + linkedloans + " have NPA ";
                            loanKnockOffReceivableResponse.status.flag = ProcessStatus.failed;
                            return loanKnockOffReceivableResponse;
                        }
                        query = "select t.lan_linked_app_id  from loan_master t where t.loan_id = '" + objReq.Loan_ID + "'";
                        object linkedloan = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (linkedloan != null)
                        {
                            int linkedloan_lpa = 0;
                            query = " select t.dpd from finnone_od_extract t where t.APPLICATION_ID = (select application_id from loan_master a where a.loan_id = '" + linkedloan + "')";
                            linkedloan_lpa = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                            if (linkedloan_lpa > 90)
                            {
                                loanKnockOffReceivableResponse.status.code = APIStatus.alreadyExist;
                                loanKnockOffReceivableResponse.status.message = "Linked Loan " + linkedloan + " have NPA ";
                                loanKnockOffReceivableResponse.status.flag = ProcessStatus.failed;
                                return loanKnockOffReceivableResponse;
                            }
                        }

                        loanKnockOffReceivableResponse.status.code = APIStatus.success;
                        loanKnockOffReceivableResponse.status.message = "Success";
                        loanKnockOffReceivableResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        loanKnockOffReceivableResponse.status.code = APIStatus.no_Data_Found;
                        loanKnockOffReceivableResponse.status.message = "No Receivable details found for the loan id";
                        loanKnockOffReceivableResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    loanKnockOffReceivableResponse.status.code = APIStatus.no_Data_Found;
                    loanKnockOffReceivableResponse.status.message = "Knock off Request already exists with this loan no.";
                    loanKnockOffReceivableResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanKnockOffReceivableResponse.status.flag = ProcessStatus.failed;
                loanKnockOffReceivableResponse.status.code = APIStatus.exception;
                loanKnockOffReceivableResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetReceivables", objReq.ToString(), ex.Message.ToString(), null);

            }
            return loanKnockOffReceivableResponse;
        }
        public LoanKnockOffReceivableResponse GetAutoAllocation(LoanNoSearchRequest objReq)
        {
            LoanKnockOffReceivableResponse loanKnockOffReceivableResponse = new LoanKnockOffReceivableResponse();
            try
            {


                string query = "(select 1 AS priority_id,t.installment_no as ref_id, "+
                     " to_date(t.due_date)traDt,(nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0))+(nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0))  as balance,"+
                     " 'INTEREST/PRINCIPAL AMT PENDING' as charge_name,500 as charge_id,"+
                     " 0 as gstRate,0 as CessRate,"+
                     " (nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0))+(nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0)) as ChargeAmt from loan_installment_dtl t  " +
                     " where t.loan_id = '" + objReq.Loan_ID + "'"+
                     " and to_date(t.due_date)<=to_date(sysdate) and (nvl(interest_amount, 0) - nvl(t.interest_rcvd, 0)) + (nvl(principal_amount, 0) - nvl(t.principal_rcvd, 0)) > 0  " +
                     " union all "+
                     " select 3 AS priority_id, t.collection_id as ref_id, "+
                     " to_date(a.receipt_date)traDt,nvl(t.bounce_charge, 0) - nvl(t.amt_rcvd, 0) as balance,'CHEQUE BOUNCE CHARGE' as charge_name," +
                     " c.charge_id as charge_id,c.gst_rate as gstRate,"+
                     " fn_getCess(t.loan_id) as CessRate,nvl(t.bounce_charge, 0) - nvl(t.amt_rcvd, 0) as ChargeAmt "+
                     " from collection_bounce_chargedtl t,loan_collection_master a, CHARGE_MASTER C "+
                     " where a.collection_id = t.collection_id and a.product_id = c.product_id AND t.loan_id = '" + objReq.Loan_ID + "' "+
                     " AND C.CHARGE_ID = 25  and nvl(t.bounce_charge,0) -nvl(t.amt_rcvd, 0) > 0 " +
                     " UNION ALL "+
                     " select t1.priority_id,t.trans_id as ref_id, "+
                     " to_date(t.charge_date)traDt,nvl(t.charge_amount, 0) - nvl(t.amount_rcvd, 0) as balance, "+
                     " t1.charge_description as charge_name,t.charge_id,t1.gst_rate as gstRate,fn_getCess(t.loan_id) as CessRate, "+
                     " t.charge_amount as ChargeAmt from loan_charge_detail t,charge_master t1 "+
                     " where t.charge_id = t1.charge_id and t.loan_id = '" + objReq.Loan_ID + "' "+
                     " and t1.product_id = " + objReq.ProductID + " and nvl(t.charge_amount, 0) - nvl(t.amount_rcvd, 0)>0)  order by priority_id,traDt";
                List<KnowOffReceivableProperties> receivableList = objDbConnectionHandler.GetRecords<KnowOffReceivableProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                decimal payableAmt = objReq.PayableAmt;
                decimal gstAmt = 0;
                decimal cessAmt = 0;

                if (receivableList.Count() > 0)
                {
                    GetTaxGstRequest getTaxGstRequest = new GetTaxGstRequest();
                    GetTaxGstResponse getTaxGstResponse = new GetTaxGstResponse();
                    for (int count = 0; count <= receivableList.Count - 1; count++)
                    {
                        if (payableAmt != 0)
                        {
                            if (receivableList[count].Balance > payableAmt)
                            {
                                receivableList[count].Allocated_amount = payableAmt;
                                getTaxGstRequest = new GetTaxGstRequest();
                                getTaxGstRequest.ChargeID = Convert.ToInt32(receivableList[count].charge_id);
                                getTaxGstRequest.Loan_ID = objReq.Loan_ID;
                                getTaxGstRequest.type = 1;
                                getTaxGstRequest.AllocatedAmt = receivableList[count].Allocated_amount;

                                getTaxGstResponse = new GetTaxGstResponse();
                                getTaxGstResponse = GetTaxGST(getTaxGstRequest);
                                receivableList[count].gstAmount = getTaxGstResponse.GstAmount;
                                receivableList[count].cess = getTaxGstResponse.cessAmount;
                                receivableList[count].TaxableAmt = getTaxGstResponse.TaxableAmount;

                                // receivableList[count].TaxableAmt = Math.Round((receivableList[count].Allocated_amount * 100) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                //receivableList[count].gstAmount = Math.Round((receivableList[count].Allocated_amount * receivableList[count].gstRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                //receivableList[count].cess = Math.Round((receivableList[count].Allocated_amount * receivableList[count].CessRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                getTaxGstRequest = new GetTaxGstRequest();
                                getTaxGstRequest.ChargeID = Convert.ToInt32(receivableList[count].charge_id);
                                getTaxGstRequest.Loan_ID = objReq.Loan_ID;
                                getTaxGstRequest.type = 1;
                                getTaxGstRequest.AllocatedAmt = receivableList[count].ChargeAmt;

                                getTaxGstResponse = new GetTaxGstResponse();
                                getTaxGstResponse = GetTaxGST(getTaxGstRequest);
                                gstAmt = getTaxGstResponse.GstAmount;
                                cessAmt = getTaxGstResponse.cessAmount;

                                //gstAmt = Math.Round((receivableList[count].ChargeAmt * receivableList[count].gstRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                //cessAmt = Math.Round((receivableList[count].ChargeAmt * receivableList[count].CessRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);


                                receivableList[count].TaxAmt = gstAmt + cessAmt;

                                //  receivableList[count].TaxableAmt = receivableList[count].Allocated_amount - receivableList[count].gstAmount - receivableList[count].cess;


                                payableAmt = 0;
                            }
                            else
                            {
                                receivableList[count].Allocated_amount = receivableList[count].Balance;


                                getTaxGstRequest = new GetTaxGstRequest();
                                getTaxGstRequest.ChargeID = Convert.ToInt32(receivableList[count].charge_id);
                                getTaxGstRequest.Loan_ID = objReq.Loan_ID;
                                getTaxGstRequest.type = 1;
                                getTaxGstRequest.AllocatedAmt = receivableList[count].Allocated_amount;

                                getTaxGstResponse = new GetTaxGstResponse();
                                getTaxGstResponse = GetTaxGST(getTaxGstRequest);
                                receivableList[count].gstAmount = getTaxGstResponse.GstAmount;
                                receivableList[count].cess = getTaxGstResponse.cessAmount;
                                receivableList[count].TaxableAmt = getTaxGstResponse.TaxableAmount;


                                // receivableList[count].TaxableAmt = Math.Round((receivableList[count].Allocated_amount * 100) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                //receivableList[count].gstAmount = Math.Round((receivableList[count].Allocated_amount * receivableList[count].gstRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                //receivableList[count].cess = Math.Round((receivableList[count].Allocated_amount * receivableList[count].CessRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);


                                getTaxGstRequest = new GetTaxGstRequest();
                                getTaxGstRequest.ChargeID = Convert.ToInt32(receivableList[count].charge_id);
                                getTaxGstRequest.Loan_ID = objReq.Loan_ID;
                                getTaxGstRequest.type = 1;
                                getTaxGstRequest.AllocatedAmt = receivableList[count].ChargeAmt;

                                getTaxGstResponse = new GetTaxGstResponse();
                                getTaxGstResponse = GetTaxGST(getTaxGstRequest);
                                gstAmt = getTaxGstResponse.GstAmount;
                                cessAmt = getTaxGstResponse.cessAmount;

                                //gstAmt = Math.Round((receivableList[count].ChargeAmt * receivableList[count].gstRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);

                                //cessAmt = Math.Round((receivableList[count].ChargeAmt * receivableList[count].CessRate) / (100 + receivableList[count].gstRate + receivableList[count].CessRate), 2);



                                receivableList[count].TaxAmt = gstAmt + cessAmt;

                                //receivableList[count].TaxableAmt = receivableList[count].Allocated_amount - receivableList[count].gstAmount - receivableList[count].cess;


                                payableAmt = payableAmt - receivableList[count].Balance;
                            }
                        }
                    }

                    loanKnockOffReceivableResponse.knockOffReceivablesList = receivableList;
                    loanKnockOffReceivableResponse.status.code = APIStatus.success;
                    loanKnockOffReceivableResponse.status.message = "Success";
                    loanKnockOffReceivableResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanKnockOffReceivableResponse.status.code = APIStatus.no_Data_Found;
                    loanKnockOffReceivableResponse.status.message = "No Data Found";
                    loanKnockOffReceivableResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanKnockOffReceivableResponse.status.flag = ProcessStatus.failed;
                loanKnockOffReceivableResponse.status.code = APIStatus.exception;
                loanKnockOffReceivableResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetAutoAllocation", objReq.ToString(), ex.Message.ToString(), null);

            }
            return loanKnockOffReceivableResponse;
        }
        public GetTaxGstResponse GetTaxGST(GetTaxGstRequest objReq)
        {
            GetTaxGstResponse objResponse = new GetTaxGstResponse();
            try
            {
                string data = objDbConnectionHandler.GetRecord<string>("select fn_getTaxGst(" + objReq.ChargeID + ",'" + objReq.Loan_ID + "',1," + objReq.AllocatedAmt + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                string[] dataValues = data.Split('^');
                if (data.Count() > 0)
                {
                    objResponse.TaxableAmount = Convert.ToDecimal(dataValues[0]);
                    objResponse.GstAmount = Convert.ToDecimal(dataValues[1]);
                    objResponse.cessAmount = Convert.ToDecimal(dataValues[2]);

                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No Data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetTaxGST", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public CollectionReversalResponse KnockOffRequest(KnockOffRequest Request)
        {
            CollectionReversalResponse collectionReversalResponse = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", Request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", Request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", Request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("AutoFlag", Request.AutoFlag, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", Request.LOAN_ID, DbType.String, ParameterDirection.Input, 25);
                param1.Add("LoanId2", Request.LOAN_ID2, DbType.String, ParameterDirection.Input, 25);
                param1.Add("TransAmt", Request.TRANS_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("ChargeDtls", Request.CHARGE_DTLS, DbType.String, ParameterDirection.Input);
                param1.Add("EnteredBy", Request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_knockoff_Request", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                collectionReversalResponse.outputMessage = strings;
                int result = 0;
                result = param1.Get<Int32>("Status");
                if (result == 0)
                {
                    collectionReversalResponse.status.code = APIStatus.failed;
                    collectionReversalResponse.status.message = strings;
                    collectionReversalResponse.status.flag = ProcessStatus.failed;
                }
                else
                {
                    collectionReversalResponse.status.code = APIStatus.success;
                    collectionReversalResponse.status.message = strings;
                    collectionReversalResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionReversalResponse.status.flag = ProcessStatus.failed;
                collectionReversalResponse.status.code = APIStatus.exception;
                collectionReversalResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/KnockOffRequest", Request.ToString(), ex.Message.ToString(), null);

            }
            return collectionReversalResponse;
        }

        public KnockOffGetResponse GetKnockOffRequest(SearchLoanRequest objReq)
        {
            KnockOffGetResponse objResponse = new KnockOffGetResponse();
            try
            {
                string query = string.Empty;
                if (objReq.type == 1)
                    query = " select t.req_no as Req_ID,t.loanid_from,l.loan_date loan_Date1,l.loan_amount loan_amount1, t.loanid_to,l2.loan_date loan_date2," +
                                " l2.loan_amount loan_amount2, t.amount knockoff_amount, t.cust_id,c.name,t.requested_date,  t.REQUESTED_BY REQUESTED_BY " +
                                " ,  fn_Get_UserDtl(t.REQUESTED_BY,'EMPNAME') REQUESTED_NAME " + 
                                " from knockoff_mst t, loan_master l, loan_master l2, customer c where t.cust_id = c.cust_id" +
                                " and l2.loan_id = t.loanid_to and l.loan_id = t.loanid_from and t.status = 2 and t.loanid_from = '" +objReq.Loan_ID + "'";
                else if (objReq.type == 2)
                    query = " select t.req_no as Req_ID,t.loanid_from,l.loan_date loan_Date1,l.loan_amount loan_amount1, t.loanid_to,l2.loan_date loan_date2," +
                                " l2.loan_amount loan_amount2, t.amount knockoff_amount, t.cust_id,c.name,t.requested_date" +
                                " from knockoff_mst t, loan_master l, loan_master l2, customer c where t.cust_id = c.cust_id" +
                                " and l2.loan_id = t.loanid_to and l.loan_id = t.loanid_from and t.status = 1 and t.loanid_from = '" + objReq.Loan_ID + "'";
                else if (objReq.type == 3)
                    query = " select t.req_no as Req_ID,t.loanid_from,l.loan_date loan_Date1,l.loan_amount loan_amount1, t.loanid_to,l2.loan_date loan_date2," +
                                " l2.loan_amount loan_amount2, t.amount knockoff_amount, t.cust_id,c.name,t.requested_date,t.reason_id" +
                                " from knockoff_mst t, loan_master l, loan_master l2, customer c where t.cust_id = c.cust_id" +
                                " and l2.loan_id = t.loanid_to and l.loan_id = t.loanid_from and t.status = 3 and t.loanid_from = '" + objReq.Loan_ID + "'";

                List<KnockOffGetProperties> GetList = objDbConnectionHandler.GetRecords<KnockOffGetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (GetList.Count > 0)
                {
                    objResponse.KonockOffList = GetList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    if (objReq.type == 1)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Knockoff Request details not found";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                    else if (objReq.type == 2)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Knockoff Request details not found";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                    else
                        {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "No Data found";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetKnockOffRequest", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public LoanKnockOffReceivableResponse GetKnockoffDtl(KnockoffGetRequest objReq)
        {
            LoanKnockOffReceivableResponse objResponse = new LoanKnockOffReceivableResponse();
            try
            {
                string query = "select t.loanid_to loanIdto,t1.trans_id,t1.charge_id,t1.amount as Allocated_amount,t2.charge_description as charge_name,to_date(t1.tradt)tradt,t1.GSTAMT gstAmount,t1.CESS cess,t1.taxableAmt as TaxableAmt,t1.charge_amount as ChargeAmt,t1.tax_amt as TaxAmt,balance as Balance from knockoff_dtl t1,charge_master t2,knockoff_mst t where t1.charge_id = t2.charge_id and t.req_no =t1.req_no and t2.product_id =43 and t1.REQ_NO = " + objReq.ReqID + "";
                List<KnowOffReceivableProperties> GetList = objDbConnectionHandler.GetRecords<KnowOffReceivableProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (GetList.Count > 0)
                {
                    objResponse.knockOffReceivablesList = GetList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/GetKnockoffDtl", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public CollectionReversalResponse KnockOffApproval(KnockOffApprovalRequest Request)
        {
            CollectionReversalResponse Response = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select nvl(REQUESTED_BY,'0') from knockoff_mst where req_no=" + Request.Req_ID;
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == Request.ENTERED_BY)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Maker and Author should not be same";
                    Response.status.flag = ProcessStatus.failed;
                    return Response;
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", Request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", Request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", Request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ReqId", Request.Req_ID, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("ApprovalFlag", Request.Approval_Flag, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("Remarks", Request.Remarks, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("EnteredBy", Request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_knockoff_approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                Response.outputMessage = strings;

                int result = 0;
                result = param1.Get<int>("Status");
                if (result == 1)
                {
                    Response.outputMessage = strings;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }
        public CollectionReversalResponse KnockOffCancel(KnockOffApprovalRequest Request)
        {
            CollectionReversalResponse Response = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //string query = "select nvl(REQUESTED_BY,'0') from knockoff_mst where req_no=" + Request.Req_ID;
                //object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                //if (enterby.ToString() == Request.ENTERED_BY)
                //{
                //    Response.status.code = APIStatus.failed;
                //    Response.status.message = "Maker and Author should not be same";
                //    Response.status.flag = ProcessStatus.failed;
                //    return Response;
                //}
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", Request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", Request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", Request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ReqId", Request.Req_ID, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("ReasonId", Request.Reason_ID, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("EnteredBy", Request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_knockoff_Cancel", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                Response.outputMessage = strings;

                int result = 0;
                result = param1.Get<int>("Status");
                if (result == 1)
                {
                    Response.outputMessage = strings;
                    Response.status.code = APIStatus.success;
                    Response.status.message = strings;
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/KnockOffCancel", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }
        public CollectionReversalResponse KnockOffCancelApproval(KnockOffApprovalRequest Request)
        {
            CollectionReversalResponse Response = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select nvl(CANCEL_REQ_BY,'0') from knockoff_mst where req_no=" + Request.Req_ID;
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == Request.ENTERED_BY)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Maker and Author should not be same";
                    Response.status.flag = ProcessStatus.failed;
                    return Response;
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", Request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", Request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", Request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ReqId", Request.Req_ID, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("ApprovalFlag", Request.Approval_Flag, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("Remarks", Request.Remarks, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("EnteredBy", Request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_knockoff_Cancel_Appr", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                Response.outputMessage = strings;

                int result = 0;
                result = param1.Get<int>("Status");
                if (result == 1)
                {
                    Response.outputMessage = strings;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = strings;
                    Response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/KnockOffCancelApproval", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }

        public CollectionReversalResponse CollectionReversalApproval(KnockOffApprovalRequest Request)
        {
            CollectionReversalResponse Response = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select nvl(REQUESTED_BY,'0') from knockoff_mst where req_no=" + Request.Req_ID;
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == Request.ENTERED_BY)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Maker and Author should not be same";
                    Response.status.flag = ProcessStatus.failed;
                    return Response;
                }
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", Request.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", Request.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", Request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ReqId", Request.Req_ID, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("ApprovalFlag", Request.Approval_Flag, DbType.Int32, ParameterDirection.Input, 20);
                param1.Add("Remarks", Request.Remarks, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("EnteredBy", Request.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_knockoff_approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                Response.outputMessage = strings;

                int result = 0;
                result = param1.Get<int>("Status");
                if (result == 1)
                {
                    Response.outputMessage = strings;
                    Response.status.code = APIStatus.success;
                    Response.status.message = strings;
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("KnockOff/KnockOffApproval", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }
    }
}

