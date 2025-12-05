//using DataAccessLibrary;
//using LMSAPI.V1.Models.Request;
//using LMSAPI.V1.Models.Response;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Linq;
//using System.Threading.Tasks;

//namespace LMSAPI.V1.BLL
//{
//    public class TokenValidatorBLL
//    {
//        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
//        AppConfiguration appConfiguration = new AppConfiguration();

//        public ValidTokenResponse ValidToken(ValidTokenRequest Request)
//        {
//            bool isValidToken = false;

//            ValidTokenResponse validTokenResponse = new ValidTokenResponse();
//            try
//            {
//                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

//                if (Request.userContextObj.Contains("QCMkJV4mKg"))
//                {
//                    string[] value1 = Request.userContextObj.Split("QCMkJV4mKg");

//                    string token = value1[0] + value1[2];

//                    int toknCount = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from tbl_key_updation where token='" + token + "", DbConnectionHandler.SQLMode.Query, null);
//                    if (toknCount > 0)
//                    {
//                        string updateKey = "update tbl_key_updation t set t.key='"+value1[1]+ "', t.updtd_time=sysdate  where  token = '" + token + "'";
//                        objDbConnectionHandler.ExecuteNonQuery(updateKey, DbConnectionHandler.SQLMode.Query, null);
//                    }
//                    else
//                    {
//                        string insertKey = "insert into tbl_key_updation t values('"+token+"','" + value1[1] +"',sysdate)";
//                        objDbConnectionHandler.ExecuteNonQuery(insertKey, DbConnectionHandler.SQLMode.Query, null);
//                    }
//                    var SecurityToken = handler.ReadToken(token) as JwtSecurityToken;

//                    var jti = SecurityToken.Claims.First(claim => claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
//                    string jti1 = jti.Replace("'", "");
//                    string[] value = jti1.Split(',');

//                    TokenRequest request = new TokenRequest();
//                    request.branchID = value[0];
//                    request.employeeId = value[1];
//                    request.token = token;
//                    TokenResponse tokenResponse = ValidateToken(request);
//                    if (tokenResponse.isValidToken)
//                    {
//                        validTokenResponse.isDataAvailable = true;
//                        isValidToken = true;
//                        validTokenResponse.flag = 1;
//                        string updateTime = "update LOGIN_TOKEN_HANDLER t set t.STARTTIME=sysdate, t.endtime=sysdate + (.000694 * 30),t.TOKENUPDATETIME=sysdate + (.000694 * (30-2)) where  token = '" + request.token + "' and login_branch_id = '" + request.branchID + "' and emp_code = '" + request.employeeId + "' and  status = 1";
//                        objDbConnectionHandler.ExecuteNonQuery(updateTime, DbConnectionHandler.SQLMode.Query, null);

//                    }
//                    else if (tokenResponse.message == "Session Timeout")
//                    {
//                        validTokenResponse.flag = 2;
//                    }
//                    else
//                    {
//                        validTokenResponse.flag = 0;
//                    }
//                }
//                else
//                {
//                   var SecurityToken = handler.ReadToken(Request.userContextObj) as JwtSecurityToken;

//                    var jti = SecurityToken.Claims.First(claim => claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
//                    string jti1 = jti.Replace("'", "");
//                    string[] value = jti1.Split(',');

//                    TokenRequest request = new TokenRequest();
//                    request.branchID = value[0];
//                    request.employeeId = value[1];
//                    request.token = Request.userContextObj;
//                    TokenResponse tokenResponse = ValidateToken(request);
//                    if (tokenResponse.isValidToken)
//                    {
//                        validTokenResponse.isDataAvailable = true;
//                        isValidToken = true;
//                        validTokenResponse.flag = 1;
//                        string updateTime = "update LOGIN_TOKEN_HANDLER t set t.STARTTIME=sysdate, t.endtime=sysdate + (.000694 * 30),t.TOKENUPDATETIME=sysdate + (.000694 * (30-2)) where  token = '" + request.token + "' and login_branch_id = '" + request.branchID + "' and emp_code = '" + request.employeeId + "' and  status = 1";
//                        objDbConnectionHandler.ExecuteNonQuery(updateTime, DbConnectionHandler.SQLMode.Query, null);

