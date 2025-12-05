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
    public class AssetModelManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AssetModelResponse GetAssetModels(GeneralRequest _generalRequest,int flag)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();     
            List<ProductMasterProperties> productList = new List<ProductMasterProperties>();
            List<ManufacturerProperties> manufacturerList = new List<ManufacturerProperties>();
            try
            {              
                string query = string.Empty;   
                if (flag == 1)
                    query = "select t1.ASSET_MODEL_ID,t1.ASSET_MODEL_NAME from asset_models t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.ASSET_MODEL_NAME";
                else
                    //query = "select t1.ASSET_MODEL_ID,t1.ASSET_MODEL_NAME,t1.MANUFACTURING_YEAR,t1.ASSET_CATEGORY_ID,t1.NET_LTVPER,t1.GROSS_LTVPER,t1.LIFE_OF_ASSET_YEAR,t1.DEPRECIATION_PER,t1.LIFE_OF_ASSET_MONTH,t2.ASSET_CATEGORY_NAME as ASSET_CATEGORY,t2.product_id as product_id,t2.manufacturer_id as manufacturer_id,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE  from asset_models t1,asset_Category t2 where t1.ASSET_CATEGORY_ID = t2.ASSET_CATEGORY_ID and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.ASSET_MODEL_NAME,t1.MANUFACTURING_YEAR";
                    query = "select t1.ASSET_MODEL_ID,t1.ASSET_MODEL_NAME,t1.ASSET_CATEGORY_ID,t1.LIFE_OF_ASSET_YEAR,t1.DEPRECIATION_PER,t1.LIFE_OF_ASSET_MONTH,t2.ASSET_CATEGORY_NAME as ASSET_CATEGORY,t2.product_id as product_id,t2.manufacturer_id as manufacturer_id,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE  from asset_models t1,asset_Category t2 where t1.ASSET_CATEGORY_ID = t2.ASSET_CATEGORY_ID and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.ASSET_MODEL_NAME,t1.MANUFACTURING_YEAR";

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

                List<AssetModelProperties> assetModelsList = objDbConnectionHandler.GetRecords<AssetModelProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetModelsList.Count() > 0 || productList.Count() > 0 || manufacturerList.Count() > 0)
                {
                    assetModelResponse.productList = productList;
                    assetModelResponse.manufacturerList = manufacturerList;
                    assetModelResponse.statusList = statusList;
                    assetModelResponse.assetModelList = assetModelsList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getAssetModels", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }
        public AssetModelResponse GetAssetModelData(GeneralRequest _generalRequest,int _manufacturer_Id,int _asset_Category_id,int flag)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            objDbConnectionHandler = new DbConnectionHandler();         
            try
            {
                string query = string.Empty;
                
                query = "select t1.ASSET_MODEL_ID,t1.ASSET_MODEL_NAME,t1.DEPRECIATION_PER from asset_models t1,asset_category t2 where t1.asset_category_id = t2.asset_category_id and (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t2.manufacturer_id = " + _manufacturer_Id + " and t1.ASSET_CATEGORY_ID in (select * from table(getObject(3," + _asset_Category_id + "))) order by t1.ASSET_MODEL_NAME";              
                List<AssetModelProperties> assetModelsList = objDbConnectionHandler.GetRecords<AssetModelProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetModelsList.Count() > 0)
                {                   
                    assetModelResponse.assetModelList = assetModelsList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getAssetModelData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }
        public DealerResponse GetBranchDealerDtls(GeneralRequest _generalRequest, int dealerType,int branchID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            DealerResponse dealerResponse = new DealerResponse();

            try
            {
                string query = "select t1.Dealer_id,t1.dealer_name from dealer_master t1,dealer_branch_details t2,dealer_product_details t3 where t1.dealer_id = t2.dealer_id and t1.dealer_id = t3.dealer_id and t1.DEALER_TYPE = " + dealerType + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t3.product_id = " + _generalRequest.PRODUCT_ID + " and t2.branch_id = " + branchID + "  order by dealer_name";
                List<DealerProperties> dealerDtls = objDbConnectionHandler.GetRecords<DealerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dealerDtls.Count() > 0)
                {
                    dealerResponse.dealerList = dealerDtls;
                    dealerResponse.status.code = APIStatus.success;
                    dealerResponse.status.message = "Success";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerResponse.status.code = APIStatus.no_Data_Found;
                    dealerResponse.status.message = "No Data Found";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getBranchDealerDtls", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        public AssetModelResponse GetAssetModelsDealerData(GetAssetModelsDealerRequest request)
        {
            AssetModelResponse response = new AssetModelResponse();
            string query;
            try
            {
                query = "select d.dealer_id,d.dealer_name DEALER,  t1.asset_value_from, t1.asset_value_to, t1.manufacturing_year from asset_models_branch_details t1,  dealer_master d where d.dealer_id=t1.dealer_id and  t1.asset_model_id=" + request.assetModelID + " and t1.firm_id=" + request.FIRM_ID + "";
                List<AssetModelBranchProperties> assetModelBranch = objDbConnectionHandler.GetRecords<AssetModelBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetModelBranch.Count() > 0)
                {
                    response.assetModelBranchList = assetModelBranch;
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
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/GetAssetModelsDealerData", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public AssetModelResponse GetAssetModelBranchData(int assetModelID,FirmRequest _firmRequest)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                int cnt = 0;
                cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_models_branch_details t1 where t1.firm_id = " + _firmRequest.FIRM_ID + " and t1.asset_model_id = " + assetModelID + " and t1.branch_id <> -1", DbConnectionHandler.SQLMode.Query, null);
                if (cnt != 0)
                {
                    query = "select t1.BRANCH_ID,t2.branch_name as branch,t1.dealer_id,t3.dealer_name as dealer,t1.asset_value_from,t1.asset_value_to,t1.manufacturing_year from asset_models_branch_details t1 inner join branch_master t2 on t1.BRANCH_ID = t2.branch_id inner join dealer_master t3 on t1.dealer_id = t3.dealer_id where t1.asset_model_id = " + assetModelID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.branch_name";
                }
                else
                {
                    query = "select t1.asset_value_from,t1.asset_value_to,t1.manufacturing_year from asset_models_branch_details t1  where t1.asset_model_id = " + assetModelID + " and t1.firm_id = " + _firmRequest.FIRM_ID + "";
                }
                List<AssetModelBranchProperties> assetmodelBranchList = objDbConnectionHandler.GetRecords<AssetModelBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetmodelBranchList.Count() > 0)
                {
                    assetModelResponse.assetModelBranchList = assetmodelBranchList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getAssetModelBranchData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }
        public AssetModelResponse GetAssetModelBranchDetails(int assetModelID,int type,int branchID, FirmRequest _firmRequest)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (type == 1)
                {
                    // query = "select distinct t1.BRANCH_ID,t2.branch_name as branch from asset_models_branch_details t1 inner join branch_master t2 on t1.BRANCH_ID = t2.branch_id where t1.asset_model_id = " + assetModelID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.branch_name";
                    query = "select distinct t1.BRANCH_ID, t2.branch_name as branch from asset_models_branch_details t1 inner join branch_master t2 on t1.BRANCH_ID = t2.branch_id where " +
                            "t1.asset_model_id = " + assetModelID + "   and t1.firm_id = " + _firmRequest.FIRM_ID + "   and t2.state_id in (select b.state_id from branch_master b where b.branch_id=" + branchID + ") " +
                            "union  select distinct t2.BRANCH_ID, t2.branch_name as branch from branch_master t2 where t2.firm_id = " + _firmRequest.FIRM_ID + "  and status_id<>0 and t2.state_id in (select b.state_id from branch_master b where b.branch_id=" + branchID + ") order by branch";                 
                }
                else
                {                 
                    query = "select t1.dealer_id,t3.dealer_name as dealer,t1.manufacturing_year from asset_models_branch_details t1,dealer_master t3 where t1.dealer_id = t3.dealer_id and " +
                        "t1.asset_model_id = " + assetModelID + " and t1.branch_id = " + branchID + " and t1.firm_id = " + _firmRequest.FIRM_ID + "" +
                        "union  select t3.dealer_id, t3.dealer_name as dealer, t1.manufacturing_year from asset_models_branch_details t1, dealer_master t3, dealer_branch_details t2 " +
                        "where t3.dealer_id = t2.dealer_id  and t3.dealer_id = t1.dealer_id  and t2.branch_id = " + branchID + " and " +
                        "t1.asset_model_id = " + assetModelID + " and t1.branch_id = -1 and t1.firm_id = " + _firmRequest.FIRM_ID + " order by dealer";                   
                }
                List<AssetModelBranchProperties> assetmodelBranchList = objDbConnectionHandler.GetRecords<AssetModelBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetmodelBranchList.Count() > 0)
                {
                    assetModelResponse.assetModelBranchList = assetmodelBranchList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getAssetModelBranchDetails", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }

        public AssetModelResponse GetAssetModelBranchDtl(int assetModelID, int branchID, FirmRequest _firmRequest)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
            
                query = "select  distinct( t1.dealer_id), t3.dealer_name as dealer from asset_models_branch_details t1 inner join dealer_master t3 on t1.dealer_id = t3.dealer_id where t1.asset_model_id = " + assetModelID + " and t1.branch_id = " + branchID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t3.dealer_name";
                List<AssetModelBranchProperties> assetmodelBranchList = objDbConnectionHandler.GetRecords<AssetModelBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetmodelBranchList.Count() > 0)
                {
                    assetModelResponse.assetModelBranchList = assetmodelBranchList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getAssetModelBranchDtl", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }
        public AssetModelResponse GetAssetModelDetails(int assetModelID, int branchID, int dealerID,int manufacturingyear,FirmRequest _firmRequest)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;              
                query= "select t1.asset_value_from,t1.asset_value_to from asset_models_branch_details t1 where t1.asset_model_id = " + assetModelID + " and " +
                        "t1.dealer_id = " + dealerID + " and t1.branch_id = " + branchID + " and t1.manufacturing_year = " + manufacturingyear + " and " +
                        "t1.firm_id = " + _firmRequest.FIRM_ID + " union all select t1.asset_value_from,t1.asset_value_to from asset_models_branch_details t1 " +
                        "where t1.asset_model_id = " + assetModelID + " and t1.dealer_id = "+ dealerID + " and t1.branch_id = -1 and t1.manufacturing_year = " + manufacturingyear + " and t1.firm_id = " + _firmRequest.FIRM_ID + "";               
                List<AssetModelDtlProperties> assetModelDtlList = objDbConnectionHandler.GetRecords<AssetModelDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetModelDtlList.Count() > 0)
                {
                    assetModelResponse.assetModelDtlList = assetModelDtlList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getAssetModelDetails", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }
        public AssetModelResponse GetManufacturingYear(FirmRequest _firmRequest)
        {
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {                            
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select common_data_name from common_master where firm_id = " + _firmRequest.FIRM_ID + " and common_datatype_id = 108", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    assetModelResponse.ManufacturingYearCnt = cnt;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getManufacturingYear", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }
        public DepreciationResponse GetDepreciation(DepreciationRequest _depreciationRequest)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            DepreciationResponse depreciationResponse = new DepreciationResponse();
            try
            {
                string query = "select min(nvl(t1.asset_value_from,0)) as asset_value_from,max(nvl(t1.asset_value_to,0)) as asset_value_to from asset_models_branch_details t1 where t1.asset_model_id = " + _depreciationRequest.ASSET_MODEL_ID + " and t1.manufacturing_year = " + _depreciationRequest.MANUFACTURING_YEAR + " and t1.firm_id = " + _depreciationRequest.FIRM_ID + "";
                List<AssetModelDtlProperties> assetModelDtlList = objDbConnectionHandler.GetRecords<AssetModelDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetModelDtlList[0].ASSET_VALUE_FROM > 0 && assetModelDtlList[0].ASSET_VALUE_TO > 0)
                {
                    string present_Value = objDbConnectionHandler.GetRecord<string>("select  fn_calculate_depreciation(" + _depreciationRequest.YEAR + "," + _depreciationRequest.DEPRECIATION_PER + "," + assetModelDtlList[0].ASSET_VALUE_FROM + "," + assetModelDtlList[0].ASSET_VALUE_TO + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                    string[] data = present_Value.Split('^');
                    if (data.Count() > 0)
                    {
                        depreciationResponse.assetValueFrom = Convert.ToDecimal(data[0]);
                        depreciationResponse.assetValueTo = Convert.ToDecimal(data[1]);
                        depreciationResponse.status.code = APIStatus.success;
                        depreciationResponse.status.message = "Success";
                        depreciationResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        depreciationResponse.status.code = APIStatus.no_Data_Found;
                        depreciationResponse.status.message = "No Data Found";
                        depreciationResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    depreciationResponse.status.code = APIStatus.no_Data_Found;
                    depreciationResponse.status.message = "No Data Found";
                    depreciationResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                depreciationResponse.status.flag = ProcessStatus.failed;
                depreciationResponse.status.code = APIStatus.exception;
                depreciationResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getDepreciation", _depreciationRequest.ToString(), ex.Message.ToString(), null);

            }
            return depreciationResponse;
        }
        public AssetModelResponse AddAssetModels(AssetModelRequest _assetModelRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AssetModelResponse assetModelResponse = new AssetModelResponse();           
            try
            {
                GeneralDataManager generalDataManager = new GeneralDataManager();
                OracleDocManger docManger = new OracleDocManger();
                AssetDocumentProperties assetDocument = new AssetDocumentProperties();
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);


                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_models where firm_id = " + _assetModelRequest.FIRM_ID + " and product_id = " + _assetModelRequest.PRODUCT_ID + " and upper(ASSET_MODEL_NAME)=upper('" + _assetModelRequest.ASSET_MODEL_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int asset_model_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 38 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int asset_model_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 39 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    int role_param_value = objDbConnectionHandler.ExecuteScalar<int>("select  t.parmtr_value from general_parameter t where t.parmtr_id=519 and t.product_id=43 ", DbConnectionHandler.SQLMode.Query, null);
                    int role_id_cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*)  from user_role_details t,user_master u where u.user_id=t.user_id and u.emp_code='" + _assetModelRequest.ENTERED_BY + "' and t.role_id=" + role_param_value + "", DbConnectionHandler.SQLMode.Query, null);
                    int role_id = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id  from user_role_details t,user_master u where u.user_id=t.user_id and u.emp_code='" + _assetModelRequest.ENTERED_BY + "' and rownum=1 ", DbConnectionHandler.SQLMode.Query, null);
                    

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 38 ");
                    _CMD.Add("update key_master set value = value+" + _assetModelRequest.ASSET_BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 39 ");

                    if(role_id_cnt==0)
                    {
                    _CMD.Add("insert into asset_models(FIRM_ID,ASSET_MODEL_ID,ASSET_MODEL_NAME,ASSET_CATEGORY_ID,LIFE_OF_ASSET_MONTH,LIFE_OF_ASSET_YEAR,DEPRECIATION_PER,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _assetModelRequest.FIRM_ID + "," + asset_model_id + ",upper('" + _assetModelRequest.ASSET_MODEL_NAME + "')," + _assetModelRequest.ASSET_CATEGORY_ID + "," + _assetModelRequest.LIFE_OF_ASSET_MONTH + "," + _assetModelRequest.LIFE_OF_ASSET_YEAR + "," + _assetModelRequest.DEPRECIATION_PER + "," + _assetModelRequest.STATUS_ID + "," + _assetModelRequest.PRODUCT_ID + ",'" + _assetModelRequest.ENTERED_BY + "',sysdate)");
                    }
                    else
                    {
                        _CMD.Add("insert into asset_models(FIRM_ID,ASSET_MODEL_ID,ASSET_MODEL_NAME,ASSET_CATEGORY_ID,LIFE_OF_ASSET_MONTH,LIFE_OF_ASSET_YEAR,DEPRECIATION_PER,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE,role_id)values(" + _assetModelRequest.FIRM_ID + "," + asset_model_id + ",upper('" + _assetModelRequest.ASSET_MODEL_NAME + "')," + _assetModelRequest.ASSET_CATEGORY_ID + "," + _assetModelRequest.LIFE_OF_ASSET_MONTH + "," + _assetModelRequest.LIFE_OF_ASSET_YEAR + "," + _assetModelRequest.DEPRECIATION_PER + ",4," + _assetModelRequest.PRODUCT_ID + ",'" + _assetModelRequest.ENTERED_BY + "',sysdate,"+role_id+")");
                    }
                    for (int count = 0; count <= _assetModelRequest.ASSET_BRANCH_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into asset_models_branch_details(FIRM_ID,ASSET_MODEL_BRANCH_ID,ASSET_MODEL_ID,BRANCH_ID,DEALER_ID,ASSET_VALUE_FROM,ASSET_VALUE_TO,MANUFACTURING_YEAR,ENTERED_BY,ENTERED_DATE)values(" + _assetModelRequest.FIRM_ID + "," + asset_model_branch_id + "," + asset_model_id + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].BRANCH_ID + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].DELAER_ID + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].ASSET_VALUE_FROM + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].ASSET_VALUE_TO + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].MANUFACTURING_YEAR + ",'" + _assetModelRequest.ENTERED_BY + "',sysdate)");
                        asset_model_branch_id += 1;
                    }
                    //=======================added on 30-03-2021 for insert attachment========================
                    if (_assetModelRequest.AssetDocumentList.Count>0)
                    {
                        List< AssetModelDocumentProperties> documentsList = new List<AssetModelDocumentProperties>();
                        documentsList = _assetModelRequest.AssetDocumentList;
                        int documentNo = int.Parse(_assetModelRequest.PRODUCT_ID.ToString() + generalDataManager.GetKeyValue(1, 0, 2, 6, _assetModelRequest.PRODUCT_ID));
                        assetDocument.AssetID = asset_model_id;
                        assetDocument.DocumentNo = documentNo;
                        assetDocument.Extension = documentsList[0].Extension;
                        try
                        {
                            assetDocument.Data = Convert.FromBase64String(documentsList[0].Asset_Data);
                        }
                        catch (Exception e)
                        {
                            string xx = e.Message;
                            assetModelResponse.status.code = APIStatus.invalidParameterValue;
                            assetModelResponse.status.message = "Please provide a valid document format[should be base64] ";
                            assetModelResponse.status.flag = ProcessStatus.success;
                            return assetModelResponse;
                        }

                        AssetDocumentProperties applicationDocumentMongo = assetDocument;
                        try
                        {

                        
                        if (Docflag == 0)
                        {
                             UpdateDocuments(1, applicationDocumentMongo);
                        }
                        else
                        {
                            //req = docManger.AddApplicationDoc(applicationDocumentMongo);
                        }
                        }catch(Exception ex)
                        {
                            assetModelResponse.status.flag = ProcessStatus.failed;
                            assetModelResponse.status.code = APIStatus.exception;
                            assetModelResponse.status.message = ex.Message;
                        }
                        _CMD.Add("update asset_models set doc_id ="+ documentNo + "  where asset_model_id =" + asset_model_id + "");
                        _CMD.Add(generalDataManager.UpdateKeyValue(1, 0, 2, 6, _assetModelRequest.PRODUCT_ID));
                    }
                    //========================================================================================


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        assetModelResponse.status.code = APIStatus.success;
                        assetModelResponse.status.message = "Success";
                        assetModelResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        assetModelResponse.status.code = APIStatus.failed;
                        assetModelResponse.status.message = "Insertion Failed";
                        assetModelResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.alreadyExist;
                    assetModelResponse.status.message = "Asset model already exists";
                    assetModelResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels", _assetModelRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }

       
        public AssetModelResponse UpdateAssetModels(AssetModelRequest _assetModelRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AssetModelResponse assetModelResponse = new AssetModelResponse();
            if (_assetModelRequest.ASSET_MODEL_ID == 0)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.invalidParameterValue;
                assetModelResponse.status.message = "invalid asset model id";
                return assetModelResponse;
            }
            if (_assetModelRequest.MODIFIED_BY == string.Empty)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.invalidParameterValue;
                assetModelResponse.status.message = "Please enter Modified By";
                return assetModelResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_models where firm_id = " + _assetModelRequest.FIRM_ID + " and product_id = " + _assetModelRequest.PRODUCT_ID + " and upper(ASSET_MODEL_NAME)=upper('" + _assetModelRequest.ASSET_MODEL_NAME + "') and ASSET_MODEL_ID != " + _assetModelRequest.ASSET_MODEL_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    int asset_model_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 39 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("update key_master set value = value+" + _assetModelRequest.ASSET_BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 39");

                    _CMD.Add("INSERT INTO asset_models_his select * from asset_models where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                    _CMD.Add("insert into ASSET_MODELS_BR_DTLS_HIS select * from asset_models_branch_details where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                    _CMD.Add("update asset_models set ASSET_MODEL_NAME=upper('" + _assetModelRequest.ASSET_MODEL_NAME + "'),ASSET_CATEGORY_ID = " + _assetModelRequest.ASSET_CATEGORY_ID + ",LIFE_OF_ASSET_MONTH = " + _assetModelRequest.LIFE_OF_ASSET_MONTH + ",LIFE_OF_ASSET_YEAR = " + _assetModelRequest.LIFE_OF_ASSET_YEAR + ",DEPRECIATION_PER = " + _assetModelRequest.DEPRECIATION_PER + ",STATUS_ID = " + _assetModelRequest.STATUS_ID + ",MODIFIED_BY = '" + _assetModelRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                    _CMD.Add("Delete from asset_models_branch_details where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + "  and firm_id = " + _assetModelRequest.FIRM_ID + "");
                    for (int count = 0; count <= _assetModelRequest.ASSET_BRANCH_DETAILS.Count() - 1; count++)
                    {                                                                                                                                                                                                                                                                   //asset_model_id
                        _CMD.Add("insert into asset_models_branch_details(FIRM_ID,ASSET_MODEL_BRANCH_ID,ASSET_MODEL_ID,BRANCH_ID,DEALER_ID,ASSET_VALUE_FROM,ASSET_VALUE_TO,MANUFACTURING_YEAR,ENTERED_BY,ENTERED_DATE)values(" + _assetModelRequest.FIRM_ID + "," + asset_model_branch_id + "," + _assetModelRequest.ASSET_MODEL_ID  + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].BRANCH_ID + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].DELAER_ID + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].ASSET_VALUE_FROM + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].ASSET_VALUE_TO + "," +_assetModelRequest.ASSET_BRANCH_DETAILS[count].MANUFACTURING_YEAR + ",'" + _assetModelRequest.ENTERED_BY + "',sysdate)");
                        asset_model_branch_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        assetModelResponse.status.code = APIStatus.success;
                        assetModelResponse.status.message = "Success";
                        assetModelResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        assetModelResponse.status.code = APIStatus.failed;
                        assetModelResponse.status.message = "Updation Failed";
                        assetModelResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.alreadyExist;
                    assetModelResponse.status.message = "Asset model already exists";
                    assetModelResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/UpdateAssetModels", _assetModelRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }

        public AssetModelResponse DeleteAssetModels(AssetModelRequest _assetModelRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            AssetModelResponse assetModelResponse = new AssetModelResponse();
            if (_assetModelRequest.ASSET_MODEL_ID == 0)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.invalidParameterValue;
                assetModelResponse.status.message = "invalid asset model id";
                return assetModelResponse;
            }
            if (_assetModelRequest.MODIFIED_BY == string.Empty)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.invalidParameterValue;
                assetModelResponse.status.message = "Please enter Modified By";
                return assetModelResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO asset_models_his select * from asset_models where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                _CMD.Add("insert into ASSET_MODELS_BR_DTLS_HIS select * from asset_models_branch_details where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                _CMD.Add("update asset_models set STATUS_ID = " + _assetModelRequest.STATUS_ID + ",MODIFIED_BY = '" + _assetModelRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.failed;
                    assetModelResponse.status.message = "Deletion Failed";
                    assetModelResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/DeleteAssetModels", _assetModelRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }

        public ApprovalAssetResponse GetApprovedAssetModelsList(GeneralRequest _generalRequest)
        {
            ApprovalAssetResponse assetModelResponse = new ApprovalAssetResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                query = "select t1.ASSET_MODEL_ID,t1.ASSET_MODEL_NAME,t1.ASSET_CATEGORY_ID,t1.LIFE_OF_ASSET_YEAR,t1.DEPRECIATION_PER,t1.LIFE_OF_ASSET_MONTH,t2.ASSET_CATEGORY_NAME as ASSET_CATEGORY,t2.product_id as product_id,t2.manufacturer_id as manufacturer_id,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' when 4 then 'Pending For Approval' else 'InActive' end as IS_ACTIVE,t1.doc_id  from asset_models t1,asset_Category t2 where t1.ASSET_CATEGORY_ID = t2.ASSET_CATEGORY_ID and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "  and t1.status_id=4 order by t1.ASSET_MODEL_NAME,t1.MANUFACTURING_YEAR ";
                List<AssetModelProperties> assetModelsList = objDbConnectionHandler.GetRecords<AssetModelProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (assetModelsList.Count() > 0 )
                {

                    assetModelResponse.assetModelList = assetModelsList;
                    assetModelResponse.status.code = APIStatus.success;
                    assetModelResponse.status.message = "Success";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.no_Data_Found;
                    assetModelResponse.status.message = "No Data Found";
                    assetModelResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/getApprovalAssetModels", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }

        public AssetModelResponse AssetModelApproval(AssetModelApproveRequest _assetModelRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AssetModelResponse assetModelResponse = new AssetModelResponse();
            if (_assetModelRequest.ASSET_MODEL_ID == 0)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.invalidParameterValue;
                assetModelResponse.status.message = "invalid asset model id";
                return assetModelResponse;
            }
            
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_models where firm_id = " + _assetModelRequest.FIRM_ID + " and product_id = " + _assetModelRequest.PRODUCT_ID + " and   ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and STATUS_ID=4", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    _CMD.Add("INSERT INTO asset_models_his select * from asset_models where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                    _CMD.Add("update asset_models set STATUS_ID = " + _assetModelRequest.STATUS_ID + ",Approved_date = sysdate,Approved_by='"+ _assetModelRequest.ENTERED_BY+ "',Approval_remarks='" + _assetModelRequest.REMARKS + "' where ASSET_MODEL_ID = " + _assetModelRequest.ASSET_MODEL_ID + " and firm_id = " + _assetModelRequest.FIRM_ID + "");
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        assetModelResponse.status.code = APIStatus.success;
                        assetModelResponse.status.message = "Success";
                        assetModelResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        assetModelResponse.status.code = APIStatus.failed;
                        assetModelResponse.status.message = "Updation Failed";
                        assetModelResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    assetModelResponse.status.code = APIStatus.alreadyExist;
                    assetModelResponse.status.message = "Asset model already exists";
                    assetModelResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                assetModelResponse.status.flag = ProcessStatus.failed;
                assetModelResponse.status.code = APIStatus.exception;
                assetModelResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/ApproveAssetModels", _assetModelRequest.ToString(), ex.Message.ToString(), null);

            }
            return assetModelResponse;
        }

        public AssetDocumentResponse GetDocument(int DocumentNo)
        {
            AssetDocumentResponse applicationDocumentsResponse = new AssetDocumentResponse();

            try
            {
               // applicationDocumentsResponse.DocumentList[0] = Get(DocumentNo);
                AssetDocumentProperties applicationDocument = Get(DocumentNo);
                applicationDocumentsResponse.DocumentList = applicationDocument;
                applicationDocumentsResponse.status.code = applicationDocumentsResponse.DocumentList != null ? APIStatus.success : APIStatus.no_Data_Found;
                applicationDocumentsResponse.status.message = applicationDocumentsResponse.DocumentList != null ? "Success" : "No data found";
                applicationDocumentsResponse.status.flag = ProcessStatus.success;
                return applicationDocumentsResponse;
            }
            catch (Exception ex)
            {
                applicationDocumentsResponse.status.code = APIStatus.failed;
                applicationDocumentsResponse.status.message = "Internal Server Error";
                applicationDocumentsResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("AssetModels/GetAssetImage", DocumentNo.ToString(), ex.Message.ToString(), null);

                return applicationDocumentsResponse;
            }
        }
        private int UpdateDocuments(int transactionType, AssetDocumentProperties applicationDocumentProperties)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    mongoDbConnectionHandler.Insert("Asset_Documents", applicationDocumentProperties);
                }
                else
                {
                    mongoDbConnectionHandler.Update("Asset_Documents", applicationDocumentProperties, "DocumentNo", applicationDocumentProperties.DocumentNo);
                }
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;
        }

        private AssetDocumentProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            OracleDocManger docManger = new OracleDocManger();
            AssetDocumentProperties applicationDocument = new AssetDocumentProperties();
            try
            {
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    applicationDocument = mongoDbConnectionHandler.Select<AssetDocumentProperties>("Asset_Documents", "DocumentNo", DocumentNo);

                }
                else
                {
                    //applicationDocument = docManger.GetApplicationDocument(DocumentNo);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return applicationDocument;
        }
    }
}
