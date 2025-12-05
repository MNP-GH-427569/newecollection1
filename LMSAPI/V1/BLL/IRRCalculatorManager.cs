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
    public class IRRCalculatorManager
    {

        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public IRRCalculatorResponse Get(IRRCalculatorRequest _iRRCalculatorRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            IRRCalculatorResponse iRRCalculatorResponse = new IRRCalculatorResponse();
            try
            {
                decimal irrAmount = objDbConnectionHandler.ExecuteScalar<decimal>("select fn_GET_IRR(" + _iRRCalculatorRequest.TOT_INST + "," + _iRRCalculatorRequest.LOAN_AMOUNT + "," + _iRRCalculatorRequest.HIRE_CHARGE + "," + _iRRCalculatorRequest.INIT_PAY + "," + _iRRCalculatorRequest.INT_RATE + "," + _iRRCalculatorRequest.ADV_INST + "," + _iRRCalculatorRequest.INSURANCE + "," + _iRRCalculatorRequest.INST_VAL1 + "," + _iRRCalculatorRequest.INST_DUR1 + "," + _iRRCalculatorRequest.INST_VAL2 + "," + _iRRCalculatorRequest.INST_DUR2 + "," + _iRRCalculatorRequest.INST_VAL3 + "," + _iRRCalculatorRequest.INST_DUR3 + "," + _iRRCalculatorRequest.INST_VAL4 + "," + _iRRCalculatorRequest.INST_DUR4 + "," + _iRRCalculatorRequest.INT_TYPE + ") irramount from dual", DbConnectionHandler.SQLMode.Query, null);

                if (irrAmount != 0)
                {
                    iRRCalculatorResponse.irr_Amount = irrAmount;
                    iRRCalculatorResponse.status.code = APIStatus.success;
                    iRRCalculatorResponse.status.message = "Success";
                    iRRCalculatorResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    iRRCalculatorResponse.status.code = APIStatus.no_Data_Found;
                    iRRCalculatorResponse.status.message = "No Data Found";
                    iRRCalculatorResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                iRRCalculatorResponse.status.flag = ProcessStatus.failed;
                iRRCalculatorResponse.status.code = APIStatus.exception;
                iRRCalculatorResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("IRRCalculator", _iRRCalculatorRequest.ToString(), ex.Message.ToString(), null);

            }
            return iRRCalculatorResponse;
        }
    }
}

