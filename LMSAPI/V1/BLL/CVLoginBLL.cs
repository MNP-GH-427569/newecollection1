using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.TokenManager;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class CVLoginBLL
    {
        public CVLoginResponse userLogin(CVLoginRequest request)
        {
            CVLoginResponse response = new CVLoginResponse();
            try
            {
                DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
                JwtTokenManager jwtToken = new JwtTokenManager();
                string token = string.Empty;
                token = jwtToken.CreateToken(request.branchID, request.employeeId);
                if (!String.IsNullOrEmpty(token))
                {
                    string strings;

                    try
                    {
                        DynamicParameters param1 = new DynamicParameters();
                        param1.Add("var_employeeid", request.employeeId.Trim(), DbType.String, ParameterDirection.Input, 500);
                        param1.Add("var_passwd", request.password, DbType.String, ParameterDirection.Input, 500);
                        param1.Add("var_branchid", request.branchID, DbType.Int32, ParameterDirection.Input, 500);
                        param1.Add("var_token", token, DbType.String, ParameterDirection.Input, 1500);
                        param1.Add("var_token_duration", 30, DbType.Int32, ParameterDirection.Input, 500);
                        param1.Add("var_signature_data", request.siganture, DbType.String, ParameterDirection.Input,500);
                        param1.Add("var_productid", request.productID, DbType.Int32, ParameterDirection.Input, 500);
                        param1.Add("error_msg", null, DbType.String, ParameterDirection.Output, 1500);
                        objDbConnectionHandler.ExecuteNonQuery("CV_ValidateEmployee", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                        strings = param1.Get<string>("error_msg").ToString(); 
                        string[] data = strings.Split('^');

                        if (Convert.ToInt64(data[1]) == 1)
                        {

                            response.loginStatus = LoginStatus.validUser;
                            response.firmID = Convert.ToInt32(data[2]);
                            response.firmName = Convert.ToString(data[3]);
                            response.employeeName = Convert.ToString(data[5]);
                            response.branchName = Convert.ToString(data[6]);
                            response.empCode = Convert.ToString(data[4]);
                            response.productID = Convert.ToInt32(request.productID);
                            response.branchID = request.branchID;
                            //	response.departId = Convert.ToString(data[7]);
                            int checkToken = 0;
                            DataTable dt = new DataTable();
                            string query = "select count(*)  from LOGIN_TOKEN_HANDLER t  where t.emp_code =  " + request.employeeId + " and t.login_branch_id =  " + request.branchID + " and t.status = 1 and endtime <= sysdate and t.product_id = " + request.productID + "";
                            checkToken = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                            if (checkToken == 1)
                            {
                                response.token = token;
                            }
                            else
                            {
                                query = "select t.token  from LOGIN_TOKEN_HANDLER t  where t.emp_code = " + request.employeeId + " and t.login_branch_id =  " + request.branchID + "  and t.status = 1 and t.product_id = " + request.productID + "";
                                object tokens = objDbConnectionHandler.ExecuteScalar<object>(query,DbConnectionHandler.SQLMode.Query, null);
                                response.token = tokens.ToString();
                            }
                            string qry = "select distinct to_char(t1.function_id)FunctionID,t2.function_name FunctionName,t2.ROUTER_LINK RouterLink,t2.HREF Href,to_char(t2.HAS_SUB_MENU) HasSubMenu,to_char(t2.PARENT_ID) ParentID,t2.Icon from role_function_details t1,function_master t2 where t1.function_id = t2.function_id and (t2.status_id = 1 or t2.status_id = 3) and t1.product_id = " + request.productID + " and t2.product_id = " + request.productID + " and t1.role_id in(select role_id from user_role_Details t3,user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + response.empCode + "')  order by t2.parent_id";
                            List<CVRoleFunctionProperties> rolefunctionList = objDbConnectionHandler.GetRecords<CVRoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                           
                            rolefunctionList = rolefunctionList.OrderBy(o => o.FunctionId).ToList();
                            response.rolefunctionList = rolefunctionList;
                            string roleqry = "select to_char(t.role_id) roleId from user_role_Details t where t.user_id=" + request.employeeId + "";
                            response.userRoles = objDbConnectionHandler.GetRecords<CVUserRoles>(roleqry, DbConnectionHandler.SQLMode.Query, null);
                            string stQry = "select state_id  from branch_master t where t.branch_id=" + request.branchID + "";
                            response.stateID = objDbConnectionHandler.ExecuteScalar<int>(stQry, DbConnectionHandler.SQLMode.Query, null);

                            response.IsDataAvailable = true;
                            response.message = "Success";

                        }
                        else if (Convert.ToInt64(data[1]) == 0)
                        {

                            response.message = Convert.ToString(data[0]);
                        }
                    }
                    catch (Exception ex)
                    {
                        response.message = "Exception :- " + ex.Message;
                    }
                }
                else
                {

                    response.message = "Failed to generate token";
                }

            }
            catch (Exception ex)
            {


            }

            return response;
        }

        public CVLoginBranchResponse getBranchList(CVLoginBranchRequest request)
        {
            CVLoginBranchResponse response = new CVLoginBranchResponse();
            List<CVLoginBranchProperties> loginProperties = new List<CVLoginBranchProperties>();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                query = "select branch_id,branch_name  from table(fn_branches(" + request.FirmID + ",'" + request.UserID + "'," + request.ProductID + ")) order by branch_name";
                loginProperties = objDbConnectionHandler.GetRecords<CVLoginBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loginProperties.Count > 0)
                {
                    response.BranchList = loginProperties;
                    response.IsDataAvailable = true;
                    response.message = "Success";
                }
                else
                {
                    response.BranchList = loginProperties;
                    response.IsDataAvailable = false;
                    response.message = "Branch not assigned";
                }
            }
            catch (Exception ex)
            {
                response.message = ex.Message;
            }        
            return response;
        }
    }
}