//                    }
//                    else if (tokenResponse.message == "Session Timeout")
//                    {
//                        validTokenResponse.flag = 2;
//                    }
//                    else
//                    {
//                        validTokenResponse.flag = 0;
//                    }
//                }





//            }
//            catch (Exception ex)
//            {
//                isValidToken = false;
//            }
//            return validTokenResponse;
//        }

//        public TokenResponse ValidateToken(TokenRequest request)
//        {
//            TokenResponse response = new TokenResponse();
//            int _CheckTokenCount = 0;
//            int _okenCountCheck = 0;
//            while (_CheckTokenCount <= 5)
//            {
//                string _tokenCount = "select count(*)  from LOGIN_TOKEN_HANDLER t where t.token = '" + request.token + "' and t.login_branch_id = '" + request.branchID + "' and t.emp_code = '" + request.employeeId + "' and t.status = 1";
//                decimal _varTokenCount = objDbConnectionHandler.ExecuteScalar<decimal>(_tokenCount,DbConnectionHandler.SQLMode.Query,null);

//                if (_varTokenCount > 0)
//                {
//                    _okenCountCheck = 1;
//                    _CheckTokenCount = 6;

//                }
//                else
//                {
//                    _CheckTokenCount++;
//                    _okenCountCheck = 0;
//                }
//            }


//            if (_okenCountCheck == 1)
//            {
//                string tokenDataQuery = "select endtime ENDTIME,TOKENUPDATETIME TOKENUPDATETIME from LOGIN_TOKEN_HANDLER t where  t.token = '" + request.token + "' and t.login_branch_id = '" + request.branchID + "' and t.emp_code = '" + request.employeeId + "' and  t.status = 1";

//                TokenData tokenData = objDbConnectionHandler.GetRecord<TokenData>(tokenDataQuery,DbConnectionHandler.SQLMode.Query,null);
//                if (tokenData.ENDTIME <= DateTime.Now)
//                {
//                    response.message = "Session Timeout";
//                }
//                else
//                {
//                    if (DateTime.Now <= tokenData.TOKENUPDATETIME)
//                    {
//                        string updateToken = "update LOGIN_TOKEN_HANDLER t set t.endtime=sysdate + (.000694 * 30),t.TOKENUPDATETIME=sysdate + (.000694 * (30-2)) where  token = '" + request.token + "' and login_branch_id = '" + request.branchID + "' and emp_code = '" + request.employeeId + "' and  status = 1";


//                        // new OracleHelper().ExecuteNonQuery(updateToken);
//                        response.isValidToken = true;
//                    }
//                    else
//                    {
//                        response.isValidToken = false;
//                    }
//                }
//            }
//            else
//            {
//                response.isValidToken = false;
//            }

//            return response;
//        }

//        public ValidTokenResponse ValidateTokenWithEmpCode(ValidateTokenWithEmpcodeRequest request)
//        {
//            ValidTokenResponse response = new ValidTokenResponse();

//            try
//            {
//                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
//                var SecurityToken = handler.ReadToken(request.userContextObj) as JwtSecurityToken;
//                var jti = SecurityToken.Claims.First(claim => claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
//                string jti1 = jti.Replace("'", "");
//                string[] value = jti1.Split(',');
//                string branchID = value[0];
//                string employeeId = value[1];
//                if (employeeId == request.empCode)
//                {
//                    string _tokenCount = "select count(*)  from LOGIN_TOKEN_HANDLER t where t.token = '" + request.userContextObj + "'  and t.emp_code = '" + employeeId + "'  and   t.status = 1";
//                    decimal _varTokenCount = objDbConnectionHandler.ExecuteScalar<decimal>(_tokenCount,DbConnectionHandler.SQLMode.Query,null);
//                    if (_varTokenCount > 0)
//                    {
//                        //TokenRequest request1 = new TokenRequest();
//                        //request1.branchID = value[0];
//                        //request1.employeeId = value[1];
//                        //request1.token = request.userContextObj;
//                        //TokenResponse tokenResponse = ValidateToken(request1);
//                        //if (tokenResponse.isValidToken)
//                        //{
//                        response.isDataAvailable = true;
//                        response.flag = 1;
//                    }
//                    else
//                    {
//                        response.isDataAvailable = false;
//                        response.flag = 0;
//                    }


