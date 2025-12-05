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
    public class ViabilityChkManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       
      
        public ViabilityChkResponse GetViabilityChkDetailsData(GeneralRequest generalRequest,int applicationID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ViabilityChkResponse viabilityChkResponse = new ViabilityChkResponse();
      
            try
            {

                string query = "select ROUTE_NAME,FREIGHT_PRE_VALANT,DISTANCE,NO_OF_TRIPS,AVG_LOAD_PER_TRIP,RATE,FUEL_AVERAGE,COST_PER_LITER," +
                    "NO_OF_TYRES,COST_PER_TYRE,LIFE_OF_NEW_TYRE,FUEL_COST,TYRE_COST,DRIVER_SALARY,CLEANER_SALARY,PERMIT_COST,TAXES,MAINTENANCE_CHG,MISCELLENIOUS_CHG from VIABILITY_CHECK where application_id = " + applicationID + " and firm_id = " + generalRequest.FIRM_ID + " and product_id = " + generalRequest.PRODUCT_ID + "";

                List<ViabilityChkProperties> viabilityList = objDbConnectionHandler.GetRecords<ViabilityChkProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (viabilityList.Count() > 0)
                {
                    viabilityChkResponse.viabilityChkList = viabilityList;
                    viabilityChkResponse.status.code = APIStatus.success;
                    viabilityChkResponse.status.message = "Success";
                    viabilityChkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    viabilityChkResponse.status.code = APIStatus.no_Data_Found;
                    viabilityChkResponse.status.message = "No Data Found";
                    viabilityChkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                viabilityChkResponse.status.flag = ProcessStatus.failed;
                viabilityChkResponse.status.code = APIStatus.exception;
                viabilityChkResponse.status.message = "Internal Server Error";
            }
            return viabilityChkResponse;
        }
       
        public ViabilityChkResponse InserViabilityChkDetailsData(ViabilityChkRequest _viabilityChkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ViabilityChkResponse viabilityChkResponse = new ViabilityChkResponse();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from VIABILITY_CHECK where APPLICATION_ID=" + _viabilityChkRequest.APPLICATION_ID + " and firm_id = " + _viabilityChkRequest.FIRM_ID + " and product_id = " + _viabilityChkRequest.Product_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {

                    int VIABILITY_CHECK_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 20 and firm_id = 0 and branch_id = 0 and module_id = 2 and product_id = " + _viabilityChkRequest.Product_ID + "", DbConnectionHandler.SQLMode.Query, null);

                   

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=2 and key_id= 20 and product_id = " + _viabilityChkRequest.Product_ID + "");
                    _CMD.Add("insert into VIABILITY_CHECK(FIRM_ID,PRODUCT_ID,VIABILITY_CHECK_ID,APPLICATION_ID,ROUTE_NAME,FREIGHT_PRE_VALANT,DISTANCE,NO_OF_TRIPS,AVG_LOAD_PER_TRIP,RATE,FUEL_AVERAGE," +
                        "COST_PER_LITER,NO_OF_TYRES,COST_PER_TYRE,LIFE_OF_NEW_TYRE,FUEL_COST,TYRE_COST,DRIVER_SALARY,CLEANER_SALARY,PERMIT_COST,TAXES,MAINTENANCE_CHG,MISCELLENIOUS_CHG,ENTERED_BY,ENTERED_DATE)values(" + _viabilityChkRequest.FIRM_ID + "," + _viabilityChkRequest.Product_ID + "," +
                        "" + VIABILITY_CHECK_ID + "," + _viabilityChkRequest.APPLICATION_ID + ",'" + _viabilityChkRequest.ROUTE_NAME + "','" + _viabilityChkRequest.FREIGHT_PRE_VALANT + "'," + _viabilityChkRequest.DISTANCE + "," + _viabilityChkRequest.NO_OF_TRIPS + "," +
                        "" + _viabilityChkRequest.AVG_LOAD_PER_TRIP + "," + _viabilityChkRequest.RATE + "," + _viabilityChkRequest.FUEL_AVERAGE + "," + _viabilityChkRequest.COST_PER_LITER + "," +
                        "" + _viabilityChkRequest.NO_OF_TYRES + "," + _viabilityChkRequest.COST_PER_TYRE + "," + _viabilityChkRequest.LIFE_OF_NEW_TYRE + "," +
                        "" + _viabilityChkRequest.FUEL_COST + "," + _viabilityChkRequest.TYRE_COST + "," + _viabilityChkRequest.DRIVER_SALARY + "," + _viabilityChkRequest.CLEANER_SALARY + "," + _viabilityChkRequest.PERMIT_COST + "," + _viabilityChkRequest.TAXES + "," +
                        "" + _viabilityChkRequest.MAINTENANCE_CHG + "," + _viabilityChkRequest.MISCELLENIOUS_CHG + ",'" + _viabilityChkRequest.ENTERED_BY + "',sysdate)");
                }
                else
                {
                    _CMD.Add("update VIABILITY_CHECK set ROUTE_NAME = '" + _viabilityChkRequest.ROUTE_NAME + "',FREIGHT_PRE_VALANT = '" + _viabilityChkRequest.FREIGHT_PRE_VALANT + "',DISTANCE = " + _viabilityChkRequest.DISTANCE + ",NO_OF_TRIPS= " + _viabilityChkRequest.NO_OF_TRIPS + "," +
                        "AVG_LOAD_PER_TRIP = " + _viabilityChkRequest.AVG_LOAD_PER_TRIP + ",RATE = " + _viabilityChkRequest.RATE + ",FUEL_AVERAGE = " + _viabilityChkRequest.FUEL_AVERAGE + "," +
                        "COST_PER_LITER = " + _viabilityChkRequest.COST_PER_LITER + ",NO_OF_TYRES = " + _viabilityChkRequest.NO_OF_TYRES + ",COST_PER_TYRE =  " + _viabilityChkRequest.COST_PER_TYRE + ",LIFE_OF_NEW_TYRE = " + _viabilityChkRequest.LIFE_OF_NEW_TYRE + "," +
                        "FUEL_COST = " + _viabilityChkRequest.FUEL_COST  + ",TYRE_COST= " + _viabilityChkRequest.TYRE_COST + ",DRIVER_SALARY = " + _viabilityChkRequest.DRIVER_SALARY + ",CLEANER_SALARY = " + _viabilityChkRequest.CLEANER_SALARY + ",PERMIT_COST = " + _viabilityChkRequest.PERMIT_COST + ",TAXES = " + _viabilityChkRequest.TAXES + "," +
                        "MAINTENANCE_CHG= " + _viabilityChkRequest.MAINTENANCE_CHG + ",MISCELLENIOUS_CHG = " + _viabilityChkRequest.MISCELLENIOUS_CHG + ",MODIFIED_BY =  '" + _viabilityChkRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where APPLICATION_ID=" + _viabilityChkRequest.APPLICATION_ID + "");
                 }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    viabilityChkResponse.status.code = APIStatus.success;
                    viabilityChkResponse.status.message = "Success";
                    viabilityChkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    viabilityChkResponse.status.code = APIStatus.failed;
                    viabilityChkResponse.status.message = "Insertion Failed";
                    viabilityChkResponse.status.flag = ProcessStatus.failed;
                }                            
            }
            catch (Exception ex)
            {
                viabilityChkResponse.status.flag = ProcessStatus.failed;
                viabilityChkResponse.status.code = APIStatus.exception;
                viabilityChkResponse.status.message = "Internal Server Error";
            }
            return viabilityChkResponse;
        }       
    }
}
