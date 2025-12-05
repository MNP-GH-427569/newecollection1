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
    public class AssetCategoryManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AssetCategoryResponse GetAssetCategoryData(GeneralRequest _generalRequest,int flag)
        {
            AssetCategoryResponse assetCategoryResponse = new AssetCategoryResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> depreciationMthodList = new List<CommonMasterProperties>();
            List<ProductMasterProperties> productList = new List<ProductMasterProperties>();
            List<ManufacturerProperties> manufacturerList = new List<ManufacturerProperties>();
            try
            {             
                
                string query = string.Empty;   
                if (flag == 1)
                    query = "select t1.ASSET_CATEGORY_ID,t1.ASSET_CATEGORY_NAME from asset_Category t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.ASSET_CATEGORY_NAME";
                else
                    query = "select t1.ASSET_CATEGORY_ID,t1.ASSET_CATEGORY_NAME,t1.ASSET_CATEGORY_DESCRIPTION,t1.MANUFACTURER_ID,t1.PRODUCT_ID,t1.DEPRECIATION_METHOD,t2.product_name as product,t3.manufacturer_name as manufacturer,t4.common_Data_name as depreciationmethod,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE  from asset_Category t1,product_master t2,manufacturer_master t3,Common_Master t4 where t1.PRODUCT_ID = t2.product_id and t1.MANUFACTURER_ID = t3.MANUFACTURER_ID and t1.DEPRECIATION_METHOD = t4.common_data_id and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t2.product_name,t3.manufacturer_name,t1.ASSET_CATEGORY_NAME,t1.ASSET_CATEGORY_DESCRIPTION";

                ManufacturerManager manufacturerManager = new ManufacturerManager();
                manufacturerList = manufacturerManager.GetManufacturerData(1,_generalRequest).manufacturerList;
                ProductMasterManager productMasterManager = new ProductMasterManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                productList = productMasterManager.GetProducts(1, firmRequest).productList;
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 20;
                commonMasterRequest.FIRM_ID = firmRequest.FIRM_ID;
                depreciationMthodList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                List<AssetCategoryProperties> assetCatList = objDbConnectionHandler.GetRecords<AssetCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetCatList.Count() > 0 || productList.Count() > 0 || manufacturerList.Count() > 0 || depreciationMthodList.Count() > 0)
                {
                    assetCategoryResponse.productList = productList;
                    assetCategoryResponse.manufacturerList = manufacturerList;
                    assetCategoryResponse.depreciationmthdList = depreciationMthodList;
                    assetCategoryResponse.statusList = statusList;
                    assetCategoryResponse.assetcatList = assetCatList;
                    assetCategoryResponse.status.code = APIStatus.success;
                    assetCategoryResponse.status.message = "Success";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetCategoryResponse.status.code = APIStatus.no_Data_Found;
                    assetCategoryResponse.status.message = "No Data Found";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.exception;
                assetCategoryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetCategory/getAssetCategory", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetCategoryResponse;
        }
        public AssetCategoryResponse GetAssetCategories(GeneralRequest generalRequest, int manufacturerID)
        {
            AssetCategoryResponse assetCategoryResponse = new AssetCategoryResponse();
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string query = string.Empty;             
                query = "select t1.ASSET_CATEGORY_ID,t1.ASSET_CATEGORY_NAME from asset_Category t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + generalRequest.FIRM_ID + " and t1.product_id = " + generalRequest.PRODUCT_ID + " and t1.manufacturer_id = " + manufacturerID + " order by t1.ASSET_CATEGORY_NAME";                

                List<AssetCategoryProperties> assetCatList = objDbConnectionHandler.GetRecords<AssetCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetCatList.Count() > 0)
                {                  
                    assetCategoryResponse.assetcatList = assetCatList;
                    assetCategoryResponse.status.code = APIStatus.success;
                    assetCategoryResponse.status.message = "Success";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetCategoryResponse.status.code = APIStatus.no_Data_Found;
                    assetCategoryResponse.status.message = "No Data Found";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.exception;
                assetCategoryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetCategory/getAssetCategories", generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetCategoryResponse;
        }
        public AssetCategoryResponse GetProductAssetCategories(GeneralRequest _generalRequest)
        {
            AssetCategoryResponse assetCategoryResponse = new AssetCategoryResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select -1 as ASSET_CATEGORY_ID,'All' as ASSET_CATEGORY_NAME from dual union all select t1.ASSET_CATEGORY_ID,t1.ASSET_CATEGORY_NAME from asset_Category t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by ASSET_CATEGORY_NAME";

                List<AssetCategoryProperties> assetCatList = objDbConnectionHandler.GetRecords<AssetCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetCatList.Count() > 0)
                {
                    assetCategoryResponse.assetcatList = assetCatList;
                    assetCategoryResponse.status.code = APIStatus.success;
                    assetCategoryResponse.status.message = "Success";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetCategoryResponse.status.code = APIStatus.no_Data_Found;
                    assetCategoryResponse.status.message = "No Data Found";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.exception;
                assetCategoryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetCategory/getProductAssetCategories", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetCategoryResponse;
        }
        public AssetCategoryResponse AddAssetCategory(AssetCategoryRequest _assetCategoryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AssetCategoryResponse assetCategoryResponse = new AssetCategoryResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_Category where firm_id = " + _assetCategoryRequest.FIRM_ID + " and product_id = " + _assetCategoryRequest.PRODUCT_ID + " and upper(ASSET_CATEGORY_NAME)=upper('" + _assetCategoryRequest.ASSET_CATEGORY_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int asset_cat_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 24 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 24 ");
                    _CMD.Add("insert into asset_Category(FIRM_ID,ASSET_CATEGORY_ID,ASSET_CATEGORY_NAME,ASSET_CATEGORY_DESCRIPTION,MANUFACTURER_ID,PRODUCT_ID,DEPRECIATION_METHOD,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _assetCategoryRequest.FIRM_ID + "," + asset_cat_id + ",upper('" + _assetCategoryRequest.ASSET_CATEGORY_NAME + "'),upper('" + _assetCategoryRequest.ASSET_CATEGORY_DESCRIPTION + "')," + _assetCategoryRequest.MANUFACTURER_ID + "," + _assetCategoryRequest.PRODUCT_ID + "," + _assetCategoryRequest.DEPRECIATION_METHOD + "," + _assetCategoryRequest.STATUS_ID + ",'" + _assetCategoryRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        assetCategoryResponse.status.code = APIStatus.success;
                        assetCategoryResponse.status.message = "Success";
                        assetCategoryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        assetCategoryResponse.status.code = APIStatus.failed;
                        assetCategoryResponse.status.message = "Insertion Failed";
                        assetCategoryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    assetCategoryResponse.status.code = APIStatus.alreadyExist;
                    assetCategoryResponse.status.message = "Asset category already exists";
                    assetCategoryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.exception;
                assetCategoryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetCategory", _assetCategoryRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetCategoryResponse;
        }
        public AssetCategoryResponse UpdateAssetCategory(AssetCategoryRequest _assetCategoryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AssetCategoryResponse assetCategoryResponse = new AssetCategoryResponse();
            if (_assetCategoryRequest.ASSET_CATEGORY_ID == 0)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.invalidParameterValue;
                assetCategoryResponse.status.message = "invalid asset category id";
                return assetCategoryResponse;
            }
            if (_assetCategoryRequest.MODIFIED_BY == string.Empty)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.invalidParameterValue;
                assetCategoryResponse.status.message = "Please enter Modified By";
                return assetCategoryResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_Category where firm_id = " + _assetCategoryRequest.FIRM_ID + " and product_id = " + _assetCategoryRequest.PRODUCT_ID + " and upper(ASSET_CATEGORY_NAME)=upper('" + _assetCategoryRequest.ASSET_CATEGORY_NAME + "') and asset_category_id != " + _assetCategoryRequest.ASSET_CATEGORY_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO asset_category_his select * from asset_Category where ASSET_CATEGORY_ID = " + _assetCategoryRequest.ASSET_CATEGORY_ID + " and firm_id = " + _assetCategoryRequest.FIRM_ID + "");
                    _CMD.Add("update asset_Category set ASSET_CATEGORY_NAME=upper('" + _assetCategoryRequest.ASSET_CATEGORY_NAME + "'),ASSET_CATEGORY_DESCRIPTION = upper('" + _assetCategoryRequest.ASSET_CATEGORY_DESCRIPTION + "'),MANUFACTURER_ID = " + _assetCategoryRequest.MANUFACTURER_ID + ",PRODUCT_ID = " + _assetCategoryRequest.PRODUCT_ID + ",DEPRECIATION_METHOD = " + _assetCategoryRequest.DEPRECIATION_METHOD + ",STATUS_ID = " + _assetCategoryRequest.STATUS_ID + ",MODIFIED_BY = '" + _assetCategoryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ASSET_CATEGORY_ID = " + _assetCategoryRequest.ASSET_CATEGORY_ID + " and firm_id = " + _assetCategoryRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        assetCategoryResponse.status.code = APIStatus.success;
                        assetCategoryResponse.status.message = "Success";
                        assetCategoryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        assetCategoryResponse.status.code = APIStatus.failed;
                        assetCategoryResponse.status.message = "Updation Failed";
                        assetCategoryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    assetCategoryResponse.status.code = APIStatus.alreadyExist;
                    assetCategoryResponse.status.message = "Asset category already exists";
                    assetCategoryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.exception;
                assetCategoryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetCategory/UpdateAssetCategory", _assetCategoryRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetCategoryResponse;
        }

        public AssetCategoryResponse DeleteAssetCategory(AssetCategoryRequest _assetCategoryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            AssetCategoryResponse assetCategoryResponse = new AssetCategoryResponse();
            if (_assetCategoryRequest.ASSET_CATEGORY_ID == 0)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.invalidParameterValue;
                assetCategoryResponse.status.message = "invalid asset category id";
                return assetCategoryResponse;
            }
            if (_assetCategoryRequest.MODIFIED_BY == string.Empty)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.invalidParameterValue;
                assetCategoryResponse.status.message = "Please enter Modified By";
                return assetCategoryResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO asset_category_his select * from asset_Category where ASSET_CATEGORY_ID = " + _assetCategoryRequest.ASSET_CATEGORY_ID + " and firm_id = " + _assetCategoryRequest.FIRM_ID + "");
                _CMD.Add("update asset_Category set STATUS_ID = " + _assetCategoryRequest.STATUS_ID + ",MODIFIED_BY = '" + _assetCategoryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ASSET_CATEGORY_ID = " + _assetCategoryRequest.ASSET_CATEGORY_ID + " and firm_id = " + _assetCategoryRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    assetCategoryResponse.status.code = APIStatus.success;
                    assetCategoryResponse.status.message = "Success";
                    assetCategoryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetCategoryResponse.status.code = APIStatus.failed;
                    assetCategoryResponse.status.message = "Deletion Failed";
                    assetCategoryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetCategoryResponse.status.flag = ProcessStatus.failed;
                assetCategoryResponse.status.code = APIStatus.exception;
                assetCategoryResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetCategory/DeleteAssetCategory", _assetCategoryRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetCategoryResponse;
        }
    }
}