//                }
//                else
//                {
//                    response.isDataAvailable = false;
//                    response.flag = 0;
//                }
//            }
//            catch (Exception ex)
//            {

//            }

//            return response;
//        }

//        public updateTokenWhenLogoutResponse updateTokenWhenLogout(ValidateTokenWithEmpcodeRequest request)
//        {
//            updateTokenWhenLogoutResponse response = new updateTokenWhenLogoutResponse();
//            string output = JsonConvert.SerializeObject(request);

//            try
//            {


//                string _tokenCount = "update LOGIN_TOKEN_HANDLER t set t.status=0 where  t.emp_code = '" + request.empCode + "'   and   t.status = 1";

//                objDbConnectionHandler.ExecuteNonQuery(_tokenCount,DbConnectionHandler.SQLMode.Query,null);
//                response.isDataAvailable = true;
//                response.flag = 1;

//            }
//            catch (Exception ex)
//            {


//            }

//            return response;
//        }



//        public EmployeResponse GetotpemployeeData(EmployeRequest request)
//        {
//            EmployeResponse response = new EmployeResponse();
//           // EmployeeData EmployeeData = new EmployeeData();
//            if (request.type == "1")
//            {
//                string qq = "update login_token_handler t set t.status=0 where t.emp_code='" + request.employeeId + "' and t.status=1 ";
//                objDbConnectionHandler.ExecuteNonQuery(qq,DbConnectionHandler.SQLMode.Query,null);
//            }

//            string q = "select count(*) from login_token_handler t where t.emp_code='" + request.employeeId + "' and t.status=1 and sysdate between t.starttime and t.endtime";
//            decimal count = objDbConnectionHandler.ExecuteScalar<decimal>(q,DbConnectionHandler.SQLMode.Query,null);
//            if (count > 0)
//            {
//                response.concurrentCheck = 1;
//                response.concurrentCheckmsg = "User is active in another session. Do you want to continue?";
//                //return response;
//            }
//            ////string query = "select t.User_Name userName,t.user_id userId,t.mobile mobile,t.email email,to_Char(t.branch_d) branchId,bm.branch_name branchName,to_Char(t.otp_flag) otpFlag  " +
//            ////              "from HOME_USER_MASTER t ,BRANCH_MASTER bm where t.user_ID ='" + request.employeeId + "' and t.branch_d=bm.branch_id ";
//            //string query = "select t.emp_name userName, t.emp_code userId, t.contactno mobile, t.emailid email, to_Char(t.branch_id) branchId, bm.branch_name branchName from USER_MASTER t, " +
//            //    "BRANCH_MASTER bm where t.emp_code = '" + request.employeeId + "' and t.branch_id = bm.branch_id and t.product_id=13";
//            //EmployeeData = new OracleHelper().GetRecord<EmployeeData>(query);

//            //string purpose = string.Empty;
//            //string otp = string.Empty,
//            //content = string.Empty,
//            //smsOutput = string.Empty;

//            //if (EmployeeData.otpFlag == "T" && EmployeeData.userId != null)
//            //{


//            //    UtilityClass ob = new UtilityClass();

//            //    otp = ob.generateOTP();
//            //    content = $"Dear {EmployeeData.userName}, Your OTP for log in is {otp} - Manappuram Home Finance Ltd";
//            //    purpose = "otp for log in";

//            //    SmsRequest smsRequest = new SmsRequest()
//            //    {
//            //        clientID = "6",
//            //        receipientNo = EmployeeData.mobile,
//            //        message = content,
//            //        messageType = "1"
//            //    };

