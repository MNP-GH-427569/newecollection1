using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/Scheme")]
    [ApiController]
    public class SchemeController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();       
        [HttpPost]
        public ActionResult<SchemeResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme";
                //SchemeResponse response = generalUtility.InvokePostHttpClient<SchemeResponse, SchemeRequest>(schemeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getSchemeData")]
        public ActionResult<SchemeResponse> Get([FromQuery]GeneralRequest generalRequest,string flag,string typeofscheme)
        {
            if (ModelState.IsValid)
            {

                string flag1 = generalUtility.DecryptPassword(flag);
                string typeofscheme1 = generalUtility.DecryptPassword(typeofscheme);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/getSchemeData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&flag=" + Convert.ToInt32(flag1) + "&typeofscheme= " + Convert.ToInt32(typeofscheme1) + "";
                //SchemeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSchemeDetails")]
        public ActionResult<SchemeDetailsResponse> Get([FromQuery]FirmRequest firmRequest,string schemeID, string occupationId)
        {
            if (ModelState.IsValid)
            {

                string schemeID1 = generalUtility.DecryptPassword(schemeID);
                string occupationId1 = generalUtility.DecryptPassword(occupationId);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);
                string ProductID1 = generalUtility.DecryptPassword(firmRequest.ProductID);


                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/getSchemeDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&schemeID=" + Convert.ToInt32(schemeID1) + "&ProductID="+ Convert.ToInt32(ProductID1) + "&occupationId="+ Convert.ToInt32(occupationId1);
                //SchemeDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("getSchemeEmployement")]
        public ActionResult<SchemeDetailsResponse> GetEmployement([FromQuery]FirmRequest firmRequest, string schemeID)
        {
            if (ModelState.IsValid)
            {

                string schemeID1 = generalUtility.DecryptPassword(schemeID);
                string firmid = generalUtility.DecryptPassword(firmRequest.FIRM_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/getSchemeEmployement?FIRM_ID=" + Convert.ToInt32(firmid) + "&schemeID=" + Convert.ToInt32(schemeID1) + "";
                //SchemeDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("getSchemeDataDetails")]
        public ActionResult<SchemeDataResponse> Get([FromQuery]SchemeDataRequest schemeDataRequest)
        {
            if (ModelState.IsValid)
            {

                string firmid = generalUtility.DecryptPassword(schemeDataRequest.FIRM_ID);
                string EMPLOYMENT_TYPE1 = generalUtility.DecryptPassword(schemeDataRequest.EMPLOYMENT_TYPE);
                string EMPLOYER_ID1 = generalUtility.DecryptPassword(schemeDataRequest.EMPLOYER_ID);
                string BRANCH_ID1 = generalUtility.DecryptPassword(schemeDataRequest.BRANCH_ID);
                string ASSET_CATEGORY1 = generalUtility.DecryptPassword(schemeDataRequest.ASSET_CATEGORY);
                string AGE1 = generalUtility.DecryptPassword(schemeDataRequest.AGE);
                string GENDER1 = generalUtility.DecryptPassword(schemeDataRequest.GENDER );
                string SCHEME_TYPE1 = generalUtility.DecryptPassword(schemeDataRequest.SCHEME_TYPE);
                string TYPE_OF_SCHEME1 = generalUtility.DecryptPassword(schemeDataRequest.TYPE_OF_SCHEME);
                string ProductId1 = generalUtility.DecryptPassword(schemeDataRequest.ProductId);
                string ApplicationId1 = generalUtility.DecryptPassword(schemeDataRequest.ApplicationId);



                
                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/getSchemeDataDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&EMPLOYMENT_TYPE=" + Convert.ToInt32(EMPLOYMENT_TYPE1) + "&EMPLOYER_ID=" + Convert.ToInt32(EMPLOYER_ID1) + "&BRANCH_ID= " + Convert.ToInt32(BRANCH_ID1) + "&ASSET_CATEGORY=" + Convert.ToInt32(ASSET_CATEGORY1) + "&AGE=" + Convert.ToInt32(AGE1) + "&GENDER=" + GENDER1 + "&SCHEME_TYPE=" + +Convert.ToInt32(SCHEME_TYPE1) + "&TYPE_OF_SCHEME=" + +Convert.ToInt32(TYPE_OF_SCHEME1) + "&ProductId=" + +Convert.ToInt32(ProductId1) + "&ApplicationId=" + +Convert.ToInt32(ApplicationId1) + "";
                //SchemeDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSchemePolicyDetails")]
        public ActionResult<SchemeDataResponse> Get([FromQuery]SchemePolicyRequest schemePolicyRequest)
        {
            if (ModelState.IsValid)
            {


                string firmid = generalUtility.DecryptPassword(schemePolicyRequest.FIRM_ID);
                string OCCUPATION_TYPE1 = generalUtility.DecryptPassword(schemePolicyRequest.OCCUPATION_TYPE);
                string SCHEME_ID1 = generalUtility.DecryptPassword(schemePolicyRequest.SCHEME_ID);
                string EXPERIENCE1 = generalUtility.DecryptPassword(schemePolicyRequest.EXPERIENCE);
                string TOT_EXPERIENCE1 = generalUtility.DecryptPassword(schemePolicyRequest.TOT_EXPERIENCE);
                string NEGATIVE_AREA1 = generalUtility.DecryptPassword(schemePolicyRequest.NEGATIVE_AREA);
                string ASSET_CATEGORY1 = generalUtility.DecryptPassword(schemePolicyRequest.ASSET_CATEGORY);
                string AGE1 = generalUtility.DecryptPassword(schemePolicyRequest.AGE);
                string RESIDENTIAL_STATUS1 = generalUtility.DecryptPassword(schemePolicyRequest.RESIDENTIAL_STATUS);
                string NET_INCOME1 = generalUtility.DecryptPassword(schemePolicyRequest.NET_INCOME);
                


                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/getSchemePolicyDetails?FIRM_ID=" + Convert.ToInt32(firmid) + "&OCCUPATION_TYPE=" + Convert.ToInt32(OCCUPATION_TYPE1) + "&SCHEME_ID=" + Convert.ToInt32(SCHEME_ID1) + "&EXPERIENCE=" + Convert.ToInt32(EXPERIENCE1) + "&TOT_EXPERIENCE=" + Convert.ToInt32(TOT_EXPERIENCE1) + "&NEGATIVE_AREA=" + Convert.ToInt32(NEGATIVE_AREA1) + "&ASSET_CATEGORY=" + Convert.ToInt32(ASSET_CATEGORY1) + "&AGE=" + Convert.ToInt32(AGE1) + "&RESIDENTIAL_STATUS=" + Convert.ToInt32(RESIDENTIAL_STATUS1) + "&NET_INCOME=" + Convert.ToDecimal(NET_INCOME1) + "";
                //SchemeDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateSchemes")]
        public ActionResult<SchemeResponse> Put([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/UpdateSchemes";
                //SchemeResponse response = generalUtility.InvokePostHttpClient<SchemeResponse, SchemeRequest>(schemeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteSchemes")]
        public ActionResult<SchemeResponse> Patch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1//Scheme/DeleteSchemes";
                //SchemeResponse response = generalUtility.InvokePostHttpClient<SchemeResponse, SchemePatchRequest>(schemeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getSchemeFillData")]
        public ActionResult<SchemeResponse> Get([FromQuery]GeneralRequest generalRequest, string flag, string typeofscheme, string branchId)
        {
            if (ModelState.IsValid)
            {

                string flag1 = generalUtility.DecryptPassword(flag);
                string typeofscheme1 = generalUtility.DecryptPassword(typeofscheme);
                string branchId1 = generalUtility.DecryptPassword(branchId);
                string firmid = generalUtility.DecryptPassword(generalRequest.FIRM_ID);
                string productid = generalUtility.DecryptPassword(generalRequest.PRODUCT_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/Scheme/getSchemeFillData?FIRM_ID=" + Convert.ToInt32(firmid) + "&PRODUCT_ID=" + Convert.ToInt32(productid) + "&flag=" + Convert.ToInt32(flag1) + "&typeofscheme= " + Convert.ToInt32(typeofscheme1) + "&branchId=" + Convert.ToInt32(branchId1) + "";
                //SchemeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeResponse>(Uri, null);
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