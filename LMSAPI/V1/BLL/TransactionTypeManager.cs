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
    public class TransactionTypeManager 
    {              
        public TransactionTypeResponse GetTransactionType(GeneralRequest _generalRequest)
        {
            TransactionTypeResponse transactionTypeResponse = new TransactionTypeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {                
                string query = "select TRANSACTION_TYPE_ID,TRANSACTION_TYPE from transaction_type_master where (status_id = 1 or status_id = 3) and product_id = " + _generalRequest.PRODUCT_ID + " and firm_id = " + _generalRequest.FIRM_ID + " order by TRANSACTION_TYPE";
                List<TransactionTypeProperties> transList = objDbConnectionHandler.GetRecords<TransactionTypeProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (transList.Count() > 0)
                {
                    transactionTypeResponse.transTypeList = transList;
                    transactionTypeResponse.status.code = APIStatus.success;
                    transactionTypeResponse.status.message = "Success";
                    transactionTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    transactionTypeResponse.status.code = APIStatus.no_Data_Found;
                    transactionTypeResponse.status.message = "No Data Found";
                    transactionTypeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                transactionTypeResponse.status.flag = ProcessStatus.failed;
                transactionTypeResponse.status.code = APIStatus.exception;
                transactionTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("TransactionType/", _generalRequest.ToString(), ex.Message, null);

            }
            return transactionTypeResponse;
        }
       
    }
}
