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
using System.Collections;
using System.Text;
using System.Dynamic;
namespace LMSAPI.V1.BLL
{
    public class MISReportChkManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ReportDataResponse getReportList()
        {
            ReportDataResponse reportDataResponse = new ReportDataResponse();
            try
            {
                string query = "select REPORT_ID,REPORT_NAME from TBL_MIS_REPORT_MASTER where (STATUS_ID = 1 OR STATUS_ID = 3)";

                List<ReportProperties> reportList = objDbConnectionHandler.GetRecords<ReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (reportList.Count() > 0)
                {
                    reportDataResponse.status.code = APIStatus.success;
                    reportDataResponse.status.message = "Success";
                    reportDataResponse.status.flag = ProcessStatus.success;
                    reportDataResponse.reportList = reportList;
                }
                else
                {
                    reportDataResponse.status.code = APIStatus.no_Data_Found;
                    reportDataResponse.status.message = "No Data Found";
                    reportDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reportDataResponse.status.flag = ProcessStatus.failed;
                reportDataResponse.status.code = APIStatus.exception;
                reportDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MISReportsChk/getReportList", "".ToString(), ex.Message, null);

            }
            return reportDataResponse;
        }
        public ReportDataResponse getReportFieldList(int reportID)
        {
            ReportDataResponse reportDataResponse = new ReportDataResponse();
            try
            {
                string query = "select mapping_name,field_name AS FIELDNAME from tbl_field_master where report_id = " + reportID + "";

                List<ReportFieldProperties> reportFieldList = objDbConnectionHandler.GetRecords<ReportFieldProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (reportFieldList.Count() > 0)
                {
                    reportDataResponse.status.code = APIStatus.success;
                    reportDataResponse.status.message = "Success";
                    reportDataResponse.status.flag = ProcessStatus.success;
                    reportDataResponse.reportFieldList = reportFieldList;
                }
                else
                {
                    reportDataResponse.status.code = APIStatus.no_Data_Found;
                    reportDataResponse.status.message = "No Data Found";
                    reportDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reportDataResponse.status.flag = ProcessStatus.failed;
                reportDataResponse.status.code = APIStatus.exception;
                reportDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MISReportsChk/getReportFieldList", "".ToString(), ex.Message, null);

            }
            return reportDataResponse;
        }
        public GenerateReportResponse GetReportQuery(string datalist,int reportID)
        {
            GenerateReportResponse generateReportResponse = new GenerateReportResponse();
          
            try
            {
                string whereData = string.Empty;               
                
                string qry = objDbConnectionHandler.GetRecord<string>("select QUERY from TBL_MIS_REPORT_MASTER where report_id = " + reportID + "", DbConnectionHandler.SQLMode.Query, null);
                List<GetReportsProperties> reportdataList = new List<GetReportsProperties>();
                List<string> excuter = new List<string>();
                excuter = objDbConnectionHandler.GetRecords<string>(qry, DbConnectionHandler.SQLMode.Query, null);

                foreach (var items in excuter)
                {
                    reportdataList.Add(new GetReportsProperties { resultset = items });
                }


                List<GetReportsProperties> dataList = new List<GetReportsProperties>();
                string query = "select ";
                string[] rowlist = datalist.Split('&');
                string fieldlist = string.Empty;
                string tableList = string.Empty;
                string linklist = string.Empty;
                string headerList = string.Empty;
                
                for (int count = 0; count <= rowlist.Count() - 1; count++)

                {
                    string[] columnlist = rowlist[count].Split('-');                    
                    if (headerList == string.Empty)
                        headerList = headerList + columnlist[4];
                    else
                        headerList = headerList + "||" + columnlist[4];
                    if (fieldlist == string.Empty)
                        fieldlist = fieldlist + columnlist[2] + '.' + columnlist[0];
                    else
                        fieldlist = fieldlist + "||" + "'^'" + "||" + columnlist[2] + '.' + columnlist[0];
                    if (tableList.Contains(columnlist[1]))
                    {

                    }
                    else
                    {
                        if (tableList == string.Empty)
                            tableList = tableList + columnlist[1] + ' ' + columnlist[2];
                        else
                            tableList = tableList + ',' + columnlist[1] + ' ' + columnlist[2];
                    }
                    if (columnlist[3] != string.Empty)
                    {
                        if (linklist == string.Empty)
                            linklist = linklist + columnlist[3];
                        else
                            linklist = linklist + " AND " + columnlist[3];
                    }

                }
                query = query + fieldlist + " from " + tableList + " where " + whereData + " and " + linklist;

                
                if (dataList.Count() > 0)
                {
                    generateReportResponse.header = headerList;
                    generateReportResponse.resulset = dataList;
                    generateReportResponse.status.code = APIStatus.success;
                    generateReportResponse.status.flag = ProcessStatus.success;
                    generateReportResponse.status.message = "Success";
                }
                else
                {
                    generateReportResponse.status.code = APIStatus.no_Data_Found;
                    generateReportResponse.status.message = "No Data Found";
                    generateReportResponse.status.flag = ProcessStatus.success;
                }
            }           
            catch (Exception ex)
            {
                generateReportResponse.status.flag = ProcessStatus.failed;
                generateReportResponse.status.code = APIStatus.exception;
                generateReportResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("MISReportsChk/getReportQuery", "".ToString(), ex.Message, null);

            }
            return generateReportResponse;
        }
       
    }
}
