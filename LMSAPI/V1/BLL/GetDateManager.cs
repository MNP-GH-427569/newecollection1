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
    public class GetDateManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public GetDateResponse getDateDetails(GetDtRequest getDateRequest)
        {
            GetDateResponse getDateResponse = new GetDateResponse();
            DateTime curdate;
            try
            {
                string curDate1;

                curdate = objDbConnectionHandler.GetRecord<DateTime>("select to_date(date1) from get_date", DbConnectionHandler.SQLMode.Query, null);
                if (curdate != default(DateTime))
                    curDate1 = curdate.ToString("dd/MM/yyyy");
                else
                    curDate1 = DateTime.Now.ToString("dd/MM/yyyy");
                if (curDate1 != string.Empty)
                {
                    getDateResponse.curDate = curDate1;
                    getDateResponse.status.code = APIStatus.success;
                    getDateResponse.status.message = "Success";
                    getDateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getDateResponse.status.code = APIStatus.no_Data_Found;
                    getDateResponse.status.message = "No Data Found";
                    getDateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                getDateResponse.status.flag = ProcessStatus.failed;
                getDateResponse.status.code = APIStatus.exception;
                getDateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("GetDate", getDateRequest.ToString(), ex.Message.ToString(), null);

            }
            return getDateResponse;
        }
        public GetDateResponse AddDateData(GetDateRequest _getDateRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            GetDateResponse getDateResponse = new GetDateResponse();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from get_date", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                    _CMD.Add("insert into get_date(FIRM_ID,BRANCH_ID,EMP_CODE,DATE1,ENTERED_BY,ENTERED_DATE)values(" + _getDateRequest.FIRM_ID + "," + _getDateRequest.BRANCH_ID + ",'" + _getDateRequest.USER_ID + "',to_date('" + _getDateRequest.CUR_DATE + "','MM/DD/YYYY HH:MI:SS AM'),'" + _getDateRequest.ENTERED_BY + "',  sysdate)");
                else
                    _CMD.Add("update get_date set DATE1 = to_date('" + _getDateRequest.CUR_DATE + "','MM/DD/YYYY HH:MI:SS AM'),MODIFIED_BY ='" + _getDateRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate");




                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    objDbConnectionHandler.ExecuteNonQuery("LOAN_PROCESSnew", DbConnectionHandler.SQLMode.StoredProcedure, dynamicParameters);

                    getDateResponse.status.code = APIStatus.success;
                    getDateResponse.status.message = "Success";
                    getDateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getDateResponse.status.code = APIStatus.failed;
                    getDateResponse.status.message = "Failed";
                    getDateResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                getDateResponse.status.flag = ProcessStatus.failed;
                getDateResponse.status.code = APIStatus.exception;
                getDateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("GetDate", _getDateRequest.ToString(), ex.Message.ToString(), null);

            }
            return getDateResponse;
        }
    }
}
