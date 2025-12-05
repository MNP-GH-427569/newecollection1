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
    public class ExceluploadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ExceluploadResponse Excelupload(ExceluploadRequest request)
        {
            ExceluploadResponse response = new ExceluploadResponse();
            List<string> _CMD = new List<string>();
            string loanDataReason = string.Empty;
            string loanDataRemarks = string.Empty;
            string loanDataBussinesspartner = string.Empty;
            string exception_remarks = null;
            //int loanCountReason             = 0;
            //int loanCountRemarks            = 0;
            //int loanCountBussinesspartner   = 0;
            try
            {

                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10014 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                _CMD.Add("insert into TBL_REPO_EXCEL_DATA (EXCEL_ID,ENTER_BY,ENTER_DATE,excel_name) values(" + id + ",'" + request.userId + "',sysdate,UPPER('" + request.excelName + "'))");


                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_REPO_EXCEL_DATA where UPPER(trim(excel_name))=UPPER(trim('" + request.excelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }


                for (int i = 0; i < request.excel.Count(); i++)
                {
                    int status_id = 1;
                    int ex_id = objDbConnectionHandler.ExecuteScalar<int>("select count(t.excel_id) from TBL_REPO_EXCEL_DATA t where t.excel_id='" + id + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (ex_id > 0)
                    {
                        status_id = 0;
                        exception_remarks += "Excel id already exists;";
                    }
                    if (request.excel[i].loan_no != "")
                    {
                        if (request.excel[i].loan_no != null && request.excel[i].loan_no != "0")
                        {
                            int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_master t where t.loan_id='" + request.excel[i].loan_no + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (count == 0)
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID not exist;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Loan ID should not be blank;";
                        }
                    }
                    else
                    {
                        status_id = 0;
                        exception_remarks += "Loan ID should not be blank;";
                    }

                    if (request.excel[i].loan_no != "")
                    {
                        if (request.excel[i].loan_no != null && request.excel[i].loan_no != "0")
                        {
                            int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from tbl_repo_loan_data t where t.loan_no='" + request.excel[i].loan_no + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (count != 0)
                            {
                                status_id = 0;
                                exception_remarks += "Loan ID already exist;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Loan ID should not be blank;";
                        }
                    }
////
                    if (request.excel[i].loan_no != "")
                    {
                        if (request.excel[i].ALLOCATED_EMPCODE != null && request.excel[i].ALLOCATED_EMPCODE != "0")
                        {
                            int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from mavef.collection_machine_no t where t.user_id='" + request.excel[i].ALLOCATED_EMPCODE + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (count== 0)
                            {
                                status_id = 0;
                                exception_remarks += "User Not Found;";
                            }
                        }
                        else
                        {
                            status_id = 0;
                            exception_remarks += "Alloacted Emp code should not be blank;";
                        }
                    }

                    if (request.excel[i].loan_no != "")
                    {
                        if (request.excel[i].ALLOCATED_EMPNAME == null && request.excel[i].ALLOCATED_EMPNAME == "")
                        {
                            status_id = 0;
                            exception_remarks += "Allocated Emp Name should not be blank;";
                        }
                       
                    }

                    _CMD.Add("insert into tbl_repo_loan_data(loan_no,cust_name,product_name,branch_name,state,status_id,exception_remarks,excel_id,ALLOCATED_EMPNAME,ALLOCATED_EMPCODE)values('" + request.excel[i].loan_no + "','" + request.excel[i].cust_name + "','" + request.excel[i].product_name + "','" + request.excel[i].branch_name + "','" + request.excel[i].state + "'," + status_id + ",'" + exception_remarks + "'," + id + ",'"+ request.excel[i].ALLOCATED_EMPNAME+ "','" + request.excel[i].ALLOCATED_EMPCODE + "')");

                    exception_remarks = "";


                }
                _CMD.Add("update key_master set value=value+1 where key_id = 10014 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);


                List<ExceluploadProperties> ExcelProperties = objDbConnectionHandler.GetRecords<ExceluploadProperties>("select t.loan_no, t.cust_name, t.product_name, t.branch_name, t.state, t.exception_remarks,t.excel_id,t.status_id,ALLOCATED_EMPNAME,ALLOCATED_EMPCODE from tbl_repo_loan_data t where t.excel_id=" + id + "", DbConnectionHandler.SQLMode.Query, null);
                if (ExcelProperties.Count > 0)
                {
                    // response.outputMessage = strings;
                    response.ExcelProperties = ExcelProperties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }


                else
                {

                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }

            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("excelupload", request.ToString(), ex.Message.ToString(), null);

            }
            return response;

        }
    }
}
