using DataAccessLibrary;
using ECOLLECTIONPUBLIC.Controllers;
using ECOLLECTIONPUBLIC.RSA;
using ECOLLECTIONPUBLIC.Utilities;
using ECOLLECTIONPUBLIC.V1.Models.Request;
using ECOLLECTIONPUBLIC.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Linq;
using static DataAccessLibrary.DBAccessDapperHelper;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTIONPUBLIC.V1.Controllers
{
 [Route("api/v1/[controller]")]
    [ApiController]

    public class ECollectionController : Controller

    {
        //DBAccessDapperHelper dBAccessDapperHelper;

        //public ECollectionController()
        //{
        //    dBAccessDapperHelper = new DBAccessDapperHelper();
        //}


        GeneralUtility generalUtility = new GeneralUtility();

        ECOLLECTIONPUBLIC.Utilities.AppConfiguration appConfiguration = new ECOLLECTIONPUBLIC.Utilities.AppConfiguration();

        [TokenValidator]
        [HttpPost("ECollection")]
        public ActionResult<ECollectionResponse> Powerecollection([FromBody] ECollectionRequest Request)
        {
            InsertTknRequest tknRequest = new InsertTknRequest();
            var token = HttpContext.Request.Headers["Authorization"];

            if (ModelState.IsValid)
            {
                Request.loan_id = new RsaEncHelper().Decrypt(Request.loan_id);

                string Uri = appConfiguration.EcollectionUrlGen + "v1/ECollection/ECollection";

                ECollectionResponse response = generalUtility.InvokePostHttpClient<ECollectionResponse, ECollectionRequest>(Request, Uri);
               
                tknRequest.token_id = token;
                string url1 = appConfiguration.EcollectionUrlGen + "v1/ECollection/InsertToken";
                InsertTknResponse res = generalUtility.InvokePostHttpClient<InsertTknResponse, InsertTknRequest>(tknRequest, url1);


                if (response.ecollectionList != null && response.ecollectionList.Count > 0)
                {
                    var firstItem = response.ecollectionList[0];


                    if (!string.IsNullOrEmpty(firstItem.loan_id))
                    {
                        firstItem.loan_id = new RsaEncHelper().Encrypt(firstItem.loan_id);
                    }


                    if (!string.IsNullOrEmpty(firstItem.customer_name))
                    {
                        firstItem.customer_name = new RsaEncHelper().Encrypt(firstItem.customer_name);
                    }


                    if (!string.IsNullOrEmpty(firstItem.current_due))
                    {
                        firstItem.current_due = new RsaEncHelper().Encrypt(firstItem.current_due);
                    }
                }

                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [TokenValidator]
        [HttpPost("PostCollection")]
        public ActionResult<InstCollectionResponse> PostCollection([FromBody]CollectionRequest collectionRequest)
        {
            CollectionRequest2 cl = new CollectionRequest2();
            InstCollectionResponse response = new InstCollectionResponse();
            LogRequest logRequest = new LogRequest();

            InsertTknRequest tknRequest= new InsertTknRequest();
            var token = HttpContext.Request.Headers["Authorization"];
            InsertCollectionRequest request = new InsertCollectionRequest();
            //InsertCollectionRespose respose = new InsertCollectionRespose();
            LoanIdRequest loanIdRequest = new LoanIdRequest();
            try
            {
                if (ModelState.IsValid)
                {                    

                    collectionRequest.loan_id = new RsaEncHelper().Decrypt(collectionRequest.loan_id);

                    loanIdRequest.loan_id = collectionRequest.loan_id;
                    string url2 = appConfiguration.EcollectionUrlGen + "v1/ECollection/GetLoanId";
                    LoanIdResponse loanIdResponse = generalUtility.InvokePostHttpClient<LoanIdResponse, LoanIdRequest>(loanIdRequest, url2);

                    if (loanIdResponse.loan_id != null)
                    {

                        collectionRequest.Remitter_acc_no = new RsaEncHelper().Decrypt(collectionRequest.Remitter_acc_no);
                        collectionRequest.Remitter_acc_name = new RsaEncHelper().Decrypt(collectionRequest.Remitter_acc_name);
                        collectionRequest.ifsc_code = new RsaEncHelper().Decrypt(collectionRequest.ifsc_code);
                        collectionRequest.UTR = new RsaEncHelper().Decrypt(collectionRequest.UTR);
                        collectionRequest.Txn_amnt = new RsaEncHelper().Decrypt(collectionRequest.Txn_amnt);
                        collectionRequest.Req_dt_time = new RsaEncHelper().Decrypt(collectionRequest.Req_dt_time);
                        collectionRequest.Pmode = new RsaEncHelper().Decrypt(collectionRequest.Pmode);
                        collectionRequest.Tran_id = new RsaEncHelper().Decrypt(collectionRequest.Tran_id);
                        collectionRequest.receipt_no = new RsaEncHelper().Decrypt(collectionRequest.receipt_no);

                        request.loan_id = collectionRequest.loan_id;
                        request.Remitter_acc_no = collectionRequest.Remitter_acc_no;
                        request.Remitter_acc_name = collectionRequest.Remitter_acc_name;
                        request.ifsc_code = collectionRequest.ifsc_code;
                        request.UTR = collectionRequest.UTR;
                        string txn_amnt = collectionRequest.Txn_amnt;
                        request.Txn_amnt = Convert.ToDecimal(txn_amnt);
                        request.Req_dt_time = collectionRequest.Req_dt_time;
                        request.Pmode = collectionRequest.Pmode;
                        request.Tran_id = collectionRequest.Tran_id;
                        request.receipt_no = collectionRequest.receipt_no;



                        collectionRequest.loan_id = loanIdResponse.loan_id;

                        string url3 = appConfiguration.EcollectionUrlGen + "v1/ECollection/InsertData";
                        InsertCollectionRespose respose = generalUtility.InvokePostHttpClient<InsertCollectionRespose, InsertCollectionRequest>(request, url3);


                        tknRequest.token_id = token;
                        string url1 = appConfiguration.EcollectionUrlGen + "v1/ECollection/InsertToken";
                        InsertTknResponse res = generalUtility.InvokePostHttpClient<InsertTknResponse, InsertTknRequest>(tknRequest, url1);

                        string Uri1 = appConfiguration.EcollectionUrlGen + "v1/ECollection/Post1";
                        Post1Response response1 = generalUtility.InvokePostHttpClient<Post1Response, CollectionRequest>(collectionRequest, Uri1);
                        if (response1.duplicate_count == 0)
                        {

                            string payment = "" + response1.paymode + "^" + response1.ledger_id + "^30224^" + collectionRequest.UTR + "^" + collectionRequest.Req_dt_time + "^1^0^101^" + response1.formattedSysdate + "^" + collectionRequest.receipt_no + "^" + response1.formattedSysdate + "^Installment-Axis^^^^^";

                           string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/AddInstCollectionClosedAccess";

                           //string Uri = "http://uatsrv.manappuram.net/Common_Lms_Tw/api/v1/Collection1";




                            // string Uri = "http://localhost:56069/api/v1/Collection1";
                            cl.LOAN_ID = collectionRequest.loan_id;
                            cl.COLLECTION_AMT = Convert.ToDecimal(collectionRequest.Txn_amnt);
                            cl.PAYMENT_DTLS = payment;
                            cl.customer_id = "0";
                            cl.Flag = "1";

                            response = generalUtility.InvokePostHttpClient<InstCollectionResponse, CollectionRequest2>(cl, Uri);

                            if (response.status.code == APIStatus.success && response.status.flag == ProcessStatus.success)
                            {
                                string Uri2 = appConfiguration.EcollectionUrlGen + "v1/ECollection/Log";

                                //string Uri1 =" http://localhost:55731/api/v1/Ecollection/Log";

                                logRequest.loan_id = cl.LOAN_ID;
                                logRequest.collection_amount = cl.COLLECTION_AMT.ToString();
                                logRequest.payment_dtls = cl.PAYMENT_DTLS;
                                logRequest.status = "Success";
                                LogResponse logResponse = generalUtility.InvokePostHttpClient<LogResponse, LogRequest>(logRequest, Uri2);

                            }
                            else
                            {
                                string Uri2 = appConfiguration.EcollectionUrlGen + "v1/ECollection/Log";
                                logRequest.loan_id = cl.LOAN_ID;
                                logRequest.payment_dtls = cl.PAYMENT_DTLS;
                                logRequest.collection_amount = cl.COLLECTION_AMT.ToString();
                                logRequest.status = "Failed";
                                LogResponse logResponse = generalUtility.InvokePostHttpClient<LogResponse, LogRequest>(logRequest, Uri2);
                            }




                        }
                        else
                        {
                            string Uri2 = appConfiguration.EcollectionUrlGen + "v1/ECollection/Log";
                            logRequest.loan_id = cl.LOAN_ID;
                            logRequest.payment_dtls = cl.PAYMENT_DTLS;
                            logRequest.collection_amount = cl.COLLECTION_AMT.ToString();
                            logRequest.status = "Duplicate entry";
                            response.status.message = "Duplicate entry";
                            LogResponse logResponse = generalUtility.InvokePostHttpClient<LogResponse, LogRequest>(logRequest, Uri2);

                        }
                    }
                    else
                    {
                        response.status.message = "Enter a valid loan id";
                    }
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }


            catch (Exception ex)
            {


                //string errorcode = dbConnectionHandler.InsertErrorLog("ECollection", collectionRequest.ToString(), ex.Message.ToString(), null);
            }

            return Ok(response);

        }





        [HttpPost("LoginCollection")]
        public ActionResult<LoginCollectionResponse> LoginCollection([FromBody]LoginCollectionRequest2 userLogin)
        {
            LoginCollectionRequest col = new LoginCollectionRequest();


            if (ModelState.IsValid)

            {

          
                userLogin.employeeID = new RsaEncHelper().Decrypt(userLogin.employeeID);
                userLogin.password = new RsaEncHelper().Decrypt(userLogin.password);
                userLogin.siganture = new RsaEncHelper().Decrypt(userLogin.siganture);
                userLogin.branchID = new RsaEncHelper().Decrypt(userLogin.branchID);
                userLogin.PRODUCT_ID = new RsaEncHelper().Decrypt(userLogin.PRODUCT_ID);

                int prod = Convert.ToInt32(userLogin.PRODUCT_ID);
                int b_id = Convert.ToInt32(userLogin.branchID);

                col.employeeID = userLogin.employeeID;
                col.password = userLogin.password;
                col.siganture = userLogin.siganture;
                col.branchID = Convert.ToInt32(userLogin.branchID);
                col.PRODUCT_ID = Convert.ToInt32(userLogin.PRODUCT_ID);
                col.formMode = LoginFormMode.Login;


                string Uri = appConfiguration.EcollectionUrlGen + "v1/ECollection/LoginCollection";
                // string Uri = "http://localhost:55731/api/v1/ECollection/LoginCollection";

                LoginCollectionResponse response = generalUtility.InvokePostHttpClient<LoginCollectionResponse, LoginCollectionRequest>(col, Uri);
                response.empCode = new RsaEncHelper().Encrypt(response.empCode);
                response.firmID = new RsaEncHelper().Encrypt(response.firmID);
                response.firmName = new RsaEncHelper().Encrypt(response.firmName);

                response.productID = new RsaEncHelper().Encrypt(response.productID);
                response.branchID = new RsaEncHelper().Encrypt(response.branchID);
                response.branchName = new RsaEncHelper().Encrypt(response.branchName);
                response.employeeName = new RsaEncHelper().Encrypt(response.employeeName);
                //  response.token = new RsaEncHelper().Encrypt(response.token);
                // response.loginKey = new RsaEncHelper().Encrypt(response.loginKey);




                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }





        [HttpPost("Login")]
        public ActionResult<EncryptedResponse> Login([FromBody]EncryptedRequest1 Request)
        {
            if (ModelState.IsValid)
            {


                EncryptedResponse response = new EncryptedResponse();

                response.message = new RsaEncHelper().Encrypt(Request.inputdata);
                response.status.flag = ProcessStatus.success;
                response.status.code = APIStatus.success;
                response.status.message = "Success";




                return Ok(response);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("Reinitiate")]
        public ActionResult<ReinitiateResponse> Reinitiate()
        {
            if (ModelState.IsValid)
            {


                ReinitiateResponse reinitiateResponse = new ReinitiateResponse();


                string Uri = appConfiguration.EcollectionUrlGen + "v1/ECollection/Reinitiate";
                // string Uri = "http://localhost:55731/api/v1/ECollection/Reinitiate";
                reinitiateResponse = generalUtility.InvokeGetHttpClientWithoutRequest<ReinitiateResponse>(Uri, null);

                reinitiateResponse.status.flag = ProcessStatus.success;
                reinitiateResponse.status.code = APIStatus.success;
                reinitiateResponse.status.message = "Reinitiated Successfully";

                return Ok(reinitiateResponse);


            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}