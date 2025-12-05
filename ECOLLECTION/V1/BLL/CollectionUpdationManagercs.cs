using DataAccessLibrary;
using ECOLLECTION.V1.Models.Properties;
using ECOLLECTION.V1.Models.Request;
using ECOLLECTION.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTION.V1.BLL
{
    public class CollectionUpdationManager
    {

        public CollectionUpdationResponse CollectionUpdation(CollectionUpdation1Request collectionUpdationRequest)
        {
            CollectionUpdationResponse collectionUpdationResponse = new CollectionUpdationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (collectionUpdationRequest.flag == 1)
                {
                    string query = "select a.payment_mode, t.FIRM_ID, t.BRANCH_ID, t.LOAN_ID, t.RECEIPT_DATE, t.RECEIPT_NUMBER, t.COLLECTION_AMOUNT, t.INSTRUMENT_ID, t.COLLECTED_BY, t.PRINCIPAL_AMOUNT, t.INTEREST_AMOUNT, t.VAP_AMOUNT, t.OTHER_CHARGES, t.COLLECTION_STATUS, t.TRANS_ID, t.TRANSACTION_TYPE, t.ENTERED_BY, t.ENTERED_ON, t.COLLECTION_ID, t.PRODUCT_ID, t.INSTRUMENT_REFERENCE_NO, t.INSTRUMENT_DATE, t.CUSTOMER_NAME from loan_collection_master t, payment_mode a where t.Collection_status = 6 and t.status_id = 1 and a.payment_mode_id = t.instrument_id and a.product_id = t.product_id and t.receipt_date between to_date('" + collectionUpdationRequest.from_date + "','dd-mm-yyyy') and to_date('" + collectionUpdationRequest.to_date + "','dd-mm-yyyy') and t.LOAN_ID ='"+ collectionUpdationRequest.loan_id+ "' order by payment_mode";
                    List<CollectionUpdationProperties> collectionUpdationList = objDbConnectionHandler.GetRecords<CollectionUpdationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    collectionUpdationResponse.status.message = "Success";
                    collectionUpdationResponse.status.code = APIStatus.success;
                    collectionUpdationResponse.status.flag = ProcessStatus.success;
                }
                if (collectionUpdationRequest.flag == 2)
                {
                    string query = "select a.payment_mode, t.FIRM_ID, t.BRANCH_ID, t.LOAN_ID, t.RECEIPT_DATE, t.RECEIPT_NUMBER, t.COLLECTION_AMOUNT, t.INSTRUMENT_ID, t.COLLECTED_BY, t.PRINCIPAL_AMOUNT, t.INTEREST_AMOUNT, t.VAP_AMOUNT, t.OTHER_CHARGES, t.COLLECTION_STATUS, t.TRANS_ID, t.TRANSACTION_TYPE, t.ENTERED_BY, t.ENTERED_ON, t.COLLECTION_ID, t.PRODUCT_ID, t.INSTRUMENT_REFERENCE_NO, t.INSTRUMENT_DATE, t.CUSTOMER_NAME from loan_collection_master t, payment_mode a where t.Collection_status = 6 and t.status_id = 1 and a.payment_mode_id = t.instrument_id and a.product_id = t.product_id and t.receipt_date between to_date('" + collectionUpdationRequest.from_date + "','dd-mm-yyyy') and to_date('" + collectionUpdationRequest.to_date + "','dd-mm-yyyy') order by payment_mode";
                    List<CollectionUpdationProperties> collectionUpdationList = objDbConnectionHandler.GetRecords<CollectionUpdationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    collectionUpdationResponse.status.message = "Success";
                    collectionUpdationResponse.status.code = APIStatus.success;
                    collectionUpdationResponse.status.flag = ProcessStatus.success;
                }
            }

            catch (Exception ex)
            {
                collectionUpdationResponse.status.message = ex.Message;
                collectionUpdationResponse.status.code = APIStatus.failed;
                collectionUpdationResponse.status.flag = ProcessStatus.failed;
            }

            return collectionUpdationResponse;
        }


        public CollectionStatusResponse CollectionStatus(CollectionStatusRequest Request)
        {
            CollectionStatusResponse collectionStatusResponse = new CollectionStatusResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                string query = "select count(*) from loan_collection_master t where t.Collection_status = 6 and t.loan_id ='" + Request.loan_id + "'";
                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    collectionStatusResponse.status.message = "Unrealized Receipt";
                    collectionStatusResponse.status.code = APIStatus.success;
                    collectionStatusResponse.status.flag = ProcessStatus.success;
                }
            }

            catch (Exception ex)
            {
                collectionStatusResponse.status.message = ex.Message;
                collectionStatusResponse.status.code = APIStatus.failed;
                collectionStatusResponse.status.flag = ProcessStatus.failed;
            }

            return collectionStatusResponse;
        }
    }
}
