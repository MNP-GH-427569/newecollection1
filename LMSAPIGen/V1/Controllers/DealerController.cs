using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DealerController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getDealerData")]
        public ActionResult<DealerResponse> Get([FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getDealerData?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "";
                //DealerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerDtls")]
        public ActionResult<DealerResponse> Get([FromQuery]GeneralRequest generalRequest, string dealerType)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string dealerType1 = generalUtility.DecryptPassword(dealerType);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int dealerType2 = Convert.ToInt32(dealerType1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getDealerDtls?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&dealerType=" + dealerType2 + "";
                //DealerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerBranchData")]
        public ActionResult<DealerBranchResponse> Get([FromQuery]FirmRequest firmRequest, string dealerID)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string dealerID1 = generalUtility.DecryptPassword(dealerID);
                int firmid1 = Convert.ToInt32(firmid);
                int dealerID2 = Convert.ToInt32(dealerID1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getDealerBranchData?FIRM_ID=" + firmid1 + "&dealerID=" + dealerID2 + "";
                //DealerBranchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerBranchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getAllAccountDetails")]
        public ActionResult<AccountSearchResponse> Get([FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                int firmid1 = Convert.ToInt32(firmid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getAllAccountDetails?FIRM_ID=" + firmid1 + "";
                //AccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("VerifyGSTIN")]
        public ActionResult<GSTINCheckResponse> Get(string dealerID, string GSTIN, string addressId)
        {
            if (ModelState.IsValid)
            {
                string dealerID1 = generalUtility.DecryptPassword(dealerID);
                string GSTIN1 = generalUtility.DecryptPassword(GSTIN);
                string addressId1 = generalUtility.DecryptPassword(addressId);
                int addressId2 = Convert.ToInt32(addressId1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/VerifyGSTIN?dealerID=" + dealerID1 + "&GSTIN=" + GSTIN1 + "&addressId=" + addressId2 + "";
                //AccountSearchResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AccountSearchResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<DealerResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer";
                //DealerResponse response = generalUtility.InvokePostHttpClient<DealerResponse, DealerRequest>(dealerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateDealer")]
        public ActionResult<DealerResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/UpdateDealer";
                //DealerResponse response = generalUtility.InvokePostHttpClient<DealerResponse, DealerRequest>(dealerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteDealer")]
        public ActionResult<DealerResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/DeleteDealer";
                //DealerResponse response = generalUtility.InvokePostHttpClient<DealerResponse, DealerRequest>(dealerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("UpdateDealerStatus")]
        public ActionResult<UpdateDealerResponse> Put1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/UpdateDealerStatus";
                //UpdateDealerResponse response = generalUtility.InvokePostHttpClient<UpdateDealerResponse, UpdateDealerRequest>(dealerRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getInActiveDealer")]
        public ActionResult<InactiveDealerResponse> Get([FromQuery]GeneralRequest generalRequest, [FromQuery] InactiveDealerRequest objReq)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(objReq.PRODUCT_ID);
                string flag1 = generalUtility.DecryptPassword(generalRequest.flag);
                string branchid = generalUtility.DecryptPassword(objReq.Branch_ID);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int flag2 = Convert.ToInt32(flag1);
                int branchid1 = Convert.ToInt32(branchid);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getInActiveDealer?FIRM_ID=" + firmid1 + " &PRODUCT_ID=" + productid1 + "&flag=" + flag2 + "&Branch_ID=" + branchid1 + "";
                //InactiveDealerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InactiveDealerResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerImage")]
        public ActionResult<DealerImageResponse> Get(string DealerId)
        {
            if (ModelState.IsValid)
            {
                string DealerId1 = generalUtility.DecryptPassword(DealerId);
                int DealerId2 = Convert.ToInt32(DealerId1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getDealerImage?DealerId=" + DealerId2;
                //DealerImageResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerImageResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getDealerDataas")]
        public ActionResult<DealerResponse> GetData([FromQuery]GeneralRequest generalRequest, string dealer_id)
        {
            if (ModelState.IsValid)
            {
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);
                string flag1 = generalUtility.DecryptPassword(generalRequest.flag);
                string DealerId = generalUtility.DecryptPassword(dealer_id);
                int firmid1 = Convert.ToInt32(firmid);
                int productid1 = Convert.ToInt32(productid);
                int flag2 = Convert.ToInt32(flag1);
                int DealerId1 = Convert.ToInt32(DealerId);
                //string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getDealerDataas?FIRM_ID=" + generalRequest.FIRM_ID + "&PRODUCT_ID="+generalRequest.PRODUCT_ID +"&dealer_id =" + dealer_id+"";
                string Uri = appConfiguration.BaseUrlGen + "v1/Dealer/getDealerDataas?FIRM_ID=" + firmid1 + "&PRODUCT_ID=" + productid1 + "&flag=" + flag2 + "&dealer_id=" + DealerId1 + "";
                //DealerResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DealerResponse>(Uri, null);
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


