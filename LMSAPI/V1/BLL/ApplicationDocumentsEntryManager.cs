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
    public class ApplicationDocumentsEntryManager
    {

        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();

        public ApplicationDocumentsEntryResponse AddDocuments(ApplicationDocumentsEntryRequest Request)
        {
            ApplicationDocumentsEntryResponse applicationDocumentsEntryResponse = new ApplicationDocumentsEntryResponse();
            GeneralDataManager generalDataManager = new GeneralDataManager();
            List<string> cmd = new List<string>();
            List<Documents> documentsList = new List<Documents>();
            List<ApplicationDocumentProperties> applicationDocumentList = new List<ApplicationDocumentProperties>();
            int applicationCount, statusId;
            int documentNo;
            string query = string.Empty;

            int Docflag = dbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);

            cmd.Clear();

            try
            {
                statusId = dbConnectionHandler.GetRecord<int>("select APPLICATION_STATUS statusId from application_mst where  application_id=" + Request.ApplicationID, DbConnectionHandler.SQLMode.Query, null);

                documentsList = Request.Documents;
                int document = dbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + Request.ApplicationID, DbConnectionHandler.SQLMode.Query, null);
                int docSeq = dbConnectionHandler.GetRecord<int>("select nvl(max(slno),0) from application_documents_dtl_his where application_id = " + Request.ApplicationID, DbConnectionHandler.SQLMode.Query, null);
                documentNo = int.Parse(Request.ProductID.ToString() + generalDataManager.GetKeyValue(1, 0, 2, 6, Request.ProductID));
                for (int i = 0; i < documentsList.Count; i++)
                {
                    Documents documents = documentsList[i];

                    if (documents.DocumentId == 0)
                    {
                        if (string.IsNullOrEmpty(documents.Document))
                        {
                            applicationDocumentsEntryResponse.status.code = APIStatus.invalidParameterValue;
                            applicationDocumentsEntryResponse.status.message = "Please provide a valid document";
                            applicationDocumentsEntryResponse.status.flag = ProcessStatus.success;
                            return applicationDocumentsEntryResponse;
                        }
                        document = document + 1;
                        cmd.Add(generalDataManager.UpdateKeyValue(1, 0, 2, 6, Request.ProductID));
                        cmd.Add("insert into application_documents_dtl(application_id,document_id,document_no,document_type,received_date,mandatory,enter_by,enter_date,modified_by,modified_date,status_id,verification_status,verified_date," +
                                "verified_by,remarks,applicant_type,cust_id,is_poa,is_poi,is_others) values (" + Request.ApplicationID + "," + document + "," + documentNo + "," + documents.DocumentType + ",to_date('" + documents.ReceivedDate.ToString("dd/MM/yyyy") + "','dd/MM/yyyy')," +
                                "'" + documents.Mandatory + "','" + Request.EnterBy + "',sysdate,'','',1,0,'','','" + documents.Description + "','" + documents.ApplicantType + "','" + documents.custId + "'," + documents.isPOA + "," + documents.isPOI + "," + documents.isOthers + ")");
                        ApplicationDocumentProperties applicationDocument = new ApplicationDocumentProperties();
                        applicationDocument.ApplicationId = Request.ApplicationID;
                        applicationDocument.DocumentNo = documentNo;
                        applicationDocument.Extension = documents.DocExtension;
                        try
                        {
                            applicationDocument.Data = Convert.FromBase64String(documents.Document);
                        }
                        catch (Exception e)
                        {
                            string xx = e.Message;
                            applicationDocumentsEntryResponse.status.code = APIStatus.invalidParameterValue;
                            applicationDocumentsEntryResponse.status.message = "Please provide a valid document format[should be base64] ";
                            applicationDocumentsEntryResponse.status.flag = ProcessStatus.success;
                            return applicationDocumentsEntryResponse;
                        }
                        applicationDocumentList.Add(applicationDocument);
                        documentNo = documentNo + 1;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(documents.Document))
                        {
                            docSeq = docSeq + 1;
                            cmd.Add("insert into application_documents_dtl_his select t.*," + docSeq + " from Application_documents_dtl t where t.application_id=" + Request.ApplicationID + " and t.document_id=" + documents.DocumentId);

                            cmd.Add(generalDataManager.UpdateKeyValue(1, 0, 2, 6, Request.ProductID));
                            cmd.Add("update application_documents_dtl set  document_no=" + documentNo + ",document_type=" + documents.DocumentType + ",received_date=to_date('" + documents.ReceivedDate.ToString("dd/MM/yyyy") + "','dd/MM/yyyy')," +
                                    "mandatory='" + documents.Mandatory + "',modified_by='" + Request.EnterBy + "',modified_date=sysdate,status_id=1,verification_status=0,verified_date='',verified_by='',remarks='" + documents.Description + "',applicant_type='" + documents.ApplicantType + "',doc_status='" + documents.docStatus + "', is_poa=" + documents.isPOA + " , is_poi=" + documents.isPOI + ", is_others=" + documents.isOthers + " where " +
                                    "application_id=" + Request.ApplicationID + " and document_id=" + documents.DocumentId + " and cust_id='" + documents.custId + "'");
                            ApplicationDocumentProperties applicationDocument = new ApplicationDocumentProperties();
                            applicationDocument.ApplicationId = Request.ApplicationID;
                            applicationDocument.DocumentNo = documentNo;
                            applicationDocument.Extension = documents.DocExtension;
                            try
                            {
                                applicationDocument.Data = Convert.FromBase64String(documents.Document);
                            }
                            catch (Exception e)
                            {
                                string xx = e.Message;
                                applicationDocumentsEntryResponse.status.code = APIStatus.invalidParameterValue;
                                applicationDocumentsEntryResponse.status.message = "Please provide a valid document format[should be base64] ";
                                applicationDocumentsEntryResponse.status.flag = ProcessStatus.success;
                                return applicationDocumentsEntryResponse;
                            }
                            applicationDocumentList.Add(applicationDocument);
                            documentNo = documentNo + 1;
                        }
                    }
                }
                dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                //Add Application Document - Mongo DB
                for (int k1 = 0; k1 < applicationDocumentList.Count; k1++)
                {
                    ApplicationDocumentProperties applicationDocumentMongo = applicationDocumentList[k1];
                    if (Docflag == 0)
                    {
                        UpdateDocuments(1, applicationDocumentMongo);
                    }
                   

                }
                applicationDocumentsEntryResponse.status.code = APIStatus.success;
                applicationDocumentsEntryResponse.status.message = "Application documents updated";
                applicationDocumentsEntryResponse.status.flag = ProcessStatus.success;



                TATManager TatManager = new TATManager();
                TATEntryRequest TatRequest = new TATEntryRequest();
                TATResponse tATResponse = new TATResponse();
                TatRequest.WORK_START_TIME = DateTime.Now;
                TatRequest.APPLICATION_ID = Request.ApplicationID;
                TatRequest.END_TIME = DateTime.Now;
                TatRequest.ASSIGNED_TIME = DateTime.Now;
                TatRequest.ENTERED_BY = Request.EnterBy;
                TatRequest.FUNCTION_ID = Request.functionID;
                TatRequest.PRODUCT_ID = Request.ProductID;
                TatRequest.FIRM_ID = Request.firmId;
                TatRequest.statusId = statusId;
                tATResponse = TatManager.AddTATEntry(TatRequest);
                return applicationDocumentsEntryResponse;
            }
            catch (Exception ex)
            {
                applicationDocumentsEntryResponse.status.code = APIStatus.failed;
                applicationDocumentsEntryResponse.status.message = "Internal Server Error";
                applicationDocumentsEntryResponse.status.flag = ProcessStatus.failed;
                string errorcode = dbConnectionHandler.InsertErrorLog("validateUser", Request.ToString(), ex.Message.ToString(), null);
                return applicationDocumentsEntryResponse;
            }
        }

        #region "Image writing MongoDB"
        /// <summary>
        /// Add or Modify Application Documents
        /// </summary>
        /// <param name="transactionType">1- Add 2--Update</param>
        /// <param name="applicationDocumentProperties"> Application Document Object</param>
        private int UpdateDocuments(int transactionType, ApplicationDocumentProperties applicationDocumentProperties)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    mongoDbConnectionHandler.Insert("Loan_Documents", applicationDocumentProperties);
                }
                else
                {
                    mongoDbConnectionHandler.Update("Loan_Documents", applicationDocumentProperties, "DocumentNo", applicationDocumentProperties.DocumentNo);
                }
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;
        }
        #endregion

    }
}
