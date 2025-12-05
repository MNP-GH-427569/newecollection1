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
    public class CustomerProcessManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public CustomerProcessResponse CustomerProcess (CustomerProcessRequest objRequest)
        {
            CustomerProcessResponse objResponse = new CustomerProcessResponse();
            try
            {
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", objRequest.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 1000);
                dbConnectionHandler.ExecuteNonQuery("Sp_consumer_data_process", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                objResponse.status.flag = ProcessStatus.success;
                objResponse.status.message = param1.Get<string>("OutputMessage").ToString();
                objResponse.status.code = APIStatus.success;
            }
            catch(Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                string errorcode = dbConnectionHandler.InsertErrorLog("CustomerProcess", objRequest.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public BureauReportResponse BureauReport(BureauReportRequest objReq)
        {
            BureauReportResponse objResponse = new BureauReportResponse();
            try
            {
                string str_Query = " select t.consumer_id,t.CONSUMER_NAME,t.DOB,case when t.GENDER ='1' then 'FEMALE' when t.GENDER ='2' then 'MALE' end as GENDER,t.INCOME_TAXID, " +
                                " t.PASSPORT_NO,t.PASSPORT_ISSUE_DATE,t.PASSPORT_EXPIRY_DATE,t.VOTER_ID,t.DRIVING_LICENSE_NO,t.DRIVING_LICENSE_ISSUEDT, " +
                                " t.DRIVING_LICENSE_EXPDT,t.RATIONCARD_NO,t.UNIVERSAL_ID,t.ADDITIONAL_ID1,t.ADDITIONAL_ID2,t.PHNO_MOBILE,t.PHNO_RESIDENCE, " +
                                " t.PHNO_OFFICE,t.EXTENSION_OFFICE,t.PHNO_OTHER,t.EXTENSION_OTHER,t.MAIL_ID1,t.MAIL_ID2,t.ADDRESS1, t.STATE_CODE1,sm.state_name,  " +
                                " t.PIN_CODE1,t.ADDRESS_CATEGORY1,at.Address_type_Descr,t.ADDRESS2,t.STATE_CODE2, " +
                                " case t.STATE_CODE2 when  18 then 'KERALA' when 0 then '' else 'OTHERS' end as statename2,t.PIN_CODE2,t.ADDRESS_CATEGORY2, " +
                                " bt.Address_type_Descr as address_category2, t.RESIDENCE_CODE2,t.CURRENTNEW_MEMBER_CODE,t.CURRENTNEW_MEMBER_NAME,t.CURRENTNEW_ACCNO, " +
                                " t.ACCOUNT_TYPE,lb.bank_account_type,t.OWNERSHIP_INDICATOR,t.TYPE,q.AGREEMENT_NO,q.PRODUCT,q.SCHEME_DESCRIPTION,q.PROMOTION_DESCRIPTION, " +
                                " q.BRANCH_ID,q.BRANCH_NAME,q.APPLICATION_ID,q.DISBURSAL_DATE,q.AMOUNT_DISBURSED,q.BAL_PRIN_INT_OVERDUE,q.BALANCE_PRINCIPAL,q.EMI_AMOUNT, " +
                                " q.DPD,q.PRINCIPAL_OVERDUE,q.INTEREST_OVERDUE,q.EMI_OVERDUE,q.OTHER_OVERDUE,q.TOTAL_OVERDUE,q.PEMI_OVERDUE,q.PRINCIPAL_RECEIVED,q.ACCRUED_INTEREST, " +
                                " q.UNADJUSTED_AMOUNT,q.LOAN_STATUS,q.CURRENCY_CODE,q.DUEDAY,q.UNREALIZED_AMOUNT,q.OVERDUE_CHQ_BOUNCED_CHG,q.OVERDUE_LPI_CHARGES,q.OVERDUE_DATE " +
                                " from consumer_data_master t inner join od_report q on q.customer_no = t.consumer_id " +
                                " left outer join state_master sm on sm.state_id=t.STATE_CODE1 left outer join los_bankaccount_type lb on lb.type_id=ACCOUNT_TYPE " +
                                " left outer join address_type_mst bt on bt.id=t.ADDRESS_CATEGORY2  left outer join address_type_mst at on at.id=t.ADDRESS_CATEGORY1 "+
                                " where  q.OVERDUE_DATE between to_date('" + objReq.FromDate + "') and to_date('" + objReq.ToDate + "')";
                if (string.IsNullOrEmpty(objReq.Type) is false)
                {
                    str_Query = str_Query + " and t.type='" + objReq.Type + "' ";
                }
                List<BureauReportProperties> BureauList = dbConnectionHandler.GetRecords<BureauReportProperties>(str_Query, DbConnectionHandler.SQLMode.Query, null);
                if (BureauList.Count > 0)
                {
                    objResponse.BureauReportList = BureauList;
                    objResponse.status.flag = ProcessStatus.success;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                }
                else
                {
                    objResponse.status.flag = ProcessStatus.failed;
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No data found";
                }
            }
            catch (Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                string errorcode = dbConnectionHandler.InsertErrorLog("CustomerProcess/BureauReport", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
    }
}
