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
    public class UserLinkManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public UserLinkResponse GetUserLinkData(GeneralRequest _generalRequest)
        {
            UserLinkResponse userLinkResponse = new UserLinkResponse();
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
                    userLinkResponse.userList = userList;
                    userLinkResponse.functionList = functionList;
                    userLinkResponse.roleList = roleList;
                    userLinkResponse.status.code = APIStatus.success;
                    userLinkResponse.status.message = "Success";
                    userLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userLinkResponse.status.code = APIStatus.no_Data_Found;
                    userLinkResponse.status.message = "No Data Found";
                    userLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.exception;
                userLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster/getUserLinkData", _generalRequest.ToString(), ex.Message, null);

            }
            return userLinkResponse;
        }
        public UserFieldLinkResponse GetFunctionEventDetails(int function_id, GeneralRequest _generalRequest)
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

                query = "select t1.FIELD_ID,t1.FIELD_NAME from form_field_master t1 where FUNCTION_ID = " + function_id + "  and t1.FIRM_ID = " + _generalRequest.FIRM_ID + " and (t1.status_id = 1 or t1.status_id = 3) and t1.range_flag=0 order by t1.field_name";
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
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster/getFunctionEventDetails", _generalRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserFieldLinkResponse GetFieldRangeDetails(int functionID, int field_id, FirmRequest _firmRequest, int flag)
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
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster/getFieldRangeDetails", _firmRequest.ToString(), ex.Message, null);
            }
            return userFieldLinkResponse;
        }
        public UserLinkResponse GetUserLinkMasterData(int function_event_ID, GeneralRequest _generalRequest, int notification_type)
        {
            UserLinkResponse userLinkResponse = new UserLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select -1 as user_link_id,'Add new link' as LINK_NAME from dual union all select t1.user_link_id,t1.LINK_NAME from user_link_master t1 where t1.FUNCTION_EVENT_ID = " + function_event_ID + "  and t1.FIRM_ID = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "  and t1.NOTIFICATION_TYPE = " + notification_type + " order by link_name";
                List<UserLinkProperties> userLinkList = objDbConnectionHandler.GetRecords<UserLinkProperties>(query, DbConnectionHandler.SQLMode.Query, null);

               
                if (userLinkList.Count() > 0 )
                {
                    userLinkResponse.userLinkList = userLinkList;                   
                    userLinkResponse.status.code = APIStatus.success;
                    userLinkResponse.status.message = "Success";
                    userLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userLinkResponse.status.code = APIStatus.no_Data_Found;
                    userLinkResponse.status.message = "No Data Found";
                    userLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.exception;
                userLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster/getUserLinkMasterData", _generalRequest.ToString(), ex.Message, null);
            }
            return userLinkResponse;
        }
        public UserLinkResponse GetUserLinkDtlData(int userLinkID, GeneralRequest _generalRequest,string type)
        {
            UserLinkResponse userLinkResponse = new UserLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t1.template,t1.NOTIFICATION_SENDER,t2.emp_code,t2.user_type from user_link_master t1,user_link_details t2 where t1.user_link_id = t2.user_link_id and t1.USER_LINK_ID = " + userLinkID + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t2.emp_code is not null order by t2.emp_code";
                List<UserLinkDtlProperties> userLinkEmpList = objDbConnectionHandler.GetRecords<UserLinkDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.template,t1.NOTIFICATION_SENDER,t2.role_id,t3.role_name from user_link_master t1,user_link_details t2,role_master t3 where t1.user_link_id = t2.user_link_id and t2.role_id = t3.role_id and t1.USER_LINK_ID = " + userLinkID + "  and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t2.role_id is not null order by t3.role_name";
                List<UserLinkDtlProperties> userLinkRoleList = objDbConnectionHandler.GetRecords<UserLinkDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t2.TEMPLATE_FIELD,t2.FIELD_ID,t3.field_name from user_link_master t1,User_Link_Template_Details t2,form_field_master t3 where t1.USER_LINK_ID= t2.USER_LINK_ID and t2.field_id = t3.field_id and t1.USER_LINK_ID = " + userLinkID + "  and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "";
                List<UserLinkTemplateProperties>userLinkTemplateList = objDbConnectionHandler.GetRecords<UserLinkTemplateProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (userLinkEmpList.Count() > 0 || userLinkRoleList.Count() > 0 )
                {
                    userLinkResponse.userLinkRoleList = userLinkRoleList;
                    userLinkResponse.userLinkEmpList = userLinkEmpList;
                    userLinkResponse.userLinkTemplateList = userLinkTemplateList;
                    userLinkResponse.status.code = APIStatus.success;
                    userLinkResponse.status.message = "Success";
                    userLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userLinkResponse.status.code = APIStatus.no_Data_Found;
                    userLinkResponse.status.message = "No Data Found";
                    userLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.exception;
                userLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster/getUserLinkDtlData", _generalRequest.ToString(), ex.Message, null);
            }
            return userLinkResponse;
        }
        public UserLinkResponse AddUserLinkData(UserLinkRequest _userLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserLinkResponse userLinkResponse = new UserLinkResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from USER_LINK_MASTER where firm_id = " + _userLinkRequest.FIRM_ID + " and product_id = " + _userLinkRequest.PRODUCT_ID + " and upper(LINK_NAME)=upper('" + _userLinkRequest.LINK_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int user_link_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 66 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);
                    int user_link_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 67 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);
                    int user_link_temp_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 74 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 66 and PRODUCT_ID=" + _userLinkRequest.PRODUCT_ID);
                    _CMD.Add("update key_master set value = value+" + _userLinkRequest.USER_LINK_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 67 and PRODUCT_ID=" + _userLinkRequest.PRODUCT_ID);
                    _CMD.Add("update key_master set value = value+" + _userLinkRequest.USER_LINK_TEMPLATE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 74 and PRODUCT_ID=" + _userLinkRequest.PRODUCT_ID);

                    _CMD.Add("insert into USER_LINK_MASTER(FIRM_ID,USER_LINK_ID,LINK_NAME,FUNCTION_EVENT_ID,TEMPLATE,NOTIFICATION_TYPE,NOTIFICATION_SENDER,FORM_FIELD_ID,FORM_FIELD_RANGE_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _userLinkRequest.FIRM_ID + "," + user_link_id + ",'" + _userLinkRequest.LINK_NAME + "'," + _userLinkRequest.FUNCTION_EVENT_ID + ",'" + _userLinkRequest.TEMPLATE + "'," +
                        "" + _userLinkRequest.NOTIFICATION_TYPE + "," + _userLinkRequest.NOTIFICATION_SENDER + "," + _userLinkRequest.FORM_FIELD_ID + "," + _userLinkRequest.FORM_FIELD_RANGE_ID + "," + _userLinkRequest.PRODUCT_ID + ",'" + _userLinkRequest.ENTERED_BY + "',sysdate)");

                    for (int count = 0; count <= _userLinkRequest.USER_LINK_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_LINK_DETAILS(FIRM_ID,USER_LINK_DTL_ID,USER_LINK_ID,EMP_CODE,USER_TYPE,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _userLinkRequest.FIRM_ID + "," + user_link_dtl_id + "," + user_link_id + ",'" + _userLinkRequest.USER_LINK_DETAILS[count].EMP_CODE + "'," + _userLinkRequest.USER_LINK_DETAILS[count].USER_TYPE + "," + _userLinkRequest.USER_LINK_DETAILS[count].ROLE_ID + ",'" + _userLinkRequest.ENTERED_BY + "',sysdate)");
                        user_link_dtl_id += 1;
                    }
                    for (int count = 0; count <= _userLinkRequest.USER_LINK_TEMPLATE_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_LINK_TEMPLATE_DETAILS(FIRM_ID,USER_TEMPLATE_ID,USER_LINK_ID,TEMPLATE_FIELD,FIELD_ID,ENTERED_BY,ENTERED_DATE)values(" + _userLinkRequest.FIRM_ID + "," + user_link_temp_id + "," + user_link_id + ",'" + _userLinkRequest.USER_LINK_TEMPLATE_DETAILS[count].TEMPLATE_FIELD + "'," + _userLinkRequest.USER_LINK_TEMPLATE_DETAILS[count].FIELD_ID + ",'" + _userLinkRequest.ENTERED_BY + "',sysdate)");
                        user_link_temp_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        userLinkResponse.status.code = APIStatus.success;
                        userLinkResponse.status.message = "Success";
                        userLinkResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        userLinkResponse.status.code = APIStatus.failed;
                        userLinkResponse.status.message = "Insertion Failed";
                        userLinkResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    userLinkResponse.status.code = APIStatus.alreadyExist;
                    userLinkResponse.status.message = "Link name already exists";
                    userLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.exception;
                userLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster", _userLinkRequest.ToString(), ex.Message, null);
            }
            return userLinkResponse;
        }
        public UserLinkResponse UpdateUserLinkData(UserLinkRequest _userLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserLinkResponse userLinkResponse = new UserLinkResponse();
            if (_userLinkRequest.USER_LINK_ID == 0)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.invalidParameterValue;
                userLinkResponse.status.message = "Please enter link id";
                return userLinkResponse;
            }
            if (_userLinkRequest.MODIFIED_BY == string.Empty)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.invalidParameterValue;
                userLinkResponse.status.message = "Please enter Modified By";
                return userLinkResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from USER_LINK_MASTER where firm_id = " + _userLinkRequest.FIRM_ID + " and product_id = " + _userLinkRequest.PRODUCT_ID + " and upper(LINK_NAME)=upper('" + _userLinkRequest.LINK_NAME + "') and USER_LINK_ID != " + _userLinkRequest.USER_LINK_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    int user_link_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 67 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                    int user_link_temp_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 74 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("INSERT INTO USER_LINK_MASTER_HIS select * from USER_LINK_MASTER where USER_LINK_ID = " + _userLinkRequest.USER_LINK_ID + "");
                    _CMD.Add("insert into USER_LINK_DETAILS_HIS select * from USER_LINK_DETAILS where USER_LINK_ID = " + _userLinkRequest.USER_LINK_ID + "");
                    _CMD.Add("insert into USER_LINK_TEMPLATE_DETAILS_HIS select * from USER_LINK_TEMPLATE_DETAILS where USER_LINK_ID = " + _userLinkRequest.USER_LINK_ID + "");


                    _CMD.Add("update key_master set value = value+" + _userLinkRequest.USER_LINK_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 67 ");
                    _CMD.Add("update key_master set value = value+" + _userLinkRequest.USER_LINK_TEMPLATE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 74 ");



                    _CMD.Add("update USER_LINK_MASTER set LINK_NAME ='" + _userLinkRequest.LINK_NAME + "',TEMPLATE ='" + _userLinkRequest.TEMPLATE + "'," +
                            "NOTIFICATION_TYPE=" + _userLinkRequest.NOTIFICATION_TYPE + ",NOTIFICATION_SENDER = " + _userLinkRequest.NOTIFICATION_SENDER + ",MODIFIED_BY = '" + _userLinkRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where USER_LINK_ID = " + _userLinkRequest.USER_LINK_ID + "");
                    _CMD.Add("Delete from USER_LINK_DETAILS where USER_LINK_ID = " + _userLinkRequest.USER_LINK_ID + "");
                    _CMD.Add("Delete from USER_LINK_TEMPLATE_DETAILS where USER_LINK_ID = " + _userLinkRequest.USER_LINK_ID + "");
                    for (int count = 0; count <= _userLinkRequest.USER_LINK_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_LINK_DETAILS(FIRM_ID,USER_LINK_DTL_ID,USER_LINK_ID,EMP_CODE,USER_TYPE,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _userLinkRequest.FIRM_ID + "," + user_link_dtl_id + "," + _userLinkRequest.USER_LINK_ID + ",'" + _userLinkRequest.USER_LINK_DETAILS[count].EMP_CODE + "'," + _userLinkRequest.USER_LINK_DETAILS[count].USER_TYPE + "," + _userLinkRequest.USER_LINK_DETAILS[count].ROLE_ID + ",'" + _userLinkRequest.ENTERED_BY + "',sysdate)");
                        user_link_dtl_id += 1;
                    }
                    for (int count = 0; count <= _userLinkRequest.USER_LINK_TEMPLATE_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_LINK_TEMPLATE_DETAILS(FIRM_ID,USER_TEMPLATE_ID,USER_LINK_ID,TEMPLATE_FIELD,FIELD_ID,ENTERED_BY,ENTERED_DATE)values(" + _userLinkRequest.FIRM_ID + "," + user_link_temp_id + "," + _userLinkRequest.USER_LINK_ID + ",'" + _userLinkRequest.USER_LINK_TEMPLATE_DETAILS[count].TEMPLATE_FIELD + "'," + _userLinkRequest.USER_LINK_TEMPLATE_DETAILS[count].FIELD_ID + ",'" + _userLinkRequest.ENTERED_BY + "',sysdate)");
                        user_link_temp_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        userLinkResponse.status.code = APIStatus.success;
                        userLinkResponse.status.message = "Success";
                        userLinkResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        userLinkResponse.status.code = APIStatus.failed;
                        userLinkResponse.status.message = "Updation Failed";
                        userLinkResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    userLinkResponse.status.code = APIStatus.alreadyExist;
                    userLinkResponse.status.message = "Link name already exists";
                    userLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userLinkResponse.status.flag = ProcessStatus.failed;
                userLinkResponse.status.code = APIStatus.exception;
                userLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLinkMaster/UpdateUserLinkMaster", _userLinkRequest.ToString(), ex.Message, null);
            }
            return userLinkResponse;
        }

     
    }
}
