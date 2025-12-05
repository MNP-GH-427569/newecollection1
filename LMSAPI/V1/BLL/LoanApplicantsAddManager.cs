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
using System.Text;

namespace LMSAPI.V1.BLL
{
    public class LoanApplicantsAddManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanApplicantsAddResponse GetLoanDetails(LoanDetailsRequest _loanRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            int applicationCount;
            decimal loanAmount = 0;
            decimal maxloanAmount = 0;
            decimal custcount = 0;
            LoanApplicantsAddResponse loanappResponse = new LoanApplicantsAddResponse();
            try
            {
                applicationCount = objDbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_id=" + _loanRequest.APPLICATION_ID, DbConnectionHandler.SQLMode.Query, null);
                if (applicationCount == 0)
                {
                    loanappResponse.status.code = APIStatus.invalidParameterValue;
                    loanappResponse.status.message = "Please provide a valid application no ";
                    loanappResponse.status.flag = ProcessStatus.failed;
                    return loanappResponse;
                }
                else
                {
                    loanAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select nvl(t.loan_amount,0) from loan_parameters t where t.application_id="+ _loanRequest.APPLICATION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                    maxloanAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=30 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);
                    custcount = Math.Ceiling(loanAmount / maxloanAmount);
                    loanappResponse.loanAmount = loanAmount;
                    loanappResponse.custcount = custcount;
                    loanappResponse.status.code = APIStatus.success;
                    loanappResponse.status.message = "Success";
                    loanappResponse.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                loanappResponse.status.flag = ProcessStatus.failed;
                loanappResponse.status.code = APIStatus.exception;
                loanappResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanApplicantsAdd", _loanRequest.ToString(), ex.Message, null);
            }
            return loanappResponse;
        }

        public LoanApplicantsAddResponse AddLoanApplicantDetails(LoanApplicantsAddRequest _loanaddRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            decimal loanAmount = 0;
            decimal maxloanAmount = 0;
            decimal custcount = 0;
            decimal custlstcount = 0;
            LoanApplicantsAddResponse loanappResponse = new LoanApplicantsAddResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from tbl_loan_applicants where application_id="+ _loanaddRequest.APPLICATION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                     List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    loanAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select nvl(t.loan_amount,0) from loan_parameters t where t.application_id=" + _loanaddRequest.APPLICATION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                    maxloanAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=30 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);
                    custcount = Math.Ceiling(loanAmount / maxloanAmount);
                    custlstcount = _loanaddRequest.CustDtlList.Count;
                    if (custlstcount <= custcount)
                    {
                        for (int cnt1 = 0; cnt1 < _loanaddRequest.CustDtlList.Count; cnt1++)
                        {
                            _CMD.Add("insert into tbl_loan_applicants(APPLICATION_ID,CUSTOMER_ID,MAIN_ID,ENTERED_BY,ENTERED_DATE)values(" + _loanaddRequest.APPLICATION_ID + ",'" + _loanaddRequest.CustDtlList[cnt1].CustomerId + "'," + _loanaddRequest.CustDtlList[cnt1].MAIN_ID + ",'" + _loanaddRequest.ENTERED_BY + "',sysdate)");
                        }
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            loanappResponse.status.code = APIStatus.success;
                            loanappResponse.status.message = "Success";
                            loanappResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            loanappResponse.status.code = APIStatus.failed;
                            loanappResponse.status.message = "Insertion Failed";
                            loanappResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        loanappResponse.status.code = APIStatus.failed;
                        loanappResponse.status.message = "Only " + custcount + "customers allowed" ;
                        loanappResponse.status.flag = ProcessStatus.failed;
                    }
                    

                    
                }
                else
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    loanAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select nvl(t.loan_amount,0) from loan_parameters t where t.application_id=" + _loanaddRequest.APPLICATION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                    maxloanAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=30 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);
                    custcount = Math.Ceiling(loanAmount / maxloanAmount);
                    custlstcount = _loanaddRequest.CustDtlList.Count;
                    if (custlstcount <= custcount)
                    {
                        _CMD.Add("insert into tbl_loan_applicants_his select * from tbl_loan_applicants where APPLICATION_ID=" + _loanaddRequest.APPLICATION_ID + "");
                        _CMD.Add("delete from tbl_loan_applicants where APPLICATION_ID=" + _loanaddRequest.APPLICATION_ID + "");
                        for (int cnt1 = 0; cnt1 < _loanaddRequest.CustDtlList.Count; cnt1++)
                        {
                            _CMD.Add("insert into tbl_loan_applicants(APPLICATION_ID,CUSTOMER_ID,MAIN_ID,ENTERED_BY,ENTERED_DATE)values(" + _loanaddRequest.APPLICATION_ID + ",'" + _loanaddRequest.CustDtlList[cnt1].CustomerId + "'," + _loanaddRequest.CustDtlList[cnt1].MAIN_ID + ",'" + _loanaddRequest.ENTERED_BY + "',sysdate)");
                        }
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            loanappResponse.status.code = APIStatus.success;
                            loanappResponse.status.message = "Success";
                            loanappResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            loanappResponse.status.code = APIStatus.failed;
                            loanappResponse.status.message = "Insertion Failed";
                            loanappResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        loanappResponse.status.code = APIStatus.failed;
                        loanappResponse.status.message = "Only " + custcount + "customers allowed";
                        loanappResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                loanappResponse.status.flag = ProcessStatus.failed;
                loanappResponse.status.code = APIStatus.exception;
                loanappResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanApplicantsAdd", _loanaddRequest.ToString(), ex.Message, null);

            }
            return loanappResponse;
        }
    }
}
