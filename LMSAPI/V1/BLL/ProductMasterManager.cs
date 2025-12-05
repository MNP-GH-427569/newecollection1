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
    public class ProductMasterManager 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ProductMasterResponse GetProducts(int flag,FirmRequest _firmRequest)
        {            
            ProductMasterResponse productMasterResponse = new ProductMasterResponse();            
            string query = string.Empty;
            List<CommonMasterProperties> securityList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> sanctionTypeList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> productTypeList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> statusList = new List<CommonMasterProperties>();
            try
            {
                if (flag == 1)
                    query = "select PRODUCT_ID,PRODUCT_NAME from product_master where (status_id = 1 or status_id = 3) and firm_ID = " + _firmRequest.FIRM_ID + " order by PRODUCT_NAME";
                else
                {
                    query = "select t1.PRODUCT_ID,t1.PRODUCT_NAME,t1.PRODUCT_CODE,t1.PRODUCT_DESC,t1.PRODUCT_TYPE_ID,t1.LOAN_SANCTION_TYPE_ID,t1.SECURITY_TYPE_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.COMMON_DATA_NAME as PRODUCT_TYPE,t3.COMMON_DATA_NAME as LOAN_SANCTION_TYPE,t4.COMMON_DATA_NAME as SECURITY_TYPE from product_master t1,common_master t2,common_master t3,common_master t4 where t1.product_type_ID = t2.COMMON_DATA_ID and t1.LOAN_SANCTION_TYPE_ID = t3.COMMON_DATA_ID and t1.SECURITY_TYPE_ID = t4.COMMON_DATA_ID  and t1.firm_ID = " + _firmRequest.FIRM_ID + " order by t1.PRODUCT_NAME";
                    GeneralManager generalManager = new GeneralManager();
                    CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;                   
                    statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 2;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    productTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 3;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    sanctionTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 4;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    securityList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                }
                List<ProductMasterProperties> productList = objDbConnectionHandler.GetRecords<ProductMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (productList.Count() > 0 || securityList.Count() > 0 || sanctionTypeList.Count() > 0 || productTypeList.Count() > 0 || statusList.Count() > 0)
                {
                    productMasterResponse.statusList = statusList;
                    productMasterResponse.productList = productList;
                    productMasterResponse.loanSanctionTypeList = sanctionTypeList;
                    productMasterResponse.productTypeList = productTypeList;
                    productMasterResponse.securityTypeList = securityList;
                    productMasterResponse.status.code = APIStatus.success;
                    productMasterResponse.status.message = "Success";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    productMasterResponse.status.code = APIStatus.no_Data_Found;
                    productMasterResponse.status.message = "No Data Found";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.exception;
                productMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Products", _firmRequest.ToString(), ex.Message, null);

            }
            return productMasterResponse;
        }
        public ProductMasterResponse AddProducts(ProductMasterRequest _productMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ProductMasterResponse productMasterResponse = new ProductMasterResponse();
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from product_master where firm_id = " + _productMasterRequest.FIRM_ID + "  and upper(PRODUCT_NAME)=upper('" + _productMasterRequest.PRODUCT_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    int product_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 7 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 7");
                    _CMD.Add("insert into product_master(FIRM_ID,PRODUCT_ID,PRODUCT_CODE,PRODUCT_NAME,PRODUCT_DESC,PRODUCT_TYPE_ID,LOAN_SANCTION_TYPE_ID,SECURITY_TYPE_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _productMasterRequest.FIRM_ID + "," + product_id + ",upper('" + _productMasterRequest.PRODUCT_CODE + "'),upper('" + _productMasterRequest.PRODUCT_NAME + "'),upper('" + _productMasterRequest.PRODUCT_DESC + "')," + _productMasterRequest.PRODUCT_TYPE_ID + "," + _productMasterRequest.LOAN_SANCTION_TYPE_ID + "," + _productMasterRequest.SECURITY_TYPE_ID + "," + _productMasterRequest.STATUS_ID + ",'" + _productMasterRequest.ENTERED_BY + "',sysdate)");
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        DynamicParameters param1 = new DynamicParameters();                 
                        param1.Add("FirmID", _productMasterRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input);
                        param1.Add("ProductID", product_id, DbType.Int32, ParameterDirection.Input);                      
                        param1.Add("outputmessage", null, DbType.String, ParameterDirection.Output, 1500);
                        objDbConnectionHandler.ExecuteNonQuery("Add_KEY_MASTER", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                        string strings = param1.Get<string>("outputmessage").ToString();
                        if (strings == "1")
                        {
                            productMasterResponse.status.code = APIStatus.success;
                            productMasterResponse.status.message = "Success";
                            productMasterResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            productMasterResponse.status.code = APIStatus.failed;
                            productMasterResponse.status.message = "Insertion Failed";
                            productMasterResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        productMasterResponse.status.code = APIStatus.failed;
                        productMasterResponse.status.message = "Insertion Failed";
                        productMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    productMasterResponse.status.code = APIStatus.alreadyExist;
                    productMasterResponse.status.message = "Product already exists";
                    productMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.exception;
                productMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Products", _productMasterRequest.ToString(), ex.Message, null);
            }
            return productMasterResponse;
        }
        public ProductMasterResponse UpdateProducts(ProductMasterRequest _productMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ProductMasterResponse productMasterResponse = new ProductMasterResponse();
            if (_productMasterRequest.PRODUCT_ID == 0)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.invalidParameterValue;
                productMasterResponse.status.message = "invalid product id";
                return productMasterResponse;
            }
            if (_productMasterRequest.MODIFIED_BY == string.Empty)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.invalidParameterValue;
                productMasterResponse.status.message = "Please enter Modified By";
                return productMasterResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from product_master where firm_id = " + _productMasterRequest.FIRM_ID + "  and upper(PRODUCT_NAME)=upper('" + _productMasterRequest.PRODUCT_NAME + "') and product_id != " + _productMasterRequest.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("INSERT INTO product_masteR_his select * from product_master where product_id = " + _productMasterRequest.PRODUCT_ID + " and firm_id = " + _productMasterRequest.FIRM_ID + "");
                    _CMD.Add("update product_master set PRODUCT_CODE=upper('" + _productMasterRequest.PRODUCT_CODE + "'),PRODUCT_NAME = upper('" + _productMasterRequest.PRODUCT_NAME + "'),PRODUCT_DESC = upper('" + _productMasterRequest.PRODUCT_DESC + "'),PRODUCT_TYPE_ID = " + _productMasterRequest.PRODUCT_TYPE_ID + ",LOAN_SANCTION_TYPE_ID = " + _productMasterRequest.LOAN_SANCTION_TYPE_ID + ",SECURITY_TYPE_ID = " + _productMasterRequest.SECURITY_TYPE_ID + ",STATUS_ID = " + _productMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _productMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where product_id = " + _productMasterRequest.PRODUCT_ID + " and firm_id = " + _productMasterRequest.FIRM_ID + "");

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        productMasterResponse.status.code = APIStatus.success;
                        productMasterResponse.status.message = "Success";
                        productMasterResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        productMasterResponse.status.code = APIStatus.failed;
                        productMasterResponse.status.message = "Updation Failed";
                        productMasterResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    productMasterResponse.status.code = APIStatus.alreadyExist;
                    productMasterResponse.status.message = "Product already exists";
                    productMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.exception;
                productMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Products/UpdateProducts", _productMasterRequest.ToString(), ex.Message, null);
            }
            return productMasterResponse;
        }

        public ProductMasterResponse DeleteProducts(ProductMasterRequest _productMasterRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ProductMasterResponse productMasterResponse = new ProductMasterResponse();
            if (_productMasterRequest.PRODUCT_ID == 0)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.invalidParameterValue;
                productMasterResponse.status.message = "invalid product id";
                return productMasterResponse;
            }
            if (_productMasterRequest.MODIFIED_BY == string.Empty)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.invalidParameterValue;
                productMasterResponse.status.message = "Please enter Modified By";
                return productMasterResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("INSERT INTO product_masteR_his select * from product_master where product_id = " + _productMasterRequest.PRODUCT_ID + " and firm_id = " + _productMasterRequest.FIRM_ID + "");
                _CMD.Add("update product_master set STATUS_ID = " + _productMasterRequest.STATUS_ID + ",MODIFIED_BY = '" + _productMasterRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where product_id = " + _productMasterRequest.PRODUCT_ID + " and firm_id = " + _productMasterRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    productMasterResponse.status.code = APIStatus.success;
                    productMasterResponse.status.message = "Success";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    productMasterResponse.status.code = APIStatus.failed;
                    productMasterResponse.status.message = "Deletion Failed";
                    productMasterResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.exception;
                productMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Products/DeleteProducts", _productMasterRequest.ToString(), ex.Message, null);
            }
            return productMasterResponse;
        }
        public ProductMasterResponse GetProductAccno(int productid)
        {
            ProductMasterResponse productMasterResponse = new ProductMasterResponse();
            string query = string.Empty;
            try
            {
                query = "select t1.PRODUCT_ID,t1.PRODUCT_NAME,t1.PRODUCT_CODE,t1.PRODUCT_DESC,t1.PRODUCT_TYPE_ID,t1.LOAN_SANCTION_TYPE_ID,t1.SECURITY_TYPE_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active'  else 'InActive'  end as IS_ACTIVE,t2.COMMON_DATA_NAME as PRODUCT_TYPE,t3.COMMON_DATA_NAME as LOAN_SANCTION_TYPE,t4.COMMON_DATA_NAME as SECURITY_TYPE,t1.product_accno from product_master t1,common_master  t2,common_master  t3,common_master  t4 where t1.product_type_ID = t2.COMMON_DATA_ID  and t1.LOAN_SANCTION_TYPE_ID = t3.COMMON_DATA_ID  and t1.SECURITY_TYPE_ID = t4.COMMON_DATA_ID  and t1.product_id="+ productid +" order by t1.PRODUCT_NAME";
                 
                List<ProductMasterProperties> productList = objDbConnectionHandler.GetRecords<ProductMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (productList.Count() > 0)
                {
                    productMasterResponse.productList = productList;
                    productMasterResponse.status.code = APIStatus.success;
                    productMasterResponse.status.message = "Success";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    productMasterResponse.status.code = APIStatus.no_Data_Found;
                    productMasterResponse.status.message = "No Data Found";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.exception;
                productMasterResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Products/GetProductAccno", "".ToString(), ex.Message, null);
            }
            return productMasterResponse;
        }

    }
}
