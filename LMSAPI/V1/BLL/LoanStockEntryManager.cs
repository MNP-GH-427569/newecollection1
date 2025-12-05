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
    public class LoanStockEntryManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();      
        public AssetModelResponse AddAssetModels(AssetModelRequest _assetModelRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AssetModelResponse assetModelResponse = new AssetModelResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from asset_models where firm_id = " + _assetModelRequest.FIRM_ID + " and product_id = " + _assetModelRequest.PRODUCT_ID + " and upper(ASSET_MODEL_NAME)=upper('" + _assetModelRequest.ASSET_MODEL_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int asset_model_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 38 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                    int asset_model_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 39 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 38");
                    _CMD.Add("update key_master set value = value+" + _assetModelRequest.ASSET_BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 39 ");

                    //_CMD.Add("insert into LOAN_STOCK_DTL(APPLICATION_ID,FIRM_ID,BRANCH_ID,CUST_ID,PROPOSAL_ID,SECOWNER,STOCK,ADD_SECOWNER," +
                    //    "SURVEYNO,VILLAGE,LOCATION,PROPTYPE,EXTENT,MKTVAL,VALUATOR_NAME,VALUATOR_CODE,COMP_VALUATOR_NAME,COMP_VALUATOR_CODE,SEC_SCORE,SEC_FACT," +
                    //    "USER_ID,TRA_DT,LOANVALUE,PROP_SCORE,ENF_ID,ENF_SCORE,PROP_OWNER_ID,PROP_OWNER_SCORE,TOTAL_PRICE,SECOWNER_REL,ADD_SECOWNER_REL,SECOWNER_ID,SHOP_NAME," +
                    //    "DOORNO,SHOP_LOC,PIN_SERIAL,CITY,DOCNO,DOCYR,MEASUREID,SRO,SUBDIV,NORTH,SOUTH,EAST,WEST,LIAB_AMOUNT,LIAB_DESCR,LICENSENO,LICENSE_VALID,GSTNO,SHOP_DIST," +
                    //    "SEC_TYPE_SCORE,LTV_SCORE,SEC_PHOTO_ID,SEC_PHOTO1_ID,SEC_PHOTO2_ID,SEC_PHOTO3_ID,SEC_STCKSTMNT_ID) values
                    //    ('" + businessloanstockdtlreqst.APPLICATION_ID + "'," + businessloanstockdtlreqst.FIRM_ID + "," + businessloanstockdtlreqst.BRANCH_ID + ", '"+businessloanstockdtlreqst.CUST_ID+"', '"+businessloanstockdtlreqst.SECOWNER+"', '"+businessloanstockdtlreqst.STOCK+"', '"+businessloanstockdtlreqst.ADD_SECOWNER+"', '"+businessloanstockdtlreqst.SURVEYNO+"', '"+businessloanstockdtlreqst.VILLAGE+"', '"+businessloanstockdtlreqst.LOCATION+"', "+businessloanstockdtlreqst.PROPTYPE+", '"+businessloanstockdtlreqst.EXTENT+"', "+businessloanstockdtlreqst.MKTVAL+", '"+businessloanstockdtlreqst.VALUATOR_NAME+"', '"+businessloanstockdtlreqst.VALUATOR_CODE+"', '"+businessloanstockdtlreqst.COMP_VALUATOR_NAME+"', '"+businessloanstockdtlreqst.COMP_VALUATOR_CODE+"', SEC_SCORE, SEC_FACT, USER_ID, TRA_DT, LOANVALUE, PROP_SCORE, ENF_ID, ENF_SCORE, PROP_OWNER_ID, PROP_OWNER_SCORE, TOTAL_PRICE, SECOWNER_REL, ADD_SECOWNER_REL, SECOWNER_ID, SHOP_NAME, DOORNO, SHOP_LOC, PIN_SERIAL, CITY, DOCNO, DOCYR, MEASUREID, SRO, SUBDIV, NORTH, SOUTH, EAST, WEST, LIAB_AMOUNT, LIAB_DESCR, LICENSENO, LICENSE_VALID, GSTNO, SHOP_DIST, SEC_TYPE_SCORE, LTV_SCORE, SEC_PHOTO_ID, SEC_PHOTO1_ID, SEC_PHOTO2_ID, SEC_PHOTO3_ID, SEC_STCKSTMNT_ID)");
                    //for (int count = 0; count <= _assetModelRequest.ASSET_BRANCH_DETAILS.Count() - 1; count++)
                    //{
                    //    _CMD.Add("insert into asset_models_branch_details(FIRM_ID,ASSET_MODEL_BRANCH_ID,ASSET_MODEL_ID,BRANCH_ID,DEALER_ID,ASSET_VALUE_FROM,ASSET_VALUE_TO,MANUFACTURING_YEAR,ENTERED_BY,ENTERED_DATE)values(" + _assetModelRequest.FIRM_ID + "," + asset_model_branch_id + "," + asset_model_id + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].BRANCH_ID + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].DELAER_ID + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].ASSET_VALUE_FROM + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].ASSET_VALUE_TO + "," + _assetModelRequest.ASSET_BRANCH_DETAILS[count].MANUFACTURING_YEAR + ",'" + _assetModelRequest.ENTERED_BY + "',sysdate)");
                    //    asset_model_branch_id += 1;
                    //}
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
            }
            return assetModelResponse;
        }
    }
}
