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
    public class VerificationTypeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public VerificationTypeResponse GetVerificationTypeDetails(int flag,GeneralRequest _generalRequest,int type)
        {
            VerificationTypeResponse verificationTypeResponse = new VerificationTypeResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                    query = "select Verification_type_id, Verification_type from  Verification_type_master where (status_id = 1 or status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " and type = " + type + " order by Verification_type";
                else
                {
                    query = "select t1.Verification_type_ID,t1.Verification_type,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from  Verification_type_master t1  where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.Verification_type";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<VerificationTypeProperties> verificationTypeList = objDbConnectionHandler.GetRecords<VerificationTypeProperties>(query, DbConnectionHandler.SQLMode.Query,null);
                if (verificationTypeList.Count() > 0 || statusList.Count() > 0)
                {
                    verificationTypeResponse.VerificationTypeList = verificationTypeList;
                    verificationTypeResponse.statusList = statusList;
                    verificationTypeResponse.status.code = APIStatus.success;
                    verificationTypeResponse.status.message = "Success";
                    verificationTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    verificationTypeResponse.status.code = APIStatus.no_Data_Found;
                    verificationTypeResponse.status.message = "No Data Found";
                    verificationTypeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.exception;
                verificationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("VerificationType", _generalRequest.ToString(), ex.Message, null);

            }
            return verificationTypeResponse;
        }
        public VerificationTypeResponse AddVerificationType(VerificationTypeRequest _verificationTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            VerificationTypeResponse verificationTypeResponse = new VerificationTypeResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from Verification_type_master where firm_id = " + _verificationTypeRequest.FIRM_ID + " and product_id = " + _verificationTypeRequest.PRODUCT_ID + " and upper(Verification_type)=upper('" + _verificationTypeRequest.VERIFICATION_TYPE + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int verification_type_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 21 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 21");
                    _CMD.Add("insert into Verification_type_master(FIRM_ID,Verification_type_ID,Verification_type,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _verificationTypeRequest.FIRM_ID + "," + verification_type_id + ",upper('" + _verificationTypeRequest.VERIFICATION_TYPE + "')," + _verificationTypeRequest.STATUS_ID + ",'" + _verificationTypeRequest.ENTERED_BY + "',sysdate)");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        verificationTypeResponse.status.code = APIStatus.success;
                        verificationTypeResponse.status.message = "Success";
                        verificationTypeResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        verificationTypeResponse.status.code = APIStatus.failed;
                        verificationTypeResponse.status.message = "Insertion Failed";
                        verificationTypeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    verificationTypeResponse.status.code = APIStatus.alreadyExist;
                    verificationTypeResponse.status.message = "Verification type already exists";
                    verificationTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.exception;
                verificationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("VerificationType", _verificationTypeRequest.ToString(), ex.Message, null);
            }
            return verificationTypeResponse;
        }
        public VerificationTypeResponse UpdateVerificationType(VerificationTypeRequest _verificationTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            VerificationTypeResponse verificationTypeResponse = new VerificationTypeResponse();
            if (_verificationTypeRequest.VERIFICATION_TYPE_ID == 0)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.invalidParameterValue;
                verificationTypeResponse.status.message = "invalid verification id";
                return verificationTypeResponse;
            }
            if (_verificationTypeRequest.MODIFIED_BY == string.Empty)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.invalidParameterValue;
                verificationTypeResponse.status.message = "Please enter Modified By";
                return verificationTypeResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from Verification_type_master where firm_id = " + _verificationTypeRequest.FIRM_ID + " and product_id = " + _verificationTypeRequest.PRODUCT_ID + " and upper(Verification_type)=upper('" + _verificationTypeRequest.VERIFICATION_TYPE + "') and VERIFICATION_TYPE_id != " + _verificationTypeRequest.VERIFICATION_TYPE_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO VERIFICATION_TYPE_MASTER_his select * from VERIFICATION_TYPE_MASTER where VERIFICATION_TYPE_id = " + _verificationTypeRequest.VERIFICATION_TYPE_ID + " and firm_id = " + _verificationTypeRequest.FIRM_ID + "");
                    _CMD.Add("update VERIFICATION_TYPE_MASTER set VERIFICATION_TYPE=upper('" + _verificationTypeRequest.VERIFICATION_TYPE + "'),STATUS_ID = " + _verificationTypeRequest.STATUS_ID + ",MODIFIED_BY = '" + _verificationTypeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where VERIFICATION_TYPE_ID = " + _verificationTypeRequest.VERIFICATION_TYPE_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        verificationTypeResponse.status.code = APIStatus.success;
                        verificationTypeResponse.status.message = "Success";
                        verificationTypeResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        verificationTypeResponse.status.code = APIStatus.failed;
                        verificationTypeResponse.status.message = "Updation Failed";
                        verificationTypeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    verificationTypeResponse.status.code = APIStatus.alreadyExist;
                    verificationTypeResponse.status.message = "Verification type already exists";
                    verificationTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.exception;
                verificationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("VerificationType/UpdateVerificationType", _verificationTypeRequest.ToString(), ex.Message, null);
            }
            return verificationTypeResponse;
        }

        public VerificationTypeResponse DeleteVerificationType(VerificationTypeRequest _verificationTypeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            VerificationTypeResponse verificationTypeResponse = new VerificationTypeResponse();
            if (_verificationTypeRequest.VERIFICATION_TYPE_ID == 0)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.invalidParameterValue;
                verificationTypeResponse.status.message = "invalid Verification type id";
                return verificationTypeResponse;
            }
            if (_verificationTypeRequest.MODIFIED_BY == string.Empty)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.invalidParameterValue;
                verificationTypeResponse.status.message = "Please enter Modified By";
                return verificationTypeResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO VERIFICATION_TYPE_MASTER_HIS select * from VERIFICATION_TYPE_MASTER where VERIFICATION_TYPE_id = " + _verificationTypeRequest.VERIFICATION_TYPE_ID + " and firm_id = " + _verificationTypeRequest.FIRM_ID + "");
                _CMD.Add("update VERIFICATION_TYPE_MASTER set STATUS_ID = " + _verificationTypeRequest.STATUS_ID + ",MODIFIED_BY = '" + _verificationTypeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where VERIFICATION_TYPE_id = " + _verificationTypeRequest.VERIFICATION_TYPE_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    verificationTypeResponse.status.code = APIStatus.success;
                    verificationTypeResponse.status.message = "Success";
                    verificationTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    verificationTypeResponse.status.code = APIStatus.failed;
                    verificationTypeResponse.status.message = "Deletion Failed";
                    verificationTypeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                verificationTypeResponse.status.flag = ProcessStatus.failed;
                verificationTypeResponse.status.code = APIStatus.exception;
                verificationTypeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("VerificationType/DeleteVerificationType", _verificationTypeRequest.ToString(), ex.Message, null);
            }
            return verificationTypeResponse;
        }
    }
}
