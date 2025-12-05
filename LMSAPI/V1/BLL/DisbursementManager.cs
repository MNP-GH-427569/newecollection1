using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;
using static LMSAPI.V1.Models.Response.DisbursementResponse;

namespace LMSAPI.V1.BLL
{
    public class DisbursementManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
       // CustomerManager objcustmgr = new CustomerManager();
        OracleDocManger docManger = new OracleDocManger();
        public DisbursementPDDResponse GetDisbursementPDDFlag(int functionID, int firmId, int productID)
        {
            DisbursementPDDResponse disbursementPDDResponse = new DisbursementPDDResponse();
            try
            {
                int flag = dbConnectionHandler.GetRecord<int>("select IS_PDD_DISBURSEMENT from function_master where  function_id=" + functionID + " and firm_id = " + firmId + "  and product_id = " + productID + "", DbConnectionHandler.SQLMode.Query, null);

                disbursementPDDResponse.flag = flag;
                disbursementPDDResponse.status.code = APIStatus.success;
                disbursementPDDResponse.status.message = "Success";
                disbursementPDDResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                disbursementPDDResponse.status.code = APIStatus.failed;
                disbursementPDDResponse.status.message = "Internal Server Error";
                disbursementPDDResponse.status.flag = ProcessStatus.failed;
            }
            return disbursementPDDResponse;
        }
        public GetDivisionResponse GetDivision(int moduleid)
        {
            GetDivisionResponse divResponse = new GetDivisionResponse();
            try
            {
                // divResponse.DivisionList = dbConnectionHandler.GetRecords<DivisionList>("select division_id,division_name from mortgage_division_mst m where m.status=1 and module_id=" + moduleid + "", DbConnectionHandler.SQLMode.Query, null);
                divResponse.DivisionList = dbConnectionHandler.GetRecords<DivisionList>("select -1 DIVISION_ID, '---- Select Division ----------' DIVISION_NAME  from dual Union all select 0 DIVISION_ID, '-Not Applicable' DIVISION_NAME  from dual Union all select DIVISION_ID, DIVISION_NAME from mortgage_division_mst where STATUS = 1 and module_id = " + moduleid + " order by DIVISION_NAME", DbConnectionHandler.SQLMode.Query, null);
                divResponse.status.code = divResponse.DivisionList != null ? APIStatus.success : APIStatus.no_Data_Found;
                divResponse.status.message = divResponse.DivisionList != null ? "Success" : "No data found";
                divResponse.status.flag = ProcessStatus.success;
                return divResponse;
            }
            catch (Exception ex)
            {
                divResponse.status.code = APIStatus.exception;
                divResponse.status.message = "Internal Server Error";
                divResponse.status.flag = ProcessStatus.failed;
                return divResponse;
            }
        }
    }
}
