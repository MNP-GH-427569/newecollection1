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
using System.Globalization;

namespace LMSAPI.V1.BLL
{
    public class DealerGetManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DealerGetResponse GetData(DealerGetRequest request)
        {
            DealerGetResponse response = new DealerGetResponse();
            string query = string.Empty;
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                if(request.flag==0)
                {
                    query = "select t.FIRM_ID, t.DEALER_ID, t.DEALER_NAME, t.DEALER_TYPE, t.State_id from dealer_master t where t.state_id=" + request.State_id + "";
                }
                else if(request.flag==1)
                {
                    query= "select t.FIRM_ID, t.DEALER_ID, t.DEALER_NAME, t.DEALER_TYPE, t.State_id, a.branch_id from dealer_master t, dealer_branch_details a where t.DEALER_ID=a.DEALER_ID and a.branch_id=" + request.Branch_id+"";
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Provide a valid flag";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                List<DealerGetProperties> dealerProperties = objDbConnectionHandler.GetRecords<DealerGetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dealerProperties != null)
                {
                    response.dealerProperties = dealerProperties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DealerGet", request.ToString(), ex.Message.ToString(), null);
                return response;
            }
        }
    }
}
