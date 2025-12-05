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
namespace LMSAPI.V1.BLL
{
    public class LoanClassificationCriteriaManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanClassificationCriteriaResponse GetLoanClassCriteriaData(FirmRequest _firmRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClassificationCriteriaResponse loanClassificationCriteriaResponse = new LoanClassificationCriteriaResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();           
            GeneralManager generalManager = new GeneralManager();
            
            CommonMasterRequest commonMasterRequest = new CommonMasterRequest(); 
            try
            {
                string query = "select t1.FIRM_ID,t1.LOAN_CLASS_CRITERIA_ID,t1.LOAN_CLASS_CRITERIA_NAME,t1.PRODUCT_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.product_name as PRODUCT from loan_classification_criteria t1, product_master t2 where t1.product_id = t2.product_id and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.LOAN_CLASS_CRITERIA_ID";
                List<LoanClassificationCriteriaProperties> loanClassificationCriteriaList = objDbConnectionHandler.GetRecords<LoanClassificationCriteriaProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                
                List<ProductMasterProperties> productList = productMasterManager.GetProducts(1, _firmRequest).productList; 

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;             
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 10;
                commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                List<CommonMasterProperties> criteriaTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 11;
                commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                List<CommonMasterProperties> criteriaBasisList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                if (productList.Count() > 0)
                {
                    loanClassificationCriteriaResponse.productList = productList;
                    loanClassificationCriteriaResponse.statusList = statusList;
                    loanClassificationCriteriaResponse.criteriaTypeList = criteriaTypeList;
                    loanClassificationCriteriaResponse.criteriaBasisList = criteriaBasisList;
                    loanClassificationCriteriaResponse.loanClassificationCriteriaList = loanClassificationCriteriaList;
                    loanClassificationCriteriaResponse.status.code = APIStatus.success;
                    loanClassificationCriteriaResponse.status.message = "Success";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.no_Data_Found;
                    loanClassificationCriteriaResponse.status.message = "No Data Found";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.exception;
                loanClassificationCriteriaResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassificationCriteria/getLoanClassCriteriaData", _firmRequest.ToString(), ex.Message, null);

            }
            return loanClassificationCriteriaResponse;
        }
        //public LoanClassificationCriteriaResponse GetLoanClassificationDtls(GeneralRequest _generalRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();

        //    LoanClassificationCriteriaResponse loanClassificationCriteriaResponse = new LoanClassificationCriteriaResponse();

        //    LoanClassificationManager loanClassificationManager = new LoanClassificationManager();           
        //    try
        //    {
        //        List<LoanClassificationProperties> loanclassList = loanClassificationManager.GetLoanClassificationDetails(1, _generalRequest).loanClassificationList;          
        //        if (loanclassList.Count() > 0)
        //        {
        //            loanClassificationCriteriaResponse.loanClassList = loanclassList;
        //            loanClassificationCriteriaResponse.status.code = APIStatus.success;
        //            loanClassificationCriteriaResponse.status.message = "Success";
        //            loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            loanClassificationCriteriaResponse.status.code = APIStatus.no_Data_Found;
        //            loanClassificationCriteriaResponse.status.message = "No Data Found";
        //            loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
        //        loanClassificationCriteriaResponse.status.code = APIStatus.exception;
        //        loanClassificationCriteriaResponse.status.message = ex.Message;
        //    }
        //    return loanClassificationCriteriaResponse;
        //}
        public LoanClassCriteriaDtlRespnse GetLoanClassCriteriaDtls(FirmRequest _firmRequest,int loanClassCriteriaID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            LoanClassCriteriaDtlRespnse loanClassCriteriaDtlRespnse = new LoanClassCriteriaDtlRespnse();
            if (loanClassCriteriaID == 0)
            {
                loanClassCriteriaDtlRespnse.status.flag = ProcessStatus.failed;
                loanClassCriteriaDtlRespnse.status.code = APIStatus.invalidParameterValue;
                loanClassCriteriaDtlRespnse.status.message = "invalid loan classification criteria id";
                return loanClassCriteriaDtlRespnse;
            }
            try
            {
                string query = "select t1.LOAN_CLASSIFICATION_ID,t1.CRITERIA_TYPE_ID,t1.LOAN_CLASS_ENTRY_CRITERIA,t1.CRITERIA_BASIS_ID,t1.IS_REINSTATE,t1.REINSTATE_VALUE,t1.REINSTATE_MONITORING_DAYS,t1.IS_STOP_BILLING_ACCRUAL,t1.INTEREST_SUSPENSION,t1.STOP_LATE_PAY_INT_FEE,t1.STOP_RESCHEDULE,t1.STOP_PRESENTATION,t1.FULL_AMORTIZATION,t2.DESCRIPTION as Loan_Classification,t3.common_data_name as criteria_type,t4.common_data_name as criteria_basis from loan_classification_Crit_dtl t1,loan_classification_master t2,common_master t3,common_master t4 where t1.LOAN_CLASSIFICATION_ID = t2.LOAN_CLASSIFICATION_ID and t1.CRITERIA_TYPE_ID = t3.common_data_id and t1.CRITERIA_BASIS_ID = t4.common_data_id and t1.LOAN_CLASS_CRITERIA_ID = " + loanClassCriteriaID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.LOAN_CLASSIFICATION_ID,t1.CRITERIA_TYPE_ID";
                List<LoanClassCriteriaDtlProperties> loanClassCriteriaDtls = objDbConnectionHandler.GetRecords<LoanClassCriteriaDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);               
                if (loanClassCriteriaDtls.Count() > 0)
                {
                    loanClassCriteriaDtlRespnse.loanClassificationCriteriaDtls = loanClassCriteriaDtls;
                    loanClassCriteriaDtlRespnse.status.code = APIStatus.success;
                    loanClassCriteriaDtlRespnse.status.message = "Success";
                    loanClassCriteriaDtlRespnse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassCriteriaDtlRespnse.status.code = APIStatus.no_Data_Found;
                    loanClassCriteriaDtlRespnse.status.message = "No Data Found";
                    loanClassCriteriaDtlRespnse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanClassCriteriaDtlRespnse.status.flag = ProcessStatus.failed;
                loanClassCriteriaDtlRespnse.status.code = APIStatus.exception;
                loanClassCriteriaDtlRespnse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassificationCriteria/getLoanClassCriteriaDtls", _firmRequest.ToString(), ex.Message, null);

            }
            return loanClassCriteriaDtlRespnse;
        }            
        public LoanClassificationCriteriaResponse AddLoanClassificationCriteria(LoanClassificationCriteriaRequest _loanClassificationCriteriaRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClassificationCriteriaResponse loanClassificationCriteriaResponse = new LoanClassificationCriteriaResponse();           
            try
            {
                int loan_class_criteria_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 11 and firm_id =0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                int loan_class_criteria_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 12 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 11 and product_id=" + _loanClassificationCriteriaRequest.PRODUCT_ID + "");
                _CMD.Add("update key_master set value = value+" + _loanClassificationCriteriaRequest.CRITERIA_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 12");
                _CMD.Add("insert into loan_Classification_Criteria(FIRM_ID,LOAN_CLASS_CRITERIA_ID,LOAN_CLASS_CRITERIA_NAME,PRODUCT_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _loanClassificationCriteriaRequest.FIRM_ID + "," + loan_class_criteria_id + ",'" + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_NAME + "'," + _loanClassificationCriteriaRequest.PRODUCT_ID + "," + _loanClassificationCriteriaRequest.STATUS_ID + ",'" + _loanClassificationCriteriaRequest.ENTERED_BY + "',  sysdate)");
                for(int count = 0;count<= _loanClassificationCriteriaRequest.CRITERIA_DETAILS.Count() - 1;count++)
                { 
                    _CMD.Add("insert into Loan_Classification_Crit_Dtl(FIRM_ID,LOAN_CLASS_CRITERIA_DTLS_ID,LOAN_CLASS_CRITERIA_ID,LOAN_CLASSIFICATION_ID,CRITERIA_TYPE_ID,LOAN_CLASS_ENTRY_CRITERIA,CRITERIA_BASIS_ID,IS_REINSTATE,REINSTATE_VALUE,REINSTATE_MONITORING_DAYS,IS_STOP_BILLING_ACCRUAL,INTEREST_SUSPENSION,STOP_LATE_PAY_INT_FEE,STOP_RESCHEDULE,STOP_PRESENTATION,FULL_AMORTIZATION,ENTERED_BY,ENTERED_DATE)values(" + _loanClassificationCriteriaRequest.FIRM_ID + "," + loan_class_criteria_dtls_id + "," + loan_class_criteria_id + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].LOAN_CLASSIFICATION_ID + ", " + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].CRITERIA_TYPE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].LOAN_CLASS_ENTRY_CRITERIA + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].CRITERIA_BASIS + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].IS_REINSTATE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].REINSTATE_VALUE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].REINSTATE_MONITORING_DAYS + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].IS_STOP_BILLING_ACCRUAL + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].INTEREST_SUSPENSION + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].STOP_LATE_PAY_INT_FEE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].STOP_RESCHEDULE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].STOP_PRESENTATION + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].FULL_AMORTIZATION + ",'" + _loanClassificationCriteriaRequest.ENTERED_BY + "',sysdate)");
                    loan_class_criteria_dtls_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.success;
                    loanClassificationCriteriaResponse.status.message = "Success";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.failed;
                    loanClassificationCriteriaResponse.status.message = "Insertion Failed";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.exception;
                loanClassificationCriteriaResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassificationCriteria", _loanClassificationCriteriaRequest.ToString(), ex.Message, null);

            }
            return loanClassificationCriteriaResponse;
        }
        public LoanClassificationCriteriaResponse UpdateLoanClassificationCriteria(LoanClassificationCriteriaRequest _loanClassificationCriteriaRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanClassificationCriteriaResponse loanClassificationCriteriaResponse = new LoanClassificationCriteriaResponse();
            if (_loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID == 0)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationCriteriaResponse.status.message = "invalid loan classification criteria id";
                return loanClassificationCriteriaResponse;
            }
            if (_loanClassificationCriteriaRequest.MODIFIED_BY == string.Empty)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationCriteriaResponse.status.message = "Please enter Modified By";
                return loanClassificationCriteriaResponse;
            }
            try
            {
                
                int loan_class_criteria_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 12 and firm_id = 0 and branch_id = 0 ", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into loan_Class_Criteria_his select * from loan_Classification_Criteria where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + " and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                _CMD.Add("insert into Loan_Class_Crit_Dtl_his select * from Loan_Classification_Crit_Dtl where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + "  and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                _CMD.Add("update key_master set value = value+" + _loanClassificationCriteriaRequest.CRITERIA_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 12");
                _CMD.Add("update loan_Classification_Criteria set LOAN_CLASS_CRITERIA_NAME = '" + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_NAME + "',PRODUCT_ID = " + _loanClassificationCriteriaRequest.PRODUCT_ID + ",STATUS_ID = " + _loanClassificationCriteriaRequest.STATUS_ID + ",MODIFIED_BY = '" + _loanClassificationCriteriaRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + " and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                _CMD.Add("Delete from Loan_Classification_Crit_Dtl where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + "  and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                for (int count = 0; count <= _loanClassificationCriteriaRequest.CRITERIA_DETAILS.Count() - 1; count++)
                {
                    _CMD.Add("insert into Loan_Classification_Crit_Dtl(FIRM_ID,LOAN_CLASS_CRITERIA_DTLS_ID,LOAN_CLASS_CRITERIA_ID,LOAN_CLASSIFICATION_ID,CRITERIA_TYPE_ID,LOAN_CLASS_ENTRY_CRITERIA,CRITERIA_BASIS_ID,IS_REINSTATE,REINSTATE_VALUE,REINSTATE_MONITORING_DAYS,IS_STOP_BILLING_ACCRUAL,INTEREST_SUSPENSION,STOP_LATE_PAY_INT_FEE,STOP_RESCHEDULE,STOP_PRESENTATION,FULL_AMORTIZATION,MODIFIED_BY,MODIFIED_DATE)values(" + _loanClassificationCriteriaRequest.FIRM_ID + "," + loan_class_criteria_dtls_id + "," + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].LOAN_CLASSIFICATION_ID + ", " + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].CRITERIA_TYPE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].LOAN_CLASS_ENTRY_CRITERIA + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].CRITERIA_BASIS + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].IS_REINSTATE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].REINSTATE_VALUE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].REINSTATE_MONITORING_DAYS + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].IS_STOP_BILLING_ACCRUAL + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].INTEREST_SUSPENSION + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].STOP_LATE_PAY_INT_FEE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].STOP_RESCHEDULE + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].STOP_PRESENTATION + "," + _loanClassificationCriteriaRequest.CRITERIA_DETAILS[count].FULL_AMORTIZATION + ",'" + _loanClassificationCriteriaRequest.MODIFIED_BY + "',sysdate)");
                    loan_class_criteria_dtls_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.success;
                    loanClassificationCriteriaResponse.status.message = "Success";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.failed;
                    loanClassificationCriteriaResponse.status.message = "Insertion Failed";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.exception;
                loanClassificationCriteriaResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassificationCriteria/UpdateLoanClassificationCriteria", _loanClassificationCriteriaRequest.ToString(), ex.Message, null);

            }
            return loanClassificationCriteriaResponse;
        }
        public LoanClassificationCriteriaResponse DeleteLoanClassificationCriteria(LoanClassificationCriteriaRequest _loanClassificationCriteriaRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoanClassificationCriteriaResponse loanClassificationCriteriaResponse = new LoanClassificationCriteriaResponse();
            if (_loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID == 0)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationCriteriaResponse.status.message = "invalid loan classification criteria id";
                return loanClassificationCriteriaResponse;
            }
            if (_loanClassificationCriteriaRequest.MODIFIED_BY == string.Empty)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.invalidParameterValue;
                loanClassificationCriteriaResponse.status.message = "Please enter Modified By";
                return loanClassificationCriteriaResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into loan_Class_Criteria_his select * from loan_Classification_Criteria where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + " and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                _CMD.Add("insert into Loan_Class_Crit_Dtl_his select * from Loan_Classification_Crit_Dtl where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + "  and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                _CMD.Add("update loan_Classification_Criteria set STATUS_ID = " + _loanClassificationCriteriaRequest.STATUS_ID + ",MODIFIED_BY = '" + _loanClassificationCriteriaRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where LOAN_CLASS_CRITERIA_ID = " + _loanClassificationCriteriaRequest.LOAN_CLASS_CRITERIA_ID + " and firm_id = " + _loanClassificationCriteriaRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.success;
                    loanClassificationCriteriaResponse.status.message = "Success";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanClassificationCriteriaResponse.status.code = APIStatus.failed;
                    loanClassificationCriteriaResponse.status.message = "Deletion Failed";
                    loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                loanClassificationCriteriaResponse.status.flag = ProcessStatus.failed;
                loanClassificationCriteriaResponse.status.code = APIStatus.exception;
                loanClassificationCriteriaResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoanClassificationCriteria/DeleteLoanClassificationCriteria", _loanClassificationCriteriaRequest.ToString(), ex.Message, null);

            }
            return loanClassificationCriteriaResponse;
        }
    }
}
