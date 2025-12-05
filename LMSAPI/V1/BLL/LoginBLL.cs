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
using LMSAPI.V1.Utilities;

namespace LMSAPI.V1.BLL
{
    public class LoginBLL
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        /// <summary>User Login Check</summary> 
        public LoginResponse userLogin(LoginRequest request)
        {
            /*
             
             1. Validate user with the given user credentials and Log the validate process (Failed or Succes)
                If the user (username only) is failed to login for 5 times, then lock that particular user 
             2. Is the user is valid then check whether the Second factor is enabled or not
             3. If the User is not validated then return negative msg to the client
             4. If second factor is enabled then Generate the OTP and save to the DB, include OTP duration and expiration after min period (ex: Max 5 mint)
             5. Else generate the token and update the login key in the Log table and send to the client
             6. 
             
             */

            //----------------------------------
            //string sql = "update  employee_master set  password=:psd   where emp_code=" + request.employeeID + "";
            //byte[] hashedDataBytes1;
            //hashedDataBytes1 = employee.getEdata(request.employeeID.ToString(), request.password);

            //OracleParameter[] parm_coll1 = new OracleParameter[1];
            //parm_coll1[0] = new OracleParameter("psd", OracleDbType.Raw);
            //parm_coll1[0].Value = hashedDataBytes1;
            //parm_coll1[0].Direction = ParameterDirection.Input;
            //int val = helper.ExecuteNonQuery(sql, parm_coll1);
            //-----------------------------------

            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            LoginResponse response = new LoginResponse();
            PassswordUtility objPassword = new PassswordUtility();
            string passwrd = string.Empty;
            string pwd = string.Empty;

            passwrd = objPassword.DecryptPassword(request.password);
            pwd = objPassword.Encrypt(passwrd);
            //passwrd = request.password;
            try
            {
                int login = -1;
                switch (request.formMode)
                {
                    case LoginFormMode.Login:
                        {

                            //int branchID = objDbConnectionHandler.GetRecord<Int32>("select branch_id from user_master where emp_code = '" + request.employeeID + "' and password = '" + request.password + "' and status_id = 1", DbConnectionHandler.SQLMode.Query, null);
                            //if (branchID != 0)
                            //{
                                //request.branchID = branchID;
                                JwtTokenManager jwtToken = new JwtTokenManager();
                                string token = string.Empty;
                                token = jwtToken.CreateToken(request.branchID, request.employeeID);
                                if (!String.IsNullOrEmpty(token))
                                {
                                    string strings;
                                    objDbConnectionHandler = new DbConnectionHandler();
                                    DynamicParameters param1 = new DynamicParameters();
                                    try
                                    {
                                        param1.Add("var_employeeid", request.employeeID, DbType.String, ParameterDirection.Input, 500);
                                        param1.Add("var_passwd", pwd, DbType.String, ParameterDirection.Input, 500);                                     
                                        param1.Add("var_branchid", request.branchID, DbType.Int32, ParameterDirection.Input, 500);
                                        param1.Add("var_token", token, DbType.String, ParameterDirection.Input, 1500);
                                        param1.Add("var_token_duration", (int)Durations.Token, DbType.Int32, ParameterDirection.Input, 500);
                                        param1.Add("var_signature_data", request.siganture, DbType.String, ParameterDirection.Input, 500);
                                        param1.Add("var_productid", request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 500);
                                     //   param1.Add("var_firmid", request.firmID, DbType.Int32, ParameterDirection.Input, 500);
                                        param1.Add("error_msg", null, DbType.String, ParameterDirection.Output, 1500);                                       
                                        objDbConnectionHandler.ExecuteNonQuery("LMS_proc_ValidateEmployee", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                                        strings = param1.Get<string>("error_msg").ToString();
                                        string[] data = strings.Split('^');
                                        if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Success)
                                        {
                                            
                                            response.loginStatus = LoginStatus.validUser;
                                            response.firmID = Convert.ToInt32(data[2]);
                                            response.firmName = Convert.ToString(data[3]);                                               
                                            response.employeeName = Convert.ToString(data[5]);                                           
                                            response.branchName = Convert.ToString(data[6]);
                                            response.empCode = Convert.ToString(data[4]);
                                            response.productID = Convert.ToInt32(request.PRODUCT_ID);
                                            response.branchID = request.branchID;
                                            int checkToken = 0;
                                            DataTable dt = new DataTable();
                                            checkToken = objDbConnectionHandler.GetRecord<Int32>("select count(*)  from LOGIN_TOKEN_HANDLER t  where t.emp_code =  '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + " and t.status = 1 and endtime <= sysdate and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);                                                                                           
                                            if (checkToken == 1)
                                            {
                                                response.token = token;
                                            }
                                            else
                                            {
                                                string tokens = objDbConnectionHandler.GetRecord<string>("select t.token  from LOGIN_TOKEN_HANDLER t  where t.emp_code = '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + "  and t.status = 1 and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                                                response.token = tokens;
                                            }
                                            
                                            string qry = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from role_function_details t1,function_master t2 where t1.function_id = t2.function_id and (t2.status_id = 1 or t2.status_id = 3) and t1.product_id = " + request.PRODUCT_ID + " and t2.product_id = " + request.PRODUCT_ID + " and t1.role_id in(select role_id from user_role_Details t3,user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + response.empCode + "')  order by t2.parent_id";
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
                                        else if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Failed)
                                        {
                                            response.status.code = APIStatus.failed;
                                            response.status.message = Convert.ToString(data[0]);
                                            response.loginStatus = LoginStatus.inValidUser;
                                            response.status.flag = ProcessStatus.success;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        response.status.flag = ProcessStatus.failed;
                                        response.status.code = APIStatus.exception;
                                        response.status.message = "Internal Server Error";
                                    string error = objDbConnectionHandler.InsertErrorLog("Login", request.ToString(), ex.Message, null);

                                }
                            }
                                else
                                {
                                    response.status.flag = ProcessStatus.failed;
                                    response.status.code = APIStatus.faileTOGenerateToken;
                                    response.status.message = "Failed to generate token";
                                }
                            //}
                            //else
                            //{
                            //    response.status.flag = ProcessStatus.failed;
                            //    response.status.code = APIStatus.no_Data_Found;
                            //    response.status.message = "Invalid username/password";

                            //}
                            break;
                        }                   
                }


            }
            catch (Exception e)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                
            }

            return response;
        }

        public LoginResponse userLoginNew(LoginRequest request)
        {
            /*
             
             1. Validate user with the given user credentials and Log the validate process (Failed or Succes)
                If the user (username only) is failed to login for 5 times, then lock that particular user 
             2. Is the user is valid then check whether the Second factor is enabled or not
             3. If the User is not validated then return negative msg to the client
             4. If second factor is enabled then Generate the OTP and save to the DB, include OTP duration and expiration after min period (ex: Max 5 mint)
             5. Else generate the token and update the login key in the Log table and send to the client
             6. 
             
             */

            //----------------------------------
            //string sql = "update  employee_master set  password=:psd   where emp_code=" + request.employeeID + "";
            //byte[] hashedDataBytes1;
            //hashedDataBytes1 = employee.getEdata(request.employeeID.ToString(), request.password);

            //OracleParameter[] parm_coll1 = new OracleParameter[1];
            //parm_coll1[0] = new OracleParameter("psd", OracleDbType.Raw);
            //parm_coll1[0].Value = hashedDataBytes1;
            //parm_coll1[0].Direction = ParameterDirection.Input;
            //int val = helper.ExecuteNonQuery(sql, parm_coll1);
            //-----------------------------------

            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            LoginResponse response = new LoginResponse();
            try
            {
                int login = -1;
                switch (request.formMode)
                {
                    case LoginFormMode.Login:
                        {

                            //int branchID = objDbConnectionHandler.GetRecord<Int32>("select branch_id from user_master where emp_code = '" + request.employeeID + "' and password = '" + request.password + "' and status_id = 1", DbConnectionHandler.SQLMode.Query, null);
                            //if (branchID != 0)
                            //{
                            //request.branchID = branchID;
                            JwtTokenManager jwtToken = new JwtTokenManager();
                            string token = string.Empty;
                            token = jwtToken.CreateToken(request.branchID, request.employeeID);
                            if (!String.IsNullOrEmpty(token))
                            {
                                string strings;
                                objDbConnectionHandler = new DbConnectionHandler();
                                DynamicParameters param1 = new DynamicParameters();
                                try
                                {
                                    param1.Add("var_employeeid", request.employeeID, DbType.String, ParameterDirection.Input, 500);
                                    param1.Add("var_passwd", request.password, DbType.String, ParameterDirection.Input, 500);
                                    param1.Add("var_branchid", request.branchID, DbType.Int32, ParameterDirection.Input, 500);
                                    param1.Add("var_token", token, DbType.String, ParameterDirection.Input, 1500);
                                    param1.Add("var_token_duration", (int)Durations.Token, DbType.Int32, ParameterDirection.Input, 500);
                                    param1.Add("var_signature_data", request.siganture, DbType.String, ParameterDirection.Input, 500);
                                    param1.Add("var_productid", request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 500);
                                    //   param1.Add("var_firmid", request.firmID, DbType.Int32, ParameterDirection.Input, 500);
                                    param1.Add("error_msg", null, DbType.String, ParameterDirection.Output, 1500);
                                    objDbConnectionHandler.ExecuteNonQuery("LMS_proc_ValidateEmployee", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                                    strings = param1.Get<string>("error_msg").ToString();
                                    string[] data = strings.Split('^');
                                    if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Success)
                                    {

                                        response.loginStatus = LoginStatus.validUser;
                                        response.firmID = Convert.ToInt32(data[2]);
                                        response.firmName = Convert.ToString(data[3]);
                                        response.employeeName = Convert.ToString(data[5]);
                                        response.branchName = Convert.ToString(data[6]);
                                        response.empCode = Convert.ToString(data[4]);
                                        response.productID = Convert.ToInt32(request.PRODUCT_ID);
                                        response.branchID = request.branchID;
                                        int checkToken = 0;
                                        DataTable dt = new DataTable();
                                        checkToken = objDbConnectionHandler.GetRecord<Int32>("select count(*)  from LOGIN_TOKEN_HANDLER t  where t.emp_code =  '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + " and t.status = 1 and endtime <= sysdate and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                                        if (checkToken == 1)
                                        {
                                            response.token = token;
                                        }
                                        else
                                        {
                                            string tokens = objDbConnectionHandler.GetRecord<string>("select t.token  from LOGIN_TOKEN_HANDLER t  where t.emp_code = '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + "  and t.status = 1 and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                                            response.token = tokens;
                                        }

                                        string qry = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from role_function_details t1,function_master t2 where t1.function_id = t2.function_id and (t2.status_id = 1 or t2.status_id = 3) and t1.product_id = " + request.PRODUCT_ID + " and t2.product_id = " + request.PRODUCT_ID + " and t1.role_id in(select role_id from user_role_Details t3,user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + response.empCode + "')  order by t2.parent_id";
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
                                        rolefunctionList = rolefunctionList.OrderBy(o => o.FUNCTION_ID).ToList();
                                        response.rolefunctionList = rolefunctionList;
                                        response.status.code = APIStatus.success;
                                        response.status.message = "Success";
                                        response.status.flag = ProcessStatus.success;
                                    }
                                    else if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Failed)
                                    {
                                        response.status.code = APIStatus.failed;
                                        response.status.message = Convert.ToString(data[0]);
                                        response.loginStatus = LoginStatus.inValidUser;
                                        response.status.flag = ProcessStatus.success;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    response.status.flag = ProcessStatus.failed;
                                    response.status.code = APIStatus.exception;
                                    response.status.message = "Internal Server Error";
                                     
                                }
                            }
                            else
                            {
                                response.status.flag = ProcessStatus.failed;
                                response.status.code = APIStatus.faileTOGenerateToken;
                                response.status.message = "Failed to generate token";
                            }
                            //}
                            //else
                            //{
                            //    response.status.flag = ProcessStatus.failed;
                            //    response.status.code = APIStatus.no_Data_Found;
                            //    response.status.message = "Invalid username/password";

                            //}
                            break;
                        }
                }


            }
            catch (Exception e)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("LoginNew", request.ToString(), e.Message, null);


            }

            return response;
        }


        /// <Created></Created>
        /// <summary>User Logout</summary> 
        public LogoutResponse userLogout(LogoutRequest logoutRequest)
        {
            LogoutResponse logoutResponse = new LogoutResponse();
            try
            {
                DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
                List<string> _CMD = new List<string>();
                _CMD.Clear();                
                _CMD.Add("update LOGIN_TOKEN_HANDLER set status = " + TokenStatus.manualExpired + " where emp_code = '" + logoutRequest.employeeID + "' and token = '" + logoutRequest.token + "' and status = " + TokenStatus.open + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    logoutResponse.status.code = APIStatus.success;
                    logoutResponse.status.message = "Success";
                    logoutResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    logoutResponse.status.code = APIStatus.failed;
                    logoutResponse.status.message = "Updation Failed";
                    logoutResponse.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                logoutResponse.status.flag = ProcessStatus.failed;
                logoutResponse.status.code = APIStatus.exception;
                logoutResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Login/DeleteLogin", logoutRequest.ToString(), ex.Message, null);

            }
            return logoutResponse;
        }


    }
}
