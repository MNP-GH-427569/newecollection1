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
    public class DeviationApprovalLinkManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DeviationApprovalPerResponse GetDeviationApprovalData(GeneralRequest _generalRequest)
        {
            DeviationApprovalPerResponse deviationApprovalPerResponse = new DeviationApprovalPerResponse();
            objDbConnectionHandler = new DbConnectionHandler();                     
            try
            {
                string query = string.Empty;

              
                string qry = "select t1.emp_code from user_master t1 where (status_id = 1 or status_id = 3)  and FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by emp_code";
                List<UserDataProperties> userList = objDbConnectionHandler.GetRecords<UserDataProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

                RoleManager roleManager = new RoleManager();
                List<RoleProperties> roleList = roleManager.GetRoles(1, _generalRequest).roleList;
                if (userList.Count() > 0 || roleList.Count() > 0)
                {
                    deviationApprovalPerResponse.userList = userList;
                    deviationApprovalPerResponse.roleList = roleList;
                   
                    deviationApprovalPerResponse.status.code = APIStatus.success;
                    deviationApprovalPerResponse.status.message = "Success";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    deviationApprovalPerResponse.status.code = APIStatus.no_Data_Found;
                    deviationApprovalPerResponse.status.message = "No Data Found";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.exception;
                deviationApprovalPerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DeviationApprovalLink/getDeviationApprovalData", _generalRequest.ToString(), ex.Message.ToString(), null);
            }
            return deviationApprovalPerResponse;
        }      
        public DeviationApprovalPerResponse GetDeviationApprDtlData(int policyID,string approvalLevel, GeneralRequest _generalRequest)
        {
            DeviationApprovalPerResponse deviationApprovalPerResponse = new DeviationApprovalPerResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t2.emp_code from deviation_approval_per t1,dev_appr_per_details t2 where t1.DEV_APPR_PER_ID = t2.DEV_APPR_PER_ID and t1.policy_id = " + policyID + " and t1.approval_level = '" + approvalLevel + "' and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "  and t2.emp_code is not null order by t2.emp_code";
                List<DeviationApprovalDtlProperties> devEmpList = objDbConnectionHandler.GetRecords<DeviationApprovalDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t2.role_id,t3.role_name from deviation_approval_per t1,dev_appr_per_details t2,role_master t3 where t1.DEV_APPR_PER_ID = t2.DEV_APPR_PER_ID and t2.role_id = t3.role_id and t1.policy_id = " + policyID + " and t1.approval_level = '" + approvalLevel + "'  and t1.firm_id = " + _generalRequest.FIRM_ID + "  and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t2.role_id is not null order by t3.role_name";
                List<DeviationApprovalDtlProperties> devRoleList = objDbConnectionHandler.GetRecords<DeviationApprovalDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (devEmpList.Count() > 0 || devRoleList.Count() > 0)
                {
                    deviationApprovalPerResponse.devEmpList = devEmpList;
                    deviationApprovalPerResponse.devRoleList = devEmpList;
                    deviationApprovalPerResponse.status.code = APIStatus.success;
                    deviationApprovalPerResponse.status.message = "Success";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    deviationApprovalPerResponse.status.code = APIStatus.no_Data_Found;
                    deviationApprovalPerResponse.status.message = "No Data Found";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.exception;
                deviationApprovalPerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DeviationApprovalLink/getDeviationApprDtlData", _generalRequest.ToString(), ex.Message.ToString(), null);
            }
            return deviationApprovalPerResponse;
        }
        public DeviationApprovalPerResponse GetDeviationAssigneeData(int policyID,string approvalLevel,GeneralRequest _generalRequest)
        {
            DeviationApprovalPerResponse deviationApprovalPerResponse = new DeviationApprovalPerResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t2.emp_code,t3.emp_name from deviation_approval_per t1,dev_appr_per_details t2,user_master t3 where t1.dev_appr_per_id = t2.dev_appr_per_id and t2.emp_code = t3.emp_code and t1.policy_id = " + policyID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t1.approval_level = '" + approvalLevel + "' and t3.product_id = " + _generalRequest.PRODUCT_ID + " and t2.role_id = 0 union all select t3.emp_code,t3.emp_name from deviation_approval_per t1, dev_appr_per_details t2,user_master t3, user_role_details t4 where t1.dev_appr_per_id = t2.dev_appr_per_id and t2.role_id = t4.role_id and t3.user_id = t4.user_id and t1.policy_id = " + policyID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " and t1.approval_level = '" + approvalLevel + "' and t3.product_id = " + _generalRequest.PRODUCT_ID + " and t2.role_id <> 0";
                List<UserDataProperties> userList = objDbConnectionHandler.GetRecords<UserDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (userList.Count() > 0)
                {
                    deviationApprovalPerResponse.userList = userList;                    
                    deviationApprovalPerResponse.status.code = APIStatus.success;
                    deviationApprovalPerResponse.status.message = "Success";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    deviationApprovalPerResponse.status.code = APIStatus.no_Data_Found;
                    deviationApprovalPerResponse.status.message = "No Data Found";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.exception;
                deviationApprovalPerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DeviationApprovalLink/getDeviationAssigneeData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return deviationApprovalPerResponse;
        }
        public DeviationApprovalPerResponse AddDeviationApprLinkData(DeviationApprovalPerRequest _deviationApprovalPerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DeviationApprovalPerResponse deviationApprovalPerResponse = new DeviationApprovalPerResponse();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from deviation_approval_per where policy_id = " + _deviationApprovalPerRequest.POLICY_ID + " and product_id = " + _deviationApprovalPerRequest.PRODUCT_ID + " and firm_id = " + _deviationApprovalPerRequest.FIRM_ID + " and approval_level = '" + _deviationApprovalPerRequest.APPROVAL_LEVEL + "'", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                { 
                    int DEV_APPR_PER_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 96 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                    int DEV_APPR_PER_DTL_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 97 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                   

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 96 ");
                    _CMD.Add("update key_master set value = value+" + _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 97 ");

                    _CMD.Add("insert into deviation_approval_per(FIRM_ID,DEV_APPR_PER_ID,POLICY_ID,APPROVAL_LEVEL,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _deviationApprovalPerRequest.FIRM_ID + "," + DEV_APPR_PER_ID + "," + _deviationApprovalPerRequest.POLICY_ID + ",'" + _deviationApprovalPerRequest.APPROVAL_LEVEL + "'," + _deviationApprovalPerRequest.PRODUCT_ID + ",'" + _deviationApprovalPerRequest.ENTERED_BY + "',sysdate)");

                    for (int count = 0; count <= _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEV_APPR_PER_DETAILS(FIRM_ID,DEV_APPR_PER_DTL_ID,DEV_APPR_PER_ID,EMP_CODE,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _deviationApprovalPerRequest.FIRM_ID + "," + DEV_APPR_PER_DTL_ID + "," + DEV_APPR_PER_ID + ",'" + _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS[count].EMP_CODE + "'," + _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS[count].ROLE_ID + ",'" + _deviationApprovalPerRequest.ENTERED_BY + "',sysdate)");
                        DEV_APPR_PER_DTL_ID += 1;
                    }
                }
                else
                {
                    _deviationApprovalPerRequest.DEV_APPR_PER_ID = objDbConnectionHandler.ExecuteScalar<int>("select DEV_APPR_PER_ID from deviation_approval_per where policy_id = " + _deviationApprovalPerRequest.POLICY_ID + " and product_id = " + _deviationApprovalPerRequest.PRODUCT_ID + " and firm_id = " + _deviationApprovalPerRequest.FIRM_ID + " and approval_level = '" + _deviationApprovalPerRequest.APPROVAL_LEVEL + "'", DbConnectionHandler.SQLMode.Query, null);
                   
                    int DEV_APPR_PER_DTL_ID = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 97 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("INSERT INTO deviation_approval_per_his select * from deviation_approval_per where DEV_APPR_PER_ID = " + _deviationApprovalPerRequest.DEV_APPR_PER_ID + "");
                    _CMD.Add("insert into DEV_APPR_PER_DETAILS_HIS select * from DEV_APPR_PER_DETAILS where DEV_APPR_PER_ID = " + _deviationApprovalPerRequest.DEV_APPR_PER_ID + "");
                    _CMD.Add("update key_master set value = value+" + _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 97 ");



                    _CMD.Add("update deviation_approval_per set policy_id = " + _deviationApprovalPerRequest.POLICY_ID + ",approval_level = '" + _deviationApprovalPerRequest.APPROVAL_LEVEL + "',MODIFIED_BY = '" + _deviationApprovalPerRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where DEV_APPR_PER_ID = " + _deviationApprovalPerRequest.DEV_APPR_PER_ID + "");
                    _CMD.Add("Delete from dev_appr_per_details where DEV_APPR_PER_ID = " + _deviationApprovalPerRequest.DEV_APPR_PER_ID + "");
                    for (int count = 0; count <= _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEV_APPR_PER_DETAILS(FIRM_ID,DEV_APPR_PER_DTL_ID,DEV_APPR_PER_ID,EMP_CODE,ROLE_ID,ENTERED_BY,ENTERED_DATE)values(" + _deviationApprovalPerRequest.FIRM_ID + "," + DEV_APPR_PER_DTL_ID + "," + _deviationApprovalPerRequest.DEV_APPR_PER_ID + ",'" + _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS[count].EMP_CODE + "'," + _deviationApprovalPerRequest.DEVIATION_APPR_LINK_DETAILS[count].ROLE_ID + ",'" + _deviationApprovalPerRequest.ENTERED_BY + "',sysdate)");
                        DEV_APPR_PER_DTL_ID += 1;
                    }
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    deviationApprovalPerResponse.status.code = APIStatus.success;
                    deviationApprovalPerResponse.status.message = "Success";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    deviationApprovalPerResponse.status.code = APIStatus.failed;
                    deviationApprovalPerResponse.status.message = "Insertion Failed";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                }               
            }
            catch (Exception ex)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.exception;
                deviationApprovalPerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DeviationApprovalLink", _deviationApprovalPerRequest.ToString(), ex.Message.ToString(), null);

            }
            return deviationApprovalPerResponse;
        }
        public DeviationApprovalPerResponse UpdateDeviationApprLinkData(DeviationApprovalPerRequest _deviationApprovalPerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DeviationApprovalPerResponse deviationApprovalPerResponse = new DeviationApprovalPerResponse();
            if (_deviationApprovalPerRequest.DEV_APPR_PER_ID == 0)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.invalidParameterValue;
                deviationApprovalPerResponse.status.message = "Please enter deviation approval id";
                return deviationApprovalPerResponse;
            }
            if (_deviationApprovalPerRequest.MODIFIED_BY == string.Empty)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.invalidParameterValue;
                deviationApprovalPerResponse.status.message = "Please enter Modified By";
                return deviationApprovalPerResponse;
            }
            try
            {
               
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    deviationApprovalPerResponse.status.code = APIStatus.success;
                    deviationApprovalPerResponse.status.message = "Success";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    deviationApprovalPerResponse.status.code = APIStatus.failed;
                    deviationApprovalPerResponse.status.message = "Updation Failed";
                    deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                }             
            }
            catch (Exception ex)
            {
                deviationApprovalPerResponse.status.flag = ProcessStatus.failed;
                deviationApprovalPerResponse.status.code = APIStatus.exception;
                deviationApprovalPerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DeviationApprovalLink/UpdateDeviationApprLinkData", _deviationApprovalPerRequest.ToString(), ex.Message.ToString(), null);
            }
            return deviationApprovalPerResponse;
        }

     
    }
}
