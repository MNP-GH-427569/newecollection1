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
    public class BankMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public BankMasterResponse GetBankDetails(FirmRequest _firmRequest,int flag)
        {
            BankMasterResponse bankMasterResponse = new BankMasterResponse();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                    query = "select BANK_ID,BANK_NAME from bank_master where (status_id = 1 or status_id = 3) and firm_id = " + _firmRequest.FIRM_ID + " order by BANK_NAME";
                else
                {
                    query = "select t1.BANK_ID,t1.BANK_NAME,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE  from bank_master t1 where firm_id = " + _firmRequest.FIRM_ID + " order by t1.BANK_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<BankMasterProperties> bankList = objDbConnectionHandler.GetRecords<BankMasterProperties>(query, DbConnectionHandler.SQLMode.Query,null);                
                if (bankList.Count() > 0 || statusList.Count() >0)
                {
                    bankMasterResponse.bankList = bankList;
                    bankMasterResponse.statusList = statusList;
                    bankMasterResponse.status.code = APIStatus.success;
                    bankMasterResponse.status.message = "Success";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    bankMasterResponse.status.code = APIStatus.no_Data_Found;
                    bankMasterResponse.status.message = "No Data Found";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.exception;
                bankMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Bank/getBankData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return bankMasterResponse;
        }
        public BankMasterResponse GetBankBranchDetails(int bankID)
        {
            BankMasterResponse bankMasterResponse = new BankMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select BRANCH,IFSC_CODE,BANK_BRANCH_ID from bank_branch_details where bank_id = " + bankID + " order by BRANCH";
                List<BankBranchDetailsProperties> bankBranchList = objDbConnectionHandler.GetRecords<BankBranchDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (bankBranchList.Count() > 0)
                {
                    bankMasterResponse.bankBranchList = bankBranchList;
                    bankMasterResponse.status.code = APIStatus.success;
                    bankMasterResponse.status.message = "Success";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    bankMasterResponse.status.code = APIStatus.no_Data_Found;
                    bankMasterResponse.status.message = "No Data Found";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.exception;
                bankMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Bank/getBankBranchData", bankID.ToString(), ex.Message.ToString(), null);

            }
            return bankMasterResponse;
        }
        public BankMasterResponse GetBankDetails(string ifscCode)
        {
            BankMasterResponse bankMasterResponse = new BankMasterResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select t1.bank_name,t2.branch,t1.bank_id, t2.bank_branch_id from bank_master t1,bank_branch_details t2 where t1.bank_id = t2.bank_id and t2.ifsc_code = upper('" + ifscCode + "') order by bank_name";
                List<BankBranchDetailsProperties> bankBranchList = objDbConnectionHandler.GetRecords<BankBranchDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (bankBranchList.Count() > 0)
                {
                    bankMasterResponse.bankBranchList = bankBranchList;
                    bankMasterResponse.status.code = APIStatus.success;
                    bankMasterResponse.status.message = "Success";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    bankMasterResponse.status.code = APIStatus.no_Data_Found;
                    bankMasterResponse.status.message = "Invalid IFSC code";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.exception;
                bankMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Bank/getBankDetails", ifscCode.ToString(), ex.Message.ToString(), null);

            }
            return bankMasterResponse;
        }
        public BankMasterResponse AddBankData(BankMasterRequest _bankMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            BankMasterResponse bankMasterResponse = new BankMasterResponse();
            try
            {
                int flag = 0;
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from bank_master where firm_id = " + _bankMasterRequest.FIRM_ID + " and upper(BANK_NAME)=upper('" + _bankMasterRequest.BANK_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int bank_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 15 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int bank_branch_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 16 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 15");
                    _CMD.Add("update key_master set value = value+" + _bankMasterRequest.BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 16");
                    _CMD.Add("insert into bank_master(FIRM_ID,BANK_ID,BANK_NAME,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _bankMasterRequest.FIRM_ID + "," + bank_id + ",upper('" + _bankMasterRequest.BANK_NAME + "')," + _bankMasterRequest.STATUS_ID + ",'" + _bankMasterRequest.ENTERED_BY + "',  sysdate)");
                    for (int count = 0; count <= _bankMasterRequest.BRANCH_DETAILS.Count() - 1; count++)
                    {
                        cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from bank_branch_details where firm_id = " + _bankMasterRequest.FIRM_ID + " and upper(IFSC_CODE)=upper('" + _bankMasterRequest.BRANCH_DETAILS[count].IFSC_CODE + "')", DbConnectionHandler.SQLMode.Query, null);
                        if (cnt == 0)
                        {
                            _CMD.Add("insert into bank_branch_details(FIRM_ID,BANK_BRANCH_ID,BANK_ID,BRANCH,IFSC_CODE,ENTERED_BY,ENTERED_DATE)values(" + _bankMasterRequest.FIRM_ID + "," + bank_branch_dtls_id + "," + bank_id + ",upper('" + _bankMasterRequest.BRANCH_DETAILS[count].BRANCH + "'),upper('" + _bankMasterRequest.BRANCH_DETAILS[count].IFSC_CODE + "'),'" + _bankMasterRequest.ENTERED_BY + "',sysdate)");
                            bank_branch_dtls_id += 1;
                        }
                        else
                            flag = 1;
                    }
                    if (flag == 0)
                    {
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            bankMasterResponse.status.code = APIStatus.success;
                            bankMasterResponse.status.message = "Success";
                            bankMasterResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            bankMasterResponse.status.code = APIStatus.failed;
                            bankMasterResponse.status.message = "Insertion Failed";
                            bankMasterResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        bankMasterResponse.status.code = APIStatus.alreadyExist;
                        bankMasterResponse.status.message = "IFSC Code already exists";
                        bankMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    bankMasterResponse.status.code = APIStatus.alreadyExist;
                    bankMasterResponse.status.message = "Bank already exists";
                    bankMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.exception;
                bankMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Bank", _bankMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return bankMasterResponse;
        }
        public BankMasterResponse UpdateBankData(BankMasterRequest _bankMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            BankMasterResponse bankMasterResponse = new BankMasterResponse();
            if (_bankMasterRequest.BANK_ID == 0)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.invalidParameterValue;
                bankMasterResponse.status.message = "invalid bank id";
                return bankMasterResponse;
            }
            if (_bankMasterRequest.MODIFIED_BY == string.Empty)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.invalidParameterValue;
                bankMasterResponse.status.message = "Please enter Modified By";
                return bankMasterResponse;
            }
            try
            {
                int flag = 0;
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from bank_master where firm_id = " + _bankMasterRequest.FIRM_ID + " and upper(BANK_NAME)=upper('" + _bankMasterRequest.BANK_NAME + "') and bank_id != " + _bankMasterRequest.BANK_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                  
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    _CMD.Add("insert into bank_master_his select * from bank_master where bank_id = " + _bankMasterRequest.BANK_ID + " and firm_id = " + _bankMasterRequest.FIRM_ID + "");
                    _CMD.Add("insert into bank_branch_details_his select * from bank_branch_details where bank_id = " + _bankMasterRequest.BANK_ID + " and firm_id = " + _bankMasterRequest.FIRM_ID + "");

                    _CMD.Add("update key_master set value = value+" + _bankMasterRequest.BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 16");
                    _CMD.Add("update bank_master set BANK_NAME = upper('" + _bankMasterRequest.BANK_NAME + "'),STATUS_ID = " + _bankMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _bankMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where BANK_ID = " + _bankMasterRequest.BANK_ID + " and firm_id = " + _bankMasterRequest.FIRM_ID + "");
                    _CMD.Add("Delete from bank_branch_details where bank_id = " + _bankMasterRequest.BANK_ID + "  and firm_id = " + _bankMasterRequest.FIRM_ID + "");
                    for (int count = 0; count <= _bankMasterRequest.BRANCH_DETAILS.Count() - 1; count++)
                    {
                        cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from bank_branch_details where firm_id = " + _bankMasterRequest.FIRM_ID + " and upper(IFSC_CODE)=upper('" + _bankMasterRequest.BRANCH_DETAILS[count].IFSC_CODE + "') and BANK_BRANCH_ID != " + _bankMasterRequest.BRANCH_DETAILS[count].BANK_BRANCH_ID + "", DbConnectionHandler.SQLMode.Query, null);
                        if (cnt == 0)
                        {
                            int bank_branch_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 16 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            _CMD.Add("insert into bank_branch_details(FIRM_ID,BANK_BRANCH_ID,BANK_ID,BRANCH,IFSC_CODE,MODIFIED_BY,MODIFIED_DATE)values(" + _bankMasterRequest.FIRM_ID + "," + bank_branch_dtls_id + "," + _bankMasterRequest.BANK_ID + ",upper('" + _bankMasterRequest.BRANCH_DETAILS[count].BRANCH + "'),upper('" + _bankMasterRequest.BRANCH_DETAILS[count].IFSC_CODE + "'),'" + _bankMasterRequest.MODIFIED_BY + "',sysdate)");
                            bank_branch_dtls_id += 1;
                        }
                        else
                            flag = 1;
                    }
                    if (flag == 0)
                    {
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            bankMasterResponse.status.code = APIStatus.success;
                            bankMasterResponse.status.message = "Success";
                            bankMasterResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            bankMasterResponse.status.code = APIStatus.failed;
                            bankMasterResponse.status.message = "Insertion Failed";
                            bankMasterResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        bankMasterResponse.status.code = APIStatus.alreadyExist;
                        bankMasterResponse.status.message = "IFSC Code already exists";
                        bankMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    bankMasterResponse.status.code = APIStatus.alreadyExist;
                    bankMasterResponse.status.message = "Bank already exists";
                    bankMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.exception;
                bankMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Bank/UpdateBank", _bankMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return bankMasterResponse;
        }
        public BankMasterResponse DeleteBankData(BankMasterRequest _bankMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            BankMasterResponse bankMasterResponse = new BankMasterResponse();
            if (_bankMasterRequest.BANK_ID == 0)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.invalidParameterValue;
                bankMasterResponse.status.message = "invalid bank id";
                return bankMasterResponse;
            }
            if (_bankMasterRequest.MODIFIED_BY == string.Empty)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.invalidParameterValue;
                bankMasterResponse.status.message = "Please enter Modified By";
                return bankMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into bank_master_his select * from bank_master where bank_id = " + _bankMasterRequest.BANK_ID + " and firm_id = " + _bankMasterRequest.FIRM_ID + "");
                _CMD.Add("insert into bank_branch_details_his select * from bank_branch_details where bank_id = " + _bankMasterRequest.BANK_ID + " and firm_id = " + _bankMasterRequest.FIRM_ID + "");
                _CMD.Add("update bank_master set STATUS_ID = " + _bankMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _bankMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where bank_id = " + _bankMasterRequest.BANK_ID + " and firm_id = " + _bankMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    bankMasterResponse.status.code = APIStatus.success;
                    bankMasterResponse.status.message = "Success";
                    bankMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    bankMasterResponse.status.code = APIStatus.failed;
                    bankMasterResponse.status.message = "Deletion Failed";
                    bankMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                bankMasterResponse.status.flag = ProcessStatus.failed;
                bankMasterResponse.status.code = APIStatus.exception;
                bankMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Bank/DeleteBank", _bankMasterRequest.ToString(), ex.Message.ToString(), null);

            }
            return bankMasterResponse;
        }
    }
}
