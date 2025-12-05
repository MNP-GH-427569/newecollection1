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
    public class ReportDetailsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public GenerateReportResponse GenerateReport(GenerateReportRequests request)
        {
            GenerateReportResponse response = new GenerateReportResponse();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();
            ReportParamsProperties params_name = new ReportParamsProperties();
            List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            QueryProperties query_prp = new QueryProperties();
            List<ReportChartProperties> chartlist = new List<ReportChartProperties>();
            string query = "";

            string result = "";
            try
            {

                if (request.productId == 0) { request.productId = 43; }
                if (request.firmId == 0) { request.firmId = 1; }

                query = "select t.report_parm1,t.report_parm2,t.report_parm22,t.report_parm3,t.report_parm41,t.report_parm42,t.report_parm5,t.chart_type from tbl_report_master t where t.report_id=" + request.reportId + " and t.firm_id=" + request.firmId + " and t.product_id=" + request.productId + "";
                params_name = objDbConnectionHandler.GetRecord<ReportParamsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t.query,t.header,t.url,t.url_params Url_Params,l.link_fields,t.x_param,t.y_param from tbl_report_dtl t,tbl_report_linkfields l where t.report_id=l.report_id and t.level_no=l.level_no and t.report_id=" + request.reportId + " and t.type='" + request.type + "' and t.comboid is null and t.level_no=0  and t.product_id=" + request.productId + "   and t.firm_id=" + request.firmId + "";
                query_prp = objDbConnectionHandler.GetRecord<QueryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (params_name != null)
                {
                    result = query_prp.query;
                    result = result.Replace(":r1", request.param1).Replace(":r21", '\'' + Convert.ToDateTime(request.param2).ToString("dd/MMM/yyyy") + '\'').Replace(":r22", '\'' + Convert.ToDateTime(request.param3).ToString("dd/MMM/yyyy") + '\'');
                    result = result.Replace(":d1", request.firmId.ToString()).Replace(":d2", request.userId).Replace(":d3", request.productId.ToString());
                    if (params_name.report_parm3 != null)
                    {
                        // string param3 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=2", DbConnectionHandler.SQLMode.Query, null);
                        result += "and " + params_name.report_parm3 + "='" + request.param4 + "'";
                    }
                    if (params_name.report_parm5 != null)
                    {
                        //string param5 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=3", DbConnectionHandler.SQLMode.Query, null);
                        result += "and " + params_name.report_parm5 + "='" + request.param5 + "'";
                    }
                    if (params_name.report_parm41 != null & params_name.report_parm42 != null)
                    {
                        result = result.Replace(":r31", '\'' + Convert.ToDateTime(request.param6).ToString("dd/MMM/yyyy") + '\'').Replace(":r32", '\'' + Convert.ToDateTime(request.param7).ToString("dd/MMM/yyyy") + '\'');

                    }
                    List<string> excuter = new List<string>();
                    excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);

                    foreach (var items in excuter)
                    {
                        dataList.Add(new GetReportsProperties { resultset = items });
                    }

                    List<string> rptexecuter = new List<string>();
                    query = "select t.report_id,t.chart_type,t.head,t.xaxis_param,FIELD1,FIELD2,FIELD3,FIELD4,FIELD5,LEVEL_NO,t.head_id from tbl_report_chart_details t where t.report_id = " + request.reportId + " and t.firm_id = " + request.firmId + " and t.product_id = " + request.productId + " and t.level_no=0";
                    chartlist = objDbConnectionHandler.GetRecords<ReportChartProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                    string links = "select t.link_fields from tbl_report_linkfields t where t.report_id=" + request.reportId + " and t.level_no=0  and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                    string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                    if (dataList.Count > 0)
                    {

                        //   urls.Add("api/v1/LoanParameters/CustomerInfo?ApplicationId=");
                        response.header = query_prp.header;
                        response.Urls = query_prp.url;
                        response.Url_Params = query_prp.Url_Params;
                        response.link_fields = linkfields;
                        response.ChartType = params_name.chart_type;
                        response.resulset = dataList;
                        response.x_param = query_prp.x_param;
                        response.y_param = query_prp.y_param;
                        response.chartdata = chartlist;
                        response.status.code = APIStatus.success;
                        response.status.flag = ProcessStatus.success;

                        response.status.message = "Success";
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "No data found";
                    }
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }
                return response;
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                //response.status.message = ex.Message + result;
                response.status.message = "Internal Server Error";

                return response;
            }
        }
    }
}
