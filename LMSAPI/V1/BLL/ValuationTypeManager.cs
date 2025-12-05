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
    public class ValuationTypeManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ValuationTypeResponse GetValuationTypeDetails(int flag,GeneralRequest _generalRequest)
        {
            ValuationTypeResponse valuationTypeResponse = new ValuationTypeResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                    query = "select VALUATION_TYPE_ID,VALUATION_TYPE from VALUATION_TYPE where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by VALUATION_TYPE";
                else
                {
                    query = "select t1.VALUATION_TYPE_ID,t1.VALUATION_TYPE,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from VALUATION_TYPE_MASTER t1  where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.VALUATION_TYPE";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<ValuationTypeProperties> valuationTypeList = objDbConnectionHandler.GetRecords<ValuationTypeProperties>(query, DbConnectionHandler.SQLMode.Query,null);
                if (valuationTypeList.Count() > 0 || statusList.Count() > 0)
                {
                    valuationTypeResponse.ValuationTypeList = valuationTypeList;
                    valuationTypeResponse.statusList = statusList;
                    valuationTypeResponse.status.code = APIStatus.success;
                    valuationTypeResponse.status.message = "Success";
                    valuationTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    valuationTypeResponse.status.code = APIStatus.no_Data_Found;
                    valuationTypeResponse.status.message = "No Data Found";
                    valuationTypeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.exception;
                valuationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ValuationType", _generalRequest.ToString(), ex.Message, null);

            }
            return valuationTypeResponse;
        }
        public ValuationTypeResponse AddValuationType(ValuationTypeRequest _valuationTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ValuationTypeResponse valuationTypeResponse = new ValuationTypeResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from VALUATION_TYPE_MASTER where firm_id = " + _valuationTypeRequest.FIRM_ID + " and product_id = " + _valuationTypeRequest.PRODUCT_ID + " and upper(VALUATION_TYPE)=upper('" + _valuationTypeRequest.VALUATION_TYPE + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int valuation_Type_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 20 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 20 ");
                    _CMD.Add("insert into VALUATION_TYPE_MASTER(FIRM_ID,PRODUCT_ID,VALUATION_TYPE_ID,VALUATION_TYPE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _valuationTypeRequest.FIRM_ID + "," + _valuationTypeRequest.PRODUCT_ID + "," + valuation_Type_ID + ",upper('" + _valuationTypeRequest.VALUATION_TYPE + "')," + _valuationTypeRequest.STATUS_ID + ",'" + _valuationTypeRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        valuationTypeResponse.status.code = APIStatus.success;
                        valuationTypeResponse.status.message = "Success";
                        valuationTypeResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        valuationTypeResponse.status.code = APIStatus.failed;
                        valuationTypeResponse.status.message = "Insertion Failed";
                        valuationTypeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    valuationTypeResponse.status.code = APIStatus.alreadyExist;
                    valuationTypeResponse.status.message = "Valuation type already exists";
                    valuationTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.exception;
                valuationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ValuationType", _valuationTypeRequest.ToString(), ex.Message, null);
            }
            return valuationTypeResponse;
        }
        public ValuationTypeResponse UpdateValuationType(ValuationTypeRequest _valuationTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ValuationTypeResponse valuationTypeResponse = new ValuationTypeResponse();
            if (_valuationTypeRequest.VALUATION_TYPE_ID == 0)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.invalidParameterValue;
                valuationTypeResponse.status.message = "invalid valuation id";
                return valuationTypeResponse;
            }
            if (_valuationTypeRequest.MODIFIED_BY == string.Empty)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.invalidParameterValue;
                valuationTypeResponse.status.message = "Please enter Modified By";
                return valuationTypeResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from VALUATION_TYPE_MASTER where firm_id = " + _valuationTypeRequest.FIRM_ID + " and product_id = " + _valuationTypeRequest.PRODUCT_ID + " and upper(VALUATION_TYPE)=upper('" + _valuationTypeRequest.VALUATION_TYPE + "') and VALUATION_TYPE_ID != " + _valuationTypeRequest.VALUATION_TYPE_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO VALUATION_TYPE_MASTER_his select * from VALUATION_TYPE_MASTER where VALUATION_TYPE_ID = " + _valuationTypeRequest.VALUATION_TYPE_ID + " and firm_id = " + _valuationTypeRequest.FIRM_ID + "");
                    _CMD.Add("update VALUATION_TYPE_MASTER set PRODUCT_ID = " + _valuationTypeRequest.PRODUCT_ID + ",VALUATION_TYPE=upper('" + _valuationTypeRequest.VALUATION_TYPE + "'),STATUS_ID = " + _valuationTypeRequest.STATUS_ID + ",MODIFIED_BY = '" + _valuationTypeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where VALUATION_TYPE_ID = " + _valuationTypeRequest.VALUATION_TYPE_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        valuationTypeResponse.status.code = APIStatus.success;
                        valuationTypeResponse.status.message = "Success";
                        valuationTypeResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        valuationTypeResponse.status.code = APIStatus.failed;
                        valuationTypeResponse.status.message = "Updation Failed";
                        valuationTypeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    valuationTypeResponse.status.code = APIStatus.alreadyExist;
                    valuationTypeResponse.status.message = "Valuation type already exists";
                    valuationTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.exception;
                valuationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ValuationType/UpdateValuationType", _valuationTypeRequest.ToString(), ex.Message, null);
            }
            return valuationTypeResponse;
        }

        public ValuationTypeResponse DeleteValuationType(ValuationTypeRequest _valuationTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ValuationTypeResponse valuationTypeResponse = new ValuationTypeResponse();
            if (_valuationTypeRequest.VALUATION_TYPE_ID == 0)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.invalidParameterValue;
                valuationTypeResponse.status.message = "invalid Valuation Type id";
                return valuationTypeResponse;
            }
            if (_valuationTypeRequest.MODIFIED_BY == string.Empty)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.invalidParameterValue;
                valuationTypeResponse.status.message = "Please enter Modified By";
                return valuationTypeResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO VALUATION_TYPE_MASTER_his select * from VALUATION_TYPE_MASTER where VALUATION_TYPE_ID = " + _valuationTypeRequest.VALUATION_TYPE_ID + " and firm_id = " + _valuationTypeRequest.FIRM_ID + "");
                _CMD.Add("update VALUATION_TYPE_MASTER set STATUS_ID = " + _valuationTypeRequest.STATUS_ID + ",MODIFIED_BY = '" + _valuationTypeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where VALUATION_TYPE_ID = " + _valuationTypeRequest.VALUATION_TYPE_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    valuationTypeResponse.status.code = APIStatus.success;
                    valuationTypeResponse.status.message = "Success";
                    valuationTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    valuationTypeResponse.status.code = APIStatus.failed;
                    valuationTypeResponse.status.message = "Deletion Failed";
                    valuationTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                valuationTypeResponse.status.flag = ProcessStatus.failed;
                valuationTypeResponse.status.code = APIStatus.exception;
                valuationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ValuationType/DeleteValuationType", _valuationTypeRequest.ToString(), ex.Message, null);
            }
            return valuationTypeResponse;
        }
    }
}
