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
    public class RepaymentConfigManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public RepaymentConfigResponse GetRepaymentConfigData(GeneralRequest _generalRequest)
        {
            RepaymentConfigResponse repaymentConfigResponse = new RepaymentConfigResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> repayModeList = new List<CommonMasterProperties>();
            List<PaymentModeProperties> paymodeList = new List<PaymentModeProperties>();
            try
            {              
                string query = string.Empty;                
                query = "select t1.REPYMNT_CONFIG_ID,t1.REPAYMENT_MODE_ID,t1.PRESENTATION_BUFFER_DAYS,t1.MIN_GAP_DAYS_RESCHEDULING,t1.MIN_DAYS_REPAY_MODE_CHANGE,t1.INST_KEPT_SAME,t1.PAYMENT_MODE_ID,t1.PRODUCT_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.payment_mode as PAYMENT_MODE,t3.common_data_name as REPAYMENT_MODE  from REPAYMENT_CONFIGURATION t1,PAYMENT_MODE t2,Common_Master t3 where t1.PAYMENT_MODE_ID = t2.PAYMENT_MODE_ID and t1.REPAYMENT_MODE_ID = t3.common_data_id and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t3.common_data_name";   
                LoansManager loansManager = new LoansManager();
                paymodeList = loansManager.GetPaymentModes(_generalRequest,2).paymentModeList;
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 8;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                repayModeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                List<RepaymentConfigProperties> repayConfigList = objDbConnectionHandler.GetRecords<RepaymentConfigProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (repayConfigList.Count() > 0 || repayModeList.Count() > 0 || paymodeList.Count() > 0)
                {
                    repaymentConfigResponse.paymentModeList = paymodeList;
                    repaymentConfigResponse.repaymentConfigList = repayConfigList;
                    repaymentConfigResponse.repaymentModeList = repayModeList;
                    repaymentConfigResponse.statusList = statusList;
                    repaymentConfigResponse.status.code = APIStatus.success;
                    repaymentConfigResponse.status.message = "Success";
                    repaymentConfigResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    repaymentConfigResponse.status.code = APIStatus.no_Data_Found;
                    repaymentConfigResponse.status.message = "No Data Found";
                    repaymentConfigResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.exception;
                repaymentConfigResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RepaymentConfiguration/getRepaymentConfigurationData", _generalRequest.ToString(), ex.Message, null);
            }
            return repaymentConfigResponse;
        }        
        public RepaymentConfigResponse AddRepaymentConfig(RepaymentConfigRequest _repaymentConfigRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RepaymentConfigResponse repaymentConfigResponse = new RepaymentConfigResponse();           
            try
            {
                int repay_config_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 9 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 9  ");
                _CMD.Add("insert into REPAYMENT_CONFIGURATION(FIRM_ID,REPYMNT_CONFIG_ID,REPAYMENT_MODE_ID,PRESENTATION_BUFFER_DAYS,MIN_GAP_DAYS_RESCHEDULING,MIN_DAYS_REPAY_MODE_CHANGE,INST_KEPT_SAME,PAYMENT_MODE_ID,PRODUCT_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _repaymentConfigRequest.FIRM_ID + "," + repay_config_id + "," + _repaymentConfigRequest.REPAYMENT_MODE_ID + "," + _repaymentConfigRequest.PRESENTATION_BUFFER_DAYS + "," + _repaymentConfigRequest.MIN_GAP_DAYS_RESCHEDULING + "," + _repaymentConfigRequest.MIN_DAYS_REPAY_MODE_CHANGE + "," + _repaymentConfigRequest.INST_KEPT_SAME + "," + _repaymentConfigRequest.PAYMENT_MODE_ID + "," + _repaymentConfigRequest.PRODUCT_ID + "," + _repaymentConfigRequest.STATUS_ID + ",'" + _repaymentConfigRequest.ENTERED_BY + "',sysdate)");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    repaymentConfigResponse.status.code = APIStatus.success;
                    repaymentConfigResponse.status.message = "Success";
                    repaymentConfigResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    repaymentConfigResponse.status.code = APIStatus.failed;
                    repaymentConfigResponse.status.message = "Insertion Failed";
                    repaymentConfigResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.exception;
                repaymentConfigResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RepaymentConfiguration", _repaymentConfigRequest.ToString(), ex.Message, null);
            }
            return repaymentConfigResponse;
        }
        public RepaymentConfigResponse UpdateRepaymentConfig(RepaymentConfigRequest _repaymentConfigRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RepaymentConfigResponse repaymentConfigResponse = new RepaymentConfigResponse();
            if (_repaymentConfigRequest.REPAYMENT_CONFIG_ID == 0)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.invalidParameterValue;
                repaymentConfigResponse.status.message = "invalid repayment configuration id";
                return repaymentConfigResponse;
            }
            if (_repaymentConfigRequest.MODIFIED_BY == string.Empty)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.invalidParameterValue;
                repaymentConfigResponse.status.message = "Please enter Modified By";
                return repaymentConfigResponse;
            }
            try
            {               
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("INSERT INTO Repayment_Configuration_his select * from REPAYMENT_CONFIGURATION where REPYMNT_CONFIG_ID = " + _repaymentConfigRequest.REPAYMENT_CONFIG_ID + " and firm_id = " + _repaymentConfigRequest.FIRM_ID + " and product_id = " + _repaymentConfigRequest.PRODUCT_ID + "");
                _CMD.Add("update REPAYMENT_CONFIGURATION set REPAYMENT_MODE_ID=" + _repaymentConfigRequest.REPAYMENT_MODE_ID + ",PRESENTATION_BUFFER_DAYS = " + _repaymentConfigRequest.PRESENTATION_BUFFER_DAYS + ",MIN_GAP_DAYS_RESCHEDULING = " + _repaymentConfigRequest.MIN_GAP_DAYS_RESCHEDULING + ",MIN_DAYS_REPAY_MODE_CHANGE = " + _repaymentConfigRequest.MIN_DAYS_REPAY_MODE_CHANGE + ",INST_KEPT_SAME = " + _repaymentConfigRequest.INST_KEPT_SAME + ",PAYMENT_MODE_ID = " + _repaymentConfigRequest.PAYMENT_MODE_ID + ",PRODUCT_ID = " + _repaymentConfigRequest.PRODUCT_ID + ",STATUS_ID = " + _repaymentConfigRequest.STATUS_ID + ",MODIFIED_BY = '" + _repaymentConfigRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where REPYMNT_CONFIG_ID = " + _repaymentConfigRequest.REPAYMENT_CONFIG_ID + " and firm_id = " + _repaymentConfigRequest.FIRM_ID + " and product_id = " + _repaymentConfigRequest.PRODUCT_ID + "");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    repaymentConfigResponse.status.code = APIStatus.success;
                    repaymentConfigResponse.status.message = "Success";
                    repaymentConfigResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    repaymentConfigResponse.status.code = APIStatus.failed;
                    repaymentConfigResponse.status.message = "Updation Failed";
                    repaymentConfigResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.exception;
                repaymentConfigResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RepaymentConfiguration/UpdateRepaymentConfiguration", _repaymentConfigRequest.ToString(), ex.Message, null);
            }
            return repaymentConfigResponse;
        }

        public RepaymentConfigResponse DeleteRepaymentConfig(RepaymentConfigRequest _repaymentConfigRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            RepaymentConfigResponse repaymentConfigResponse = new RepaymentConfigResponse();
            if (_repaymentConfigRequest.REPAYMENT_CONFIG_ID == 0)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.invalidParameterValue;
                repaymentConfigResponse.status.message = "invalid repayment configuration id";
                return repaymentConfigResponse;
            }
            if (_repaymentConfigRequest.MODIFIED_BY == string.Empty)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.invalidParameterValue;
                repaymentConfigResponse.status.message = "Please enter Modified By";
                return repaymentConfigResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO Repayment_Configuration_his select * from REPAYMENT_CONFIGURATION where REPYMNT_CONFIG_ID = " + _repaymentConfigRequest.REPAYMENT_CONFIG_ID + " and firm_id = " + _repaymentConfigRequest.FIRM_ID + " and product_id = " + _repaymentConfigRequest.PRODUCT_ID + "");
                _CMD.Add("update REPAYMENT_CONFIGURATION set STATUS_ID = " + _repaymentConfigRequest.STATUS_ID + ",MODIFIED_BY = '" + _repaymentConfigRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where REPYMNT_CONFIG_ID = " + _repaymentConfigRequest.REPAYMENT_CONFIG_ID + " and firm_id = " + _repaymentConfigRequest.FIRM_ID + " and product_id = " + _repaymentConfigRequest.PRODUCT_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    repaymentConfigResponse.status.code = APIStatus.success;
                    repaymentConfigResponse.status.message = "Success";
                    repaymentConfigResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    repaymentConfigResponse.status.code = APIStatus.failed;
                    repaymentConfigResponse.status.message = "Deletion Failed";
                    repaymentConfigResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                repaymentConfigResponse.status.flag = ProcessStatus.failed;
                repaymentConfigResponse.status.code = APIStatus.exception;
                repaymentConfigResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RepaymentConfiguration/DeleteRepaymentConfiguration", _repaymentConfigRequest.ToString(), ex.Message, null);
            }
            return repaymentConfigResponse;
        }
    }
}
