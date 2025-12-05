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
    public class DSADSEManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DSAResponse AddDsaDse(DSARequest dsadseRequest)
        {
            DSAResponse dsaDseResponse = new DSAResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from dsa_dse_details where firm_id = " + dsadseRequest.FIRM_ID + " and upper(DSA_NAME)=upper('" + dsadseRequest.DSA_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int dsa_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 43 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                    int dsa_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 44 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
               
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 43 ");
                    _CMD.Add("update key_master set value = value+" + dsadseRequest.BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 44 ");

                    int parentaccount = 0;
                    int accno;
                    if (dsadseRequest.AGENT_TYPE == 1)
                    {
                        parentaccount = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=222 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);

                        accno = objDbConnectionHandler.ExecuteScalar<int>("select nvl(max(account_no),10000)+1 account_no from subsidary_master where firm_id=1 and parent_acc =" + parentaccount + " ", DbConnectionHandler.SQLMode.Query, null);
                    }
                    else
                    {
                        parentaccount = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=224 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);

                        accno = objDbConnectionHandler.ExecuteScalar<int>("select nvl(max(account_no),10000)+1 account_no from subsidary_master where firm_id=1 and parent_acc =" + parentaccount + " ", DbConnectionHandler.SQLMode.Query, null);
                    }
                    _CMD.Add("insert into subsidary_master (firm_id,branch_id,parent_acc,account_no,account_name,balance,type,status_id,sub_id) values (" + dsadseRequest.FIRM_ID + ",0," + parentaccount + "," + accno + ",substr('" + dsadseRequest.DSA_NAME + "',0,35),0,'C',1,0)");



                    _CMD.Add("insert into dsa_dse_details(FIRM_ID,DSA_ID,DSA_CODE,DSA_NAME,VALID_DATE,ADDRESS,CONTACTNO," +
                        "EMAILID,PANNO,GST_TYPE,GSTNO,IDENTITY_TYPE_ID,IDENTITY_NO,AGENT_TYPE,AGENT_ID,STATUS_ID," +
                        "PRODUCT_ID,ENTERED_BY,ENTERED_DATE,LIMIT,INCENTIVE_PER,GL_ACCOUNT_NO,SUB_ACC_NO,COUNTRY_ID,STATE_ID,DISTRICT_ID,ZIPCODE_ID,PINCODE) " +
                       "values(" + dsadseRequest.FIRM_ID + "," + dsa_id + ",'" + dsadseRequest.DSA_CODE+ "'," +
                       "'" + dsadseRequest.DSA_NAME + "',to_date('" + dsadseRequest.VALID_DATE + "','MM/DD/YYYY HH:MI:SS AM')," +
                       "'" + dsadseRequest.ADDRESS + "','" + dsadseRequest.CONTACTNO + "','" + dsadseRequest.EMAILID + "','" + dsadseRequest.PANNO + "'," +
                       "" + dsadseRequest.GST_TYPE + ",'" + dsadseRequest.GSTNO + "'," + dsadseRequest.IDENTITY_TYPE_ID + "," +
                       "'" + dsadseRequest.IDENTITY_NO + "'," + dsadseRequest.AGENT_TYPE + ",'" + dsadseRequest.AGENT_ID + "',"+ dsadseRequest.STATUS_ID + "," +
                       "" + dsadseRequest.PRODUCT_ID + "," + dsadseRequest.ENTERED_BY + ",sysdate," + dsadseRequest.CREDIT_LIMIT + "," + dsadseRequest.INCENTIVE_PER + "," +
                       ""+ parentaccount + ","+ accno + ","+ dsadseRequest.COUNTRY_ID+ ","+ dsadseRequest.STATE_ID+ ","+ dsadseRequest.DISTRICT_ID+ ","+ dsadseRequest.zipcodeid+","+ dsadseRequest.pincode+")");
                    for (int count = 0; count <= dsadseRequest.BRANCH_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DSA_BRANCH_DETAILS(FIRM_ID,DSA_ID,DSA_DTLS_ID,BRANCH_ID,MODIFIED_BY,MODIFIED_DATE)values(" + dsadseRequest.FIRM_ID + "," + dsa_id + "," + dsa_branch_id + "," + dsadseRequest.BRANCH_DETAILS[count].BRANCH_ID + ",'" + dsadseRequest.ENTERED_BY + "',sysdate)");
                        dsa_branch_id += 1;
                    }
                   
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        dsaDseResponse.status.code = APIStatus.success;
                        dsaDseResponse.status.message = "Success";
                        dsaDseResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        dsaDseResponse.status.code = APIStatus.failed;
                        dsaDseResponse.status.message = "Insertion Failed";
                        dsaDseResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    dsaDseResponse.status.code = APIStatus.alreadyExist;
                    dsaDseResponse.status.message = "DSA name already exists";
                    dsaDseResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                dsaDseResponse.status.flag = ProcessStatus.failed;
                dsaDseResponse.status.code = APIStatus.exception;
                dsaDseResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DSADSE", dsadseRequest.ToString(), ex.Message.ToString(), null);

            }
            return dsaDseResponse;
        }
        public DSAResponse UpdateDsaDse(DSARequest dsadseRequest)
        {
            DSAResponse dsaDseResponse = new DSAResponse();
          
          
            if (dsadseRequest.MODIFIED_BY == string.Empty)
            {
                dsaDseResponse.status.flag = ProcessStatus.failed;
                dsaDseResponse.status.code = APIStatus.invalidParameterValue;
                dsaDseResponse.status.message = "Please enter Modified By";
                return dsaDseResponse;
            }
            if (dsadseRequest.DSA_ID == 0)
            {
                dsaDseResponse.status.flag = ProcessStatus.failed;
                dsaDseResponse.status.code = APIStatus.invalidParameterValue;
                dsaDseResponse.status.message = "invalid dsa id";
                return dsaDseResponse;
            }             
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from dsa_dse_details where firm_id = " + dsadseRequest.FIRM_ID + "  and upper(DSA_NAME)=upper('" + dsadseRequest.DSA_NAME + "') and DSA_ID != " + dsadseRequest.DSA_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int dsa_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 44 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                       
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    _CMD.Add("insert into dsa_dse_details_his select * from dsa_dse_details where dsa_id = " + dsadseRequest.DSA_ID + " and firm_id = " + dsadseRequest.FIRM_ID + "");
                    _CMD.Add("insert into dsa_branch_details_his select * from dsa_branch_details where dsa_id = " + dsadseRequest.DSA_ID + "  and firm_id = " + dsadseRequest.FIRM_ID + "");
                        

                    _CMD.Add("update key_master set value = value+" + dsadseRequest.BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 44");

                    _CMD.Add("update dsa_dse_details set DSA_NAME = upper('" + dsadseRequest.DSA_NAME + "'),DSA_CODE = " + dsadseRequest.DSA_CODE + "," +
                         "ADDRESS = upper('" + dsadseRequest.ADDRESS + "'),CONTACTNO= '" + dsadseRequest.CONTACTNO + "',EMAILID = upper('" + dsadseRequest.EMAILID + "'),VALID_DATE = to_date('" + dsadseRequest.VALID_DATE + "','MM/DD/YYYY HH:MI:SS AM')," +
                         "PANNO = upper('" + dsadseRequest.PANNO + "'),GST_TYPE = " + dsadseRequest.GST_TYPE + "," +
                         "GSTNO = upper('" + dsadseRequest.GSTNO + "'),IDENTITY_TYPE_ID=" + dsadseRequest.IDENTITY_TYPE_ID + ",IDENTITY_NO='" + dsadseRequest.IDENTITY_NO + "',AGENT_TYPE=" + dsadseRequest.AGENT_TYPE + "," +
                         "AGENT_ID=" + dsadseRequest.AGENT_ID + ",INCENTIVE_PER=" + dsadseRequest.INCENTIVE_PER + ",LIMIT=" + dsadseRequest.CREDIT_LIMIT + "," +
                         "STATUS_ID = " + dsadseRequest.STATUS_ID + ",MODIFIED_BY = '" + dsadseRequest.MODIFIED_BY + "'," +
                         "MODIFIED_DATE = sysdate, COUNTRY_ID=" + dsadseRequest.COUNTRY_ID + ",STATE_ID=" + dsadseRequest.STATE_ID + ",DISTRICT_ID=" + dsadseRequest.DISTRICT_ID + ",ZIPCODE_ID=" + dsadseRequest.zipcodeid + ",PINCODE=" + dsadseRequest.pincode + " where dsa_id = " + dsadseRequest.DSA_ID + " and firm_id = " + dsadseRequest.FIRM_ID + "");

                    _CMD.Add("Delete from DSA_BRANCH_DETAILS where dsa_id = " + dsadseRequest.DSA_ID + "  and firm_id = " + dsadseRequest.FIRM_ID + "");                     
                    for (int count = 0; count <= dsadseRequest.BRANCH_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DSA_BRANCH_DETAILS(FIRM_ID,DSA_ID,DSA_DTLS_ID,BRANCH_ID,MODIFIED_BY,MODIFIED_DATE)values(" + dsadseRequest.FIRM_ID + "," + dsadseRequest.DSA_ID + "," + dsa_branch_id + "," + dsadseRequest.BRANCH_DETAILS[count].BRANCH_ID + ",'" + dsadseRequest.MODIFIED_BY + "',sysdate)");
                        dsa_branch_id += 1;
                    }                       
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        dsaDseResponse.status.code = APIStatus.success;
                        dsaDseResponse.status.message = "Success";
                        dsaDseResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        dsaDseResponse.status.code = APIStatus.failed;
                        dsaDseResponse.status.message = "Insertion Failed";
                        dsaDseResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    dsaDseResponse.status.code = APIStatus.alreadyExist;
                    dsaDseResponse.status.message = "Dsa name already exists";
                    dsaDseResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                dsaDseResponse.status.flag = ProcessStatus.failed;
                dsaDseResponse.status.code = APIStatus.exception;
                dsaDseResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DSADSE/UpdateDSA", dsadseRequest.ToString(), ex.Message.ToString(), null);

            }
            return dsaDseResponse;
        }
        public DSAResponse DeleteDSAData(DSARequest dsadseRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DSAResponse dSADSEResponse = new DSAResponse();
            if (dsadseRequest.DSA_ID == 0)
            {
                dSADSEResponse.status.flag = ProcessStatus.failed;
                dSADSEResponse.status.code = APIStatus.invalidParameterValue;
                dSADSEResponse.status.message = "invalid dsa id";
                return dSADSEResponse;
            }
            if (dsadseRequest.MODIFIED_BY == string.Empty)
            {
                dSADSEResponse.status.flag = ProcessStatus.failed;
                dSADSEResponse.status.code = APIStatus.invalidParameterValue;
                dSADSEResponse.status.message = "Please enter Modified By";
                return dSADSEResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into DSA_DSE_DETAILS_HIS select * from DSA_DSE_DETAILS where dsa_id = " + dsadseRequest.DSA_ID + " and firm_id = " + dsadseRequest.FIRM_ID + "");
                _CMD.Add("insert into DSA_BRANCH_DETAILS_HIS select * from DSA_BRANCH_DETAILS where dsa_id = " + dsadseRequest.DSA_ID + "  and firm_id = " + dsadseRequest.FIRM_ID + "");

                _CMD.Add("update DSA_DSE_DETAILS set STATUS_ID = " + dsadseRequest.STATUS_ID + ",MODIFIED_BY = '" + dsadseRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where dsa_id = " + dsadseRequest.DSA_ID + " and firm_id = " + dsadseRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    dSADSEResponse.status.code = APIStatus.success;
                    dSADSEResponse.status.message = "Success";
                    dSADSEResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dSADSEResponse.status.code = APIStatus.failed;
                    dSADSEResponse.status.message = "Deletion Failed";
                    dSADSEResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                dSADSEResponse.status.flag = ProcessStatus.failed;
                dSADSEResponse.status.code = APIStatus.exception;
                dSADSEResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DSADSE/DeleteDSA", dsadseRequest.ToString(), ex.Message.ToString(), null);

            }
            return dSADSEResponse;
        }
        public DSAResponse GetDSAData(GeneralRequest _generalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DSAResponse dsaResponse = new DSAResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {
                string query = "select t1.FIRM_ID,t1.DSA_ID,t1.DSA_NAME,t1.DSA_CODE,t1.ADDRESS,t1.CONTACTNO,t1.EMAILID," +
                    "t1.PANNO,t1.GST_TYPE,t1.GSTNO,t1.IDENTITY_TYPE_ID,t1.IDENTITY_NO,t1.AGENT_TYPE,t1.AGENT_ID,t1.PRODUCT_ID,t1.LIMIT,t1.INCENTIVE_PER,t1.GL_ACCOUNT_NO,t1.SUB_ACC_NO,t1.valid_date," +
                     "t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE, t1.COUNTRY_ID,t1.STATE_ID,t1.DISTRICT_ID,t1.ZIPCODE_ID,t1.PINCODE from DSA_DSE_DETAILS t1 where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id=" + _generalRequest.PRODUCT_ID + " order by t1.DSA_NAME";



                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 12;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<CommonMasterProperties> gstTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
              

                LoansManager loansManager = new LoansManager();
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<DSADSEProperties> dSAdSEPList = objDbConnectionHandler.GetRecords<DSADSEProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (statusList.Count() > 0)
                {
                    dsaResponse.statusList = statusList;                  
                    dsaResponse.accountNoList = accountList;
                    dsaResponse.dSADSEPList = dSAdSEPList;
                    dsaResponse.gstTypeList = gstTypeList;
                    dsaResponse.status.code = APIStatus.success;
                    dsaResponse.status.message = "Success";
                    dsaResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dsaResponse.status.code = APIStatus.no_Data_Found;
                    dsaResponse.status.message = "No Data Found";
                    dsaResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dsaResponse.status.flag = ProcessStatus.failed;
                dsaResponse.status.code = APIStatus.exception;
                dsaResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DSADSE/getDSAData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dsaResponse;
        }

        public DSABranchResponse GetDSABranchDtls(FirmRequest _firmRequest, int dsaID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            DSABranchResponse dsaBranchResponse = new DSABranchResponse();
            if (dsaID == 0)
            {
                dsaBranchResponse.status.flag = ProcessStatus.failed;
                dsaBranchResponse.status.code = APIStatus.invalidParameterValue;
                dsaBranchResponse.status.message = "invalid dsa id";
                return dsaBranchResponse;
            }
            try
            {
                string query = "select t1.BRANCH_ID,t2.BRANCH_NAME from dsa_branch_details t1,branch_master t2 where t1.Branch_ID = t2.Branch_ID and t1.dsa_id = " + dsaID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.BRANCH_NAME";
                List<DsaBranchProperties> dsaBranchDtls = objDbConnectionHandler.GetRecords<DsaBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dsaBranchDtls.Count() > 0)
                {
                    dsaBranchResponse.dsaBranchList = dsaBranchDtls;
                    dsaBranchResponse.status.code = APIStatus.success;
                    dsaBranchResponse.status.message = "Success";
                    dsaBranchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dsaBranchResponse.status.code = APIStatus.no_Data_Found;
                    dsaBranchResponse.status.message = "No Data Found";
                    dsaBranchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dsaBranchResponse.status.flag = ProcessStatus.failed;
                dsaBranchResponse.status.code = APIStatus.exception;
                dsaBranchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DSADSE/getDSABranchData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return dsaBranchResponse;
        }

        public DSAAgentResponse GetDSAAgentDtls()
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DSAAgentResponse dsaAgentResponse = new DSAAgentResponse();
       
            try
            {
                string query = "select DSA_ID as Agent_TYPE,DSA_NAME as Agent_ID from dsa_dse_details where agent_type=1";
                List<DsaAgentProperties> dsaAgentDtls = objDbConnectionHandler.GetRecords<DsaAgentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dsaAgentDtls.Count() > 0)
                {
                    dsaAgentResponse.dsaAgentList = dsaAgentDtls;
                    dsaAgentResponse.status.code = APIStatus.success;
                    dsaAgentResponse.status.message = "Success";
                    dsaAgentResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dsaAgentResponse.status.code = APIStatus.no_Data_Found;
                    dsaAgentResponse.status.message = "No Data Found";
                    dsaAgentResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dsaAgentResponse.status.flag = ProcessStatus.failed;
                dsaAgentResponse.status.code = APIStatus.exception;
                dsaAgentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DSADSE/getDSAAgentData", "" , ex.Message.ToString(), null);

            }
            return dsaAgentResponse;
        }
    }
}
