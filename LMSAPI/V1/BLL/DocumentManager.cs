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
    public class DocumentManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DocumentResponse GetDocuments(int flag,GeneralRequest _generalRequest)
        {
            DocumentResponse documentResponse = new DocumentResponse();            
            string query = string.Empty;
           
            List<CommonMasterProperties> documentClassList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> documentTypeList = new List<CommonMasterProperties>();         
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            try
            {
                if (flag == 1)
                    query = "select document_id,document_name,DOCUMENT_DESCRIPTION,IS_POA,IS_POI from document_master where (status_id = 1 or status_id = 3) and firm_ID = " + _generalRequest.FIRM_ID + "  and product_id = " + _generalRequest.PRODUCT_ID + "  order by document_name";
                
                else
                {
                    query = "select t1.DOCUMENT_ID,t1.DOCUMENT_NAME,t1.DOCUMENT_DESCRIPTION,t1.DOCUMENT_CLASSIFICATION_ID,t1.DOCUMENT_TYPE_ID,t1.WARNING_DAYS,t1.IS_VALIDITY_REQUIRED,t1.IS_VERIFICATION_REQUIRED,t1.IS_SCANNED_COPY,t1.IS_ORIGINAL,t1.STATUS_ID," +
                        "case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,IS_POA,IS_POI,IS_OTHERS from document_master t1 where (status_id = 1 or status_id = 3)  AND t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.document_name";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 71;
                    commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                    documentClassList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 72;
                    commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                    documentTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;                 
                }
                List<DocumentProperties> documentList = objDbConnectionHandler.GetRecords<DocumentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (documentClassList.Count() > 0 || documentTypeList.Count() > 0 || statusList.Count() > 0 || documentList.Count() >0)
                {
                    documentResponse.statusList = statusList;
                    documentResponse.documentList = documentList;
                    documentResponse.documentTypeList = documentTypeList;
                    documentResponse.documentClassList = documentClassList;
                    documentResponse.status.code = APIStatus.success;
                    documentResponse.status.message = "Success";
                    documentResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    documentResponse.status.code = APIStatus.no_Data_Found;
                    documentResponse.status.message = "No Data Found";
                    documentResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Documents", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }
        public DocumentResponse GetDocumentType(int documentid)
        {
            DocumentResponse response = new DocumentResponse();
            string query = string.Empty;
            try
            {
                query = "select l.document_type_id COMMON_DATA_NAME, c.description from common_master c ,document_dtl l where c.common_data_name= l.document_type_id and c.common_datatype_id=72  and l.document_id=" + documentid + "";
                List<CommonMasterProperties> documentTypeList = objDbConnectionHandler.GetRecords<CommonMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if(documentTypeList.Count()>0)
                {
                    response.DocumentType = documentTypeList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Documents/DocumentType", "", ex.Message.ToString(), null);

            }
            return response;
        }
        public DocumentResponse AddDocuments(DocumentRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DocumentResponse documentResponse = new DocumentResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from document_master where firm_id = " + _documentRequest.FIRM_ID + "  and upper(DOCUMENT_NAME)=upper('" + _documentRequest.DOCUMENT_NAME + "') and product_id = " + _documentRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int document_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 42 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 42 ");
                    _CMD.Add("insert into document_master(FIRM_ID,DOCUMENT_ID,DOCUMENT_NAME,DOCUMENT_DESCRIPTION,DOCUMENT_CLASSIFICATION_ID,DOCUMENT_TYPE_ID,WARNING_DAYS,IS_VALIDITY_REQUIRED,IS_VERIFICATION_REQUIRED,IS_SCANNED_COPY,IS_ORIGINAL,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE,IS_POA,IS_POI,IS_OTHERS)values(" + _documentRequest.FIRM_ID + "," +
                        "" + document_id + ",upper('" + _documentRequest.DOCUMENT_NAME + "'),upper('" + _documentRequest.DOCUMENT_DESCRIPTION + "')," + _documentRequest.DOCUMENT_CLASSIFICATION_ID + "," + _documentRequest.DOCUMENT_TYPE_ID + "," + _documentRequest.WARNING_DAYS + "," + _documentRequest.IS_VALIDITY_REQUIRED + "," +
                        "" + _documentRequest.IS_VERIFICATION_REQUIRED + "," + _documentRequest.IS_SCANNED_COPY + "," + _documentRequest.IS_ORIGINAL + "," + _documentRequest.STATUS_ID + "," + _documentRequest.PRODUCT_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate,"+ _documentRequest.is_poa+ ","+ _documentRequest.is_poi+ ","+ _documentRequest.is_other+ ")");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        documentResponse.status.code = APIStatus.success;
                        documentResponse.status.message = "Success";
                        documentResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        documentResponse.status.code = APIStatus.failed;
                        documentResponse.status.message = "Insertion Failed";
                        documentResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    documentResponse.status.code = APIStatus.alreadyExist;
                    documentResponse.status.message = "Document name already exists";
                    documentResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Documents", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }
        //public DocumentResponse AddDocument(DocumentRequest _documentRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();

        //    DocumentResponse documentResponse = new DocumentResponse();
        //    try
        //    {
        //        List<string> _CMD = new List<string>();
        //        _CMD.Clear();

        //        int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from document_master where firm_id = " + _documentRequest.FIRM_ID + "  and upper(DOCUMENT_NAME)=upper('" + _documentRequest.DOCUMENT_NAME + "') and product_id = " + _documentRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
        //        if (cnt == 0)
        //        {
        //            int document_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 42 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                   
        //            _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 42 ");
        //            _CMD.Add("insert into document_master(FIRM_ID,DOCUMENT_ID,DOCUMENT_NAME,DOCUMENT_DESCRIPTION,DOCUMENT_CLASSIFICATION_ID,WARNING_DAYS,IS_VALIDITY_REQUIRED,IS_VERIFICATION_REQUIRED,IS_SCANNED_COPY,IS_ORIGINAL,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," +
        //                "" + document_id + ",upper('" + _documentRequest.DOCUMENT_NAME + "'),upper('" + _documentRequest.DOCUMENT_DESCRIPTION + "')," + _documentRequest.DOCUMENT_CLASSIFICATION_ID + "," + _documentRequest.WARNING_DAYS + "," + _documentRequest.IS_VALIDITY_REQUIRED + "," +
        //                "" + _documentRequest.IS_VERIFICATION_REQUIRED + "," + _documentRequest.IS_SCANNED_COPY + "," + _documentRequest.IS_ORIGINAL + "," + _documentRequest.STATUS_ID + "," + _documentRequest.PRODUCT_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");

        //            for (int i = 0; i < _documentRequest.DocDtl.Count(); i++)
        //            {
        //                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from DOCUMENT_dtl where document_id=" + document_id + " and DOCUMENT_TYPE_ID="+ _documentRequest.DocDtl[i].DOCUMENT_TYPE_ID + "", DbConnectionHandler.SQLMode.Query, null);
        //                if (count == 0)
        //                {
        //                    _CMD.Add("insert into DOCUMENT_dtl(DOCUMENT_ID,DOCUMENT_TYPE_ID,ENTERED_BY,ENTERED_DATE) values(" + document_id + "," + _documentRequest.DocDtl[i].DOCUMENT_TYPE_ID + "," + _documentRequest.ENTERED_BY + ",sysdate)");
        //                }
        //                else
        //                {
        //                    documentResponse.status.code = APIStatus.failed;
        //                    documentResponse.status.message = "Already Inserted";
        //                    documentResponse.status.flag = ProcessStatus.failed;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            if (_documentRequest.DocDtl.Count() > 0)
        //            {
        //                for (int i = 0; i < _documentRequest.DocDtl.Count(); i++)
        //                {
        //                    int count = objDbConnectionHandler.GetRecord<int>("select count(*) from DOCUMENT_dtl where document_id=" + _documentRequest.DOCUMENT_ID + " and DOCUMENT_TYPE_ID=" + _documentRequest.DocDtl[i].DOCUMENT_TYPE_ID + "", DbConnectionHandler.SQLMode.Query, null);
        //                    if (count == 0)
        //                    {
        //                        _CMD.Add("insert into DOCUMENT_dtl(DOCUMENT_ID,DOCUMENT_TYPE_ID,ENTERED_BY,ENTERED_DATE) values(" + _documentRequest.DOCUMENT_ID + "," + _documentRequest.DocDtl[i].DOCUMENT_TYPE_ID + "," + _documentRequest.ENTERED_BY + ",sysdate)");
        //                    }
        //                    else
        //                    {
        //                        documentResponse.status.code = APIStatus.failed;
        //                        documentResponse.status.message = "Already Inserted";
        //                        documentResponse.status.flag = ProcessStatus.failed;
        //                        //return documentResponse;
        //                    }
        //                }
        //            }

        //            //documentResponse.status.code = APIStatus.alreadyExist;
        //            //documentResponse.status.message = "Document name already exists";
        //            //documentResponse.status.flag = ProcessStatus.failed;
        //        }
        //        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //        if (result > 0)
        //        {
        //            documentResponse.status.code = APIStatus.success;
        //            documentResponse.status.message = "Success";
        //            documentResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            documentResponse.status.code = APIStatus.failed;
        //            documentResponse.status.message = "Insertion Failed";
        //            documentResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        documentResponse.status.flag = ProcessStatus.failed;
        //        documentResponse.status.code = APIStatus.exception;
        //        documentResponse.status.message = ex.Message;
        //    }
        //    return documentResponse;
        //}
        public DocumentResponse UpdateDocuments(DocumentRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DocumentResponse documentResponse = new DocumentResponse();
            if (_documentRequest.DOCUMENT_ID == 0)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.invalidParameterValue;
                documentResponse.status.message = "invalid document id";
                return documentResponse;
            }
            if (_documentRequest.MODIFIED_BY == string.Empty)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.invalidParameterValue;
                documentResponse.status.message = "Please enter Modified By";
                return documentResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from document_master where firm_id = " + _documentRequest.FIRM_ID + " and product_id = " + _documentRequest.PRODUCT_ID + "  and upper(DOCUMENT_NAME)=upper('" + _documentRequest.DOCUMENT_NAME + "') and DOCUMENT_ID != " + _documentRequest.DOCUMENT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO document_master_his select * from document_master where document_id = " + _documentRequest.DOCUMENT_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                    _CMD.Add("update document_master set DOCUMENT_NAME=upper('" + _documentRequest.DOCUMENT_NAME + "'),DOCUMENT_DESCRIPTION = upper('" + _documentRequest.DOCUMENT_DESCRIPTION + "'),DOCUMENT_CLASSIFICATION_ID = " + _documentRequest.DOCUMENT_CLASSIFICATION_ID + ",DOCUMENT_TYPE_ID = " + _documentRequest.DOCUMENT_TYPE_ID + "," +
                        "WARNING_DAYS = " + _documentRequest.WARNING_DAYS + ",IS_VALIDITY_REQUIRED = " + _documentRequest.IS_VALIDITY_REQUIRED + ",IS_VERIFICATION_REQUIRED= " + _documentRequest.IS_VERIFICATION_REQUIRED + ",IS_SCANNED_COPY = " + _documentRequest.IS_SCANNED_COPY + ",IS_ORIGINAL = " + _documentRequest.IS_ORIGINAL + "," +
                        "STATUS_ID = " + _documentRequest.STATUS_ID + ",PRODUCT_ID = " + _documentRequest.PRODUCT_ID + ",MODIFIED_BY = '" + _documentRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate, is_poa="+ _documentRequest.is_poa+ " , is_poi="+ _documentRequest.is_poi+ ", is_others="+ _documentRequest.is_other+ " where DOCUMENT_ID = " + _documentRequest.DOCUMENT_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        documentResponse.status.code = APIStatus.success;
                        documentResponse.status.message = "Success";
                        documentResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        documentResponse.status.code = APIStatus.failed;
                        documentResponse.status.message = "Updation Failed";
                        documentResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    documentResponse.status.code = APIStatus.alreadyExist;
                    documentResponse.status.message = "Document name already exists";
                    documentResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Documents/UpdateDocuments", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }

        public DocumentResponse DeleteDocuments(DocumentRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DocumentResponse documentResponse = new DocumentResponse();
            if (_documentRequest.DOCUMENT_ID == 0)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.invalidParameterValue;
                documentResponse.status.message = "invalid document id";
                return documentResponse;
            }
            if (_documentRequest.MODIFIED_BY == string.Empty)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.invalidParameterValue;
                documentResponse.status.message = "Please enter Modified By";
                return documentResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("INSERT INTO document_master_his select * from document_master where document_id = " + _documentRequest.DOCUMENT_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                _CMD.Add("update document_master set STATUS_ID = " + _documentRequest.STATUS_ID + ",MODIFIED_BY = '" + _documentRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where DOCUMENT_ID = " + _documentRequest.DOCUMENT_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    documentResponse.status.code = APIStatus.success;
                    documentResponse.status.message = "Success";
                    documentResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    documentResponse.status.code = APIStatus.failed;
                    documentResponse.status.message = "Deletion Failed";
                    documentResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Documents/DeleteDocuments", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }

        public CommonMasterReponse getDVUCaseSearchData(int firmID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            try
            {
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 172;
                commonMasterRequest.FIRM_ID = firmID;
                List<CommonMasterProperties> searchList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                if (searchList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = searchList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Documents/getDVUCaseSearchData", "", ex.Message.ToString(), null);

            }
            return commonMasterReponse;
        }
    }
}
