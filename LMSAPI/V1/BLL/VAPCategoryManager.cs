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
    public class VAPCategoryManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public VAPCategoryResponse GetVAPCategoryDetails(int flag,GeneralRequest _generalRequest)
        {
            VAPCategoryResponse vAPCategoryResponse = new VAPCategoryResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                    query = "select VAP_CATEGORY_ID,VAP_CATEGORY_NAME from VAP_category_master where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by VAP_CATEGORY_NAME";
                else
                {
                    query = "select t1.VAP_CATEGORY_ID,t1.VAP_CATEGORY_NAME,t1.VAP_CATEGORY_DESCRIPTION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from VAP_Category_master t1  where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.VAP_CATEGORY_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<VAPCategoryProperties> vapCategoryList = objDbConnectionHandler.GetRecords<VAPCategoryProperties>(query, DbConnectionHandler.SQLMode.Query,null);
                if (vapCategoryList.Count() > 0 || statusList.Count() > 0)
                {
                    vAPCategoryResponse.VAPCategoryList = vapCategoryList;
                    vAPCategoryResponse.statusList = statusList;
                    vAPCategoryResponse.status.code = APIStatus.success;
                    vAPCategoryResponse.status.message = "Success";
                    vAPCategoryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    vAPCategoryResponse.status.code = APIStatus.no_Data_Found;
                    vAPCategoryResponse.status.message = "No Data Found";
                    vAPCategoryResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.exception;
                vAPCategoryResponse.status.message = "Internal Server Error";
            }
            return vAPCategoryResponse;
        }
        public VAPCategoryResponse AddVAPCategory(VAPCategoryRequest _vAPCategoryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            VAPCategoryResponse vAPCategoryResponse = new VAPCategoryResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from vap_category_master where firm_id = " + _vAPCategoryRequest.FIRM_ID + " and product_id = " + _vAPCategoryRequest.PRODUCT_ID + " and upper(VAP_CATEGORY_NAME)=upper('" + _vAPCategoryRequest.VAP_CATEGORY_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int vap_Category_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 17 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 17 ");
                    _CMD.Add("insert into vap_category_master(FIRM_ID,VAP_CATEGORY_ID,VAP_CATEGORY_NAME,VAP_CATEGORY_DESCRIPTION,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _vAPCategoryRequest.FIRM_ID + "," + vap_Category_id + ",upper('" + _vAPCategoryRequest.VAP_CATEGORY_NAME + "'),upper('" + _vAPCategoryRequest.VAP_CATEGORY_DESCRIPTION + "')," + _vAPCategoryRequest.STATUS_ID + "," + _vAPCategoryRequest.PRODUCT_ID + ",'" + _vAPCategoryRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        vAPCategoryResponse.status.code = APIStatus.success;
                        vAPCategoryResponse.status.message = "Success";
                        vAPCategoryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        vAPCategoryResponse.status.code = APIStatus.failed;
                        vAPCategoryResponse.status.message = "Insertion Failed";
                        vAPCategoryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    vAPCategoryResponse.status.code = APIStatus.alreadyExist;
                    vAPCategoryResponse.status.message = "VAP Category already exists";
                    vAPCategoryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.exception;
                vAPCategoryResponse.status.message = "Internal Server Error";
            }
            return vAPCategoryResponse;
        }
        public VAPCategoryResponse UpdateVAPCategory(VAPCategoryRequest _vAPCategoryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            VAPCategoryResponse vAPCategoryResponse = new VAPCategoryResponse();
            if (_vAPCategoryRequest.VAP_CATEGORY_ID == 0)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.invalidParameterValue;
                vAPCategoryResponse.status.message = "invalid role id";
                return vAPCategoryResponse;
            }
            if (_vAPCategoryRequest.MODIFIED_BY == string.Empty)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.invalidParameterValue;
                vAPCategoryResponse.status.message = "Please enter Modified By";
                return vAPCategoryResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from vap_category_master where firm_id = " + _vAPCategoryRequest.FIRM_ID + " and product_id = " + _vAPCategoryRequest.PRODUCT_ID + " and upper(VAP_CATEGORY_NAME)=upper('" + _vAPCategoryRequest.VAP_CATEGORY_NAME + "')  and vap_category_id != " + _vAPCategoryRequest.VAP_CATEGORY_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO vap_Category_master_his select * from vap_Category_master where vap_category_id = " + _vAPCategoryRequest.VAP_CATEGORY_ID + " and firm_id = " + _vAPCategoryRequest.FIRM_ID + "");
                    _CMD.Add("update vap_Category_master set VAP_CATEGORY_NAME=upper('" + _vAPCategoryRequest.VAP_CATEGORY_NAME + "'),VAP_CATEGORY_DESCRIPTION = upper('" + _vAPCategoryRequest.VAP_CATEGORY_DESCRIPTION + "'),STATUS_ID = " + _vAPCategoryRequest.STATUS_ID + ",PRODUCT_ID = " + _vAPCategoryRequest.PRODUCT_ID + ",MODIFIED_BY = '" + _vAPCategoryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where vap_category_id = " + _vAPCategoryRequest.VAP_CATEGORY_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        vAPCategoryResponse.status.code = APIStatus.success;
                        vAPCategoryResponse.status.message = "Success";
                        vAPCategoryResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        vAPCategoryResponse.status.code = APIStatus.failed;
                        vAPCategoryResponse.status.message = "Updation Failed";
                        vAPCategoryResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    vAPCategoryResponse.status.code = APIStatus.alreadyExist;
                    vAPCategoryResponse.status.message = "VAP Category already exists";
                    vAPCategoryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.exception;
                vAPCategoryResponse.status.message = "Internal Server Error";
            }
            return vAPCategoryResponse;
        }

        public VAPCategoryResponse DeleteVAPCategory(VAPCategoryRequest _vAPCategoryRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            VAPCategoryResponse vAPCategoryResponse = new VAPCategoryResponse();
            if (_vAPCategoryRequest.VAP_CATEGORY_ID == 0)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.invalidParameterValue;
                vAPCategoryResponse.status.message = "invalid VAP category id";
                return vAPCategoryResponse;
            }
            if (_vAPCategoryRequest.MODIFIED_BY == string.Empty)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.invalidParameterValue;
                vAPCategoryResponse.status.message = "Please enter Modified By";
                return vAPCategoryResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO vap_Category_master_his select * from vap_Category_master where vap_category_id = " + _vAPCategoryRequest.VAP_CATEGORY_ID + " and firm_id = " + _vAPCategoryRequest.FIRM_ID + "");
                _CMD.Add("update vap_Category_master set STATUS_ID = " + _vAPCategoryRequest.STATUS_ID + ",MODIFIED_BY = '" + _vAPCategoryRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where vap_category_id = " + _vAPCategoryRequest.VAP_CATEGORY_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    vAPCategoryResponse.status.code = APIStatus.success;
                    vAPCategoryResponse.status.message = "Success";
                    vAPCategoryResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    vAPCategoryResponse.status.code = APIStatus.failed;
                    vAPCategoryResponse.status.message = "Deletion Failed";
                    vAPCategoryResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                vAPCategoryResponse.status.flag = ProcessStatus.failed;
                vAPCategoryResponse.status.code = APIStatus.exception;
                vAPCategoryResponse.status.message = "Internal Server Error";
            }
            return vAPCategoryResponse;
        }
    }
}