//            //    //SMSApiResponse sMSApiResponse = new ApiManager().InvokePostHttpClient<SMSApiResponse, SmsRequest>(smsRequest, $"{new AppConfigManager().GetCibilBaseUrl}Home_SMSAPI/api/v1/sendMessage").Item1;

//            //    //smsOutput = JsonConvert.SerializeObject(sMSApiResponse);


//            //    try
//            //    {
//            //        OracleParameter[] parm_c = new OracleParameter[9];

//            //        parm_c[0] = new OracleParameter("smsPhone", OracleDbType.Varchar2);
//            //        parm_c[0].Value = EmployeeData.mobile;
//            //        parm_c[0].Direction = ParameterDirection.Input;

//            //        parm_c[1] = new OracleParameter("s_otp", OracleDbType.Varchar2);
//            //        parm_c[1].Value = otp;
//            //        parm_c[1].Direction = ParameterDirection.Input;

//            //        parm_c[2] = new OracleParameter("content", OracleDbType.Varchar2);
//            //        parm_c[2].Value = content;
//            //        parm_c[2].Direction = ParameterDirection.Input;

//            //        parm_c[3] = new OracleParameter("smsOutput", OracleDbType.Varchar2);
//            //        parm_c[3].Value = smsOutput;
//            //        parm_c[3].Direction = ParameterDirection.Input;

//            //        parm_c[4] = new OracleParameter("ErrorStatus", OracleDbType.Decimal);
//            //        parm_c[4].Direction = ParameterDirection.Output;

//            //        parm_c[5] = new OracleParameter("msg", OracleDbType.Varchar2, 2000);
//            //        parm_c[5].Direction = ParameterDirection.Output;

//            //        parm_c[6] = new OracleParameter("choice", OracleDbType.Int16);
//            //        parm_c[6].Value = 1;
//            //        parm_c[6].Direction = ParameterDirection.Input;

//            //        parm_c[7] = new OracleParameter("purpose", OracleDbType.Varchar2, 2000);
//            //        parm_c[7].Value = purpose;
//            //        parm_c[7].Direction = ParameterDirection.Input;

//            //        parm_c[8] = new OracleParameter("purposeCode", OracleDbType.Int16);
//            //        parm_c[8].Value = 6;
//            //        parm_c[8].Direction = ParameterDirection.Input;


//            //        new OracleHelper().ExecuteNonQuery("sp_SMSOTP");


//            //        if (EmployeeData.userId != null)
//            //        {

//            //            response.IsDataAvailable = true;
//            //            response.employeeData = EmployeeData;
//            //            response.branchMasters = Get_Branch(request.employeeId);

//            //            response.errorStatus = parm_c[4].Value.ToString();
//            //            response.msg = parm_c[5].Value.ToString();
//            //        }

//            //    }
//            //    catch (Exception ex)
//            //    {


//            //    }
//            //}
//            //else
//            //{
//            //    if (EmployeeData.userId != null)
//            //    {

//            //        response.IsDataAvailable = true;
//            //        response.employeeData = EmployeeData;
//            //        response.branchMasters = Get_Branch(request.employeeId);

//            //        response.errorStatus = "1";
//            //        response.msg = "No Data Found";
//            //    }
//            //}




//            return response;

//        }

//        public EmployeResponse.BranchMasterResponsee Get_Branch(string empId)
//        {
//            EmployeResponse.BranchMasterResponsee response = new EmployeResponse.BranchMasterResponsee();
//            List<EmployeResponse.BranchMasterData> branchMasterProperties = new List<EmployeResponse.BranchMasterData>();
//            //string query = "select t.branch_Id BranchId, t.branch_name Branch from home_user_branches ub, BRANCH_MASTER t where ub.branch_id = t.branch_id and t.status_id = 1 and ub.user_id = " + empId + "";
//            string query = "select t.branch_id BranchId, t.branch_name Branch from user_master ub, BRANCH_MASTER t where ub.branch_id = t.branch_id and t.status_id = 1 and ub.emp_code = '" + empId + "'";

