using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DataAccessLibrary.DBAccessDapperHelper;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class CollectionBLL
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CollectionResponse AddInstCollectionList(CollectionListRequest _collectionRequest)
        {
            DataAccessLibrary.AppConfiguration appconfig = new DataAccessLibrary.AppConfiguration();
            GeneralUtility generalUtility = new GeneralUtility();
            CollectionResponse response = new CollectionResponse();
            CollectionRequest request = new CollectionRequest();
            for (int i = 0; i <= _collectionRequest.CollectionRequest.Count() - 1; i++)
            {
                request = _collectionRequest.CollectionRequest[i];


                string baseurl = appconfig.collectionurl;

                string generalUrl = $"lms_api_public/api/v1/Collection1";
                string Url = baseurl + generalUrl;
                var collGetUrl = Url.ToString();
                response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionRequest>(request, collGetUrl);


            }
            return response;
        }
        public PaymentModeResponse GetPaymentModes()
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            DBAccessDapperHelper dBAccessDapperHelper = new DBAccessDapperHelper();
            try
            {
                string query = string.Empty;

                query = "select t.payment_mode_id,t.payment_mode,t.ledger_id from payment_mode t where (t.status_id=1 or t.status_id = 3) order by t.payment_mode";
                var paymentModeList = dBAccessDapperHelper.GetRecords<PaymentModeProperties>(query, SQLMode.Query, null);
                if (paymentModeList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = paymentModeList;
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("validateUser", "", ex.Message.ToString(), null);

            }
            return paymentModeResponse;
        }
    }
}
