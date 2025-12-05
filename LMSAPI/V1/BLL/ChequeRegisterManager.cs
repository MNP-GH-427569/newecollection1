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
using Oracle.ManagedDataAccess.Client;
using System.Globalization;

namespace LMSAPI.V1.BLL
{
    public class ChequeRegisterManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ChequeRegisterResponse GetDetails(ChequeRegisterRequest registerRequest)
        {
            ChequeRegisterResponse chequeRegisterResponse = new ChequeRegisterResponse();
            try
            {
                string query = string.Empty;
                int appcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from cheque_register where ref_no=" + registerRequest.RefId, DbConnectionHandler.SQLMode.Query, null);
                if (appcnt == 0)
                {
                    chequeRegisterResponse.status.code = APIStatus.failed;
                    chequeRegisterResponse.status.message = "Please Provide a Valid Application Id or Loan Id";
                    chequeRegisterResponse.status.flag = ProcessStatus.failed;
                    return chequeRegisterResponse;
                }
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from CHEQUE_Update_info where ref_no=" + registerRequest.RefId, DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    query = "select FIRM_ID,BRANCH_ID,CHEQUE_NO,CHEQUE_DATE,BANK_NAME,CHEQUE_AMOUNT,DESCR,TRANS_ID,REF_NO from cheque_register  where ref_no=" + registerRequest.RefId + " and firm_id=" + registerRequest.FirmId + " and branch_id=" + registerRequest.BranchId + "";

                }
                else
                {
                    query = "select distinct t.FIRM_ID,t.BRANCH_ID,t.CHEQUE_NO,t.CHEQUE_DATE,t.BANK_NAME,t.CHEQUE_AMOUNT,t.DESCR,t.TRANS_ID,t.REF_NO, t1.reason from cheque_register t, CHEQUE_Update_info t1 where t.ref_no=" + registerRequest.RefId + " and t.firm_id=" + registerRequest.FirmId + " and t.branch_id=" + registerRequest.BranchId + "and t.ref_no=t1.ref_no";

                }
                List<ChequeRegisterProperties> chequeRegister= objDbConnectionHandler.GetRecords<ChequeRegisterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if(chequeRegister != null)
                {
                    chequeRegisterResponse.chequeRegister = chequeRegister;
                    chequeRegisterResponse.status.code = APIStatus.success;
                    chequeRegisterResponse.status.message = "Success";
                    chequeRegisterResponse.status.flag = ProcessStatus.success;
                    return chequeRegisterResponse;
                }
                else
                {
                    chequeRegisterResponse.status.code = APIStatus.no_Data_Found;
                    chequeRegisterResponse.status.message = "No Data Found";
                    chequeRegisterResponse.status.flag = ProcessStatus.success;
                    return chequeRegisterResponse;
                }
            }
            catch(Exception ex)
            {
                chequeRegisterResponse.status.flag = ProcessStatus.failed;
                chequeRegisterResponse.status.code = APIStatus.exception;
                chequeRegisterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ChequeRegister", registerRequest.ToString(), ex.Message.ToString(), null);

                return chequeRegisterResponse;
            }
           
        }
        public ChequeUpadateResponse Update(ChequeUpdateRequest updateRequest)
        {
            ChequeUpadateResponse chequeUpadateResponse = new ChequeUpadateResponse();
            List<string> cmd = new List<string>();
            try
            {
               
                int appcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from cheque_register where ref_no=" + updateRequest.RefId, DbConnectionHandler.SQLMode.Query, null);
                if (appcnt == 0)
                {
                    chequeUpadateResponse.status.code = APIStatus.failed;
                    chequeUpadateResponse.status.message = "Please Provide a Valid Application Id or Loan Id";
                    chequeUpadateResponse.status.flag = ProcessStatus.failed;
                    return chequeUpadateResponse;
                }
                string query = string.Empty;
                string oldno = objDbConnectionHandler.GetRecord<string>("select cheque_no from cheque_register where ref_no=" + updateRequest.RefId + " and firm_id=" + updateRequest.FirmId + " and branch_id=" + updateRequest.BranchId + "and TRANS_ID=" + updateRequest.TRANS_ID + "", DbConnectionHandler.SQLMode.Query, null);

                int cnt = objDbConnectionHandler.GetRecord<int>("select Count(*) from CHEQUE_Update_info where ref_no=" + updateRequest.RefId + " and firm_id=" + updateRequest.FirmId + " and branch_id=" + updateRequest.BranchId + "and TRANS_ID=" + updateRequest.TRANS_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if(cnt==0)
                {
                    cmd.Add("insert into CHEQUE_Update_info(FIRM_ID,BRANCH_ID,new_cheque_no,reason,TRANS_id,REF_NO,ENTER_BY,ENTER_DATE,MODIFY_BY,MODIFY_DATE,old_cheque_no) values(" + updateRequest.FirmId+ ","+ updateRequest.BranchId+ ",'"+ updateRequest.Chequeno+ "','"+ updateRequest.reason+ "',"+ updateRequest.TRANS_ID+ ",'"+ updateRequest.RefId+ "','"+ updateRequest.EnterBy+ "',sysdate,'','','"+oldno+"')");
                }
                else
                { 
                   
                    cmd.Add("update cheque_register set cheque_no='" + updateRequest.Chequeno + "' where ref_no='" + updateRequest.RefId + "' and firm_id=" + updateRequest.FirmId + " and branch_id=" + updateRequest.BranchId + " and TRANS_ID=" + updateRequest.TRANS_ID + "");
                    cmd.Add("update CHEQUE_Update_info set old_cheque_no='"+ oldno + "', new_cheque_no ='" + updateRequest.Chequeno + "', reason='" + updateRequest.reason + "', MODIFY_BY='"+ updateRequest.EnterBy+ "',MODIFY_DATE=sysdate where ref_no='" + updateRequest.RefId + "' and firm_id=" + updateRequest.FirmId + " and branch_id=" + updateRequest.BranchId + "and TRANS_ID=" + updateRequest.TRANS_ID + "");

                }
                objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                chequeUpadateResponse.status.code = APIStatus.success;
                chequeUpadateResponse.status.message = "Success";
                chequeUpadateResponse.status.flag = ProcessStatus.success;
                return chequeUpadateResponse;
            }
            catch(Exception ex)
            {
                chequeUpadateResponse.status.flag = ProcessStatus.failed;
                chequeUpadateResponse.status.code = APIStatus.exception;
                chequeUpadateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ChequeRegister/Updation", updateRequest.ToString(), ex.Message.ToString(), null);

                return chequeUpadateResponse;

            }
            
        }
    }
}
