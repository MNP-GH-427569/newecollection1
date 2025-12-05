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
    public class EMICalculatorManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();        
        public EMICalculatorResponse Get(EMICalculatorRequest _emiCalculatorRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            EMICalculatorResponse emiCalculatorResponse = new EMICalculatorResponse();
            try
            {               
                decimal emiAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select Fn_LMS_EMICalculator(" + _emiCalculatorRequest.LOAN_AMOUNT + "," + _emiCalculatorRequest.TENURE + "," + _emiCalculatorRequest.DURATION + "," + _emiCalculatorRequest.ROI + "," + _emiCalculatorRequest.INTTYPE + "," + _emiCalculatorRequest.LOANTYPE + "," + _emiCalculatorRequest.COLLECTTYPE + ") emiAmount from dual", DbConnectionHandler.SQLMode.Query, null); 
               
                if (emiAmount != 0)
                {                    
                    emiCalculatorResponse.emiAmount = emiAmount;
                    emiCalculatorResponse.status.code = APIStatus.success;
                    emiCalculatorResponse.status.message = "Success";
                    emiCalculatorResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    emiCalculatorResponse.status.code = APIStatus.no_Data_Found;
                    emiCalculatorResponse.status.message = "No Data Found";
                    emiCalculatorResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                emiCalculatorResponse.status.flag = ProcessStatus.failed;
                emiCalculatorResponse.status.code = APIStatus.exception;
                emiCalculatorResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("EMICalculator", _emiCalculatorRequest.ToString(), ex.Message.ToString(), null);

            }
            return emiCalculatorResponse;
        }
        public EMICalculatorResponse GetEMI(EMICalculatorRequest _emiCalculatorRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            EMICalculatorResponse emiCalculatorResponse = new EMICalculatorResponse();
            try
            {

                decimal emiAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select Fn_LMS_EMICalculatorWithDate(" + _emiCalculatorRequest.LOAN_AMOUNT + "," + _emiCalculatorRequest.TENURE + "," + _emiCalculatorRequest.DURATION + "," + _emiCalculatorRequest.ROI + "," + _emiCalculatorRequest.INTTYPE + "," + _emiCalculatorRequest.LOANTYPE + "," + _emiCalculatorRequest.COLLECTTYPE + ",to_date('"+ _emiCalculatorRequest.FInstallmentDate + "','MM/dd/yyyy'),to_date('"+ _emiCalculatorRequest.IntStartDate+ "','MM/dd/yyyy')) emiAmount from dual", DbConnectionHandler.SQLMode.Query, null);

                if (emiAmount != 0)
                {
                    emiCalculatorResponse.emiAmount = emiAmount;
                    emiCalculatorResponse.status.code = APIStatus.success;
                    emiCalculatorResponse.status.message = "Success";
                    emiCalculatorResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    emiCalculatorResponse.status.code = APIStatus.no_Data_Found;
                    emiCalculatorResponse.status.message = "No Data Found";
                    emiCalculatorResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                emiCalculatorResponse.status.flag = ProcessStatus.failed;
                emiCalculatorResponse.status.code = APIStatus.exception;
                emiCalculatorResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("EMICalculator/EMI", _emiCalculatorRequest.ToString(), ex.Message.ToString(), null);

            }
            return emiCalculatorResponse;
        }
        public IrrResponse GetIRR(IrrRequest objReq)
        {
            IrrResponse objResponse = new IrrResponse();
            try
            {
                decimal amount =( Convert.ToDecimal(objReq.emi) * Convert.ToDecimal(objReq.tot_installment));
                if(amount<Convert.ToDecimal(objReq.loan_amount))
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Please Enter valid EMI";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("intstart_date",Convert.ToDateTime(objReq.Intrst_start_Dt).ToString("MM/dd/yyyy"), DbType.Date, ParameterDirection.Input, 20);
                param1.Add("emistart_date", Convert.ToDateTime(objReq.instll_start_Dt).ToString("MM/dd/yyyy"), DbType.Date, ParameterDirection.Input, 20);
                param1.Add("emi", objReq.emi, DbType.String, ParameterDirection.Input, 20);
                param1.Add("loan_amt", objReq.loan_amount, DbType.String, ParameterDirection.Input, 20);
                param1.Add("tot_inst", objReq.tot_installment, DbType.String, ParameterDirection.Input, 20);
                param1.Add("ret_irr", null, DbType.Decimal, ParameterDirection.Output);
                 //objDbConnectionHandler.ExecuteNonQuery("sp_get_irr_intr", DbConnectionHandler.SQLMode.StoredProcedure, param1);
               objDbConnectionHandler.ExecuteNonQuery("sp_get_irr_intrrr", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                decimal result = 0;
                result =Convert.ToDecimal( param1.Get<decimal>("ret_irr"));
                if(result>0)
                {
                    objResponse.Intrst_amount = result;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "no data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("EMICalculator/GetIRR", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
    }
}
