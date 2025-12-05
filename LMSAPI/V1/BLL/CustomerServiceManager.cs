using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Response;
using DataAccessLibrary;
using Dapper;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using LMSAPI.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.Models.Request;
using System.Data;
using System.IO;



namespace LMSAPI.V1.BLL
{
    public class CustomerServiceManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        AppConfiguration appConfiguration = new AppConfiguration();

        public CustomerServiceResponse ServiceGetLoanData(CustomerServiceRequest loanSearchRequest)
        {
            CustomerServiceResponse loanSearchResponse = new CustomerServiceResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                ////no need of customer_type and applicant_type  for fetching loan details only////


                ////no need of customer_type and applicant_type  for fetching loan details only////


                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID" || loanSearchRequest.SEARCH_TYPE == "APPLICATION_ID" || loanSearchRequest.SEARCH_TYPE == "CUSTOMER_ID" || loanSearchRequest.SEARCH_TYPE == "MOBILE_PHONE" || loanSearchRequest.SEARCH_TYPE == "PRIMARY_PHONE" || loanSearchRequest.SEARCH_TYPE == "CUSTOMER_NAME")
                {
                    if (loanSearchRequest.CUSTOMER_TYPE == "0")
                    {
                        query = "select distinct t.branch_id, t.loan_id loan_id, t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name, t.tenure, t.interest_rate, t.DISBURSED_AMOUNT, t.loan_status LoanStatus, d.house_name, d.ADDRESS_LINE_2, d.ADDRESS_LINE_3, d.ADDRESS_LINE_4, d.PINCODE, d.COUNTRY, e.applicant_type Type from loan_master t left join loan_classification_master c on c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0), customer a, branch_master b, CUSTOMER_ADDRESS d, loan_applicants_dtl e where a.cust_id = t.customer_id and t.customer_id = d.cust_id and t.application_id = e.application_id and a.cust_id = d.cust_id and b.branch_id = t.branch_id and a.customer_type = 'I' and t." + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "";
                        if (loanSearchRequest.APPLICANT_TYPE == "1")
                        {
                            query += " and  e.applicant_type='P' order by t.customer_name";

                        }

                        else if (loanSearchRequest.APPLICANT_TYPE == "0")
                        {
                            query += "and e.applicant_type in ('G','C') order by t.customer_name";

                        }
                        else
                        {
                            query += "order by t.customer_name";
                        }
                    }

                    else if (loanSearchRequest.CUSTOMER_TYPE == "1")
                    {
                        query = "select distinct t.branch_id, t.loan_id loan_id, t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name, t.tenure, t.interest_rate, t.DISBURSED_AMOUNT, t.loan_status LoanStatus, d.house_name, d.ADDRESS_LINE_2, d.ADDRESS_LINE_3, d.ADDRESS_LINE_4, d.PINCODE, d.COUNTRY, e.applicant_type Type from loan_master t left join loan_classification_master c on c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0), customer a, branch_master b, CUSTOMER_ADDRESS d, loan_applicants_dtl e where a.cust_id = t.customer_id and t.customer_id = d.cust_id and t.application_id = e.application_id and a.cust_id = d.cust_id and b.branch_id = t.branch_id and a.customer_type = 'N' and t." + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + "";

                        if (loanSearchRequest.APPLICANT_TYPE == "1")
                        {
                            query += " and  e.applicant_type='P' order by t.customer_name";

                        }

                        else if (loanSearchRequest.APPLICANT_TYPE == "0")
                        {
                            query += "and e.applicant_type in ('G','C') order by t.customer_name";

                        }
                        else
                        {
                            query += "order by t.customer_name";
                        }
                    }


                    else
                    {
                        query = "select distinct t.branch_id, t.loan_id loan_id, t.application_id application_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name, t.tenure, t.interest_rate, t.loan_status LoanStatus, a.customer_type Customer_Type, a.primary_email_id Primary_Email_Id, a.mobile_phone Alternate_Phone, e.applicant_type Applicant_Type, f.installment_amount, g.product_name, t.accounting_irr, t.disbursed_amount Disbursed_Amount from lms_tw.loan_master t left join lms_tw.loan_classification_master c on c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID, 0), lms_tw.customer a, lms_tw.branch_master b, lms_tw.LOAN_APPLICANTS_DTL e, lms_tw.loan_installment_dtl f, lms_tw.product_master g where a.cust_id = t.customer_id and a.cust_id = e.cust_id and b.branch_id = t.branch_id and t." + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = f.loan_id and f.installment_no = 1 and t.product_id = g.product_id and t.firm_id = " + loanSearchRequest.FIRM_ID + " order by t.customer_name";
                    }

                }

                List<ServiceCustLoanProperties> loanDataList = objDbConnectionHandler.GetRecords<ServiceCustLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "Details Not Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/ServiceGetLoanData", loanSearchRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }

        public CustomerServiceUpdateResponse CustomerServiceUpdate(CustomerServiceUpdateRequest UpdateRequest)
        {
            CustomerServiceUpdateResponse UpdateResponse = new CustomerServiceUpdateResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //if customer update status will be 0

                string query = string.Empty;
                int cust_id_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from CUSTOMER_HISTORY_CS where CUST_ID ='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                // int CUSTOMER_UPDATE_STATUS = objDbConnectionHandler.ExecuteScalar<int>("select CUSTOMER_UPDATE_STATUS from customer where CUST_ID ='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                List<string> cmd = new List<string>();
                if (cust_id_count == 0)
                {
                    cmd.Add("insert into CUSTOMER_HISTORY_CS (CUST_ID,FIRST_NAME, LAST_NAME,NAME,ENTER_BY,ENTER_DATE) values('" + UpdateRequest.CUST_ID + "','" + UpdateRequest.First_Name + "','" + UpdateRequest.Last_Name + "','" + UpdateRequest.Name + "',sysdate) ");

                }
                else if (cust_id_count == 1)
                {
                    cmd.Add("update CUSTOMER_HISTORY t set t.FIRST_NAME=nvl('" + UpdateRequest.First_Name + "',t.FIRST_NAME),t.LAST_NAME=nvl('" + UpdateRequest.Last_Name + "',t.LAST_NAME),t.NAME=nvl('" + UpdateRequest.Name + "',t.NAME),t.ENTER_BY=nvl('" + UpdateRequest.ENTER_BY + "',t.ENTER_BY),t.enter_date=sysdate where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                }
                cmd.Add("update customer t set CUSTOMER_UPDATE_STATUS=0 where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (Out > 0)
                {

                    UpdateResponse.message = "Successfully saved";
                    UpdateResponse.status.code = APIStatus.success;
                    UpdateResponse.status.message = "Success";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    UpdateResponse.message = "Saving Failed";
                    UpdateResponse.status.code = APIStatus.no_Data_Found;
                    UpdateResponse.status.message = "Failed";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CustomerServiceUpdate", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }


        public GetCustomerUpdatedDetailsResponse GetCustomerUpdatedDetails(GetCustomerUpdatedDetailsRequest getCustomerUpdatedDetailsRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetCustomerUpdatedDetailsResponse getCustomerUpdatedDetailsResponse = new GetCustomerUpdatedDetailsResponse();
            try
            {
                string query = "select t.CUST_ID,t.FIRST_NAME,t.LAST_NAME,t.NAME from CUSTOMER_HISTORY_CS t where t.CUST_ID ='" + getCustomerUpdatedDetailsRequest.CUST_ID + "'";
                List<GetCustomerUpdatedDetailsProperties> List = objDbConnectionHandler.GetRecords<GetCustomerUpdatedDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (List.Count() > 0)
                {
                    getCustomerUpdatedDetailsResponse.dataList = List;
                    getCustomerUpdatedDetailsResponse.status.code = APIStatus.success;
                    getCustomerUpdatedDetailsResponse.status.message = "Success";
                    getCustomerUpdatedDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getCustomerUpdatedDetailsResponse.status.code = APIStatus.no_Data_Found;
                    getCustomerUpdatedDetailsResponse.status.message = "No Data Found";
                    getCustomerUpdatedDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {

                getCustomerUpdatedDetailsResponse.status.flag = ProcessStatus.failed;
                getCustomerUpdatedDetailsResponse.status.code = APIStatus.exception;
                getCustomerUpdatedDetailsResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetCustomerUpdatedDetails", getCustomerUpdatedDetailsRequest.ToString(), ex.Message.ToString(), null);

            }
            return getCustomerUpdatedDetailsResponse;
        }



        public CustomerServiceUpdateAuthorResponse CustomerServiceUpdateAuthor(CustomerServiceUpdateAuthorRequest UpdateRequest)
        {
            CustomerServiceUpdateAuthorResponse UpdateResponse = new CustomerServiceUpdateAuthorResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                //flag=1 is for authorize and flag=2 is for reject

                string query = string.Empty;
                List<string> cmd = new List<string>();

                cmd.Add("insert into customer_hist (CUST_ID, CUSTOMER_TYPE, PRE_NAME, FIRST_NAME, MIDDLE_NAME, LAST_NAME, ALIAS_NAME, GENDER, PHOTO_ID, MOTHERS_MAIDEN_NAME, GUARDIAN_NAME, MAIDEN_PRE_NAME, MAIDEN_FIRST_NAME, MAIDEN_MIDDLE_NAME, MAIDEN_LAST_NAME, DOB, BIRTH_PLACE, MARITAL_STATUS, CONSTITUTION_ID, COUNTRY_ID, RESIDENT_TYPE, CASTE, SEGMENT_ID, RELIGION, GROUP_NAME, DISABILITY_FLAG, APPLICANT_PROFILE, PRIMARY_PHONE, MOBILE_PHONE, PRIMARY_EMAIL_ID, OFFICIAL_EMAIL_ID, ENTER_BY, ENTER_DATE, MODIFIED_BY, MODIFIED_DATE, NAME, OCCUPATION_ID, FATHER_PRE_NAME, FATHER_NAME, SPOUSE_PRE_NAME, SPOUSE_NAME, CITIZENSHIP, ALT_ADDRESS_FLAG, SOURCE_ID, FORM60_IMAGE_ID, ENTITY_TYPE, GST_TYPE, REGISTRATION_NUMBER, CIN, TIN, PAN, PAN_HOLDER_NAME, NATURE_OF_BUSINESS, CUSTOMER_UPDATE_STATUS, COMMUNICATION_UPDATE_STATUS,ADDRESS_UPDATE_STATUS) select * from customer t where t.cust_id = '" + UpdateRequest.CUST_ID + "'");

                if (UpdateRequest.Flag == "1")
                {
                    cmd.Add("update customer t set t.FIRST_NAME=nvl('" + UpdateRequest.First_Name + "',t.FIRST_NAME),t.LAST_NAME=nvl('" + UpdateRequest.Last_Name + "',t.LAST_NAME),t.NAME=nvl('" + UpdateRequest.Name + "',t.NAME),t.CUSTOMER_UPDATE_STATUS=1 where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                    cmd.Add("update loan_applicants_dtl t set t.CUSTOMER_NAME=nvl('" + UpdateRequest.Name + "',t.CUSTOMER_NAME) where t.CUST_ID='" + UpdateRequest.CUST_ID + "'");
                    cmd.Add("update loan_master t set t.CUSTOMER_NAME=nvl('" + UpdateRequest.Name + "',t.CUSTOMER_NAME) where t.CUSTOMER_ID='" + UpdateRequest.CUST_ID + "'");

                }
                else if (UpdateRequest.Flag == "2")
                {
                    cmd.Add("update customer t set t.CUSTOMER_UPDATE_STATUS=2 where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                }
                else
                {
                    UpdateResponse.message = "Invalid Flag";

                }

                cmd.Add("update CUSTOMER_HISTORY_CS t set t.INFO_AUTHORIZED_BY='" + UpdateRequest.Authorized_by + "',t.INFO_AUTHORIZED_DATE=sysdate where t.cust_id='" + UpdateRequest.CUST_ID + "'");

                string maker_by = objDbConnectionHandler.GetRecord<string>("select enter_by from CUSTOMER_HISTORY_CS t where  t.CUST_ID='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (maker_by == UpdateRequest.Authorized_by)
                {
                    UpdateResponse.message = "Author and maker should not be same";
                }
                else
                {
                    int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (Out > 0)
                    {
                        if (UpdateRequest.Flag == "1")
                        {
                            UpdateResponse.message = "Authorized Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }
                        else if (UpdateRequest.Flag == "2")
                        {
                            UpdateResponse.message = "Rejected Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }

                    }
                    else
                    {
                        UpdateResponse.status.code = APIStatus.no_Data_Found;
                        UpdateResponse.status.message = "Failed";
                        UpdateResponse.status.flag = ProcessStatus.success;
                    }
                }


            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CustomerServiceUpdateAuthor", UpdateRequest.ToString(), ex.Message.ToString(), null);



            }
            return UpdateResponse;
        }


        public GetCustomerAddressUpdateResponse GetCustomerAddressUpdateDetails(GetCustomerAddressUpdateRequest getCustomerAddressUpdateRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetCustomerAddressUpdateResponse getCustomerAddressUpdateResponse = new GetCustomerAddressUpdateResponse();
            try
            {
                string query = "select distinct t.CUST_ID,t.MOBILE_PHONE,t.COUNTRY,t.ADDRESS_TYPE,t.HOUSE_NAME,t.ADDRESS_LINE_2,t.ADDRESS_LINE_3,t.DISTRICT_ID,t.STATE_ID,t.PINCODE from  customer_address t where t.CUST_ID ='" + getCustomerAddressUpdateRequest.CUST_ID + "' ";
                List<GetCustomerAddressUpdateProperties> List = objDbConnectionHandler.GetRecords<GetCustomerAddressUpdateProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (List.Count() > 0)
                {
                    getCustomerAddressUpdateResponse.dataList = List;
                    getCustomerAddressUpdateResponse.status.code = APIStatus.success;
                    getCustomerAddressUpdateResponse.status.message = "Success";
                    getCustomerAddressUpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getCustomerAddressUpdateResponse.status.code = APIStatus.no_Data_Found;
                    getCustomerAddressUpdateResponse.status.message = "No Data Found";
                    getCustomerAddressUpdateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                getCustomerAddressUpdateResponse.status.flag = ProcessStatus.failed;
                getCustomerAddressUpdateResponse.status.code = APIStatus.exception;
                getCustomerAddressUpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetCustomerAddressUpdateDetails", getCustomerAddressUpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return getCustomerAddressUpdateResponse;
        }

        public CustomerAddressUpdateResponse CustomerAddressUpdate(CustomerAddressUpdateRequest UpdateRequest)
        {
            CustomerAddressUpdateResponse UpdateResponse = new CustomerAddressUpdateResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {


                string query = string.Empty;
                int cust_id_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from CUSTOMER_ADDRESS_HISTORY_CS where CUST_ID ='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                List<string> cmd = new List<string>();
                if (cust_id_count == 0)
                {
                    cmd.Add("insert into CUSTOMER_ADDRESS_HISTORY_CS (CUST_ID,ADDRESS_TYPE,COUNTRY, HOUSE_NAME,ADDRESS_LINE_2,ADDRESS_LINE_3,PINCODE,STATE_ID,DISTRICT_ID,MOBILE_PHONE,ENTER_BY,ENTER_DATE) values('" + UpdateRequest.CUST_ID + "','" + UpdateRequest.ADDRESS_TYPE + "','" + UpdateRequest.COUNTRY + "','" + UpdateRequest.HOUSE_NAME + "','" + UpdateRequest.ADDRESS_LINE_2 + "','" + UpdateRequest.ADDRESS_LINE_3 + "','" + UpdateRequest.PINCODE + "','" + UpdateRequest.STATE_ID + "','" + UpdateRequest.DISTRICT_ID + "','" + UpdateRequest.MOBILE_PHONE + "','" + UpdateRequest.ENTER_BY + "',sysdate) ");
                    cmd.Add("update customer_history_cs t set t.PRIMARY_PHONE=nvl('" + UpdateRequest.PRIMARY_PHONE + "',t.PRIMARY_PHONE) where t.cust_id='" + UpdateRequest.CUST_ID + "' ");
                }
                else if (cust_id_count == 1)
                {
                    cmd.Add("update CUSTOMER_ADDRESS_HISTORY_CS a set  a.ADDRESS_TYPE=nvl('" + UpdateRequest.ADDRESS_TYPE + "',a.ADDRESS_TYPE),a.COUNTRY=nvl('" + UpdateRequest.COUNTRY + "',a.COUNTRY),a.HOUSE_NAME=nvl('" + UpdateRequest.HOUSE_NAME + "',a.HOUSE_NAME),a.ADDRESS_LINE_2=nvl('" + UpdateRequest.ADDRESS_LINE_2 + "',a.ADDRESS_LINE_2),a.ADDRESS_LINE_3=nvl('" + UpdateRequest.ADDRESS_LINE_3 + "',a.ADDRESS_LINE_3),a.PINCODE=nvl('" + UpdateRequest.PINCODE + "',a.PINCODE), a.STATE_ID=nvl('" + UpdateRequest.STATE_ID + "', a.STATE_ID),a.DISTRICT_ID=nvl('" + UpdateRequest.DISTRICT_ID + "',a.DISTRICT_ID), a.MOBILE_PHONE=nvl('" + UpdateRequest.MOBILE_PHONE + "', a.MOBILE_PHONE), a.ENTER_BY=nvl('" + UpdateRequest.ENTER_BY + "', a.ENTER_BY),ENTER_DATE=sysdate where a.CUST_ID='" + UpdateRequest.CUST_ID + "'");
                    cmd.Add("update customer_history_cs t set t.PRIMARY_PHONE=nvl('" + UpdateRequest.PRIMARY_PHONE + "',t.PRIMARY_PHONE) where t.cust_id='" + UpdateRequest.CUST_ID + "' ");

                }
                cmd.Add("update customer t set ADDRESS_UPDATE_STATUS=0 where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (Out > 0)
                {

                    UpdateResponse.outputMessage = "Successfully Saved";
                    UpdateResponse.status.code = APIStatus.success;
                    UpdateResponse.status.message = "Success";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    UpdateResponse.outputMessage = "Saving Failed";
                    UpdateResponse.status.code = APIStatus.no_Data_Found;
                    UpdateResponse.status.message = "Failed";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CustomerServiceCustomerAddressUpdate", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }


        public CustomerAddressUpdateAuthorResponse CustomerAddressUpdateAuthor(CustomerAddressUpdateAuthorRequest UpdateRequest)
        {
            CustomerAddressUpdateAuthorResponse UpdateResponse = new CustomerAddressUpdateAuthorResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //flag=1 is for authorize and flag=2 is for reject


                string query = string.Empty;
                List<string> cmd = new List<string>();

                cmd.Add("insert into CUSTOMER_ADDRESS_HIST (CUST_ID, ADDRESS_ID, ADDRESS_TYPE, COUNTRY, HOUSE_NAME, ADDRESS_LINE_2, ADDRESS_LINE_3, ADDRESS_LINE_4, PINCODE, STATE_ID, DISTRICT_ID, DURATION_AT_CURRENT_ADDRESS, DURATION_AT_CURRENT_CITY, MOBILE_PHONE, IS_PRIMARY_ADDRESS, ENTER_BY, ENTER_DATE, MODIFIED_BY, MODIFIED_DATE, ZIPCODE_ID, RESIDENCE_TYPE,UPDATED_ON,UPDATED_BY) select t.*,sysdate,'" + UpdateRequest.AUTHORIZED_BY + "' from customer_address t where t.CUST_ID='" + UpdateRequest.CUST_ID + "'");
                if (UpdateRequest.Flag == "1")
                {
                    cmd.Add("update customer_address a set  a.ADDRESS_TYPE=nvl('" + UpdateRequest.ADDRESS_TYPE + "',a.ADDRESS_TYPE),a.COUNTRY=nvl('" + UpdateRequest.COUNTRY + "',a.COUNTRY),a.HOUSE_NAME=nvl('" + UpdateRequest.HOUSE_NAME + "',a.HOUSE_NAME),a.ADDRESS_LINE_2=nvl('" + UpdateRequest.ADDRESS_LINE_2 + "',a.ADDRESS_LINE_2),a.ADDRESS_LINE_3=nvl('" + UpdateRequest.ADDRESS_LINE_3 + "',a.ADDRESS_LINE_3),a.PINCODE=nvl('" + UpdateRequest.PINCODE + "',a.PINCODE), a.STATE_ID=nvl('" + UpdateRequest.STATE_ID + "', a.STATE_ID),a.DISTRICT_ID=nvl('" + UpdateRequest.DISTRICT_ID + "',a.DISTRICT_ID), a.MOBILE_PHONE=nvl('" + UpdateRequest.MOBILE_PHONE + "', a.MOBILE_PHONE) where a.CUST_ID='" + UpdateRequest.CUST_ID + "'");
                    cmd.Add("insert into customer_hist (CUST_ID, CUSTOMER_TYPE, PRE_NAME, FIRST_NAME, MIDDLE_NAME, LAST_NAME, ALIAS_NAME, GENDER, PHOTO_ID, MOTHERS_MAIDEN_NAME, GUARDIAN_NAME, MAIDEN_PRE_NAME, MAIDEN_FIRST_NAME, MAIDEN_MIDDLE_NAME, MAIDEN_LAST_NAME, DOB, BIRTH_PLACE, MARITAL_STATUS, CONSTITUTION_ID, COUNTRY_ID, RESIDENT_TYPE, CASTE, SEGMENT_ID, RELIGION, GROUP_NAME, DISABILITY_FLAG, APPLICANT_PROFILE, PRIMARY_PHONE, MOBILE_PHONE, PRIMARY_EMAIL_ID, OFFICIAL_EMAIL_ID, ENTER_BY, ENTER_DATE, MODIFIED_BY, MODIFIED_DATE, NAME, OCCUPATION_ID, FATHER_PRE_NAME, FATHER_NAME, SPOUSE_PRE_NAME, SPOUSE_NAME, CITIZENSHIP, ALT_ADDRESS_FLAG, SOURCE_ID, FORM60_IMAGE_ID, ENTITY_TYPE, GST_TYPE, REGISTRATION_NUMBER, CIN, TIN, PAN, PAN_HOLDER_NAME, NATURE_OF_BUSINESS, CUSTOMER_UPDATE_STATUS, COMMUNICATION_UPDATE_STATUS,ADDRESS_UPDATE_STATUS,UPDATED_ON,UPDATED_BY) select t.*,sysdate,'" + UpdateRequest.AUTHORIZED_BY + "' from customer t where t.cust_id = '" + UpdateRequest.CUST_ID + "'");
                    cmd.Add("update customer d set d.primary_phone=nvl('" + UpdateRequest.PRIMARY_PHONE + "',d.primary_phone),d.ADDRESS_UPDATE_STATUS=1 where d.cust_id='" + UpdateRequest.CUST_ID + "'");

                }
                else if (UpdateRequest.Flag == "2")
                {
                    cmd.Add("update customer t set t.ADDRESS_UPDATE_STATUS=2 where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                }
                else
                {
                    UpdateResponse.status.message = "Invalid Flag";

                }

                if (UpdateResponse.status.message != "Invalid Flag")
                {
                    cmd.Add("update CUSTOMER_ADDRESS_HISTORY_CS t set t.AUTHORIZED_BY='" + UpdateRequest.AUTHORIZED_BY + "',t.AUTHORIZED_DATE=sysdate where t.cust_id='" + UpdateRequest.CUST_ID + "'");

                    string maker_by = objDbConnectionHandler.GetRecord<string>("select enter_by from CUSTOMER_ADDRESS_HISTORY_CS t where  t.CUST_ID='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (maker_by == UpdateRequest.AUTHORIZED_BY)
                    {
                        UpdateResponse.message = "Author and maker should not be same";
                    }
                    else
                    {
                        int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                        if (Out > 0)
                        {
                            if (UpdateRequest.Flag == "1")
                            {
                                UpdateResponse.message = "Authorized Successfully";
                                UpdateResponse.status.code = APIStatus.success;
                                UpdateResponse.status.message = "Success";
                                UpdateResponse.status.flag = ProcessStatus.success;
                            }
                            else if (UpdateRequest.Flag == "2")
                            {
                                UpdateResponse.message = "Rejected Successfully";
                                UpdateResponse.status.code = APIStatus.success;
                                UpdateResponse.status.message = "Success";
                                UpdateResponse.status.flag = ProcessStatus.success;
                            }

                        }
                        else
                        {
                            UpdateResponse.status.code = APIStatus.no_Data_Found;
                            UpdateResponse.status.message = "Failed";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }
                    }
                }




            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CustomerAddressUpdateAuthor", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }




        public GetCommunicationUpdateResponse GetCommunicationUpdatedDetails(GetCommunicationUpdateRequest getCommunicationUpdateRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetCommunicationUpdateResponse getCommunicationUpdateResponse = new GetCommunicationUpdateResponse();
            try
            {
                string query = "select t.CUST_ID,t.PRIMARY_EMAIL_ID,t.PRIMARY_PHONE,t.MOBILE_PHONE from CUSTOMER_HISTORY_CS t where t.CUST_ID ='" + getCommunicationUpdateRequest.CUST_ID + "'";
                List<GetCommunicationUpdateProperties> List = objDbConnectionHandler.GetRecords<GetCommunicationUpdateProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (List.Count() > 0)
                {
                    getCommunicationUpdateResponse.dataList = List;
                    getCommunicationUpdateResponse.status.code = APIStatus.success;
                    getCommunicationUpdateResponse.status.message = "Success";
                    getCommunicationUpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getCommunicationUpdateResponse.status.code = APIStatus.no_Data_Found;
                    getCommunicationUpdateResponse.status.message = "No Data Found";
                    getCommunicationUpdateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                getCommunicationUpdateResponse.status.flag = ProcessStatus.failed;
                getCommunicationUpdateResponse.status.code = APIStatus.exception;
                getCommunicationUpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetCommunicationUpdatedDetails", getCommunicationUpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return getCommunicationUpdateResponse;
        }


        public CustomerCommunicationUpdateAuthorResponse CustomerCommunicationUpdateAuthor(CustomerServiceCommunicationUpdateAuthorRequest UpdateRequest)
        {
            CustomerCommunicationUpdateAuthorResponse UpdateResponse = new CustomerCommunicationUpdateAuthorResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //flag=1 is for authorize and flag=2 is for reject
                List<string> cmd = new List<string>();


                string query = string.Empty;
                cmd.Add("insert into customer_hist (CUST_ID, CUSTOMER_TYPE, PRE_NAME, FIRST_NAME, MIDDLE_NAME, LAST_NAME, ALIAS_NAME, GENDER, PHOTO_ID, MOTHERS_MAIDEN_NAME, GUARDIAN_NAME, MAIDEN_PRE_NAME, MAIDEN_FIRST_NAME, MAIDEN_MIDDLE_NAME, MAIDEN_LAST_NAME, DOB, BIRTH_PLACE, MARITAL_STATUS, CONSTITUTION_ID, COUNTRY_ID, RESIDENT_TYPE, CASTE, SEGMENT_ID, RELIGION, GROUP_NAME, DISABILITY_FLAG, APPLICANT_PROFILE, PRIMARY_PHONE, MOBILE_PHONE, PRIMARY_EMAIL_ID, OFFICIAL_EMAIL_ID, ENTER_BY, ENTER_DATE, MODIFIED_BY, MODIFIED_DATE, NAME, OCCUPATION_ID, FATHER_PRE_NAME, FATHER_NAME, SPOUSE_PRE_NAME, SPOUSE_NAME, CITIZENSHIP, ALT_ADDRESS_FLAG, SOURCE_ID, FORM60_IMAGE_ID, ENTITY_TYPE, GST_TYPE, REGISTRATION_NUMBER, CIN, TIN, PAN, PAN_HOLDER_NAME, NATURE_OF_BUSINESS, CUSTOMER_UPDATE_STATUS, COMMUNICATION_UPDATE_STATUS,ADDRESS_UPDATE_STATUS,UPDATED_ON,UPDATED_BY) select t.*,sysdate,'" + UpdateRequest.COM_AUTHORIZED_BY + "' from customer t where t.cust_id = '" + UpdateRequest.CUST_ID + "'");

                if (UpdateRequest.flag == "1")
                {

                    cmd.Add("update customer t set t.PRIMARY_PHONE=nvl('" + UpdateRequest.PRIMARY_PHONE + "',t.PRIMARY_PHONE),t.MOBILE_PHONE=nvl('" + UpdateRequest.ALTERNATE_PHONE + "',t.MOBILE_PHONE),t.PRIMARY_EMAIL_ID=nvl('" + UpdateRequest.PRIMARY_EMAIL_ID + "',t.PRIMARY_EMAIL_ID),t.COMMUNICATION_UPDATE_STATUS=1 where t.cust_id='" + UpdateRequest.CUST_ID + "'");

                }
                else if (UpdateRequest.flag == "2")
                {
                    cmd.Add("update customer t set t.COMMUNICATION_UPDATE_STATUS=2 where t.cust_id='" + UpdateRequest.CUST_ID + "'");

                }
                else
                {
                    UpdateResponse.message = "Invalid Flag";

                }

                cmd.Add("update CUSTOMER_HISTORY_CS t set t.COM_AUTHORIZED_BY='" + UpdateRequest.COM_AUTHORIZED_BY + "',t.COM_AUTHORIZED_DATE=sysdate where t.cust_id='" + UpdateRequest.CUST_ID + "'");

                string maker_by = objDbConnectionHandler.GetRecord<string>("select enter_by from CUSTOMER_HISTORY_CS t where  t.CUST_ID='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (maker_by == UpdateRequest.COM_AUTHORIZED_BY)
                {
                    UpdateResponse.message = "Author and maker should not be same";
                }

                else
                {
                    int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    if (Out > 0)
                    {
                        if (UpdateRequest.flag == "1")
                        {
                            UpdateResponse.message = "Authorized Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }
                        else if (UpdateRequest.flag == "2")
                        {
                            UpdateResponse.message = "Rejected Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }

                    }
                    else
                    {
                        UpdateResponse.status.code = APIStatus.no_Data_Found;
                        UpdateResponse.status.message = "Failed";
                        UpdateResponse.status.flag = ProcessStatus.success;
                    }
                }



            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CustomerCommunicationUpdateAuthor", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }


        public CommunicationUpdateMakerResponse CommunicationUpdateMaker(CommunicationUpdateMakerRequest UpdateRequest)
        {
            CommunicationUpdateMakerResponse UpdateResponse = new CommunicationUpdateMakerResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //if customer update status will be  0

                string query = string.Empty;
                int cust_id_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from CUSTOMER_HISTORY_CS where CUST_ID ='" + UpdateRequest.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                List<string> cmd = new List<string>();
                //cmd.Add("insert into customer_hist (CUST_ID, CUSTOMER_TYPE, PRE_NAME, FIRST_NAME, MIDDLE_NAME, LAST_NAME, ALIAS_NAME, GENDER, PHOTO_ID, MOTHERS_MAIDEN_NAME, GUARDIAN_NAME, MAIDEN_PRE_NAME, MAIDEN_FIRST_NAME, MAIDEN_MIDDLE_NAME, MAIDEN_LAST_NAME, DOB, BIRTH_PLACE, MARITAL_STATUS, CONSTITUTION_ID, COUNTRY_ID, RESIDENT_TYPE, CASTE, SEGMENT_ID, RELIGION, GROUP_NAME, DISABILITY_FLAG, APPLICANT_PROFILE, PRIMARY_PHONE, MOBILE_PHONE, PRIMARY_EMAIL_ID, OFFICIAL_EMAIL_ID, ENTER_BY, ENTER_DATE, MODIFIED_BY, MODIFIED_DATE, NAME, OCCUPATION_ID, FATHER_PRE_NAME, FATHER_NAME, SPOUSE_PRE_NAME, SPOUSE_NAME, CITIZENSHIP, ALT_ADDRESS_FLAG, SOURCE_ID, FORM60_IMAGE_ID, ENTITY_TYPE, GST_TYPE, REGISTRATION_NUMBER, CIN, TIN, PAN, PAN_HOLDER_NAME, NATURE_OF_BUSINESS, CUSTOMER_UPDATE_STATUS, COMMUNICATION_UPDATE_STATUS) select * from customer t where t.cust_id = '" + UpdateRequest.CUST_ID + "'");
                if (cust_id_count == 0)
                {
                    cmd.Add("insert into CUSTOMER_HISTORY_CS (CUST_ID,PRIMARY_EMAIL_ID,PRIMARY_PHONE, MOBILE_PHONE,ENTER_BY,enter_date) values('" + UpdateRequest.CUST_ID + "','" + UpdateRequest.PRIMARY_EMAIL_ID + "','" + UpdateRequest.PRIMARY_PHONE + "','" + UpdateRequest.ALTERNATE_PHONE + "','" + UpdateRequest.ENTER_BY + "',sysdate) ");

                }
                else if (cust_id_count == 1)
                {
                    cmd.Add("update CUSTOMER_HISTORY_CS t set t.PRIMARY_PHONE=nvl('" + UpdateRequest.PRIMARY_PHONE + "',t.PRIMARY_PHONE),t.MOBILE_PHONE=nvl('" + UpdateRequest.ALTERNATE_PHONE + "',t.MOBILE_PHONE),t.PRIMARY_EMAIL_ID=nvl('" + UpdateRequest.PRIMARY_EMAIL_ID + "',t.PRIMARY_EMAIL_ID),t.ENTER_BY=nvl('" + UpdateRequest.ENTER_BY + "',t.ENTER_BY),t.enter_date=sysdate where t.cust_id='" + UpdateRequest.CUST_ID + "'");
                }
                cmd.Add("update customer t set COMMUNICATION_UPDATE_STATUS=0 where t.cust_id='" + UpdateRequest.CUST_ID + "'");

                int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (Out > 0)
                {

                    UpdateResponse.message = "Successfully saved";
                    UpdateResponse.status.code = APIStatus.success;
                    UpdateResponse.status.message = "Success";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    UpdateResponse.message = "Saving Failed";

                    UpdateResponse.status.code = APIStatus.failed;
                    UpdateResponse.status.message = " Failed";
                    UpdateResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CommunicationUpdateMaker", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }


        public GetCommunicationBlk_UnblkResponse GetCommunicationBlk_Unblk(GetCommunicationBlk_UnblkRequest getCommunicationBlk_UnblkRequest)
        {
            GetCommunicationBlk_UnblkResponse UnblkResponse = new GetCommunicationBlk_UnblkResponse();
            List<string> cmd = new List<string>();
            try
            {
                string Str_Query = string.Empty;
                Str_Query = "select distinct LOAN_ID,customer_name,action,communication_type,reason,remarks,entered_by from CUST_SERVICE_NOC_BLKUNBLK_TEMP where LOAN_ID ='" + getCommunicationBlk_UnblkRequest.LOAN_ID + "'";
                List<GetCommunicationBlk_UnblkProperties> dataList = objDbConnectionHandler.GetRecords<GetCommunicationBlk_UnblkProperties>(Str_Query, DbConnectionHandler.SQLMode.Query, null);
                if (dataList.Count() > 0)
                {
                    UnblkResponse.dataList = dataList;
                    UnblkResponse.status.code = APIStatus.success;
                    UnblkResponse.status.message = "success";
                    UnblkResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    UnblkResponse.status.code = APIStatus.failed;
                    UnblkResponse.status.message = "no records";
                    UnblkResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                UnblkResponse.status.code = APIStatus.failed;
                UnblkResponse.status.message = "Internal Server Error"; ;
                UnblkResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetCommunicationBlk_Unblk", getCommunicationBlk_UnblkRequest.ToString(), ex.Message.ToString(), null);

            }
            return UnblkResponse;
        }

        public CommunicationBlkUnblkResponse CommunicationBlk_Unblk_Create(CommunicationBlkUnblkRequest Request)
        {
            CommunicationBlkUnblkResponse UpdateResponse = new CommunicationBlkUnblkResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //if customer update status will be 0

                string query = string.Empty;
                int loan_id_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from CUST_SERVICE_NOC_BLKUNBLK_TEMP where LOAN_ID ='" + Request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (loan_id_count == 0)
                {
                    query = "insert into CUST_SERVICE_NOC_BLKUNBLK_TEMP(LOAN_ID,CUSTOMER_NAME,ACTION,COMMUNICATION_TYPE,REASON,REMARKS,COM_BLK_UNBLK_STATUS,ENTERED_BY,ENTERED_DATE) values('" + Request.LOAN_ID + "','" + Request.CUSTOMER_NAME + "','" + Request.ACTION + "','" + Request.COMMUNICATION_TYPE + "','" + Request.REASON + "','" + Request.REMARKS + "',0,'" + Request.ENTERED_BY + "',sysdate)";
                }
                else if (loan_id_count == 1)
                {
                    query = "update CUST_SERVICE_NOC_BLKUNBLK_TEMP t set t.CUSTOMER_NAME=nvl('" + Request.CUSTOMER_NAME + "',t.CUSTOMER_NAME),t.ACTION=nvl('" + Request.ACTION + "',t.ACTION),t.COMMUNICATION_TYPE=nvl('" + Request.COMMUNICATION_TYPE + "',t.COMMUNICATION_TYPE),t.REASON=nvl('" + Request.REASON + "',t.REASON),t.REMARKS=nvl('" + Request.REMARKS + "',t.REMARKS),t.COM_BLK_UNBLK_STATUS=0,t.ENTERED_BY=nvl('" + Request.ENTERED_BY + "',t.ENTERED_BY),t.ENTERED_DATE=sysdate where t.LOAN_ID='" + Request.LOAN_ID + "'";

                }
                int Out = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                if (Out > 0)
                {

                    UpdateResponse.message = "Successfully Saved";
                    UpdateResponse.status.code = APIStatus.success;
                    UpdateResponse.status.message = "Success";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    UpdateResponse.message = "Saving Failed";
                    UpdateResponse.status.code = APIStatus.no_Data_Found;
                    UpdateResponse.status.message = "Failed";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CommunicationBlk_Unblk_Create", Request.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }





        public CommunicationBlkUnblkAuthorResponse CommunicationBlk_Unblk_Author(CommunicationBlkUnblkAuthorRequest Request)
        {
            CommunicationBlkUnblkAuthorResponse UpdateResponse = new CommunicationBlkUnblkAuthorResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {


                string query = string.Empty;
                List<string> cmd = new List<string>();
                int loan_id_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from cust_service_noc_block_unblock where LOAN_ID ='" + Request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (loan_id_count != 0)
                {
                    cmd.Add("insert into cust_srvc_noc_blk_unblk_hist (LOAN_ID,CUSTOMER_NAME,ACTION,COMMUNICATION_TYPE,REASON,REMARKS,ENTERED_BY,ENTERED_DATE,UPDATED_ON,UPDATED_BY) select t.*,sysdate,'" + Request.AUTHORIZED_BY + "' from cust_service_noc_block_unblock t where t.LOAN_ID = '" + Request.LOAN_ID + "'");

                }

                if (Request.flag == "1")
                {
                    if (loan_id_count == 0)
                    {
                        cmd.Add("insert into cust_service_noc_block_unblock(LOAN_ID,CUSTOMER_NAME,ACTION,COMMUNICATION_TYPE,REASON,REMARKS,ENTERED_DATE) values('" + Request.LOAN_ID + "','" + Request.CUSTOMER_NAME + "','" + Request.ACTION + "','" + Request.COMMUNICATION_TYPE + "','" + Request.REASON + "','" + Request.REMARKS + "',sysdate)");

                    }
                    else if (loan_id_count == 1)
                    {

                        cmd.Add("update cust_service_noc_block_unblock t set t.CUSTOMER_NAME=nvl('" + Request.CUSTOMER_NAME + "',t.CUSTOMER_NAME),t.ACTION=nvl('" + Request.ACTION + "',t.ACTION),t.COMMUNICATION_TYPE=nvl('" + Request.COMMUNICATION_TYPE + "',t.COMMUNICATION_TYPE),t.REASON=nvl('" + Request.REASON + "',t.REASON),t.REMARKS=nvl('" + Request.REMARKS + "',t.REMARKS),t.ENTERED_DATE=sysdate where t.LOAN_ID='" + Request.LOAN_ID + "'");
                    }
                    cmd.Add("update CUST_SERVICE_NOC_BLKUNBLK_TEMP t set t.COM_BLK_UNBLK_STATUS=1 where t.LOAN_ID='" + Request.LOAN_ID + "'");

                }
                else if (Request.flag == "2")
                {
                    cmd.Add("update CUST_SERVICE_NOC_BLKUNBLK_TEMP t set t.COM_BLK_UNBLK_STATUS=2 where t.LOAN_ID='" + Request.LOAN_ID + "'");
                }
                cmd.Add("update CUST_SERVICE_NOC_BLKUNBLK_TEMP t set t.AUTHORIZED_BY='" + Request.AUTHORIZED_BY + "',t.AUTHORIZED_DATE=sysdate where  t.LOAN_ID='" + Request.LOAN_ID + "'");

                string maker_by = objDbConnectionHandler.GetRecord<string>("select ENTERED_BY from CUST_SERVICE_NOC_BLKUNBLK_TEMP t where  t.LOAN_ID='" + Request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (maker_by == Request.AUTHORIZED_BY)
                {
                    UpdateResponse.message = "Author and maker should not be same";
                }
                else
                {

                    int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    if (Out > 0)
                    {

                        if (Request.flag == "1")
                        {
                            UpdateResponse.message = "Authorized Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }
                        else if (Request.flag == "2")
                        {
                            UpdateResponse.message = "Rejected Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }
                    }
                    else
                    {
                        UpdateResponse.status.code = APIStatus.no_Data_Found;
                        UpdateResponse.status.message = "Failed";
                        UpdateResponse.status.flag = ProcessStatus.success;
                    }
                }

            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CommunicationBlk_Unblk_Author", Request.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }



        public CustomerAddressDetailsResponse CustomerAddressDetails(CustomerAddressDetailsRequest Request)
        {
            CustomerAddressDetailsResponse loanSearchResponse = new CustomerAddressDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "select distinct t.LOAN_ID, t.BRANCH_ID, b.branch_name, t.application_id, t.loan_date, t.customer_id, t.loan_amount, t.tenure, t.customer_name, t.emi_status, t.interest_rate, t.loan_status, t.disbursed_amount, t.maturity_date, a.ADDRESS_ID, a.ADDRESS_TYPE, a.COUNTRY, a.HOUSE_NAME, a.ADDRESS_LINE_2, a.ADDRESS_LINE_3, a.ADDRESS_LINE_4, a.PINCODE, a.STATE_ID, a.DISTRICT_ID, a.MOBILE_PHONE, d.customer_type, d.primary_phone, a.ZIPCODE_ID, a.RESIDENCE_TYPE, c.applicant_type from LOAN_MASTER t, customer_address a, branch_master b, customer d, loan_applicants_dtl c where t.loan_id ='" + Request.LOAN_ID + "' and t.customer_id = a.CUST_ID and t.customer_id = c.cust_id and t.customer_id=d.cust_id and t.branch_id=b.branch_id";

                List<CustomerAddressDetailsProperties> dataList = objDbConnectionHandler.GetRecords<CustomerAddressDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (dataList.Count() > 0)
                {
                    loanSearchResponse.DataList = dataList;

                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "Details Not Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CustomerAddressDetails", Request.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }


        public GetCustomerDetailsResponse GetCustomerDetails(GetCustomerDetailsRequest Request)
        {
            GetCustomerDetailsResponse loanSearchResponse = new GetCustomerDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "select distinct t.*, a.IDENTITY_TYPE,a.IDENTITY_NO,a.ISSUE_DATE,a.EXPIRY_DATE,m.marital_status_descr, p.prename, q.APPLICANT_TYPE from CUSTOMER t, los_marital_status m, pre_name_mst p, LOAN_APPLICANTS_DTL q,CUSTOMER_IDENTITY_DTL a where t.cust_id = q.cust_id and a.CUST_ID=t.cust_id and t.marital_status = m.id and t.pre_name = p.id and t.cust_id ='" + Request.CUST_ID + "'";

                List<GetCustomerDetailsProperties> dataList = objDbConnectionHandler.GetRecords<GetCustomerDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (dataList.Count() > 0)
                {
                    dataList[0].ACCOUNT_TYPE = objDbConnectionHandler.ExecuteScalar<int>("select t.account_type  from customer_bank_dtl t where t.customer_id='" + Request.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                    loanSearchResponse.DataList = dataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "Details Not Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetCustomerDetails", Request.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }





        public GetAllCollateralDetailsResponse GetAllCollateralDetails(GetAllCollateralDetailsRequest Request)
        {
            GetAllCollateralDetailsResponse loanSearchResponse = new GetAllCollateralDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "select distinct b.loan_id,t.application_id, t.asset_id, t.engine_number, t.chassis_number, t.fip_number, t.delivery_date, t.registration_number, t.registration_date, t.rto_id, t.name_registered, t.registration_expiry_date, t.rc_received_date, t.manufacture_year, t.color, t.vehicle_capacity, t.asset_life, t.status_id, t.rc_approved_date, a.collateral_sub_type, a.asset_type, a.finance_mode, a.asset_reference_number, a.asset_category, a.manufacturer, a.asset_model, a.asset_description, a.asset_cost, a.asset_usage, a.bought_from, a.dealer_id, a.bought_from_name, a.down_payment_rate, a.down_payment_amount, a.loan_amount, a.asset_classfication_id, c.branch_name from loan_asset_vehicle_dtl t, loan_asset_dtl a, loan_master b, branch_master c where b.loan_id = '" + Request.LOAN_ID + "' and b.application_id = t.application_id and b.application_id = a.application_id and t.asset_id = a.asset_id and b.branch_id=c.branch_id";

                List<GetAllCollateralProperties> dataList = objDbConnectionHandler.GetRecords<GetAllCollateralProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (dataList.Count() > 0)
                {
                    loanSearchResponse.DataList = dataList;

                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "Details Not Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetAllCollateralDetails", Request.ToString(), ex.Message.ToString(), null);

            }
            return loanSearchResponse;
        }


        public CollataralUpdateResponse CollateralUpdateMaker(CollataralUpdateRequest UpdateRequest)
        {
            CollataralUpdateResponse UpdateResponse = new CollataralUpdateResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //if customer update then status will be 0

                string query = string.Empty;
                int loan_id_count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from collataral_details_history where LOAN_ID ='" + UpdateRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                List<string> cmd = new List<string>();
                if (loan_id_count == 0)
                {
                    cmd.Add("insert into collataral_details_history (LOAN_ID,ENGINE_NUMBER, CHASSIS_NUMBER,REGISTRATION_NUMBER,COLLATARAL_UPDATE_STATUS,ENTER_BY,ENTERED_DATE) values('" + UpdateRequest.LOAN_ID + "','" + UpdateRequest.ENGINE_NUMBER + "','" + UpdateRequest.CHASSIS_NUMBER + "','" + UpdateRequest.REGISTRATION_NUMBER + "',0,'" + UpdateRequest.ENTER_BY + "', sysdate) ");

                }
                else if (loan_id_count == 1)
                {
                    cmd.Add("update collataral_details_history t set t.ENGINE_NUMBER=nvl('" + UpdateRequest.ENGINE_NUMBER + "',t.ENGINE_NUMBER),t.CHASSIS_NUMBER=nvl('" + UpdateRequest.CHASSIS_NUMBER + "',t.CHASSIS_NUMBER),t.REGISTRATION_NUMBER=nvl('" + UpdateRequest.REGISTRATION_NUMBER + "',t.REGISTRATION_NUMBER),t.COLLATARAL_UPDATE_STATUS=0 ,t.ENTER_BY=nvl('" + UpdateRequest.ENTER_BY + "',t.ENTER_BY),t.ENTERED_DATE=sysdate where t.LOAN_ID='" + UpdateRequest.LOAN_ID + "'");
                }
                int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (Out > 0)
                {

                    UpdateResponse.message = "Successfully saved";
                    UpdateResponse.status.code = APIStatus.success;
                    UpdateResponse.status.message = "Success";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    UpdateResponse.status.code = APIStatus.no_Data_Found;
                    UpdateResponse.status.message = "Saving Failed";
                    UpdateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CollateralUpdateMaker", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }


        public CollataralUpdateAuthorResponse CollateralUpdateAuthor(CollataralUpdateAuthorRequest UpdateRequest)
        {
            CollataralUpdateAuthorResponse UpdateResponse = new CollataralUpdateAuthorResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //flag=1 is for authorize and flag=2 is for reject


                string query = string.Empty;
                List<string> cmd = new List<string>();
                if (UpdateRequest.Flag == "1")
                {
                    cmd.Add("insert into loan_asset_vehicle_dtl_hist  (APPLICATION_ID,ASSET_ID,ENGINE_NUMBER,CHASSIS_NUMBER,FIP_NUMBER,DELIVERY_DATE,REGISTRATION_NUMBER,REGISTRATION_DATE,RTO_ID,NAME_REGISTERED,REGISTRATION_EXPIRY_DATE,RC_RECEIVED_DATE,MANUFACTURE_YEAR,COLOR,VEHICLE_CAPACITY,ASSET_LIFE,INITIAL_ODOMETER_READING,EXSHOWROOM_PRICE,ROAD_TAX,ENTER_DATE,ENTER_BY,STATUS_ID,REMARKS,RC_DOC_ID,HYPOTHETIC_VALUE,NAME_MATCH,CHASSIS_MATCH,ENGINE_MATCH,MODEL_MATCH,HYPOTHETIC_MATCH,RC_APPROVED_DATE,RC_APPROVED_BY,APPROVE_SENDBACK_IND,AUTO_APPROVAL_FLAG,DOCUMENT,DOCUMENT_EXT,DOCUMENT_NAME,DOCUMENT_TYPE,SENDBACK_REMARKS,updated_on,updated_by) select t.*,sysdate,'" + UpdateRequest.AUTHORIZED_BY + "' from loan_asset_vehicle_dtl t where t.APPLICATION_ID = '" + UpdateRequest.APPLICATION_ID + "'");

                    cmd.Add("update loan_asset_vehicle_dtl t set t.ENGINE_NUMBER=nvl('" + UpdateRequest.ENGINE_NUMBER + "',t.ENGINE_NUMBER),t.CHASSIS_NUMBER=nvl('" + UpdateRequest.CHASSIS_NUMBER + "',t.CHASSIS_NUMBER),t.REGISTRATION_NUMBER=nvl('" + UpdateRequest.REGISTRATION_NUMBER + "',t.REGISTRATION_NUMBER) where t.APPLICATION_ID='" + UpdateRequest.APPLICATION_ID + "'");

                    cmd.Add("update COLLATARAL_DETAILS_HISTORY t set t.COLLATARAL_UPDATE_STATUS=1 where t.loan_id='" + UpdateRequest.LOAN_ID + "'");

                }
                else if (UpdateRequest.Flag == "2")
                {
                    cmd.Add("update COLLATARAL_DETAILS_HISTORY t set t.COLLATARAL_UPDATE_STATUS=2 where t.loan_id='" + UpdateRequest.LOAN_ID + "'");
                }
                else
                {
                    UpdateResponse.message = "Invalid Flag";

                }

                cmd.Add("update COLLATARAL_DETAILS_HISTORY t set t.AUTHORIZED_BY='" + UpdateRequest.AUTHORIZED_BY + "',t.AUTHORIZED_DATE=sysdate where  t.LOAN_ID='" + UpdateRequest.LOAN_ID + "'");

                string maker_by = objDbConnectionHandler.GetRecord<string>("select ENTER_BY from COLLATARAL_DETAILS_HISTORY t where  t.LOAN_ID='" + UpdateRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (maker_by == UpdateRequest.AUTHORIZED_BY)
                {
                    UpdateResponse.message = "Author and maker should not be same";
                }

                else
                {
                    int Out = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    if (Out > 0)
                    {
                        if (UpdateRequest.Flag == "1")
                        {
                            UpdateResponse.message = "Authorized Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;
                        }
                        else if (UpdateRequest.Flag == "2")
                        {
                            UpdateResponse.message = "Rejected Successfully";
                            UpdateResponse.status.code = APIStatus.success;
                            UpdateResponse.status.message = "Success";
                            UpdateResponse.status.flag = ProcessStatus.success;

                        }

                    }
                    else
                    {
                        UpdateResponse.status.code = APIStatus.no_Data_Found;
                        UpdateResponse.status.message = "Failed";
                        UpdateResponse.status.flag = ProcessStatus.success;
                    }
                }


            }
            catch (Exception ex)
            {
                UpdateResponse.status.flag = ProcessStatus.failed;
                UpdateResponse.status.code = APIStatus.exception;
                UpdateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/CollateralUpdateAuthor", UpdateRequest.ToString(), ex.Message.ToString(), null);

            }
            return UpdateResponse;
        }




        public GetUpdatedCollateralResponse GetUpdatedCollateral(GetUpdatedCollateralRequest CollateralRequest)
        {
            GetUpdatedCollateralResponse CollateralResponse = new GetUpdatedCollateralResponse();
            List<string> cmd = new List<string>();
            try
            {
                string str_query = string.Empty;
                str_query = "select LOAN_ID,ENGINE_NUMBER,CHASSIS_NUMBER,REGISTRATION_NUMBER from COLLATARAL_DETAILS_HISTORY where LOAN_ID ='" + CollateralRequest.LOAN_ID + "'";
                List<GetUpdatedCollateralProperties> dataList = objDbConnectionHandler.GetRecords<GetUpdatedCollateralProperties>(str_query, DbConnectionHandler.SQLMode.Query, null);

                if (dataList.Count() > 0)
                {
                    CollateralResponse.dataList = dataList;
                    CollateralResponse.status.code = APIStatus.success;
                    CollateralResponse.status.message = "success";
                    CollateralResponse.status.flag = ProcessStatus.success;
                }
                else
                {

                    CollateralResponse.status.code = APIStatus.failed;
                    CollateralResponse.status.message = "no records";
                    CollateralResponse.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {
                CollateralResponse.status.code = APIStatus.failed;
                CollateralResponse.status.message = "Internal Server Error";
                CollateralResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetUpdatedCollateral", CollateralRequest.ToString(), ex.Message.ToString(), null);


            }
            return CollateralResponse;


        }



        public SOALoanDetailsResponse SOALoanDetails(SOALoanDetailsRequest sOALoanDetailsRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            SOALoanDetailsResponse Response = new SOALoanDetailsResponse();
            string data11 = "";
            string data13 = "";
            string data14 = "";
            string[] data1ar;
            string[] data2ar;
            string[] data3ar;
            string[] data4ar;
            string[] data12ar = new string[10];
            string[] data13ar = new string[10];
            string[] data14ar = new string[10];
            string[] data15ar = new string[10];
            string[] data16ar = new string[10];

            try
            {
                string query = "select lms_tw.fn_lms_paid_unpaid('" + sOALoanDetailsRequest.loan_id + "') DATA1,lms_tw.fn_lms_App_dtl('" + sOALoanDetailsRequest.loan_id + "') DATA2,lms_tw.fn_lms_App_dtl2('" + sOALoanDetailsRequest.loan_id + "') DATA3,lms_tw.fn_lms_App_dtl3('" + sOALoanDetailsRequest.loan_id + "') DATA4 from dual";

                List<SOALoanDetailsProperties> List = objDbConnectionHandler.GetRecords<SOALoanDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                string data1 = List[0].data1;
                data1ar = data1.Split('|');

                string data2 = List[0].data2;
                data2ar = data2.Split('|');

                string data3 = List[0].data3;
                data3ar = data3.Split('|');

                string data4 = List[0].data4;
                data4ar = data4.Split('|');


                Response.dataList2 = objDbConnectionHandler.GetRecords<SOALoanDataProperties>("select tr_name||'~L||'||debit||'~R||'||credit||'~R||'||close_bal||'~R' DATAS  from Table(lms_tw.Transaction_Summary('" + sOALoanDetailsRequest.loan_id + "')) order by order_id", DbConnectionHandler.SQLMode.Query, null).ToList();
                data11 = Response.dataList2[0].datas;
                //string data13="";
                // string data14 = "";

                string[] data11ar = data11.Split('|');

                if (Response.dataList2.Count() > 1)
                {
                    string data12 = Response.dataList2[1].datas;
                    data12ar = data12.Split('|');
                }

                if (Response.dataList2.Count() > 2)
                {
                    data13 = Response.dataList2[2].datas;
                    data13ar = data13.Split('|');
                }
                if (Response.dataList2.Count() > 3)
                {
                    data14 = Response.dataList2[3].datas;
                    data14ar = data14.Split('|');
                }

                if (Response.dataList2.Count() > 4)
                {
                    string data15 = Response.dataList2[4].datas;
                    data15ar = data13.Split('|');
                }
                if (Response.dataList2.Count() > 5)
                {


                    string data16 = Response.dataList2[5].datas;
                    data16ar = data14.Split('|');
                }

                if (List.Count() > 0 || Response.dataList2.Count > 0)
                {
                    if (!sOALoanDetailsRequest.loan_id.StartsWith("7"))
                    {
                        Response.Installment_Paid_No_Amount = data1ar[0];
                        Response.Installment_Pending_No_Amount = data1ar[2];
                        Response.Future_Installment_No_Amount = data1ar[4];


                        Response.Agreement_Id = data2ar[0];
                        Response.Product = data2ar[2];
                        Response.Scheme = data2ar[4];
                        Response.Anchor_Catagory = data2ar[6];
                        Response.Installment_plan = data2ar[8];
                        Response.Currency = data2ar[10];
                        Response.Instl_Start_Date = data2ar[12];
                        Response.Instl_End_Date = data2ar[14];

                        var maturity = Convert.ToDateTime(Response.Instl_End_Date) - DateTime.Now;
                        if (maturity.Days > 0)
                        {
                            Response.loan_matured_or_not = "Loan is not Matured";
                        }
                        else
                        {
                            Response.loan_matured_or_not = "Loan is Matured";

                        }

                        Response.Tenure = data2ar[16];
                        Response.LPI_Rate_Amount = data2ar[20];
                        Response.Is_Settlement = data2ar[22];


                        Response.Loan_Status = data3ar[0];
                        Response.Branch = data3ar[2];
                        Response.Anchor_Code = data3ar[4];
                        Response.No_of_Adv_Inst_Amount = data3ar[6];
                        Response.Priority_Sector_Lending = data3ar[8];
                        Response.Asset_Classification = data3ar[10];
                        Response.Repayment_Frequency = data3ar[12];
                        Response.Disbursal_Status = data3ar[14];
                        Response.Disbursal_Payment_Status = data3ar[16];
                        Response.Is_Legally = data3ar[18];



                        Response.Current_Overdue = data4ar[0];
                        Response.Current_Late_Payment_Interest = data4ar[2];
                        Response.Current_LPF_Receivable = data4ar[4];
                        Response.Interest_Accrued_At_Termination = data4ar[6];
                        Response.Balance_Principal = data4ar[8];
                        Response.Total_Outstanding = data4ar[10];

                        ///////////////////////////////////////////////////////////////////////////////////////////////////////////
                        //loan_booking_disbursal
                        Response.Loan_Booking_Disbursal = data11ar[0];
                        Response.Loan_debit = data11ar[2];
                        Response.Loan_credit = data11ar[4];
                        Response.Loan_closing = data11ar[6];

                        //Installments
                        Response.Installments = data12ar[0];
                        Response.Instmnt_debit = data12ar[2];
                        Response.Instmnt_credit = data12ar[4];
                        Response.Instmnt_closing = data12ar[6];

                        //Instrument_return_charges
                        Response.Instrument_return_charges = data13ar[0];
                        Response.Instrument_debit = data13ar[2];
                        Response.Instrument_credit = data13ar[4];
                        Response.Instrument_closing = data13ar[6];

                        //Late_Payment_Interest
                        Response.Late_Payment_Interest = data14ar[0];
                        Response.Late_Payment_debit = data14ar[2];
                        Response.Late_Payment_credit = data14ar[4];
                        Response.Late_Payment_closing = data14ar[6];

                        //Future_Knock_Off
                        Response.Future_Knock_Off = data15ar[0];
                        Response.Future_Knock_debit = data15ar[2];
                        Response.Future_Knock_credit = data15ar[4];
                        Response.Future_Knock_closing = data15ar[6];

                        //Outstanding
                        Response.Outstanding = data16ar[0];
                        Response.Outstanding_debit = data16ar[2];
                        Response.Outstanding_credit = data16ar[4];
                        Response.Outstanding_closing = data16ar[6];

                        //sOALoanDetailsResponse.dataList = List;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }

                    else
                    {
                        Response.Installment_Paid_No_Amount = data1ar[0];
                        Response.Installment_Pending_No_Amount = data1ar[2];
                        Response.Future_Installment_No_Amount = data1ar[4];


                        Response.Agreement_Id = data2ar[0];
                        Response.Product = data2ar[2];
                        Response.Scheme = data2ar[4];
                        Response.Anchor_Catagory = data2ar[6];
                        Response.Installment_plan = data2ar[8];
                        Response.Currency = data2ar[10];
                        Response.Instl_Start_Date = data2ar[12];
                        Response.Instl_End_Date = data2ar[14];

                        var maturity = Convert.ToDateTime(Response.Instl_End_Date) - DateTime.Now;
                        if (maturity.Days > 0)
                        {
                            Response.loan_matured_or_not = "Loan is not Matured";
                        }
                        else
                        {
                            Response.loan_matured_or_not = "Loan is Matured";

                        }

                        Response.Tenure = data2ar[16];
                        Response.LPI_Rate_Amount = data2ar[20];
                        Response.Is_Settlement = data2ar[22];


                        Response.Loan_Status = data3ar[0];
                        Response.Branch = data3ar[2];
                        Response.Anchor_Code = data3ar[4];
                        Response.No_of_Adv_Inst_Amount = data3ar[6];
                        Response.Priority_Sector_Lending = data3ar[8];
                        Response.Asset_Classification = data3ar[10];
                        Response.Repayment_Frequency = data3ar[12];
                        Response.Disbursal_Status = data3ar[14];
                        Response.Disbursal_Payment_Status = data3ar[16];
                        Response.Is_Legally = data3ar[18];



                        Response.Current_Overdue = data4ar[0];
                        Response.Current_Late_Payment_Interest = data4ar[2];
                        Response.Current_LPF_Receivable = data4ar[4];
                        Response.Interest_Accrued_At_Termination = data4ar[6];
                        Response.Balance_Principal = data4ar[8];
                        Response.Total_Outstanding = data4ar[10];

                        ///////////////////////////////////////////////////////////////////////////////////////////////////////////
                        //loan_booking_disbursal
                        Response.Loan_Booking_Disbursal = data11ar[0];
                        Response.Loan_debit = data11ar[2];
                        Response.Loan_credit = data11ar[4];
                        Response.Loan_closing = data11ar[6];

                        //Installments
                        Response.Installments = data12ar[0];
                        Response.Instmnt_debit = data12ar[2];
                        Response.Instmnt_credit = data12ar[4];
                        Response.Instmnt_closing = data12ar[6];

                        //Instrument_return_charges
                        Response.Instrument_return_charges = data13ar[0];
                        Response.Instrument_debit = data13ar[2];
                        Response.Instrument_credit = data13ar[4];
                        Response.Instrument_closing = data13ar[6];

                        //Late_Payment_Interest
                        Response.Late_Payment_Interest = data14ar[0];
                        Response.Late_Payment_debit = data14ar[2];
                        Response.Late_Payment_credit = data14ar[4];
                        Response.Late_Payment_closing = data14ar[6];

                        //Future_Knock_Off
                        Response.Future_Knock_Off = data15ar[0];
                        Response.Future_Knock_debit = data15ar[2];
                        Response.Future_Knock_credit = data15ar[4];
                        Response.Future_Knock_closing = data15ar[6];

                        //Outstanding
                        Response.Outstanding = data16ar[0];
                        Response.Outstanding_debit = data16ar[2];
                        Response.Outstanding_credit = data16ar[4];
                        Response.Outstanding_closing = data16ar[6];

                        //sOALoanDetailsResponse.dataList = List;
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }

                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/SOALoanDetails", sOALoanDetailsRequest.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }





        ////////////////////Email manager///////////////////////////

        public SendMailResponse SendMail(SendMailRequest request)
        {
            SendMailResponse Response = new SendMailResponse();
            List<string> cmd = new List<string>();
            try
            {
                string body = request.maildata;
                string subject = request.subject+"-"+request.loan_id;
                string to = request.mailto;
                string filePath = Directory.GetCurrentDirectory();
                //string filePath = @"d:\mails\";
                string foldername = "CustomerServiceMails";
                string filedir = Path.Combine(filePath, foldername);
                if (Directory.Exists(filedir))
                { //check if the folder exists;
                  //Directory.Delete(filedir, true);
                  // Directory.CreateDirectory(filedir);
                }
                else
                    Directory.CreateDirectory(filedir);

                byte[] newBytes = Convert.FromBase64String(request.file);
                string extension = "Report-" + request.loan_id + ".pdf";
                string file = Path.Combine(filedir, extension);
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
                File.WriteAllBytes(file, newBytes);




                SendMail(subject, body, to, file);


                Response.status.code = APIStatus.success;
                Response.status.message = "Mail sent succesfully";
                Response.status.flag = ProcessStatus.success;


            }

            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = "Internal Server Error";
                Response.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/SendEmail", request.ToString(), ex.Message.ToString(), null);


            }
            return Response;


        }


        //public static Byte[] PdfSharpConvert(String html)
        //{
        //    Byte[] res = null;
        //    using (MemoryStream ms = new MemoryStream())
        //    {
        //        var pdf = TheArtOfDev.HtmlRenderer.PdfSharp.PdfGenerator.GeneratePdf(html, PdfSharp.PageSize.A4);
        //        pdf.Save(ms);
        //        res = ms.ToArray();
        //    }
        //    return res;
        //}


        public void SendMail(string Subject, String MailData, string mailTo, string attachfile)
        {
            try
            {
                MailMessage mail = new MailMessage();
                Attachment data = new Attachment(attachfile);
                mail.Attachments.Add(data);
                SmtpClient SmtpServer = new SmtpClient(appConfiguration.SmtpServer);
                //mail.From = new MailAddress(appconfig.MailAddress);
                mail.From = new MailAddress(appConfiguration.MailAddress);
                string toMailAddresses = mailTo;
                foreach (var address in toMailAddresses.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mail.To.Add(address);
                }
                mail.Subject = Subject;
                mail.Body = MailData;
                mail.IsBodyHtml = true;
                SmtpServer.Port = 25;
                SmtpServer.Host = appConfiguration.SmtpServer;
                SmtpServer.Credentials = new System.Net.NetworkCredential(appConfiguration.Mailusername, appConfiguration.Mailpwd);
                SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                //SmtpServer.SendAsync(mail,"");
                SmtpServer.Send(mail);


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public GetAllStatusResponse GetAllStatus(GetAllStatusRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetAllStatusResponse Response = new GetAllStatusResponse();
            try
            {
                if (Request.flag == "COL" || Request.flag == "BLK")
                {
                    if (Request.flag == "COL")
                    {
                        Response.collataral_update_status = objDbConnectionHandler.GetRecord<string>("select  to_char(a.collataral_update_status) collataral_update_status from COLLATARAL_DETAILS_HISTORY a where a.loan_id='" + Request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                        Response.status.message = "Success";
                    }
                    else if (Request.flag == "BLK")
                    {
                        Response.com_blk_unblk_status = objDbConnectionHandler.GetRecord<string>("select  to_char(b.com_blk_unblk_status) com_blk_unblk_status, to_char(b.action) action from CUST_SERVICE_NOC_BLKUNBLK_TEMP b  where b.loan_id='" + Request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                        Response.action = objDbConnectionHandler.GetRecord<string>("select to_char(b.action) action from CUST_SERVICE_NOC_BLKUNBLK_TEMP b  where b.loan_id='" + Request.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                        Response.status.message = "Success";

                    }
                }
                else if (Request.flag == "CU" || Request.flag == "COM" || Request.flag == "ADR")
                {

                    List<GetAllStatusResponseProperties2> List2 = objDbConnectionHandler.GetRecords<GetAllStatusResponseProperties2>("select to_char(t.customer_update_status) customer_update_status,to_char(t.communication_update_status) communication_update_status,to_char(t.address_update_status) address_update_status  from customer t where t.cust_id='" + Request.CUST_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                    Response.dataList2 = List2;
                    Response.status.message = "Success";

                }

                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                //int errorcode = InsertErrorLog("GetAllStatus", Request.ToString(), ex.Message.ToString(),null);
                //Response.message = "GetAllStatus api Failed with errorcode :" + errorcode;

                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetAllStatus", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }



        public int GetKeyValue(int firmId, int branchId, int moduleId, int keyId)
        {
            int value = new DbConnectionHandler().GetRecord<int>("select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
                "  and module_id=" + moduleId + "  and key_id=" + keyId + " ", DbConnectionHandler.SQLMode.Query, null);
            return value;
        }

        public string UpdateKeyValue(int firmId, int branchId, int moduleId, int keyId)
        {
            string query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
                 moduleId + "  and key_id = " + keyId + "";
            return query;
        }

        public int InsertErrorLog(string Module, string Request, string ErrorMessage, string UserID)
        {
            List<string> cmd = new List<string>();
            cmd.Clear();
            int refCustId = GetKeyValue(1, 0, 5, 1);
            cmd.Add(UpdateKeyValue(1, 0, 5, 1));
            cmd.Add("insert into TBL_SERVICE_ERRORLOG(log_id,api_name,request_data,error_message,user_id,log_date) " +
                "values(" + refCustId + ",'" + Module + "','" + Request + "','" + ErrorMessage + "','" + UserID + "',sysdate)");
            new DbConnectionHandler().ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
            return refCustId;


        }
        public GetInstChargeDetailsResponse GetInstChargeDtl(GetInstChargeDetailsRequest Request)
        {
            GetInstChargeDetailsResponse Response = new GetInstChargeDetailsResponse();

            try
            {
                if (Request.Flag == 1)
                {
                    List<GetInstChargeDetailsProperties> List = objDbConnectionHandler.GetRecords<GetInstChargeDetailsProperties>("select distinct t.processed_date transaction_date, t.installment_amount Due_amount, (t.principal_amount + t.interest_amount) paid_amount, (t.installment_amount - (t.principal_amount + t.interest_amount))outstanding_Amount from loan_installment_dtl t where t.loan_id = '" + Request.Loan_Id + "' and t.processed_date is not null order by t.processed_date", DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count > 0)
                    {
                        Response.dataList = List;
                        Response.message = "Success";
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.failed;

                    }
                }
                else if (Request.Flag == 2)
                {
                    List<GetInstChargeDetailsProperties> List = objDbConnectionHandler.GetRecords<GetInstChargeDetailsProperties>("select distinct t.late_fee_upto TRANSACTION_DATE, t.late_fee Due_Amount, t.late_fee_rcvd Paid_Amount, ((t.late_fee)-t.late_fee_rcvd )Outstanding_Amount from LOAN_INSTALLMENT_DTL t where t.loan_id='" + Request.Loan_Id + "' and t.late_fee>0 and t.late_fee_upto is not null order by t.late_fee_upto", DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count > 0)
                    {
                        Response.dataList = List;
                        Response.message = "Success";
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.failed;

                    }
                }

                else if (Request.Flag == 3)
                {
                    List<GetInstChargeDetailsProperties> List = objDbConnectionHandler.GetRecords<GetInstChargeDetailsProperties>("select distinct t.rcvd_on Transaction_date, t.bounce_charge Due_amount, t.amt_rcvd Paid_amount, (t.bounce_charge - t.amt_rcvd) Outstanding_amount from collection_bounce_chargedtl t where t.loan_id='" + Request.Loan_Id + "' and t.rcvd_on is not null  order by  t.rcvd_on ", DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count > 0)
                    {
                        Response.dataList = List;
                        Response.message = "Success";
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.failed;

                    }
                }



                else if (Request.Flag == 4)
                {
                    List<GetInstChargeDetailsProperties2> List = objDbConnectionHandler.GetRecords<GetInstChargeDetailsProperties2>("select distinct t.charge_date Transaction_date, t.charge_name description, t.due_amount, t.amount_rcvd Paid_amount, (t.due_amount - t.amount_rcvd) Outstanding_amount from loan_charge_detail t where t.product_id = 43 and t.loan_id = '" + Request.Loan_Id + "' and t.charge_date is not null order by t.charge_date", DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count > 0)
                    {
                        Response.dataList2 = List;
                        Response.message = "Success";
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.failed;

                    }
                }

                else if (Request.Flag == 5)
                {
                    List<GetInstChargeDetailsProperties2> List = objDbConnectionHandler.GetRecords<GetInstChargeDetailsProperties2>("select distinct t.charge_date Transaction_date ,t.charge_name description ,t.charge_amount Due_Amount,t.amount_rcvd Paid_amount,(t.charge_amount-t.amount_rcvd) Outstanding_amount from loan_charge_detail t where t.product_id=43 and t.payble_receivable_ind='P'  and t.loan_id='" + Request.Loan_Id + "' and t.charge_date is not null order by  t.charge_date", DbConnectionHandler.SQLMode.Query, null);
                    if (List.Count > 0)
                    {
                        Response.dataList2 = List;
                        Response.message = "Success";
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.failed;

                    }
                }


                List<GetEmployeeDetailsProperties> List2 = objDbConnectionHandler.GetRecords<GetEmployeeDetailsProperties>("select l.loan_id, d.requested_by, e.emp_code, e.emp_name from loan_master l, disbursement_details d, user_master e where l.application_id=d.application_id and e.emp_code=d.requested_by and l.loan_id='" + Request.Loan_Id + "' and e.product_id=43", DbConnectionHandler.SQLMode.Query, null);
                if (List2.Count > 0)
                {
                    Response.dataList3 = List2;
                    Response.message = "Success";
                    Response.status.code = APIStatus.success;
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.failed;

                }


            }
            catch (Exception ex)
            {

                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetInstChargeDetails", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }


        public PaymentViewerResponse GetPaymentViewerDtl(PaymentViewerRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            PaymentViewerResponse Response = new PaymentViewerResponse();
            try
            {
                string query = "select distinct t.loan_id || '||' || t.loan_date || '||' || t.application_id || '||' || t.loan_amount || '||' || t.loan_status || '||' || t.approved_date || '||' || t.payment_status || '||' || t.DISBUSED_AMOUNT || '||' || t.dealer_name || '||' || t.account_no || '||' || t.account_holder_name || '||' || t.ifsc_code || '||' || t.requested_by || '||' || t.approved_by || '||' || t.instrument_no || '||' || t.payment_mode || '||' || t.account_name || '||' || t.utr_number || '||' || t.payment_ref_no || '||' || t.customer_id || '||' || t.customer_name || '||' || t.branch_name || '||' || t.state_name || '||' || t.REQUESTED_DATE DATA from payment_viewer t  where t.payment_ref_no='" + Request.payment_ref_no + "'";

                List<PaymentViewerProperties> payment_details = objDbConnectionHandler.GetRecords<PaymentViewerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payment_details.Count > 0)
                {

                    Response.dataList = payment_details;
                    Response.status.message = "Success";
                    Response.message = "Success";
                }



                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {

                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetPaymentViewerDtl", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }


        public GetBlkUnblkReportResponse GetBlkUnblkReport(GetBlkUnblkReportRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetBlkUnblkReportResponse Response = new GetBlkUnblkReportResponse();
            try
            {
                string query = "select distinct t.* from CUST_SERVICE_NOC_BLKUNBLK_TEMP t where t.action = '" + Request.action + "' and t.com_blk_unblk_status='" + Request.COM_BLK_UNBLK_STATUS + "' and to_date(t.entered_date) between to_date('" + Request.from_date + "', 'dd-mm-yyyy') and to_date('" + Request.to_date + "', 'dd-mm-yyyy') order by t.CUSTOMER_NAME";

                List<GetBlkUnblkReportProperties> list = objDbConnectionHandler.GetRecords<GetBlkUnblkReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (list.Count > 0)
                {

                    Response.dataList = list;
                    Response.status.message = "Success";
                    Response.message = "Success";
                }



                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {

                Response.status.flag = ProcessStatus.failed;  
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/GetBlkUnblkReport", Request.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }
        public customerModifyResponse customdfy(customerModifyRequest CustRequest)
        {
            customerModifyResponse CustResponse = new customerModifyResponse();


            try
            {
                string Query = "";

                if (CustRequest.LOAN_ID != null)
                {
                    Query = "select t.loan_id, t.identity_type , t.applicanttype,t.name,t.address_type,t.house_name,t.house_name,TYPE_OF_CHANGE,t.address_line_2,t.address_line_2,t.address_line_3,t.address_line_3,t.address_line_4,t.pincode,t.postoffice,t.district_name,t.state_name,t.mobile_phone,t.document_no from CUSTOMER_UPDATION t where t.loan_id='" + CustRequest.LOAN_ID + "' and t.status= 1 ";
                    List<CustomerModifyProperties> list = objDbConnectionHandler.GetRecords<CustomerModifyProperties>(Query, DbConnectionHandler.SQLMode.Query, null);

                    if (list.Count > 0)
                    {

                        CustResponse.CustmList = list;
                        LoanClosureDocumentProperties1 Document = new LoanClosureDocumentProperties1();
                        Convert.ToInt32(list[0].DOCUMENT_NO);
                        Document = Get(Convert.ToInt32(list[0].DOCUMENT_NO));
                        if (Document == null)
                        {
                            list[0].ATTACHEMENT = null;
                            list[0].attachement_Ext = null;
                        }
                        else
                        {
                            list[0].ATTACHEMENT = Document.Data;
                            list[0].attachement_Ext = Document.Extension;
                        }
                        CustResponse.status.message = "Success";
                        CustResponse.Message = "Success";
                        CustResponse.status.code = APIStatus.success;
                        CustResponse.status.flag = ProcessStatus.success;
                    }



                    else
                    {
                        CustResponse.status.code = APIStatus.no_Data_Found;
                        CustResponse.status.message = "No Data Found";
                        CustResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    Query = "select t.loan_id, t.identity_type , t.applicanttype,t.name,t.address_type,t.house_name,t.house_name,TYPE_OF_CHANGE,t.address_line_2,t.address_line_2,t.address_line_3,t.address_line_3,t.address_line_4,t.pincode,t.postoffice,t.district_name,t.state_name,t.mobile_phone,t.document_no from CUSTOMER_UPDATION t where t.SRCHMOBILENO ='" + CustRequest.SRCHMOBILENO + "'and t.status= 1 ";
                    List<CustomerModifyProperties> list = objDbConnectionHandler.GetRecords<CustomerModifyProperties>(Query, DbConnectionHandler.SQLMode.Query, null);

                    if (list.Count > 0)
                    {

                        CustResponse.CustmList = list;
                        LoanClosureDocumentProperties1 Document = new LoanClosureDocumentProperties1();
                        Convert.ToInt32(list[0].DOCUMENT_NO);
                        Document = Get(Convert.ToInt32(list[0].DOCUMENT_NO));
                        if (Document == null)
                        {
                            list[0].ATTACHEMENT = null;
                            list[0].attachement_Ext = null;
                        }
                        else
                        {
                            list[0].ATTACHEMENT = Document.Data;
                            list[0].attachement_Ext = Document.Extension;
                        }
                        CustResponse.status.message = "Success";
                        CustResponse.Message = "Success";
                        CustResponse.status.code = APIStatus.success;
                        CustResponse.status.flag = ProcessStatus.success;
                    }



                    else
                    {
                        CustResponse.status.code = APIStatus.no_Data_Found;
                        CustResponse.status.message = "No Data Found";
                        CustResponse.status.flag = ProcessStatus.failed;
                    }
                }
                
            }
            catch (Exception ex)
            {
                CustResponse.status.flag = ProcessStatus.failed;
                CustResponse.status.code = APIStatus.exception;
                CustResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/customdfy", CustRequest.ToString(), ex.Message.ToString(), null);
            }
            return CustResponse;

        }

        #region Get Document MONGO DB

        private LoanClosureDocumentProperties1 Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            LoanClosureDocumentProperties1 loanClosureDocument = new LoanClosureDocumentProperties1();

            int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
            Docflag = 0;
            if (Docflag == 0)
            {
                loanClosureDocument = mongoDbConnectionHandler.Select<LoanClosureDocumentProperties1>("Risk_Identity_Document", "DocumentId", DocumentNo);
            }

            return loanClosureDocument;
        }

        #endregion
        public CustomerUpdateingResponce customUpdate(CustomerUpdateingRequest request)
        {
            CustomerUpdateingResponce Responce = new CustomerUpdateingResponce();
            try
            {
                string query = "";

                query = " select t.enter_by from customer_updation t where t.loan_id ='" + request.LOAN_ID + "'";
               string result= objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
               
                if (request.MODIFIED_BY == result)
                {
                    Responce.status.message = "Success";
                    Responce.message = "Maker and checker should not be same ";

                }
                else
                {
                    query = " update customer_updation t set t.modified_by ='" + request.MODIFIED_BY + "' ,t.modified_date = Sysdate,t.status='"+request.stus+"' where t.status= 1 and t.loan_id='" + request.LOAN_ID + "'";
                   int Result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);


                    if (Result > 0)
                    {
                        if (request.stus == 2)
                        {
                            Responce.status.code = APIStatus.success;
                            Responce.status.flag = ProcessStatus.success;
                            Responce.status.message = "Success";
                            Responce.message = "Approved Succesfully";
                        }
                        else
                        {
                            Responce.status.code = APIStatus.success;
                            Responce.status.flag = ProcessStatus.success;
                            Responce.status.message = "Success";
                            Responce.message = "Rejected Succesfully";
                        }
                    }



                    else
                    {
                        Responce.status.code = APIStatus.failed;
                        Responce.status.message = "failed";
                        Responce.status.flag = ProcessStatus.failed;
                    }
                }

            }
            catch (Exception ex)
            {
                Responce.status.flag = ProcessStatus.failed;
                Responce.status.code = APIStatus.exception;
                Responce.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/customUpdate", request.ToString(), ex.Message.ToString(), null);

            }
            return Responce;




        }

        public FirstCutSumparkResponse FirstCutSumpurk(FirstCutSumparkRequest request)
        {
            FirstCutSumparkResponse Response= new FirstCutSumparkResponse();
            try  
            {
                string query = string.Empty;

                 query = " select count(*) from FirstCutSumpark_Updation t where t.loan_id ='" + request.loan_id+ "'";
                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);

                if (count > 0) 
                {
                    Response.status.code = APIStatus.success;
                    Response.status.flag = ProcessStatus.success;
                    Response.status.message = "Already Feedback Marked!";
                    Response.message = "Already Feedback Marked!";
                }
                else
                {


                    query = " insert into FirstCutSumpark_Updation (loan_id,customer_id,customer_name,emp_code,emp_name,proposal_status,entered_date) values('" + request.loan_id + "','" + request.customer_id + "','" + request.customer_name + "','" + request.user_id + "','" + request.user_name + "','" + request.proposal_status + "',sysdate)";
                    int Result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);


                    if (Result > 0)
                    {
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                        Response.status.message = "Success";
                        Response.message = "Success";


                    }



                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                }

            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("ServiceDesk/FirstCutsampark", request.ToString(), ex.Message.ToString(), null);

            }
            return Response;




        }





    }
}
