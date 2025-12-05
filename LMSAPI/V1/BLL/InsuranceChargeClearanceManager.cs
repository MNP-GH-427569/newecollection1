using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class InsuranceChargeClearanceManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public InsuranceChargeClearanceResponse GetData(InsuranceChargeClearanceRequest request)
        {
            string query = string.Empty;
            InsuranceChargeClearanceResponse response = new InsuranceChargeClearanceResponse();
            try
            {
                query = "select l.loan_id, l.customer_name, t.charge_id, t.net_amount, t.application_id  from loan_charge_dtl t, loan_master l, charge_master c where t.application_id = l.application_id and t.status_id = 1 and l.LOAN_STATUS = 1 and t.charge_id = 4 and c.charge_id=t.charge_id and l.LOAN_DATE < = to_date('"+ request.getDate+ "','MM/dd/yyyy')";
                List<InsuranceChargeClearanceProperties> properties = objDbConnectionHandler.GetRecords<InsuranceChargeClearanceProperties>(query,DbConnectionHandler.SQLMode.Query, null);
                if(properties.Count()>0)
                {
                    response.clearanceProperties = properties;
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
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InsuranceChargeClearance/GetData", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public InstrumentRealisationResponse AddChargeRealization(InstrumentRealisationRequest _instrumentRealisationRequest)
        {
            InstrumentRealisationResponse instrumentRealisationResponse = new InstrumentRealisationResponse();

            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _instrumentRealisationRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _instrumentRealisationRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _instrumentRealisationRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanDetails", _instrumentRealisationRequest.LOAN_DETAILS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", _instrumentRealisationRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_insurance_payment", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                instrumentRealisationResponse.outputMessage = strings;
                instrumentRealisationResponse.status.code = APIStatus.success;
                instrumentRealisationResponse.status.message = "Success";
                instrumentRealisationResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                instrumentRealisationResponse.status.flag = ProcessStatus.failed;
                instrumentRealisationResponse.status.code = APIStatus.exception;
                instrumentRealisationResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("InsuranceChargeClearance/Add", _instrumentRealisationRequest.ToString(), ex.Message.ToString(), null);

            }
            return instrumentRealisationResponse;
        }
    }
    
}
