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
    public class RegionManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public RegionMasterResponse GetRegionData(GeneralRequest _generalRequest,int flag)
        {
            RegionMasterResponse regionMasterResponse = new RegionMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();     
          
            try
            {              
                string query = string.Empty;   
                query = "select t1.REGION_ID,t1.REGION_NAME,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from region_master t1 where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.REGION_NAME";
                
                

                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;             

                List<RegionMasterProperties> regionList = objDbConnectionHandler.GetRecords<RegionMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (regionList.Count() > 0 || statusList.Count() > 0)
                {                
                    regionMasterResponse.statusList = statusList;
                    regionMasterResponse.regionList = regionList;
                    regionMasterResponse.status.code = APIStatus.success;
                    regionMasterResponse.status.message = "Success";
                    regionMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    regionMasterResponse.status.code = APIStatus.no_Data_Found;
                    regionMasterResponse.status.message = "No Data Found";
                    regionMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.exception;
                regionMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Region/getRegions", _generalRequest.ToString(), ex.Message, null);

            }
            return regionMasterResponse;
        }       
        public RegionMasterResponse GetRegionDetails(int regionID)
        {
            RegionMasterResponse regionMasterResponse = new RegionMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select t1.area_id,case t1.area_id when - 1 then 'All' else t2.area_name end as area_name from region_Detail t1 left outer join area_master t2 on t1.area_id = t2.area_id where t1.region_id = " + regionID + " order by t2.area_name";
                List<RegionDetailProperties> regionDtlList = objDbConnectionHandler.GetRecords<RegionDetailProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (regionDtlList.Count() > 0)
                {
                    regionMasterResponse.regionDtlList = regionDtlList;
                    regionMasterResponse.status.code = APIStatus.success;
                    regionMasterResponse.status.message = "Success";
                    regionMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    regionMasterResponse.status.code = APIStatus.no_Data_Found;
                    regionMasterResponse.status.message = "No Data Found";
                    regionMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.exception;
                regionMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Region/getRegionDetails", "".ToString(), ex.Message, null);
            }
            return regionMasterResponse;
        }
        public RegionMasterResponse AddRegions(RegionMasterRequest _regionMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RegionMasterResponse regionMasterResponse = new RegionMasterResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from region_master where firm_id = " + _regionMasterRequest.FIRM_ID + " and product_id = " + _regionMasterRequest.PRODUCT_ID + " and upper(REGION_NAME)=upper('" + _regionMasterRequest.REGION_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int region_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 59 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                    int region_Dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 60 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 59 ");
                    _CMD.Add("update key_master set value = value+" + _regionMasterRequest.REGION_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 60 ");

                    _CMD.Add("insert into region_master(FIRM_ID,REGION_ID,REGION_NAME,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _regionMasterRequest.FIRM_ID + "," + region_id + ",upper('" + _regionMasterRequest.REGION_NAME + "')," + _regionMasterRequest.STATUS_ID + "," + _regionMasterRequest.PRODUCT_ID + ",'" + _regionMasterRequest.ENTERED_BY + "',sysdate)");
                    for (int count = 0; count <= _regionMasterRequest.REGION_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into region_detail(FIRM_ID,REGION_DTL_ID,REGION_ID,AREA_ID,ENTERED_BY,ENTERED_DATE)values(" + _regionMasterRequest.FIRM_ID + "," + region_Dtl_id + "," + region_id + "," + _regionMasterRequest.REGION_DETAILS[count].AREA_ID + ",'" + _regionMasterRequest.ENTERED_BY + "',sysdate)");
                        region_Dtl_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        regionMasterResponse.status.code = APIStatus.success;
                        regionMasterResponse.status.message = "Success";
                        regionMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        regionMasterResponse.status.code = APIStatus.failed;
                        regionMasterResponse.status.message = "Insertion Failed";
                        regionMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    regionMasterResponse.status.code = APIStatus.alreadyExist;
                    regionMasterResponse.status.message = "Region already exists";
                    regionMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.exception;
                regionMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Region", _regionMasterRequest.ToString(), ex.Message, null);
            }
            return regionMasterResponse;
        }
        public RegionMasterResponse UpdateRegions(RegionMasterRequest _regionMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RegionMasterResponse regionMasterResponse = new RegionMasterResponse();
            if (_regionMasterRequest.REGION_ID == 0)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.invalidParameterValue;
                regionMasterResponse.status.message = "invalid region id";
                return regionMasterResponse;
            }
            if (_regionMasterRequest.MODIFIED_BY == string.Empty)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.invalidParameterValue;
                regionMasterResponse.status.message = "Please enter Modified By";
                return regionMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from region_master where firm_id = " + _regionMasterRequest.FIRM_ID + " and product_id = " + _regionMasterRequest.PRODUCT_ID + " and upper(REGION_NAME)=upper('" + _regionMasterRequest.REGION_NAME + "') and region_id != " + _regionMasterRequest.REGION_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    int region_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 60 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("update key_master set value = value+" + _regionMasterRequest.REGION_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 60 ");

                    _CMD.Add("INSERT INTO region_masteR_his select * from region_master where region_id = " + _regionMasterRequest.REGION_ID + " and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                    _CMD.Add("insert into region_detail_his select * from region_Detail where region_id = " + _regionMasterRequest.REGION_ID + " and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                    _CMD.Add("update region_master set REGION_NAME=upper('" + _regionMasterRequest.REGION_NAME + "'),STATUS_ID = " + _regionMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _regionMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where REGION_ID = " + _regionMasterRequest.REGION_ID + " and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                    _CMD.Add("Delete from region_Detail where region_id = " + _regionMasterRequest.REGION_ID + "  and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                    for (int count = 0; count <= _regionMasterRequest.REGION_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into region_detail(FIRM_ID,REGION_DTL_ID,REGION_ID,AREA_ID,ENTERED_BY,ENTERED_DATE)values(" + _regionMasterRequest.FIRM_ID + "," + region_dtl_id + "," + _regionMasterRequest.REGION_ID + "," + _regionMasterRequest.REGION_DETAILS[count].AREA_ID + ",'" + _regionMasterRequest.ENTERED_BY + "',sysdate)");
                        region_dtl_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        regionMasterResponse.status.code = APIStatus.success;
                        regionMasterResponse.status.message = "Success";
                        regionMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        regionMasterResponse.status.code = APIStatus.failed;
                        regionMasterResponse.status.message = "Updation Failed";
                        regionMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    regionMasterResponse.status.code = APIStatus.alreadyExist;
                    regionMasterResponse.status.message = "Region already exists";
                    regionMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.exception;
                regionMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Region/UpdateRegion", _regionMasterRequest.ToString(), ex.Message, null);
            }
            return regionMasterResponse;
        }

        public RegionMasterResponse DeleteRegions(RegionMasterRequest _regionMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            RegionMasterResponse regionMasterResponse = new RegionMasterResponse();
            if (_regionMasterRequest.REGION_ID == 0)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.invalidParameterValue;
                regionMasterResponse.status.message = "invalid region id";
                return regionMasterResponse;
            }
            if (_regionMasterRequest.MODIFIED_BY == string.Empty)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.invalidParameterValue;
                regionMasterResponse.status.message = "Please enter Modified By";
                return regionMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO region_master_his select * from region_master where region_id = " + _regionMasterRequest.REGION_ID + " and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                _CMD.Add("insert into region_Detail_his select * from region_detail where region_id = " + _regionMasterRequest.REGION_ID + " and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                _CMD.Add("update region_master set STATUS_ID = " + _regionMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _regionMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where region_id = " + _regionMasterRequest.REGION_ID + " and firm_id = " + _regionMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    regionMasterResponse.status.code = APIStatus.success;
                    regionMasterResponse.status.message = "Success";
                    regionMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    regionMasterResponse.status.code = APIStatus.failed;
                    regionMasterResponse.status.message = "Deletion Failed";
                    regionMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                regionMasterResponse.status.flag = ProcessStatus.failed;
                regionMasterResponse.status.code = APIStatus.exception;
                regionMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Region/DeleteRegion", _regionMasterRequest.ToString(), ex.Message, null);
            }
            return regionMasterResponse;
        }
    }
}
