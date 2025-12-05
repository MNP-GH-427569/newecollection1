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
    public class QueryExecuteManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public QueryExecuteResponse GetData(QueryExecuteRequest _queryExecuteRequest)
        {
            QueryExecuteResponse queryExecuteResponse = new QueryExecuteResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {               
                string query = _queryExecuteRequest.QUERY;
                List<QueryExecuteProperties> outputData = objDbConnectionHandler.GetRecords<QueryExecuteProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (outputData.Count() > 0)
                {
                    queryExecuteResponse.OutputData = outputData;
                    queryExecuteResponse.status.code = APIStatus.success;
                    queryExecuteResponse.status.message = "Success";
                    queryExecuteResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    queryExecuteResponse.status.code = APIStatus.no_Data_Found;
                    queryExecuteResponse.status.message = "No Data Found";
                    queryExecuteResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                queryExecuteResponse.status.flag = ProcessStatus.failed;
                queryExecuteResponse.status.code = APIStatus.exception;
                queryExecuteResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Queries/getQueryData", _queryExecuteRequest.ToString(), ex.Message, null);

            }
            return queryExecuteResponse;
        }
        public QueryExecuteResponse AddData(QueryExecuteRequest _queryExecuteRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            QueryExecuteResponse queryExecuteResponse = new QueryExecuteResponse();
            try
            {                
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add(_queryExecuteRequest.QUERY);

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    queryExecuteResponse.status.code = APIStatus.success;
                    queryExecuteResponse.status.message = "Success";
                    queryExecuteResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    queryExecuteResponse.status.code = APIStatus.failed;
                    queryExecuteResponse.status.message = "Insertion Failed";
                    queryExecuteResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                queryExecuteResponse.status.flag = ProcessStatus.failed;
                queryExecuteResponse.status.code = APIStatus.exception;
                queryExecuteResponse.status.message = "Internal Server Error";

                string error = objDbConnectionHandler.InsertErrorLog("Queries", _queryExecuteRequest.ToString(), ex.Message, null);

            }
            return queryExecuteResponse;
        }       
    }
}
    