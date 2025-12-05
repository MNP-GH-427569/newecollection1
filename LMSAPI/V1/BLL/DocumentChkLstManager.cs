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
    public class DocumentChkLstManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DocumentChkLstResponse GetDocumentChkLst(GeneralRequest _generalRequest)
        {
            DocumentChkLstResponse documentChkLstResponse = new DocumentChkLstResponse();            
            string query = string.Empty;
            List<ProductMasterProperties> productList = new List<ProductMasterProperties>();              
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            try
            {               
                query = "select t1.DOCUMENT_CHECK_LIST_ID,t1.DOCUMENT_CHECK_LIST_NAME,t1.PRODUCT_ID,t1.TRANSACTION_TYPE_ID,t1.STATUS_ID," +
                    "case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from document_check_list t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "";
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                ProductMasterManager productMasterManager = new ProductMasterManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                productList = productMasterManager.GetProducts(1, firmRequest).productList;

                List<DocumentChkLstProperties> documentChkLsts = objDbConnectionHandler.GetRecords<DocumentChkLstProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (documentChkLsts.Count() > 0 || statusList.Count() > 0)
                {
                    documentChkLstResponse.statusList = statusList;
                    documentChkLstResponse.productList = productList;
                    documentChkLstResponse.documentChkList = documentChkLsts;
                    documentChkLstResponse.status.code = APIStatus.success;
                    documentChkLstResponse.status.message = "Success";
                    documentChkLstResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    documentChkLstResponse.status.code = APIStatus.no_Data_Found;
                    documentChkLstResponse.status.message = "No Data Found";
                    documentChkLstResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.exception;
                documentChkLstResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentChkList/getDocumentChkLstData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentChkLstResponse;
        }

        public DocumentChkDtlsResponse GetDocumentChkDtls(FirmRequest _firmRequest, int document_check_list_id)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            DocumentChkDtlsResponse documentChkDtlsResponse = new DocumentChkDtlsResponse();
            if (document_check_list_id == 0)
            {
                documentChkDtlsResponse.status.flag = ProcessStatus.failed;
                documentChkDtlsResponse.status.code = APIStatus.invalidParameterValue;
                documentChkDtlsResponse.status.message = "invalid document check list id";
                return documentChkDtlsResponse;
            }
            try
            {
                string query = "select t1.DOCUMENT_ID,t1.DAYS,t2.DOCUMENT_NAME from document_chk_dtls t1,document_master t2 where t1.DOCUMENT_ID = t2.DOCUMENT_ID and t1.DOCUMENT_CHECK_LIST_ID = " + document_check_list_id + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.DOCUMENT_NAME";
                List<DocumentChkDtlsProperties> documentChkDtls = objDbConnectionHandler.GetRecords<DocumentChkDtlsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (documentChkDtls.Count() > 0)
                {
                    documentChkDtlsResponse.documentDtlsList = documentChkDtls;
                    documentChkDtlsResponse.status.code = APIStatus.success;
                    documentChkDtlsResponse.status.message = "Success";
                    documentChkDtlsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    documentChkDtlsResponse.status.code = APIStatus.no_Data_Found;
                    documentChkDtlsResponse.status.message = "No Data Found";
                    documentChkDtlsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                documentChkDtlsResponse.status.flag = ProcessStatus.failed;
                documentChkDtlsResponse.status.code = APIStatus.exception;
                documentChkDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentChkList/getDocumentChkDtlsData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentChkDtlsResponse;
        }

        public DocumentChkDtlsResponse GetDocumentDtls(GeneralRequest _generalRequest, int functionID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            DocumentChkDtlsResponse documentChkDtlsResponse = new DocumentChkDtlsResponse();           
            try
            {
                string query = "select t1.DOCUMENT_ID,t2.DOCUMENT_NAME from document_chk_dtls t1,document_master t2 where t1.DOCUMENT_ID = t2.DOCUMENT_ID and t1.TRANSACTION_TYPE_ID = " + functionID + " and t2.firm_id = " + _generalRequest.FIRM_ID + " and t2.product_id = " + _generalRequest.PRODUCT_ID + " order by t2.DOCUMENT_NAME";
                List<DocumentChkDtlsProperties> documentChkDtls = objDbConnectionHandler.GetRecords<DocumentChkDtlsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (documentChkDtls.Count() > 0)
                {
                    documentChkDtlsResponse.documentDtlsList = documentChkDtls;
                    documentChkDtlsResponse.status.code = APIStatus.success;
                    documentChkDtlsResponse.status.message = "Success";
                    documentChkDtlsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    documentChkDtlsResponse.status.code = APIStatus.no_Data_Found;
                    documentChkDtlsResponse.status.message = "No Data Found";
                    documentChkDtlsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                documentChkDtlsResponse.status.flag = ProcessStatus.failed;
                documentChkDtlsResponse.status.code = APIStatus.exception;
                documentChkDtlsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentChkList/getDocumentDtls", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentChkDtlsResponse;
        }

        public DocumentChkLstResponse AddDocumentsChkLst(DocumentChkLstRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DocumentChkLstResponse documentChkLstResponse = new DocumentChkLstResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from document_check_list where firm_id = " + _documentRequest.FIRM_ID + "  and upper(DOCUMENT_CHECK_LIST_NAME)=upper('" + _documentRequest.DOCUMENT_CHECK_LIST_NAME + "') and product_id = " + _documentRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int document_chk_list_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 45 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int document_chk_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 46 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 45");
                    _CMD.Add("update key_master set value = value+" + _documentRequest.DOCUMENT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 46 ");

                    _CMD.Add("insert into document_check_list(FIRM_ID,DOCUMENT_CHECK_LIST_ID,DOCUMENT_CHECK_LIST_NAME,PRODUCT_ID,TRANSACTION_TYPE_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," +
                        "" + document_chk_list_id + ",upper('" + _documentRequest.DOCUMENT_CHECK_LIST_NAME + "')," + _documentRequest.PRODUCT_ID + "," + _documentRequest.TRANSACTION_TYPE_ID + "," + _documentRequest.STATUS_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");
                    for (int count = 0; count <= _documentRequest.DOCUMENT_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into Document_Chk_Dtls(FIRM_ID,DOC_CHK_LST_DTLS_ID,DOCUMENT_CHECK_LIST_ID,DOCUMENT_ID,DAYS,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," + document_chk_dtls_id + "," + document_chk_list_id + "," + _documentRequest.DOCUMENT_DETAILS[count].DOCUMENT_ID + "," + _documentRequest.DOCUMENT_DETAILS[count].DAYS + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");
                        document_chk_dtls_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        documentChkLstResponse.status.code = APIStatus.success;
                        documentChkLstResponse.status.message = "Success";
                        documentChkLstResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        documentChkLstResponse.status.code = APIStatus.failed;
                        documentChkLstResponse.status.message = "Insertion Failed";
                        documentChkLstResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    documentChkLstResponse.status.code = APIStatus.alreadyExist;
                    documentChkLstResponse.status.message = "Document check list name already exists";
                    documentChkLstResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.exception;
                documentChkLstResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentChkList", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentChkLstResponse;
        }
        public DocumentChkLstResponse UpdateDocumentsChkLst(DocumentChkLstRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DocumentChkLstResponse documentChkLstResponse = new DocumentChkLstResponse();
            if (_documentRequest.DOCUMENT_CHECK_LIST_ID == 0)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.invalidParameterValue;
                documentChkLstResponse.status.message = "invalid document check list id";
                return documentChkLstResponse;
            }
            if (_documentRequest.MODIFIED_BY == string.Empty)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.invalidParameterValue;
                documentChkLstResponse.status.message = "Please enter Modified By";
                return documentChkLstResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from document_check_list where firm_id = " + _documentRequest.FIRM_ID + " and product_id = " + _documentRequest.PRODUCT_ID + " and upper(DOCUMENT_CHECK_LIST_NAME)=upper('" + _documentRequest.DOCUMENT_CHECK_LIST_NAME + "') and DOCUMENT_CHECK_LIST_ID != " + _documentRequest.DOCUMENT_CHECK_LIST_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    int document_chk_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 46 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    _CMD.Add("update key_master set value = value+" + _documentRequest.DOCUMENT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 46 ");
                    _CMD.Add("INSERT INTO document_check_list_his select * from document_check_list where DOCUMENT_CHECK_LIST_ID = " + _documentRequest.DOCUMENT_CHECK_LIST_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                    _CMD.Add("insert into Document_Chk_Dtls_HIS select * from Document_Chk_Dtls where DOCUMENT_CHECK_LIST_ID = " + _documentRequest.DOCUMENT_CHECK_LIST_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                    _CMD.Add("update document_check_list set DOCUMENT_CHECK_LIST_NAME=upper('" + _documentRequest.DOCUMENT_CHECK_LIST_NAME + "'),PRODUCT_ID = " + _documentRequest.PRODUCT_ID + ",TRANSACTION_TYPE_ID = " + _documentRequest.TRANSACTION_TYPE_ID + "," +
                        "STATUS_ID = " + _documentRequest.STATUS_ID + ",MODIFIED_BY = '" + _documentRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where DOCUMENT_CHECK_LIST_ID = " + _documentRequest.DOCUMENT_CHECK_LIST_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                    _CMD.Add("Delete from Document_Chk_Dtls where DOCUMENT_CHECK_LIST_ID = " + _documentRequest.DOCUMENT_CHECK_LIST_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                    for (int count = 0; count <= _documentRequest.DOCUMENT_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into Document_Chk_Dtls(FIRM_ID,DOC_CHK_LST_DTLS_ID,DOCUMENT_CHECK_LIST_ID,DOCUMENT_ID,DAYS,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," + document_chk_dtls_id + "," + _documentRequest.DOCUMENT_CHECK_LIST_ID + "," + _documentRequest.DOCUMENT_DETAILS[count].DOCUMENT_ID + "," + _documentRequest.DOCUMENT_DETAILS[count].DAYS + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");
                        document_chk_dtls_id += 1;
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        documentChkLstResponse.status.code = APIStatus.success;
                        documentChkLstResponse.status.message = "Success";
                        documentChkLstResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        documentChkLstResponse.status.code = APIStatus.failed;
                        documentChkLstResponse.status.message = "Updation Failed";
                        documentChkLstResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    documentChkLstResponse.status.code = APIStatus.alreadyExist;
                    documentChkLstResponse.status.message = "Document check list name already exists";
                    documentChkLstResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.exception;
                documentChkLstResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentChkList/UpdateDocumentChkList", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentChkLstResponse;
        }

        public DocumentChkLstResponse DeleteDocumentsChkLst(DocumentChkLstRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DocumentChkLstResponse documentChkLstResponse = new DocumentChkLstResponse();
            if (_documentRequest.DOCUMENT_CHECK_LIST_ID == 0)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.invalidParameterValue;
                documentChkLstResponse.status.message = "invalid document check list id";
                return documentChkLstResponse;
            }
            if (_documentRequest.MODIFIED_BY == string.Empty)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.invalidParameterValue;
                documentChkLstResponse.status.message = "Please enter Modified By";
                return documentChkLstResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("INSERT INTO document_check_list_his select * from document_check_list where DOCUMENT_CHECK_LIST_ID = " + _documentRequest.DOCUMENT_CHECK_LIST_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");
                _CMD.Add("update document_check_list set STATUS_ID = " + _documentRequest.STATUS_ID + ",MODIFIED_BY = '" + _documentRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where DOCUMENT_CHECK_LIST_ID = " + _documentRequest.DOCUMENT_CHECK_LIST_ID + " and firm_id = " + _documentRequest.FIRM_ID + "");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    documentChkLstResponse.status.code = APIStatus.success;
                    documentChkLstResponse.status.message = "Success";
                    documentChkLstResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    documentChkLstResponse.status.code = APIStatus.failed;
                    documentChkLstResponse.status.message = "Deletion Failed";
                    documentChkLstResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentChkLstResponse.status.flag = ProcessStatus.failed;
                documentChkLstResponse.status.code = APIStatus.exception;
                documentChkLstResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentChkList/DeleteDocumentChkList", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentChkLstResponse;
        }


    }
}
