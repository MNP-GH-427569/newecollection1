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
using System.Collections;
using System.Text;
using System.Dynamic;
namespace LMSAPI.V1.BLL
{
    public class APIManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       

        public APIResponse GetAPIDetails(FirmRequest _firmRequest,int apiID,APIRequest _aPIRequest)
        {

            var fields = new List<Field>() {
                new Field("EmployeeID", typeof(int)),
                new Field("EmployeeName", typeof(string)),
                new Field("Designation", typeof(string))
            };

            dynamic obj = new DynamicClass(fields);


            dynamic car = new ExpandoObject();
            car.Make = "G35";
            car.Year = 2014;

            ((IDictionary<string, object>)car).Add("TopSpeed", 180);

         

            APIResponse apiResponse = new APIResponse();
           
            string query = string.Empty;
            string query1 = string.Empty;
            string query2 = string.Empty;
            try
            {    
               
                query = "select api_name,table_name from tbl_api_list where api_id = " + apiID + " and status_id = 1";
                query1 = "select parameter_id,parameter_name,parameter_type,status_id,PARAMETER_DATA_TYPE from tbl_api_list_dtl where api_id = " + apiID + " and (PARAMETER_TYPE = 1 ) order by parameter_type,parameter_id";
                query2 = "select parameter_id,parameter_name,parameter_type,status_id,PARAMETER_DATA_TYPE from tbl_api_list_dtl where api_id = " + apiID + " and ( PARAMETER_TYPE=2) order by parameter_type,parameter_id";

                List<APIProperties> apiList = objDbConnectionHandler.GetRecords<APIProperties>(query, DbConnectionHandler.SQLMode.Query,null);
                List<APIListDtlProperties> apiDtlList = objDbConnectionHandler.GetRecords<APIListDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<APIListDtlProperties> apiDtlList1 = objDbConnectionHandler.GetRecords<APIListDtlProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                dynamic DyObj = new System.Dynamic.ExpandoObject();

                var list1 = new List<dynamic>();


                MyClassBuilder MCB = new MyClassBuilder("Student");
                int i=3;
                List<string>propertyNames = new List<string>();
                Type[] types = new Type[apiDtlList.Count];
                //for (int count = 0; count <= apiDtlList.Count() - 1; count++)
                //{
                //    propertyNames.Add(apiDtlList[count].PARAMETER_NAME);
                //    types[count] = typeof(int);
                //    types[count] = typeof(apid)


                //}
           
                var myclass = MCB.CreateObject(new string[3] { "REGION_ID", "REGION_CODE", "REGION_NAME" }, new Type[3] { typeof(int), typeof(string), typeof(string) });
              //  var myclass = MCB.CreateObject(propertyNames,types);
                Type TP = myclass.GetType();
                string s = myclass.GetType().Name;
                foreach (System.Reflection.PropertyInfo PI in TP.GetProperties())
                {
                    Console.WriteLine(PI.Name);
                    list1.Add(PI.Name);
                }

                var sss = new HashTableClass();
                
                //sss.Fieldsss.Add("MyCustomFieldString", "my value here");
                //sss.Fieldsss.Add("MCustomFieldInt", 123);

                if (apiList.Count() > 0)
                {
                    string formname = apiList[0].API_NAME;
                    string tableName = apiList[0].TABLE_NAME;
                    string[] whereDataSplit = _aPIRequest.WHERE_DATA.Split("||");
                    string data = string.Empty;
                    string whereData = string.Empty;

                    for (int count = 0; count <= apiDtlList.Count() - 1; count++)
                    {
                        
                        if (apiDtlList[count].PARAMETER_TYPE == 1)
                        {
                            if (data == string.Empty)
                                data = apiDtlList[count].PARAMETER_NAME;
                            else
                                data = data + "||'^'||" + apiDtlList[count].PARAMETER_NAME;
                        }

                    }


                    for (int count = 0; count <= apiDtlList1.Count() - 1; count++)
                    {


                        if (apiDtlList1[count].STATUS_ID == 2)
                        {
                            string[] whereDataSplitX = whereDataSplit[count].Split("^");
                            whereData = whereData + " and " + apiDtlList1[count].PARAMETER_NAME + " (";
                            for (int count1 = 0; count1 <= whereDataSplitX.Count() - 1; count1++)
                            {
                                if (count1 == whereDataSplitX.Count() - 1)
                                    whereData = whereData + "'" + whereDataSplitX[count1] + "')";
                                else
                                    whereData = whereData + "'" + whereDataSplitX[count1] + "',";
                            }
                        }
                        else if (apiDtlList1[count].STATUS_ID == 3)
                            whereData = whereData + " and " + apiDtlList1[count].PARAMETER_NAME + "'%" + whereDataSplit[count] + "%'";
                        else if (apiDtlList1[count].STATUS_ID == 4)
                            whereData = whereData + " and " + whereDataSplit[count] + "";
                        else if (apiDtlList1[count].PARAMETER_NAME == "PRODUCT_ID=")
                            continue;
                        else
                            whereData = whereData + " and " + apiDtlList1[count].PARAMETER_NAME + "'" + whereDataSplit[count] + "'";
                        
                    }
                    //string qry = "select " + data + " from " + tableName + " where 1=1";

                    // List<> apiData = objDbConnectionHandler.GetRecords<list1>(qry, DbConnectionHandler.SQLMode.Query, null);
                    HashTableClass obj1 = new HashTableClass();                  
                    obj1.Information = new List<dynamic>();

                    obj1.Information.Add(new ExpandoObject());
                   
                    obj1.Information[0].Age = 22; // New Property



                     dynamic Instance = new ExpandoObject();


                    string qry = "select " + data + " as PARAMETER_VALUE from " + tableName + " where 1=1 " + whereData + "";
                
                    

                    List<APIDataProperties> apiData = objDbConnectionHandler.GetRecords<APIDataProperties>(qry, DbConnectionHandler.SQLMode.Query, null);

                    if (apiData.Count() > 0)
                    {
                        apiResponse.apiDataList = apiData;                       
                        apiResponse.status.code = APIStatus.success;
                        apiResponse.status.message = "Success";
                        apiResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        apiResponse.status.code = APIStatus.no_Data_Found;
                        apiResponse.status.message = "No Data Found";
                        apiResponse.status.flag = ProcessStatus.success;
                    }
                }               
                else
                {
                    apiResponse.status.code = APIStatus.no_Data_Found;
                    apiResponse.status.message = "No Data Found";
                    apiResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.exception;
                apiResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("APIS", _aPIRequest.ToString(), ex.Message.ToString(), null);
            }
            return apiResponse;
        }

       
        public APIResponse AddAPIData(APIRequest _aPIRequest, int apiID)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            APIResponse apiResponse = new APIResponse();
            string query = string.Empty;
            string query1 = string.Empty;
            List<string> _CMD = new List<string>();
            _CMD.Clear();
            if (_aPIRequest.DATA == string.Empty)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.invalidParameterValue;
                apiResponse.status.message = "invalid data";
                return apiResponse;
            }
            try
            {
              
                query = "select api_name,table_name,table_id from tbl_api_list where api_id = " + apiID + " order by table_id";
              //  query1 = "select parameter_id,parameter_name,parameter_type,status_id,key_id,table_id,IS_FK,IS_COMPOUND_KEY,COMPOUND_KEY_LENGTH from tbl_api_list_dtl where api_id = " + apiID + " and PARAMETER_TYPE = 3 order by TABLE_ID,status_id,parameter_id,IS_FK,IS_COMPOUND_KEY";
                query1 = "select parameter_id,parameter_name,parameter_type,status_id,key_id,table_id,IS_FK,PARAMETER_DATA_TYPE from tbl_api_list_dtl where api_id = " + apiID + " and PARAMETER_TYPE = 3 order by TABLE_ID,status_id,parameter_id,IS_FK";

                string[] tableData = _aPIRequest.DATA.Split("~");
                string key_parameter = string.Empty;
                int key_id = 0;
                int fk_value = 0;
                List<APIProperties> apiList = objDbConnectionHandler.GetRecords<APIProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<APIListDtlProperties> apiDtlList = objDbConnectionHandler.GetRecords<APIListDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
               // int compound_order = objDbConnectionHandler.ExecuteScalar<int>("select max(COMPOUND_ORDER) as compound_order from tbl_api_list_dtl where api_id = " + apiID + " and PARAMETER_TYPE = 3 and nvl(COMPOUND_ORDER,0) != 0", DbConnectionHandler.SQLMode.Query, null);
                if (apiList.Count() > 0)
                {
                    for (int cnt = 0; cnt <= apiList.Count() - 1; cnt++)
                    {                        
                        string formname = apiList[cnt].API_NAME;
                        string tableName = apiList[cnt].TABLE_NAME;
                        int table_id = apiList[cnt].TABLE_ID;
                        string data = string.Empty;
                        string[] inputDataSplit =tableData[cnt].Split("^");
                        string inputData = string.Empty;
                        key_id = 0;
                        int is_fk = 0;
                        int is_compound_key = 0;
                        int compound_key_length = 0;
                        string compoundKeyData = string.Empty;                          
                        List<APIListDtlProperties> aPIListDtlProperties = apiDtlList.Where(m => m.TABLE_ID == table_id).ToList();
                        for (int count = 0; count <= aPIListDtlProperties.Count() - 1; count++)
                        {
                            if (aPIListDtlProperties[count].IS_FK == 1)
                                is_fk = 1;
                            if (aPIListDtlProperties[count].STATUS_ID == 3)
                            {
                                key_id = aPIListDtlProperties[count].KEY_ID;
                            }
                            //if (aPIListDtlProperties[count].IS_COMPOUND_KEY == 1)
                            //{
                            //    is_compound_key = 1;
                            //    compound_key_length = aPIListDtlProperties[count].COMPOUND_KEY_LENGTH;
                            //}
                            if (data == string.Empty)
                                data = aPIListDtlProperties[count].PARAMETER_NAME;
                            else
                                data = data + ',' + aPIListDtlProperties[count].PARAMETER_NAME;
                        }
                        int key_value = 0;                      
                        if (key_id != 0)
                        {
                            key_value = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = " + key_id + " and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                            if (cnt == 0)
                                fk_value = key_value;       
                        }
                        for (int count = 0; count <= inputDataSplit.Count() - 1; count++)
                        {
                            string[] dataset = inputDataSplit[count].Split("||");
                            inputData = string.Empty;
                            int cmpOrder = 0;
                            for (int cnt1 = 0; cnt1 <= dataset.Count() - 1; cnt1++)
                            {
                                //if (is_compound_key == 1 && cmpOrder < compound_order)
                                //{
                                //    cmpOrder += 1;
                                //    if (compoundKeyData == string.Empty)
                                //        compoundKeyData = "'" + dataset[cnt1] + "'";
                                //    else
                                //        compoundKeyData = compoundKeyData + ',' + "'" + dataset[cnt1] + "'";
                                //}
                                if (inputData == string.Empty)
                                    inputData = "upper('" + dataset[cnt1] + "')";
                                else                                    
                                    inputData = inputData + ',' + "upper('" + dataset[cnt1] + "')";
                            }
                            //if (compoundKeyData != string.Empty)
                            //    string compound_value = objDbConnectionHandler.GetRecord<string>("select getEmployeeName('" + _employeeRequest.USER_ID + "') empName from dual", DbConnectionHandler.SQLMode.Query, null);

                            if (cnt != 0 && is_fk == 1)
                                inputData += ",'" + fk_value + "'";
                            if (key_value != 0)
                                inputData += ",'" + key_value + "'";
                            string qry = "insert into " + tableName + "(" + data + ") values(" + inputData + ")";
                            _CMD.Add(qry);
                            if (key_value != 0)
                                key_value += 1;
                        }
                        if (key_id != 0)
                        {
                            _CMD.Add("update key_master set value = value+" + Convert.ToInt32(inputDataSplit.Count()) + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= " + key_id + "");
                        }
                    }



                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        apiResponse.status.code = APIStatus.success;
                        apiResponse.status.message = "Success";
                        apiResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        apiResponse.status.code = APIStatus.failed;
                        apiResponse.status.message = "Insertion Failed";
                        apiResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.exception;
                apiResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("APIS", _aPIRequest.ToString(), ex.Message.ToString(), null);
            }
            return apiResponse;
        }
        public APIResponse UpdateAPIData(APIRequest _aPIRequest, int apiID)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            APIResponse apiResponse = new APIResponse();
            string query = string.Empty;
            string query1 = string.Empty;
            string hisQuery = string.Empty;
            List<string> _CMD = new List<string>();
            _CMD.Clear();
            if (_aPIRequest.DATA == string.Empty)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.invalidParameterValue;
                apiResponse.status.message = "invalid data";
                return apiResponse;
            }
            try
            {

                query = "select api_name,table_name,table_id,his_table_name from tbl_api_list where api_id = " + apiID + " order by table_id";
                query1 = "select parameter_id,parameter_name,parameter_type,status_id,key_id,table_id,IS_FK from tbl_api_list_dtl where api_id = " + apiID + " and (PARAMETER_TYPE = 4 or parameter_type = 5) order by TABLE_ID,status_id,parameter_id,IS_FK";
                string[] tableData = _aPIRequest.DATA.Split("~");
                string key_parameter = string.Empty;
                int key_id = 0;
                int is_detail_table_exists = 0;
                int fk_value = 0;
                string whereData = string.Empty;
                bool IsDelete = false;
                List<APIProperties> apiList = objDbConnectionHandler.GetRecords<APIProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<APIListDtlProperties> apiDtlList = objDbConnectionHandler.GetRecords<APIListDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (apiList.Count() > 0)
                {
                    for (int cnt = 0; cnt <= apiList.Count() - 1; cnt++)
                    {
                        IsDelete = false;
                        is_detail_table_exists = 0;
                        string formname = apiList[cnt].API_NAME;
                        string tableName = apiList[cnt].TABLE_NAME;
                        int table_id = apiList[cnt].TABLE_ID;
                        string hisTableName = apiList[cnt].HIS_TABLE_NAME;
                        string data = string.Empty;
                        string[] inputDataSplit = tableData[cnt].Split("^");
                        string inputData = string.Empty;
                        key_id = 0;
                        List<APIListDtlProperties> aPIListDtlProperties = apiDtlList.Where(m => m.TABLE_ID == table_id).ToList();
                        for (int count = 0; count <= aPIListDtlProperties.Count() - 1; count++)
                        {                            
                            if (aPIListDtlProperties[count].PARAMETER_TYPE == 5)
                            {
                                is_detail_table_exists = 1;
                                if (aPIListDtlProperties[count].STATUS_ID == 3)
                                {
                                    key_id = aPIListDtlProperties[count].KEY_ID;
                                }
                                if (data == string.Empty)
                                    data = aPIListDtlProperties[count].PARAMETER_NAME;
                                else
                                    data = data + ',' + aPIListDtlProperties[count].PARAMETER_NAME;
                            }
                        }
                        int key_value = 0;
                        if (key_id != 0)
                        {
                            key_value = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = " + key_id + " and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);                           
                        }
                        for (int count = 0; count <= inputDataSplit.Count() - 1; count++)
                        {
                            string[] dataset = inputDataSplit[count].Split("||");
                            inputData = string.Empty;
                            string qry = string.Empty;
                            bool isInsert = false;                           
                            string qry1 = string.Empty;
                            for (int cnt1 = 0; cnt1 <= dataset.Count() - 1; cnt1++)
                            {
                                if (Convert.ToInt32(aPIListDtlProperties[cnt1].PARAMETER_TYPE) == 5)
                                {
                                    isInsert = true;
                                    if (Convert.ToInt32(aPIListDtlProperties[cnt1].STATUS_ID) == 4)
                                        whereData = "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "='" + dataset[cnt1] + "'";
                                    if (inputData == string.Empty)
                                        inputData = "upper('" + dataset[cnt1] + "')";
                                    else
                                        inputData = inputData + ',' + "upper('" + dataset[cnt1] + "')";
                                }
                                else
                                {
                                   if (aPIListDtlProperties.Count() == dataset.Count())
                                   {
                                        isInsert = false;
                                        if (Convert.ToInt32(aPIListDtlProperties[cnt1].STATUS_ID) != 4)
                                        {
                                            if (inputData == string.Empty)
                                                inputData = "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "=upper('" + dataset[cnt1] + "')";
                                            else
                                                inputData = inputData + ',' + "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "=upper('" + dataset[cnt1] + "')";
                                        }
                                        else
                                        {
                                            fk_value = Convert.ToInt32(dataset[cnt1]);
                                            whereData = "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "='" + dataset[cnt1] + "'";
                                        }

                                  }
                                }                              
                            }
                            if (isInsert == false)
                            {
                                hisQuery = "insert into " + hisTableName + " select * from " + tableName + " where " + whereData + "";
                                qry = "update " + tableName + " set " + inputData + " where " + whereData + "";
                               
                            }
                            else
                            {
                                if (key_value != 0)
                                    inputData += ",'" + key_value + "'";
                                if (cnt != 0 && fk_value != 0)
                                    inputData += ",'" + fk_value + "'";

                                hisQuery = "insert into " + hisTableName + " select * from " + tableName + " where " + whereData + "";
                                if (IsDelete == false)
                                {
                                    qry1 = "Delete from " + tableName + "  where " + whereData + "";
                                    IsDelete = true;
                                    _CMD.Add(qry1);
                                }
                               
                                qry = "insert into " + tableName + "(" + data + ") values(" + inputData + ")";
                               
                            }
                            _CMD.Add(qry);
                            _CMD.Add(hisQuery);
                            if (key_value != 0)
                                key_value += 1;
                        }
                        if (key_id != 0)
                        {
                            _CMD.Add("update key_master set value = value+" + Convert.ToInt32(inputDataSplit.Count()) + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= " + key_id + "");
                        }
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        apiResponse.status.code = APIStatus.success;
                        apiResponse.status.message = "Success";
                        apiResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        apiResponse.status.code = APIStatus.failed;
                        apiResponse.status.message = "Insertion Failed";
                        apiResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.exception;
                apiResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("APIS/UpdateAPIS", _aPIRequest.ToString(), ex.Message.ToString(), null);
            }
            return apiResponse;
        }

        public APIResponse DeleteAPIData(APIRequest _aPIRequest, int apiID)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            APIResponse apiResponse = new APIResponse();
            string query = string.Empty;
            string query1 = string.Empty;
            List<string> _CMD = new List<string>();
            _CMD.Clear();
            if (_aPIRequest.DATA == string.Empty)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.invalidParameterValue;
                apiResponse.status.message = "invalid data";
                return apiResponse;
            }
            try
            { 
                query = "select api_name,table_name,table_id,his_table_name from tbl_api_list where api_id = " + apiID + " and status_id = 1 order by table_id";
                query1 = "select parameter_id,parameter_name,parameter_type,status_id,key_id,table_id,IS_FK from tbl_api_list_dtl where api_id = " + apiID + " and PARAMETER_TYPE = 6 order by TABLE_ID,status_id,parameter_id,IS_FK";
                string[] tableData = _aPIRequest.DATA.Split("~");
                string key_parameter = string.Empty;               
                string whereData = string.Empty;             
                List<APIProperties> apiList = objDbConnectionHandler.GetRecords<APIProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<APIListDtlProperties> apiDtlList = objDbConnectionHandler.GetRecords<APIListDtlProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (apiList.Count() > 0)
                {
                    for (int cnt = 0; cnt <= apiList.Count() - 1; cnt++)
                    {                    
                        string formname = apiList[cnt].API_NAME;
                        string tableName = apiList[cnt].TABLE_NAME;
                        string hisTableName = apiList[cnt].HIS_TABLE_NAME;
                        int table_id = apiList[cnt].TABLE_ID;
                        string[] inputDataSplit=null;                      
                        inputDataSplit = tableData[cnt].Split("^");
                        string inputData = string.Empty;                     
                        List<APIListDtlProperties> aPIListDtlProperties = apiDtlList.Where(m => m.TABLE_ID == table_id).ToList();                       
                        for (int count = 0; count <= inputDataSplit.Count() - 1; count++)
                        {
                            string[] dataset = inputDataSplit[count].Split("||");
                            inputData = string.Empty;
                            string qry = string.Empty;                          
                            for (int cnt1 = 0; cnt1 <= dataset.Count() - 1; cnt1++)
                            {                               
                                if (aPIListDtlProperties.Count() == dataset.Count())
                                {
                                    if (Convert.ToInt32(aPIListDtlProperties[cnt1].STATUS_ID) != 4)
                                    {
                                        if (inputData == string.Empty)
                                            inputData = "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "='" + dataset[cnt1] + "'";
                                        else
                                            inputData = inputData + ',' + "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "='" + dataset[cnt1] + "'";
                                    }
                                    else
                                    {                                            
                                        whereData = "" + aPIListDtlProperties[cnt1].PARAMETER_NAME + "='" + dataset[cnt1] + "'";
                                    }
                                }
                            }   
                            string qry1 = "insert into " + hisTableName + " select- * from " + tableName + " where " + whereData + "";
                            qry = "update " + tableName + " set " + inputData + " where " + whereData + "";
                            _CMD.Add(qry1);
                            _CMD.Add(qry);                          
                        }                     
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        apiResponse.status.code = APIStatus.success;
                        apiResponse.status.message = "Success";
                        apiResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        apiResponse.status.code = APIStatus.failed;
                        apiResponse.status.message = "Insertion Failed";
                        apiResponse.status.flag = ProcessStatus.failed;
                    }
                }
            }
            catch (Exception ex)
            {
                apiResponse.status.flag = ProcessStatus.failed;
                apiResponse.status.code = APIStatus.exception;
                apiResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("APIS/DeleteAPIS", _aPIRequest.ToString(), ex.Message.ToString(), null);
            }
            return apiResponse;
        }
    }
}
