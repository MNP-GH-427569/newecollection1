using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class CustomersManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public CustomerDataResponse GetCustomer(int optionId, string searchValue, int productid)
        {
            CustomerDataResponse customerData = new CustomerDataResponse();
            int customerCount;
            string customerId = "";
            try
            {
                if (optionId == 1)//Customer Id
                {
                    customerCount = dbConnectionHandler.GetRecord<int>("select count(*) from customer c where c.cust_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (customerCount > 0)
                    {
                        customerId = searchValue;
                        customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p  where t.cust_id=d.cust_id /* and t.cust_id=q.cust_id and t.cust_id=h.CUSTOMER_ID*/ and t.marital_status=m.id and t.pre_name=p.id " +
                          "and t.cust_id='" + customerId + "'", DbConnectionHandler.SQLMode.Query, null).ToList();


                        //customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustomerDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code, a.Religiondes,b.Castedes from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p,vw_religion a, vw_caste b where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id and t.religion=a.common_data_name and t.caste=b.common_data_name " +
                        //    "and t.cust_id='" + customerId + "'", DbConnectionHandler.SQLMode.Query, null).ToList();
                        if (customerData.CustomerDataList != null)
                        {
                            customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                                                                "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                                                                " z.zip_code_id=t.zipcode_id and t.cust_id='" + customerId + "'"
                            , DbConnectionHandler.SQLMode.Query, null).ToList();
                            customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                                                            "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                                                            "t.cust_id='" + customerId + "'", DbConnectionHandler.SQLMode.Query, null).ToList();
                        }
                    }
                    else
                    {
                        customerData.status.code = APIStatus.invalidParameterValue;
                        customerData.status.message = "Please use a valid customer id";
                        customerData.status.flag = ProcessStatus.success;
                        return customerData;
                    }
                }
                else if (optionId == 2)//Name
                {
                    customerCount = dbConnectionHandler.GetRecord<int>("select count(*) from customer c where upper(c.name) like '" + searchValue.ToUpper() + "%'", DbConnectionHandler.SQLMode.Query, null);
                    if (customerCount > 0)
                    {
                        customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id " +
                           "and upper(t.name) like '" + searchValue.ToUpper() + "%'", DbConnectionHandler.SQLMode.Query, null).ToList();
                        if (customerData.CustomerDataList != null)
                        {
                            customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                                                                "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                                                                " z.zip_code_id=t.zipcode_id and  exists (select cust_id from customer s where upper(s.name) like '" + searchValue.ToUpper() + "%' and t.cust_id=s.cust_id)"
                            , DbConnectionHandler.SQLMode.Query, null).ToList();
                            customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                                                            "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                                                            " exists (select cust_id from customer s where upper(s.name) like '" + searchValue.ToUpper() + "%' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        }
                    }
                    else
                    {
                        customerData.status.code = APIStatus.no_Data_Found;
                        customerData.status.message = "Please use a valid customer name";
                        customerData.status.flag = ProcessStatus.success;
                        return customerData;
                    }
                }
                else if (optionId == 3) //PAN
                {
                    customerCount = dbConnectionHandler.GetRecord<int>("select count(*) from customer_identity_dtl s where s.identity_type in (select gp.parmtr_value from general_parameter gp where  gp.parmtr_id=4 and gp.module_id=2 and gp.product_id =0) and upper(s.identity_no)='" + searchValue.ToUpper() + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (customerCount > 0)
                    {
                        //customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustomerDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id " +
                        //   "and exists (select cust_id from customer_identity_dtl s where s.identity_type=1 and upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id " +
                           "and exists (select cust_id from customer_identity_dtl s where s.identity_type  in (select gp.parmtr_value from general_parameter gp where gp.parmtr_id=4 and gp.module_id=2 and gp.product_id =0) and upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        if (customerData.CustomerDataList != null)
                        {
                            customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                                                                "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                                                                "  z.zip_code_id=t.zipcode_id and exists (select cust_id from customer_identity_dtl s where s.identity_type in (select gp.parmtr_value from general_parameter gp where  gp.parmtr_id=4 and gp.module_id=2 and gp.product_id =0) and upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)"
                            , DbConnectionHandler.SQLMode.Query, null).ToList();
                            customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                                                            "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                                                            " exists (select cust_id from customer_identity_dtl s where s.identity_type in (select gp.parmtr_value from general_parameter gp where  gp.parmtr_id=4 and gp.module_id=2 and gp.product_id =0) and upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();

                            //customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                            //                                    "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                            //                                    "  z.zip_code_id=t.zipcode_id and exists (select cust_id from customer_identity_dtl s where s.identity_type=1 and upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)"
                            //, DbConnectionHandler.SQLMode.Query, null).ToList();
                            //customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                            //                                "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                            //                                " exists (select cust_id from customer_identity_dtl s where s.identity_type=1 and upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        }
                    }
                    else
                    {
                        customerData.status.code = APIStatus.no_Data_Found;
                        customerData.status.message = "Please use a valid pan no";
                        customerData.status.flag = ProcessStatus.success;
                        return customerData;
                    }
                }
                else if (optionId == 4) //Identity No
                {
                    customerCount = dbConnectionHandler.GetRecord<int>("select count(*) from customer_identity_dtl s where upper(s.identity_no)='" + searchValue.ToUpper() + "'", DbConnectionHandler.SQLMode.Query, null);
                    if (customerCount > 0)
                    {
                        customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id " +
                           "and exists (select cust_id from customer_identity_dtl s where upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        if (customerData.CustomerDataList != null)
                        {
                            customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                                                                "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                                                                "  z.zip_code_id=t.zipcode_id and exists (select cust_id from customer_identity_dtl s where upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)"
                            , DbConnectionHandler.SQLMode.Query, null).ToList();
                            customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                                                            "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                                                            " exists (select cust_id from customer_identity_dtl s where upper(s.identity_no)='" + searchValue.ToUpper() + "' and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        }
                    }
                    else
                    {
                        customerData.status.code = APIStatus.no_Data_Found;
                        customerData.status.message = "Please use a valid identity no";
                        customerData.status.flag = ProcessStatus.success;
                        return customerData;
                    }
                }
                else if (optionId == 5) //Phone No
                {
                    customerCount = dbConnectionHandler.GetRecord<int>("select count(*) from customer s where (s.primary_phone='" + searchValue + "' or s.mobile_phone='" + searchValue + "')", DbConnectionHandler.SQLMode.Query, null);
                    if (customerCount > 0)
                    {
                        customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id " +
                           "and (t.primary_phone='" + searchValue + "' or t.mobile_phone='" + searchValue + "')", DbConnectionHandler.SQLMode.Query, null).ToList();
                        if (customerData.CustomerDataList != null)
                        {
                            customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                                                                "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                                                                "  z.zip_code_id=t.zipcode_id and exists (select cust_id from customer s where (s.primary_phone='" + searchValue + "' or s.mobile_phone='" + searchValue + "') and t.cust_id=s.cust_id)"
                            , DbConnectionHandler.SQLMode.Query, null).ToList();
                            customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                                                            "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                                                            " exists (select cust_id from customer s where (s.primary_phone='" + searchValue + "' or s.mobile_phone='" + searchValue + "') and t.cust_id=s.cust_id)", DbConnectionHandler.SQLMode.Query, null).ToList();
                        }
                    }
                    else
                    {
                        customerData.status.code = APIStatus.no_Data_Found;
                        customerData.status.message = "Please use a valid Phone no.";
                        customerData.status.flag = ProcessStatus.success;
                        return customerData;
                    }
                }
                else if (optionId == 6) //Employee Code
                {
                    customerCount = dbConnectionHandler.GetRecord<int>("select count(*) from customer_detail c where c.emp_code=" + searchValue + "", DbConnectionHandler.SQLMode.Query, null);
                    if (customerCount > 0)
                    {
                        customerData.CustomerDataList = dbConnectionHandler.GetRecords<CustDataProperties>("select t.*,m.marital_status_descr,p.prename,d.alt_contactno,d.facebook_id,d.whatsapp_no,d.emp_code from CUSTOMER t,customer_detail d,los_marital_status m,pre_name_mst p where t.cust_id=d.cust_id and t.marital_status=m.id and t.pre_name=p.id " +
                            "and d.emp_code='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null).ToList();
                        if (customerData.CustomerDataList != null)
                        {
                            customerData.CustomerAddressList = dbConnectionHandler.GetRecords<CustomerAddress>("select t.*, a.Address_type_Descr,sm.state_name,dm.district_name,z.post_office,c.country_name,sm.equifax_code from customer_address t,Address_Type_mst a,state_master sm," +
                                                                "district_master dm,zip_code_master z,country_master c where t.address_type=a.id and t.state_id=sm.state_id and t.district_id=dm.district_id and t.country=c.country_id and z.zip_code = t.pincode and" +
                                                                " z.zip_code_id=t.zipcode_id and exists (select cust_id from customer_detail s where t.cust_id=s.cust_id and s.emp_code=" + searchValue + ")"
                            , DbConnectionHandler.SQLMode.Query, null).ToList();
                            customerData.CustomerIdentities = dbConnectionHandler.GetRecords<CustomerIdentity>("select t.cust_id,t.identity_id,t.identity_type,t.identity_no,t.issue_date,t.expiry_date,t.country_id,t.document_id,c.country_name," +
                                                            "i.identity_type identity_type_descr from customer_identity_dtl t,country_master c,identity_type_master i where t.country_id=c.country_id and t.identity_type=i.identity_type_id and " +
                                                            "exists (select cust_id from customer_detail s where t.cust_id=s.cust_id and s.emp_code=" + searchValue + ")", DbConnectionHandler.SQLMode.Query, null).ToList();
                        }
                    }
                    else
                    {
                        customerData.status.code = APIStatus.invalidParameterValue;
                        customerData.status.message = "Please use a valid employee code";
                        customerData.status.flag = ProcessStatus.success;
                        return customerData;
                    }
                }
                else
                {
                    customerData.status.code = APIStatus.invalidParameterValue;
                    customerData.status.message = "Please provide a valid search option 1- Customer ID | 2- Name | 3- PAN | 4- KYC ID | 5- Phone No ";
                    customerData.status.flag = ProcessStatus.success;
                    return customerData;
                }
                customerData.status.code = customerData.CustomerDataList != null ? APIStatus.success : APIStatus.no_Data_Found;
                customerData.status.message = customerData.CustomerDataList != null ? "Success" : "No data found";
                customerData.status.flag = ProcessStatus.success;
                return customerData;
            }
            catch (Exception ex)
            {
                customerData.status.code = APIStatus.failed;
                customerData.status.message = "Internal Server Error";
                customerData.status.flag = ProcessStatus.failed;
                string errorcode = dbConnectionHandler.InsertErrorLog("Customers", "", ex.Message.ToString(), null);

                return customerData;
            }
        }
    }
}
