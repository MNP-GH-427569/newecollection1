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
    public class AreaManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AreaMasterResponse GetAreaData(GeneralRequest _generalRequest,int flag)
        {
            AreaMasterResponse areaMasterResponse = new AreaMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();     
          
            try
            {              
                string query = string.Empty;  
                if (flag == 1)
                    query = "select t1.area_id,t1.area_name from area_master t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.area_name";
                else
                    query = "select t1.area_id,t1.area_name,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from area_master t1 where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.area_name";

                BranchMasterManager branchMasterManager = new BranchMasterManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<BranchMasterProperties>branchList =  branchMasterManager.GetBranches(firmRequest, 1, 0).branchList;

                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;               
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;             

                List<AreaMasterProperties> areaList = objDbConnectionHandler.GetRecords<AreaMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (areaList.Count() > 0 || statusList.Count() > 0)
                {
                    areaMasterResponse.statusList = statusList;
                    areaMasterResponse.areaList = areaList;
                    areaMasterResponse.status.code = APIStatus.success;
                    areaMasterResponse.status.message = "Success";
                    areaMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    areaMasterResponse.status.code = APIStatus.no_Data_Found;
                    areaMasterResponse.status.message = "No Data Found";
                    areaMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.exception;
                areaMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Area/getArea", _generalRequest.ToString(), ex.Message.ToString(), null);
            }
            return areaMasterResponse;
        }       
        public AreaMasterResponse GetAreaDetails(int areaID)
        {
            AreaMasterResponse areaMasterResponse = new AreaMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select t1.branch_id,case t1.branch_id when - 1 then 'All' else t2.branch_name end as branch_name from area_detail t1 left outer join branch_master t2 on t1.branch_id = t2.branch_id where t1.area_id = " + areaID + " order by t2.branch_name";
                List<AreaDetailProperties> areaDtlList = objDbConnectionHandler.GetRecords<AreaDetailProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (areaDtlList.Count() > 0)
                {
                    areaMasterResponse.areaDtlList = areaDtlList;
                    areaMasterResponse.status.code = APIStatus.success;
                    areaMasterResponse.status.message = "Success";
                    areaMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    areaMasterResponse.status.code = APIStatus.no_Data_Found;
                    areaMasterResponse.status.message = "No Data Found";
                    areaMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.exception;
                areaMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Area/getAreaDetails", areaID.ToString(), ex.Message.ToString(), null);

            }
            return areaMasterResponse;
        }
        public AreaMasterResponse AddArea(AreaMasterRequest _areaMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AreaMasterResponse areaMasterResponse = new AreaMasterResponse();           
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from area_master where firm_id = " + _areaMasterRequest.FIRM_ID + " and product_id = " + _areaMasterRequest.PRODUCT_ID + " and upper(AREA_NAME)=upper('" + _areaMasterRequest.AREA_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int area_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 61 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                    int area_Dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 62 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 61");
                    _CMD.Add("update key_master set value = value+" + _areaMasterRequest.AREA_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 62 ");

                    _CMD.Add("insert into area_master(FIRM_ID,AREA_ID,AREA_NAME,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _areaMasterRequest.FIRM_ID + "," + area_id + ",upper('" + _areaMasterRequest.AREA_NAME + "')," + _areaMasterRequest.STATUS_ID + "," + _areaMasterRequest.PRODUCT_ID + ",'" + _areaMasterRequest.ENTERED_BY + "',sysdate)");
                    for (int count = 0; count <= _areaMasterRequest.AREA_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into area_detail(FIRM_ID,AREA_DTL_ID,AREA_ID,BRANCH_ID,ENTERED_BY,ENTERED_DATE)values(" + _areaMasterRequest.FIRM_ID + "," + area_Dtl_id + "," + area_id + "," + _areaMasterRequest.AREA_DETAILS[count].BRANCH_ID + ",'" + _areaMasterRequest.ENTERED_BY + "',sysdate)");
                        area_Dtl_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        areaMasterResponse.status.code = APIStatus.success;
                        areaMasterResponse.status.message = "Success";
                        areaMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        areaMasterResponse.status.code = APIStatus.failed;
                        areaMasterResponse.status.message = "Insertion Failed";
                        areaMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    areaMasterResponse.status.code = APIStatus.alreadyExist;
                    areaMasterResponse.status.message = "Area already exists";
                    areaMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.exception;
                areaMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Area/AreaMaster", _areaMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return areaMasterResponse;
        }
        public AreaMasterResponse UpdateArea(AreaMasterRequest _areaMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AreaMasterResponse areaMasterResponse = new AreaMasterResponse();
            if (_areaMasterRequest.AREA_ID == 0)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.invalidParameterValue;
                areaMasterResponse.status.message = "invalid region id";
                return areaMasterResponse;
            }
            if (_areaMasterRequest.MODIFIED_BY == string.Empty)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.invalidParameterValue;
                areaMasterResponse.status.message = "Please enter Modified By";
                return areaMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from area_master where firm_id = " + _areaMasterRequest.FIRM_ID + " and product_id = " + _areaMasterRequest.PRODUCT_ID + " and upper(AREA_NAME)=upper('" + _areaMasterRequest.AREA_NAME + "') and area_id != " + _areaMasterRequest.AREA_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    int area_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 62 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("update key_master set value = value+" + _areaMasterRequest.AREA_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 62 ");

                    _CMD.Add("INSERT INTO area_master_his select * from area_master where area_id = " + _areaMasterRequest.AREA_ID + " and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                    _CMD.Add("insert into area_detail_his select * from area_Detail where area_id = " + _areaMasterRequest.AREA_ID + " and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                    _CMD.Add("update area_master set area_NAME=upper('" + _areaMasterRequest.AREA_NAME + "'),STATUS_ID = " + _areaMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _areaMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where AREA_ID = " + _areaMasterRequest.AREA_ID + " and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                    _CMD.Add("Delete from area_Detail where area_id = " + _areaMasterRequest.AREA_ID + "  and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                    for (int count = 0; count <= _areaMasterRequest.AREA_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into area_detail(FIRM_ID,AREA_DTL_ID,AREA_ID,BRANCH_ID,ENTERED_BY,ENTERED_DATE)values(" + _areaMasterRequest.FIRM_ID + "," + area_dtl_id + "," + _areaMasterRequest.AREA_ID + "," + _areaMasterRequest.AREA_DETAILS[count].BRANCH_ID + ",'" + _areaMasterRequest.ENTERED_BY + "',sysdate)");
                        area_dtl_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        areaMasterResponse.status.code = APIStatus.success;
                        areaMasterResponse.status.message = "Success";
                        areaMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        areaMasterResponse.status.code = APIStatus.failed;
                        areaMasterResponse.status.message = "Updation Failed";
                        areaMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    areaMasterResponse.status.code = APIStatus.alreadyExist;
                    areaMasterResponse.status.message = "Area already exists";
                    areaMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.exception;
                areaMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Area/UpdateAreaMaster", _areaMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return areaMasterResponse;
        }

        public AreaMasterResponse DeleteArea(AreaMasterRequest _areaMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            AreaMasterResponse areaMasterResponse = new AreaMasterResponse();
            if (_areaMasterRequest.AREA_ID == 0)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.invalidParameterValue;
                areaMasterResponse.status.message = "invalid area id";
                return areaMasterResponse;
            }
            if (_areaMasterRequest.MODIFIED_BY == string.Empty)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.invalidParameterValue;
                areaMasterResponse.status.message = "Please enter Modified By";
                return areaMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO area_master_his select * from area_master where area_id = " + _areaMasterRequest.AREA_ID + " and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                _CMD.Add("insert into area_Detail_his select * from area_detail where area_id = " + _areaMasterRequest.AREA_ID + " and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                _CMD.Add("update area_master set STATUS_ID = " + _areaMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _areaMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where area_id = " + _areaMasterRequest.AREA_ID + " and firm_id = " + _areaMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    areaMasterResponse.status.code = APIStatus.success;
                    areaMasterResponse.status.message = "Success";
                    areaMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    areaMasterResponse.status.code = APIStatus.failed;
                    areaMasterResponse.status.message = "Deletion Failed";
                    areaMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                areaMasterResponse.status.flag = ProcessStatus.failed;
                areaMasterResponse.status.code = APIStatus.exception;
                areaMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Area/DeleteAreaManager", _areaMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return areaMasterResponse;
        }
    }
}
