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
    public class InstrReturnReasonManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public InstrReturnReasonResponse GetInstrReturnReason(GeneralRequest _generalRequest)
        {
            InstrReturnReasonResponse instrReturnReasonResponse = new InstrReturnReasonResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> chargeApplTypeList = new List<CommonMasterProperties>();
            List<PaymentModeProperties> paymodeList = new List<PaymentModeProperties>();
            List<TransactionTypeProperties> transtypeList = new List<TransactionTypeProperties>();
            try
            {              
                string query = string.Empty;                
                query = "select t1.INSTRUMENT_RET_REASON_ID,t1.PAYMENT_MODE_ID,t1.REASON_CODE,t1.REASON_DESCRIPTION,t1.TRANSACTIONTYPE_ID,t1.IS_CHARGEABLE,t1.AMOUNT,t1.AMOUNT_PERCENTAGE,t1.CHARGE_APPL_TYPE_ID,t1.PRODUCT_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.payment_mode as PAYMENT_MODE,t3.common_data_name as CHARGE_APPLICABLE_TYPE  from Instrument_Return_Reason t1,PAYMENT_MODE t2,Common_Master t3 where t1.PAYMENT_MODE_ID = t2.PAYMENT_MODE_ID and t1.CHARGE_APPL_TYPE_ID = t3.common_data_id and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.REASON_DESCRIPTION";   
                LoansManager loansManager = new LoansManager();
                paymodeList = loansManager.GetPaymentModes(_generalRequest,1).paymentModeList;
                TransactionTypeManager transactionTypeManager = new TransactionTypeManager();
                transtypeList = transactionTypeManager.GetTransactionType(_generalRequest).transTypeList;
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 9;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                chargeApplTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                List<InstrReturnReasonProperties> instrReturnList = objDbConnectionHandler.GetRecords<InstrReturnReasonProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (instrReturnList.Count() > 0 || chargeApplTypeList.Count() > 0 || paymodeList.Count() > 0)
                {
                    instrReturnReasonResponse.chargeTypeList = chargeApplTypeList;
                    instrReturnReasonResponse.instrReturnList = instrReturnList;
                    instrReturnReasonResponse.paymodeList = paymodeList;
                    instrReturnReasonResponse.statusList = statusList;
                    instrReturnReasonResponse.transTypeList = transtypeList;
                    instrReturnReasonResponse.status.code = APIStatus.success;
                    instrReturnReasonResponse.status.message = "Success";
                    instrReturnReasonResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instrReturnReasonResponse.status.code = APIStatus.no_Data_Found;
                    instrReturnReasonResponse.status.message = "No Data Found";
                    instrReturnReasonResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.exception;
                instrReturnReasonResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentReturnReason/getInstrReturnReasonData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrReturnReasonResponse;
        }        
        public InstrReturnReasonResponse AddInstrumentReturnReason(InstrReturnReasonRequest _instrReturnReasonRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            InstrReturnReasonResponse instrReturnReasonResponse = new InstrReturnReasonResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from instrument_return_reason where firm_id = " + _instrReturnReasonRequest.FIRM_ID + " and product_id = " + _instrReturnReasonRequest.PRODUCT_ID + " and upper(REASON_DESCRIPTION)=upper('" + _instrReturnReasonRequest.REASON_DESCRIPTION + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int instr_return_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 8 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 8");
                    _CMD.Add("insert into instrument_return_reason(FIRM_ID,INSTRUMENT_RET_REASON_ID,PAYMENT_MODE_ID,REASON_CODE,REASON_DESCRIPTION,TRANSACTIONTYPE_ID,IS_CHARGEABLE,AMOUNT,AMOUNT_PERCENTAGE,CHARGE_APPL_TYPE_ID,PRODUCT_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _instrReturnReasonRequest.FIRM_ID + "," + instr_return_id + "," + _instrReturnReasonRequest.PAYMENT_MODE_ID + ",upper('" + _instrReturnReasonRequest.REASON_CODE + "'),upper('" + _instrReturnReasonRequest.REASON_DESCRIPTION + "')," + _instrReturnReasonRequest.TRANSACTIONTYPE_ID + "," + _instrReturnReasonRequest.IS_CHARGEABLE + "," + _instrReturnReasonRequest.AMOUNT + "," + _instrReturnReasonRequest.AMOUNT_PERCENTAGE + "," + _instrReturnReasonRequest.CHARGE_APPL_TYPE_ID + ", " + _instrReturnReasonRequest.PRODUCT_ID + "," + _instrReturnReasonRequest.STATUS_ID + ",'" + _instrReturnReasonRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        instrReturnReasonResponse.status.code = APIStatus.success;
                        instrReturnReasonResponse.status.message = "Success";
                        instrReturnReasonResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        instrReturnReasonResponse.status.code = APIStatus.failed;
                        instrReturnReasonResponse.status.message = "Insertion Failed";
                        instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    instrReturnReasonResponse.status.code = APIStatus.alreadyExist;
                    instrReturnReasonResponse.status.message = "Reason already exists";
                    instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.exception;
                instrReturnReasonResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentReturnReason", _instrReturnReasonRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrReturnReasonResponse;
        }
        public InstrReturnReasonResponse UpdateInstrumentReturnReason(InstrReturnReasonRequest _instrReturnReasonRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            InstrReturnReasonResponse instrReturnReasonResponse = new InstrReturnReasonResponse();
            if (_instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID == 0)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.invalidParameterValue;
                instrReturnReasonResponse.status.message = "invalid instrument return reason id";
                return instrReturnReasonResponse;
            }
            if (_instrReturnReasonRequest.MODIFIED_BY == string.Empty)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.invalidParameterValue;
                instrReturnReasonResponse.status.message = "Please enter Modified By";
                return instrReturnReasonResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from instrument_return_reason where firm_id = " + _instrReturnReasonRequest.FIRM_ID + " and product_id = " + _instrReturnReasonRequest.PRODUCT_ID + " and upper(REASON_DESCRIPTION)=upper('" + _instrReturnReasonRequest.REASON_DESCRIPTION + "') and INSTRUMENT_RET_REASON_ID != " + _instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO instrument_return_reason_his select * from instrument_return_reason where INSTRUMENT_RET_REASON_ID = " + _instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID + " and firm_id = " + _instrReturnReasonRequest.FIRM_ID + " and product_id = " + _instrReturnReasonRequest.PRODUCT_ID + "");
                    _CMD.Add("update instrument_return_reason set PAYMENT_MODE_ID=" + _instrReturnReasonRequest.PAYMENT_MODE_ID + ",REASON_CODE = upper('" + _instrReturnReasonRequest.REASON_CODE + "'),REASON_DESCRIPTION = upper('" + _instrReturnReasonRequest.REASON_DESCRIPTION + "'),TRANSACTIONTYPE_ID = " + _instrReturnReasonRequest.TRANSACTIONTYPE_ID + ",IS_CHARGEABLE = " + _instrReturnReasonRequest.IS_CHARGEABLE + ",AMOUNT = " + _instrReturnReasonRequest.AMOUNT + ",AMOUNT_PERCENTAGE = " + _instrReturnReasonRequest.AMOUNT_PERCENTAGE + ",CHARGE_APPL_TYPE_ID = " + _instrReturnReasonRequest.CHARGE_APPL_TYPE_ID + ", PRODUCT_ID = " + _instrReturnReasonRequest.PRODUCT_ID + ",STATUS_ID = " + _instrReturnReasonRequest.STATUS_ID + ",MODIFIED_BY = '" + _instrReturnReasonRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where INSTRUMENT_RET_REASON_ID = " + _instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID + " and firm_id = " + _instrReturnReasonRequest.FIRM_ID + "  and product_id = " + _instrReturnReasonRequest.PRODUCT_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        instrReturnReasonResponse.status.code = APIStatus.success;
                        instrReturnReasonResponse.status.message = "Success";
                        instrReturnReasonResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        instrReturnReasonResponse.status.code = APIStatus.failed;
                        instrReturnReasonResponse.status.message = "Updation Failed";
                        instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    instrReturnReasonResponse.status.code = APIStatus.alreadyExist;
                    instrReturnReasonResponse.status.message = "Reason already exists";
                    instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.exception;
                instrReturnReasonResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentReturnReason/UpdateInstrumentReturnReason", _instrReturnReasonRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrReturnReasonResponse;
        }

        public InstrReturnReasonResponse DeleteInstrumentReturnReason(InstrReturnReasonRequest _instrReturnReasonRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            InstrReturnReasonResponse instrReturnReasonResponse = new InstrReturnReasonResponse();
            if (_instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID == 0)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.invalidParameterValue;
                instrReturnReasonResponse.status.message = "invalid repayment configuration id";
                return instrReturnReasonResponse;
            }
            if (_instrReturnReasonRequest.MODIFIED_BY == string.Empty)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.invalidParameterValue;
                instrReturnReasonResponse.status.message = "Please enter Modified By";
                return instrReturnReasonResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO instrument_return_reason_his select * from instrument_return_reason where INSTRUMENT_RET_REASON_ID = " + _instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID + " and firm_id = " + _instrReturnReasonRequest.FIRM_ID + "  and product_id = " + _instrReturnReasonRequest.PRODUCT_ID + "");
                _CMD.Add("update instrument_return_reason set STATUS_ID = " + _instrReturnReasonRequest.STATUS_ID + ",MODIFIED_BY = '" + _instrReturnReasonRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where INSTRUMENT_RET_REASON_ID = " + _instrReturnReasonRequest.INSTRUMENT_RET_REASON_ID + " and firm_id = " + _instrReturnReasonRequest.FIRM_ID + "  and product_id = " + _instrReturnReasonRequest.PRODUCT_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    instrReturnReasonResponse.status.code = APIStatus.success;
                    instrReturnReasonResponse.status.message = "Success";
                    instrReturnReasonResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instrReturnReasonResponse.status.code = APIStatus.failed;
                    instrReturnReasonResponse.status.message = "Deletion Failed";
                    instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                instrReturnReasonResponse.status.flag = ProcessStatus.failed;
                instrReturnReasonResponse.status.code = APIStatus.exception;
                instrReturnReasonResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InstrumentReturnReason/DeleteInstrumentReturnReason", _instrReturnReasonRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrReturnReasonResponse;
        }
    }
}
