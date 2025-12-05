using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static GlobalValues.GlobalVariables;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    public class StringMatchController : ControllerBase
    {
        [HttpGet("Match")]
        public ActionResult<StringMatchResponse> GetOccupation([FromQuery] StringMatchRequest stringMatchRequest)
        {
            StringMatchResponse response = new StringMatchResponse();
            try
            {
                SimilarString similarString = new SimilarString();
                double percent;//= similarString.CalculateSimilarity(stringMatchRequest.FirstString.ToUpper(), stringMatchRequest.SecondString.ToUpper());
                double i = similarString.SimilarText(stringMatchRequest.FirstString.ToUpper().Trim(), stringMatchRequest.SecondString.ToUpper().Trim(), out percent);
                response.MatchPercentage = Convert.ToInt32(percent);
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return Ok(response);
        }
    }
}
