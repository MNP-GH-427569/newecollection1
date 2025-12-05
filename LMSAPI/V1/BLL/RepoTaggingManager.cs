using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using static GlobalValues.GlobalVariables;


namespace LMSAPI.V1.BLL
{
    public class RepoTaggingManager
    {
       DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();



        public CheckResponse repotagging(CheckRquest request)
        {


            CheckResponse Response = new CheckResponse();
            string qry = string.Empty;
            try
            {
                if (request.flag == 1)
                {
                    int count = objDbConnectionHandler.ExecuteScalar<int>("select LEVELSTATUS from LMS_AUCTION.AUC_REPO_TAG where LOANID='" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (count == 1)
                    {

                        Response.status.code = APIStatus.success;
                        Response.status.message = "Repo Tagged";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Repo not Tagged";
                        Response.status.flag = ProcessStatus.failed;
                    }

                }
                else
                {
                    int count1 = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from loan_collectiondtl lc where lc.reason_id in(1,2,3) and lc.loan_id='" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (count1 > 0)
                    {



                        Response.status.code = APIStatus.success;
                        Response.status.message = "This Loan closed through Repo Sale, so ensure the NOC delivery to concern person";
                        Response.status.flag = ProcessStatus.success;

                    }

                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }



        public CheckrepResponse repo(CheckrepRquest request)
        {


            CheckrepResponse Response = new CheckrepResponse();
            try
            {

              



                    int lnstatus = objDbConnectionHandler.ExecuteScalar<int>("select l.loan_status from loan_master l where l.loan_id='" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (lnstatus == 1)
                {



                    int disburesedamt = objDbConnectionHandler.ExecuteScalar<int>("select d.disbused_amount from disbursement_details d join loan_master l on l.application_id=d.application_id and d.status_id=3 and l.loan_id='" + request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (request.Sale_Amnt >= 0 | disburesedamt >= 0)
                    { 
                     
                        if (request.Sale_Amnt == disburesedamt)
                        {



                            string query1 = "select lm.customer_name from loan_master lm where lm.loan_id='" + request.LOAN_ID + "'";
                            string Name = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);



                            if (Name != null)
                            {

                                Response.Name = Name;
                                Response.status.code = APIStatus.success;
                                Response.status.message = "Success";
                                Response.status.flag = ProcessStatus.success;

                            }

                        }
                        else
                        {

                            string query1 = "select lm.customer_name from loan_master lm where lm.loan_id='" + request.LOAN_ID + "'";
                            string Name = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);



                            if (Name != null)
                            {
                                int balance = request.Sale_Amnt - disburesedamt;
                                


                                    Response.Name = Name;
                                    
                                    Response.status.code = APIStatus.success;
                                    Response.status.message = "Balance Amount is : " + balance + " , Need To Knock Off";
                                    Response.status.flag = ProcessStatus.failed;
                                
                            }
                        }
                    }
                    else
                    {
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Invalid Loan Amount and Sale Amount";
                        Response.status.flag = ProcessStatus.failed;
                    }

                }

                else
                {
                     Response.status.code = APIStatus.success;
                     Response.status.message = "Loan Is Not Active";
                     Response.status.flag = ProcessStatus.failed;
                }
                



               
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }


    }
}
