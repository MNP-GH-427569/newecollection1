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
    public class LoanClassificationManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanClassificationResponse GetLoanClassificationDetails(int flag,GeneralRequest _generalRequest)
        {
            LoanClassificationResponse loanClassificationResponse = new LoanClassificationResponse();
           
            string query = string.Empty;
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            try
            {    
                if (flag == 1)
                    query = "select LOAN_CLASSIFICATION_ID,DESCRIPTION AS LOAN_CLASSIFICATION_NAME from loan_classification_Master where (status_id = 1 or status_id = 3) and product_id = " + _generalRequest.PRODUCT_ID + " and firm_id = " + _generalRequest.FIRM_ID + " order by DESCRIPTION";
                else
                { 
                    query = "select LOAN_CLASSIFICATION_ID,DESCRIPTION AS LOAN_CLASSIFICATION_NAME,LOAN_CLASS_CODE,STATUS_ID,case status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE  from loan_classification_Master where product_id = " + _generalRequest.PRODUCT_ID + " and firm_id = " + _generalRequest.FIRM_ID + " order by DESCRIPTION";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<LoanClassificationProperties> loanClassificationList = objDbConnectionHandler.GetRecords<LoanClassificationProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (loanClassificationList.Count() > 0 || statusList.Count() > 0)
                {
                    loanClassificationResponse.loanClassificationList = loanClassificationList;
                    loanClassificationResponse.statusList = statusList;
                    loanClassificationResponse.status.code = APIStatus.success;
                    loanClassificationResponse.status.message = "Success";
                    loanClassificationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassificationResponse.status.code = APIStatus.no_Data_Found;
                    loanClassificationResponse.status.message = "No Data Found";
                    loanClassificationResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.exception;
                loanClassificationResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassification", _generalRequest.ToString(), ex.Message, null);

            }
            return loanClassificationResponse;
        }
        public LoanClassificationResponse AddLoanClassification(LoanClassificationRequest _loanClassificationRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClassificationResponse loanClassificationResponse = new LoanClassificationResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOAN_CLASSIFICATION_MASTER where firm_id = " + _loanClassificationRequest.FIRM_ID + " and product_id = " + _loanClassificationRequest.PRODUCT_ID + " and upper(DESCRIPTION)=upper('" + _loanClassificationRequest.LOAN_CLASSIFICATION_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int loan_classification_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id=10 ");
                    _CMD.Add("insert into LOAN_CLASSIFICATION_MASTER(FIRM_ID,LOAN_CLASSIFICATION_ID,LOAN_CLASS_CODE,DESCRIPTION,PRODUCT_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _loanClassificationRequest.FIRM_ID + "," + loan_classification_id + ",upper('" + _loanClassificationRequest.LOAN_CLASS_CODE + "'),upper('" + _loanClassificationRequest.LOAN_CLASSIFICATION_NAME + "')," + _loanClassificationRequest.PRODUCT_ID + "," + _loanClassificationRequest.STATUS_ID + ",'" + _loanClassificationRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        loanClassificationResponse.status.code = APIStatus.success;
                        loanClassificationResponse.status.message = "Success";
                        loanClassificationResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        loanClassificationResponse.status.code = APIStatus.failed;
                        loanClassificationResponse.status.message = "Insertion Failed";
                        loanClassificationResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    loanClassificationResponse.status.code = APIStatus.alreadyExist;
                    loanClassificationResponse.status.message = "Loan Classification already exists";
                    loanClassificationResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.exception;
                loanClassificationResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassification", _loanClassificationRequest.ToString(), ex.Message, null);

            }
            return loanClassificationResponse;
        }
        public LoanClassificationResponse UpdateLoanClassification(LoanClassificationRequest _loanClassificationRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClassificationResponse loanClassificationResponse = new LoanClassificationResponse();
            if (_loanClassificationRequest.LOAN_CLASSIFICATION_ID == 0)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationResponse.status.message = "invalid loan classification id";
                return loanClassificationResponse;
            }
            if (_loanClassificationRequest.MODIFIED_BY == string.Empty)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationResponse.status.message = "Please enter Modified By";
                return loanClassificationResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from LOAN_CLASSIFICATION_MASTER where firm_id = " + _loanClassificationRequest.FIRM_ID + " and product_id = " + _loanClassificationRequest.PRODUCT_ID + " and upper(DESCRIPTION)=upper('" + _loanClassificationRequest.LOAN_CLASSIFICATION_NAME + "') and LOAN_CLASSIFICATION_ID != " + _loanClassificationRequest.LOAN_CLASSIFICATION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO LOAN_CLASSIFICATION_MASTER_HIS select * from LOAN_CLASSIFICATION_MASTER where LOAN_CLASSIFICATION_ID = " + _loanClassificationRequest.LOAN_CLASSIFICATION_ID + " and firm_id = " + _loanClassificationRequest.FIRM_ID + "  and product_id = " + _loanClassificationRequest.PRODUCT_ID + "");
                    _CMD.Add("update LOAN_CLASSIFICATION_MASTER set LOAN_CLASS_CODE=upper('" + _loanClassificationRequest.LOAN_CLASS_CODE + "'),DESCRIPTION = upper('" + _loanClassificationRequest.LOAN_CLASSIFICATION_NAME + "'),PRODUCT_ID = " +_loanClassificationRequest.PRODUCT_ID + ",STATUS_ID = " + _loanClassificationRequest.STATUS_ID + ",MODIFIED_BY = '" + _loanClassificationRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where LOAN_CLASSIFICATION_ID = " + _loanClassificationRequest.LOAN_CLASSIFICATION_ID + " and firm_id = " + _loanClassificationRequest.FIRM_ID + "  and product_id = " + _loanClassificationRequest.PRODUCT_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        loanClassificationResponse.status.code = APIStatus.success;
                        loanClassificationResponse.status.message = "Success";
                        loanClassificationResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        loanClassificationResponse.status.code = APIStatus.failed;
                        loanClassificationResponse.status.message = "Updation Failed";
                        loanClassificationResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    loanClassificationResponse.status.code = APIStatus.alreadyExist;
                    loanClassificationResponse.status.message = "Loan Classification already exists";
                    loanClassificationResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.exception;
                loanClassificationResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassification/UpdateLoanClassification", _loanClassificationRequest.ToString(), ex.Message, null);

            }
            return loanClassificationResponse;
        }

        public LoanClassificationResponse DeleteLoanClassification(LoanClassificationRequest _loanClassificationRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoanClassificationResponse loanClassificationResponse = new LoanClassificationResponse();
            if (_loanClassificationRequest.LOAN_CLASSIFICATION_ID == 0)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationResponse.status.message = "invalid loan classification id";
                return loanClassificationResponse;
            }
            if (_loanClassificationRequest.MODIFIED_BY == string.Empty)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationResponse.status.message = "Please enter Modified By";
                return loanClassificationResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO LOAN_CLASSIFICATION_MASTER_HIS select * from LOAN_CLASSIFICATION_MASTER where LOAN_CLASSIFICATION_ID = " + _loanClassificationRequest.LOAN_CLASSIFICATION_ID + " and firm_id = " + _loanClassificationRequest.FIRM_ID + "  and product_id = " + _loanClassificationRequest.PRODUCT_ID + "");
                _CMD.Add("update LOAN_CLASSIFICATION_MASTER set STATUS_ID = " + _loanClassificationRequest.STATUS_ID + ",MODIFIED_BY = '" + _loanClassificationRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where LOAN_CLASSIFICATION_ID = " + _loanClassificationRequest.LOAN_CLASSIFICATION_ID + " and firm_id = " + _loanClassificationRequest.FIRM_ID + "  and product_id = " + _loanClassificationRequest.PRODUCT_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    loanClassificationResponse.status.code = APIStatus.success;
                    loanClassificationResponse.status.message = "Success";
                    loanClassificationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassificationResponse.status.code = APIStatus.failed;
                    loanClassificationResponse.status.message = "Deletion Failed";
                    loanClassificationResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                loanClassificationResponse.status.flag = ProcessStatus.failed;
                loanClassificationResponse.status.code = APIStatus.exception;
                loanClassificationResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassification/DeleteLoanClassification", _loanClassificationRequest.ToString(), ex.Message, null);

            }
            return loanClassificationResponse;
        }
    }
}
