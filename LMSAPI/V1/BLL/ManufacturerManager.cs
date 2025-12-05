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
    public class ManufacturerManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ManufacturerResponse GetManufacturerData(int flag,GeneralRequest _generalRequest)
        {
            ManufacturerResponse manufacturerResponse = new ManufacturerResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
          
            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select MANUFACTURER_ID,MANUFACTURER_NAME from manufacturer_master where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " AND product_id = " + _generalRequest.PRODUCT_ID + " order by MANUFACTURER_NAME";
                else
                {
                    query = "select t1.MANUFACTURER_ID,t1.MANUFACTURER_CODE,t1.MANUFACTURER_NAME,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from manufacturer_master t1  where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.MANUFACTURER_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<ManufacturerProperties> manufacturerList = objDbConnectionHandler.GetRecords<ManufacturerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (manufacturerList.Count() > 0 || statusList.Count() > 0)
                {
                    manufacturerResponse.manufacturerList = manufacturerList;
                    manufacturerResponse.statusList = statusList;
                    manufacturerResponse.status.code = APIStatus.success;
                    manufacturerResponse.status.message = "Success";
                    manufacturerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    manufacturerResponse.status.code = APIStatus.no_Data_Found;
                    manufacturerResponse.status.message = "No Data Found";
                    manufacturerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.exception;
                manufacturerResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Manufacturers/getManufacturers", _generalRequest.ToString(), ex.Message, null);

            }
            return manufacturerResponse;
        }
        public ManufacturerResponse GetMFDataByAssetCate(int flag, GeneralRequest _generalRequest, int assetCategoryId)
        {
            ManufacturerResponse manufacturerResponse = new ManufacturerResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();

            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select t.MANUFACTURER_ID,t.MANUFACTURER_NAME from manufacturer_master t, asset_category a where (t.status_id = 1 or t.status_id = 3) and t.firm_id = " + _generalRequest.FIRM_ID + " AND t.product_id = " + _generalRequest.PRODUCT_ID + " and a.manufacturer_id=t.manufacturer_id  and a.asset_category_id=" + assetCategoryId + " order by MANUFACTURER_NAME";
                else
                {
                    query = "select t1.MANUFACTURER_ID,t1.MANUFACTURER_CODE,t1.MANUFACTURER_NAME,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from manufacturer_master t1 , asset_category a where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " and  a.manufacturer_id=t1.manufacturer_id  and a.asset_category_id=" + assetCategoryId + "  order by t1.MANUFACTURER_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<ManufacturerProperties> manufacturerList = objDbConnectionHandler.GetRecords<ManufacturerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (manufacturerList.Count() > 0 || statusList.Count() > 0)
                {
                    manufacturerResponse.manufacturerList = manufacturerList;
                    manufacturerResponse.statusList = statusList;
                    manufacturerResponse.status.code = APIStatus.success;
                    manufacturerResponse.status.message = "Success";
                    manufacturerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    manufacturerResponse.status.code = APIStatus.no_Data_Found;
                    manufacturerResponse.status.message = "No Data Found";
                    manufacturerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.exception;
                manufacturerResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Manufacturers/getManufacturersByAssetCat", _generalRequest.ToString(), ex.Message, null);

            }
            return manufacturerResponse;
        }

        public ManufacturerResponse AddManufacturers(ManufacturerRequest _manufacturerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ManufacturerResponse manufacturerResponse = new ManufacturerResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from manufacturer_master where firm_id = " + _manufacturerRequest.FIRM_ID + " and product_id = " + _manufacturerRequest.PRODUCT_ID + " and upper(MANUFACTURER_NAME)=upper('" + _manufacturerRequest.MANUFACTURER_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int manufacturer_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 23 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 23 ");
                    _CMD.Add("insert into manufacturer_master(MANUFACTURER_ID,MANUFACTURER_CODE,MANUFACTURER_NAME,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE,firm_id)values(" + manufacturer_id + ",upper('" + _manufacturerRequest.MANUFACTURER_CODE + "'),upper('" + _manufacturerRequest.MANUFACTURER_NAME + "')," + _manufacturerRequest.STATUS_ID + "," + _manufacturerRequest.PRODUCT_ID + ",'" + _manufacturerRequest.ENTERED_BY + "',sysdate," + _manufacturerRequest.FIRM_ID + ")");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        manufacturerResponse.status.code = APIStatus.success;
                        manufacturerResponse.status.message = "Success";
                        manufacturerResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        manufacturerResponse.status.code = APIStatus.failed;
                        manufacturerResponse.status.message = "Insertion Failed";
                        manufacturerResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    manufacturerResponse.status.code = APIStatus.alreadyExist;
                    manufacturerResponse.status.message = "Manufacturer already exists";
                    manufacturerResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.exception;
                manufacturerResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Manufacturers", _manufacturerRequest.ToString(), ex.Message, null);

            }
            return manufacturerResponse;
        }
        public ManufacturerResponse UpdateManufacturers(ManufacturerRequest _manufacturerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ManufacturerResponse manufacturerResponse = new ManufacturerResponse();
            if (_manufacturerRequest.MANUFACTURER_ID == 0)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.invalidParameterValue;
                manufacturerResponse.status.message = "invalid manufacturer id";
                return manufacturerResponse;
            }
            if (_manufacturerRequest.MODIFIED_BY == string.Empty)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.invalidParameterValue;
                manufacturerResponse.status.message = "Please enter Modified By";
                return manufacturerResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from manufacturer_master where firm_id = " + _manufacturerRequest.FIRM_ID + " and product_id = " + _manufacturerRequest.PRODUCT_ID + " and upper(MANUFACTURER_NAME)=upper('" + _manufacturerRequest.MANUFACTURER_NAME + "') and manufacturer_id != " + _manufacturerRequest.MANUFACTURER_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO manufacturer_master_his select * from manufacturer_master where manufacturer_id = " + _manufacturerRequest.MANUFACTURER_ID + " and firm_id = " + _manufacturerRequest.FIRM_ID + "");
                    _CMD.Add("update manufacturer_master set MANUFACTURER_NAME=upper('" + _manufacturerRequest.MANUFACTURER_NAME + "'),MANUFACTURER_CODE = upper('" + _manufacturerRequest.MANUFACTURER_CODE + "'),STATUS_ID = " + _manufacturerRequest.STATUS_ID + ",MODIFIED_BY = '" + _manufacturerRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where manufacturer_id = " + _manufacturerRequest.MANUFACTURER_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        manufacturerResponse.status.code = APIStatus.success;
                        manufacturerResponse.status.message = "Success";
                        manufacturerResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        manufacturerResponse.status.code = APIStatus.failed;
                        manufacturerResponse.status.message = "Updation Failed";
                        manufacturerResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    manufacturerResponse.status.code = APIStatus.alreadyExist;
                    manufacturerResponse.status.message = "Manufacturer already exists";
                    manufacturerResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.exception;
                manufacturerResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Manufacturers/UpdateManufacturers", _manufacturerRequest.ToString(), ex.Message, null);

            }
            return manufacturerResponse;
        }

        public ManufacturerResponse DeleteManufacturers(ManufacturerRequest _manufacturerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ManufacturerResponse manufacturerResponse = new ManufacturerResponse();
            if (_manufacturerRequest.MANUFACTURER_ID == 0)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.invalidParameterValue;
                manufacturerResponse.status.message = "invalid manufacturer id";
                return manufacturerResponse;
            }
            if (_manufacturerRequest.MODIFIED_BY == string.Empty)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.invalidParameterValue;
                manufacturerResponse.status.message = "Please enter Modified By";
                return manufacturerResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO manufacturer_master_his select * from manufacturer_master where manufacturer_id = " + _manufacturerRequest.MANUFACTURER_ID + " and firm_id = " + _manufacturerRequest.FIRM_ID + "");
                _CMD.Add("update manufacturer_master set STATUS_ID = " + _manufacturerRequest.STATUS_ID + ",MODIFIED_BY = '" + _manufacturerRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where manufacturer_id = " + _manufacturerRequest.MANUFACTURER_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    manufacturerResponse.status.code = APIStatus.success;
                    manufacturerResponse.status.message = "Success";
                    manufacturerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    manufacturerResponse.status.code = APIStatus.failed;
                    manufacturerResponse.status.message = "Deletion Failed";
                    manufacturerResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                manufacturerResponse.status.flag = ProcessStatus.failed;
                manufacturerResponse.status.code = APIStatus.exception;
                manufacturerResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Manufacturers/DeleteManufacturers", _manufacturerRequest.ToString(), ex.Message, null);

            }
            return manufacturerResponse;
        }

    }
}
