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
    public class RoleManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public RoleResponse GetRoles(int flag,GeneralRequest _generalRequest)
        {
            RoleResponse roleResponse = new RoleResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
          
            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select role_ID,role_NAME from role_master where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by role_NAME";
                else
                {
                    query = "select t1.role_ID,t1.role_NAME,t1.role_description,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from role_master t1  where t1.firm_id = " + _generalRequest.FIRM_ID + "  and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.role_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<RoleProperties> roleList = objDbConnectionHandler.GetRecords<RoleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (roleList.Count() > 0 || statusList.Count() > 0)
                {
                    roleResponse.roleList = roleList;
                    roleResponse.statusList = statusList;
                    roleResponse.status.code = APIStatus.success;
                    roleResponse.status.message = "Success";
                    roleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleResponse.status.code = APIStatus.no_Data_Found;
                    roleResponse.status.message = "No Data Found";
                    roleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.exception;
                roleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Role/getRoles", _generalRequest.ToString(), ex.Message, null);

            }
            return roleResponse;
        }

        public RoleResponse AddRoles(RoleRequest _roleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RoleResponse roleResponse = new RoleResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from role_master where firm_id = " + _roleRequest.FIRM_ID + " and product_id = " + _roleRequest.PRODUCT_ID + " and upper(role_NAME)=upper('" + _roleRequest.ROLE_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int role_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 6 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0" , DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 6 and PRODUCT_ID=0" );
                    _CMD.Add("insert into role_master(role_ID,role_NAME,role_description,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE,firm_id)values(" + role_id + ",upper('" + _roleRequest.ROLE_NAME + "'),upper('" + _roleRequest.ROLE_DESCRIPTION + "')," + _roleRequest.STATUS_ID + "," + _roleRequest.PRODUCT_ID + ",'" + _roleRequest.ENTERED_BY + "',sysdate," + _roleRequest.FIRM_ID + ")");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        roleResponse.status.code = APIStatus.success;
                        roleResponse.status.message = "Success";
                        roleResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        roleResponse.status.code = APIStatus.failed;
                        roleResponse.status.message = "Insertion Failed";
                        roleResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    roleResponse.status.code = APIStatus.alreadyExist;
                    roleResponse.status.message = "Role already exists";
                    roleResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.exception;
                roleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Role", _roleRequest.ToString(), ex.Message, null);
            }
            return roleResponse;
        }
        public RoleResponse UpdateRoles(RoleRequest _roleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            RoleResponse roleResponse = new RoleResponse();
            if (_roleRequest.ROLE_ID == 0)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.invalidParameterValue;
                roleResponse.status.message = "invalid role id";
                return roleResponse;
            }
            if (_roleRequest.MODIFIED_BY == string.Empty)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.invalidParameterValue;
                roleResponse.status.message = "Please enter Modified By";
                return roleResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from role_master where firm_id = " + _roleRequest.FIRM_ID + " and product_id = " + _roleRequest.PRODUCT_ID + " and upper(role_NAME)=upper('" + _roleRequest.ROLE_NAME + "') and role_id != " + _roleRequest.ROLE_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO role_master_his select * from role_master where role_id = " + _roleRequest.ROLE_ID + " and firm_id = " + _roleRequest.FIRM_ID + "");
                    _CMD.Add("update role_master set ROLE_NAME=upper('" + _roleRequest.ROLE_NAME + "'),role_description = upper('" + _roleRequest.ROLE_DESCRIPTION + "'),STATUS_ID = " + _roleRequest.STATUS_ID + ",MODIFIED_BY = '" + _roleRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where role_id = " + _roleRequest.ROLE_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        roleResponse.status.code = APIStatus.success;
                        roleResponse.status.message = "Success";
                        roleResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        roleResponse.status.code = APIStatus.failed;
                        roleResponse.status.message = "Updation Failed";
                        roleResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    roleResponse.status.code = APIStatus.alreadyExist;
                    roleResponse.status.message = "Role already exists";
                    roleResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.exception;
                roleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Role/UpdateRole", _roleRequest.ToString(), ex.Message, null);
            }
            return roleResponse;
        }

        public RoleResponse DeleteRoles(RoleRequest _roleRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            RoleResponse roleResponse = new RoleResponse();
            if (_roleRequest.ROLE_ID == 0)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.invalidParameterValue;
                roleResponse.status.message = "invalid role id";
                return roleResponse;
            }
            if (_roleRequest.MODIFIED_BY == string.Empty)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.invalidParameterValue;
                roleResponse.status.message = "Please enter Modified By";
                return roleResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO role_master_his select * from role_master where role_ID = " + _roleRequest.ROLE_ID + " and firm_id = " + _roleRequest.FIRM_ID +"");
                _CMD.Add("update role_master set STATUS_ID = " + _roleRequest.STATUS_ID + ",MODIFIED_BY = '" + _roleRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where role_ID = " + _roleRequest.ROLE_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    roleResponse.status.code = APIStatus.success;
                    roleResponse.status.message = "Success";
                    roleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    roleResponse.status.code = APIStatus.failed;
                    roleResponse.status.message = "Deletion Failed";
                    roleResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                roleResponse.status.flag = ProcessStatus.failed;
                roleResponse.status.code = APIStatus.exception;
                roleResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Role/DeleteRole", _roleRequest.ToString(), ex.Message, null);
            }
            return roleResponse;
        }

    }
}
