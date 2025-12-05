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
    public class EmploymentDetailsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public OccupationMasterResponse AddEmploymentData(EmploymentDetailsRequest _empdetailsRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            OccupationMasterResponse occupationMasterResponse = new OccupationMasterResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from OCCUPATION_DETAILS where APPLICATION_ID='"+ _empdetailsRequest.APPLICATION_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                string joindate = _empdetailsRequest.JOIN_DATE.HasValue ? _empdetailsRequest.JOIN_DATE.Value.ToString("dd/MM/yyyy") : "";
                if (cnt == 0)
                {                    
                    _CMD.Add("insert into OCCUPATION_DETAILS(APPLICATION_ID,OCCUPATION_TYPE,BUSINESS_NATURE,COMMENCE_YEAR,LOCATION,TOTAL_EXP,MONTHLY_SALES,MONTHLY_PROFIT,EMPLOYER_NAME,DESIGNATION,JOIN_DATE,MONTHLY_SALARY,INCOME,REMARKS,ENTER_BY,ENTER_DATE,OTHERS_DESCR)values(" + _empdetailsRequest.APPLICATION_ID + "," + _empdetailsRequest.OCCUPATION_TYPE + ",'"+ _empdetailsRequest.BUSINESS_NATURE +"'," + _empdetailsRequest.COMMENCE_YEAR + ",'" + _empdetailsRequest.LOCATION + "','" + _empdetailsRequest.TOTAL_EXP + "','" + _empdetailsRequest.MONTHLY_SALES + "','" + _empdetailsRequest.MONTHLY_PROFIT + "','" + _empdetailsRequest.EMPLOYER_NAME + "','"+ _empdetailsRequest.DESIGNATION + "',to_date('" + joindate + "','dd/MM/yyyy'),'" + _empdetailsRequest.MONTHLY_SALARY + "','" + _empdetailsRequest.INCOME + "','" + _empdetailsRequest.REMARKS + "','" + _empdetailsRequest.ENTERED_BY + "',sysdate,'"+ _empdetailsRequest .OTHERS_DESCR + "')");
 
                }
                else
                {
                    _CMD.Add("insert into OCCUPATION_DETAILS_HIS select * from OCCUPATION_DETAILS where APPLICATION_ID="+ _empdetailsRequest.APPLICATION_ID +"");
                    _CMD.Add("delete from OCCUPATION_DETAILS where APPLICATION_ID=" + _empdetailsRequest.APPLICATION_ID + "");
                    _CMD.Add("insert into OCCUPATION_DETAILS(APPLICATION_ID,OCCUPATION_TYPE,BUSINESS_NATURE,COMMENCE_YEAR,LOCATION,TOTAL_EXP,MONTHLY_SALES,MONTHLY_PROFIT,EMPLOYER_NAME,DESIGNATION,JOIN_DATE,MONTHLY_SALARY,INCOME,REMARKS,ENTER_BY,ENTER_DATE,OTHERS_DESCR)values(" + _empdetailsRequest.APPLICATION_ID + "," + _empdetailsRequest.OCCUPATION_TYPE + ",'" + _empdetailsRequest.BUSINESS_NATURE + "'," + _empdetailsRequest.COMMENCE_YEAR + ",'" + _empdetailsRequest.LOCATION + "','" + _empdetailsRequest.TOTAL_EXP + "','" + _empdetailsRequest.MONTHLY_SALES + "','" + _empdetailsRequest.MONTHLY_PROFIT + "','" + _empdetailsRequest.EMPLOYER_NAME + "','" + _empdetailsRequest.DESIGNATION + "',to_date('" + joindate + "','dd/MM/yyyy'),'" + _empdetailsRequest.MONTHLY_SALARY + "','" + _empdetailsRequest.INCOME + "','" + _empdetailsRequest.REMARKS + "','" + _empdetailsRequest.ENTERED_BY + "',sysdate,'" + _empdetailsRequest.OTHERS_DESCR + "')");

                   
                }
                int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(DOC_ID),0) from EMPLOYMENT_DOC_DTL where application_id = " + _empdetailsRequest.APPLICATION_ID + "", DbConnectionHandler.SQLMode.Query, null);

                List<EmploymentDocuments> empdocList = new List<EmploymentDocuments>();


                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    occupationMasterResponse.status.code = APIStatus.success;
                    occupationMasterResponse.status.message = "Success";
                    occupationMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    occupationMasterResponse.status.code = APIStatus.failed;
                    occupationMasterResponse.status.message = "Failed";
                    occupationMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                occupationMasterResponse.status.flag = ProcessStatus.failed;
                occupationMasterResponse.status.code = APIStatus.exception;
                occupationMasterResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("EmploymentDetails", _empdetailsRequest.ToString(), ex.Message.ToString(), null);

            }
            return occupationMasterResponse;
        }
    }
}
