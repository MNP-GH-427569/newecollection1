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
    public class UserTypeLinkManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public UserTypeLinkResponse GetUserTypeLinkData(GeneralRequest _generalRequest)
        {
            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;           
            try
            {                 
                query = "select type_id,type_name,table_name,DISPLAY_FIELD,VALUE_FIELD from type_master where status_id = 1 and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + "";

                List<TypeMasterProperties> typeList = objDbConnectionHandler.GetRecords<TypeMasterProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (typeList.Count() > 0)
                {
                    userTypeLinkResponse.typeList = typeList;
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.no_Data_Found;
                    userTypeLinkResponse.status.message = "No Data Found";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink", _generalRequest.ToString(), ex.Message, null);

            }
            return userTypeLinkResponse;
        }
        public UserTypeLinkResponse GetUserTypeLinkDetails(TypeRequest _typeRequest,GeneralRequest _generalRequest)
        {
            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                if (_typeRequest.TYPE_ID == 1)
                    query = "select " + _typeRequest.DISPLAY_FIELD + " as DISPLAY_FIELD," + _typeRequest.VALUE_FIELD + " as VALUE_FIELD from " + _typeRequest.TABLE_NAME + " where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " order by " + _typeRequest.DISPLAY_FIELD + "";
                else
                    query = "select " + _typeRequest.DISPLAY_FIELD + " as DISPLAY_FIELD," + _typeRequest.VALUE_FIELD + " as VALUE_FIELD from " + _typeRequest.TABLE_NAME + " where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by " + _typeRequest.DISPLAY_FIELD + "";

                List<TypeMasterProperties> typeList = objDbConnectionHandler.GetRecords<TypeMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (typeList.Count() > 0)
                {
                    userTypeLinkResponse.typeList = typeList;
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.no_Data_Found;
                    userTypeLinkResponse.status.message = "No Data Found";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/getUserTypeLinkDetails", _generalRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }
        public UserTypeLinkResponse GetLinkDetails(string userID,GeneralRequest _generalRequest)
        {
            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            string qry = string.Empty;
            try
            {
                List<TypeMasterProperties> LinkDetailsList = new List<TypeMasterProperties>();

                query = "select type_id,type_name,table_name,DISPLAY_FIELD,VALUE_FIELD from type_master where status_id = 1 and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " ";

                List<TypeMasterProperties> typeList = objDbConnectionHandler.GetRecords<TypeMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (typeList.Count() > 0)
                {

                    foreach(TypeMasterProperties typeMasterProperties in typeList)
                    {
                        qry = string.Empty;
                        if(typeMasterProperties.TYPE_ID == 1)
                            qry = "select " + typeMasterProperties.TYPE_ID + " as type_id,'" + typeMasterProperties.TYPE_NAME + "' as type_name," + typeMasterProperties.DISPLAY_FIELD + " as DISPLAY_FIELD,t1.link_value as VALUE_FIELD from " + typeMasterProperties.TABLE_NAME + " t2,user_type_link t1 where t1.link_value=t2." + typeMasterProperties.VALUE_FIELD + " and t1.user_id = '" + userID + "' and t1.type_id = " + typeMasterProperties.TYPE_ID + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id=" + _generalRequest.PRODUCT_ID + "";
                        else
                            qry = "select " + typeMasterProperties.TYPE_ID + " as type_id,'" + typeMasterProperties.TYPE_NAME + "' as type_name," + typeMasterProperties.DISPLAY_FIELD + " as DISPLAY_FIELD,t1.link_value as VALUE_FIELD from " + typeMasterProperties.TABLE_NAME + " t2,user_type_link t1 where t1.link_value=t2." + typeMasterProperties.VALUE_FIELD + " and t1.user_id = '" + userID + "' and t1.type_id = " + typeMasterProperties.TYPE_ID + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "";
                        List<TypeMasterProperties>userTypeDetails = objDbConnectionHandler.GetRecords<TypeMasterProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                        LinkDetailsList.AddRange(userTypeDetails);
                    }
                    userTypeLinkResponse.typeList = LinkDetailsList;
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.no_Data_Found;
                    userTypeLinkResponse.status.message = "No Data Found";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/getLinkDetails", _generalRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }
        public UserTypeLinkResponse AddUserLinkData(UserTypeLinkRequest _userTypeLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            try
            {               
                int USER_TYPE_LINK_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 58 and firm_id = 0 and branch_id = 0 and module_id = 3 and PRODUCT_ID=0", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

               


                if (_userTypeLinkRequest.USER_TYPE_LINK_DTLS.Count() > 0)
                {
                    for (int count = 0; count <= _userTypeLinkRequest.USER_TYPE_LINK_DTLS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_TYPE_LINK(FIRM_ID,USER_TYPE_LINK_ID,USER_ID,TYPE_ID,LINK_VALUE,PRODUCT_ID,STATUS_ID," +
                       "ENTERED_BY,ENTERED_DATE)values(" + _userTypeLinkRequest.FIRM_ID + "," + USER_TYPE_LINK_ID + ",'" + _userTypeLinkRequest.USER_ID + "'," +
                       "" + _userTypeLinkRequest.USER_TYPE_LINK_DTLS[count].TYPE_ID + "," + _userTypeLinkRequest.USER_TYPE_LINK_DTLS[count].LINK_VALUE + "," + _userTypeLinkRequest.PRODUCT_ID + "," +
                       "" + _userTypeLinkRequest.USER_TYPE_LINK_DTLS[count].STATUS_ID + ",'" + _userTypeLinkRequest.ENTERED_BY + "',sysdate)");
                        USER_TYPE_LINK_ID += 1;
                    }
                }
                _CMD.Add("update key_master set value = value+" + _userTypeLinkRequest.USER_TYPE_LINK_DTLS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 58 and PRODUCT_ID=0 ");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.failed;
                    userTypeLinkResponse.status.message = "Insertion Failed";
                    userTypeLinkResponse.status.flag = ProcessStatus.failed;
                }                               
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink", _userTypeLinkRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }
        public UserTypeLinkResponse UpdateUserLinkData(UserTypeLinkRequest _userTypeLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();           
            if (_userTypeLinkRequest.MODIFIED_BY == string.Empty)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.invalidParameterValue;
                userTypeLinkResponse.status.message = "Please enter Modified By";
                return userTypeLinkResponse;
            }
            try
            {
                int USER_TYPE_LINK_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 58 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into USER_TYPE_LINK_HIS select * from USER_TYPE_LINK where user_id = '" + _userTypeLinkRequest.USER_ID + "' and firm_id = " + _userTypeLinkRequest.FIRM_ID + " and product_id="+ _userTypeLinkRequest.PRODUCT_ID+ "");
                _CMD.Add("delete from USER_TYPE_LINK where user_id = '" + _userTypeLinkRequest.USER_ID + "' and firm_id = " + _userTypeLinkRequest.FIRM_ID + " and product_id="+ _userTypeLinkRequest.PRODUCT_ID+ "");
                if (_userTypeLinkRequest.USER_TYPE_LINK_DTLS.Count() > 0)
                {
                    for (int count = 0; count <= _userTypeLinkRequest.USER_TYPE_LINK_DTLS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_TYPE_LINK(FIRM_ID,USER_TYPE_LINK_ID,USER_ID,TYPE_ID,LINK_VALUE,PRODUCT_ID,STATUS_ID," +
                       "ENTERED_BY,ENTERED_DATE)values(" + _userTypeLinkRequest.FIRM_ID + "," + USER_TYPE_LINK_ID + ",'" + _userTypeLinkRequest.USER_ID + "'," +
                       "" + _userTypeLinkRequest.USER_TYPE_LINK_DTLS[count].TYPE_ID + "," + _userTypeLinkRequest.USER_TYPE_LINK_DTLS[count].LINK_VALUE + "," + _userTypeLinkRequest.PRODUCT_ID + "," +
                       "" + _userTypeLinkRequest.USER_TYPE_LINK_DTLS[count].STATUS_ID + ",'" + _userTypeLinkRequest.ENTERED_BY + "',sysdate)");
                        USER_TYPE_LINK_ID += 1;
                    }
                }
                _CMD.Add("update key_master set value = value+" + _userTypeLinkRequest.USER_TYPE_LINK_DTLS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 58 ");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.failed;
                    userTypeLinkResponse.status.message = "updation Failed";
                    userTypeLinkResponse.status.flag = ProcessStatus.failed;
                }               
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/UpdateUserLink", _userTypeLinkRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }


        public UserTypeLinkResponse AddUserBranchData(UserBranchLinkRequest _userBranchLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            try
            {
                int USER_BRANCH_LINK_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 114 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                if (_userBranchLinkRequest.USER_BRANCH_LINK_DTLS.Count() > 0)
                {
                    _CMD.Add("insert into user_branch_link(FIRM_ID,USER_BRANCH_LINK_ID,USER_ID,STATUS_ID,PRODUCT_ID," +
                       "ENTERED_BY,ENTERED_DATE)values(" + _userBranchLinkRequest.FIRM_ID + "," + USER_BRANCH_LINK_ID + ",'" + _userBranchLinkRequest.USER_ID + "'," +
                       "1," + _userBranchLinkRequest.PRODUCT_ID + ",'" + _userBranchLinkRequest.ENTERED_BY + "',sysdate)");
                    
                    for (int count = 0; count <= _userBranchLinkRequest.USER_BRANCH_LINK_DTLS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_BRANCH_LINK_DTL(USER_BRANCH_LINK_ID,BRANCH_ID,STATUS_ID,END_DATE" +
                       ")values(" + USER_BRANCH_LINK_ID + "," + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS[count].Branch_Id + "," +
                       "" + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS[count].STATUS_ID + "," +
                       "to_date('" + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS[count].END_DATE.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'))");
                       // USER_BRANCH_LINK_ID += 1;
                    }
                }
                _CMD.Add("update key_master set value = value+" + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 114 ");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success" + "Reqid is" + USER_BRANCH_LINK_ID;
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.failed;
                    userTypeLinkResponse.status.message = "Insertion Failed";
                    userTypeLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/UpdateUserBranch", _userBranchLinkRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }
        public UserTypeLinkResponse UpdateUserBranchRequest(UserBranchLinkApprovalRequest _userBranchLinkApprovalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            try
            {
                 List<string> _CMD = new List<string>();
                _CMD.Clear();
                int cnt = 0;
                if (_userBranchLinkApprovalRequest.USER_BRANCH_LINK_APPROVAL_DTLS.Count() > 0)
                {
                    _CMD.Add("update user_branch_link set STATUS_ID=0,APPROVED_BY='" + _userBranchLinkApprovalRequest.APPROVED_BY + "'," +
                      "APPROVED_DATE=sysdate where USER_ID='" + _userBranchLinkApprovalRequest.USER_ID + "' and USER_BRANCH_LINK_ID=" + _userBranchLinkApprovalRequest.REQUEST_ID + " and PRODUCT_ID=" + _userBranchLinkApprovalRequest.PRODUCT_ID + "");

                    int USER_TYPE_LINK_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 58 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    for (int count = 0; count <= _userBranchLinkApprovalRequest.USER_BRANCH_LINK_APPROVAL_DTLS.Count() - 1; count++)
                    {
                        _CMD.Add("update user_branch_link_dtl set STATUS_ID=" + _userBranchLinkApprovalRequest.USER_BRANCH_LINK_APPROVAL_DTLS[count].STATUS_ID + ""+
                       " where USER_BRANCH_LINK_ID=" + _userBranchLinkApprovalRequest.REQUEST_ID + " and BRANCH_ID=" + _userBranchLinkApprovalRequest.USER_BRANCH_LINK_APPROVAL_DTLS[count].Branch_Id + "");

                        int s = _userBranchLinkApprovalRequest.USER_BRANCH_LINK_APPROVAL_DTLS[count].STATUS_ID;
                       
                        if (s==2)//approved

                        {

                            
                            _CMD.Add("insert into USER_TYPE_LINK(FIRM_ID,USER_TYPE_LINK_ID,USER_ID,TYPE_ID,LINK_VALUE,PRODUCT_ID,STATUS_ID," +
                      "ENTERED_BY,ENTERED_DATE)values(1," + USER_TYPE_LINK_ID + ",'" + _userBranchLinkApprovalRequest.USER_ID + "'," +
                      "1," + _userBranchLinkApprovalRequest.USER_BRANCH_LINK_APPROVAL_DTLS[count].Branch_Id + "," + _userBranchLinkApprovalRequest.PRODUCT_ID + "," +
                      "1,'" + _userBranchLinkApprovalRequest.APPROVED_BY + "',sysdate)");
                            cnt = cnt + 1;
                            USER_TYPE_LINK_ID = USER_TYPE_LINK_ID + 1;



                        }
                        

                    }
                    _CMD.Add("update key_master set value = value+"+ cnt +" where firm_id=0 and branch_id=0 and module_id=3 and key_id= 58 ");
                }
                
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success";
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.failed;
                    userTypeLinkResponse.status.message = "Insertion Failed";
                    userTypeLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/UpdateUserBranchRequest", _userBranchLinkApprovalRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }
        public BranchMasterResponse getBranchesForCreditAllocation(string userID, GeneralRequest _generalRequest)
        {
            BranchMasterResponse branchResponse = new BranchMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            string qry = string.Empty;
            try
            {
                query = "select b.branch_id,b.branch_name from branch_master b where b.status_id = 1   and b.firm_id = "+ _generalRequest.FIRM_ID +"   and b.branch_id not in (select ul.link_value from user_type_link ul where ul.user_id='"+ userID +"' and ul.product_id="+ _generalRequest.PRODUCT_ID +") ";

                List<BranchMasterProperties> branchList = objDbConnectionHandler.GetRecords<BranchMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    branchResponse.branchList = branchList;
                    branchResponse.status.code = APIStatus.success;
                    branchResponse.status.message = "Success";
                    branchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    branchResponse.status.code = APIStatus.no_Data_Found;
                    branchResponse.status.message = "No Data Found";
                    branchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                branchResponse.status.flag = ProcessStatus.failed;
                branchResponse.status.code = APIStatus.exception;
                branchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/getBranchesForCreditAllocation", _generalRequest.ToString(), ex.Message, null);
            }
            return branchResponse;
        }

        public UserBranchLinkResponse getrCreditAllocationRequestDetails(string userID, GeneralRequest _generalRequest,string reqid)
        {
            UserBranchLinkResponse userbranchResponse = new UserBranchLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            string qry = string.Empty;
            try
            {
                //query = "select b.*,dtl.*, bm.branch_name,b.user_branch_link_id||'-'||b.user_id Request  from user_branch_link b,user_branch_link_dtl dtl, branch_master bm where b.status_id = 1   and b.firm_id = "+_generalRequest.FIRM_ID +"   and dtl.branch_id = bm.branch_id   and b.user_branch_link_id=dtl.user_branch_link_id   and b.product_id ="+_generalRequest.PRODUCT_ID +" ";
                query = "select b.*,dtl.*, bm.branch_name,b.user_branch_link_id||'-'||b.user_id Request  from user_branch_link b,user_branch_link_dtl dtl, branch_master bm where b.status_id = 1   and b.firm_id = " + _generalRequest.FIRM_ID + "   and dtl.branch_id = bm.branch_id   and b.user_branch_link_id=dtl.user_branch_link_id   and b.product_id =" + _generalRequest.PRODUCT_ID + " and b.user_id='"+ userID +"'  and b.user_branch_link_id='"+ reqid +"' ";

                List<UserBranchLinkRequestProperties> branchList = objDbConnectionHandler.GetRecords<UserBranchLinkRequestProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    userbranchResponse.userbranchrequestList = branchList;
                    userbranchResponse.status.code = APIStatus.success;
                    userbranchResponse.status.message = "Success";
                    userbranchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userbranchResponse.status.code = APIStatus.no_Data_Found;
                    userbranchResponse.status.message = "No Data Found";
                    userbranchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userbranchResponse.status.flag = ProcessStatus.failed;
                userbranchResponse.status.code = APIStatus.exception;
                userbranchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/getrCreditAllocationRequestDetails", _generalRequest.ToString(), ex.Message, null);
            }
            return userbranchResponse;
        }


        public UserBranchLinkResponse getCreditAllocationRequestForApproval(GeneralRequest _generalRequest)
        {
            UserBranchLinkResponse userbranchResponse = new UserBranchLinkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            string qry = string.Empty;
            try
            {
                //query = "select b.*,dtl.*, bm.branch_name,b.user_branch_link_id||'-'||b.user_id Request  from user_branch_link b,user_branch_link_dtl dtl, branch_master bm where b.status_id = 1   and b.firm_id = " + _generalRequest.FIRM_ID + "   and dtl.branch_id = bm.branch_id   and b.user_branch_link_id=dtl.user_branch_link_id   and b.product_id =" + _generalRequest.PRODUCT_ID + " ";
                query = "select distinct b.*,b.user_branch_link_id || '-' || b.user_id Request from user_branch_link b where b.status_id = 1 and b.firm_id = " + _generalRequest.FIRM_ID + "  and b.product_id =" + _generalRequest.PRODUCT_ID + " ";
                List<UserBranchLinkRequestProperties> branchList = objDbConnectionHandler.GetRecords<UserBranchLinkRequestProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    userbranchResponse.userbranchrequestList = branchList;
                    userbranchResponse.status.code = APIStatus.success;
                    userbranchResponse.status.message = "Success";
                    userbranchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userbranchResponse.status.code = APIStatus.no_Data_Found;
                    userbranchResponse.status.message = "No Data Found";
                    userbranchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                userbranchResponse.status.flag = ProcessStatus.failed;
                userbranchResponse.status.code = APIStatus.exception;
                userbranchResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/getCreditAllocationRequestForApproval", _generalRequest.ToString(), ex.Message, null);
            }
            return userbranchResponse;
        }

        //===================userid wise credit allocation
        public UserTypeLinkResponse UserWiseBranchAllocation(UserBranchLinkRequest _userBranchLinkRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            UserTypeLinkResponse userTypeLinkResponse = new UserTypeLinkResponse();
            try
            {
                int USER_BRANCH_LINK_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 114 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                if (_userBranchLinkRequest.USER_BRANCH_LINK_DTLS.Count() > 0)
                {
                    _CMD.Add("insert into user_branch_link(FIRM_ID,USER_BRANCH_LINK_ID,USER_ID,STATUS_ID,PRODUCT_ID," +
                       "ENTERED_BY,ENTERED_DATE)values(" + _userBranchLinkRequest.FIRM_ID + "," + USER_BRANCH_LINK_ID + ",'" + _userBranchLinkRequest.USER_ID + "'," +
                       "1," + _userBranchLinkRequest.PRODUCT_ID + ",'" + _userBranchLinkRequest.ENTERED_BY + "',sysdate)");

                    for (int count = 0; count <= _userBranchLinkRequest.USER_BRANCH_LINK_DTLS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into USER_BRANCH_LINK_DTL(USER_BRANCH_LINK_ID,BRANCH_ID,STATUS_ID,END_DATE" +
                       ")values(" + USER_BRANCH_LINK_ID + "," + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS[count].Branch_Id + "," +
                       "" + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS[count].STATUS_ID + "," +
                       "to_date('" + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS[count].END_DATE.ToString("dd/MM/yyyy") + "','dd/MM/yyyy'))");
                        // USER_BRANCH_LINK_ID += 1;
                    }
                }
                _CMD.Add("update key_master set value = value+" + _userBranchLinkRequest.USER_BRANCH_LINK_DTLS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 114 ");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    userTypeLinkResponse.status.code = APIStatus.success;
                    userTypeLinkResponse.status.message = "Success" + "Reqid is" + USER_BRANCH_LINK_ID;
                    userTypeLinkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    userTypeLinkResponse.status.code = APIStatus.failed;
                    userTypeLinkResponse.status.message = "Insertion Failed";
                    userTypeLinkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                userTypeLinkResponse.status.flag = ProcessStatus.failed;
                userTypeLinkResponse.status.code = APIStatus.exception;
                userTypeLinkResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("UserLink/UserIDwiseBranchAllocation", _userBranchLinkRequest.ToString(), ex.Message, null);
            }
            return userTypeLinkResponse;
        }
    }
}
