using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class VoucherManager
    {
        public GetVoucherResponse GetVoucherDetails(GetVoucherRequest _getVoucherRequest)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            GetVoucherResponse _getVoucherResponse = new GetVoucherResponse();
            try
            {
                string query = string.Empty;
                query = "select distinct b.branch_name, t.trans_id, t.account_no, a.account_name, t.descr,decode(type,'D',t.amount,0) as debit , decode(type,'C',t.amount,0) as credit from loan_tran t, accounts_general a, loan_master l,branch_master b where t.account_no=a.account_no and l.loan_id=t.loan_no and l.branch_id=b.branch_id and t.trans_id = '" + _getVoucherRequest.trans_id + "' and t.loan_no='" + _getVoucherRequest.loan_no + "'";


                List<GetVoucherProperties> voucherlist = objDbConnectionHandler.GetRecords<GetVoucherProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (voucherlist.Count() > 0)
                {
                    _getVoucherResponse.voucherlist = voucherlist;
                    _getVoucherResponse.status.code = APIStatus.success;
                    _getVoucherResponse.status.message = "Success";
                    _getVoucherResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    _getVoucherResponse.status.code = APIStatus.no_Data_Found;
                    _getVoucherResponse.status.message = "No Data Found";
                    _getVoucherResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                _getVoucherResponse.status.flag = ProcessStatus.failed;
                _getVoucherResponse.status.code = APIStatus.exception;
                _getVoucherResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Voucher/getVoucherDetails", _getVoucherRequest.ToString(), ex.Message.ToString(), null);
                
            }
            return _getVoucherResponse;
        }
    }
}
