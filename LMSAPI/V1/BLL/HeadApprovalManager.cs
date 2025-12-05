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
    public class HeadApprovalManager
    {

        public HeadApprovalResponse HeadApproval(HeadApprovalRequest request)
        {
            HeadApprovalResponse Response = new HeadApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                string Query = "select count(*) from loan_collectiondtl t where t.reason_id in('1','2')";
                int cnt = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);
                string Queryy = "select t.product_id from loan_master t where t.loan_id ='" + request.loan_id + "'  ";
                int product = objDbConnectionHandler.GetRecord<int>(Queryy, DbConnectionHandler.SQLMode.Query, null);

                if (cnt > 0)
                {
                    int role_dtl = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl == 1)
                    {


                        string query = "select count(t.loan_id) from loan_collectiondtl t where t.final_settlement_value = 0 AND t.loan_id ='" + request.loan_id + "' and t.approved_by is NOT Null";
                        int cnt1 = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        if (cnt1 > 0)
                        {
                            int role = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role == 1)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to NCM";
                            Response.status.flag = ProcessStatus.failed;
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }

                    int role_dtl1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl1 == 2)
                    {
                        string query2 = "select l.closure_waived_amount from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where  l.charge_name='Principal Amount' AND t.loan_id ='" + request.loan_id + "' and t.approved_by is NOT Null";
                        int closurewaivedamount = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (closurewaivedamount == 0)
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 2)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to DBH";
                            Response.status.flag = ProcessStatus.failed;
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                    int role_dtl2 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl2 == 3)
                    {
                        string query3 = "select l.closure_waived_amount from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where  l.charge_name='Principal Amount' AND t.loan_id ='" + request.loan_id + "' and t.approved_by is NOT Null";

                        int closurewaivedamount1 = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);
                        string query = "select t.short_fall from role_details t where t.role_id = 3 and t.product_id = " + product + "";
                        string short_fall = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                        if (closurewaivedamount1 <= Convert.ToInt32(short_fall) && closurewaivedamount1 != 0)
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 3)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to HC";
                            Response.status.flag = ProcessStatus.failed;
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                    int role_dtl3 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl3 == 4)
                    {
                        string query4 = "select l.closure_waived_amount from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where  l.charge_name='Principal Amount' AND t.loan_id ='" + request.loan_id + "' and t.approved_by is NOT Null";

                        int closurewaivedamount2 = objDbConnectionHandler.GetRecord<int>(query4, DbConnectionHandler.SQLMode.Query, null);
                        string query = "select t.short_fall from role_details t where t.role_id = 4 and t.product_id = " + product + "";
                        string short_fall = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                        if (closurewaivedamount2 > Convert.ToInt32(short_fall))
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 4)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to BH";
                            Response.status.flag = ProcessStatus.failed;
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }

                    int role_dtl5 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl5 == 5)
                    {
                        string query6 = "select  round(CASE WHEN t.principal_outstanding = 0 then 0 ELSE (l.closure_waived_amount / t.principal_outstanding) * 100 END,2) AS percentage from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where t.loan_id ='"+request.loan_id+ "' and l.charge_name ='Principal Amount'";
                        int closurewaivedamount4 = objDbConnectionHandler.GetRecord<int>(query6, DbConnectionHandler.SQLMode.Query, null);
                        string query9 = "select t.short_fall_per from role_details t where t.role_id = 5 and t.product_id = " + product + "";
                        string short_fall_per = objDbConnectionHandler.GetRecord<string>(query9, DbConnectionHandler.SQLMode.Query, null);


                        if (closurewaivedamount4 <= Convert.ToInt32(short_fall_per))
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 5)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to BH";
                            Response.status.flag = ProcessStatus.failed;
                        
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                    int role_dtl6 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl6 == 6)
                    {
                        string query7 = "select round(CASE WHEN t.principal_outstanding = 0 then 0 ELSE (l.closure_waived_amount / t.principal_outstanding) * 100 END,2) AS percentage from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where t.loan_id ='" + request.loan_id + "' and l.charge_name ='Principal Amount'";
                        int closurewaivedamount5 = objDbConnectionHandler.GetRecord<int>(query7, DbConnectionHandler.SQLMode.Query, null);
                        string query10 = "select t.short_fall_per from role_details t where t.role_id = 6 and t.product_id = " + product + "";
                        string short_fall_per1 = objDbConnectionHandler.GetRecord<string>(query10, DbConnectionHandler.SQLMode.Query, null);

                        string[] nwstr = new string[2];
                        nwstr = short_fall_per1.Split("&");


                        if (closurewaivedamount5 > Convert.ToInt32(nwstr[0]) && closurewaivedamount5 <= Convert.ToInt32(nwstr[1]))
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 6)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                     
                    else
                    {
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Only applicable to HC";
                        Response.status.flag = ProcessStatus.failed;
                    }

                        return Response;
                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                    int role_dtl7 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl7 == 7)
                    {
                        string query8 = "select round(CASE WHEN t.principal_outstanding = 0 then 0 ELSE (l.closure_waived_amount / t.principal_outstanding) * 100 END,2) AS percentage from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where t.loan_id ='" + request.loan_id + "' and l.charge_name ='Principal Amount'";
                        int closurewaivedamount6 = objDbConnectionHandler.GetRecord<int>(query8, DbConnectionHandler.SQLMode.Query, null);
                        string query11 = "select t.short_fall_per from role_details t where t.role_id = 7 and t.product_id = " + product + "";
                        int short_fall_per2 = objDbConnectionHandler.GetRecord<int>(query11, DbConnectionHandler.SQLMode.Query, null);

                        if (closurewaivedamount6 > Convert.ToInt32(short_fall_per2))
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 7)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to BH";
                            Response.status.flag = ProcessStatus.failed;
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                    int role_dtl4 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (role_dtl4 == 8)
                    {
                        string query5 = "select l.closure_waived_amount from loan_collectiondtl t join LOAN_COLL_WAIVERBIFURICATION l on t.loan_id = l.loan_id where  l.charge_name='Principal Amount' AND t.loan_id ='" + request.loan_id + "' and t.approved_by is NOT Null";

                        int closurewaivedamount3 = objDbConnectionHandler.GetRecord<int>(query5, DbConnectionHandler.SQLMode.Query, null);
                        if (closurewaivedamount3 == 0)
                        {
                            int role1 = objDbConnectionHandler.ExecuteScalar<int>("select t.role_id from role_details t  where t.product_id =" + product + " and t.emp_code='" + request.emp_code + "'", DbConnectionHandler.SQLMode.Query, null);
                            if (role1 == 8)
                            {
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;
                            }
                            else
                            {
                                Response.status.code = APIStatus.failed;
                                Response.status.message = "Failed";
                                Response.status.flag = ProcessStatus.failed;
                            }
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Only applicable to NCH";
                            Response.status.flag = ProcessStatus.failed;
                        }
                        
                        return Response;

                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                }
            }

            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }
    }
}
