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
    public class PaymentModeManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PaymentModeResponse GetPaymentModes(int flag, GeneralRequest _generalRequest)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();            
            string query = string.Empty;        
            try
            {
                if (flag == 1)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id in(1,2) and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else if (flag==2)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=2 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + "and t1.CLEARANCE_METHOD=1 order by t1.PAYMENT_MODE";

                }
                else if (flag == 3)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=3 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else
                {
                    query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";


                }
               // query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                LoansManager loansManager = new LoansManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<PaymentModeProperties> payModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payModeList.Count() > 0 || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    paymentModeResponse.statusList = statusList;
                    paymentModeResponse.accountNoList = accountList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/getPaymentModes", _generalRequest.ToString(), ex.Message, null);

            }
            return paymentModeResponse;
        }
        public PaymentModeResponse GetModesOfPayment(int flag, GeneralRequest _generalRequest)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                {
                    query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=1",DbConnectionHandler.SQLMode.Query,null);

                }
                else if (flag == 2)
                {
                    query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=2", DbConnectionHandler.SQLMode.Query, null);
                }
                else if (flag == 3)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=3 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else
                {
                    query = objDbConnectionHandler.GetRecord<string>("select query from tbl_query_table where q_id=3", DbConnectionHandler.SQLMode.Query, null);


                }
                // query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetDataFromCommonMaster(commonMasterRequest).commonDataList;
                LoansManager loansManager = new LoansManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList1(firmRequest).accountList;
                query = query.Replace(":l1",_generalRequest.FIRM_ID.ToString()).Replace(":l2", _generalRequest.PRODUCT_ID.ToString());

                List<PaymentModeProperties> payModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //string excuter = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                //List<CustLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<CustLoanProperties>(excuter, DbConnectionHandler.SQLMode.Query, null);

                if (payModeList.Count() > 0 || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    paymentModeResponse.statusList = statusList;
                    paymentModeResponse.accountNoList = accountList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/GetModesOfPayment", _generalRequest.ToString(), ex.Message, null);
            }
            return paymentModeResponse;
        }
        public PaymentModeResponse AddPaymentModes(PaymentModeRequest _paymentModeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from payment_mode where firm_id = " + _paymentModeRequest.FIRM_ID + " and upper(PAYMENT_MODE)=upper('" + _paymentModeRequest.PAYMENT_MODE + "') AND product_id = " + _paymentModeRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int pay_mode_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 22 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 22");
                    _CMD.Add("insert into payment_mode(FIRM_ID,PAYMENT_MODE_ID,PAYMENT_MODE,LEDGER_ID,CLEARANCE_METHOD,IS_AUTOMATED_PRESENTATION,PRODUCT_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _paymentModeRequest.FIRM_ID + "," + pay_mode_id + ",upper('" + _paymentModeRequest.PAYMENT_MODE + "')," + _paymentModeRequest.LEDGER_ID + "," + _paymentModeRequest.CLEARANCE_METHOD + "," + _paymentModeRequest.IS_AUTOMATED_PRESENTATION + "," + _paymentModeRequest.PRODUCT_ID + "," + _paymentModeRequest.STATUS_ID + ",'" + _paymentModeRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        paymentModeResponse.status.code = APIStatus.success;
                        paymentModeResponse.status.message = "Success";
                        paymentModeResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        paymentModeResponse.status.code = APIStatus.failed;
                        paymentModeResponse.status.message = "Insertion Failed";
                        paymentModeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.alreadyExist;
                    paymentModeResponse.status.message = "Payment mode already exists";
                    paymentModeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode", _paymentModeRequest.ToString(), ex.Message, null);
            }
            return paymentModeResponse;
        }
        public PaymentModeResponse UpdatePaymentModes(PaymentModeRequest _paymentModeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            if (_paymentModeRequest.PAYMENT_MODE_ID == 0)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.invalidParameterValue;
                paymentModeResponse.status.message = "invalid payment mode id";
                return paymentModeResponse;
            }
            if (_paymentModeRequest.MODIFIED_BY == string.Empty)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.invalidParameterValue;
                paymentModeResponse.status.message = "Please enter Modified By";
                return paymentModeResponse;
            }
            try
            {              
                 List<string> _CMD = new List<string>();
                _CMD.Clear();
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from payment_mode where firm_id = " + _paymentModeRequest.FIRM_ID + " and upper(PAYMENT_MODE)=upper('" + _paymentModeRequest.PAYMENT_MODE + "') and PAYMENT_MODE_ID != " + _paymentModeRequest.PAYMENT_MODE_ID + " AND product_id = " + _paymentModeRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    _CMD.Add("INSERT INTO payment_mode_his select * from payment_mode where payment_mode_id = " + _paymentModeRequest.PAYMENT_MODE_ID + " and firm_id = " + _paymentModeRequest.FIRM_ID + "");
                    _CMD.Add("update payment_mode set PAYMENT_MODE=upper('" + _paymentModeRequest.PAYMENT_MODE + "'),LEDGER_ID =" + _paymentModeRequest.LEDGER_ID + ",CLEARANCE_METHOD = " + _paymentModeRequest.CLEARANCE_METHOD + ",IS_AUTOMATED_PRESENTATION = " + _paymentModeRequest.IS_AUTOMATED_PRESENTATION + ",STATUS_ID = " + _paymentModeRequest.STATUS_ID + ",MODIFIED_BY = '" + _paymentModeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where payment_mode_id = " + _paymentModeRequest.PAYMENT_MODE_ID + " and firm_id = " + _paymentModeRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        paymentModeResponse.status.code = APIStatus.success;
                        paymentModeResponse.status.message = "Success";
                        paymentModeResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        paymentModeResponse.status.code = APIStatus.failed;
                        paymentModeResponse.status.message = "Updation Failed";
                        paymentModeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.alreadyExist;
                    paymentModeResponse.status.message = "Payment mode already exists";
                    paymentModeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/UpdatePaymentMode", _paymentModeRequest.ToString(), ex.Message, null);
            }
            return paymentModeResponse;
        }

        public PaymentModeResponse DeletePaymentModes(PaymentModeRequest _paymentModeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            if (_paymentModeRequest.PAYMENT_MODE_ID == 0)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.invalidParameterValue;
                paymentModeResponse.status.message = "invalid payment mode id";
                return paymentModeResponse;
            }
            if (_paymentModeRequest.MODIFIED_BY == string.Empty)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.invalidParameterValue;
                paymentModeResponse.status.message = "Please enter Modified By";
                return paymentModeResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO payment_mode_his select * from payment_mode where payment_mode_id = " + _paymentModeRequest.PAYMENT_MODE_ID + " and firm_id = " + _paymentModeRequest.FIRM_ID + "");
                _CMD.Add("update payment_mode set STATUS_ID = " + _paymentModeRequest.STATUS_ID + ",MODIFIED_BY = '" + _paymentModeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where payment_mode_id = " + _paymentModeRequest.PAYMENT_MODE_ID + " and firm_id = " + _paymentModeRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.failed;
                    paymentModeResponse.status.message = "Deletion Failed";
                    paymentModeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/DeletePaymentMode", _paymentModeRequest.ToString(), ex.Message, null);
            }
            return paymentModeResponse;
        }



        public PaymentModeResponse GetClearencePayment(int flag, GeneralRequest _generalRequest)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            string query = string.Empty;
            try
            {
                
                query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=2 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + "and t1.CLEARANCE_METHOD=1 order by t1.PAYMENT_MODE";

                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                LoansManager loansManager = new LoansManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<PaymentModeProperties> payModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payModeList.Count() > 0 || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    paymentModeResponse.statusList = statusList;
                    paymentModeResponse.accountNoList = accountList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode", _generalRequest.ToString(), ex.Message, null);
            }
            return paymentModeResponse;
        }
        public GetPaymentModeResponse GtePaymentMode()
        {

            GetPaymentModeResponse response = new GetPaymentModeResponse();
            List<GetpaymentModesProperties> paymentmode = new List<GetpaymentModesProperties>();
            try
            {

                string query = "select t.* from TBL_PAYMENTMODE_CUSTOMER t where t.status=1";

                response.paymentModes = objDbConnectionHandler.GetRecords<GetpaymentModesProperties>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
                if (response.paymentModes.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Internal Server Error";
                response.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/GetPayModes", "".ToString(), ex.Message, null);
            }
            return response;
        }
        public  SubAccountSResponse getSubAccount(SubAccountRequest request)
        {
            SubAccountSResponse response = new SubAccountSResponse();
            InstCollectionManager manager = new InstCollectionManager();
            try
            {


                int accountNo = objDbConnectionHandler.GetRecord<int>("select ledger_id from payment_mode where payment_mode_id=" + request.id, DbConnectionHandler.SQLMode.Query, null);
                SubAccountSearchRequest searchRequest = new SubAccountSearchRequest();
                searchRequest.Firm_ID = 1;
                searchRequest.Branch_ID = 1;
                searchRequest.Account_No = accountNo;
                List<SubAccountSearchProperties> subAccountList = manager.GetSubAccountList(searchRequest).accountList;
                if(subAccountList!=null)
                {
                    response.accountNo = accountNo;
                    response.accountList = subAccountList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch(Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Internal Server Error";
                response.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/GetSubAccounts", request.ToString(), ex.Message, null);
            }
            return response;
        }



        public PaymentModeResponse Adjustschedule(int flag, GeneralRequest _generalRequest)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id in(1,2) and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else if (flag == 2)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=2 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + "and t1.CLEARANCE_METHOD=1 order by t1.PAYMENT_MODE";

                }
                else if (flag == 3)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=3 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else
                {
                    query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";


                }
                // query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                LoansManager loansManager = new LoansManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<PaymentModeProperties> payModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payModeList.Count() > 0 || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    paymentModeResponse.statusList = statusList;
                    paymentModeResponse.accountNoList = accountList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/adjustschedule", _generalRequest.ToString(), ex.Message, null);

            }
            return paymentModeResponse;
        }
    }
}
