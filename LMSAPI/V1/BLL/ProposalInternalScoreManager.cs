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
    public class ProposalInternalScoreManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ProposalInternalScoreResponse AddInternalScore(ProposalInternalScoreRequest internalScoreRequest)
        {
            ProposalInternalScoreResponse scoreResponse = new ProposalInternalScoreResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            List<string> cmd = new List<string>();
            try
            {
                int propcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_quotation_mst where Proposal_id=" + internalScoreRequest.proposalId, DbConnectionHandler.SQLMode.Query, null);
                if (propcnt == 0)
                {
                    scoreResponse.status.code = APIStatus.failed;
                    scoreResponse.status.message = "Please Provide a Valid Proposal Id";
                    scoreResponse.status.flag = ProcessStatus.failed;
                    return scoreResponse;
                }

                int intcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_quot_customer where Proposal_id=" + internalScoreRequest.proposalId, DbConnectionHandler.SQLMode.Query, null);
                if (intcnt == 0)
                {

                    //    cmd.Add("insert into loan_quotation_mst()values('" + internalScoreRequest.proposalId + "'," + internalScoreRequest.internalScore + ",'" + internalScoreRequest.type + "','" + internalScoreRequest.enterby + "',sysdate,'','')");
                    //}
                    //else
                    //{
                    // need a history table for insert updated data
                    //   cmd.Add("insert into            select * from              where proposal_id='" + internalScoreRequest.proposalId + "'and type='"+ internalScoreRequest.type+ "'");
                    cmd.Add("update  LOAN_QUOTATION_MST set internal_score=" + internalScoreRequest.internalScore + "where proposal_id='" + internalScoreRequest.proposalId + "' and and CUST_ID='" + internalScoreRequest.customerId + "'");
                }
                objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                scoreResponse.status.code = APIStatus.success;
                scoreResponse.status.message = "Success";
                scoreResponse.status.flag = ProcessStatus.success;
                return scoreResponse;
            }
            catch (Exception ex)
            {
                scoreResponse.status.flag = ProcessStatus.failed;
                scoreResponse.status.code = APIStatus.exception;
                scoreResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("ProposalInternalScore", internalScoreRequest.ToString(), ex.Message, null);

                return scoreResponse;

            }
        }
        //public ProposalInternalScoreResponse AddBureauScore(ProposalBureauScoreRequest internalScoreRequest)
        //{
        //    ProposalInternalScoreResponse scoreResponse = new ProposalInternalScoreResponse();
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    List<string> cmd = new List<string>();
        //    try
        //    {
        //        int propcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_quotation_mst where Proposal_id=" + internalScoreRequest.proposalId, DbConnectionHandler.SQLMode.Query, null);
        //        if (propcnt == 0)
        //        {
        //            scoreResponse.status.code = APIStatus.failed;
        //            scoreResponse.status.message = "Please Provide a Valid Proposal Id";
        //            scoreResponse.status.flag = ProcessStatus.failed;
        //            return scoreResponse;
        //        }

        //        int intcnt= objDbConnectionHandler.GetRecord<int>("select count(*) from loan_quot_customer where Proposal_id=" + internalScoreRequest.proposalId, DbConnectionHandler.SQLMode.Query, null);
        //        if(intcnt==0)
        //        {

        //        //    cmd.Add("insert into loan_quotation_mst()values('" + internalScoreRequest.proposalId + "'," + internalScoreRequest.internalScore + ",'" + internalScoreRequest.type + "','" + internalScoreRequest.enterby + "',sysdate,'','')");
        //        //}
        //        //else
        //        //{
        //            // need a history table for insert updated data
        //         //   cmd.Add("insert into            select * from              where proposal_id='" + internalScoreRequest.proposalId + "'and type='"+ internalScoreRequest.type+ "'");
        //            cmd.Add("update  loan_quot_customer set BUREAU_SCORE=" + internalScoreRequest.bureauScore + "where proposal_id='" + internalScoreRequest.proposalId + "' and APPLICANT_TYPE='" + internalScoreRequest.type + "' and CUST_ID='"+ internalScoreRequest.customerId + "'");
        //        }
        //        objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        scoreResponse.status.code = APIStatus.success;
        //        scoreResponse.status.message = "Success";
        //        scoreResponse.status.flag = ProcessStatus.success;
        //        return scoreResponse;
        //    }
        //    catch (Exception ex)
        //    {
        //        scoreResponse.status.flag = ProcessStatus.failed;
        //        scoreResponse.status.code = APIStatus.exception;
        //        scoreResponse.status.message = ex.Message;
        //        return scoreResponse;
        //    }
        //}


        //public GetInternalScoreResponse GetScore(GetInternalScoreRequest scoreRequest)
        //{
        //    GetInternalScoreResponse scoreResponse = new GetInternalScoreResponse();

        //    objDbConnectionHandler = new DbConnectionHandler();

        //    string query;
        //    try
        //    {
        //        int propcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_quotation_mst where Proposal_id=" + scoreRequest.proposalId, DbConnectionHandler.SQLMode.Query, null);
        //        if (propcnt == 0)
        //        {
        //            scoreResponse.status.code = APIStatus.failed;
        //            scoreResponse.status.message = "Please Provide a Valid Proposal Id";
        //            scoreResponse.status.flag = ProcessStatus.failed;
        //            return scoreResponse;
        //        }
        //        query = "select * from  LOAN_QUOT_CUSTOMER  where proposal_id='" + scoreRequest.proposalId+ "'";
        //        List<GetInternalScoreProperties> scoreProperties = objDbConnectionHandler.GetRecords<GetInternalScoreProperties>(query, DbConnectionHandler.SQLMode.Query, null);
        //        if (scoreProperties != null)
        //        {
        //            scoreResponse.scoreProperties = scoreProperties;
        //            scoreResponse.status.code = APIStatus.success;
        //            scoreResponse.status.message = "Success";
        //            scoreResponse.status.flag = ProcessStatus.success;
        //            return scoreResponse;
        //        }
        //        else
        //        {
        //            scoreResponse.status.code = APIStatus.no_Data_Found;
        //            scoreResponse.status.message = "No Data Found";
        //            scoreResponse.status.flag = ProcessStatus.success;
        //            return scoreResponse;
        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        scoreResponse.status.flag = ProcessStatus.failed;
        //        scoreResponse.status.code = APIStatus.exception;
        //        scoreResponse.status.message = ex.Message;
        //        return scoreResponse;
        //    }
        //}
    }
}
