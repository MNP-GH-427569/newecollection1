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
using Oracle.ManagedDataAccess.Client;
namespace LMSAPI.V1.BLL
{
    public class CollectionReversalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public CollectionDataResponse GetCollectionData(LoanDataRequest _loanDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CollectionDataResponse collectionDataResponse = new CollectionDataResponse();

            LoansManager loansManager = new LoansManager();
            try
            {
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from lms_tw.loan_master l where l.loan_id = '" + _loanDataRequest.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                //string query = "select distinct t1.trans_id,t1.branch_id,t1.firm_id,t1.collection_amount, "+
                //               " t1.receipt_date,t1.RECEIPT_NUMBER ,t1.instrument_reference_no,p.payment_mode, "+
                //               " sm.account_name account_type "+
                //               " from loan_collection_master t1 left outer join subsidary_transaction s on t1.trans_id=s.trans_id "+
                //               " left outer join subsidary_master sm on s.account_no=sm.account_no ,loan_master t2,payment_mode p "+
                //               " where t1.loan_id = t2.loan_id and p.payment_mode_id=t1.instrument_id  and t1.status_id = 1 "+
                //               " and t2.loan_status = 1 and t1.collection_status in (1,2)  "+
                //               " and t1.loan_id = " + _loanDataRequest.Loan_ID + " and t1.firm_id = " + _loanDataRequest.FIRM_ID + " and t1.product_id = " + productid +
                //               "  and t1.trans_id not in (select cr.trans_id from loan_collection_reversal cr where cr.loan_id=t1.loan_id and cr.product_id=t1.product_id and cr.status in (2,1)) order by t1.receipt_date ";
                string query = "select distinct t1.trans_id, t1.branch_id, t1.firm_id, t1.collection_amount, max(trunc(td.tra_dt))receipt_date, t1.RECEIPT_NUMBER, t1.instrument_reference_no, p.payment_mode, sm.account_name account_type from lms_tw.loan_master t2, lms_tw.loan_collection_master t1 left outer join lms_tw.payment_mode p on p.payment_mode_id = t1.instrument_id and p.product_id = t1.product_id and p.firm_id = t1.firm_id left outer join lms_tw.subsidary_master sm on p.ledger_id = sm.PARENT_ACC and t1.subaccount_no = sm.ACCOUNT_NO and t1.firm_id = sm.FIRM_ID and t1.branch_id = sm.BRANCH_ID left outer join lms_tw.subsidary_transaction s on t1.trans_id = s.trans_id join lms_tw.transaction_detail td on td.trans_id=t1.trans_id where t1.loan_id = t2.loan_id and t1.status_id = 1 and t2.loan_status = 1 and t1.collection_status in (1, 2) and t1.loan_id ='"+ _loanDataRequest.Loan_ID+"' and t1.firm_id ="+ _loanDataRequest.FIRM_ID+" and t1.product_id = "+ productid+" and t1.trans_id not in (select cr.trans_id from lms_tw.loan_collection_reversal cr where cr.loan_id = t1.loan_id and cr.product_id = t1.product_id and cr.status in (2, 1)) group by t1.trans_id, t1.branch_id, t1.firm_id, t1.collection_amount,t1.RECEIPT_NUMBER, t1.instrument_reference_no, p.payment_mode, sm.account_name order by receipt_date";
                //string query = "select distinct t1.trans_id,t1.branch_id,t1.firm_id,t1.collection_amount,t1.receipt_date,t1.RECEIPT_NUMBER ,t1.instrument_reference_no,p.payment_mode,  sm.account_name account_type from loan_collection_master t1 left outer join subsidary_transaction s on t1.trans_id=s.trans_id left outer join subsidary_master sm on s.account_no=sm.account_no ,loan_master t2,payment_mode p  where t1.loan_id = t2.loan_id and p.payment_mode_id=t1.instrument_id  and t1.status_id = 1 and t2.loan_status = 1 and t1.collection_status in (1,2) and t1.collection_status <> 1 and t1.loan_id = " + _loanDataRequest.Loan_ID + " and t1.firm_id = " + _loanDataRequest.FIRM_ID + " and t1.product_id = " + _loanDataRequest.Product_ID + " and t1.branch_id = " + _loanDataRequest.BRANCH_ID + "";

                List<CollectionDataProperties> collList = objDbConnectionHandler.GetRecords<CollectionDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (collList.Count() > 0)
                {
                    collectionDataResponse.collDataList = collList;
                    collectionDataResponse.status.code = APIStatus.success;
                    collectionDataResponse.status.message = "Success";
                    collectionDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionDataResponse.status.code = APIStatus.no_Data_Found;
                    collectionDataResponse.status.message = "No Data Found";
                    collectionDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionDataResponse.status.flag = ProcessStatus.failed;
                collectionDataResponse.status.code = APIStatus.exception;
                collectionDataResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversal/getCollectionData", _loanDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionDataResponse;
        }

        public CollectionReversalResponse CollectionReversalRequest(CollectionReversalRequest _collectionReversalRequest)
        {
            CollectionReversalResponse collectionReversalResponse = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + _collectionReversalRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _collectionReversalRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", _collectionReversalRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", productid, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", _collectionReversalRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("TransId", _collectionReversalRequest.TRANS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("TransDt", _collectionReversalRequest.TRANS_DATE, DbType.DateTime, ParameterDirection.Input);
                param1.Add("TransAmt", _collectionReversalRequest.TRANS_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("EnteredBy", _collectionReversalRequest.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Remark_id", _collectionReversalRequest.REMARKS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("remark_Text", _collectionReversalRequest.REMARKS_TEXT, DbType.String, ParameterDirection.Input, 500);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_coll_Reversal_Request", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                collectionReversalResponse.outputMessage = strings;
                collectionReversalResponse.status.code = APIStatus.success;
                collectionReversalResponse.status.message = "Success";
                collectionReversalResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                collectionReversalResponse.status.flag = ProcessStatus.failed;
                collectionReversalResponse.status.code = APIStatus.exception;
                collectionReversalResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversal", _collectionReversalRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionReversalResponse;
        }
    }
}
