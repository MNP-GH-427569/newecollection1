using Dapper;
using DataAccessLibrary;
using ECOLLECTION.V1.Models.Properties;
using ECOLLECTION.V1.Models.Request;
using ECOLLECTION.V1.Models.Response;
using GlobalValues;
using LMSAPI.V1.TokenManager;
using LMSAPI.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;

using System.Collections.Generic;
using System.Data;
using System.Linq;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTION.V1.BLL
{
    public class LoginCollectionManager
    {

        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        GlobalVariables v = new GlobalVariables();

        //    public LoginCollectionResponse userLogin(LoginCollectionRequest request)
        //    {




        //        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        //        LoginCollectionResponse response = new LoginCollectionResponse();
        //        PassswordUtility objPassword = new PassswordUtility();
        //        string passwrd = string.Empty;
        //        string pwd = string.Empty;

        //        //passwrd = objPassword.DecryptPassword(request.password);
        //        //pwd = objPassword.Encrypt(passwrd);
        //        pwd = objPassword.Encrypt(request.password);
        //        try
        //        {
        //            int login = -1;
        //            switch (request.formMode)
        //            {
        //                case LoginFormMode.Login:
        //                    {


        //                        JwtTokenManager jwtToken = new JwtTokenManager();
        //                        string token = string.Empty;
        //                        token = jwtToken.CreateToken(request.branchID, request.employeeID);
        //                        if (!String.IsNullOrEmpty(token))
        //                        {
        //                            string strings;
        //                            objDbConnectionHandler = new DbConnectionHandler();
        //                            DynamicParameters param1 = new DynamicParameters();
        //                            try
        //                            {
        //                                param1.Add("var_employeeid", request.employeeID, DbType.String, ParameterDirection.Input, 500);
        //                                param1.Add("var_passwd", pwd, DbType.String, ParameterDirection.Input, 500);
        //                                param1.Add("var_branchid", request.branchID, DbType.Int32, ParameterDirection.Input, 500);
        //                                param1.Add("var_token", token, DbType.String, ParameterDirection.Input, 1500);
        //                                param1.Add("var_token_duration", (int)Durations.Token, DbType.Int32, ParameterDirection.Input, 500);
        //                                param1.Add("var_signature_data", request.siganture, DbType.String, ParameterDirection.Input, 500);
        //                                param1.Add("var_productid", request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 500);
        //                                param1.Add("error_msg", null, DbType.String, ParameterDirection.Output, 1500);
        //                                objDbConnectionHandler.ExecuteNonQuery("LMS_proc_ValidateEmployee", DbConnectionHandler.SQLMode.StoredProcedure, param1);
        //                                strings = param1.Get<string>("error_msg").ToString();
        //                                string[] data = strings.Split('^');
        //                                if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Success)
        //                                {

        //                                    response.loginStatus = LoginStatus.validUser;
        //                                    response.firmID = Convert.ToInt32(data[2]);
        //                                    response.firmName = Convert.ToString(data[3]);
        //                                    response.employeeName = Convert.ToString(data[5]);
        //                                    response.branchName = Convert.ToString(data[6]);
        //                                    response.empCode = Convert.ToString(data[4]);
        //                                    response.productID = Convert.ToInt32(request.PRODUCT_ID);
        //                                    response.branchID = request.branchID;
        //                                    int checkToken = 0;
        //                                    DataTable dt = new DataTable();
        //                                    checkToken = objDbConnectionHandler.GetRecord<Int32>("select count(*)  from LOGIN_TOKEN_HANDLER t  where t.emp_code =  '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + " and t.status = 1 and endtime <= sysdate and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
        //                                    if (checkToken == 1)
        //                                    {
        //                                        response.token = token;
        //                                    }
        //                                    else
        //                                    {
        //                                        string tokens = objDbConnectionHandler.GetRecord<string>("select t.token  from LOGIN_TOKEN_HANDLER t  where t.emp_code = '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + "  and t.status = 1 and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
        //                                        response.token = tokens;
        //                                    }

        //                                    /*string qry = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from role_function_details t1,function_master t2 where t1.function_id = t2.function_id and (t2.status_id = 1 or t2.status_id = 3) and t1.product_id = " + request.PRODUCT_ID + " and t2.product_id = " + request.PRODUCT_ID + " and t1.role_id in(select role_id from user_role_Details t3,user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + response.empCode + "')  order by t2.parent_id";
        //                                    List<LoginCollectionProperties> rolefunctionList = objDbConnectionHandler.GetRecords<LoginCollectionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
        //                                    List<LoginCollectionProperties> roletmpList = objDbConnectionHandler.GetRecords<LoginCollectionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
        //                                    int parentId1 = 0;
        //                                   int count;
        //                                    List<LoginCollectionProperties> list = new List<LoginCollectionProperties>();
        //                                    foreach (LoginCollectionProperties roleFunctionProperties in roletmpList)
        //                                    {
        //                                        int parentId = roleFunctionProperties.PARENT_ID;
        //                                        if (parentId != parentId1 && parentId != 0)
        //                                        {
        //                                            qry = "select distinct t2.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from function_master t2 where (t2.status_id = 1 or t2.status_id = 3) and t2.function_id = " + roleFunctionProperties.PARENT_ID + " and t2.product_id = " + request.PRODUCT_ID + "  order by t2.function_name";
        //                                            List<LoginCollectionProperties> rolefnList = objDbConnectionHandler.GetRecords<LoginCollectionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
        //                                            rolefunctionList.Add(rolefnList[0]);
        //                                            if (Convert.ToInt32(rolefnList[0].PARENT_ID) != 0)
        //                                            {
        //                                                list = rolefunctionList.Where(i => i.FUNCTION_ID == Convert.ToInt32(rolefnList[0].PARENT_ID)).ToList();

        //                                                if (list == null || list.Count() == 0)
        //                                                {
        //                                                    qry = "select distinct t2.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from function_master t2 where (t2.status_id = 1 or t2.status_id = 3) and t2.function_id = " + rolefnList[0].PARENT_ID + " and t2.product_id = " + request.PRODUCT_ID + "  order by t2.function_name";
        //                                                    List<LoginCollectionProperties> rolefnMainList = objDbConnectionHandler.GetRecords<LoginCollectionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
        //                                                    rolefunctionList.Add(rolefnMainList[0]);
        //                                                    if (rolefnMainList[0].FUNCTION_ID == 5)
        //                                                    {
        //                                                        count = 1;
        //                                                    }

        //                                                }
        //                                            }
        //                                            parentId1 = parentId;
        //                                        }
        //                                    }
        //                                    rolefunctionList = rolefunctionList.OrderBy(o => o.FUNCTION_ID).ToList();
        //                                    response.logincollectionList = rolefunctionList;*/
        //                                    response.status.code = APIStatus.success;
        //                                    response.status.message = "Success";
        //                                    response.status.flag = ProcessStatus.success;
        //                                }
        //                                else if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Failed)
        //                                {
        //                                    response.status.code = APIStatus.failed;
        //                                    response.status.message = Convert.ToString(data[0]);
        //                                    response.loginStatus = LoginStatus.inValidUser;
        //                                    response.status.flag = ProcessStatus.success;
        //                                }
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                response.status.flag = ProcessStatus.failed;
        //                                response.status.code = APIStatus.exception;
        //                                response.status.message = "Internal Server Error";
        //                                string error = objDbConnectionHandler.InsertErrorLog("Login", request.ToString(), ex.Message, null);

        //                            }
        //                        }
        //                        else
        //                        {
        //                            response.status.flag = ProcessStatus.failed;
        //                            response.status.code = APIStatus.faileTOGenerateToken;
        //                            response.status.message = "Failed to generate token";
        //                        }

        //                        break;
        //                    }
        //            }


        //        }
        //        catch (Exception ex)
        //        {
        //            response.status.flag = ProcessStatus.failed;
        //            response.status.code = APIStatus.exception;
        //            response.status.message = "Internal Server Error";

        //        }

        //        return response;
        //    }
        //}


        public LoginCollectionResponse userLogin(LoginCollectionRequest request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            LoginCollectionResponse response = new LoginCollectionResponse();
            PassswordUtility objPassword = new PassswordUtility();
            string passwrd = string.Empty;
            string pwd = string.Empty;

            //passwrd = objPassword.DecryptPassword(request.password);
            //pwd = objPassword.Encrypt(passwrd);
            pwd = objPassword.Encrypt(request.password);

            try
            {
                int login = -1;
                switch (request.formMode)
                {
                    case LoginFormMode.Login:
                        {
                            JwtTokenManager jwtToken = new JwtTokenManager();
                            string token = jwtToken.CreateToken(request.branchID, request.employeeID);

                            if (string.IsNullOrEmpty(token))
                            {
                                response.status.flag = ProcessStatus.failed;
                                response.status.code = APIStatus.faileTOGenerateToken;
                                response.status.message = "Failed to generate token";
                                break;
                            }

                            objDbConnectionHandler = new DbConnectionHandler();
                            DynamicParameters param1 = new DynamicParameters();

                            try
                            {
                                string countQuery = "select count(*) from tbl_signature t where t.ip = :Signature";
                                DynamicParameters countParameters = new DynamicParameters();
                                countParameters.Add("Signature", request.siganture, DbType.String, ParameterDirection.Input, 500);
                                int count = objDbConnectionHandler.GetRecord<int>(countQuery, DbConnectionHandler.SQLMode.Query, countParameters);

                                if (count > 0)
                                {
                                    response.status.flag = ProcessStatus.success;
                                    response.status.code = APIStatus.success;
                                    response.status.message = "Success";
                                }
                                else
                                {
                                    response.status.flag = ProcessStatus.failed;
                                    response.status.code = APIStatus.failed;
                                    response.status.message = "Forbidden";
                                    
                                    break;

                                }
                                

                                param1.Add("var_employeeid", request.employeeID, DbType.String, ParameterDirection.Input, 500);
                                param1.Add("var_passwd", pwd, DbType.String, ParameterDirection.Input, 500);
                                param1.Add("var_branchid", request.branchID, DbType.Int32, ParameterDirection.Input, 500);
                                param1.Add("var_token", token, DbType.String, ParameterDirection.Input, 1500);
                                param1.Add("var_token_duration", (int)Durations.Token, DbType.Int32, ParameterDirection.Input, 500);
                                param1.Add("var_signature_data", request.siganture, DbType.String, ParameterDirection.Input, 500);
                                param1.Add("var_productid", request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 500);
                                param1.Add("error_msg", null, DbType.String, ParameterDirection.Output, 1500);
                                objDbConnectionHandler.ExecuteNonQuery("LMS_proc_ValidateEmployee", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                                string strings = param1.Get<string>("error_msg").ToString();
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

                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
            }

            return response;
        }


    }
}
