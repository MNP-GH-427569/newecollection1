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
    public class RoleFunctionManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public RoleFunctionResponse GetRoleFunctions(GeneralRequest _generalRequest)
        {
            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();            
            try
            {
                string query = string.Empty;
               
                query = "select distinct t1.role_ID,t2.role_NAME from role_function_Details t1,role_master t2  where t1.role_id = t2.role_id and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "  order by t2.role_NAME";

                RoleManager roleManager = new RoleManager();
                List<RoleProperties> roleList = roleManager.GetRoles(1, _generalRequest).roleList;

                // string qry = "select t1.form_id as function_id,t1.form_name as form_name,t1.main_menu as main_menu from user_Controls t1 where (t1.status_id = 1 or t1.status_id = 3) order by form_name";
                string qry = "select t1.function_id,t1.function_name from function_master t1 where has_sub_menu = 0 and (t1.status_id = 1 or t1.status_id = 3) and FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by function_name";
                List<FunctionProperties>functionList = objDbConnectionHandler.GetRecords<FunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                commonMasterRequest.PRODUCT_ID = _generalRequest.PRODUCT_ID;
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                
                List<RoleProperties> roleFnList = objDbConnectionHandler.GetRecords<RoleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (roleList.Count() > 0 || statusList.Count() > 0)
                {
                    roleFunctionResponse.roleList = roleList;
                    roleFunctionResponse.functionList = functionList;
                    roleFunctionResponse.roleFnList = roleFnList;
                    roleFunctionResponse.statusList = statusList;
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.no_Data_Found;
                    roleFunctionResponse.status.message = "No Data Found";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping/getRoleFunctions", _generalRequest.ToString(), ex.Message, null);

            }
            return roleFunctionResponse;
        }
        public RoleFunctionResponse GetMenuDetails(int role_id,GeneralRequest generalRequest)
        {
            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string query = string.Empty;

                query = "select t1.FUNCTION_ID,t2.function_name from role_function_Details t1,function_master t2  where t1.function_id = t2.function_id and t1.role_id = " + role_id + " and t1.firm_id = " + generalRequest.FIRM_ID + " and t1.product_id = " + generalRequest.PRODUCT_ID + "and t2.firm_id = " + generalRequest.FIRM_ID + " and t2.product_id = " + generalRequest.PRODUCT_ID + " and t2.status_id in(1,3) order by t2.function_name";               
                List<FunctionProperties> functionList = objDbConnectionHandler.GetRecords<FunctionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (functionList.Count() > 0)
                {              
                    roleFunctionResponse.functionList = functionList; 
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.no_Data_Found;
                    roleFunctionResponse.status.message = "No Data Found";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping/getMenuDetails", generalRequest.ToString(), ex.Message, null);
            }
            return roleFunctionResponse;
        }

        public RoleFunctionResponse AddRoleFunctions(RoleFunctionRequest _roleFunctionRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            try
            {
                int function_role_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 47 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+" + _roleFunctionRequest.FUNCTION_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 47 and PRODUCT_ID=0");

                for (int count = 0; count <= _roleFunctionRequest.FUNCTION_DETAILS.Count() - 1; count++)
                {
                    _CMD.Add("insert into ROLE_FUNCTION_DETAILS(FIRM_ID,FUNCTION_ROLE_ID,FUNCTION_ID,ROLE_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE,PRODUCT_ID)values(" + _roleFunctionRequest.FIRM_ID + "," + function_role_id + "," + _roleFunctionRequest.FUNCTION_DETAILS[count].FUNCTION_ID + "," + _roleFunctionRequest.ROLE_ID + "," + _roleFunctionRequest.STATUS_ID + ",'" + _roleFunctionRequest.ENTERED_BY + "',sysdate," + _roleFunctionRequest.PRODUCT_ID + ")");
                    function_role_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.failed;
                    roleFunctionResponse.status.message = "Insertion Failed";
                    roleFunctionResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping", _roleFunctionRequest.ToString(), ex.Message, null);
            }
            return roleFunctionResponse;
        }
        public RoleFunctionResponse UpdateRoleFunctions(RoleFunctionRequest _roleFunctionRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            if (_roleFunctionRequest.ROLE_ID == 0)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.invalidParameterValue;
                roleFunctionResponse.status.message = "invalid role id";
                return roleFunctionResponse;
            }
            if (_roleFunctionRequest.MODIFIED_BY == string.Empty)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.invalidParameterValue;
                roleFunctionResponse.status.message = "Please enter Modified By";
                return roleFunctionResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int function_role_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 47 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                _CMD.Add("INSERT INTO ROLE_FUNCTION_DETAILS_HIS select * from ROLE_FUNCTION_DETAILS where role_id = " + _roleFunctionRequest.ROLE_ID + " AND PRODUCT_ID = " + _roleFunctionRequest.PRODUCT_ID + "");
                _CMD.Add("Delete from ROLE_FUNCTION_DETAILS where role_id = " + _roleFunctionRequest.ROLE_ID + " AND PRODUCT_ID = " + _roleFunctionRequest.PRODUCT_ID + "");
                _CMD.Add("update key_master set value = value+" + _roleFunctionRequest.FUNCTION_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 47  ");

                for (int count = 0; count <= _roleFunctionRequest.FUNCTION_DETAILS.Count() - 1; count++)
                {
                    _CMD.Add("insert into ROLE_FUNCTION_DETAILS(FIRM_ID,FUNCTION_ROLE_ID,FUNCTION_ID,ROLE_ID,STATUS_ID,MODIFIED_BY,MODIFIED_DATE,PRODUCT_ID)values(" + _roleFunctionRequest.FIRM_ID + "," + function_role_id + "," + _roleFunctionRequest.FUNCTION_DETAILS[count].FUNCTION_ID + "," + _roleFunctionRequest.ROLE_ID + "," + _roleFunctionRequest.STATUS_ID + ",'" + _roleFunctionRequest.MODIFIED_BY + "',sysdate," + _roleFunctionRequest.PRODUCT_ID + ")");
                    function_role_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.failed;
                    roleFunctionResponse.status.message = "Updation Failed";
                    roleFunctionResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping/UpdateRoleMenuMapping", _roleFunctionRequest.ToString(), ex.Message, null);
            }
            return roleFunctionResponse;
        }

        public RoleFunctionResponse DeleteRoleFunctions(RoleFunctionRequest _roleFunctionRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            if (_roleFunctionRequest.ROLE_ID == 0)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.invalidParameterValue;
                roleFunctionResponse.status.message = "invalid role id";
                return roleFunctionResponse;
            }
            if (_roleFunctionRequest.MODIFIED_BY == string.Empty)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.invalidParameterValue;
                roleFunctionResponse.status.message = "Please enter Modified By";
                return roleFunctionResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO ROLE_FUNCTION_DETAILS_HIS select * from ROLE_FUNCTION_DETAILS where role_id = " + _roleFunctionRequest.ROLE_ID + " AND PRODUCT_ID = " + _roleFunctionRequest.PRODUCT_ID + "");
                _CMD.Add("update ROLE_FUNCTION_DETAILS set status_id = " + _roleFunctionRequest.STATUS_ID + ",MODIFIED_BY = '" + _roleFunctionRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where role_id = " + _roleFunctionRequest.ROLE_ID + " AND PRODUCT_ID = " + _roleFunctionRequest.PRODUCT_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.failed;
                    roleFunctionResponse.status.message = "Deletion Failed";
                    roleFunctionResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping/DeleteRoleMenuMapping", _roleFunctionRequest.ToString(), ex.Message, null);
            }
            return roleFunctionResponse;
        }

        public RoleFunctionResponse GetTabDetails(TabControlRequest tab)
        {
            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select * from tab_master tm where tm.product_id='" + tab.PRODUCT_ID + "' and tm.firm_id='" + tab.FIRM_ID + "' and tm.status_id=1 order by tm.tab_id";
                List<TabProperties> tabdtlList = objDbConnectionHandler.GetRecords<TabProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (tabdtlList.Count() > 0)
                {
                    roleFunctionResponse.tabList = tabdtlList;
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.no_Data_Found;
                    roleFunctionResponse.status.message = "No Data Found";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping/getTabDetails", tab.ToString(), ex.Message, null);
            }
            return roleFunctionResponse;
        }
        public RoleFunctionResponse GetReportSectionDetails(ReportSectionRequest tab)
        {
            RoleFunctionResponse roleFunctionResponse = new RoleFunctionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select * from camreport_master tm where tm.product_id ='" + tab.PRODUCT_ID + "' and tm.firm_id='" + tab.FIRM_ID + "' and tm.status_id=1 order by tm.section_id";
                List<ReportSectionProperties> rptdtlList = objDbConnectionHandler.GetRecords<ReportSectionProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (rptdtlList.Count() > 0)
                {
                    roleFunctionResponse.sectionList = rptdtlList;
                    roleFunctionResponse.status.code = APIStatus.success;
                    roleFunctionResponse.status.message = "Success";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleFunctionResponse.status.code = APIStatus.no_Data_Found;
                    roleFunctionResponse.status.message = "No Data Found";
                    roleFunctionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roleFunctionResponse.status.flag = ProcessStatus.failed;
                roleFunctionResponse.status.code = APIStatus.exception;
                roleFunctionResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RoleMenuMapping/getReportSectionDetails", tab.ToString(), ex.Message, null);
            }
            return roleFunctionResponse;
        }
    }
}
