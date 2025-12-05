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
namespace LMSAPI.V1.BLL
{
    public class IdentityTypeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public IdentityTypeResponse GetIdentityType(FirmRequest _firmRequest,int flag)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            IdentityTypeResponse identityTypeResponse = new IdentityTypeResponse();
                    
            GeneralManager generalManager = new GeneralManager();
            
            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            string query = string.Empty;
            try
            {
                if(flag ==1)
                    query = "select t1.identity_type_id,t1.identity_type from identity_type_master t1 where (status_id = 1 or status_id = 3) order by t1.identity_type";
                else
                    query = "select t1.IDENTITY_TYPE_ID,t1.IDENTITY_TYPE,t1.VALIDITY,t1.MAXLENGTH,t1.DATA_TYPE,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from identity_type_master t1 order by t1.IDENTITY_TYPE";
                List<IdentityTypeProperties> identityTypeList = objDbConnectionHandler.GetRecords<IdentityTypeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                              
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;

                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 66;
              
                List<CommonMasterProperties> datatypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();         
                commonMasterRequest.COMMON_DATA_TYPE_ID = 67;
               
                List<CommonMasterProperties> usedforList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                if (identityTypeList.Count() > 0 || datatypeList.Count() > 0 || usedforList.Count() > 0)
                {
                    identityTypeResponse.usedForList = usedforList;
                    identityTypeResponse.datatypeList = datatypeList;
                    identityTypeResponse.statusList = statusList;
                    identityTypeResponse.identityList = identityTypeList;
                    identityTypeResponse.status.code = APIStatus.success;
                    identityTypeResponse.status.message = "Success";
                    identityTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    identityTypeResponse.status.code = APIStatus.no_Data_Found;
                    identityTypeResponse.status.message = "No Data Found";
                    identityTypeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.exception;
                identityTypeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("IdentityType/getIdentityType", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return identityTypeResponse;
        }

        public IdentityTypeDetailResponse GetIdentityTypeDetails(int identityTypeID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            IdentityTypeDetailResponse identityTypeDetailResponse = new IdentityTypeDetailResponse();
            if (identityTypeID == 0)
            {
                identityTypeDetailResponse.status.flag = ProcessStatus.failed;
                identityTypeDetailResponse.status.code = APIStatus.invalidParameterValue;
                identityTypeDetailResponse.status.message = "invalid identity type id";
                return identityTypeDetailResponse;
            }
            try
            {
                string query = "select t1.USED_FOR from identity_type_details t1 where and t1.identity_type_id = " + identityTypeID + " order by  t1.USED_FOR";
                List<IdentityTypeDetailProperties> identityTypeDtls = objDbConnectionHandler.GetRecords<IdentityTypeDetailProperties>(query, DbConnectionHandler.SQLMode.Query, null);               
                if (identityTypeDtls.Count() > 0)
                {
                    identityTypeDetailResponse.identityTypeDetailList = identityTypeDtls;
                    identityTypeDetailResponse.status.code = APIStatus.success;
                    identityTypeDetailResponse.status.message = "Success";
                    identityTypeDetailResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    identityTypeDetailResponse.status.code = APIStatus.no_Data_Found;
                    identityTypeDetailResponse.status.message = "No Data Found";
                    identityTypeDetailResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                identityTypeDetailResponse.status.flag = ProcessStatus.failed;
                identityTypeDetailResponse.status.code = APIStatus.exception;
                identityTypeDetailResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("IdentityType/getIdentityTypeDetails", "" , ex.Message.ToString(), null);

            }
            return identityTypeDetailResponse;
        }            
        public IdentityTypeResponse AddIdentityType(IdentityTypeRequest _identityTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            IdentityTypeResponse identityTypeResponse = new IdentityTypeResponse();           
            try
            {
                int identity_type_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 42 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                int identity_type_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 43 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 42");
                _CMD.Add("update key_master set value = value+" + _identityTypeRequest.IDENTITY_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 43");
                _CMD.Add("insert into identity_type_master(IDENTITY_TYPE_ID,IDENTITY_TYPE,VALIDITY,MAXLENGTH,DATA_TYPE,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + identity_type_id + ",upper('" + _identityTypeRequest.IDENTITY_TYPE + "')," + _identityTypeRequest.VALIDITY + "," + _identityTypeRequest.MAXLENGTH + ",upper('" + _identityTypeRequest.DATA_TYPE + "')," + _identityTypeRequest.STATUS_ID + ",'" + _identityTypeRequest.ENTERED_BY + "',  sysdate)");
                for(int count = 0;count<=_identityTypeRequest.IDENTITY_DETAILS.Count() - 1;count++)
                { 
                    _CMD.Add("insert into identity_type_Details(IDENTITY_TYPE_DTLS_ID,IDENTITY_TYPE_ID,USED_FOR,ENTERED_BY,ENTERED_DATE)values(" + identity_type_dtl_id + "," + identity_type_id + "," + _identityTypeRequest.IDENTITY_DETAILS[count].USED_FOR + ",'" + _identityTypeRequest.ENTERED_BY + "',sysdate)");
                    identity_type_dtl_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    identityTypeResponse.status.code = APIStatus.success;
                    identityTypeResponse.status.message = "Success";
                    identityTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    identityTypeResponse.status.code = APIStatus.failed;
                    identityTypeResponse.status.message = "Insertion Failed";
                    identityTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.exception;
                identityTypeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("IdentityType", _identityTypeRequest.ToString(), ex.Message.ToString(), null);

            }
            return identityTypeResponse;
        }
        public IdentityTypeResponse UpdateIdentityType(IdentityTypeRequest _identityTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            IdentityTypeResponse identityTypeResponse = new IdentityTypeResponse();
            if (_identityTypeRequest.IDENTITY_TYPE_ID == 0)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.invalidParameterValue;
                identityTypeResponse.status.message = "invalid identity type id";
                return identityTypeResponse;
            }
            if (_identityTypeRequest.MODIFIED_BY == string.Empty)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.invalidParameterValue;
                identityTypeResponse.status.message = "Please enter Modified By";
                return identityTypeResponse;
            }
            try
            {
               
                int identity_type_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 43 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into identity_type_master_his select * from identity_type_master where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                _CMD.Add("insert into identity_type_Detail_his select * from identity_type_Details where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                _CMD.Add("update key_master set value = value+" + _identityTypeRequest.IDENTITY_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 43");
                _CMD.Add("update identity_type_master set IDENTITY_TYPE = upper('" + _identityTypeRequest.IDENTITY_TYPE + "'),VALIDITY = " + _identityTypeRequest.VALIDITY + ",MAXLENGTH = " + _identityTypeRequest.MAXLENGTH + ",DATA_TYPE = upper('" + _identityTypeRequest.DATA_TYPE + "'),STATUS_ID = " + _identityTypeRequest.STATUS_ID + ",MODIFIED_BY = '" + _identityTypeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                _CMD.Add("Delete from identity_type_Details where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                for (int count = 0; count <= _identityTypeRequest.IDENTITY_DETAILS.Count() - 1; count++)
                {
                    _CMD.Add("insert into identity_type_Details(IDENTITY_TYPE_DTLS_ID,IDENTITY_TYPE_ID,USED_FOR,ENTERED_BY,ENTERED_DATE)values(" + identity_type_dtl_id + "," + _identityTypeRequest.IDENTITY_TYPE_ID + "," + _identityTypeRequest.IDENTITY_DETAILS[count].USED_FOR + ",'" + _identityTypeRequest.ENTERED_BY + "',sysdate)");
                    identity_type_dtl_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    identityTypeResponse.status.code = APIStatus.success;
                    identityTypeResponse.status.message = "Success";
                    identityTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    identityTypeResponse.status.code = APIStatus.failed;
                    identityTypeResponse.status.message = "Insertion Failed";
                    identityTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.exception;
                identityTypeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("IdentityType/UpdateIdentityType", _identityTypeRequest.ToString(), ex.Message.ToString(), null);

            }
            return identityTypeResponse;
        }
        public IdentityTypeResponse DeleteIdentityType(IdentityTypeRequest _identityTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            IdentityTypeResponse identityTypeResponse = new IdentityTypeResponse();
            if (_identityTypeRequest.IDENTITY_TYPE_ID == 0)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.invalidParameterValue;
                identityTypeResponse.status.message = "invalid identity type id";
                return identityTypeResponse;
            }
            if (_identityTypeRequest.MODIFIED_BY == string.Empty)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.invalidParameterValue;
                identityTypeResponse.status.message = "Please enter Modified By";
                return identityTypeResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into identity_type_master_his select * from identity_type_master where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                _CMD.Add("insert into identity_type_Detail_his select * from identity_type_Details where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                _CMD.Add("update identity_type_master set STATUS_ID = " + _identityTypeRequest.STATUS_ID + ",MODIFIED_BY = '" + _identityTypeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where IDENTITY_TYPE_ID = " + _identityTypeRequest.IDENTITY_TYPE_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    identityTypeResponse.status.code = APIStatus.success;
                    identityTypeResponse.status.message = "Success";
                    identityTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    identityTypeResponse.status.code = APIStatus.failed;
                    identityTypeResponse.status.message = "Deletion Failed";
                    identityTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                identityTypeResponse.status.flag = ProcessStatus.failed;
                identityTypeResponse.status.code = APIStatus.exception;
                identityTypeResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("IdentityType/DeleteIdentityType", _identityTypeRequest.ToString(), ex.Message.ToString(), null);

            }
            return identityTypeResponse;
        }
    }
}
