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
    public class NOCManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public NOCResponse AddNOC(NOCRequest _nOCRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            NOCResponse NOCResponse = new NOCResponse();
            try
            {
                
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int nocID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 95      and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 95");

                _CMD.Add("update loan_master set noc=1 where loan_id='" + _nOCRequest.Loan_ID + "'");

                _CMD.Add("insert into tbl_noc_release(loan_id,noc_no,noc_date,status,entered_by,entered_on)values('" + _nOCRequest.Loan_ID + "'," + nocID + ",to_date('" + _nOCRequest.NOC_DATE + "','MM/DD/YYYY HH:MI:SS AM')," + _nOCRequest.STATUS_ID + ",'" + _nOCRequest.ENTERED_BY + "',sysdate)");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    NOCResponse.status.code = APIStatus.success;
                    NOCResponse.status.message = "Success";
                    NOCResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    NOCResponse.status.code = APIStatus.failed;
                    NOCResponse.status.message = "Insertion Failed";
                    NOCResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                NOCResponse.status.flag = ProcessStatus.failed;
                NOCResponse.status.code = APIStatus.exception;
                NOCResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NOCUpdate", _nOCRequest.ToString(), ex.Message, null);

            }
            return NOCResponse;
        }
        public LoanSearchResponse GetLoanData(LoanSearchRequest loanSearchRequest)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    query = "select t.loan_id loan_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t left join loan_classification_master c on c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0), customer a, branch_master b where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and  " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " order by t.customer_name";
                }
                else
                {
                    query = "select t.loan_id loan_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status = 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                }
                List<LoanSearchProperties> loanDataList = objDbConnectionHandler.GetRecords<LoanSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "No Data Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NOCUpdate/getLoanData", loanSearchRequest.ToString(), ex.Message, null);

            }
            return loanSearchResponse;
        }
        public NOCResponse CheckLoanExistsForInventoryID(string inventoryID)
        {
            NOCResponse nOCResponse = new NOCResponse();
            if (inventoryID == string.Empty)
            {
                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.invalidParameterValue;
                nOCResponse.status.message = "invalid inventory id";
                return nOCResponse;
            }
            try
            {
                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_quotation_mst where INVENTORY_ID = '" + inventoryID + "'", DbConnectionHandler.SQLMode.Query, null);

                nOCResponse.count = count;
                nOCResponse.status.code = APIStatus.success;
                nOCResponse.status.message = "Success";
                nOCResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.exception;
                nOCResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NOCUpdate/CheckLoanExistsForInventoryID", "".ToString(), ex.Message, null);

            }
            return nOCResponse;
        }
        public NOCResponse GetNOCCount(string loanID,string user_id)
        {
            NOCResponse nOCResponse = new NOCResponse();
            if (loanID == string.Empty)
            {
                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.invalidParameterValue;
                nOCResponse.status.message = "invalid loan id";
                return nOCResponse;
            }
            int count1= objDbConnectionHandler.ExecuteScalar<int>("select count(*) from NOC_TEMP_TBL  t where t.LOAN_ID='"+ loanID+"'", DbConnectionHandler.SQLMode.Query, null);
            if (count1 > 0)
            {

                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.failed;
                nOCResponse.status.message = "NOC is Blocked.";
                return nOCResponse;
            }
            int user = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from noc_access_lst t where t.user_id='"+ user_id+"'", DbConnectionHandler.SQLMode.Query, null);
            if (user ==0)
            {

                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.failed;
                nOCResponse.status.message = "You don't have the access for NOC Generation!";
                return nOCResponse;
            }
            int count2 = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from CUST_SERVICE_NOC_BLOCK_UNBLOCK  t where t.LOAN_ID='" + loanID + "' and t.action='Block'", DbConnectionHandler.SQLMode.Query, null);
            if (count2 > 0)
            {

                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.failed;
                nOCResponse.status.message = "NOC is Blocked!! Contact Customer Service.";
                return nOCResponse;
            }
            int count3 = objDbConnectionHandler.ExecuteScalar<int>("select count(*)  from loan_master t  where t.lan_linked_app_id ='" + loanID + "'", DbConnectionHandler.SQLMode.Query, null);
            if (count3 > 0)
            {

                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.failed;
                nOCResponse.status.message = "Linked Loan,NOC is Blocked!!";
                return nOCResponse;
            }
            try
            {
                

                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from tbl_noc_release where loan_id = '" + loanID + "' and ORIGINAL_FLAG='O'", DbConnectionHandler.SQLMode.Query, null);
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select PARMTR_value from general_parameter where PARMTR_ID=227 and MODULE_ID=3", DbConnectionHandler.SQLMode.Query, null);
                if (count < cnt)
                {
                    string query = "select t.loan_id loanid  from loan_master t  where t.lan_linked_app_id ='" + loanID + "' ";
                    // object linkedloanid = objDbConnectionHandler.ExecuteNonQuery<object>(queryy1, DbConnectionHandler.SQLMode.Query, null);
                    List<linkedloanProperties> linkedloanlist = objDbConnectionHandler.GetRecords<linkedloanProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    string linkedloans = null;
                    for (int i = 0; i < linkedloanlist.Count; i++)
                    {

                        int linkedloan_lpa = 0;
                        query = " select t.dpd from finnone_od_extract t where t.APPLICATION_ID = (select application_id from loan_master a where a.loan_id = " + linkedloanlist[i].loanid + ")";
                        linkedloan_lpa = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (linkedloan_lpa > 90)
                        {
                            linkedloans = linkedloans + "," + linkedloanlist[i].loanid;

                        }

                    }
                    if (linkedloans != null)
                    {
                        nOCResponse.status.code = APIStatus.alreadyExist;
                        nOCResponse.status.message = "Linked Loan " + linkedloans + " have NPA ";
                        nOCResponse.status.flag = ProcessStatus.failed;
                        return nOCResponse;
                    }
                    query = "select t.lan_linked_app_id  from loan_master t where t.loan_id = '" + loanID + "'";
                    object linkedloan = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (linkedloan != null)
                    {
                        int linkedloan_lpa = 0;
                        //query = " select t.dpd from finnone_od_extract t where t.APPLICATION_ID = (select application_id from loan_master a where a.loan_id = '" + linkedloan + "')";
                        query = "select t.dpd from lms_od_extract_his t where t.AGREEMENT_NO='" + linkedloan + "' and to_date(t.OVERDUE_DATE)=to_date(sysdate-1)";
                        linkedloan_lpa = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (linkedloan_lpa > 90)
                        {
                            nOCResponse.status.code = APIStatus.alreadyExist;
                            nOCResponse.status.message = "Linked Loan " + linkedloan + " have NPA ";
                            nOCResponse.status.flag = ProcessStatus.failed;
                            return nOCResponse;
                        }
                    }
                    nOCResponse.count = cnt;
                    nOCResponse.status.code = APIStatus.success;
                    nOCResponse.status.message = "Success";
                    nOCResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    nOCResponse.status.code = APIStatus.failed;
                    nOCResponse.status.message = "You can't proceed NOC. Maximum limit reached";
                    nOCResponse.status.flag = ProcessStatus.success;
                }


            }
            catch (Exception ex)
            {
                nOCResponse.status.flag = ProcessStatus.failed;
                nOCResponse.status.code = APIStatus.exception;
                nOCResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NOCUpdate/getNOCCount", "".ToString(), ex.Message, null);
            }
            return nOCResponse;
        }
    }
}