//            branchMasterProperties = objDbConnectionHandler.GetRecords<EmployeResponse.BranchMasterData>(query,DbConnectionHandler.SQLMode.Query,null);

//            if (branchMasterProperties.Count > 0)
//            {
//                response.isDataAvailable = true;
//                response.branchMasterProperties = branchMasterProperties;
//            }
//            return response;

//        }
//    }
//}


using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.BLL
{
    public class TokenValidatorBLL
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        AppConfiguration appConfiguration = new AppConfiguration();

        public ValidTokenResponse ValidToken(ValidTokenRequest Request)
        {
            bool isValidToken = false;

            ValidTokenResponse validTokenResponse = new ValidTokenResponse();
            try
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

                if (Request.userContextObj.Contains("QCMkJV4mKg"))
                {
                    string[] value1 = Request.userContextObj.Split("QCMkJV4mKg");

                    string token = value1[0] + value1[2];

                    //int toknCount = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from tbl_key_updation where token='" + token + "'", DbConnectionHandler.SQLMode.Query, null);
                    //if (toknCount > 0)
                    //{
                    //    string updateKey = "update tbl_key_updation t set t.key='" + value1[1] + "', t.updtd_time=sysdate  where  token = '" + token + "'";
                    //    objDbConnectionHandler.ExecuteNonQuery(updateKey, DbConnectionHandler.SQLMode.Query, null);
                    //    // validTokenResponse.message == "Session Timeout";
                    //    // validTokenResponse.flag = 2;
                    //}
                    //else
                    //{
                    //    string insertKey = "insert into tbl_key_updation t values('" + token + "','" + value1[1] + "',sysdate)";
                    //    objDbConnectionHandler.ExecuteNonQuery(insertKey, DbConnectionHandler.SQLMode.Query, null);
                    //}
                    var SecurityToken = handler.ReadToken(token) as JwtSecurityToken;

                    var jti = SecurityToken.Claims.First(claim => claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
                    string jti1 = jti.Replace("'", "");
                    string[] value = jti1.Split(',');

                    TokenRequest request = new TokenRequest();
                    request.branchID = value[0];
                    request.employeeId = value[1];
                    request.token = token;
                    TokenResponse tokenResponse = ValidateToken(request);
                    if (tokenResponse.isValidToken)
                    {
                        validTokenResponse.isDataAvailable = true;
                        isValidToken = true;
                        validTokenResponse.flag = 1;
                        string updateTime = "update LOGIN_TOKEN_HANDLER t set t.STARTTIME=sysdate, t.endtime=sysdate + (.000694 * 30),t.TOKENUPDATETIME=sysdate + (.000694 * (30-2)) where  token = '" + request.token + "' and login_branch_id = '" + request.branchID + "' and emp_code = '" + request.employeeId + "' and  status = 1";
                        objDbConnectionHandler.ExecuteNonQuery(updateTime, DbConnectionHandler.SQLMode.Query, null);

                    }
                    else if (tokenResponse.message == "Session Timeout")
                    {
                        validTokenResponse.flag = 2;
                    }
                    else
                    {
                        validTokenResponse.flag = 0;
                    }
                }
                else
                {
                    var SecurityToken = handler.ReadToken(Request.userContextObj) as JwtSecurityToken;

                    var jti = SecurityToken.Claims.First(claim => claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
                    string jti1 = jti.Replace("'", "");
                    string[] value = jti1.Split(',');

                    TokenRequest request = new TokenRequest();
                    request.branchID = value[0];
                    request.employeeId = value[1];
                    request.token = Request.userContextObj;
                    TokenResponse tokenResponse = ValidateToken(request);
                    if (tokenResponse.isValidToken)
                    {
                        validTokenResponse.isDataAvailable = true;
                        isValidToken = true;
                        validTokenResponse.flag = 1;
                        string updateTime = "update LOGIN_TOKEN_HANDLER t set t.STARTTIME=sysdate, t.endtime=sysdate + (.000694 * 30),t.TOKENUPDATETIME=sysdate + (.000694 * (30-2)) where  token = '" + request.token + "' and login_branch_id = '" + request.branchID + "' and emp_code = '" + request.employeeId + "' and  status = 1";
                        objDbConnectionHandler.ExecuteNonQuery(updateTime, DbConnectionHandler.SQLMode.Query, null);

                    }
                    else if (tokenResponse.message == "Session Timeout")
                    {
                        validTokenResponse.flag = 2;
                    }
                    else
                    {
                        validTokenResponse.flag = 0;
                    }


                }



            }
            catch (Exception ex)
            {
                isValidToken = false;
            }
            return validTokenResponse;
        }

        public TokenResponse ValidateToken(TokenRequest request)
        {
            TokenResponse response = new TokenResponse();
            int _CheckTokenCount = 0;
            int _okenCountCheck = 0;
            while (_CheckTokenCount <= 5)
            {
                string _tokenCount = "select count(*)  from LOGIN_TOKEN_HANDLER t where t.token = '" + request.token + "' and t.login_branch_id = '" + request.branchID + "' and t.emp_code = '" + request.employeeId + "' and t.status = 1";
                decimal _varTokenCount = objDbConnectionHandler.ExecuteScalar<decimal>(_tokenCount, DbConnectionHandler.SQLMode.Query, null);

                if (_varTokenCount > 0)
                {
                    _okenCountCheck = 1;
                    _CheckTokenCount = 6;

                }
                else
                {
                    _CheckTokenCount++;
                    _okenCountCheck = 0;
                }
            }


            if (_okenCountCheck == 1)
            {
                string tokenDataQuery = "select endtime ENDTIME,TOKENUPDATETIME TOKENUPDATETIME from LOGIN_TOKEN_HANDLER t where  t.token = '" + request.token + "' and t.login_branch_id = '" + request.branchID + "' and t.emp_code = '" + request.employeeId + "' and  t.status = 1";

                TokenData tokenData = objDbConnectionHandler.GetRecord<TokenData>(tokenDataQuery, DbConnectionHandler.SQLMode.Query, null);
                if (tokenData.ENDTIME <= DateTime.Now)
                {
                    response.message = "Session Timeout";
                }
                else
                {
                    if (DateTime.Now <= tokenData.TOKENUPDATETIME)
                    {
                        string updateToken = "update LOGIN_TOKEN_HANDLER t set t.endtime=sysdate + (.000694 * 30),t.TOKENUPDATETIME=sysdate + (.000694 * (30-2)) where  token = '" + request.token + "' and login_branch_id = '" + request.branchID + "' and emp_code = '" + request.employeeId + "' and  status = 1";


                        // new OracleHelper().ExecuteNonQuery(updateToken);
                        response.isValidToken = true;
                    }
                    else
                    {
                        response.isValidToken = false;
                    }
                }
            }
            else
            {
                response.isValidToken = false;
            }

            return response;
        }

        public ValidTokenResponse ValidateTokenWithEmpCode(ValidateTokenWithEmpcodeRequest request)
        {
            ValidTokenResponse response = new ValidTokenResponse();

            try
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var SecurityToken = handler.ReadToken(request.userContextObj) as JwtSecurityToken;
                var jti = SecurityToken.Claims.First(claim => claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
                string jti1 = jti.Replace("'", "");
                string[] value = jti1.Split(',');
                string branchID = value[0];
                string employeeId = value[1];
                if (employeeId == request.empCode)
                {
                    string _tokenCount = "select count(*)  from LOGIN_TOKEN_HANDLER t where t.token = '" + request.userContextObj + "'  and t.emp_code = '" + employeeId + "'  and   t.status = 1";
                    decimal _varTokenCount = objDbConnectionHandler.ExecuteScalar<decimal>(_tokenCount, DbConnectionHandler.SQLMode.Query, null);
                    if (_varTokenCount > 0)
                    {
                        //TokenRequest request1 = new TokenRequest();
                        //request1.branchID = value[0];
                        //request1.employeeId = value[1];
                        //request1.token = request.userContextObj;
                        //TokenResponse tokenResponse = ValidateToken(request1);
                        //if (tokenResponse.isValidToken)
                        //{
                        response.isDataAvailable = true;
                        response.flag = 1;
                    }
                    else
                    {
                        response.isDataAvailable = false;
                        response.flag = 0;
                    }


                }
                else
                {
                    response.isDataAvailable = false;
                    response.flag = 0;
                }
            }
            catch (Exception ex)
            {

            }

            return response;
        }

        public updateTokenWhenLogoutResponse updateTokenWhenLogout(ValidateTokenWithEmpcodeRequest request)
        {
            updateTokenWhenLogoutResponse response = new updateTokenWhenLogoutResponse();
            string output = JsonConvert.SerializeObject(request);

            try
            {


                string _tokenCount = "update LOGIN_TOKEN_HANDLER t set t.status=0 where  t.emp_code = '" + request.empCode + "'   and   t.status = 1";

                objDbConnectionHandler.ExecuteNonQuery(_tokenCount, DbConnectionHandler.SQLMode.Query, null);
                response.isDataAvailable = true;
                response.flag = 1;

            }
            catch (Exception ex)
            {


            }

            return response;
        }



        public EmployeResponse GetotpemployeeData(EmployeRequest request)
        {
            EmployeResponse response = new EmployeResponse();
            // EmployeeData EmployeeData = new EmployeeData();
            if (request.type == "1")
            {
                string qq = "update login_token_handler t set t.status=0 where t.emp_code='" + request.employeeId + "' and t.status=1 ";
                objDbConnectionHandler.ExecuteNonQuery(qq, DbConnectionHandler.SQLMode.Query, null);
            }

            string q = "select count(*) from login_token_handler t where t.emp_code='" + request.employeeId + "' and t.status=1 and sysdate between t.starttime and t.endtime";
            decimal count = objDbConnectionHandler.ExecuteScalar<decimal>(q, DbConnectionHandler.SQLMode.Query, null);
            if (count > 0)
            {
                response.concurrentCheck = 1;
                response.concurrentCheckmsg = "User is active in another session. Do you want to continue?";
                //return response;
            }
            ////string query = "select t.User_Name userName,t.user_id userId,t.mobile mobile,t.email email,to_Char(t.branch_d) branchId,bm.branch_name branchName,to_Char(t.otp_flag) otpFlag  " +
            ////              "from HOME_USER_MASTER t ,BRANCH_MASTER bm where t.user_ID ='" + request.employeeId + "' and t.branch_d=bm.branch_id ";
            //string query = "select t.emp_name userName, t.emp_code userId, t.contactno mobile, t.emailid email, to_Char(t.branch_id) branchId, bm.branch_name branchName from USER_MASTER t, " +
            //    "BRANCH_MASTER bm where t.emp_code = '" + request.employeeId + "' and t.branch_id = bm.branch_id and t.product_id=13";
            //EmployeeData = new OracleHelper().GetRecord<EmployeeData>(query);

            //string purpose = string.Empty;
            //string otp = string.Empty,
            //content = string.Empty,
            //smsOutput = string.Empty;

            //if (EmployeeData.otpFlag == "T" && EmployeeData.userId != null)
            //{


            //    UtilityClass ob = new UtilityClass();

            //    otp = ob.generateOTP();
            //    content = $"Dear {EmployeeData.userName}, Your OTP for log in is {otp} - Manappuram Home Finance Ltd";
            //    purpose = "otp for log in";

            //    SmsRequest smsRequest = new SmsRequest()
            //    {
            //        clientID = "6",
            //        receipientNo = EmployeeData.mobile,
            //        message = content,
            //        messageType = "1"
            //    };

            //    //SMSApiResponse sMSApiResponse = new ApiManager().InvokePostHttpClient<SMSApiResponse, SmsRequest>(smsRequest, $"{new AppConfigManager().GetCibilBaseUrl}Home_SMSAPI/api/v1/sendMessage").Item1;

            //    //smsOutput = JsonConvert.SerializeObject(sMSApiResponse);


            //    try
            //    {
            //        OracleParameter[] parm_c = new OracleParameter[9];

            //        parm_c[0] = new OracleParameter("smsPhone", OracleDbType.Varchar2);
            //        parm_c[0].Value = EmployeeData.mobile;
            //        parm_c[0].Direction = ParameterDirection.Input;

            //        parm_c[1] = new OracleParameter("s_otp", OracleDbType.Varchar2);
            //        parm_c[1].Value = otp;
            //        parm_c[1].Direction = ParameterDirection.Input;

            //        parm_c[2] = new OracleParameter("content", OracleDbType.Varchar2);
            //        parm_c[2].Value = content;
            //        parm_c[2].Direction = ParameterDirection.Input;

            //        parm_c[3] = new OracleParameter("smsOutput", OracleDbType.Varchar2);
            //        parm_c[3].Value = smsOutput;
            //        parm_c[3].Direction = ParameterDirection.Input;

            //        parm_c[4] = new OracleParameter("ErrorStatus", OracleDbType.Decimal);
            //        parm_c[4].Direction = ParameterDirection.Output;

            //        parm_c[5] = new OracleParameter("msg", OracleDbType.Varchar2, 2000);
            //        parm_c[5].Direction = ParameterDirection.Output;

            //        parm_c[6] = new OracleParameter("choice", OracleDbType.Int16);
            //        parm_c[6].Value = 1;
            //        parm_c[6].Direction = ParameterDirection.Input;

            //        parm_c[7] = new OracleParameter("purpose", OracleDbType.Varchar2, 2000);
            //        parm_c[7].Value = purpose;
            //        parm_c[7].Direction = ParameterDirection.Input;

            //        parm_c[8] = new OracleParameter("purposeCode", OracleDbType.Int16);
            //        parm_c[8].Value = 6;
            //        parm_c[8].Direction = ParameterDirection.Input;


            //        new OracleHelper().ExecuteNonQuery("sp_SMSOTP");


            //        if (EmployeeData.userId != null)
            //        {

            //            response.IsDataAvailable = true;
            //            response.employeeData = EmployeeData;
            //            response.branchMasters = Get_Branch(request.employeeId);

            //            response.errorStatus = parm_c[4].Value.ToString();
            //            response.msg = parm_c[5].Value.ToString();
            //        }

            //    }
            //    catch (Exception ex)
            //    {


            //    }
            //}
            //else
            //{
            //    if (EmployeeData.userId != null)
            //    {

            //        response.IsDataAvailable = true;
            //        response.employeeData = EmployeeData;
            //        response.branchMasters = Get_Branch(request.employeeId);

            //        response.errorStatus = "1";
            //        response.msg = "No Data Found";
            //    }
            //}




            return response;

        }

        public EmployeResponse.BranchMasterResponsee Get_Branch(string empId)
        {
            EmployeResponse.BranchMasterResponsee response = new EmployeResponse.BranchMasterResponsee();
            List<EmployeResponse.BranchMasterData> branchMasterProperties = new List<EmployeResponse.BranchMasterData>();
            //string query = "select t.branch_Id BranchId, t.branch_name Branch from home_user_branches ub, BRANCH_MASTER t where ub.branch_id = t.branch_id and t.status_id = 1 and ub.user_id = " + empId + "";
            string query = "select t.branch_id BranchId, t.branch_name Branch from user_master ub, BRANCH_MASTER t where ub.branch_id = t.branch_id and t.status_id = 1 and ub.emp_code = '" + empId + "'";

            branchMasterProperties = objDbConnectionHandler.GetRecords<EmployeResponse.BranchMasterData>(query, DbConnectionHandler.SQLMode.Query, null);

            if (branchMasterProperties.Count > 0)
            {
                response.isDataAvailable = true;
                response.branchMasterProperties = branchMasterProperties;
            }
            return response;

        }
    }
}
