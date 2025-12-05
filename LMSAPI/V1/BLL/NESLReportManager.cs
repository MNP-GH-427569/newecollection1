using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class NESLReportManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public NESLReportResponse NESLReport(NESLReportRequest neslreportrequest)
        {
            NESLReportResponse neslreportresponse = new NESLReportResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();

                string inputdt;
                inputdt = neslreportrequest.inputdt.ToString();
                DateTime parsedDateTime;
                if (DateTime.TryParseExact(inputdt, "dd/MM/yyyy",
                                    CultureInfo.InvariantCulture,
                                    DateTimeStyles.None,
                                    out parsedDateTime)) ;
                inputdt = parsedDateTime.ToString("dd/MMM/yyyy");

                param1.Add("inputdt", neslreportrequest.inputdt, DbType.String, ParameterDirection.Input);
                param1.Add("outputmsg", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_nesl_tblinsert", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("outputmsg").ToString();
                neslreportresponse.outputmsg = strings;
                neslreportresponse.status.code = APIStatus.success;
                neslreportresponse.status.message = "Success";
                neslreportresponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                neslreportresponse.status.flag = ProcessStatus.failed;
                neslreportresponse.status.code = APIStatus.exception;
                neslreportresponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("NESL/NESLReport", neslreportrequest.ToString(), ex.Message, null);

            }
            return neslreportresponse;
        }
    }
}
