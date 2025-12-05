using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using System;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/Products")]
    [ApiController]
    public class ProductMasterController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet]
        public ActionResult<ProductMasterResponse> Get(string flag, [FromQuery]FirmRequest firmRequest)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(flag);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string prod = generalUtility.DecryptPassword(firmRequest.ProductID);

                int flag2 = Convert.ToInt32(flag1);
                int firmid1 = Convert.ToInt32(firmid);
                int prod1= Convert.ToInt32(prod);
                string Uri = appConfiguration.BaseUrlGen + "v1/Products?flag=" + flag2 + "&FIRM_ID=" + firmid1 + "&ProductID="+ prod+"";
                //ProductMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ProductMasterResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<ProductMasterResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Products";
                //ProductMasterResponse response = generalUtility.InvokePostHttpClient<ProductMasterResponse, ProductMasterRequest>(productMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateProducts")]
        public ActionResult<ProductMasterResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1//Products/UpdateProducts";
                //ProductMasterResponse response = generalUtility.InvokePostHttpClient<ProductMasterResponse, ProductMasterRequest>(productMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteProducts")]
        public ActionResult<ProductMasterResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1//Products/DeleteProducts";
                //ProductMasterResponse response = generalUtility.InvokePostHttpClient<ProductMasterResponse, ProductMasterRequest>(productMasterRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetProductAccno")]
        public ActionResult<ProductMasterResponse> GetProductAccno(string productid)
        {
            if (ModelState.IsValid)
            {
                string productid1 = generalUtility.DecryptPassword(productid);
                int productid2 = Convert.ToInt32(productid1);
                string Uri = appConfiguration.BaseUrlGen + "v1/Products/GetProductAccno?productid=" + productid2 + "";
                //ProductMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ProductMasterResponse>(Uri, null);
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
