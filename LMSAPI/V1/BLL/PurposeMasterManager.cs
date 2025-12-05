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
    public class PurposeMasterManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PurposeMasterResponse GetPurposeDetails(FirmRequest _firmRequest,int flag)
        {
            PurposeMasterResponse purposeMasterResponse = new PurposeMasterResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {   
                if (flag ==1)
                    query = "select purpose_id,purpose_name from loan_purpose where (status_id = 1 or status_id = 3) and firm_id = " + _firmRequest.FIRM_ID + " order by purpose_name";
                else
                    query = "select t1.purpose_id,t1.purpose_name,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from loan_purpose t1 where t1.firm_id = " + _firmRequest.FIRM_ID + " order by t1.purpose_name";

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                List<PurposeMasterProperties> purposeList = objDbConnectionHandler.GetRecords<PurposeMasterProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (purposeList.Count() > 0)
                {
                    purposeMasterResponse.purposeList = purposeList;
                    purposeMasterResponse.statusList = statusList;                
                    purposeMasterResponse.status.code = APIStatus.success;
                    purposeMasterResponse.status.message = "Success";
                    purposeMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    purposeMasterResponse.status.code = APIStatus.no_Data_Found;
                    purposeMasterResponse.status.message = "No Data Found";
                    purposeMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.exception;
                purposeMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Purpose/getPurpose", _firmRequest.ToString(), ex.Message, null);

            }
            return purposeMasterResponse;
        }
        public PurposeMasterResponse GetPurposeProductDtls(int purpose_id, FirmRequest _firmRequest)
        {
            PurposeMasterResponse purposeMasterResponse = new PurposeMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t1.product_id,t2.product_name from loan_purpose_dtls t1 inner join product_master t2 on t1.product_id = t2.product_id where t1.purpose_id = " + purpose_id + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.product_name";
                List<PurposeDtlsProperties> purposeDtlList = objDbConnectionHandler.GetRecords<PurposeDtlsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (purposeDtlList.Count() > 0)
                {
                    purposeMasterResponse.purposeDtlsList = purposeDtlList;
                    purposeMasterResponse.status.code = APIStatus.success;
                    purposeMasterResponse.status.message = "Success";
                    purposeMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    purposeMasterResponse.status.code = APIStatus.no_Data_Found;
                    purposeMasterResponse.status.message = "No Data Found";
                    purposeMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.exception;
                purposeMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Purpose/getPurposeProductDtls", _firmRequest.ToString(), ex.Message, null);
            }
            return purposeMasterResponse;
        }
        public PurposeMasterResponse AddPurpose(PurposeMasterRequest _purposeMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            PurposeMasterResponse purposeMasterResponse = new PurposeMasterResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_purpose where firm_id = " + _purposeMasterRequest.FIRM_ID + " and upper(PURPOSE_NAME)=upper('" + _purposeMasterRequest.PURPOSE_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int purpose_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 88 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                    int purpose_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 89 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 88 ");
                    _CMD.Add("update key_master set value = value+" + _purposeMasterRequest.PURPOSE_PRODUCT_DETAILS.Count() + "  where firm_id=0 and branch_id=0 and module_id=3 and key_id= 89");

                    _CMD.Add("insert into loan_purpose(FIRM_ID,PURPOSE_ID,PURPOSE_NAME," +
                        "STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _purposeMasterRequest.FIRM_ID + "," + purpose_id + ",upper('" + _purposeMasterRequest.PURPOSE_NAME + "')," +
                        "" + _purposeMasterRequest.STATUS_ID + ",'" + _purposeMasterRequest.ENTERED_BY + "',  sysdate)");

                    if (_purposeMasterRequest.PURPOSE_PRODUCT_DETAILS[0].PRODUCT_ID > 0)
                    {
                        for (int count = 0; count <= _purposeMasterRequest.PURPOSE_PRODUCT_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into loan_purpose_dtls(FIRM_ID,PURPOSE_DTLS_ID,PURPOSE_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _purposeMasterRequest.FIRM_ID + "," + purpose_dtls_id + "," + purpose_id + "," + _purposeMasterRequest.PURPOSE_PRODUCT_DETAILS[count].PRODUCT_ID + ",'" + _purposeMasterRequest.ENTERED_BY + "',sysdate)");
                            purpose_dtls_id += 1;
                        }
                    }

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        purposeMasterResponse.PURPOSE_ID = purpose_id;
                        purposeMasterResponse.status.code = APIStatus.success;
                        purposeMasterResponse.status.message = "Success";
                        purposeMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        purposeMasterResponse.status.code = APIStatus.failed;
                        purposeMasterResponse.status.message = "Insertion Failed";
                        purposeMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    purposeMasterResponse.status.code = APIStatus.alreadyExist;
                    purposeMasterResponse.status.message = "Purpose name already exists";
                    purposeMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.exception;
                purposeMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Purpose/AddPurpose", _purposeMasterRequest.ToString(), ex.Message, null);
            }
            return purposeMasterResponse;
        }
        public PurposeMasterResponse UpdatePurpose(PurposeMasterRequest _purposeMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            PurposeMasterResponse purposeMasterResponse = new PurposeMasterResponse();
            if (_purposeMasterRequest.PURPOSE_ID == 0)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.invalidParameterValue;
                purposeMasterResponse.status.message = "invalid purpose id";
                return purposeMasterResponse;
            }
            if (_purposeMasterRequest.MODIFIED_BY == string.Empty)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.invalidParameterValue;
                purposeMasterResponse.status.message = "Please enter Modified By";
                return purposeMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_purpose where firm_id = " + _purposeMasterRequest.FIRM_ID + " and upper(PURPOSE_NAME)=upper('" + _purposeMasterRequest.PURPOSE_NAME + "') and purpose_id != " + _purposeMasterRequest.PURPOSE_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    int purpose_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 89 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    _CMD.Add("update key_master set value = value+" + _purposeMasterRequest.PURPOSE_PRODUCT_DETAILS.Count() + "  where firm_id=0 and branch_id=0 and module_id=3 and key_id= 89 ");
                    _CMD.Add("insert into loan_purpose_his select * from loan_purpose where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + " and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                    _CMD.Add("insert into loan_purpose_dtls_his select * from loan_purpose_dtls where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + " and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                    _CMD.Add("update loan_purpose set purpose_name = upper('" + _purposeMasterRequest.PURPOSE_NAME + "'),STATUS_ID = " + _purposeMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _purposeMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + " and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                    _CMD.Add("Delete from loan_purpose_dtls where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + "  and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                    if (_purposeMasterRequest.PURPOSE_PRODUCT_DETAILS[0].PRODUCT_ID > 0)
                    {
                        for (int count = 0; count <= _purposeMasterRequest.PURPOSE_PRODUCT_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into loan_purpose_dtls(FIRM_ID,PURPOSE_DTLS_ID,PURPOSE_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _purposeMasterRequest.FIRM_ID + "," + purpose_dtls_id + "," + _purposeMasterRequest.PURPOSE_ID + "," + _purposeMasterRequest.PURPOSE_PRODUCT_DETAILS[count].PRODUCT_ID + ",'" + _purposeMasterRequest.ENTERED_BY + "',sysdate)");
                            purpose_dtls_id += 1;
                        }
                    }


                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        purposeMasterResponse.status.code = APIStatus.success;
                        purposeMasterResponse.status.message = "Success";
                        purposeMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        purposeMasterResponse.status.code = APIStatus.failed;
                        purposeMasterResponse.status.message = "Insertion Failed";
                        purposeMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    purposeMasterResponse.status.code = APIStatus.alreadyExist;
                    purposeMasterResponse.status.message = "Purpose name already exists";
                    purposeMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.exception;
                purposeMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Purpose/UpdatePurpose", _purposeMasterRequest.ToString(), ex.Message, null);
            }
            return purposeMasterResponse;
        }
        public PurposeMasterResponse DeletePurpose(PurposeMasterRequest _purposeMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            PurposeMasterResponse purposeMasterResponse = new PurposeMasterResponse();
            if (_purposeMasterRequest.PURPOSE_ID == 0)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.invalidParameterValue;
                purposeMasterResponse.status.message = "invalid purpose id";
                return purposeMasterResponse;
            }
            if (_purposeMasterRequest.MODIFIED_BY == string.Empty)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.invalidParameterValue;
                purposeMasterResponse.status.message = "Please enter Modified By";
                return purposeMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into loan_purpose_his select * from loan_purpose where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + " and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                _CMD.Add("insert into loan_purpose_dtls_his select * from loan_purpose_dtls where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + " and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                _CMD.Add("update loan_purpose set STATUS_ID = " + _purposeMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _purposeMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where purpose_id = " + _purposeMasterRequest.PURPOSE_ID + " and firm_id = " + _purposeMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    purposeMasterResponse.status.code = APIStatus.success;
                    purposeMasterResponse.status.message = "Success";
                    purposeMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    purposeMasterResponse.status.code = APIStatus.failed;
                    purposeMasterResponse.status.message = "Deletion Failed";
                    purposeMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                purposeMasterResponse.status.flag = ProcessStatus.failed;
                purposeMasterResponse.status.code = APIStatus.exception;
                purposeMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Purpose/DeletePurpose", _purposeMasterRequest.ToString(), ex.Message, null);
            }
            return purposeMasterResponse;
        }
    }
}
