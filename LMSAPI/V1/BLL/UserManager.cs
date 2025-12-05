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
    public class UserManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public UserMasterResponse GetUserData(int flag,GeneralRequest _generalRequest)
        {
            UserMasterResponse userMasterResponse = new UserMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();            
            try
            {
                string query = string.Empty;
               
                if (flag == 1)
                    query = "select t1.user_id,t1.emp_code,t1.password from user_master t1 where (status_id = 1 or status_id = 3)  and FIRM_ID = " + _generalRequest.FIRM_ID + " and  product_id = " + _generalRequest.PRODUCT_ID + " order by emp_code";
                else
                    query = "select t1.USER_ID,t1.Branch_ID,t1.USER_ABBREVIATION,t1.PASSWORD,t1.EMP_NAME,t1.CONTACTNO,t1.EMP_CODE,t1.EMAILID,t1.STATUS_ID,t1.CATEGORY_ID,t1.SUB_CATEGORY,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from user_master t1 where FIRM_ID = " + _generalRequest.FIRM_ID + " and  product_id = " + _generalRequest.PRODUCT_ID + " order by t1.emp_code";

                RoleManager roleManager = new RoleManager();
                List<RoleProperties> roleList = roleManager.GetRoles(1, _generalRequest).roleList;

              
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                
                List<UserMasterProperties> userList = objDbConnectionHandler.GetRecords<UserMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (roleList.Count() > 0 || statusList.Count() > 0)
                {
                    userMasterResponse.userList = userList;
                    userMasterResponse.statusList = statusList;
                    userMasterResponse.roleList = roleList;
                    userMasterResponse.status.code = APIStatus.success;
                    userMasterResponse.status.message = "Success";
                    userMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userMasterResponse.status.code = APIStatus.no_Data_Found;
                    userMasterResponse.status.message = "No Data Found";
                    userMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.exception;
                userMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/getUserData", _generalRequest.ToString(), ex.Message, null);

            }
            return userMasterResponse;
        }
        public UserCategoryResponse GetCategory()
        {
            UserCategoryResponse userCategoryResponse = new UserCategoryResponse();
            List<UserCategoryProperties> categoryList = new List<UserCategoryProperties>();
            try
            {
                string query = "select t.category_id categoryId,t.name  categoryName from tbl_category_list t";
                categoryList = objDbConnectionHandler.GetRecords<UserCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (categoryList.Count > 0)
                {
                    userCategoryResponse.CategoryList = categoryList;
                    userCategoryResponse.status.code = APIStatus.success;
                    userCategoryResponse.status.flag = ProcessStatus.success;
                    userCategoryResponse.status.message = "Success";
                }
                else
                {
                    userCategoryResponse.status.code = APIStatus.no_Data_Found;
                    userCategoryResponse.status.flag = ProcessStatus.success;
                    userCategoryResponse.status.message = "CategoryList not found";
                }

            }
            catch (Exception ex)
            {
                userCategoryResponse.status.code = APIStatus.exception;
                userCategoryResponse.status.flag = ProcessStatus.failed;
                userCategoryResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/getCategory", "".ToString(), ex.Message, null);
            }
            return userCategoryResponse;
        }

        public UserCategoryResponse GetCategoryDetails(UserCategoryRequest Request)
        {
            UserCategoryResponse Response = new UserCategoryResponse();
            List<CategoryDetailsProperties> categoryDetails = new List<CategoryDetailsProperties>();
            fieldNameProperty fields = new fieldNameProperty();
            string query = "";           
            try
            {
                fields = objDbConnectionHandler.GetRecord<fieldNameProperty>("select t.Value_Field valueField,T.DISPLAY_FIELD displayField,T.TABLE_NAME tableName from tbl_category_list t where t.category_id=" + Request.categoryID + "", DbConnectionHandler.SQLMode.Query, null);
                if (Request.categoryID == 1)//employee
                {
                    query = "select " + fields.valueField + " displayValue," + fields.displayField + " displayName from " + fields.tableName + "  where (status_id=1 or status_id=3) and firm_id = " + Request.FIRM_ID + " and product_id = " + Request.PRODUCT_ID + " order by " + fields.displayField + "";
                }
                else if (Request.categoryID == 2 || Request.categoryID == 3) // agency or dealer
                {
                    int id = Request.categoryID == 2 ? 1 : 2;
                    query = "select " + fields.valueField + " displayValue," + fields.displayField + " displayName  from " + fields.tableName + "  where dealer_type=" + id + " and (status_id=1 or status_id=3) and firm_id = " + Request.FIRM_ID + " and product_id = " + Request.PRODUCT_ID + " order by " + fields.displayField + "";
                }
                else if (Request.categoryID == 4)
                {
                    query = "select " + fields.valueField + " displayValue," + fields.displayField + " displayName  from " + fields.tableName + "  order by " + fields.displayField + "";
                }

                categoryDetails = objDbConnectionHandler.GetRecords<CategoryDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (categoryDetails.Count > 0)
                {
                    Response.categorydetails = categoryDetails;
                    Response.status.code = APIStatus.success;
                    Response.status.flag = ProcessStatus.success;
                    Response.status.message = "Success";
                }
                else
                {

                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.message = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.exception;
                Response.status.flag = ProcessStatus.failed;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/getCategoryDetails", Request.ToString(), ex.Message, null);
            }
            return Response;
        }
        public UserMasterResponse GetUserRoleDetails(int user_id, int productId)
        {
            UserMasterResponse userMasterResponse = new UserMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();         
            try
            {
                string query = string.Empty;

                query = "select t1.role_id,t2.role_name from user_role_details t1,role_master t2  where t1.role_id = t2.role_id and t1.user_id = " + user_id + " and t2.product_id="+productId+"  order by t2.role_name";               
                List<UserRoleProperties> userroleList = objDbConnectionHandler.GetRecords<UserRoleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (userroleList.Count() > 0)
                {
                    userMasterResponse.userroleList = userroleList;
                    userMasterResponse.status.code = APIStatus.success;
                    userMasterResponse.status.message = "Success";
                    userMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userMasterResponse.status.code = APIStatus.no_Data_Found;
                    userMasterResponse.status.message = "No Data Found";
                    userMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.exception;
                userMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/getUserRoleDetails", "".ToString(), ex.Message, null);
            }
            return userMasterResponse;
        }

        public UserMasterResponse AddUserData(UserMasterRequest _userMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserMasterResponse userMasterResponse = new UserMasterResponse();
            try
            {               
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from USER_MASTER where firm_id = " + _userMasterRequest.FIRM_ID + " and product_id = " + _userMasterRequest.PRODUCT_ID + " and upper(emp_code)=upper('" + _userMasterRequest.EMP_CODE + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int user_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 48 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);
                    int user_role_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 49 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 48 and PRODUCT_ID=0");
                    _CMD.Add("update key_master set value = value+" + _userMasterRequest.USER_ROLE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 49 and PRODUCT_ID=0");

                    _CMD.Add("insert into USER_MASTER(FIRM_ID,BRANCH_ID,USER_ID,USER_ABBREVIATION,PASSWORD,EMP_NAME,CONTACTNO,EMP_CODE,EMAILID,STATUS_ID,PRODUCT_ID,CATEGORY_ID,SUB_CATEGORY,ENTERED_BY,ENTERED_DATE)values(" + _userMasterRequest.FIRM_ID + "," + _userMasterRequest.BRANCH_ID + "," + user_id + ",upper('" + _userMasterRequest.USER_ABBREVIATION + "')," +
                        "'" + _userMasterRequest.PASSWORD + "',upper('" + _userMasterRequest.EMP_NAME + "'),'" + _userMasterRequest.CONTACTNO + "',upper('" + _userMasterRequest.EMP_CODE + "'),'" + _userMasterRequest.EMAILID + "'," + _userMasterRequest.STATUS_ID + "," + _userMasterRequest.PRODUCT_ID + "," + _userMasterRequest.CATEGORY_ID + "," + _userMasterRequest.SUB_CATEGORY + ",'" + _userMasterRequest.ENTERED_BY + "',sysdate)");

                    if (_userMasterRequest.USER_ROLE_DETAILS.Count() > 0)
                    {
                        for (int count = 0; count <= _userMasterRequest.USER_ROLE_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into USER_ROLE_DETAILS(FIRM_ID,USER_ROLE_ID,USER_ID,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _userMasterRequest.FIRM_ID + "," + user_role_id + "," + user_id + "," + _userMasterRequest.USER_ROLE_DETAILS[count].ROLE_ID + ",'" + _userMasterRequest.ENTERED_BY + "',sysdate)");
                            user_role_id += 1;
                        }
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        userMasterResponse.status.code = APIStatus.success;
                        userMasterResponse.status.message = "Success";
                        userMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        userMasterResponse.status.code = APIStatus.failed;
                        userMasterResponse.status.message = "Insertion Failed";
                        userMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    userMasterResponse.status.code = APIStatus.alreadyExist;
                    userMasterResponse.status.message = "Employee code already exists";
                    userMasterResponse.status.flag = ProcessStatus.failed;
                }              
            }
            catch (Exception ex)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.exception;
                userMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster", _userMasterRequest.ToString(), ex.Message, null);
            }
            return userMasterResponse;
        }
        public UserMasterResponse UpdateUserData(UserMasterRequest _userMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserMasterResponse userMasterResponse = new UserMasterResponse();
            if (_userMasterRequest.USER_ID == 0)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.invalidParameterValue;
                userMasterResponse.status.message = "invalid user id";
                return userMasterResponse;
            }
            if (_userMasterRequest.MODIFIED_BY == string.Empty)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.invalidParameterValue;
                userMasterResponse.status.message = "Please enter Modified By";
                return userMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();                
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from user_master where firm_id = " + _userMasterRequest.FIRM_ID + " AND product_id = " + _userMasterRequest.PRODUCT_ID + " and upper(emp_code)=upper('" + _userMasterRequest.EMP_CODE + "') and user_id != " + _userMasterRequest.USER_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int user_role_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 49 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0 ", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("INSERT INTO USER_MASTER_HIS select * from USER_MASTER where user_id = " + _userMasterRequest.USER_ID + "");
                    _CMD.Add("insert into USER_ROLE_DETAILS_HIS select * from USER_ROLE_DETAILS where user_id = " + _userMasterRequest.USER_ID + "");
                    _CMD.Add("update key_master set value = value+" + _userMasterRequest.USER_ROLE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 49 and PRODUCT_ID=0");
                    _CMD.Add("update user_master set BRANCH_ID = " + _userMasterRequest.BRANCH_ID + ",USER_ABBREVIATION = upper('" + _userMasterRequest.USER_ABBREVIATION + "')," +
                        "PASSWORD = '" + _userMasterRequest.PASSWORD + "',EMP_NAME=upper('" + _userMasterRequest.EMP_NAME + "'),CONTACTNO='" + _userMasterRequest.CONTACTNO + "',EMP_CODE=upper('" + _userMasterRequest.EMP_CODE + "')," +
                        "EMAILID='" + _userMasterRequest.EMAILID + "',STATUS_ID = " + _userMasterRequest.STATUS_ID + ",CATEGORY_ID=" + _userMasterRequest.CATEGORY_ID + ",SUB_CATEGORY = " + _userMasterRequest.SUB_CATEGORY + ",MODIFIED_BY = '" + _userMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where user_id = " + _userMasterRequest.USER_ID + "");
                    _CMD.Add("Delete from USER_ROLE_DETAILS where user_id = " + _userMasterRequest.USER_ID + "");
                    for (int count = 0; count <= _userMasterRequest.USER_ROLE_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_ROLE_DETAILS(FIRM_ID,USER_ROLE_ID,USER_ID,ROLE_ID,MODIFIED_BY,MODIFIED_DATE)values(" + _userMasterRequest.FIRM_ID + "," + user_role_id + "," + _userMasterRequest.USER_ID + "," + _userMasterRequest.USER_ROLE_DETAILS[count].ROLE_ID + ",'" + _userMasterRequest.MODIFIED_BY + "',sysdate)");
                        user_role_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        userMasterResponse.status.code = APIStatus.success;
                        userMasterResponse.status.message = "Success";
                        userMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        userMasterResponse.status.code = APIStatus.failed;
                        userMasterResponse.status.message = "Updation Failed";
                        userMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    userMasterResponse.status.code = APIStatus.alreadyExist;
                    userMasterResponse.status.message = "Employee code already exists";
                    userMasterResponse.status.flag = ProcessStatus.failed;
                }                               
            }
            catch (Exception ex)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.exception;
                userMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/UpdateUserMaster", _userMasterRequest.ToString(), ex.Message, null);
            }
            return userMasterResponse;
        }

        public UserMasterResponse DeleteUserData(UserMasterRequest _userMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            UserMasterResponse userMasterResponse = new UserMasterResponse();
            if (_userMasterRequest.USER_ID == 0)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.invalidParameterValue;
                userMasterResponse.status.message = "invalid user id";
                return userMasterResponse;
            }
            if (_userMasterRequest.MODIFIED_BY == string.Empty)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.invalidParameterValue;
                userMasterResponse.status.message = "Please enter Modified By";
                return userMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO USER_MASTER_HIS select * from USER_MASTER where user_id = " + _userMasterRequest.USER_ID + "");
                _CMD.Add("insert into USER_ROLE_DETAILS_HIS select * from USER_ROLE_DETAILS where user_id = " + _userMasterRequest.USER_ID + "");
                _CMD.Add("update user_master set STATUS_ID = " + _userMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _userMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where user_id = " + _userMasterRequest.USER_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    userMasterResponse.status.code = APIStatus.success;
                    userMasterResponse.status.message = "Success";
                    userMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userMasterResponse.status.code = APIStatus.failed;
                    userMasterResponse.status.message = "Deletion Failed";
                    userMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.exception;
                userMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/DeleteUserMaster", _userMasterRequest.ToString(), ex.Message, null);
            }
            return userMasterResponse;
        }

       
        public UserMasterResponse1 GetUserDataz(UserMasterRequest1 request)

        {
            objDbConnectionHandler = new DbConnectionHandler();
            UserMasterResponse1 userMasterResponse = new UserMasterResponse1();
            UseridProperties userid = new UseridProperties();
           

            try
            {
                userid = objDbConnectionHandler.GetRecord<UseridProperties>("select emp_name from user_master where emp_code ='" + request.EMP_CODE + "' ", DbConnectionHandler.SQLMode.Query, null);
               
                if (userid != null)
                {
                   
                    userMasterResponse.userids = userid;
                    userMasterResponse.status.code = APIStatus.success;
                    userMasterResponse.status.message = "Success";
                    userMasterResponse.status.flag = ProcessStatus.success;

                }

                return userMasterResponse;
            }
            catch (Exception ex)
            {
                userMasterResponse.status.flag = ProcessStatus.failed;
                userMasterResponse.status.code = APIStatus.exception;
                userMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserMaster/getUserid", request.ToString(), ex.Message, null);
            }
            return userMasterResponse;
        }
    }

}

