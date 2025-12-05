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
                    string query = "select a.payment_mode, t.FIRM_ID, t.BRANCH_ID, t.LOAN_ID, t.RECEIPT_DATE, t.RECEIPT_NUMBER, t.COLLECTION_AMOUNT, t.INSTRUMENT_ID, t.COLLECTED_BY, t.COLLECTION_STATUS, t.TRANS_ID, t.TRANSACTION_TYPE, t.ENTERED_BY, t.ENTERED_ON, t.COLLECTION_ID, t.PRODUCT_ID, t.INSTRUMENT_REFERENCE_NO, t.INSTRUMENT_DATE, t.CUSTOMER_NAME from loan_collection_master t, payment_mode a where t.Collection_status = 6 and t.status_id = 1 and a.payment_mode_id = t.instrument_id and a.product_id = t.product_id and t.receipt_date between to_date('" + collectionUpdationRequest.from_date + "','dd-mm-yyyy') and to_date('" + collectionUpdationRequest.to_date + "','dd-mm-yyyy') and t.LOAN_ID ='" + collectionUpdationRequest.loan_id + "' order by payment_mode";
                    collectionUpdationResponse.collectionUpdationList = objDbConnectionHandler.GetRecords<CollectionUpdationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (collectionUpdationResponse.collectionUpdationList == null || collectionUpdationResponse.collectionUpdationList.Count == 0)
                    {
                        collectionUpdationResponse.status.flag = ProcessStatus.success;
                        collectionUpdationResponse.status.code = APIStatus.failed;
                        collectionUpdationResponse.status.message = "No Data Found";

                    }
                    else
                    {
                        collectionUpdationResponse.status.message = "Success";
                        collectionUpdationResponse.status.code = APIStatus.success;
                        collectionUpdationResponse.status.flag = ProcessStatus.success;
                    }
                }
                if (collectionUpdationRequest.flag == 2)
                {
                    string query = "select a.payment_mode, t.FIRM_ID, t.BRANCH_ID, t.LOAN_ID, t.RECEIPT_DATE, t.RECEIPT_NUMBER, t.COLLECTION_AMOUNT, t.INSTRUMENT_ID, t.COLLECTED_BY, t.COLLECTION_STATUS, t.TRANS_ID, t.TRANSACTION_TYPE, t.ENTERED_BY, t.ENTERED_ON, t.COLLECTION_ID, t.PRODUCT_ID, t.INSTRUMENT_REFERENCE_NO, t.INSTRUMENT_DATE, t.CUSTOMER_NAME from loan_collection_master t, payment_mode a where t.Collection_status = 6 and t.status_id = 1 and a.payment_mode_id = t.instrument_id and a.product_id = t.product_id and t.receipt_date between to_date('" + collectionUpdationRequest.from_date + "','dd-mm-yyyy') and to_date('" + collectionUpdationRequest.to_date + "','dd-mm-yyyy') order by payment_mode";
                    collectionUpdationResponse.collectionUpdationList = objDbConnectionHandler.GetRecords<CollectionUpdationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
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
                    collectionStatusResponse.status.message = "Unrealized Cash Collection is Pending";
                    collectionStatusResponse.status.code = APIStatus.failed;
                    collectionStatusResponse.status.flag = ProcessStatus.failed;
                }
                else
                {
                    collectionStatusResponse.status.message = "Success";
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

        public CollectionStatusUpdationResponse CollectionStatusUpdation(CollectionStatusUpdationRequest Request)
        {
            CollectionStatusUpdationResponse Response = new CollectionStatusUpdationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                foreach (var item in Request.collectionUpList)
                {
                    string query17 = "update loan_collection_master t set t.Collection_status = 1,t.app_status =1 where t.loan_id='" +item.loan_id+ "' and t.RECEIPT_NUMBER='"+item.RECEIPT_NUMBER+ "' and t.TRANS_ID ='"+item.TRANS_ID+"'";
                    int Status = objDbConnectionHandler.ExecuteNonQuery(query17, DbConnectionHandler.SQLMode.Query, null);
                }
                Response.status.message = "Success";
                Response.status.code = APIStatus.success;
                Response.status.flag = ProcessStatus.success;
            }



            catch (Exception ex)
            {
                Response.status.message = ex.Message;
                Response.status.code = APIStatus.failed;
                Response.status.flag = ProcessStatus.failed;
            }

            return Response;
        }


        public FCLResponse FCL(FCLRequest Request)
        {
            FCLResponse Response = new FCLResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                string Query = "select sum(t.collection_amount) collection_amount from loan_collection_master t where t.collection_status in ('2','6') and t.loan_id ='"+Request.loan_id+"'";
                Response.FCLList = objDbConnectionHandler.GetRecords<FCLProperties>(Query, DbConnectionHandler.SQLMode.Query, null);

                Response.status.message = "Success";
                Response.status.code = APIStatus.success;
                Response.status.flag = ProcessStatus.success;
            }



            catch (Exception ex)
            {
                Response.status.message = ex.Message;
                Response.status.code = APIStatus.failed;
                Response.status.flag = ProcessStatus.failed;
            }

            return Response;
        }
    }
}
