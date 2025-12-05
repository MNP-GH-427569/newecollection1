using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class FieldInvestigationBLL
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        #region FieldInvenstAdd
        public FieldInvestigationResponse FieldInvenstAdd(FieldInvestigationRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            FieldInvestigationResponse Response = new FieldInvestigationResponse();
            try
            {
                int FIV_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 9 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();
               
                _CMD.Add("update key_master set value = value+" + FIV_id + " where firm_id=0 and branch_id=0 and module_id=2 and key_id= 9");

                _CMD.Add("insert into  lms_appln_fiv_mst(applicant_id, flv_id, verification_agency, status_id, entered_by, entered_date) values("+Request.Application_ID+","+ FIV_id + ","+Request.Agency+",1,'"+Request.ENTERED_BY+"',sysdate)");
                for (int count = 0; count <= Request.verification.Count()- 1; count++)
                {
                    _CMD.Add("insert into lms_appln_fiv_dtl (flv_id,applicant_type,cust_id,verification_type,entered_by,entered_date) values ("+ FIV_id + "," + Request.Application_ID + ",'"+Request.verification[count].custID + "',"+Request.verification[count].verification_type +",'" + Request.ENTERED_BY + "',sysdate)");
                   // FLV_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                
                
                if (result > 0)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Insertion Failed";
                    Response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Fieldverfication/Assign", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }

        #endregion FieldInvenstAdd



     #region UpdateFieldInvenst
        public FieldInvestigationResponse UpdateFieldInvenst(PaymentModeRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            FieldInvestigationResponse Response = new FieldInvestigationResponse();
            if (Request.PAYMENT_MODE_ID == 0)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.invalidParameterValue;
                Response.status.message = "invalid payment mode id";
                return Response;
            }
            if (Request.MODIFIED_BY == string.Empty)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.invalidParameterValue;
                Response.status.message = "Please enter Modified By";
                return Response;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("INSERT INTO payment_mode_his select * from payment_mode where payment_mode_id = " + Request.PAYMENT_MODE_ID + " and firm_id = " + Request.FIRM_ID + "");
                _CMD.Add("update payment_mode set PAYMENT_MODE=upper('" + Request.PAYMENT_MODE + "'),LEDGER_ID =" + Request.LEDGER_ID + ",CLEARANCE_METHOD = " + Request.CLEARANCE_METHOD + ",IS_AUTOMATED_PRESENTATION = " + Request.IS_AUTOMATED_PRESENTATION + ",STATUS_ID = " + Request.STATUS_ID + ",MODIFIED_BY = '" + Request.MODIFIED_BY + "',MODIFIED_DATE = sysdate where payment_mode_id = " + Request.PAYMENT_MODE_ID + " and firm_id = " + Request.FIRM_ID + "");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Updation Failed";
                    Response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
            }
            return Response;
        }
        #endregion UpdateFieldInvenst
    }
}
