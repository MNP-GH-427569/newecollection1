using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.TokenManager;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Collections.Generic;
using static GlobalValues.GlobalVariables;
using static GlobalValues.GlobalVariables.Constants;
//using APIBaseClassLibrary.V1.BLL;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using LMSAPI.V1.Models.Properties;
using System.Linq;
namespace LMSAPI.V1.BLL
{
    public class LoginManager
    {           
        /// <summary>User Login Check</summary> 
        public LoginResponse userLogin(LoginRequest request)
        {
            

            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            LoginResponse response = new LoginResponse();
            try
            {
                int login = -1;
                
                                 
                string qry = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from role_function_details t1,function_master t2 where t1.function_id = t2.function_id and (t2.status_id = 1 or t2.status_id = 3) and t1.product_id = " + request.PRODUCT_ID + " and t2.product_id = " + request.PRODUCT_ID + " and t1.role_id in(select role_id from user_role_Details t3,user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + request.employeeID + "')  order by t2.parent_id";
                List<RoleFunctionProperties> rolefunctionList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                List<RoleFunctionProperties> roletmpList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                int parentId1 = 0;
                int count;
                List<RoleFunctionProperties> list = new List<RoleFunctionProperties>();
                foreach (RoleFunctionProperties roleFunctionProperties in roletmpList)
                {
                    int parentId = roleFunctionProperties.PARENT_ID;
                    if (parentId != parentId1 && parentId != 0)
                    {
                        qry = "select distinct t2.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from function_master t2 where (t2.status_id = 1 or t2.status_id = 3) and t2.function_id = " + roleFunctionProperties.PARENT_ID + " and t2.product_id = " + request.PRODUCT_ID + "  order by t2.function_name";
                        List<RoleFunctionProperties> rolefnList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                        rolefunctionList.Add(rolefnList[0]);
                        if (Convert.ToInt32(rolefnList[0].PARENT_ID) != 0)
                        {
                            list = rolefunctionList.Where(i => i.FUNCTION_ID == Convert.ToInt32(rolefnList[0].PARENT_ID)).ToList();

                            if (list == null || list.Count() == 0)
                            {
                                qry = "select distinct t2.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from function_master t2 where (t2.status_id = 1 or t2.status_id = 3) and t2.function_id = " + rolefnList[0].PARENT_ID + " and t2.product_id = " + request.PRODUCT_ID + "  order by t2.function_name";
                                List<RoleFunctionProperties> rolefnMainList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                                rolefunctionList.Add(rolefnMainList[0]);
                                if (rolefnMainList[0].FUNCTION_ID == 5)
                                {
                                    count = 1;
                                }
                                                            
                            }
                        }
                        parentId1 = parentId;
                    }
                }
                rolefunctionList =  rolefunctionList.OrderBy(o => o.FUNCTION_ID).ToList();
                response.rolefunctionList = rolefunctionList;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
                                    
        
            }
            catch (Exception e)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
            }

            return response;
        }

    }
}
