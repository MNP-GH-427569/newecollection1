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
    public class FleetDetailsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       
      
        public FleetDetailsResponse GetFleetDetailsData(GeneralRequest generalRequest,int applicationID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            FleetDetailsResponse fleetDetailsResponse = new FleetDetailsResponse();
      
            try
            {

                string query = "select ASSET_MODAL,REGISTRATION_NO,MONTH_OF_MANUFACTURING,YEAR_OF_MANUFACTURING,BODY_TYPE,FINANCE_MODE,OWNER_NAME,RELATIONSHIP_BORROWER,TRACK_VALIDATION_METHOD,SOA_COLLECTED,DATE_OF_OWNERSHIP,FINANCIER_NAME,LOAN_AMOUNT,EMI_AMOUNT," +
                    "RTR_VALIDATION_DONE,EMI_START_DATE,EMI_END_DATE,TENURE,INST_PAID,AVERAGE_DELAY,PEAK_DELAY,CRV,ELIGIBLE_CRV,RTR,FFR from fleet_Details where application_id = " + applicationID + " and firm_id = " + generalRequest.FIRM_ID + " and product_id = " + generalRequest.PRODUCT_ID + "";

                List<FleetDetailsProperties> fleetDtlsList = objDbConnectionHandler.GetRecords<FleetDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (fleetDtlsList.Count() > 0)
                {
                    fleetDetailsResponse.fleetDtlsList = fleetDtlsList;
                    fleetDetailsResponse.status.code = APIStatus.success;
                    fleetDetailsResponse.status.message = "Success";
                    fleetDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    fleetDetailsResponse.status.code = APIStatus.no_Data_Found;
                    fleetDetailsResponse.status.message = "No Data Found";
                    fleetDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                fleetDetailsResponse.status.flag = ProcessStatus.failed;
                fleetDetailsResponse.status.code = APIStatus.exception;
                fleetDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("FleetDetails/getFleetDetails", generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return fleetDetailsResponse;
        }
       
        public FleetDetailsResponse InserFleetDetailsData(FleetDetailsRequest _fleetDetailsRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            FleetDetailsResponse fleetDetailsResponse = new FleetDetailsResponse();
            try
            {
                string startdate = _fleetDetailsRequest.EMI_START_DATE.HasValue ? _fleetDetailsRequest.EMI_START_DATE.Value.ToString("dd/MM/yyyy") : "01/01/3000";
                string enddate = _fleetDetailsRequest.EMI_END_DATE.HasValue ? _fleetDetailsRequest.EMI_END_DATE.Value.ToString("dd/MM/yyyy") : "01/01/3000";
                string ownershipDate = _fleetDetailsRequest.DATE_OF_OWNERSHIP.HasValue ? _fleetDetailsRequest.DATE_OF_OWNERSHIP.Value.ToString("dd/MM/yyyy") : "01/01/3000";

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from FLEET_DETAILS where APPLICATION_ID=" + _fleetDetailsRequest.APPLICATION_ID + " and firm_id = " + _fleetDetailsRequest.FIRM_ID + " and product_id = " + _fleetDetailsRequest.Product_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {

                    int FLEET_DETAILS_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 19 and firm_id = 0 and branch_id = 0 and module_id = 2 ", DbConnectionHandler.SQLMode.Query, null);
                    
                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=2 and key_id= 19");
                    _CMD.Add("insert into FLEET_DETAILS(FIRM_ID,PRODUCT_ID,FLEET_DETAILS_ID,APPLICATION_ID,ASSET_MODAL,REGISTRATION_NO,MONTH_OF_MANUFACTURING,YEAR_OF_MANUFACTURING,BODY_TYPE,FINANCE_MODE,OWNER_NAME,RELATIONSHIP_BORROWER,TRACK_VALIDATION_METHOD,SOA_COLLECTED,DATE_OF_OWNERSHIP,FINANCIER_NAME,LOAN_AMOUNT," +
                        "EMI_AMOUNT,RTR_VALIDATION_DONE,EMI_START_DATE,EMI_END_DATE,TENURE,INST_PAID,AVERAGE_DELAY,PEAK_DELAY,CRV,ELIGIBLE_CRV,RTR,FFR,ENTERED_BY,ENTERED_DATE)values(" + _fleetDetailsRequest.FIRM_ID + "," + _fleetDetailsRequest.Product_ID + "," +
                        "" + FLEET_DETAILS_ID + "," + _fleetDetailsRequest.APPLICATION_ID + ",'" + _fleetDetailsRequest.ASSET_MODAL + "','" + _fleetDetailsRequest.REGISTRATION_NO + "'," + _fleetDetailsRequest.MONTH_OF_MANUFACTURING + "," + _fleetDetailsRequest.YEAR_OF_MANUFACTURING + ",'" + _fleetDetailsRequest.BODY_TYPE + "'," + _fleetDetailsRequest.FINANCE_MODE + "," +
                        "'" + _fleetDetailsRequest.OWNER_NAME + "'," + _fleetDetailsRequest.RELATIONSHIP_BORROWER + "," + _fleetDetailsRequest.TRACK_VALIDATION_METHOD + "," + _fleetDetailsRequest.SOA_COLLECTED + "," +
                        "to_date('" + ownershipDate + "','dd/MM/yyyy'),'" + _fleetDetailsRequest.FINANCIER_NAME + "'," + _fleetDetailsRequest.LOAN_AMOUNT + "," + _fleetDetailsRequest.EMI_AMOUNT + "," + _fleetDetailsRequest.RTR_VALIDATION_DONE + "," +
                        "to_date('" + startdate + "','dd/MM/yyyy'),to_date('" + enddate + "','dd/MM/yyyy')," + _fleetDetailsRequest.TENURE + "," + _fleetDetailsRequest.INST_PAID + ",'" + _fleetDetailsRequest.AVERAGE_DELAY + "'," +
                        "'" + _fleetDetailsRequest.PEAK_DELAY + "'," + _fleetDetailsRequest.CRV + "," + _fleetDetailsRequest.ELIGIBLE_CRV + "," + _fleetDetailsRequest.RTR + ",'" + _fleetDetailsRequest.FFR + "','" + _fleetDetailsRequest.ENTERED_BY + "',sysdate)");
                }
                else
                {
                    _CMD.Add("update FLEET_DETAILS set ASSET_MODAL='" +  _fleetDetailsRequest.ASSET_MODAL + "',REGISTRATION_NO = '" + _fleetDetailsRequest.REGISTRATION_NO + "',MONTH_OF_MANUFACTURING=" + _fleetDetailsRequest.MONTH_OF_MANUFACTURING + ",YEAR_OF_MANUFACTURING=" + _fleetDetailsRequest.YEAR_OF_MANUFACTURING + "," +
                        "BODY_TYPE='" + _fleetDetailsRequest.BODY_TYPE + "',FINANCE_MODE=" + _fleetDetailsRequest.FINANCE_MODE + ",OWNER_NAME = '" + _fleetDetailsRequest.OWNER_NAME + "',RELATIONSHIP_BORROWER=" + _fleetDetailsRequest.RELATIONSHIP_BORROWER + ",TRACK_VALIDATION_METHOD = " + _fleetDetailsRequest.TRACK_VALIDATION_METHOD + ",SOA_COLLECTED= " + _fleetDetailsRequest.SOA_COLLECTED + "," +
                        "DATE_OF_OWNERSHIP = to_date('" + ownershipDate + "','dd/MM/yyyy'),FINANCIER_NAME = '" + _fleetDetailsRequest.FINANCIER_NAME + "',LOAN_AMOUNT = " + _fleetDetailsRequest.LOAN_AMOUNT + "," +
                        "EMI_AMOUNT = " + _fleetDetailsRequest.EMI_AMOUNT + ",RTR_VALIDATION_DONE = " + _fleetDetailsRequest.RTR_VALIDATION_DONE + ",EMI_START_DATE =  to_date('" + startdate + "','dd/MM/yyyy'),EMI_END_DATE = to_date('" + enddate + "','dd/MM/yyyy')," +
                        "TENURE = " + _fleetDetailsRequest.TENURE + ",INST_PAID= " + _fleetDetailsRequest.INST_PAID + ",AVERAGE_DELAY = '" + _fleetDetailsRequest.AVERAGE_DELAY + "',PEAK_DELAY = '" + _fleetDetailsRequest.PEAK_DELAY + "',CRV = " + _fleetDetailsRequest.CRV + ",ELIGIBLE_CRV = " + _fleetDetailsRequest.ELIGIBLE_CRV + "," +
                        "RTR=" + _fleetDetailsRequest.RTR + ",FFR='" + _fleetDetailsRequest.FFR + "',MODIFIED_BY =  '" + _fleetDetailsRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where APPLICATION_ID=" + _fleetDetailsRequest.APPLICATION_ID + "");
                 }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    fleetDetailsResponse.status.code = APIStatus.success;
                    fleetDetailsResponse.status.message = "Success";
                    fleetDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    fleetDetailsResponse.status.code = APIStatus.failed;
                    fleetDetailsResponse.status.message = "Insertion Failed";
                    fleetDetailsResponse.status.flag = ProcessStatus.failed;
                }                            
            }
            catch (Exception ex)
            {
                fleetDetailsResponse.status.flag = ProcessStatus.failed;
                fleetDetailsResponse.status.code = APIStatus.exception;
                fleetDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("FleetDetails", _fleetDetailsRequest.ToString(), ex.Message.ToString(), null);

            }
            return fleetDetailsResponse;
        }       
    }
}
