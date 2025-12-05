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
    public class DocumentFunctionManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DocumentResponse AddDocumentCategoryMapping(DocumentFunctionRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DocumentResponse documentResponse = new DocumentResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from FUNCTION_CATEGORY_MST where firmid = " + _documentRequest.FIRM_ID + "  and upper(CATEGORY_NAME)=upper('" + _documentRequest.CATEGORY_NAME + "') and product_id = " + _documentRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    if (_documentRequest.CATEGORY_FUNCTION_DETAILS.Count() == 0)
                    {
                        documentResponse.status.flag = ProcessStatus.failed;
                        documentResponse.status.code = APIStatus.invalidParameterValue;
                        documentResponse.status.message = "Please add function details";
                        return documentResponse;
                    }
                    if (_documentRequest.FUNCTION_DOCUMENT_DETAILS.Count() == 0)
                    {
                        documentResponse.status.flag = ProcessStatus.failed;
                        documentResponse.status.code = APIStatus.invalidParameterValue;
                        documentResponse.status.message = "Please add document details";
                        return documentResponse;
                    }
                    int categ_id = objDbConnectionHandler.ExecuteScalar<int>("select nvl(max(m.category_id),0)+1 category_id from function_category_mst m", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into FUNCTION_CATEGORY_MST(FIRMID,CATEGORY_ID,CATEGORY_NAME,STATUS,PRODUCT_ID,ENTERED_BY,ENTERED_DATE,CATEGORY_TYPE)values(" + _documentRequest.FIRM_ID + "," +
                        "" + categ_id + ",upper('" + _documentRequest.CATEGORY_NAME + "'),1," + _documentRequest.PRODUCT_ID + ", '" + _documentRequest.ENTERED_BY + "',sysdate,"+ _documentRequest.CATEGORY_TYPE_ID +")");

                    if (_documentRequest.CATEGORY_FUNCTION_DETAILS.Count() > 0)
                    {
                        for (int count = 0; count <= _documentRequest.CATEGORY_FUNCTION_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into FUNCTION_CATEGORY(FUNCTION_ID,CATEGORY_ID,STATUS,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.CATEGORY_FUNCTION_DETAILS[count].Function_ID + "," + categ_id + ",1," + _documentRequest.PRODUCT_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");
                           
                        }
                    }
                    if (_documentRequest.FUNCTION_DOCUMENT_DETAILS.Count() > 0)
                    {
                        for (int count1 = 0; count1 <= _documentRequest.FUNCTION_DOCUMENT_DETAILS.Count() - 1; count1++)
                        {
                            _CMD.Add("insert into DOCUMENT_LIST(FIRM_ID,CATEG_ID,DOCUMENT_ID,IS_REQUIRED,DUE_DAYS,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," + categ_id + "," + _documentRequest.FUNCTION_DOCUMENT_DETAILS[count1].Document_ID + "," + _documentRequest.FUNCTION_DOCUMENT_DETAILS[count1].IS_REQUIRED + "," + _documentRequest.FUNCTION_DOCUMENT_DETAILS[count1].Due_DAYS + ",1," + _documentRequest.PRODUCT_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");
                        }
                    }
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
                    documentResponse.status.message = "Category name already exists";
                    documentResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentCategory", _documentRequest.ToString(), ex.Message.ToString(), null);
            }
            return documentResponse;
        }

        public DocumentResponse GetDocumentCategoryById(DocumentCategoryRequest _documentRequest)
        {
            DocumentResponse documentResponse = new DocumentResponse();
            List<DocumentCategoryProperties> doccategList = new List<DocumentCategoryProperties>();
            List<CategoryFunctionProperties> categfuncList = new List<CategoryFunctionProperties>();
            List<CategoryDocumentProperties> categdocList = new List<CategoryDocumentProperties>();
            try
            {

                string query = "select * from function_category_mst t where t.category_id="+ _documentRequest.Category_ID + " and t.status=1 and t.product_id=" + _documentRequest.product_id + " order by t.category_id";
                List<DocumentCategoryProperties> doccateg = objDbConnectionHandler.GetRecords<DocumentCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                string query1 = "select t.category_id,t1.category_name,t.function_id,f.function_name from function_category t,function_category_mst t1 ,function_master f where t.category_id=t1.category_id and t.function_id=f.function_id and t.category_id=" + _documentRequest.Category_ID + " and t.status=1 and t.product_id=f.product_id  and t.product_id=t1.product_id and f.product_id=" + _documentRequest .product_id+ " order by t.category_id";
                List<CategoryFunctionProperties> categfunDtls = objDbConnectionHandler.GetRecords<CategoryFunctionProperties>(query1, DbConnectionHandler.SQLMode.Query, null);

                string query2 = "select d.document_id,mst.document_name,d.is_required IsRequired,d.due_days Days from document_list d,function_category_mst f,document_master mst where d.categ_id=f.category_id  and d.document_id=mst.document_id and d.product_id=f.product_id  and d.categ_id =" + _documentRequest.Category_ID + "   and d.status_id = 1 order by d.document_id";
                List<CategoryDocumentProperties> doccategDtls = objDbConnectionHandler.GetRecords<CategoryDocumentProperties>(query2, DbConnectionHandler.SQLMode.Query, null);

                List<DocumentProperties> documentList = objDbConnectionHandler.GetRecords<DocumentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (doccateg.Count() > 0 || categfunDtls.Count() > 0 || doccategDtls.Count() > 0)
                {
                    documentResponse.documentcategList = doccateg;
                    documentResponse.categfuncList = categfunDtls;
                    documentResponse.categdocList = doccategDtls;
                    //  documentResponse.documentTypeList = documentTypeList;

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
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentCategory", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }

        public DocumentResponse GetDocumentCategory()
        {
            DocumentResponse documentResponse = new DocumentResponse();
            List<DocumentCategoryProperties> doccategList = new List<DocumentCategoryProperties>();
            
            try
            {
                string query = "select * from function_category_mst t where t.status=1 order by t.category_id";
                List<DocumentCategoryProperties> doccateg = objDbConnectionHandler.GetRecords<DocumentCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                List<DocumentProperties> documentList = objDbConnectionHandler.GetRecords<DocumentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (doccateg.Count() > 0)
                {
                    documentResponse.documentcategList = doccateg;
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
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentCategory/Category", "" , ex.Message.ToString(), null);

            }
            return documentResponse;
        }

        public DocumentResponse UpdateDocumentCategory(DocumentUpdateRequest _documentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DocumentResponse documentResponse = new DocumentResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from FUNCTION_CATEGORY_MST where firmid = " + _documentRequest.FIRM_ID + "  and upper(CATEGORY_NAME)=upper('" + _documentRequest.CATEGORY_NAME + "') and product_id = " + _documentRequest.PRODUCT_ID + " and category_id!=" + _documentRequest.Category_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    if (_documentRequest.CATEGORY_FUNCTION_DETAILS.Count() == 0)
                    {
                        documentResponse.status.flag = ProcessStatus.failed;
                        documentResponse.status.code = APIStatus.invalidParameterValue;
                        documentResponse.status.message = "Please add function details";
                        return documentResponse;
                    }
                    if (_documentRequest.FUNCTION_DOCUMENT_DETAILS.Count() == 0)
                    {
                        documentResponse.status.flag = ProcessStatus.failed;
                        documentResponse.status.code = APIStatus.invalidParameterValue;
                        documentResponse.status.message = "Please add document details";
                        return documentResponse;
                    }


                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into FUNCTION_CATEGORY_MST_HIS select * from FUNCTION_CATEGORY_MST where CATEGORY_ID=" + _documentRequest.Category_ID + "");
                    _CMD.Add("insert into FUNCTION_CATEGORY_HIS select * from FUNCTION_CATEGORY where CATEGORY_ID=" + _documentRequest.Category_ID + "");
                    _CMD.Add("insert into DOCUMENT_LIST_HIS select * from DOCUMENT_LIST where CATEG_ID=" + _documentRequest.Category_ID + "");
                    _CMD.Add("Delete from FUNCTION_CATEGORY_MST where CATEGORY_ID = " + _documentRequest.Category_ID + "");
                    _CMD.Add("Delete from FUNCTION_CATEGORY where CATEGORY_ID = " + _documentRequest.Category_ID + "");
                    _CMD.Add("Delete from DOCUMENT_LIST where CATEG_ID = " + _documentRequest.Category_ID + "");

                    _CMD.Add("insert into FUNCTION_CATEGORY_MST(FIRMID,CATEGORY_ID,CATEGORY_NAME,STATUS,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," +
                           "" + _documentRequest.Category_ID + ",upper('" + _documentRequest.CATEGORY_NAME + "'),1," + _documentRequest.PRODUCT_ID + ", '" + _documentRequest.ENTERED_BY + "',sysdate)");

                    if (_documentRequest.CATEGORY_FUNCTION_DETAILS.Count() > 0)
                    {
                        for (int count = 0; count <= _documentRequest.CATEGORY_FUNCTION_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into FUNCTION_CATEGORY(FUNCTION_ID,CATEGORY_ID,STATUS,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.CATEGORY_FUNCTION_DETAILS[count].Function_ID + "," + _documentRequest.Category_ID + ",1," + _documentRequest.PRODUCT_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");

                        }
                    }
                    if (_documentRequest.FUNCTION_DOCUMENT_DETAILS.Count() > 0)
                    {
                        for (int count1 = 0; count1 <= _documentRequest.FUNCTION_DOCUMENT_DETAILS.Count() - 1; count1++)
                        {
                            _CMD.Add("insert into DOCUMENT_LIST(FIRM_ID,CATEG_ID,DOCUMENT_ID,IS_REQUIRED,DUE_DAYS,STATUS_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _documentRequest.FIRM_ID + "," + _documentRequest.Category_ID + "," + _documentRequest.FUNCTION_DOCUMENT_DETAILS[count1].Document_ID + "," + _documentRequest.FUNCTION_DOCUMENT_DETAILS[count1].IS_REQUIRED + "," + _documentRequest.FUNCTION_DOCUMENT_DETAILS[count1].Due_DAYS + ",1," + _documentRequest.PRODUCT_ID + ",'" + _documentRequest.ENTERED_BY + "',sysdate)");
                        }
                    }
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
                    documentResponse.status.message = "Category name already exists";
                    documentResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentCategory/UpdateDocument", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }

        public DocumentResponse GetDocumentCheckList(DocumentCategoryCheckRequest _documentRequest)
        {
          //  objDbConnectionHandler = new DbConnectionHandler();
            DocumentResponse docResponse = new DocumentResponse();
            try
            {
               // string docsts = objDbConnectionHandler.ExecuteScalar<string>("select fn_doc_upload(" + _documentRequest.Function_ID + "," + _documentRequest.APPLICATION_ID + ",'" + _documentRequest.FLAG_ID + "') status from dual", DbConnectionHandler.SQLMode.Query, null);
               


                List<DocumentCheckProperties> documentList = objDbConnectionHandler.GetRecords<DocumentCheckProperties>("select fn_doc_upload(" + _documentRequest.Function_ID + ", " + _documentRequest.APPLICATION_ID + ", '" + _documentRequest.FLAG_ID + "') Msg from dual", DbConnectionHandler.SQLMode.Query, null);
                
                if (documentList.Count() > 0)
                {
                    string[] docstr = documentList[0].Msg.Split('*');
                    docResponse.docstatus = Convert.ToInt32(docstr[0]);
                    docResponse.docmsg = docstr[1];
                    docResponse.status.code = APIStatus.success;
                    docResponse.status.message = "Success";
                    docResponse.status.flag = ProcessStatus.success;
                    //if (docstr[0] != "0")
                    //{
                    //    docResponse.docstatus = Convert.ToInt32(docstr[0]);
                    //    docResponse.docmsg = docstr[1];
                    //    docResponse.status.code = APIStatus.success;
                    //    docResponse.status.message = "Success";
                    //    docResponse.status.flag = ProcessStatus.success;
                    //}
                    //else
                    //{
                    //    docResponse.docstatus = Convert.ToInt32(docstr[0]);
                    //    docResponse.docmsg = docstr[1];
                    //    docResponse.status.code = APIStatus.no_Data_Found;
                    //    docResponse.status.message = "No Data Found";
                    //    docResponse.status.flag = ProcessStatus.success;
                    //}
                }
            }
            catch (Exception ex)
            {
                docResponse.status.flag = ProcessStatus.failed;
                docResponse.status.code = APIStatus.exception;
                docResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/ServiceGetLoanData", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return docResponse;
        }

        public DocumentResponse GetPDDocumentList(DocumentListRequest _documentRequest)
        {
            DocumentResponse docResponse = new DocumentResponse();
            try
            {
                //List<PDDocumentProperties> documentList = objDbConnectionHandler.GetRecords<PDDocumentProperties>("select a.LOAN_ID, t.document_id, t.document_name,dl.is_required from document_master t, document_list dl, loan_master a where a.loan_id = '" + _documentRequest.LOAN_ID +"' and dl.document_id = t.document_id and dl.categ_id in (select c.category_id from function_category c where c.function_id="+ _documentRequest.Function_ID + ") order by dl.is_required,dl.due_days", DbConnectionHandler.SQLMode.Query, null);
                // List<APIDataProperties> documentList = objDbConnectionHandler.GetRecords<APIDataProperties>("select t.document_id||'^'||t.document_name||'^'||dl.is_required PARAMETER_VALUE  from document_master t, document_list dl, loan_master a where a.loan_id = '" + _documentRequest.LOAN_ID + "' and dl.document_id = t.document_id  and dl.categ_id in (select c.category_id from function_category c where c.function_id = " + _documentRequest.Function_ID + ") order by dl.is_required, dl.due_days", DbConnectionHandler.SQLMode.Query, null);//latest
                List<DocumentCheckProperties> documentList = objDbConnectionHandler.GetRecords<DocumentCheckProperties>("select fn_get_pdddoc('" + _documentRequest.LOAN_ID + "','" + _documentRequest.FLAG_ID + "') Msg from dual", DbConnectionHandler.SQLMode.Query, null);
                if (documentList.Count() > 0)
                {
                    string[] docstr = documentList[0].Msg.Split('*');
                    docResponse.docstatus = Convert.ToInt32(docstr[0]);
                    docResponse.docmsg = docstr[1];
                    docResponse.status.code = APIStatus.success;
                    docResponse.status.message = "Success";
                    docResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    docResponse.status.code = APIStatus.no_Data_Found;
                    docResponse.status.message = "No Data Found";
                    docResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                docResponse.status.flag = ProcessStatus.failed;
                docResponse.status.code = APIStatus.exception;
                docResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentCategory/GetDocumentList", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return docResponse;
        }
        public DocumentResponse GetDocumentFunctionList(CategoryFunctionDetailsRequest _documentRequest)
        {
            DocumentResponse documentResponse = new DocumentResponse();
            List<DocumentCategoryProperties> doccategList = new List<DocumentCategoryProperties>();
            try
            {
                int cnt1 = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from function_category c where c.function_id=" + _documentRequest.Function_ID, DbConnectionHandler.SQLMode.Query, null);
                documentResponse.cnt = cnt1;
                documentResponse.status.code = APIStatus.success;
                documentResponse.status.message = "Success";
                documentResponse.status.flag = ProcessStatus.success;

            }
            catch (Exception ex)
            {
                documentResponse.status.flag = ProcessStatus.failed;
                documentResponse.status.code = APIStatus.exception;
                documentResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("DocumentCategory/GetDocumentFunctionList", _documentRequest.ToString(), ex.Message.ToString(), null);

            }
            return documentResponse;
        }
    }
}
