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
    public class TerminationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public TerminationResponse GetData(TerminationRequest request)
        {
           
            TerminationResponse response = new TerminationResponse();
            string query;
            try
            {
                if (request.flag == 1)// loan id
                {

                    query = "select t.BRANCH_ID, t.loan_id loan_id,  t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount,  t.loan_date loan_date,   c.description classification,  b.branch_name branch_name, t.APPLICATION_ID, p.product_name, t.created_by enter_by, t.entered_date, case t.loan_status   when 0 then 'Authorized' end as status,   'Early Closure' TransType,  'Branch' RequestChannel, 'Branch' RequestTxnType, " +
                        " t.approved_by,  t.ENTERED_DATE ApprovedDt from loan_master   t,  customer   a,  branch_master   b, loan_classification_master c,  product_master    p where a.cust_id = t.customer_id  and t.loan_status = 0 and b.branch_id = t.branch_id and t.product_id = p.product_id  and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0) and t.firm_id = " + request.firmId + " and t.product_id =" + request.productId + "and t.loan_id = '" + request.loanId + "' order by t.customer_name";

                }
                else if (request.flag == 2)// branch 
                {
                    query = "select t.BRANCH_ID, t.loan_id loan_id,  t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount,  t.loan_date loan_date,   c.description classification,  b.branch_name branch_name, t.APPLICATION_ID, p.product_name, t.created_by enter_by, t.entered_date, case t.loan_status   when 0 then 'Authorized' end as status,   'Early Closure' TransType,  'Branch' RequestChannel, 'Branch' RequestTxnType, " +
                       " t.approved_by,  t.ENTERED_DATE ApprovedDt from loan_master   t,  customer   a,  branch_master   b, loan_classification_master c,  product_master    p where a.cust_id = t.customer_id  and t.loan_status = 0 and b.branch_id = t.branch_id and t.product_id = p.product_id  and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0) and t.firm_id = " + request.firmId + " and t.product_id =" + request.productId + "and t.branch_id = " + request.branchId + " order by t.customer_name";

                }
                else // date
                {
                    query = "select t.BRANCH_ID, t.loan_id loan_id,  t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount,  t.loan_date loan_date,   c.description classification,  b.branch_name branch_name, t.APPLICATION_ID, p.product_name, t.created_by enter_by, t.entered_date, case t.loan_status   when 0 then 'Authorized' end as status,   'Early Closure' TransType,  'Branch' RequestChannel, 'Branch' RequestTxnType, " +
                        " t.approved_by,  t.ENTERED_DATE ApprovedDt from loan_master   t,  customer   a,  branch_master   b, loan_classification_master c,  product_master    p where a.cust_id = t.customer_id  and t.loan_status = 0 and b.branch_id = t.branch_id and t.product_id = p.product_id  and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0) and t.firm_id = " + request.firmId + " and t.product_id =" + request.productId + "and t.LOAN_DATE between to_date('" + request.ftransDate + "','MM/dd/yyyy') and to_date('" + request.ttransDate + "','MM/dd/yyyy') order by t.customer_name";

                }
                List<TerminationProperties> properties = objDbConnectionHandler.GetRecords<TerminationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (properties.Count()>0)
                {
                    response.dataProperties = properties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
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
                response.status.message = "Internal Server Error";
                response.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("Termination/GetData", request.ToString(), ex.Message, null);

            }
            return response;
        }
        public TerminationDtlResponse GetDataDtl(TerminationRequest request)
        {
            TerminationDtlResponse response = new TerminationDtlResponse();
            string query;
            try
            {
                query = "select fn_terminatedLoanDtl('"+ request.loanId+ "') from dual";
                string loanData = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                if (loanData != null)
                {

                    string[] loanDetails = loanData.Split('|');
                    List<TerminationDtlProperties> dataProperties = new List<TerminationDtlProperties>();
                    TerminationDtlProperties dtlProperties = new TerminationDtlProperties();
                    dtlProperties.custname = loanDetails[0];
                    dtlProperties.loanAmt = Convert.ToDecimal(loanDetails[1]);
                    dtlProperties.accountingStage = loanDetails[2];
                    dtlProperties.nextDueDt = Convert.ToDateTime(loanDetails[3]);
                    dtlProperties.unpaidinst = Convert.ToInt32(loanDetails[4]);
                    dtlProperties.unrealized = Convert.ToDecimal(loanDetails[5]);
                    dtlProperties.closureDt = Convert.ToDateTime(loanDetails[6]);
                    dtlProperties.interestTill = Convert.ToDateTime(loanDetails[7]);
                    dtlProperties.penaltyRate = Convert.ToDecimal(loanDetails[8]);
                    dtlProperties.otherCharge = Convert.ToDecimal(loanDetails[9]);
                    dtlProperties.partprepayment = Convert.ToDecimal(loanDetails[10]);
                    dtlProperties.totalDue = Convert.ToDecimal(loanDetails[11]);
                    dtlProperties.perdayInterest = Convert.ToDecimal(loanDetails[12]);
                    dtlProperties.waiveoff = Convert.ToDecimal(loanDetails[13]);
                    dtlProperties.refund = Convert.ToDecimal(loanDetails[14]);
                    dtlProperties.netClosureAmt = Convert.ToDecimal(loanDetails[15]);
                    dtlProperties.closureReason = loanDetails[16];
                    dtlProperties.payableAdjustments = Convert.ToDecimal(loanDetails[17]);
                    dtlProperties.dispatchMode = loanDetails[18];
                    dtlProperties.remarks = loanDetails[19];
                    dtlProperties.maker = loanDetails[20];
                    dtlProperties.auther = loanDetails[21];
                    dtlProperties.makerDt = loanDetails[22];
                    dtlProperties.autherDt = loanDetails[23];


                    dataProperties.Add(dtlProperties);
                    response.dataProperties = dataProperties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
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
                response.status.message = "Internal Server Error";
                response.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("Termination/GetDataDtl", request.ToString(), ex.Message, null);
            }
            return response;
        }
    }
}
