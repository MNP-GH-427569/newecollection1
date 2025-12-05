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
    public class ChargeMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ChargeMasterResponse GetChargesDetails(GeneralRequest _generalRequest,int flag)
        {
            ChargeMasterResponse chargeMasterResponse = new ChargeMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {   
                if (flag ==1)
                    query = "select CHARGE_ID,CHARGE_DESCRIPTION from charge_master where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by CHARGE_DESCRIPTION";
                else
                    query = "select t1.CHARGE_ID,t1.CHARGE_DESCRIPTION,t1.CHARGE_CODE,t1.PRODUCT_ID,t1.KNOCK_OFF_ALLOWED,t1.CHARGE_CODE_NATURE,t1.IS_MANUAL_DB_CR_ALLOWED,t1.IS_WAIVE_OFF_ALLOWED,t1.IS_USER_DEFINCED_CHARGE_CODE,t1.IS_TAX_APPLICABLE,t1.IS_GST_APPLICABLE,t1.HSNCODE,t1.LEDGER_ID,t1.SUB_LEDGER_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from charge_master t1 where t1.firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.CHARGE_DESCRIPTION";

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                ProductMasterManager productMasterManager = new ProductMasterManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<ProductMasterProperties> productList = productMasterManager.GetProducts(1, firmRequest).productList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 55;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<CommonMasterProperties> chargeNatrureList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                List<ChargeMasterProperties> chargesList = objDbConnectionHandler.GetRecords<ChargeMasterProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (chargesList.Count() > 0)
                {
                    chargeMasterResponse.chargeList = chargesList;
                    chargeMasterResponse.statusList = statusList;
                    chargeMasterResponse.productList = productList;
                    chargeMasterResponse.chargeNatureList = chargeNatrureList;
                    chargeMasterResponse.status.code = APIStatus.success;
                    chargeMasterResponse.status.message = "Success";
                    chargeMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    chargeMasterResponse.status.code = APIStatus.no_Data_Found;
                    chargeMasterResponse.status.message = "No Data Found";
                    chargeMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.exception;
                chargeMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Charges", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return chargeMasterResponse;
        }
        public ChargeMasterResponse AddCharges(ChargeMasterRequest _chargeMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ChargeMasterResponse chargeMasterResponse = new ChargeMasterResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from charge_master where firm_id = " + _chargeMasterRequest.FIRM_ID + " and product_id = " + _chargeMasterRequest.PRODUCT_ID + " and upper(CHARGE_DESCRIPTION)=upper('" + _chargeMasterRequest.CHARGE_DESCRIPTION + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int charge_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 19 and firm_id = 0 and branch_id = 0 and module_id = 3 ",DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 19 ");
                    _CMD.Add("insert into charge_master(FIRM_ID,CHARGE_ID,CHARGE_CODE,CHARGE_DESCRIPTION,KNOCK_OFF_ALLOWED,CHARGE_CODE_NATURE,PRODUCT_ID," +
                        "IS_MANUAL_DB_CR_ALLOWED,IS_WAIVE_OFF_ALLOWED,IS_USER_DEFINCED_CHARGE_CODE,IS_TAX_APPLICABLE,IS_GST_APPLICABLE,HSNCODE,LEDGER_ID," +
                        "SUB_LEDGER_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _chargeMasterRequest.FIRM_ID + "," + charge_id + ",upper('" + _chargeMasterRequest.CHARGE_CODE + "')," +
                        "upper('" + _chargeMasterRequest.CHARGE_DESCRIPTION + "')," + _chargeMasterRequest.KNOCK_OFF_ALLOWED + "," + _chargeMasterRequest.CHARGE_CODE_NATURE + "," + _chargeMasterRequest.PRODUCT_ID + "," +
                        "" + _chargeMasterRequest.IS_MANUAL_DB_CR_ALLOWED + "," + _chargeMasterRequest.IS_WAIVE_OFF_ALLOWED + "," + _chargeMasterRequest.IS_USER_DEFINCED_CHARGE_CODE + "," + _chargeMasterRequest.IS_TAX_APPLICABLE + "," +
                        "" + _chargeMasterRequest.IS_GST_APPLICABLE + ",'" + _chargeMasterRequest.HSNCODE + "'," + _chargeMasterRequest.LEDGER_ID + "," + _chargeMasterRequest.SUB_LEDGER_ID + "," + _chargeMasterRequest.STATUS_ID + ",'" + _chargeMasterRequest.ENTERED_BY + "',  sysdate)");
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        chargeMasterResponse.status.code = APIStatus.success;
                        chargeMasterResponse.status.message = "Success";
                        chargeMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        chargeMasterResponse.status.code = APIStatus.failed;
                        chargeMasterResponse.status.message = "Insertion Failed";
                        chargeMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    chargeMasterResponse.status.code = APIStatus.alreadyExist;
                    chargeMasterResponse.status.message = "Charge name already exists";
                    chargeMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.exception;
                chargeMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Charges", _chargeMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return chargeMasterResponse;
        }
        public ChargeMasterResponse UpdateCharges(ChargeMasterRequest _chargeMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ChargeMasterResponse chargeMasterResponse = new ChargeMasterResponse();
            if (_chargeMasterRequest.CHARGE_ID == 0)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.invalidParameterValue;
                chargeMasterResponse.status.message = "invalid charge id";
                return chargeMasterResponse;
            }
            if (_chargeMasterRequest.MODIFIED_BY == string.Empty)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.invalidParameterValue;
                chargeMasterResponse.status.message = "Please enter Modified By";
                return chargeMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from charge_master where firm_id = " + _chargeMasterRequest.FIRM_ID + " and product_id = " + _chargeMasterRequest.PRODUCT_ID + " and upper(CHARGE_DESCRIPTION)=upper('" + _chargeMasterRequest.CHARGE_DESCRIPTION + "') and charge_id != " + _chargeMasterRequest.CHARGE_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    _CMD.Add("insert into charge_master_his select * from charge_master where charge_id = " + _chargeMasterRequest.CHARGE_ID + " and firm_id = " + _chargeMasterRequest.FIRM_ID + "");
                    _CMD.Add("update charge_master set CHARGE_CODE = upper('" + _chargeMasterRequest.CHARGE_CODE + "'),CHARGE_DESCRIPTION =upper('" + _chargeMasterRequest.CHARGE_DESCRIPTION + "'),KNOCK_OFF_ALLOWED =" + _chargeMasterRequest.KNOCK_OFF_ALLOWED + "," +
                        "CHARGE_CODE_NATURE =" + _chargeMasterRequest.CHARGE_CODE_NATURE + ",PRODUCT_ID =" + _chargeMasterRequest.PRODUCT_ID + ",IS_MANUAL_DB_CR_ALLOWED=" + _chargeMasterRequest.IS_MANUAL_DB_CR_ALLOWED + "," +
                        "IS_WAIVE_OFF_ALLOWED =" + _chargeMasterRequest.IS_WAIVE_OFF_ALLOWED + ",IS_USER_DEFINCED_CHARGE_CODE = " + _chargeMasterRequest.IS_USER_DEFINCED_CHARGE_CODE + ",IS_TAX_APPLICABLE =" + _chargeMasterRequest.IS_TAX_APPLICABLE + "," +
                        "IS_GST_APPLICABLE = " + _chargeMasterRequest.IS_GST_APPLICABLE + ",HSNCODE ='" + _chargeMasterRequest.HSNCODE + "',LEDGER_ID = " + _chargeMasterRequest.LEDGER_ID + ",SUB_LEDGER_ID = " + _chargeMasterRequest.SUB_LEDGER_ID + "," +
                        "STATUS_ID = " + _chargeMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _chargeMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where CHARGE_ID = " + _chargeMasterRequest.CHARGE_ID + " and firm_id = " + _chargeMasterRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        chargeMasterResponse.status.code = APIStatus.success;
                        chargeMasterResponse.status.message = "Success";
                        chargeMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        chargeMasterResponse.status.code = APIStatus.failed;
                        chargeMasterResponse.status.message = "Insertion Failed";
                        chargeMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    chargeMasterResponse.status.code = APIStatus.alreadyExist;
                    chargeMasterResponse.status.message = "Charge name already exists";
                    chargeMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.exception;
                chargeMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Charges/UpdateChargeMaster", _chargeMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return chargeMasterResponse;
        }
        public ChargeMasterResponse DeleteCharges(ChargeMasterRequest _chargeMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ChargeMasterResponse chargeMasterResponse = new ChargeMasterResponse();
            if (_chargeMasterRequest.CHARGE_ID == 0)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.invalidParameterValue;
                chargeMasterResponse.status.message = "invalid charge id";
                return chargeMasterResponse;
            }
            if (_chargeMasterRequest.MODIFIED_BY == string.Empty)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.invalidParameterValue;
                chargeMasterResponse.status.message = "Please enter Modified By";
                return chargeMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into charge_master_his select * from charge_master where charge_id = " + _chargeMasterRequest.CHARGE_ID + " and firm_id = " + _chargeMasterRequest.FIRM_ID + "");
                _CMD.Add("update charge_master set STATUS_ID = " + _chargeMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _chargeMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where charge_id = " + _chargeMasterRequest.CHARGE_ID + " and firm_id = " + _chargeMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    chargeMasterResponse.status.code = APIStatus.success;
                    chargeMasterResponse.status.message = "Success";
                    chargeMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    chargeMasterResponse.status.code = APIStatus.failed;
                    chargeMasterResponse.status.message = "Deletion Failed";
                    chargeMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                chargeMasterResponse.status.flag = ProcessStatus.failed;
                chargeMasterResponse.status.code = APIStatus.exception;
                chargeMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Charges/DeleteChargeMaster", _chargeMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return chargeMasterResponse;
        }
    }
}
