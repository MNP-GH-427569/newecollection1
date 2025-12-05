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
    public class RepoAllocationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public RepoAllocationResponse GetLoanClassificationDetails(RepoAllocationRequest Request)
        {
            RepoAllocationResponse Response = new RepoAllocationResponse();


            try
            {
                if (Request.flag == 1)
                {
                    string query = "select count(*) from tbl_repo_allocation t where t.loan_no='" + Request.loan_no + "'";
                    int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (count == 0)
                    {
                        string query1 = "select count(*) from tbl_repo_loan_data t where t.loan_no='" + Request.loan_no + "' and t.STATUS_ID=1";
                        int count1 = objDbConnectionHandler.GetRecord<int>(query1, DbConnectionHandler.SQLMode.Query, null);
                        if (count1 > 0)
                        {
                            string query2 = "select t.state, t.branch_name, t.loan_no, t.cust_name, t.allocated_empname, t.allocated_empcode, case when lm.loan_status = 0 then (select nvl(max(v.charge_amount), 0) from loan_coll_waiverbifurication v where lm.loan_id = v.loan_id and v.charge_name like '%Fore Closure Penalty%' group by v.loan_id) when lm.loan_status = 1 then to_number( (select REGEXP_SUBSTR(fn_forclosuredtls(lm.loan_id, 1, TO_DATE(SYSDATE,'dd/MM/yyyy')), '[^|]+', 1, 15) from dual)) end fc_amount, l.approved_date as closed_date from tbl_repo_loan_data t join loan_master lm on t.loan_no = lm.loan_id left join loan_collectiondtl l on l.loan_id = lm.loan_id and l.approved_by is not null where t.loan_no='"+Request.loan_no+ "' and t.status_id = 1";
                            Response.RepoList = objDbConnectionHandler.GetRecords<RepoAllocationProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                            if (Response.RepoList.Count > 0)
                            {
                                Response.status.flag = ProcessStatus.success;
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.Message = "Success";

                            }
                            else
                            {
                                Response.status.flag = ProcessStatus.failed;
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "No Data Found";
                                Response.Message = "No Data Found";


                            }

                        }

                    }
                    else
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.Message = "Loan Already Allocated";


                    }

                }
                else if (Request.flag == 2)
                {
                    string query4 = "select t.state, t.branch_name, t.loan_no, t.cust_name, t.allocated_empname, t.allocated_empcode, case when lm.loan_status = 0 then (select nvl(max(v.charge_amount), 0) from loan_coll_waiverbifurication v where lm.loan_id = v.loan_id and v.charge_name like '%Fore Closure Penalty%' group by v.loan_id) when lm.loan_status = 1 then to_number( (select REGEXP_SUBSTR(fn_forclosuredtls(lm.loan_id, 1, TO_DATE(SYSDATE,'dd/MM/yyyy')), '[^|]+', 1, 15) from dual)) end fc_amount, l.approved_date as closed_date from tbl_repo_loan_data t join loan_master lm on t.loan_no = lm.loan_id left join loan_collectiondtl l on l.loan_id = lm.loan_id and l.approved_by is not null where t.status_id = 1 and t.loan_no not in (select e.loan_no from tbl_repo_allocation e where e.status=1)";

                    Response.RepoList = objDbConnectionHandler.GetRecords<RepoAllocationProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
                    if (Response.RepoList.Count > 0)
                    {
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.Message = "Success";

                    }
                    else
                    {
                        Response.status.flag = ProcessStatus.failed;
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No Data Found";
                        Response.Message = "No Data Found";


                    }


                }
                else
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Failed";
                    Response.Message = "No Valid Flag";

                }

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog(" RepoAllocation", Request.ToString(), ex.Message, null);

            }
            return Response;
        }
        public RepoEmpResponse GetData(Repo_empcode_Request Request)
        {
            RepoEmpResponse Response = new RepoEmpResponse();
            try
            {
                //if (Request.flag == 1)
                //{
                string query = "select t.staff_name from MAVEF.COLLECTION_MACHINE_NO t where t.user_id='" + Request.emp_code + "' and t.status=1";
                Response.staff_name = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Response.staff_name != null)
                {
                    Response.status.flag = ProcessStatus.success;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.message = "Success";

                }
                else
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Failed";
                    Response.message = "No Data Found";


                }


                //}
                //else if(Request.flag==2)
                //{
                //    string query = "select t.user_id from MAVEF.COLLECTION_MACHINE_NO t where t.status=1";
                //    Response.emp_name = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                //    if (Response.emp_name != null)
                //    {
                //        Response.status.flag = ProcessStatus.success;
                //        Response.status.code = APIStatus.success;
                //        Response.status.message = "Success";
                //        Response.message = "Success";

                //    }
                //    else
                //    {
                //        Response.status.flag = ProcessStatus.failed;
                //        Response.status.code = APIStatus.failed;
                //        Response.status.message = "Failed";
                //        Response.message = "No Data Found";


                //    }



                //}
                //else
                //{
                //    Response.status.flag = ProcessStatus.failed;
                //    Response.status.code = APIStatus.failed;
                //    Response.status.message = "Failed";
                //    Response.message = "Invalid Flag";


                //}

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("RepoAllocation", Request.ToString(), ex.Message, null);

            }

            return Response;



        }
        public RepoResponse add_data(RepoRequest Request)
        {
            RepoResponse response = new RepoResponse();
            List<string> _CMD = new List<string>();
            string exception_remarks = null;
            int status_id = 1;
            int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10015 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
            if (Request.flag == 1)
            {
                for (int i = 0; i < Request.Repo.Count(); i++)
                {
                   
                    string q1 = "select count(*) from tbl_repo_allocation t where t.LOAN_NO='" + Request.Repo[i].LOAN_NO + "'";
                    int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);
                    // if (count1 == 0)
                    // {
                    if (count1 != 0)
                    {
                        status_id = 0;
                        exception_remarks = "Already Allocated";
                    }
                    string q2 = "select count(t.emp_code) from TWF_ALLOCATIONS_USER t where t.emp_code='" + Request.Repo[i].REQUESTED_BY + "'";
                    int count2 = objDbConnectionHandler.GetRecord<int>(q2, DbConnectionHandler.SQLMode.Query, null);
                    if (count2 == 0)
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "You are not Authorized for allocation!";
                        response.message = "You are not Authorized for allocation!";
                        return response;
                        //status_id = 0;
                        //exception_remarks = "Invalid employee code";

                    }
                   
                    _CMD.Add("insert into tbl_repo_allocation t(LOAN_NO, STATE, BRANCH, ALLOCATED_EMP_CODE, ALLOCATED_EMP_NAME, STATUS, REQUESTED_BY, REQUESTED_DATE,allocation_id,exp_remarks,exp_status)values('" + Request.Repo[i].LOAN_NO + "','" + Request.Repo[i].STATE + "','" + Request.Repo[i].BRANCH + "','" + Request.Repo[i].ALLOCATED_EMP_CODE + "','" + Request.Repo[i].ALLOCATED_EMP_NAME + "','1','" + Request.Repo[i].REQUESTED_BY + "',to_date('" + Request.Repo[i].REQUESTED_DATE + "','dd-mm-yyyy'),'" + id + "','" + exception_remarks + "','" + status_id + "')");





                    //}
                    //else
                    //{
                    //    response.status.flag = ProcessStatus.failed;
                    //    response.status.code = APIStatus.failed;
                    //    response.status.message = "Failed";
                    //    response.message = "Already Allocated";

                    //}
                }
                // int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                _CMD.Add("update key_master set value=value+1 where key_id = 10015 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                List<RepoallocProperties> repoProperties = objDbConnectionHandler.GetRecords<RepoallocProperties>("select t.loan_no, t.state, t.branch, t.allocated_emp_code, t.allocated_emp_name, t.allocated_date, t.modified_date, t.requested_by, t.requested_date, t.allocation_id, t.exp_remarks, t.exp_status from tbl_repo_allocation t where t.status=1 and t.allocation_id='" + id + "'", DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.repoProperties = repoProperties;
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.message = "Success";

                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Failed";


                }
            }
            else if (Request.flag == 2)
            {
                string q2 = "delete from tbl_repo_loan_data t where t.loan_no='" + Request.LOAN_NO + "'";
                int result = objDbConnectionHandler.ExecuteNonQuery(q2, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.message = "Success";

                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Failed";
                }



            }
            else
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.message = "Invalid Flag";

            }
            return response;
        }
        public RepoApproveResponse add_approve(RepoapproveRequest Request)
        {
            RepoApproveResponse response = new RepoApproveResponse();
            if (Request.flag == 1)
            {
                int lnno = 0;
                string ln = Convert.ToString(lnno);
                if (Request.LOAN_NO != null && Request.LOAN_NO != ln)

                {
                    string q1 = "select count(*) from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=1";
                    int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                    if (count1 > 0)
                    {
                        string query2 = "update  TBL_REPO_ALLOCATION t set t.status=2,t.approved_by='" + Request.APPROVED_BY + "',t.approved_date=sysdate,t.remarks='" + Request.remarks + "' where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=1";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.message = "Approved Successfully";

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "Failed";
                            response.message = "Failed";


                        }



                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Loan Not Found";

                    }
                    return response;
                }
                if (Request.allocation_id != null && Request.allocation_id != 0)
                {
                    string q1 = "select count(*) from tbl_repo_allocation t where t.allocation_id='" + Request.allocation_id + "' and t.exp_status=1 and t.status=1";
                    int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                    if (count1 > 0)
                    {
                        string query2 = "update  TBL_REPO_ALLOCATION t set t.status=2,t.approved_by='" + Request.APPROVED_BY + "',t.approved_date=to_date('" + Request.APPROVED_DATE + "','dd-mm-yyyy'),t.remarks='" + Request.remarks + "' where t.allocation_id='" + Request.allocation_id + "' and t.exp_status=1 and t.status=1";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.message = "Approved Successfully";

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "Failed";
                            response.message = "Failed";


                        }



                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Loan Not Found";

                    }
                    return response;
                }
            }
            if (Request.flag == 2)
            {
                int lnno = 0;
                string ln = Convert.ToString(lnno);
                if (Request.LOAN_NO != null && Request.LOAN_NO != ln)
                {
                    string q1 = "select count(*) from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=1";

                    int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                    if (count1 > 0)
                    {
                        string query2 = "update  TBL_REPO_ALLOCATION t set t.status=3,t.approved_by='" + Request.APPROVED_BY + "',t.approved_date=sysdate,t.remarks='" + Request.remarks + "' where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=1";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.message = "Rejected Successfully";

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "Failed";
                            response.message = "Failed";


                        }



                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Loan Not Found";

                    }
                    return response;
                }
                if (Request.allocation_id != null && Request.allocation_id != 0)
                {
                    string q1 = "select count(*) from tbl_repo_allocation t where t.allocation_id='" + Request.allocation_id + "' and t.exp_status=1 and t.status=1";

                    int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                    if (count1 > 0)
                    {
                        string query2 = "update  TBL_REPO_ALLOCATION t set t.status=3,t.approved_by='" + Request.APPROVED_BY + "',t.approved_date=to_date('" + Request.APPROVED_DATE + "','dd-mm-yyyy'),t.remarks='" + Request.remarks + "' where t.allocation_id='" + Request.allocation_id + "' and t.exp_status=1 and t.status=1";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.message = "Rejected Successfully";

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "Failed";
                            response.message = "Failed";


                        }



                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Loan Not Found";

                    }
                    return response;
                }
            }
            return response;



        }


        public RepoResponse Approveget(ApprovegetRequest Request)
        {
            RepoResponse response = new RepoResponse();
            if (Request.flag == 1)
            {
                string q1 = "select count(*) from tbl_repo_allocation t where t.allocation_id='" + Request.allocation_id + "' and t.exp_status=1 and t.status=1";
                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                if (count1 > 0)
                {
                    string query2 = "select t.loan_no, t.state, t.branch, t.allocated_emp_code, t.allocated_emp_name, t.allocated_date, t.modified_date, t.requested_by, t.requested_date from tbl_repo_allocation t where t.allocation_id='" + Request.allocation_id + "' and t.exp_status=1 and t.status=1";
                    //int result = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                    List<RepoallocProperties> repoProperties = objDbConnectionHandler.GetRecords<RepoallocProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                    if (repoProperties.Count > 0)
                    {
                        response.repoProperties = repoProperties;
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.message = "Success";


                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Failed";


                    }



                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Loan Not Found";

                }
                return response;
            }
            if (Request.flag == 2)
            {
                string q1 = "select count(*) from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=1";

                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                if (count1 > 0)
                {
                    string query2 = "select t.loan_no, t.state, t.branch, t.allocated_emp_code, t.allocated_emp_name, t.allocated_date, t.modified_date, t.requested_by, t.requested_date from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=1";
                    //int result = objDbConnectionHandler.GetRecords<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                    List<RepoallocProperties> repoProperties = objDbConnectionHandler.GetRecords<RepoallocProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                    if (repoProperties.Count > 0)
                    {
                        response.repoProperties = repoProperties;
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.message = "Success";


                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Failed";


                    }



                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Loan Not Found";

                }
                return response;
            }
            return response;


        }

        public ReallocateResponse reallocation(ReallocationRequest Request)
        {
            ReallocateResponse response = new ReallocateResponse();


            if (Request.flag == 1)
            {

                string q1 = "select count(*) from tbl_repo_allocation t where t.allocated_emp_code='" + Request.ALLOCATED_EMP_CODE + "'";
                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);
                // if (count1 == 0)
                // {
                if (count1 > 0)
                {
                    string query2 = "update TBL_REPO_ALLOCATION t set t.alloc_history='" + Request.ALLOCATED_EMP_CODE + "',t.allocated_emp_code='" + Request.REALLOCATED_EMP_CODE + "',t.allocated_emp_name='" + Request.REALLOCATED_EMP_NAME + "',t.status=1,t.allocated_date_history=t.allocated_date,t.allocated_date='" + Request.REALLOCATED_DATE + "'where t.allocated_emp_code='" + Request.ALLOCATED_EMP_CODE + "'and t.exp_status=1 and t.status=2";
                    int result1 = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);

                    if (result1 > 0)
                    {
                        //response.repoProperties = repoProperties;
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.message = "Reallocated Successfully";
                        // response.id = id;

                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Failed";


                    }
                    return response;

                }







                // int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);



                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "No data found";


                }
                return response;

            }

            if (Request.flag == 2)
            {
                string q1 = "select count(*) from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "'";
                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                // if (count1 == 0)
                // {
                if (count1 > 0)
                {
                    string emp_code = "select t.allocated_emp_code from TBL_REPO_ALLOCATION t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=2";
                    int code = objDbConnectionHandler.GetRecord<int>(emp_code, DbConnectionHandler.SQLMode.Query, null);
                    string query2 = "update TBL_REPO_ALLOCATION t set t.alloc_history='" + code + "',t.allocated_emp_code='" + Request.REALLOCATED_EMP_CODE + "',t.allocated_emp_name='" + Request.REALLOCATED_EMP_NAME + "',t.status=1,t.allocated_date_history=t.allocated_date,t.allocated_date='" + Request.REALLOCATED_DATE + "'where t.loan_no='" + Request.LOAN_NO + "'and t.exp_status=1 and t.status=2";
                    int result1 = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);

                    if (result1 > 0)
                    {
                        //response.repoProperties = repoProperties;
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.message = "Reallocated Successfully";
                        // response.id = id;

                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Failed";


                    }
                    return response;

                }







                // int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);



                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "No data found";


                }
            }
            return response;
        }


        public ReportgetResponse reportget(ReportgetRequest Request)
        {
            ReportgetResponse response = new ReportgetResponse();

            string query2 = "select t.loan_no,t.state,t.branch,t.customer_name,t.calling_feedback,t.home_visit_remark,t.visit,r.allocated_emp_code,r.allocated_emp_name,r.allocated_date from MAVEF.FOLLOW_UP_DATA t ,lms_tw.tbl_repo_allocation r where r.allocated_date='" + Request.DATE + "'and t.loan_no=r.loan_no";
           // int result = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
            List<ReportgetProperties> reportProperties = objDbConnectionHandler.GetRecords<ReportgetProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
            if (reportProperties.Count > 0)
            {
                response.reportProperties = reportProperties;
                response.status.flag = ProcessStatus.success;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                //response.message = "Success";


            }




            else
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                //response.message = "Loan Not Found";

            }
            return response;


        }

        public ReallocateResponse add_user(AdduserRequest Request)
        {
            ReallocateResponse response = new ReallocateResponse();
            //List<string> _CMD = new List<string>();
            //string exception_remarks = null;
            //int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10015 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
            if (Request.flag == 1)
            {
                //    for (int i = 0; i < Request.Repo.Count(); i++)
                //    {
                //int status_id = 1;
                string q1 = "select count(*) from TWF_ALLOCATIONS_USER t where t.emp_code='" + Request.emp_code + "'";
                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);
                if (count1 == 0)
                {
                    string user = "select count(t.user_id) from user_master t where t.product_id = '" + Request.prod_id + "' and t.user_id ='" + Request.emp_code + "'";
                    int user_id = objDbConnectionHandler.GetRecord<int>(user, DbConnectionHandler.SQLMode.Query, null);
                    string username = "select t.emp_name from user_master t where t.product_id = '" + Request.prod_id + "' and t.user_id ='" + Request.emp_code + "'";
                    string user_name = objDbConnectionHandler.GetRecord<string>(username, DbConnectionHandler.SQLMode.Query, null);
                    if (user_id > 0)
                    {
                        if (Request.prod_id == 43 || Request.prod_id == 44 || Request.prod_id == 45 || Request.prod_id == 46)
                        {
                            string adduser = "insert into TWF_ALLOCATIONS_USER t(emp_code,lm_name,dep)values('" + Request.emp_code + "','" + user_name + "','TWF')";
                            int result = objDbConnectionHandler.ExecuteNonQuery(adduser, DbConnectionHandler.SQLMode.Query, null);
                            if (result > 0)
                            {
                                //response.repoProperties = repoProperties;
                                response.status.flag = ProcessStatus.success;
                                response.status.code = APIStatus.success;
                                response.status.message = "Success";
                                response.message = "Inserted Successfully";
                                return response;
                                // response.id = id;

                            }
                            else
                            {
                                response.status.flag = ProcessStatus.failed;
                                response.status.code = APIStatus.failed;
                                response.status.message = "Failed";
                                response.message = "Failed";
                                return response;


                            }
                        }
                        if (Request.prod_id == 10 || Request.prod_id == 11 || Request.prod_id == 12 || Request.prod_id == 13)
                        {
                            string adduser = "insert into TWF_ALLOCATIONS_USER t(emp_code,lm_name,dep)values('" + Request.emp_code + "','" + user_name + "','CV,CAR,FE')";
                            int result = objDbConnectionHandler.ExecuteNonQuery(adduser, DbConnectionHandler.SQLMode.Query, null);
                            if (result > 0)
                            {
                                //response.repoProperties = repoProperties;
                                response.status.flag = ProcessStatus.success;
                                response.status.code = APIStatus.success;
                                response.status.message = "Success";
                                response.message = "Inserted Successfully";
                                return response;
                                // response.id = id;

                            }
                            else
                            {
                                response.status.flag = ProcessStatus.failed;
                                response.status.code = APIStatus.failed;
                                response.status.message = "Failed";
                                response.message = "Failed";
                                return response;


                            }
                        }
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "User id doesnt exist";
                        return response;
                    }

                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Already added";
                    return response;
                }
                return response;
            }
            else if (Request.flag == 2)
            {
                string q2 = "delete from  TWF_ALLOCATIONS_USER t where t.emp_code='" + Request.emp_code + "'";
                int result = objDbConnectionHandler.ExecuteNonQuery(q2, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.message = "Deleted Successfully";
                    return response;

                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Failed";
                    return response;
                }


            }
            return response;

            //if (count1 != 0)
            //{
            //    status_id = 0;
            //    exception_remarks = "Already Requested";
            //}
            //_CMD.Add("insert into tbl_repo_allocation t(LOAN_NO, STATE, BRANCH, ALLOCATED_EMP_CODE, ALLOCATED_EMP_NAME, STATUS, REQUESTED_BY, REQUESTED_DATE,allocation_id,exp_remarks,exp_status)values('" + Request.Repo[i].LOAN_NO + "','" + Request.Repo[i].STATE + "','" + Request.Repo[i].BRANCH + "','" + Request.Repo[i].ALLOCATED_EMP_CODE + "','" + Request.Repo[i].ALLOCATED_EMP_NAME + "','1','" + Request.Repo[i].REQUESTED_BY + "',to_date('" + Request.Repo[i].REQUESTED_DATE + "','dd-mm-yyyy'),'" + id + "','" + exception_remarks + "','" + status_id + "')");





            // }
            // int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
            //CMD.Add("update key_master set value=value+1 where key_id = 10015 and firm_id = 0 and branch_id = 0 and module_id = 3");
            //int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

            // return response;
            // }
            //    else if (Request.flag == 2)
            //    {
            //        string q2 = "delete from tbl_repo_loan_data t where t.loan_no='" + Request.LOAN_NO + "'";
            //        int result = objDbConnectionHandler.ExecuteNonQuery(q2, DbConnectionHandler.SQLMode.Query, null);
            //        if (result > 0)
            //        {
            //            response.status.flag = ProcessStatus.success;
            //            response.status.code = APIStatus.success;
            //            response.status.message = "Success";
            //            response.message = "Success";

            //        }
            //        else
            //        {
            //            response.status.flag = ProcessStatus.failed;
            //            response.status.code = APIStatus.failed;
            //            response.status.message = "Failed";
            //            response.message = "Failed";
            //        }



            //    }
            //    else
            //    {
            //        response.status.flag = ProcessStatus.failed;
            //        response.status.code = APIStatus.failed;
            //        response.status.message = "Failed";
            //        response.message = "Invalid Flag";

            //    }
            //    return response;
        }

        public RepoResponse Reallocationget(ReallocationgetRequest Request)
        {
            RepoResponse response = new RepoResponse();
            if (Request.flag == 1)
            {
                string q1 = "select count(*) from tbl_repo_allocation t where t.allocated_emp_code='" + Request.emp_code + "' and t.exp_status=1 and t.status=2";
                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                if (count1 > 0)
                {
                    string query2 = "select t.loan_no, t.state, t.branch, t.allocated_emp_code, t.allocated_emp_name, t.allocated_date, t.modified_date, t.requested_by, t.requested_date from tbl_repo_allocation t where t.allocated_emp_code='" + Request.emp_code + "' and t.exp_status=1 and t.status=2";
                   // int result = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                    List<RepoallocProperties> repoProperties = objDbConnectionHandler.GetRecords<RepoallocProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                    if (repoProperties.Count > 0)
                    {
                        response.repoProperties = repoProperties;
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.message = "Success";


                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Failed";


                    }



                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Loan Not Found";

                }
                return response;
            }
            if (Request.flag == 2)
            {
                string q1 = "select count(*) from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=2";

                int count1 = objDbConnectionHandler.GetRecord<int>(q1, DbConnectionHandler.SQLMode.Query, null);

                if (count1 > 0)
                {
                    string query2 = "select t.loan_no, t.state, t.branch, t.allocated_emp_code, t.allocated_emp_name, t.allocated_date, t.modified_date, t.requested_by, t.requested_date from tbl_repo_allocation t where t.loan_no='" + Request.LOAN_NO + "' and t.exp_status=1 and t.status=2";
                    //int result = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                    List<RepoallocProperties> repoProperties = objDbConnectionHandler.GetRecords<RepoallocProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                    if (repoProperties.Count > 0)
                    {
                        response.repoProperties = repoProperties;
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.message = "Success";


                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.message = "Failed";


                    }



                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.message = "Loan Not Found";

                }
                return response;
            }
            return response;


        }


        public productlistResponse productlist(productlistRequest Request)
        {
            productlistResponse response = new productlistResponse();

            string query2 = "select t.product_id,t.product_name from product_master t where t.status_id=1";
            //int result = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
            List<productlistProperties> productProperties = objDbConnectionHandler.GetRecords<productlistProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
            if (productProperties.Count > 0)
            {
                response.productProperties = productProperties;
                response.status.flag = ProcessStatus.success;
                response.status.code = APIStatus.success;
                response.status.message = "Success";



            }
            else
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";



            }

            return response;

        }
    }

}

