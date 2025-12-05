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
    public class UserFieldLinkManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public UserFieldLinkResponse GetUserFieldLinkData(GeneralRequest _generalRequest)
        {
            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();            
            try
            {
                string query = string.Empty;

                string qry = "select t1.function_id,t1.function_name from function_master t1 where has_sub_menu = 0 and (t1.status_id = 1 or t1.status_id = 3) and FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by function_name";
                List<FunctionProperties> functionList = objDbConnectionHandler.GetRecords<FunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

               
                qry = "select t1.emp_code,0 as user_type from user_master t1 where (status_id = 1 or status_id = 3)  and FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by emp_code";
                List<UserDataProperties> userList = objDbConnectionHandler.GetRecords<UserDataProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

                RoleManager roleManager = new RoleManager();
                List<RoleProperties> roleList = roleManager.GetRoles(1, _generalRequest).roleList;
                if (functionList.Count() > 0 || userList.Count() > 0 || roleList.Count() > 0)
                {
                    userFieldLinkResponse.userList = userList;
                    userFieldLinkResponse.functionList = functionList;
                    userFieldLinkResponse.roleList = roleList;
                    userFieldLinkResponse.status.code = APIStatus.success;
                    userFieldLinkResponse.status.message = "Success";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.no_Data_Found;
                    userFieldLinkResponse.status.message = "No Data Found";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster/getUserFieldLinkData", _generalRequest.ToString(), ex.Message, null);

            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse GetFunctionEventDetails(int function_id,GeneralRequest _generalRequest)
        {
            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();         
            try
            {
                string query = string.Empty;

                string qry = "select t2.to_function_id,t1.function_name from function_master t1,function_link t2 where t1.function_id = t2.to_function_id and (t2.status_id = 1 or t2.status_id = 3) and T1.FIRM_ID = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " AND t2.from_function_id = " + function_id + "  order by T1.function_name";
                List<FunctionProperties> tofunctionList = objDbConnectionHandler.GetRecords<FunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.FORM_EVENT_ID as EVENT_ID,t1.EVENT_NAME from form_event_master t1 where FUNCTION_ID = " + function_id + "  and t1.FIRM_ID = " + _generalRequest.FIRM_ID + " and (t1.status_id = 1 or t1.status_id = 3) order by t1.event_name";
                List<FunctionEventProperties> functionEventList = objDbConnectionHandler.GetRecords<FunctionEventProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.FIELD_ID,t1.FIELD_NAME from form_field_master t1 where FUNCTION_ID = " + function_id + "  and t1.FIRM_ID = " + _generalRequest.FIRM_ID + " and (t1.status_id = 1 or t1.status_id = 3)  and t1.range_flag=1 order by t1.field_name";
                List<FieldProperties> formFieldList = objDbConnectionHandler.GetRecords<FieldProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (functionEventList.Count() > 0 || formFieldList.Count() > 0)
                {
                    userFieldLinkResponse.functionList = tofunctionList;
                    userFieldLinkResponse.functionEventList = functionEventList;
                    userFieldLinkResponse.functionFieldList = formFieldList;
                    userFieldLinkResponse.status.code = APIStatus.success;
                    userFieldLinkResponse.status.message = "Success";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.no_Data_Found;
                    userFieldLinkResponse.status.message = "No Data Found";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster/getFunctionEventDetails", _generalRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse GetFieldRangeDetails(int functionID,int field_id, FirmRequest _firmRequest,int flag)
        {
            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t1.FORM_FIELD_RANGE_ID,t1.RANGE_FROM,t1.RANGE_TO,t1.RANGE_FROM||'-'||t1.RANGE_TO as RANGE_FROM_TO from form_field_range_dtls t1 where field_id = " + field_id + "  and t1.FIRM_ID = " + _firmRequest.FIRM_ID + " and (t1.status_id = 1 or t1.status_id = 3)";
                List<RangeDetailsProperties> rangeList = objDbConnectionHandler.GetRecords<RangeDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (rangeList.Count() > 0)
                {
                    userFieldLinkResponse.rangeList = rangeList;                  
                    userFieldLinkResponse.status.code = APIStatus.success;
                    userFieldLinkResponse.status.message = "Success";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.no_Data_Found;
                    userFieldLinkResponse.status.message = "No Data Found";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster/getFieldRangeDetails", _firmRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse GetUserFieldLinkMasterData(int function_event_ID, GeneralRequest _generalRequest,int flag)
        {
            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select -1 as user_field_link_id,'Add new link' as LINK_NAME from dual union all select t1.user_field_link_id,t1.LINK_NAME from user_field_link_master t1 where t1.FUNCTION_EVENT_ID = " + function_event_ID + "  and t1.FIRM_ID = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by link_name";
                List<UserFieldLinkProperties> userFieldLinkList = objDbConnectionHandler.GetRecords<UserFieldLinkProperties>(query, DbConnectionHandler.SQLMode.Query, null);

               
                if (userFieldLinkList.Count() > 0 )
                {
                    userFieldLinkResponse.userFieldLinkList = userFieldLinkList;
                    userFieldLinkResponse.status.code = APIStatus.success;
                    userFieldLinkResponse.status.message = "Success";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.no_Data_Found;
                    userFieldLinkResponse.status.message = "No Data Found";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster/getUserFieldLinkMasterData", _generalRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse GetUserFieldLinkDtlData(int userFieldLinkID,GeneralRequest _generalRequest, string type)
        {
            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t1.FORM_FIELD_ID,t1.FORM_FIELD_RANGE_ID,t1.TO_FUNCTION_ID,t2.emp_code,t2.user_type from user_field_link_master t1,user_field_link_details t2 where t1.user_field_link_id = t2.user_field_link_id and t1.USER_field_LINK_ID = " + userFieldLinkID + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "  and t2.emp_code is not null order by t2.emp_code";
                List<UserFieldLinkDtlProperties> userLinkEmpList = objDbConnectionHandler.GetRecords<UserFieldLinkDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.FORM_FIELD_ID,t1.FORM_FIELD_RANGE_ID,t1.TO_FUNCTION_ID,t2.role_id,t3.role_name from user_field_link_master t1,user_field_link_details t2,role_master t3 where t1.USER_field_LINK_ID = t2.USER_field_LINK_ID and t2.role_id = t3.role_id and t1.USER_field_LINK_ID = " + userFieldLinkID + "  and t1.firm_id = " + _generalRequest.FIRM_ID + "  and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t2.role_id is not null order by t3.role_name";
                List<UserFieldLinkDtlProperties> userLinkRoleList = objDbConnectionHandler.GetRecords<UserFieldLinkDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (userLinkEmpList.Count() > 0 || userLinkRoleList.Count() > 0)
                {
                    userFieldLinkResponse.userLinkRoleList = userLinkRoleList;
                    userFieldLinkResponse.userLinkEmpList = userLinkEmpList;
                    userFieldLinkResponse.status.code = APIStatus.success;
                    userFieldLinkResponse.status.message = "Success";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.no_Data_Found;
                    userFieldLinkResponse.status.message = "No Data Found";
                    userFieldLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster/getUserFieldLinkDtlData", _generalRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse AddUserFieldLinkData(UserFieldLinkRequest _userFieldLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            try
            {
                if(_userFieldLinkRequest.FORM_FIELD_ID!=0)
                {
                    for (int count = 0; count <= _userFieldLinkRequest.USER_FIELD_LINK_DETAILS.Count() - 1; count++)
                    {
                        int rangecount = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from user_field_link_master t, user_field_link_details d where t.user_field_link_id = d.user_field_link_id and t.function_event_id = " + _userFieldLinkRequest.FUNCTION_EVENT_ID + " and d.emp_code = '" + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].EMP_CODE + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (rangecount > 0)
                        {
                            userFieldLinkResponse.status.flag = ProcessStatus.failed;
                            userFieldLinkResponse.status.code = APIStatus.invalidParameterValue;
                            userFieldLinkResponse.status.message = "Already the user '" + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].EMP_CODE + "' assigned a range.";
                            return userFieldLinkResponse;
                        }
                    }
                }
              


                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from USER_FIELD_LINK_MASTER where firm_id = " + _userFieldLinkRequest.FIRM_ID + " and product_id = " + _userFieldLinkRequest.PRODUCT_ID + " and upper(LINK_NAME)=upper('" + _userFieldLinkRequest.LINK_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int user_field_link_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 68 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int user_field_link_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 69 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 68");
                    _CMD.Add("update key_master set value = value+" + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 69 ");

                    _CMD.Add("insert into USER_FIELD_LINK_MASTER(FIRM_ID,USER_FIELD_LINK_ID,LINK_NAME,FUNCTION_EVENT_ID,FORM_FIELD_ID,FORM_FIELD_RANGE_ID,TO_FUNCTION_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _userFieldLinkRequest.FIRM_ID + "," + user_field_link_id + ",'" + _userFieldLinkRequest.LINK_NAME + "'," + _userFieldLinkRequest.FUNCTION_EVENT_ID + "," + _userFieldLinkRequest.FORM_FIELD_ID + "," +
                        "" + _userFieldLinkRequest.FORM_FIELD_RANGE_ID + "," + _userFieldLinkRequest.TO_FUNCTION_ID + "," + _userFieldLinkRequest.PRODUCT_ID + ",'" + _userFieldLinkRequest.ENTERED_BY + "',sysdate)");

                    for (int count = 0; count <= _userFieldLinkRequest.USER_FIELD_LINK_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_FIELD_LINK_DETAILS(FIRM_ID,USER_FIELD_LINK_DTL_ID,USER_FIELD_LINK_ID,EMP_CODE,USER_TYPE,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _userFieldLinkRequest.FIRM_ID + "," + user_field_link_dtl_id + "," + user_field_link_id + ",'" + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].EMP_CODE + "'," + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].USER_TYPE + "," + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].ROLE_ID + ",'" + _userFieldLinkRequest.ENTERED_BY + "',sysdate)");
                        user_field_link_dtl_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        userFieldLinkResponse.status.code = APIStatus.success;
                        userFieldLinkResponse.status.message = "Success";
                        userFieldLinkResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        userFieldLinkResponse.status.code = APIStatus.failed;
                        userFieldLinkResponse.status.message = "Insertion Failed";
                        userFieldLinkResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.alreadyExist;
                    userFieldLinkResponse.status.message = "Link name already exists";
                    userFieldLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster", _userFieldLinkRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse UpdateUserFieldLinkData(UserFieldLinkRequest _userFieldLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserFieldLinkResponse userFieldLinkResponse = new UserFieldLinkResponse();
            if (_userFieldLinkRequest.USER_FIELD_LINK_ID == 0)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.invalidParameterValue;
                userFieldLinkResponse.status.message = "Please enter field link id";
                return userFieldLinkResponse;
            }
            if (_userFieldLinkRequest.MODIFIED_BY == string.Empty)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.invalidParameterValue;
                userFieldLinkResponse.status.message = "Please enter Modified By";
                return userFieldLinkResponse;
            }
            try
            {
              
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from USER_FIELD_LINK_MASTER where firm_id = " + _userFieldLinkRequest.FIRM_ID + " and product_id = " + _userFieldLinkRequest.PRODUCT_ID + " and upper(LINK_NAME)=upper('" + _userFieldLinkRequest.LINK_NAME + "') and USER_FIELD_LINK_ID != " + _userFieldLinkRequest.USER_FIELD_LINK_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    int user_field_link_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 69 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("INSERT INTO USER_FIELD_LINK_MASTER_HIS select * from USER_FIELD_LINK_MASTER where USER_FIELD_LINK_ID = " + _userFieldLinkRequest.USER_FIELD_LINK_ID + "");
                    _CMD.Add("insert into USER_FIELD_LINK_DETAILS_HIS select * from USER_FIELD_LINK_DETAILS where USER_FIELD_LINK_ID = " + _userFieldLinkRequest.USER_FIELD_LINK_ID + "");
                    _CMD.Add("update key_master set value = value+" + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 69");



                    _CMD.Add("update USER_FIELD_LINK_MASTER set LINK_NAME ='" + _userFieldLinkRequest.LINK_NAME + "',MODIFIED_BY = '" + _userFieldLinkRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where USER_FIELD_LINK_ID = " + _userFieldLinkRequest.USER_FIELD_LINK_ID + "");
                    _CMD.Add("Delete from USER_FIELD_LINK_DETAILS where USER_FIELD_LINK_ID = " + _userFieldLinkRequest.USER_FIELD_LINK_ID + "");
                    for (int count = 0; count <= _userFieldLinkRequest.USER_FIELD_LINK_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_FIELD_LINK_DETAILS(FIRM_ID,USER_FIELD_LINK_DTL_ID,USER_FIELD_LINK_ID,EMP_CODE,USER_TYPE,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _userFieldLinkRequest.FIRM_ID + "," + user_field_link_dtl_id + "," + _userFieldLinkRequest.USER_FIELD_LINK_ID + ",'" + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].EMP_CODE + "'," + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].USER_TYPE + "," + _userFieldLinkRequest.USER_FIELD_LINK_DETAILS[count].ROLE_ID + ",'" + _userFieldLinkRequest.ENTERED_BY + "',sysdate)");
                        user_field_link_dtl_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        userFieldLinkResponse.status.code = APIStatus.success;
                        userFieldLinkResponse.status.message = "Success";
                        userFieldLinkResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        userFieldLinkResponse.status.code = APIStatus.failed;
                        userFieldLinkResponse.status.message = "Updation Failed";
                        userFieldLinkResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    userFieldLinkResponse.status.code = APIStatus.alreadyExist;
                    userFieldLinkResponse.status.message = "Link name already exists";
                    userFieldLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userFieldLinkResponse.status.flag = ProcessStatus.failed;
                userFieldLinkResponse.status.code = APIStatus.exception;
                userFieldLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserFieldLinkMaster/UpdateUserFieldLinkMaster", _userFieldLinkRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }

     
    }
}
