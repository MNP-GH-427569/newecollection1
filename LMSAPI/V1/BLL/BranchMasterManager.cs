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
    public class BranchMasterManager   
    {

        public BranchMasterResponse GetBranches(FirmRequest _firmRequest,int flag,int stateID)
        {
            BranchMasterResponse branchMasterResponse = new BranchMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                if (stateID != 0)
                    query = "select BRANCH_ID,BRANCH_NAME from BRANCH_MASTER where (status_id = 1 or status_id = 3) AND STATE_ID = " + stateID + " and FIRM_ID = " + _firmRequest.FIRM_ID + " or (status_id = 1 or status_id = 3) and BRANCH_ID = 0  order by BRANCH_NAME";
                else
                    query = "select BRANCH_ID,BRANCH_NAME from BRANCH_MASTER where (status_id = 1 or status_id = 3) and FIRM_ID = " + _firmRequest.FIRM_ID + " union all select -1 as BRANCH_ID,'All' as BRANCH_NAME from dual order by BRANCH_NAME";

                List<BranchMasterProperties> branchList = objDbConnectionHandler.GetRecords<BranchMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    branchMasterResponse.branchList = branchList;
                    branchMasterResponse.status.code = APIStatus.success;
                    branchMasterResponse.status.message = "Success";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    branchMasterResponse.status.code = APIStatus.no_Data_Found;
                    branchMasterResponse.status.message = "No Data Found";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                branchMasterResponse.status.flag = ProcessStatus.failed;
                branchMasterResponse.status.code = APIStatus.exception;
                branchMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Branches", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return branchMasterResponse;
        }
        public BranchMasterResponse GetBranchData(FirmRequest _firmRequest,int flag)
        {
            BranchMasterResponse branchMasterResponse = new BranchMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                    query = "select BRANCH_ID,BRANCH_NAME from BRANCH_MASTER where (status_id = 1 or status_id = 3) AND FIRM_ID = " + _firmRequest.FIRM_ID + " order by BRANCH_NAME";
               // else
                  //  query = "select BRANCH_ID,BRANCH_NAME from BRANCH_MASTER where (status_id = 1 or status_id = 3) and FIRM_ID = " + _firmRequest.FIRM_ID + " union all select -1 as BRANCH_ID,'All' as BRANCH_NAME from dual order by BRANCH_NAME";

                List<BranchMasterProperties> branchList = objDbConnectionHandler.GetRecords<BranchMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    branchMasterResponse.branchList = branchList;
                    branchMasterResponse.status.code = APIStatus.success;
                    branchMasterResponse.status.message = "Success";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    branchMasterResponse.status.code = APIStatus.no_Data_Found;
                    branchMasterResponse.status.message = "No Data Found";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                branchMasterResponse.status.flag = ProcessStatus.failed;
                branchMasterResponse.status.code = APIStatus.exception;
                branchMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Branches/getBranchData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return branchMasterResponse;
        }
        public BranchMasterResponse GetUserBranchData(GeneralRequest _generalRequest,string empCode)
        {
            BranchMasterResponse branchMasterResponse = new BranchMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {              
                query = "select t1.link_value as branch_id,t2.branch_name from user_type_link t1,branch_master t2 where t1.link_value = t2.branch_id and t1.user_id = " + empCode + " and type_id = 1 AND FIRM_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t2.BRANCH_NAME";                
                List<BranchMasterProperties> branchList = objDbConnectionHandler.GetRecords<BranchMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (branchList.Count() > 0)
                {
                    branchMasterResponse.branchList = branchList;
                    branchMasterResponse.status.code = APIStatus.success;
                    branchMasterResponse.status.message = "Success";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    branchMasterResponse.status.code = APIStatus.no_Data_Found;
                    branchMasterResponse.status.message = "No Data Found";
                    branchMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                branchMasterResponse.status.flag = ProcessStatus.failed;
                branchMasterResponse.status.code = APIStatus.exception;
                branchMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Branches/getUserBranchData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return branchMasterResponse;
        }
    }
}
