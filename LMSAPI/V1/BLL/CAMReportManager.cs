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
    public class CAMReportManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CAMReportResponse AddLoanTrackDtls(LoanTrackDtlRequest _lntrackRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            try
            {

                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_loantrack_dtl where application_id = "+ _lntrackRequest.APPLICATION_ID +" and product_id = "+ _lntrackRequest.PRODUCT_ID +"", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                     List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    // _CMD.Add("insert into LOS_LOANTRACK_DTL(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,ACCOUNT_NO,APPLICANT_NAME,BANK_NAME,LOAN_AMT,PRODUCT,TENURE,EMI,LOAN_START_DATE,CURR_BALANCE,EMI_PAID,BOUNCE_DTLS,ENTERED_BY,TRA_DT)values(" + _lntrackRequest.APPLICATION_ID + ",'" + _lntrackRequest.CustomerId + "'," + _lntrackRequest.PRODUCT_ID + "," + _lntrackRequest.ACCOUNT_NO + ",'" + _lntrackRequest.APPLICANT_NAME + "','" + _lntrackRequest.BANK_NAME + "','" + _lntrackRequest.Loan_Amount + "','"+ _lntrackRequest.PRODUCT +"','"+ _lntrackRequest.Tenure +"','"+ _lntrackRequest.EMI + "',to_date('" + _lntrackRequest.LOAN_DT.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _lntrackRequest.Balance +"','"+ _lntrackRequest.EMI_PAID +"','"+ _lntrackRequest.BOUNCE_DETAILS +"','" + _lntrackRequest.ENTERED_BY + "',sysdate)");
                    for (int cnt1 = 0; cnt1 < _lntrackRequest.LoantrackDtl.Count; cnt1++)
                    {
                        _CMD.Add("insert into LOS_LOANTRACK_DTL(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,ACCOUNT_NO,APPLICANT_NAME,BANK_NAME,LOAN_AMT,PRODUCT,TENURE,EMI,LOAN_START_DATE,CURR_BALANCE,EMI_PAID,BOUNCE_DTLS,ENTERED_BY,TRA_DT)" +
                            "values(" + _lntrackRequest.APPLICATION_ID + ",'" + _lntrackRequest.CustomerId + "'," + _lntrackRequest.PRODUCT_ID + "," + _lntrackRequest.LoantrackDtl[cnt1].ACCOUNT_NO + ",'" + _lntrackRequest.LoantrackDtl[cnt1].APPLICANT_NAME + "','" + _lntrackRequest.LoantrackDtl[cnt1].BANK_NAME + "','" + _lntrackRequest.LoantrackDtl[cnt1].Loan_Amount + "','" + _lntrackRequest.LoantrackDtl[cnt1].PRODUCT + "','" + _lntrackRequest.LoantrackDtl[cnt1].Tenure + "','" + _lntrackRequest.LoantrackDtl[cnt1].EMI + "',to_date('" + _lntrackRequest.LoantrackDtl[cnt1].LOAN_DT.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _lntrackRequest.LoantrackDtl[cnt1].Balance + "','" + _lntrackRequest.LoantrackDtl[cnt1].EMI_PAID + "','" + _lntrackRequest.LoantrackDtl[cnt1].BOUNCE_DETAILS + "','" + _lntrackRequest.ENTERED_BY + "',sysdate)");
                    }

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into LOS_LOANTRACK_DTL_HIS select * from LOS_LOANTRACK_DTL where application_id="+ _lntrackRequest.APPLICATION_ID +" and product_id="+ _lntrackRequest.PRODUCT_ID +"");
                    _CMD.Add("delete from LOS_LOANTRACK_DTL where application_id=" + _lntrackRequest.APPLICATION_ID + " and product_id=" + _lntrackRequest.PRODUCT_ID + "");
                    //_CMD.Add("insert into LOS_LOANTRACK_DTL(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,ACCOUNT_NO,APPLICANT_NAME,BANK_NAME,LOAN_AMT,PRODUCT,TENURE,EMI,LOAN_START_DATE,CURR_BALANCE,EMI_PAID,BOUNCE_DTLS,ENTERED_BY,TRA_DT)values(" + _lntrackRequest.APPLICATION_ID + ",'" + _lntrackRequest.CustomerId + "'," + _lntrackRequest.PRODUCT_ID + "," + _lntrackRequest.ACCOUNT_NO + ",'" + _lntrackRequest.APPLICANT_NAME + "','" + _lntrackRequest.BANK_NAME + "','" + _lntrackRequest.Loan_Amount + "','" + _lntrackRequest.PRODUCT + "','" + _lntrackRequest.Tenure + "','" + _lntrackRequest.EMI + "',to_date('" + _lntrackRequest.LOAN_DT.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _lntrackRequest.Balance + "','" + _lntrackRequest.EMI_PAID + "','" + _lntrackRequest.BOUNCE_DETAILS + "','" + _lntrackRequest.ENTERED_BY + "',sysdate)");
                    for (int cnt1 = 0; cnt1 < _lntrackRequest.LoantrackDtl.Count; cnt1++)
                    {
                        _CMD.Add("insert into LOS_LOANTRACK_DTL(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,ACCOUNT_NO,APPLICANT_NAME,BANK_NAME,LOAN_AMT,PRODUCT,TENURE,EMI,LOAN_START_DATE,CURR_BALANCE,EMI_PAID,BOUNCE_DTLS,ENTERED_BY,TRA_DT)" +
                            "values(" + _lntrackRequest.APPLICATION_ID + ",'" + _lntrackRequest.CustomerId + "'," + _lntrackRequest.PRODUCT_ID + "," + _lntrackRequest.LoantrackDtl[cnt1].ACCOUNT_NO + ",'" + _lntrackRequest.LoantrackDtl[cnt1].APPLICANT_NAME + "','" + _lntrackRequest.LoantrackDtl[cnt1].BANK_NAME + "','" + _lntrackRequest.LoantrackDtl[cnt1].Loan_Amount + "','" + _lntrackRequest.LoantrackDtl[cnt1].PRODUCT + "','" + _lntrackRequest.LoantrackDtl[cnt1].Tenure + "','" + _lntrackRequest.LoantrackDtl[cnt1].EMI + "',to_date('" + _lntrackRequest.LoantrackDtl[cnt1].LOAN_DT.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _lntrackRequest.LoantrackDtl[cnt1].Balance + "','" + _lntrackRequest.LoantrackDtl[cnt1].EMI_PAID + "','" + _lntrackRequest.LoantrackDtl[cnt1].BOUNCE_DETAILS + "','" + _lntrackRequest.ENTERED_BY + "',sysdate)");
                    }

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                TATManager TatManager = new TATManager();
                TATEntryRequest TatRequest = new TATEntryRequest();
                TATResponse tATResponse = new TATResponse();
                TatRequest.WORK_START_TIME = DateTime.Now;
                TatRequest.APPLICATION_ID = Convert.ToInt32(_lntrackRequest.APPLICATION_ID);
                TatRequest.END_TIME = DateTime.Now;
                TatRequest.ASSIGNED_TIME = DateTime.Now;
                TatRequest.ENTERED_BY = _lntrackRequest.ENTERED_BY;
                TatRequest.FUNCTION_ID = _lntrackRequest.FunctionID;
                TatRequest.FIRM_ID = _lntrackRequest.firmid;
                TatRequest.PRODUCT_ID = _lntrackRequest.PRODUCT_ID;
                tATResponse = TatManager.AddTATEntry(TatRequest);
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _lntrackRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }

        public CAMReportResponse AddNetWorthDtls(NetWorthDtlRequest _netwrthRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_networth_dtl where application_id = " + _netwrthRequest.APPLICATION_ID + " and product_id = " + _netwrthRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    for (int cnt1 = 0; cnt1 < _netwrthRequest.NetWorthDtl.Count; cnt1++)
                    {
                        _CMD.Add("insert into los_networth_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,PART_ID,IF_OTHERS,TYPE,WORTH_AMOUNT,ENTERED_BY,TRA_DT,REMARKS)" +
                        "values(" + _netwrthRequest.APPLICATION_ID + ",'" + _netwrthRequest.NetWorthDtl[cnt1].CustomerId + "'," + _netwrthRequest.PRODUCT_ID + "," + _netwrthRequest.NetWorthDtl[cnt1].PARTICULAR_ID + ",'" + _netwrthRequest.NetWorthDtl[cnt1].OTHERS + "','" + _netwrthRequest.NetWorthDtl[cnt1].TYPE + "','" + _netwrthRequest.NetWorthDtl[cnt1].Amount + "','" + _netwrthRequest.ENTERED_BY + "',sysdate,'"+ _netwrthRequest.REMARKS + "')");
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into LOS_NETWORTH_DTL_HIS select * from los_networth_dtl where application_id=" + _netwrthRequest.APPLICATION_ID + " and product_id=" + _netwrthRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from los_networth_dtl where application_id=" + _netwrthRequest.APPLICATION_ID + " and product_id=" + _netwrthRequest.PRODUCT_ID + "");
                    //_CMD.Add("insert into los_networth_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,PART_ID,IF_OTHERS,TYPE,WORTH_AMOUNT,ENTERED_BY,TRA_DT)" +
                    //    "values(" + _netwrthRequest.APPLICATION_ID + ",'" + _netwrthRequest.CustomerId + "'," + _netwrthRequest.PRODUCT_ID + "," + _netwrthRequest.PARTICULAR_ID + ",'" + _netwrthRequest.OTHERS + "','" + _netwrthRequest.TYPE + "','" + _netwrthRequest.Amount + "','" + _netwrthRequest.ENTERED_BY + "',sysdate)");

                    for (int cnt1 = 0; cnt1 < _netwrthRequest.NetWorthDtl.Count; cnt1++)
                    {
                        _CMD.Add("insert into los_networth_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,PART_ID,IF_OTHERS,TYPE,WORTH_AMOUNT,ENTERED_BY,TRA_DT,REMARKS)" +
                        "values(" + _netwrthRequest.APPLICATION_ID + ",'" + _netwrthRequest.NetWorthDtl[cnt1].CustomerId + "'," + _netwrthRequest.PRODUCT_ID + "," + _netwrthRequest.NetWorthDtl[cnt1].PARTICULAR_ID + ",'" + _netwrthRequest.NetWorthDtl[cnt1].OTHERS + "','" + _netwrthRequest.NetWorthDtl[cnt1].TYPE + "','" + _netwrthRequest.NetWorthDtl[cnt1].Amount + "','" + _netwrthRequest.ENTERED_BY + "',sysdate,'" + _netwrthRequest.REMARKS + "')");
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                TATManager TatManager = new TATManager();
                TATEntryRequest TatRequest = new TATEntryRequest();
                TATResponse tATResponse = new TATResponse();
                TatRequest.WORK_START_TIME = DateTime.Now;
                TatRequest.APPLICATION_ID = Convert.ToInt32(_netwrthRequest.APPLICATION_ID);
                TatRequest.END_TIME = DateTime.Now;
                TatRequest.ASSIGNED_TIME = DateTime.Now;
                TatRequest.ENTERED_BY = _netwrthRequest.ENTERED_BY;
                TatRequest.FUNCTION_ID = _netwrthRequest.FunctionID;
                TatRequest.FIRM_ID = _netwrthRequest.firmid;
                TatRequest.PRODUCT_ID = _netwrthRequest.PRODUCT_ID;
                tATResponse = TatManager.AddTATEntry(TatRequest);
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _netwrthRequest.ToString(), ex.Message.ToString(), null);

            }

            return lntrackResponse;
        }

        public CAMReportResponse AddITRDtls(ITRDtlRequest _itrRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_itr_dtl where application_id = " + _itrRequest.APPLICATION_ID + " and product_id = " + _itrRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_itr_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,AY,DT_ITR_FILING,TOT_INCOME,TAX_SAVINGS,TAX_TOTINCOME,TAX_ADVANCE,TDS,CHALLAN,SALES_REVEN,NET_PROFIT,ENTERED_BY,TRA_DT)" +
                        "values(" + _itrRequest.APPLICATION_ID + ",'" + _itrRequest.CustomerId + "'," + _itrRequest.PRODUCT_ID + ",'" + _itrRequest.AY + "',to_date('" + _itrRequest.ITRFILING_DT.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _itrRequest.TotalIncome + "','" + _itrRequest.TaxSavings + "','"+ _itrRequest.TaxTotalInc +"','"+ _itrRequest.TaxAdvance + "','" + _itrRequest.TDS + "','" + _itrRequest.Challan + "','"+ _itrRequest.Gross +"','"+ _itrRequest.NetProfit +"','" + _itrRequest.ENTERED_BY + "',sysdate)");

                    for (int cnt1 = 0; cnt1 < _itrRequest.ITRIncDtl.Count; cnt1++)
                    {
                        _CMD.Add("insert into los_itr_inc_dtl(APPLICATION_ID,INCOME_ID,INCOME_AMT)" +
                        "values(" + _itrRequest.ITRIncDtl[cnt1].APPLICATION_ID + "," + _itrRequest.ITRIncDtl[cnt1].INCOME_ID + ",'" + _itrRequest.ITRIncDtl[cnt1].INCOME_AMOUNT + "')");
                    }
                    

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into LOS_ITR_DTL_HIS select * from los_itr_dtl where application_id=" + _itrRequest.APPLICATION_ID + " and product_id=" + _itrRequest.PRODUCT_ID + "");
                    _CMD.Add("insert into LOS_ITR_INC_DTL_HIS select * from LOS_ITR_INC_DTL where application_id=" + _itrRequest.APPLICATION_ID + "");
                    _CMD.Add("delete from los_itr_dtl where application_id=" + _itrRequest.APPLICATION_ID + " and product_id=" + _itrRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from LOS_ITR_INC_DTL where application_id=" + _itrRequest.APPLICATION_ID + "");

                    _CMD.Add("insert into los_itr_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,AY,DT_ITR_FILING,TOT_INCOME,TAX_SAVINGS,TAX_TOTINCOME,TAX_ADVANCE,TDS,CHALLAN,SALES_REVEN,NET_PROFIT,ENTERED_BY,TRA_DT)" +
                         "values(" + _itrRequest.APPLICATION_ID + ",'" + _itrRequest.CustomerId + "'," + _itrRequest.PRODUCT_ID + ",'" + _itrRequest.AY + "',to_date('" + _itrRequest.ITRFILING_DT.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _itrRequest.TotalIncome + "','" + _itrRequest.TaxSavings + "','" + _itrRequest.TaxTotalInc + "','" + _itrRequest.TaxAdvance + "','" + _itrRequest.TDS + "','" + _itrRequest.Challan + "','" + _itrRequest.Gross + "','" + _itrRequest.NetProfit + "','" + _itrRequest.ENTERED_BY + "',sysdate)");

                    for (int cnt1 = 0; cnt1 < _itrRequest.ITRIncDtl.Count; cnt1++)
                    {
                        _CMD.Add("insert into los_itr_inc_dtl(APPLICATION_ID,INCOME_ID,INCOME_AMT)" +
                        "values(" + _itrRequest.ITRIncDtl[cnt1].APPLICATION_ID + "," + _itrRequest.ITRIncDtl[cnt1].INCOME_ID + ",'" + _itrRequest.ITRIncDtl[cnt1].INCOME_AMOUNT + "')");
                    }

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _itrRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }

        public CAMReportResponse AddLegalDtls(LegalDtlRequest _legalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_legal_dtl where application_id = " + _legalRequest.APPLICATION_ID + " and product_id = " + _legalRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_legal_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,OPINION_BY,COMP_ORNOT,DEVIATION,DEV_REASON,OTHR_COMMENT,ENTERED_BY,TRA_DT)" +
                        "values(" + _legalRequest.APPLICATION_ID + ",'" + _legalRequest.CustomerId + "'," + _legalRequest.PRODUCT_ID + ",'" + _legalRequest.OpinionBy + "','" + _legalRequest.CompliedBy + "','" + _legalRequest.Deviation + "','" + _legalRequest.DeviationReason + "','" + _legalRequest.Remarks + "','" + _legalRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_legal_dtl_his select * from los_legal_dtl where application_id=" + _legalRequest.APPLICATION_ID + " and product_id=" + _legalRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from los_legal_dtl where application_id=" + _legalRequest.APPLICATION_ID + " and product_id=" + _legalRequest.PRODUCT_ID + "");

                    _CMD.Add("insert into los_legal_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,OPINION_BY,COMP_ORNOT,DEVIATION,DEV_REASON,OTHR_COMMENT,ENTERED_BY,TRA_DT)" +
                        "values(" + _legalRequest.APPLICATION_ID + ",'" + _legalRequest.CustomerId + "'," + _legalRequest.PRODUCT_ID + ",'" + _legalRequest.OpinionBy + "','" + _legalRequest.CompliedBy + "','" + _legalRequest.Deviation + "','" + _legalRequest.DeviationReason + "','" + _legalRequest.Remarks + "','" + _legalRequest.ENTERED_BY + "',sysdate)");


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _legalRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }

        public CAMReportResponse AddCollSecurityDtls(CollSecDtlRequest _collsecRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_collsec_dtl where application_id = " + _collsecRequest.APPLICATION_ID + " and product_id = " + _collsecRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_collsec_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,PROP_ADDR,PROP_TYPE,EXTENT,DISTRESS_VAL,PROP_OWNER,REL_ID,LTV,REMARKS,ENTERED_BY,TRA_DT,STATUS_ID)" +
                        "values(" + _collsecRequest.APPLICATION_ID + ",'" + _collsecRequest.CustomerId + "'," + _collsecRequest.PRODUCT_ID + ",'" + _collsecRequest.PropAddr + "','" + _collsecRequest.PropType + "','" + _collsecRequest.Extent + "','" + _collsecRequest.DistressVal + "','" + _collsecRequest.PropOwner + "',"+ _collsecRequest.RELATION_ID +",'"+ _collsecRequest.LTV +"','"+ _collsecRequest.Remarks +"','" + _collsecRequest.ENTERED_BY + "',sysdate,"+ _collsecRequest.status_id+ ")");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_collsec_dtl_his select * from los_collsec_dtl where application_id=" + _collsecRequest.APPLICATION_ID + " and product_id=" + _collsecRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from los_collsec_dtl where application_id=" + _collsecRequest.APPLICATION_ID + " and product_id=" + _collsecRequest.PRODUCT_ID + "");

                    _CMD.Add("insert into los_collsec_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,PROP_ADDR,PROP_TYPE,EXTENT,DISTRESS_VAL,PROP_OWNER,REL_ID,LTV,REMARKS,ENTERED_BY,TRA_DT,status_id)" +
                         "values(" + _collsecRequest.APPLICATION_ID + ",'" + _collsecRequest.CustomerId + "'," + _collsecRequest.PRODUCT_ID + ",'" + _collsecRequest.PropAddr + "','" + _collsecRequest.PropType + "','" + _collsecRequest.Extent + "','" + _collsecRequest.DistressVal + "','" + _collsecRequest.PropOwner + "'," + _collsecRequest.RELATION_ID + ",'" + _collsecRequest.LTV + "','" + _collsecRequest.Remarks + "','" + _collsecRequest.ENTERED_BY + "',sysdate,"+ _collsecRequest.status_id+ ")");


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _collsecRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }

        public CAMReportResponse AddBusiProfileDtls(BusiProfileDtlRequest _busprofRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            int applicationCount;
            CAMReportResponse lntrackResponse = new CAMReportResponse();
            applicationCount = objDbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_status=0 and application_id=" + _busprofRequest.APPLICATION_ID, DbConnectionHandler.SQLMode.Query, null);
            if (applicationCount > 0)
            {
                lntrackResponse.status.code = APIStatus.no_Data_Found;
                lntrackResponse.status.message = "No Data Found";
                lntrackResponse.status.flag = ProcessStatus.success;
                return lntrackResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_busprof_dtl where application_id = " + _busprofRequest.APPLICATION_ID + " and product_id = " + _busprofRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    for (int cnt1 = 0; cnt1 < _busprofRequest.BusiProfileDtlList.Count; cnt1++)
                    {                        

                        _CMD.Add("insert into los_busprof_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,OWNER_STATUS,SHARE_PER,AVG_SALES,MARGIN,STOCK_VAL,PUR_FROM,PUR_FREQ,NO_EMP,CLIENT_DTL,REMARKS,ENTERED_BY,TRA_DT,BUSI_NAME,CUST_TYPE)" +
                        "values(" + _busprofRequest.APPLICATION_ID + ",'" + _busprofRequest.BusiProfileDtlList[cnt1].CustomerId + "'," + _busprofRequest.PRODUCT_ID + ",'" + _busprofRequest.BusiProfileDtlList[cnt1].OWNER_STATUS + "','" + _busprofRequest.BusiProfileDtlList[cnt1].SHARE_PER + "','" + _busprofRequest.BusiProfileDtlList[cnt1].AVG_SALES + "','" + _busprofRequest.BusiProfileDtlList[cnt1].MARGIN + "','" + _busprofRequest.BusiProfileDtlList[cnt1].STOCK_VAL + "','" + _busprofRequest.BusiProfileDtlList[cnt1].PUR_FROM + "','" + _busprofRequest.BusiProfileDtlList[cnt1].PUR_FREQ + "'," + _busprofRequest.BusiProfileDtlList[cnt1].NOOF_EMP + ",'" + _busprofRequest.BusiProfileDtlList[cnt1].CLIENT_DTL + "','" + _busprofRequest.BusiProfileDtlList[cnt1].Remarks + "','" + _busprofRequest.ENTERED_BY + "',sysdate,'"+ _busprofRequest.BusiProfileDtlList[cnt1].BUSINESS_NAME + "','" + _busprofRequest.BusiProfileDtlList[cnt1].CUST_TYPE + "')");

                    }

                    

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_busprof_dtl_his select * from los_busprof_dtl where application_id=" + _busprofRequest.APPLICATION_ID + " and product_id=" + _busprofRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from los_busprof_dtl where application_id=" + _busprofRequest.APPLICATION_ID + " and product_id=" + _busprofRequest.PRODUCT_ID + "");

                    for (int cnt1 = 0; cnt1 < _busprofRequest.BusiProfileDtlList.Count; cnt1++)
                    {

                        _CMD.Add("insert into los_busprof_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,OWNER_STATUS,SHARE_PER,AVG_SALES,MARGIN,STOCK_VAL,PUR_FROM,PUR_FREQ,NO_EMP,CLIENT_DTL,REMARKS,ENTERED_BY,TRA_DT,BUSI_NAME,CUST_TYPE)" +
                      "values(" + _busprofRequest.APPLICATION_ID + ",'" + _busprofRequest.BusiProfileDtlList[cnt1].CustomerId + "'," + _busprofRequest.PRODUCT_ID + ",'" + _busprofRequest.BusiProfileDtlList[cnt1].OWNER_STATUS + "','" + _busprofRequest.BusiProfileDtlList[cnt1].SHARE_PER + "','" + _busprofRequest.BusiProfileDtlList[cnt1].AVG_SALES + "','" + _busprofRequest.BusiProfileDtlList[cnt1].MARGIN + "','" + _busprofRequest.BusiProfileDtlList[cnt1].STOCK_VAL + "','" + _busprofRequest.BusiProfileDtlList[cnt1].PUR_FROM + "','" + _busprofRequest.BusiProfileDtlList[cnt1].PUR_FREQ + "'," + _busprofRequest.BusiProfileDtlList[cnt1].NOOF_EMP + ",'" + _busprofRequest.BusiProfileDtlList[cnt1].CLIENT_DTL + "','" + _busprofRequest.BusiProfileDtlList[cnt1].Remarks + "','" + _busprofRequest.ENTERED_BY + "',sysdate,'" + _busprofRequest.BusiProfileDtlList[cnt1].BUSINESS_NAME + "','" + _busprofRequest.BusiProfileDtlList[cnt1].CUST_TYPE + "')");

                    }
                    //_CMD.Add("insert into los_busprof_dtl(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,OWNER_STATUS,SHARE_PER,AVG_SALES,MARGIN,STOCK_VAL,PUR_FROM,PUR_FREQ,NO_EMP,CLIENT_DTL,REMARKS,ENTERED_BY,TRA_DT)" +
                    //"values(" + _busprofRequest.APPLICATION_ID + ",'" + _busprofRequest.CustomerId + "'," + _busprofRequest.PRODUCT_ID + ",'" + _busprofRequest.OWNER_STATUS + "','" + _busprofRequest.SHARE_PER + "','" + _busprofRequest.AVG_SALES + "','" + _busprofRequest.MARGIN + "','" + _busprofRequest.STOCK_VAL + "','" + _busprofRequest.PUR_FROM + "','" + _busprofRequest.PUR_FREQ + "'," + _busprofRequest.NOOF_EMP + ",'" + _busprofRequest.CLIENT_DTL + "','" + _busprofRequest.Remarks + "','" + _busprofRequest.ENTERED_BY + "',sysdate)");


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                TATManager TatManager = new TATManager();
                TATEntryRequest TatRequest = new TATEntryRequest();
                TATResponse tATResponse = new TATResponse();
                TatRequest.WORK_START_TIME = DateTime.Now;
                TatRequest.APPLICATION_ID = Convert.ToInt32(_busprofRequest.APPLICATION_ID);
                TatRequest.END_TIME = DateTime.Now;
                TatRequest.ASSIGNED_TIME = DateTime.Now;
                TatRequest.ENTERED_BY = _busprofRequest.ENTERED_BY;
                TatRequest.FUNCTION_ID = _busprofRequest.FunctionID;
                TatRequest.FIRM_ID = _busprofRequest.firmid;
                TatRequest.PRODUCT_ID = _busprofRequest.PRODUCT_ID;
                tATResponse = TatManager.AddTATEntry(TatRequest);
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _busprofRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }

        public CAMReportResponse AddFinancialDtls(FinancialDtlRequest _finRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from los_financial_data where application_id = " + _finRequest.APPLICATION_ID + " and product_id = " + _finRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_financial_data(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,TOT_TURN_GST,TOT_TURN_OTHERS,AVG_TURN_GST,AVG_TURN_OTHERS,REMARKS,ENTERED_BY,TRA_DT)" +
                        "values(" + _finRequest.APPLICATION_ID + ",'" + _finRequest.CustomerId + "'," + _finRequest.PRODUCT_ID + ",'" + _finRequest.TOTAL_TURN_GST+ "','" + _finRequest.TOTAL_TURN_OTHERS + "','" + _finRequest.AVG_TURN_GST + "','" + _finRequest.AVG_TURN_OTHERS + "','" + _finRequest.Remarks + "','" + _finRequest.ENTERED_BY + "',sysdate)");

                    for (int cnt1 = 0; cnt1 < _finRequest.FinDtlList.Count; cnt1++)
                    {
                        _CMD.Add("insert into los_financial_dtl(APPLICATION_ID,MONTH,YEAR,TURNOVER_GST,TURNOVER_OTHERS)" +
                        "values(" + _finRequest.FinDtlList[cnt1].APPLICATION_ID + ",'" + _finRequest.FinDtlList[cnt1].Month + "','" + _finRequest.FinDtlList[cnt1].Year + "','"+ _finRequest.FinDtlList[cnt1].TURN_GST +"','"+ _finRequest.FinDtlList[cnt1].TURN_OTHERS +"')");
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into los_financial_data_his select * from los_financial_data where application_id=" + _finRequest.APPLICATION_ID + " and product_id=" + _finRequest.PRODUCT_ID + "");
                    _CMD.Add("insert into los_financial_dtl_his select * from los_financial_dtl where application_id=" + _finRequest.APPLICATION_ID + "");
                    _CMD.Add("delete from los_financial_data where application_id=" + _finRequest.APPLICATION_ID + " and product_id=" + _finRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from los_financial_dtl where application_id=" + _finRequest.APPLICATION_ID + "");

                    _CMD.Add("insert into los_financial_data(APPLICATION_ID,CUSTOMER_ID,PRODUCT_ID,TOT_TURN_GST,TOT_TURN_OTHERS,AVG_TURN_GST,AVG_TURN_OTHERS,REMARKS,ENTERED_BY,TRA_DT)" +
                        "values(" + _finRequest.APPLICATION_ID + ",'" + _finRequest.CustomerId + "'," + _finRequest.PRODUCT_ID + ",'" + _finRequest.TOTAL_TURN_GST + "','" + _finRequest.TOTAL_TURN_OTHERS + "','" + _finRequest.AVG_TURN_GST + "','" + _finRequest.AVG_TURN_OTHERS + "','" + _finRequest.Remarks + "','" + _finRequest.ENTERED_BY + "',sysdate)");

                    for (int cnt1 = 0; cnt1 < _finRequest.FinDtlList.Count; cnt1++)
                    {
                        _CMD.Add("insert into los_financial_dtl(APPLICATION_ID,MONTH,YEAR,TURNOVER_GST,TURNOVER_OTHERS)" +
                        "values(" + _finRequest.FinDtlList[cnt1].APPLICATION_ID + ",'" + _finRequest.FinDtlList[cnt1].Month + "','" + _finRequest.FinDtlList[cnt1].Year + "','" + _finRequest.FinDtlList[cnt1].TURN_GST + "','" + _finRequest.FinDtlList[cnt1].TURN_OTHERS + "')");
                    }


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _finRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }

        public CollateralSecResponse GetCollateral(CollateralSecurity collateralSecurity)
        {
            CollateralSecResponse collSecResponse = new CollateralSecResponse();
            try
            {
                string query;
                 query= "select * from los_collsec_dtl where APPLICATION_ID="+ collateralSecurity.APPLICATION_ID+ " and PRODUCT_ID="+ collateralSecurity.PRODUCT_ID+ "and status_id="+ collateralSecurity.status_id+ "";
                List<CollSecDtlProperties> collsecdtlList = objDbConnectionHandler.GetRecords<CollSecDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if(collsecdtlList.Count>0)
                {
                    collSecResponse.status.code = APIStatus.success;
                    collSecResponse.status.message = "Success";
                    collSecResponse.status.flag = ProcessStatus.success;
                    return collSecResponse;
                }
                else
                {
                    collSecResponse.status.code =  APIStatus.no_Data_Found;
                    collSecResponse.status.message = "No data found";
                    collSecResponse.status.flag = ProcessStatus.failed;
                    return collSecResponse;
                }
               
            }
            catch (Exception ex)
            {
                collSecResponse.status.code = APIStatus.exception;
                collSecResponse.status.message = "Internal Server Error";
                collSecResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", collateralSecurity.ToString(), ex.Message.ToString(), null);

                return collSecResponse;
            }
        }

        public LoanTrackDtlResponse GetLoanTrackDtls(LoanTrackDetail loanTrackDetail)
        {
            LoanTrackDtlResponse loanTrackResponse = new LoanTrackDtlResponse();
            try
            {
                string query;
                query = "select * from los_loantrack_dtl where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + " and PRODUCT_ID=" + loanTrackDetail.PRODUCT_ID + "";
                List<LoanTrackDtlProperties> loantrackdtlList = objDbConnectionHandler.GetRecords<LoanTrackDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loantrackdtlList.Count > 0)
                {
                    loanTrackResponse.status.code = APIStatus.success;
                    loanTrackResponse.status.message = "Success";
                    loanTrackResponse.status.flag = ProcessStatus.success;
                    return loanTrackResponse;
                }
                else
                {
                    loanTrackResponse.status.code = APIStatus.no_Data_Found;
                    loanTrackResponse.status.message = "No data found";
                    loanTrackResponse.status.flag = ProcessStatus.failed;
                    return loanTrackResponse;
                }

            }
            catch (Exception ex)
            {
                loanTrackResponse.status.code = APIStatus.exception;
                loanTrackResponse.status.message = "Internal Server Error";
                loanTrackResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", loanTrackDetail.ToString(), ex.Message.ToString(), null);

                return loanTrackResponse;
            }
        }
        public NetWorthDtlResponse GetNetWorthDtls(LoanTrackDetail loanTrackDetail)
        {
            NetWorthDtlResponse netWorthDtlResponse = new NetWorthDtlResponse();
            try
            {
                string query;
                query = "select * from los_networth_dtl where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + " and PRODUCT_ID=" + loanTrackDetail.PRODUCT_ID + "";
                List<NetWorthDtlProperties> netwrthdtlList = objDbConnectionHandler.GetRecords<NetWorthDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (netwrthdtlList.Count > 0)
                {
                    netWorthDtlResponse.status.code = APIStatus.success;
                    netWorthDtlResponse.status.message = "Success";
                    netWorthDtlResponse.status.flag = ProcessStatus.success;
                    return netWorthDtlResponse;
                }
                else
                {
                    netWorthDtlResponse.status.code = APIStatus.no_Data_Found;
                    netWorthDtlResponse.status.message = "No data found";
                    netWorthDtlResponse.status.flag = ProcessStatus.failed;
                    return netWorthDtlResponse;
                }

            }
            catch (Exception ex)
            {
                netWorthDtlResponse.status.code = APIStatus.exception;
                netWorthDtlResponse.status.message = "Internal Server Error";
                netWorthDtlResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", loanTrackDetail.ToString(), ex.Message.ToString(), null);

                return netWorthDtlResponse;
            }
        }


        public ITRDtlsResponse GetITRDtls(LoanTrackDetail loanTrackDetail)
        {
            ITRDtlsResponse iTRDtlsResponse = new ITRDtlsResponse();
            try
            {
                string query1 = "select * from los_itr_dtl where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + " and PRODUCT_ID=" + loanTrackDetail.PRODUCT_ID + "";
                string query2 = "select * from LOS_ITR_INC_DTL where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + "";
                List<ITRProperties> itrList = objDbConnectionHandler.GetRecords<ITRProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<ITRIncomeProperties> itrincList = objDbConnectionHandler.GetRecords<ITRIncomeProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                if (itrList.Count > 0)
                {
                    iTRDtlsResponse.status.code = APIStatus.success;
                    iTRDtlsResponse.status.message = "Success";
                    iTRDtlsResponse.status.flag = ProcessStatus.success;
                    return iTRDtlsResponse;
                }
                else
                {
                    iTRDtlsResponse.status.code = APIStatus.no_Data_Found;
                    iTRDtlsResponse.status.message = "No data found";
                    iTRDtlsResponse.status.flag = ProcessStatus.failed;
                    return iTRDtlsResponse;
                }

            }
            catch (Exception ex)
            {
                iTRDtlsResponse.status.code = APIStatus.exception;
                iTRDtlsResponse.status.message = "Internal Server Error";
                iTRDtlsResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", loanTrackDetail.ToString(), ex.Message.ToString(), null);

                return iTRDtlsResponse;
            }
        }


        public LegalDtlResponse GetLegalDtls(LoanTrackDetail loanTrackDetail)
        {
            LegalDtlResponse legalDtlResponse = new LegalDtlResponse();
            try
            {
                string query = "select * from los_legal_dtl where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + " and PRODUCT_ID=" + loanTrackDetail.PRODUCT_ID + "";
              
                List<LegalDtlProperties> legaldtlList = objDbConnectionHandler.GetRecords<LegalDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
               
                if (legaldtlList.Count > 0)
                {
                    legalDtlResponse.status.code = APIStatus.success;
                    legalDtlResponse.status.message = "Success";
                    legalDtlResponse.status.flag = ProcessStatus.success;
                    return legalDtlResponse;
                }
                else
                {
                    legalDtlResponse.status.code = APIStatus.no_Data_Found;
                    legalDtlResponse.status.message = "No data found";
                    legalDtlResponse.status.flag = ProcessStatus.failed;
                    return legalDtlResponse;
                }

            }
            catch (Exception ex)
            {
                legalDtlResponse.status.code = APIStatus.exception;
                legalDtlResponse.status.message = "Internal Server Error";
                legalDtlResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", loanTrackDetail.ToString(), ex.Message.ToString(), null);

                return legalDtlResponse;
            }
        }


        public BusiProfileResponse GetBusiProfileDtls(LoanTrackDetail loanTrackDetail)
        {
            BusiProfileResponse busiProfileResponse = new BusiProfileResponse();
            try
            {
                string query = "select * from los_busprof_dtl where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + " and PRODUCT_ID=" + loanTrackDetail.PRODUCT_ID + "";

                List<BusiProfileProperties> busprofList = objDbConnectionHandler.GetRecords<BusiProfileProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (busprofList.Count > 0)
                {
                    busiProfileResponse.status.code = APIStatus.success;
                    busiProfileResponse.status.message = "Success";
                    busiProfileResponse.status.flag = ProcessStatus.success;
                    return busiProfileResponse;
                }
                else
                {
                    busiProfileResponse.status.code = APIStatus.no_Data_Found;
                    busiProfileResponse.status.message = "No data found";
                    busiProfileResponse.status.flag = ProcessStatus.failed;
                    return busiProfileResponse;
                }

            }
            catch (Exception ex)
            {
                busiProfileResponse.status.code = APIStatus.exception;
                busiProfileResponse.status.message = "Internal Server Error";
                busiProfileResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", loanTrackDetail.ToString(), ex.Message.ToString(), null);

                return busiProfileResponse;
            }
        }

        public FinancialDataResponse GetFinancialDtls(LoanTrackDetail loanTrackDetail)
        {
            FinancialDataResponse financialDataResponse = new FinancialDataResponse();
            try
            {
                string query1 = "select * from los_financial_data where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + " and PRODUCT_ID=" + loanTrackDetail.PRODUCT_ID + "";
                string query2 = "select * from los_financial_dtl where APPLICATION_ID=" + loanTrackDetail.APPLICATION_ID + "";
                List<FinancialDataProperties> itrList = objDbConnectionHandler.GetRecords<FinancialDataProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<FinancialDataMonthProperties> itrincList = objDbConnectionHandler.GetRecords<FinancialDataMonthProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                if (itrList.Count > 0)
                {
                    financialDataResponse.status.code = APIStatus.success;
                    financialDataResponse.status.message = "Success";
                    financialDataResponse.status.flag = ProcessStatus.success;
                    return financialDataResponse;
                }
                else
                {
                    financialDataResponse.status.code = APIStatus.no_Data_Found;
                    financialDataResponse.status.message = "No data found";
                    financialDataResponse.status.flag = ProcessStatus.failed;
                    return financialDataResponse;
                }

            }
            catch (Exception ex)
            {
                financialDataResponse.status.code = APIStatus.exception;
                financialDataResponse.status.message = "Internal Server Error";
                financialDataResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", loanTrackDetail.ToString(), ex.Message.ToString(), null);

                return financialDataResponse;
            }
        }

        public CAMReportResponse AddCustProfileDtls(CustomerProfileDtlRequest _custprofRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CAMReportResponse lntrackResponse = new CAMReportResponse();
            int applicationCount;
            applicationCount = objDbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_status=0 and application_id=" + _custprofRequest.APPLICATION_ID, DbConnectionHandler.SQLMode.Query, null);
            if (applicationCount > 0)
            {
                lntrackResponse.status.code = APIStatus.no_Data_Found;
                lntrackResponse.status.message = "No Data Found";
                lntrackResponse.status.flag = ProcessStatus.success;
                return lntrackResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOS_CUSTPROF_DTL where application_id = " + _custprofRequest.APPLICATION_ID + " and product_id = " + _custprofRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();


                    for (int cnt1 = 0; cnt1 < _custprofRequest.CustProfileDtlList.Count; cnt1++)
                    {
                        _CMD.Add("insert into LOS_CUSTPROF_DTL(APPLICATION_ID,PRODUCT_ID,CUSTOMER_ID,CUST_NAME,DOB,RES_ADDR,POST_OFFICE,RES_YRS,OWNER_STATUS,LOCALITY,LANDMARK,GL_STATUS,GL_CUST_ID,NATURE_BUS,NOOFYRS_BUS,TOTEXP,QUAL,MARITAL_STATUS,NO_EARNMEB,NO_DEP,PHONE,CUST_TYPE,ENTERED_BY,TRA_DT)" +
                         "values('" + _custprofRequest.APPLICATION_ID + "'," + _custprofRequest.PRODUCT_ID + ",'" + _custprofRequest.CustProfileDtlList[cnt1].CustomerId + "','" + _custprofRequest.CustProfileDtlList[cnt1].CUSTOMER_NAME + "',to_date('" + _custprofRequest.CustProfileDtlList[cnt1].DOB.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _custprofRequest.CustProfileDtlList[cnt1].ADDRESS + "','" + _custprofRequest.CustProfileDtlList[cnt1].POSTOFFICE + "','" + _custprofRequest.CustProfileDtlList[cnt1].RESYRS + "','" + _custprofRequest.CustProfileDtlList[cnt1].OWNER_STATUS + "','" + _custprofRequest.CustProfileDtlList[cnt1].LOCALITY + "','" + _custprofRequest.CustProfileDtlList[cnt1].LANDMARK + "'," + _custprofRequest.CustProfileDtlList[cnt1].GLSTATUS + ",'" + _custprofRequest.CustProfileDtlList[cnt1].GLCustomerID + "','" + _custprofRequest.CustProfileDtlList[cnt1].NATUREOFBUS + "','" + _custprofRequest.CustProfileDtlList[cnt1].NOOFYRSCURRBUS + "','" + _custprofRequest.CustProfileDtlList[cnt1].TOTEXP + "','" + _custprofRequest.CustProfileDtlList[cnt1].QUALIFICATION + "',"+ _custprofRequest.CustProfileDtlList[cnt1].MARITAL + "," + _custprofRequest.CustProfileDtlList[cnt1].NOOFEARNMEMB + "," + _custprofRequest.CustProfileDtlList[cnt1].NOOFDEP + ",'" + _custprofRequest.CustProfileDtlList[cnt1].PHONE + "','" + _custprofRequest.CustProfileDtlList[cnt1].CUST_TYPE + "','" + _custprofRequest.ENTERED_BY + "',sysdate)");
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Insertion Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into LOS_CUSTPROF_DTL_HIS select * from LOS_CUSTPROF_DTL where application_id=" + _custprofRequest.APPLICATION_ID + " and product_id=" + _custprofRequest.PRODUCT_ID + "");
                    _CMD.Add("delete from LOS_CUSTPROF_DTL where application_id=" + _custprofRequest.APPLICATION_ID + " and product_id=" + _custprofRequest.PRODUCT_ID + "");

                    for (int cnt1 = 0; cnt1 < _custprofRequest.CustProfileDtlList.Count; cnt1++)
                    {
                        _CMD.Add("insert into LOS_CUSTPROF_DTL(APPLICATION_ID,PRODUCT_ID,CUSTOMER_ID,CUST_NAME,DOB,RES_ADDR,POST_OFFICE,RES_YRS,OWNER_STATUS,LOCALITY,LANDMARK,GL_STATUS,GL_CUST_ID,NATURE_BUS,NOOFYRS_BUS,TOTEXP,QUAL,MARITAL_STATUS,NO_EARNMEB,NO_DEP,PHONE,CUST_TYPE,ENTERED_BY,TRA_DT)" +
                         "values('" + _custprofRequest.APPLICATION_ID + "'," + _custprofRequest.PRODUCT_ID + ",'" + _custprofRequest.CustProfileDtlList[cnt1].CustomerId + "','" + _custprofRequest.CustProfileDtlList[cnt1].CUSTOMER_NAME + "',to_date('" + _custprofRequest.CustProfileDtlList[cnt1].DOB.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'),'" + _custprofRequest.CustProfileDtlList[cnt1].ADDRESS + "','" + _custprofRequest.CustProfileDtlList[cnt1].POSTOFFICE + "','" + _custprofRequest.CustProfileDtlList[cnt1].RESYRS + "','" + _custprofRequest.CustProfileDtlList[cnt1].OWNER_STATUS + "','" + _custprofRequest.CustProfileDtlList[cnt1].LOCALITY + "','" + _custprofRequest.CustProfileDtlList[cnt1].LANDMARK + "'," + _custprofRequest.CustProfileDtlList[cnt1].GLSTATUS + ",'" + _custprofRequest.CustProfileDtlList[cnt1].GLCustomerID + "','" + _custprofRequest.CustProfileDtlList[cnt1].NATUREOFBUS + "','" + _custprofRequest.CustProfileDtlList[cnt1].NOOFYRSCURRBUS + "','" + _custprofRequest.CustProfileDtlList[cnt1].TOTEXP + "','" + _custprofRequest.CustProfileDtlList[cnt1].QUALIFICATION + "',"+ _custprofRequest.CustProfileDtlList[cnt1].MARITAL + "," + _custprofRequest.CustProfileDtlList[cnt1].NOOFEARNMEMB + "," + _custprofRequest.CustProfileDtlList[cnt1].NOOFDEP + ",'" + _custprofRequest.CustProfileDtlList[cnt1].PHONE + "','" + _custprofRequest.CustProfileDtlList[cnt1].CUST_TYPE + "','" + _custprofRequest.ENTERED_BY + "',sysdate)");
                    }


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        lntrackResponse.status.code = APIStatus.success;
                        lntrackResponse.status.message = "Success";
                        lntrackResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        lntrackResponse.status.code = APIStatus.failed;
                        lntrackResponse.status.message = "Updation Failed";
                        lntrackResponse.status.flag = ProcessStatus.failed;
                    }
                }
                TATManager TatManager = new TATManager();
                TATEntryRequest TatRequest = new TATEntryRequest();
                TATResponse tATResponse = new TATResponse();
                TatRequest.WORK_START_TIME = DateTime.Now;
                TatRequest.APPLICATION_ID = Convert.ToInt32(_custprofRequest.APPLICATION_ID);
                TatRequest.END_TIME = DateTime.Now;
                TatRequest.ASSIGNED_TIME = DateTime.Now;
                TatRequest.ENTERED_BY = _custprofRequest.ENTERED_BY;
                TatRequest.FUNCTION_ID = _custprofRequest.FunctionID;
                TatRequest.FIRM_ID = _custprofRequest.firmid;
                TatRequest.PRODUCT_ID = _custprofRequest.PRODUCT_ID;
                tATResponse = TatManager.AddTATEntry(TatRequest);
            }
            catch (Exception ex)
            {
                lntrackResponse.status.flag = ProcessStatus.failed;
                lntrackResponse.status.code = APIStatus.exception;
                lntrackResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _custprofRequest.ToString(), ex.Message.ToString(), null);

            }
            return lntrackResponse;
        }
        public CAMReportResponse GetCAMReportDtls(CAMReportRequest _camDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            CAMReportResponse camDataResponse = new CAMReportResponse();
            CAMReportManager rptManager = new CAMReportManager();
            int applicationCount;
            applicationCount = objDbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_status=0 and application_id=" + _camDataRequest.APPLICATION_ID, DbConnectionHandler.SQLMode.Query, null);
            if (applicationCount > 0)
            {
                camDataResponse.status.code = APIStatus.no_Data_Found;
                camDataResponse.status.message = "No Data Found";
                camDataResponse.status.flag = ProcessStatus.success;
                return camDataResponse;
            }
            try
            {

                string query = "select * from los_loantrack_dtl t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query1 = "select t.*,cm.description PARTICULAR from los_networth_dtl t,common_master cm where t.part_id=cm.common_data_name and cm.common_datatype_id=125 and application_id =" + _camDataRequest.APPLICATION_ID + " and product_id =" + _camDataRequest.Product_ID + "";
                string query2 = "select * from LOS_LEGAL_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query3 = "select * from LOS_COLLSEC_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query4 = "select t.*, l.applicant_type  type from LOS_BUSPROF_DTL t,loan_applicants_dtl l where t.application_id=l.application_id and t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.customer_id=l.cust_id and t.product_id = " + _camDataRequest.Product_ID + "";
                string query5 = "select cm.common_data_name income_id,cm.description income,t.income_amt INCOME_AMOUNT from los_itr_inc_dtl t, common_master cm where t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.income_id = cm.common_data_name and cm.common_datatype_id = 126";
                string query6 = "select * from los_itr_dtl t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query7 = "select * from los_financial_dtl t where t.application_id=" + _camDataRequest.APPLICATION_ID + "";
                string query8 = "select * from los_financial_data t where t.application_id=" + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query9 = "select pm.product_id, pm.product_name, '' source, '' verifiedby,lp.loan_amount requested_amount,nvl(lm.loan_amount,0) PROPOSED_AMOUNT,lp.tenure,lp.rate ROI,lp.inst_amount EMI from application_mst t left join loan_master lm on t.application_id=lm.application_id,application_dtl dt,product_master  pm,loan_parameters lp  where t.application_id = dt.application_id and dt.product_type = pm.product_id and t.application_id = lp.application_id and t.application_id = " + _camDataRequest.APPLICATION_ID + " and dt.product_type=" + _camDataRequest.Product_ID + "";
                string query10 = "select ca.house_name||','||ca.address_line_2||','||ca.address_line_3||','||ca.address_line_4||','||ca.pincode resaddress from application_mst t,customer c,customer_address ca where t.cust_id=c.cust_id and c.cust_id=ca.cust_id and t.application_id=" + _camDataRequest.APPLICATION_ID + " and ca.address_type=1";
                string query11 = "select ca.house_name||','||ca.address_line_2||','||ca.address_line_3||','||ca.address_line_4||','||ca.pincode offaddress from application_mst t,customer c,customer_address ca where t.cust_id=c.cust_id and c.cust_id=ca.cust_id and t.application_id=" + _camDataRequest.APPLICATION_ID + " and ca.address_type=3";
                string query12 = "select mst.customer_name custname,c.dob,0 resyrs,0 ownres,'' location,'' landmark,(select m.industry_name from employment_dtl dtl, industry_master m where dtl.industry = m.industry_id  and mst.application_id = dtl.application_id)busnature," +
                    "(select round((to_date(sysdate)-to_date(kk.employed_from))/365,2)  FROM employment_dtl kk where mst.application_id=kk.application_id)noofyrs,0 totexp,(select cmm.description from qualification_dtl qd,common_master cmm where qd.application_id=mst.application_id and qd.qualification_type=cmm.common_data_name and cmm.common_datatype_id=40)qualification," +
                    "(select cmm.description from customer cst,common_master cmm where cst.cust_id=mst.cust_id and cst.marital_status=cmm.common_data_name and cmm.common_datatype_id=30)marital,0 noofearnmemb,dtl.no_dependents noofdep,c.mobile_phone,  l.applicant_type type from application_mst mst, customer c,application_dtl dtl, loan_applicants_dtl l" +
                    " where mst.cust_id = c.cust_id and mst.application_id=dtl.application_id   and mst.application_id=l.application_id and mst.application_id = " + _camDataRequest.APPLICATION_ID + "";
                string query13 = "select a.customer_id,a.bank_id,  c.bank_name, a.ifsc, a.account_type,d.bank_account_type, a.account_number, a.opening_year, a.account_nature, e.bank_account_nature, a.verify_flag, a.cust_name_bank," +
                     "a.soa_upload, a.upload_ref_id, a.soa_download, a.soa_docid, a.soa_rdocid, a.seq_id,  b.application_id, a.customer_name, b.application_id, b.evaluation_period," +
                     "b.credit_tran_no,  b.debit_tran_no,  b.minimum_balance, b.maximum_balance,  b.average_balance, b.bounce_cheques, b.withdrawal_amount, b.outward_cheque_returns," +
                     "b.remarks,   b.fromdate, b.todate,  b.avg_bank_credit,  b.total_credit,  b.bank_cust_id, b.bank_cust_name,  l.applicant_type from customer_bank_dtl a,bank_detail_evaluation b," +
                     "bank_master c, los_bankaccount_type   d,  los_bankaccount_nature e, loan_applicants_dtl    l where a.customer_id = b.cust_id and a.bank_id = b.bank_id" +
                     " and a.seq_id = b.seq_id and a.bank_id = c.bank_id and a.account_type = d.type_id and a.account_nature = e.id  and b.cust_id = l.cust_id and b.application_id = l.application_id and b.application_id = " + _camDataRequest.APPLICATION_ID + "";
                string query14 = "select * from loan_cashflow_mst t where t.firm_id=" + _camDataRequest.FIRM_ID + " and t.application_id=" + _camDataRequest.APPLICATION_ID + " and t.product_id=" + _camDataRequest.Product_ID + "";
                string query15 = "select t.customer_id,t.cust_name custname,t.dob,t.res_addr,t.post_office,t.res_yrs resyrs,t.owner_status ownres,t.locality location,t.landmark,t.gl_status,t.gl_cust_id,t.nature_bus busnature,t.noofyrs_bus,t.totexp,t.qual qualification,t.marital_status marital,t.no_earnmeb noofearnmemb,t.res_yrs resyrs,t.no_dep noofdep,t.phone mobile_phone,l.applicant_type type from LOS_CUSTPROF_DTL t, loan_applicants_dtl l where t.application_id = l.application_id and t.customer_id=l.cust_id and t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.product_id = " + _camDataRequest.Product_ID + "";
                string query16 = "select t.proposal_id,t.application_id,t.quotation_amt,t.proposal_date from loan_quotation_mst t where t.product_id=" + _camDataRequest.Product_ID + " and t.application_id=" + _camDataRequest.APPLICATION_ID + "";
                List<LoanTrackDtlProperties> lntrackList = objDbConnectionHandler.GetRecords<LoanTrackDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<NetWorthDtlProperties> netwrthList = objDbConnectionHandler.GetRecords<NetWorthDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<LegalDtlProperties> legalList = objDbConnectionHandler.GetRecords<LegalDtlProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                List<CollSecDtlProperties> collsecList = objDbConnectionHandler.GetRecords<CollSecDtlProperties>(query3, DbConnectionHandler.SQLMode.Query, null);
                List<BusiProfileProperties> busprofList = objDbConnectionHandler.GetRecords<BusiProfileProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
                List<ITRIncomeProperties> itrincList = objDbConnectionHandler.GetRecords<ITRIncomeProperties>(query5, DbConnectionHandler.SQLMode.Query, null);
                List<ITRProperties> itrList = objDbConnectionHandler.GetRecords<ITRProperties>(query6, DbConnectionHandler.SQLMode.Query, null);
                List<FinancialDataMonthProperties> finmonList = objDbConnectionHandler.GetRecords<FinancialDataMonthProperties>(query7, DbConnectionHandler.SQLMode.Query, null);
                List<FinancialDataProperties> findtlList = objDbConnectionHandler.GetRecords<FinancialDataProperties>(query8, DbConnectionHandler.SQLMode.Query, null);
                List<LoanDtlProperties> loandtlList = objDbConnectionHandler.GetRecords<LoanDtlProperties>(query9, DbConnectionHandler.SQLMode.Query, null);
                List<AddressProperties> addrdtlList = objDbConnectionHandler.GetRecords<AddressProperties>(query10, DbConnectionHandler.SQLMode.Query, null);
                List<AddressProperties> addrdtllList = objDbConnectionHandler.GetRecords<AddressProperties>(query11, DbConnectionHandler.SQLMode.Query, null);
                //List<CustProfileProperties> profdtlList = objDbConnectionHandler.GetRecords<CustProfileProperties>(query12, DbConnectionHandler.SQLMode.Query, null);
                List<BankAccDataProperties> bankList= objDbConnectionHandler.GetRecords<BankAccDataProperties>(query13, DbConnectionHandler.SQLMode.Query, null);
                List< CashFlowProperties> cashFlwList= objDbConnectionHandler.GetRecords<CashFlowProperties>(query14, DbConnectionHandler.SQLMode.Query, null);
                List<CustProfileProperties> profdtlList = objDbConnectionHandler.GetRecords<CustProfileProperties>(query15, DbConnectionHandler.SQLMode.Query, null);
                List<QuotationProperties> QuotationList = objDbConnectionHandler.GetRecords<QuotationProperties>(query16, DbConnectionHandler.SQLMode.Query, null);
                if (lntrackList.Count() > 0 || netwrthList.Count > 0 || legalList.Count > 0 || collsecList.Count > 0 || busprofList.Count > 0 || itrincList.Count > 0 || itrList.Count > 0 || finmonList.Count > 0 || findtlList.Count > 0 || loandtlList.Count > 0 || addrdtlList.Count > 0 || profdtlList.Count > 0 || bankList.Count>0|| cashFlwList.Count>0|| QuotationList.Count>0)
                {
                    camDataResponse.loantrackdtlList = lntrackList;
                    camDataResponse.netwrthdtlList = netwrthList;
                    camDataResponse.legaldtlList = legalList;
                    camDataResponse.collsecdtlList = collsecList;
                    camDataResponse.busprofList = busprofList;
                    camDataResponse.itrincList = itrincList;
                    camDataResponse.itrList = itrList;
                    camDataResponse.finmonList = finmonList;
                    camDataResponse.findtlList = findtlList;
                    camDataResponse.loandtlList = loandtlList;
                    camDataResponse.addrdtlList = addrdtlList;
                    camDataResponse.addrdtllList = addrdtllList;
                    camDataResponse.profdtlList = profdtlList;
                    camDataResponse.bankaccList = bankList;
                    camDataResponse.cashFlowList = cashFlwList;
                    camDataResponse.QuotationList = QuotationList;
                    camDataResponse.status.code = APIStatus.success;
                    camDataResponse.status.message = "Success";
                    camDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    camDataResponse.status.code = APIStatus.no_Data_Found;
                    camDataResponse.status.message = "No Data Found";
                    camDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                camDataResponse.status.flag = ProcessStatus.failed;
                camDataResponse.status.code = APIStatus.exception;
                camDataResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _camDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return camDataResponse;
        }
        // temp customer
        public CAMReportResponse GetCAMReportDetails(CAMReportRequest _camDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            CAMReportResponse camDataResponse = new CAMReportResponse();
            CAMReportManager rptManager = new CAMReportManager();
            int applicationCount;
            applicationCount = objDbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_status=0 and application_id=" + _camDataRequest.APPLICATION_ID, DbConnectionHandler.SQLMode.Query, null);
            if (applicationCount > 0)
            {
                camDataResponse.status.code = APIStatus.no_Data_Found;
                camDataResponse.status.message = "No Data Found";
                camDataResponse.status.flag = ProcessStatus.success;
                return camDataResponse;
            }
            try
            {

                string query = "select * from los_loantrack_dtl t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query1 = "select t.*,cm.description PARTICULAR from los_networth_dtl t,common_master cm where t.part_id=cm.common_data_name and cm.common_datatype_id=125 and application_id =" + _camDataRequest.APPLICATION_ID + " and product_id =" + _camDataRequest.Product_ID + "";
                string query2 = "select * from LOS_LEGAL_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query3 = "select * from LOS_COLLSEC_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query4 = "select t.*, l.applicant_type  type from LOS_BUSPROF_DTL t,loan_applicants_dtl l where t.application_id=l.application_id  and t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.product_id = " + _camDataRequest.Product_ID + "";
                string query5 = "select cm.common_data_name income_id,cm.description income,t.income_amt INCOME_AMOUNT from los_itr_inc_dtl t, common_master cm where t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.income_id = cm.common_data_name and cm.common_datatype_id = 126";
                string query6 = "select * from los_itr_dtl t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query7 = "select * from los_financial_dtl t where t.application_id=" + _camDataRequest.APPLICATION_ID + "";
                string query8 = "select * from los_financial_data t where t.application_id=" + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
                string query9 = "select pm.product_id, pm.product_name, '' source, '' verifiedby,lp.loan_amount requested_amount,nvl(lm.loan_amount,0) PROPOSED_AMOUNT,lp.tenure,lp.rate ROI,lp.inst_amount EMI from application_mst t left join loan_master lm on t.application_id=lm.application_id,application_dtl dt,product_master  pm,loan_parameters lp  where t.application_id = dt.application_id and dt.product_type = pm.product_id and t.application_id = lp.application_id and t.application_id = " + _camDataRequest.APPLICATION_ID + " and dt.product_type=" + _camDataRequest.Product_ID + "";
                string query10 = "select ca.house_name||','||ca.address_line_2||','||ca.address_line_3||','||ca.address_line_4||','||ca.pincode resaddress from application_mst t,customer_temp c,customer_address_temp ca where t.tempcust_id=c.cust_id and c.cust_id=ca.cust_id and t.application_id=" + _camDataRequest.APPLICATION_ID + " and ca.address_type=1";
                string query11 = "select ca.house_name||','||ca.address_line_2||','||ca.address_line_3||','||ca.address_line_4||','||ca.pincode offaddress from application_mst t,customer_temp c,customer_address_temp ca where t.tempcust_id=c.cust_id and c.cust_id=ca.cust_id and t.application_id=" + _camDataRequest.APPLICATION_ID + " and ca.address_type=3";
                string query12 = "select mst.customer_name custname,c.dob,0 resyrs,0 ownres,'' location,'' landmark,(select m.industry_name from employment_dtl dtl, industry_master m where dtl.industry = m.industry_id  and mst.application_id = dtl.application_id)busnature," +
                    "(select round((to_date(sysdate)-to_date(kk.employed_from))/365,2)  FROM employment_dtl kk where mst.application_id=kk.application_id)noofyrs,0 totexp,(select cmm.description from qualification_dtl qd,common_master cmm where qd.application_id=mst.application_id and qd.qualification_type=cmm.common_data_name and cmm.common_datatype_id=40)qualification," +
                    "(select cmm.description from customer_temp cst,common_master cmm where cst.cust_id=mst.tempcust_id and cst.marital_status=cmm.common_data_name and cmm.common_datatype_id=30)marital,0 noofearnmemb,dtl.no_dependents noofdep,c.mobile_phone,  l.applicant_type type from application_mst mst, customer_temp c,application_dtl dtl, loan_applicants_dtl l" +
                    " where mst.tempcust_id = c.cust_id and mst.application_id=dtl.application_id   and mst.application_id=l.application_id and mst.application_id = " + _camDataRequest.APPLICATION_ID + "";
               
                string query13 = "select a.customer_id,a.bank_id,  c.bank_name, a.ifsc, a.account_type,d.bank_account_type, a.account_number, a.opening_year, a.account_nature, e.bank_account_nature, a.verify_flag, a.cust_name_bank," +
                     "a.soa_upload, a.upload_ref_id, a.soa_download, a.soa_docid, a.soa_rdocid, a.seq_id,  b.application_id, a.customer_name, b.application_id, b.evaluation_period," +
                     "b.credit_tran_no,  b.debit_tran_no,  b.minimum_balance, b.maximum_balance,  b.average_balance, b.bounce_cheques, b.withdrawal_amount, b.outward_cheque_returns," +
                     "b.remarks,   b.fromdate, b.todate,  b.avg_bank_credit,  b.total_credit,  b.bank_cust_id, b.bank_cust_name,  l.applicant_type from customer_bank_dtl_temp a,bank_detail_evaluation b," +
                     "bank_master c, los_bankaccount_type   d,  los_bankaccount_nature e, loan_applicants_dtl    l where a.customer_id = b.cust_id and a.bank_id = b.bank_id" +
                     " and a.seq_id = b.seq_id and a.bank_id = c.bank_id and a.account_type = d.type_id and a.account_nature = e.id  and b.cust_id = l.tempcust_id and b.application_id = l.application_id and b.application_id = " + _camDataRequest.APPLICATION_ID + "";
                string query14 = "select * from loan_cashflow_mst t where t.firm_id=" + _camDataRequest.FIRM_ID + " and t.application_id=" + _camDataRequest.APPLICATION_ID + " and t.product_id=" + _camDataRequest.Product_ID + "";
                string query15 = "select t.customer_id,t.cust_name custname,t.dob,t.res_addr,t.post_office,t.res_yrs resyrs,t.owner_status ownres,t.locality location,t.landmark,t.gl_status,t.gl_cust_id,t.nature_bus busnature,t.noofyrs_bus,t.totexp,t.qual qualification,t.marital_status marital,t.no_earnmeb noofearnmemb,t.res_yrs resyrs,t.no_dep noofdep,t.phone mobile_phone,l.applicant_type type from LOS_CUSTPROF_DTL t, loan_applicants_dtl l where t.application_id = l.application_id and t.customer_id=l.cust_id and t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.product_id = " + _camDataRequest.Product_ID + "";
               // string query16 = "select t.proposal_id,t.application_id,t.quotation_amt from loan_quotation_mst t where t.product_id="+ _camDataRequest.Product_ID + " and t.application_id="+ _camDataRequest.APPLICATION_ID + "";
                List<LoanTrackDtlProperties> lntrackList = objDbConnectionHandler.GetRecords<LoanTrackDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<NetWorthDtlProperties> netwrthList = objDbConnectionHandler.GetRecords<NetWorthDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<LegalDtlProperties> legalList = objDbConnectionHandler.GetRecords<LegalDtlProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                List<CollSecDtlProperties> collsecList = objDbConnectionHandler.GetRecords<CollSecDtlProperties>(query3, DbConnectionHandler.SQLMode.Query, null);
                List<BusiProfileProperties> busprofList = objDbConnectionHandler.GetRecords<BusiProfileProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
                List<ITRIncomeProperties> itrincList = objDbConnectionHandler.GetRecords<ITRIncomeProperties>(query5, DbConnectionHandler.SQLMode.Query, null);
                List<ITRProperties> itrList = objDbConnectionHandler.GetRecords<ITRProperties>(query6, DbConnectionHandler.SQLMode.Query, null);
                List<FinancialDataMonthProperties> finmonList = objDbConnectionHandler.GetRecords<FinancialDataMonthProperties>(query7, DbConnectionHandler.SQLMode.Query, null);
                List<FinancialDataProperties> findtlList = objDbConnectionHandler.GetRecords<FinancialDataProperties>(query8, DbConnectionHandler.SQLMode.Query, null);
                List<LoanDtlProperties> loandtlList = objDbConnectionHandler.GetRecords<LoanDtlProperties>(query9, DbConnectionHandler.SQLMode.Query, null);
                List<AddressProperties> addrdtlList = objDbConnectionHandler.GetRecords<AddressProperties>(query10, DbConnectionHandler.SQLMode.Query, null);
                List<AddressProperties> addrdtllList = objDbConnectionHandler.GetRecords<AddressProperties>(query11, DbConnectionHandler.SQLMode.Query, null);
                //List<CustProfileProperties> profdtlList = objDbConnectionHandler.GetRecords<CustProfileProperties>(query12, DbConnectionHandler.SQLMode.Query, null);
                List<BankAccDataProperties> bankList = objDbConnectionHandler.GetRecords<BankAccDataProperties>(query13, DbConnectionHandler.SQLMode.Query, null);
                List<CashFlowProperties> cashFlwList = objDbConnectionHandler.GetRecords<CashFlowProperties>(query14, DbConnectionHandler.SQLMode.Query, null);
                List<CustProfileProperties> profdtlList = objDbConnectionHandler.GetRecords<CustProfileProperties>(query15, DbConnectionHandler.SQLMode.Query, null);
               // List< QuotationProperties> QuotationList= objDbConnectionHandler.GetRecords<QuotationProperties>(query16, DbConnectionHandler.SQLMode.Query, null);
                if (lntrackList.Count() > 0 || netwrthList.Count > 0 || legalList.Count > 0 || collsecList.Count > 0 || busprofList.Count > 0 || itrincList.Count > 0 || itrList.Count > 0 || finmonList.Count > 0 || findtlList.Count > 0 || loandtlList.Count > 0 || addrdtlList.Count > 0 || profdtlList.Count > 0 || bankList.Count > 0 || cashFlwList.Count > 0)
                {
                    camDataResponse.loantrackdtlList = lntrackList;
                    camDataResponse.netwrthdtlList = netwrthList;
                    camDataResponse.legaldtlList = legalList;
                    camDataResponse.collsecdtlList = collsecList;
                    camDataResponse.busprofList = busprofList;
                    camDataResponse.itrincList = itrincList;
                    camDataResponse.itrList = itrList;
                    camDataResponse.finmonList = finmonList;
                    camDataResponse.findtlList = findtlList;
                    camDataResponse.loandtlList = loandtlList;
                    camDataResponse.addrdtlList = addrdtlList;
                    camDataResponse.addrdtllList = addrdtllList;
                    camDataResponse.profdtlList = profdtlList;
                    camDataResponse.bankaccList = bankList;
                    camDataResponse.cashFlowList = cashFlwList;
                    //camDataResponse.QuotationList = QuotationList;
                    camDataResponse.status.code = APIStatus.success;
                    camDataResponse.status.message = "Success";
                    camDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    camDataResponse.status.code = APIStatus.no_Data_Found;
                    camDataResponse.status.message = "No Data Found";
                    camDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                camDataResponse.status.flag = ProcessStatus.failed;
                camDataResponse.status.code = APIStatus.exception;
                camDataResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", _camDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return camDataResponse;
        }
        public CustomerAccountResponse GetCustomerAccountDtls(CustomerAccountRequest Objreq)
        {
            CustomerAccountResponse objResponse = new CustomerAccountResponse();
            try
            {
                string str = string.Empty;
                str = "select a.customer_id,a.customer_name,a.bank_id,c.bank_name,a.account_number,a.ifsc, " +
                     " a.opening_year,a.cust_name_bank as account_holder_name,a.account_type, " +
                     " case a.account_type when 1 then 'SAVINGS BANK' when 2 then 'CURRENT ACCOUNT' when 3 then 'OVER DRAFT' " +
                     " when 4 then 'CASH CREDIT' when 5 then 'NRO ACCOUNT' end as account_type_name, a.account_nature, " +
                     " case account_nature when 1 then 'SALARY ACCOUNT' when 2 then 'REPAYMENT ACCOUNT' end as account_nature_name " +
                     " from customer_bank_dtl_temp a left outer join bank_master c on a.bank_id = c.bank_id " +
                     " where a.customer_id =(select t.EXISTING_CUST_ID from customer_temp t where t.CUST_ID='"+Objreq.Customer_Id +"')";
                objResponse.AccountList = objDbConnectionHandler.GetRecords<CustomerAccountProperties>(str, DbConnectionHandler.SQLMode.Query, null);
                if(objResponse.AccountList.Count==0)
                {
                    str = "select a.customer_id,a.customer_name,a.bank_id,c.bank_name,a.account_number,a.ifsc, " +
                     " a.opening_year,a.cust_name_bank as account_holder_name,a.account_type, " +
                     " case a.account_type when 1 then 'SAVINGS BANK' when 2 then 'CURRENT ACCOUNT' when 3 then 'OVER DRAFT' " +
                     " when 4 then 'CASH CREDIT' when 5 then 'NRO ACCOUNT' end as account_type_name, a.account_nature, " +
                     " case account_nature when 1 then 'SALARY ACCOUNT' when 2 then 'REPAYMENT ACCOUNT' end as account_nature_name " +
                     " from customer_bank_dtl_temp a left outer join bank_master c on a.bank_id = c.bank_id  where a.customer_id ='" + Objreq.Customer_Id+"' ";
                    objResponse.AccountList = objDbConnectionHandler.GetRecords<CustomerAccountProperties>(str, DbConnectionHandler.SQLMode.Query, null);
                    if(objResponse.AccountList.Count == 0)
                    {
                        objResponse.status.code = APIStatus.no_Data_Found;
                        objResponse.status.message = "No Data Found";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "success";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "success";
                    objResponse.status.flag = ProcessStatus.success;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", Objreq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }



        //public CAMReportResponse GetCAMReportDtls(CAMReportRequest _camDataRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    CAMReportResponse camDataResponse = new CAMReportResponse();
        //    CAMReportManager rptManager = new CAMReportManager();
        //    try
        //    {
        //        string query = "select * from los_loantrack_dtl t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
        //        string query1 = "select t.*,cm.description PARTICULAR from los_networth_dtl t,common_master cm where t.part_id=cm.common_data_name and cm.common_datatype_id=125 and application_id =" + _camDataRequest.APPLICATION_ID + " and product_id =" + _camDataRequest.Product_ID + "";
        //        string query2 = "select * from LOS_LEGAL_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
        //        string query3 = "select * from LOS_COLLSEC_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
        //        string query4 = "select * from LOS_BUSPROF_DTL t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
        //        string query5 = "select cm.common_data_name income_id,cm.description income,t.income_amt INCOME_AMOUNT from los_itr_inc_dtl t, common_master cm where t.application_id = " + _camDataRequest.APPLICATION_ID + " and t.income_id = cm.common_data_name and cm.common_datatype_id = 126";
        //        string query6 = "select * from los_itr_dtl t where application_id = " + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";
        //        string query7 = "select * from los_financial_dtl t where t.application_id=" + _camDataRequest.APPLICATION_ID + "";
        //        string query8 = "select * from los_financial_data t where t.application_id=" + _camDataRequest.APPLICATION_ID + " and product_id = " + _camDataRequest.Product_ID + "";

        //        List<LoanTrackDtlProperties> lntrackList = objDbConnectionHandler.GetRecords<LoanTrackDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
        //        List<NetWorthDtlProperties> netwrthList = objDbConnectionHandler.GetRecords<NetWorthDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
        //        List<LegalDtlProperties> legalList = objDbConnectionHandler.GetRecords<LegalDtlProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
        //        List<CollSecDtlProperties> collsecList = objDbConnectionHandler.GetRecords<CollSecDtlProperties>(query3, DbConnectionHandler.SQLMode.Query, null);
        //        List<BusiProfileProperties> busprofList = objDbConnectionHandler.GetRecords<BusiProfileProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
        //        List<ITRIncomeProperties> itrincList = objDbConnectionHandler.GetRecords<ITRIncomeProperties>(query5, DbConnectionHandler.SQLMode.Query, null);
        //        List<ITRProperties> itrList = objDbConnectionHandler.GetRecords<ITRProperties>(query6, DbConnectionHandler.SQLMode.Query, null);
        //        List<FinancialDataMonthProperties> finmonList = objDbConnectionHandler.GetRecords<FinancialDataMonthProperties>(query7, DbConnectionHandler.SQLMode.Query, null);
        //        List<FinancialDataProperties> findtlList = objDbConnectionHandler.GetRecords<FinancialDataProperties>(query8, DbConnectionHandler.SQLMode.Query, null);

        //        if (lntrackList.Count() > 0|| netwrthList.Count > 0|| legalList.Count > 0|| collsecList.Count > 0|| busprofList.Count > 0 || itrincList.Count>0|| itrList.Count>0 || finmonList.Count>0 || findtlList.Count>0) 
        //        {
        //            camDataResponse.loantrackdtlList = lntrackList;
        //            camDataResponse.netwrthdtlList = netwrthList;
        //            camDataResponse.legaldtlList = legalList;
        //            camDataResponse.collsecdtlList = collsecList;
        //            camDataResponse.busprofList = busprofList;
        //            camDataResponse.itrincList = itrincList;
        //            camDataResponse.itrList = itrList;
        //            camDataResponse.finmonList = finmonList;
        //            camDataResponse.findtlList = findtlList;
        //            camDataResponse.status.code = APIStatus.success;
        //            camDataResponse.status.message = "Success";
        //            camDataResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            camDataResponse.status.code = APIStatus.no_Data_Found;
        //            camDataResponse.status.message = "No Data Found";
        //            camDataResponse.status.flag = ProcessStatus.success;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        camDataResponse.status.flag = ProcessStatus.failed;
        //        camDataResponse.status.code = APIStatus.exception;
        //        camDataResponse.status.message = ex.Message;
        //    }
        //    return camDataResponse;
        //}
    }
}
