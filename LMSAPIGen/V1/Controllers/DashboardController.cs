using System;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Dashboard")]
    public class DashboardController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getDisbursementDB")]
        public ActionResult<DisbursementDBResponse> Get(string firmId, string flag)
        {
            if (ModelState.IsValid)
            {
                string firmId1 = generalUtility.DecryptPassword(firmId);
                string flag1 = generalUtility.DecryptPassword(flag);
                int firmId2 = Convert.ToInt32(firmId1);
                int flag2 = Convert.ToInt32(flag1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dashboard/getDisbursementDB?firmId=" + firmId2 + "&flag=" + flag2 + "";
                //DisbursementDBResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DisbursementDBResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getBucketDB")]
        public ActionResult<BucketDBResponse> Get(string bucket)
        {
            if (ModelState.IsValid)
            {
                string bucket1 = generalUtility.DecryptPassword(bucket.ToString());
                int bucket2 = Convert.ToInt32(bucket1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dashboard/getBucketDB?bucket=" + bucket2 + "";
                //BucketDBResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BucketDBResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

