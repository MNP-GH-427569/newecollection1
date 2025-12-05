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
    public class DealerManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DealerResponse GetDealerData(GeneralRequest _generalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DealerResponse dealerResponse = new DealerResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {
                string query = "select distinct( t1.DEALER_ID),t1.FIRM_ID,t1.DEALER_NAME,t1.DEALER_TYPE,t1.VAP_CATEGORY_ID,t1.ADDRESS,t1.PHONENO,t1.MOBILENO,t1.EMAILID," +
                    "t1.PANNO,t1.GST_TYPE,t1.GSTNO,t1.COUNTRY_ID,t1.STATE_ID,t1.DISTRICT_ID,t1.BANK_ID,t1.BANK_BRANCH,t1.ACCOUNT_NO,t1.GL_ACCOUNT_NO,t1.account_type_id," +
                    "t1.SUB_ACC_NO,t1.REGISTRATION_NO,t1.ACCOUNT_HOLDER_NAME,t1.PAN_HOLDER_NAME,t1.pincode,t1.ZIPCODE_ID,case t1.DEALER_TYPE when 1 then 'Dealer' else 'VAP Partner' end as DEALERTYPE," +
                    "t2.VAP_CATEGORY_NAME as VAP_CATEGORY,t3.COMMON_DATA_NAME as GSTTYPE,t4.COUNTRY_NAME,t5.STATE_NAME,t6.DISTRICT_NAME,t8.BANK_NAME,t9.BRANCH as BANKBRANCH, t9.ifsc_code," +
                    "t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE, t1.image_id from dealer_master t1 inner join dealer_product_details dp on t1.dealer_id = dp.dealer_id inner join dealer_branch_Details db on t1.dealer_id = db.dealer_id inner join " +
                    "common_master t3 on t1.GST_TYPE = t3.common_data_id inner join country_master t4 on t1.country_id = t4.country_id left outer join state_master t5 on t1.state_id = t5.state_id left outer join district_master t6 " +
                    "on t1.district_id = t6.district_id left outer join bank_master t8 on t1.bank_id = t8.bank_id left outer join bank_branch_details t9 on t1.bank_branch = t9.BANK_BRANCH_ID left outer join VAP_Category_master t2 " +
                    " on t1.VAP_CATEGORY_ID = t2.VAP_CATEGORY_ID   and t2.product_id="+ _generalRequest.PRODUCT_ID + " where t1.firm_id = " + _generalRequest.FIRM_ID + " and dp.product_id=" + _generalRequest.PRODUCT_ID + " order by t1.DEALER_NAME";

                //string query2= "select distinct(t1.DEALER_ID),t1.DEALER_NAME " +
                //     " from dealer_master t1 inner join dealer_product_details dp on t1.dealer_id = dp.dealer_id inner join dealer_branch_Details db on t1.dealer_id = db.dealer_id inner join " +
                //    " common_master t3 on t1.GST_TYPE = t3.common_data_id inner join country_master t4 on t1.country_id = t4.country_id inner join state_master t5 on t1.state_id = t5.state_id inner join district_master t6 " +
                //    " on t1.district_id = t6.district_id inner join bank_master t8 on t1.bank_id = t8.bank_id inner join bank_branch_details t9 on t1.bank_branch = t9.BANK_BRANCH_ID left outer join VAP_Category_master t2 " +
                //    " on t1.VAP_CATEGORY_ID = t2.VAP_CATEGORY_ID   and t2.product_id=" + _generalRequest.PRODUCT_ID + " where t1.firm_id = " + _generalRequest.FIRM_ID + " and dp.product_id=" + _generalRequest.PRODUCT_ID + " order by t1.DEALER_NAME";


                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 12;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<CommonMasterProperties> gstTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 15;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<CommonMasterProperties> accTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                VAPCategoryManager vAPCategoryManager = new VAPCategoryManager();
                List<VAPCategoryProperties> vapCategoryList = vAPCategoryManager.GetVAPCategoryDetails(1, _generalRequest).VAPCategoryList;

                CountryMasterManager countryMasterManager = new CountryMasterManager();
                List<CountryProperties> countryList = countryMasterManager.GetCountries(1).countryList;

                BankMasterManager bankMasterManager = new BankMasterManager();
                List<BankMasterProperties> bankList = bankMasterManager.GetBankDetails(firmRequest, 1).bankList;

                LoansManager loansManager = new LoansManager();
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<DealerProperties> dealerList = objDbConnectionHandler.GetRecords<DealerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
               // List<dealerNameProperties> dealerIdList = objDbConnectionHandler.GetRecords<dealerNameProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                if (statusList.Count() > 0)
                {
                    dealerResponse.statusList = statusList;
                    dealerResponse.vapCategoryList = vapCategoryList;
                    dealerResponse.accTypeList = accTypeList;
                    dealerResponse.countryList = countryList;
                    dealerResponse.bankList = bankList;
                    dealerResponse.accountNoList = accountList;
                    dealerResponse.dealerList = dealerList;
                    dealerResponse.gstTypeList = gstTypeList;
                    //dealerResponse.DealerIDList = dealerIdList;
                    dealerResponse.status.code = APIStatus.success;
                    dealerResponse.status.message = "Success";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerResponse.status.code = APIStatus.no_Data_Found;
                    dealerResponse.status.message = "No Data Found";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getDealerData", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        public DealerBranchResponse GetDealerBranchDtls(FirmRequest _firmRequest, int dealerID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            DealerBranchResponse dealerBranchResponse = new DealerBranchResponse();
            if (dealerID == 0)
            {
                dealerBranchResponse.status.flag = ProcessStatus.failed;
                dealerBranchResponse.status.code = APIStatus.invalidParameterValue;
                dealerBranchResponse.status.message = "invalid dealer id";
                return dealerBranchResponse;
            }
            try
            {
                string query = "select t1.BRANCH_ID,t2.BRANCH_NAME from dealer_branch_details t1,branch_master t2 where t1.Branch_ID = t2.Branch_ID and t1.DEALER_ID = " + dealerID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.BRANCH_NAME";
                List<DealerBranchProperties> dealerBranchDtls = objDbConnectionHandler.GetRecords<DealerBranchProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.product_id,t2.product_name from dealer_product_details t1,product_master t2 where t1.product_id = t2.product_id and t1.DEALER_ID = " + dealerID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.product_name";
                List<DealerProductProperties> dealerProductDtls = objDbConnectionHandler.GetRecords<DealerProductProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t1.credit_period,t1.credit_amount from dealer_credit_details t1 where t1.dealer_id = " + dealerID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " and t1.to_date is null";
                List<DealerCreditProperties> dealerCreditDtls = objDbConnectionHandler.GetRecords<DealerCreditProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.partner_name from dealer_partner_details t1 where t1.DEALER_ID = " + dealerID + " and t1.firm_id = " + _firmRequest.FIRM_ID + "";
                List<DealerPartnerProperties> dealerPartnerDtls = objDbConnectionHandler.GetRecords<DealerPartnerProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (dealerBranchDtls.Count() > 0)
                {
                    dealerBranchResponse.dealerBranchList = dealerBranchDtls;
                    dealerBranchResponse.dealerProductList = dealerProductDtls;
                    dealerBranchResponse.dealerCreditList = dealerCreditDtls;
                    dealerBranchResponse.dealerPartnerList = dealerPartnerDtls;
                    dealerBranchResponse.status.code = APIStatus.success;
                    dealerBranchResponse.status.message = "Success";
                    dealerBranchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerBranchResponse.status.code = APIStatus.no_Data_Found;
                    dealerBranchResponse.status.message = "No Data Found";
                    dealerBranchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dealerBranchResponse.status.flag = ProcessStatus.failed;
                dealerBranchResponse.status.code = APIStatus.exception;
                dealerBranchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getDealerBranchData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerBranchResponse;
        }
        public DealerResponse GetDealerDtls(GeneralRequest _generalRequest, int dealerType)
        {
            string query = "";
            objDbConnectionHandler = new DbConnectionHandler();
            DealerResponse dealerResponse = new DealerResponse();

            try
            {
                if (_generalRequest.flag == 1)
                {
                    query = "select t1.Dealer_id,t1.dealer_name from dealer_master t1,dealer_product_details t2 where t1.dealer_id = t2.dealer_id and t1.DEALER_TYPE = " + dealerType + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t2.product_id = " + _generalRequest.PRODUCT_ID + " and t1.vap_category_id=53 order by t1.dealer_name";
                }
                else
                {
                    query = "select t1.Dealer_id,t1.dealer_name from dealer_master t1,dealer_product_details t2 where t1.dealer_id = t2.dealer_id and t1.DEALER_TYPE = " + dealerType + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t2.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.dealer_name";
                }

                List<DealerProperties> dealerDtls = objDbConnectionHandler.GetRecords<DealerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dealerDtls.Count() > 0)
                {
                    dealerResponse.dealerList = dealerDtls;
                    dealerResponse.status.code = APIStatus.success;
                    dealerResponse.status.message = "Success";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerResponse.status.code = APIStatus.no_Data_Found;
                    dealerResponse.status.message = "No Data Found";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getDealerDtls", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        public AccountSearchResponse GetAllAccountList(FirmRequest _firmRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            try
            {
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(_firmRequest).accountList;

                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getAllAccountDetails", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return accountSearchResponse;
        }
        public GSTINCheckResponse VerifyGSTIN(string customerId, string GSTIN, int addressId)
        {
            GSTINCheckResponse gstinCheckResponse = new GSTINCheckResponse();
            try
            {
                int customerCount = objDbConnectionHandler.GetRecord<int>("select count(*) from customer c where c.cust_id='" + customerId + "'", DbConnectionHandler.SQLMode.Query, null);
                if (customerCount == 0)
                {
                    gstinCheckResponse.status.code = APIStatus.invalidParameterValue;
                    gstinCheckResponse.status.message = "Please provide a valid customerId";
                    gstinCheckResponse.status.flag = ProcessStatus.success;
                    return gstinCheckResponse;
                }
                int addressCount = objDbConnectionHandler.GetRecord<int>("select count(*) from customer_address where cust_id=" + customerId + " and address_id=" + addressId, DbConnectionHandler.SQLMode.Query, null);
                if (addressCount == 0)
                {
                    gstinCheckResponse.status.code = APIStatus.invalidParameterValue;
                    gstinCheckResponse.status.message = "Please provide a valid address";
                    gstinCheckResponse.status.flag = ProcessStatus.success;
                    return gstinCheckResponse;
                }
                string gstinMsg = objDbConnectionHandler.GetRecord<string>("select VerifyGSTIN('" + customerId + "','" + GSTIN.ToUpper() + "'," + addressId + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                if (Convert.ToInt32(gstinMsg.Split('^')[0]) == 0)
                {
                    gstinCheckResponse.status.code = APIStatus.validationFailed;
                    gstinCheckResponse.status.message = gstinMsg.Split('^')[1];
                    gstinCheckResponse.status.flag = ProcessStatus.success;
                }
                else if (Convert.ToInt32(gstinMsg.Split('^')[0]) == 1)
                {
                    gstinCheckResponse.status.code = APIStatus.success;
                    gstinCheckResponse.status.message = gstinMsg.Split('^')[1];
                    gstinCheckResponse.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                gstinCheckResponse.status.code = APIStatus.exception;
                gstinCheckResponse.status.message = "Internal Server Error";
                gstinCheckResponse.status.flag = ProcessStatus.success;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/VerifyGSTIN", "", ex.Message.ToString(), null);

            }
            return gstinCheckResponse;
        }
        public DealerResponse AddDealerData(DealerRequest _dealerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            int result;
            DealerResponse dealerResponse = new DealerResponse();
            GeneralDataManager generalDataManager = new GeneralDataManager();
            OracleDocManger docManger = new OracleDocManger();
            int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);

            try
            {
                //int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from dealer_master where firm_id = " + _dealerRequest.FIRM_ID + " and upper(DEALER_NAME)=upper('" + _dealerRequest.DEALER_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                //if (cnt == 0)
                //{
                    int dealer_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 13 and firm_id = 0 and branch_id = 0 and module_id = 3 and product_id=0", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 14 and firm_id = 0 and branch_id = 0 and module_id = 3 and product_id=0", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_product_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 83 and firm_id = 0 and branch_id = 0 and module_id = 3 and product_id=0", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_credit_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 84 and firm_id = 0 and branch_id = 0 and module_id = 3 and product_id=0", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_partner_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 85 and firm_id = 0 and branch_id = 0 and module_id = 3 and product_id=0", DbConnectionHandler.SQLMode.Query, null);
                    int image_id = 0;
                    //if (_dealerRequest.DEALER_IMAGE != null && _dealerRequest.DEALER_IMAGE.Length > 0)
                    //{
                    //    image_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 98 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    //}
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                    int parentaccount = 0;
                    int accno = 0;

                    if (_dealerRequest.DEALER_TYPE == 1)
                    {
                        parentaccount = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=221 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);

                        accno = objDbConnectionHandler.ExecuteScalar<int>("select nvl(max(account_no),10000)+1 account_no from subsidary_master where firm_id=1 and parent_acc =" + parentaccount + " ", DbConnectionHandler.SQLMode.Query, null);
                    }
                    else
                    {
                        parentaccount = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value from general_parameter t where t.firm_id=1 and t.parmtr_id=223 and t.module_id=0", DbConnectionHandler.SQLMode.Query, null);

                        accno = objDbConnectionHandler.ExecuteScalar<int>("select nvl(max(account_no),10000)+1 account_no from subsidary_master where firm_id=1 and parent_acc =" + parentaccount + " ", DbConnectionHandler.SQLMode.Query, null);
                    }
                    _CMD.Add("insert into subsidary_master (firm_id,branch_id,parent_acc,account_no,account_name,balance,type,status_id,sub_id) values (" + _dealerRequest.FIRM_ID + ",0," + parentaccount + "," + accno + ",substr('" + _dealerRequest.DEALER_NAME + "',0,35),0,'C',1,0)");

                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 13 and PRODUCT_ID=0 ");
                    _CMD.Add("update key_master set value = value+" + _dealerRequest.BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 14 and PRODUCT_ID=0");
                    _CMD.Add("update key_master set value = value+" + _dealerRequest.PRODUCT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 83 and PRODUCT_ID=0");
                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 84 and PRODUCT_ID=0");
                    _CMD.Add("update key_master set value = value+" + _dealerRequest.PARTNER_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 85 and PRODUCT_ID=0");

                int role_param_value= objDbConnectionHandler.ExecuteScalar<int>("select  t.parmtr_value from general_parameter t where t.parmtr_id=519 and t.product_id=43 ", DbConnectionHandler.SQLMode.Query, null);
                int role_id_cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*)  from user_role_details t,user_master u where u.user_id=t.user_id and u.emp_code='" + _dealerRequest.ENTERED_BY + "' and t.role_id="+ role_param_value +"", DbConnectionHandler.SQLMode.Query, null);
                int role_id =objDbConnectionHandler.ExecuteScalar<int>("select t.role_id  from user_role_details t,user_master u where u.user_id=t.user_id and u.emp_code='" + _dealerRequest.ENTERED_BY + "' and rownum=1 ", DbConnectionHandler.SQLMode.Query, null);
                if (role_id_cnt==0)
                {
               
                _CMD.Add("insert into dealer_master(FIRM_ID,DEALER_ID,DEALER_NAME,DEALER_TYPE,VAP_CATEGORY_ID,ADDRESS,PHONENO,MOBILENO,EMAILID,PANNO,GST_TYPE,GSTNO," +
                        "COUNTRY_ID,STATE_ID,DISTRICT_ID,BANK_ID,BANK_BRANCH,ACCOUNT_NO,GL_ACCOUNT_NO,SUB_ACC_NO,REGISTRATION_NO,STATUS_ID,ACCOUNT_TYPE_ID,ZIPCODE_ID,PINCODE,ACCOUNT_HOLDER_NAME,PAN_HOLDER_NAME,ENTERED_BY,ENTERED_DATE,Product_Id,image_id,DEALER_CODE)values(" + _dealerRequest.FIRM_ID + "," +
                        "" + dealer_id + ",upper('" + _dealerRequest.DEALER_NAME + "')," + _dealerRequest.DEALER_TYPE + "," + _dealerRequest.VAP_CATEGORY_ID + ",upper('" + _dealerRequest.ADDRESS + "'),'" + _dealerRequest.PHONENO + "'," +
                        "'" + _dealerRequest.MOBILENO + "',upper('" + _dealerRequest.EMAILID + "'),upper('" + _dealerRequest.PANNO + "')," + _dealerRequest.GST_TYPE + ",upper('" + _dealerRequest.GSTNO + "')," + _dealerRequest.COUNTRY_ID + "," + _dealerRequest.STATE_ID + "," +
                        "" + _dealerRequest.DISTRICT_ID + "," + _dealerRequest.BANK_ID + "," + _dealerRequest.BANK_BRANCH + ",'" + _dealerRequest.ACCOUNT_NO + "'," + parentaccount + "," + accno + "," +
                        "upper('" + _dealerRequest.REGISTRATION_NO + "')," + _dealerRequest.STATUS_ID + "," + _dealerRequest.ACCOUNT_TYPE_ID + "," + _dealerRequest.ZIP_CODE_ID + "," + _dealerRequest.PinCode + ",'" + _dealerRequest.ACCOUNT_HOLDER_NAME + "','" + _dealerRequest.PAN_HOLDER_NAME + "','" + _dealerRequest.ENTERED_BY + "',  sysdate," + _dealerRequest.PRODUCT_DETAILS[0].PRODUCT_ID + "," + image_id + ",'"+ _dealerRequest.DEALER_CODE+ "')");
                }
                else
                {
                    _CMD.Add("insert into dealer_master(FIRM_ID,DEALER_ID,DEALER_NAME,DEALER_TYPE,VAP_CATEGORY_ID,ADDRESS,PHONENO,MOBILENO,EMAILID,PANNO,GST_TYPE,GSTNO," +
                                           "COUNTRY_ID,STATE_ID,DISTRICT_ID,BANK_ID,BANK_BRANCH,ACCOUNT_NO,GL_ACCOUNT_NO,SUB_ACC_NO,REGISTRATION_NO,STATUS_ID,ACCOUNT_TYPE_ID,ZIPCODE_ID,PINCODE,ACCOUNT_HOLDER_NAME,PAN_HOLDER_NAME,ENTERED_BY,ENTERED_DATE,Product_Id,image_id,role_id,DEALER_CODE)values(" + _dealerRequest.FIRM_ID + "," +
                                           "" + dealer_id + ",upper('" + _dealerRequest.DEALER_NAME + "')," + _dealerRequest.DEALER_TYPE + "," + _dealerRequest.VAP_CATEGORY_ID + ",upper('" + _dealerRequest.ADDRESS + "'),'" + _dealerRequest.PHONENO + "'," +
                                           "'" + _dealerRequest.MOBILENO + "',upper('" + _dealerRequest.EMAILID + "'),upper('" + _dealerRequest.PANNO + "')," + _dealerRequest.GST_TYPE + ",upper('" + _dealerRequest.GSTNO + "')," + _dealerRequest.COUNTRY_ID + "," + _dealerRequest.STATE_ID + "," +
                                           "" + _dealerRequest.DISTRICT_ID + "," + _dealerRequest.BANK_ID + "," + _dealerRequest.BANK_BRANCH + ",'" + _dealerRequest.ACCOUNT_NO + "'," + parentaccount + "," + accno + "," +
                                           "upper('" + _dealerRequest.REGISTRATION_NO + "'),4," + _dealerRequest.ACCOUNT_TYPE_ID + "," + _dealerRequest.ZIP_CODE_ID + "," + _dealerRequest.PinCode + ",'" + _dealerRequest.ACCOUNT_HOLDER_NAME + "','" + _dealerRequest.PAN_HOLDER_NAME + "','" + _dealerRequest.ENTERED_BY + "',  sysdate," + _dealerRequest.PRODUCT_DETAILS[0].PRODUCT_ID + "," + image_id + "," + role_id + ",'" + _dealerRequest.DEALER_CODE + "')");

                }
                for (int count = 0; count <= _dealerRequest.BRANCH_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEALER_BRANCH_DETAILS(FIRM_ID,DEALER_BRANCH_ID,DEALER_ID,BRANCH_ID,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_branch_id + "," + dealer_id + "," + _dealerRequest.BRANCH_DETAILS[count].BRANCH_ID + ",'" + _dealerRequest.ENTERED_BY + "',sysdate)");
                        dealer_branch_id += 1;
                    }
                    for (int count = 0; count <= _dealerRequest.PRODUCT_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEALER_PRODUCT_DETAILS(FIRM_ID,DEALER_PRODUCT_ID,DEALER_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_product_id + "," + dealer_id + "," + _dealerRequest.PRODUCT_DETAILS[count].PRODUCT_ID + ",'" + _dealerRequest.ENTERED_BY + "',sysdate)");
                        dealer_product_id += 1;
                    }
                    for (int count = 0; count <= _dealerRequest.PARTNER_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEALER_PARTNER_DETAILS(FIRM_ID,DEALER_PARTNER_ID,DEALER_ID,PARTNER_NAME,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_partner_id + "," + dealer_id + ",'" + _dealerRequest.PARTNER_DETAILS[count].PARTNER_NAME + "','" + _dealerRequest.ENTERED_BY + "',sysdate)");
                        dealer_partner_id += 1;
                    }
                    _CMD.Add("insert into DEALER_CREDIT_DETAILS(FIRM_ID,DEALER_CREDIT_ID,DEALER_ID,CREDIT_PERIOD,CREDIT_AMOUNT,FROM_DATE,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_credit_id + "," + dealer_id + "," + _dealerRequest.CREDIT_PERIOD + "," + _dealerRequest.CREDIT_AMOUNT + ",sysdate,'" + _dealerRequest.ENTERED_BY + "',sysdate)");

                //=========================Added on 30-03-2021 for uploading documents==============================================
                try
                {
                    //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + applicationDocuments.ApplicationID, DbConnectionHandler.SQLMode.Query, null);
                    //int docSeq = objDbConnectionHandler.GetRecord<int>("select nvl(max(slno),0) from application_documents_dtl_his where application_id = " + applicationDocuments.ApplicationID, DbConnectionHandler.SQLMode.Query, null);
                   
                    List<DealerDocsProperties> DealerData = new List<DealerDocsProperties>();
                    int documentNo = int.Parse("43" + generalDataManager.GetKeyValue(1, 0, 2, 6, 43));
                    List<DealerAttachmentProperties> DocData = new List<DealerAttachmentProperties>();
                    for (int i=1;i<=_dealerRequest.DealerDataList.Count;i++)
                    {
                        _CMD.Add("insert into dealer_document_dtl(dealer_id, document_id, document_no, document_type, enter_by, enter_date, remarks, status_id )values(" + dealer_id + ","+i+","+documentNo+","+ _dealerRequest.DealerDataList[i].Document_type+ ",'"+ _dealerRequest.ENTERED_BY+ "',sysdate,'"+ _dealerRequest.DealerDataList[i].Remarks+ "',1)");
                        DealerDocsProperties attachmentList = new DealerDocsProperties();
                        attachmentList.DocumentNo = documentNo;
                        attachmentList.DealerID = dealer_id;
                        attachmentList.Extension = _dealerRequest.DealerDataList[i].Extension;
                        try
                        {
                            attachmentList.Data = Convert.FromBase64String(_dealerRequest.DealerDataList[i].Dealer_Data);
                        }
                        catch (Exception ex)
                        {
                            dealerResponse.status.code = APIStatus.invalidParameterValue;
                            dealerResponse.status.message = "Please provide a valid document format[should be base64] ";
                            dealerResponse.status.flag = ProcessStatus.success;
                            return dealerResponse;
                        }
                        DealerData.Add(attachmentList);
                        documentNo = documentNo + 1;
                    }

                    for (int k1 = 0; k1 < DealerData.Count; k1++)
                    {
                        DealerDocsProperties applicationDocumentMongo = DealerData[k1];
                        if (Docflag == 0)
                        {
                            UpdateDocuments(1, applicationDocumentMongo);
                        }
                        else
                        {
                            //req = docManger.AddApplicationDoc(applicationDocumentMongo);
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            //==================================================================================================================

                    if (_dealerRequest.DEALER_IMAGE != null && _dealerRequest.DEALER_IMAGE.Length > 0)
                    {

                        DynamicParameters dynamicParameters = new DynamicParameters();
                        string img = "dealer_image";
                        try
                        {
                            dynamicParameters.Add(img, Convert.FromBase64String(_dealerRequest.DEALER_IMAGE), DbType.Binary, ParameterDirection.Input);
                        }
                        catch (Exception ex)
                        {

                        }
                        // _CMD.Add("update key_master set value = value+1 where firm_id = 0 and branch_id = 0 and module_id = 3 and key_id = 98");
                        if (_dealerRequest.STATUS_ID == 5)
                        {
                            _CMD.Add("insert into dealer_image_mst(IMAGE_ID,DEALER_ID,image) values(" + image_id + ",'" + dealer_id + "',:" + img + ")");
                            _CMD.Add("update key_master set value = value+1 where key_id = 98 and firm_id = 0 and branch_id = 0 and module_id = 3");
                        }
                        dynamicParameterList[0] = dynamicParameters;
                    }
                    if (_dealerRequest.DEALER_IMAGE != null)
                    {
                        result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                    }
                    else
                    {
                        result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    }
                    if (result > 0)
                    {

                        dealerResponse.status.code = APIStatus.success;
                        dealerResponse.status.message = "Success";
                        dealerResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        dealerResponse.status.code = APIStatus.failed;
                        dealerResponse.status.message = "Insertion Failed";
                        dealerResponse.status.flag = ProcessStatus.failed;
                    }
                //}
                //else
                //{
                //    dealerResponse.status.code = APIStatus.alreadyExist;
                //    dealerResponse.status.message = "Dealer name already exists";
                //    dealerResponse.status.flag = ProcessStatus.failed;
                //}
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer", _dealerRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }

        private int UpdateDocuments(int transactionType, DealerDocsProperties applicationDocumentProperties)
        {
            int retval = -1;
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            try
            {
                if (transactionType == 1)
                {
                    mongoDbConnectionHandler.Insert("Dealer_Documents", applicationDocumentProperties);
                }
                else
                {
                    mongoDbConnectionHandler.Update("Dealer_Documents", applicationDocumentProperties, "DocumentNo", applicationDocumentProperties.DocumentNo);
                }
                retval = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return retval;
        }
        public DealerResponse UpdateDealerData(DealerRequest _dealerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DealerResponse dealerResponse = new DealerResponse();
            if (_dealerRequest.DEALER_ID == 0)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.invalidParameterValue;
                dealerResponse.status.message = "invalid dealer id";
                return dealerResponse;
            }
            if (_dealerRequest.MODIFIED_BY == string.Empty)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.invalidParameterValue;
                dealerResponse.status.message = "Please enter Modified By";
                return dealerResponse;
            }
            try
            {
                //int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from dealer_master where firm_id = " + _dealerRequest.FIRM_ID + "  and upper(DEALER_NAME)=upper('" + _dealerRequest.DEALER_NAME + "') and dealer_id != " + _dealerRequest.DEALER_ID + "", DbConnectionHandler.SQLMode.Query, null);
                //if (cnt == 0)
                //{
                    int dealer_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 14 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_product_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 83 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_credit_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 84 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    int dealer_partner_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 85 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    _CMD.Add("insert into dealer_master_his select * from dealer_master where dealer_id = " + _dealerRequest.DEALER_ID + " and firm_id = " + _dealerRequest.FIRM_ID + "");
                    _CMD.Add("insert into DEALER_BRANCH_DETAILS_his select * from DEALER_BRANCH_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");
                    _CMD.Add("insert into DEALER_PRODUCT_DETAILS_his select * from DEALER_PRODUCT_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");
                    _CMD.Add("insert into DEALER_PARTNER_DETAILS_his select * from DEALER_PARTNER_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");


                    _CMD.Add("update key_master set value = value+" + _dealerRequest.BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 14");
                    _CMD.Add("update key_master set value = value+" + _dealerRequest.PRODUCT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 83");
                    _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 84");
                    _CMD.Add("update key_master set value = value+" + _dealerRequest.PARTNER_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 85");


                    _CMD.Add("update dealer_master set DEALER_NAME = upper('" + _dealerRequest.DEALER_NAME + "'),DEALER_TYPE = " + _dealerRequest.DEALER_TYPE + ",VAP_CATEGORY_ID = " + _dealerRequest.VAP_CATEGORY_ID + "," +
                        "ADDRESS = upper('" + _dealerRequest.ADDRESS + "'),PHONENO= '" + _dealerRequest.PHONENO + "',MOBILENO = '" + _dealerRequest.MOBILENO + "',EMAILID = upper('" + _dealerRequest.EMAILID + "'),PANNO = upper('" + _dealerRequest.PANNO + "'),GST_TYPE = " + _dealerRequest.GST_TYPE + "," +
                        "GSTNO = upper('" + _dealerRequest.GSTNO + "'),COUNTRY_ID = " + _dealerRequest.COUNTRY_ID + ",STATE_ID = " + _dealerRequest.STATE_ID + ",DISTRICT_ID = " + _dealerRequest.DISTRICT_ID + ",BANK_ID = " + _dealerRequest.BANK_ID + "," +
                        "BANK_BRANCH = " + _dealerRequest.BANK_BRANCH + ",ACCOUNT_NO = '" + _dealerRequest.ACCOUNT_NO + "',REGISTRATION_NO = upper('" + _dealerRequest.REGISTRATION_NO + "')," +
                        "STATUS_ID = " + _dealerRequest.STATUS_ID + ",ACCOUNT_TYPE_ID = " + _dealerRequest.ACCOUNT_TYPE_ID + ",ZIPCODE_ID= " + _dealerRequest.ZIP_CODE_ID + ",PINCODE = " + _dealerRequest.PinCode + ",ACCOUNT_HOLDER_NAME = '" + _dealerRequest.ACCOUNT_HOLDER_NAME + "',PAN_HOLDER_NAME='" + _dealerRequest.PAN_HOLDER_NAME + "',MODIFIED_BY = '" + _dealerRequest.MODIFIED_BY + "'," +
                        "MODIFIED_DATE = sysdate where DEALER_ID = " + _dealerRequest.DEALER_ID + " and firm_id = " + _dealerRequest.FIRM_ID + "");

                    _CMD.Add("Delete from DEALER_BRANCH_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");
                    _CMD.Add("Delete from DEALER_PRODUCT_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");
                    _CMD.Add("Delete from DEALER_PARTNER_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");

                    for (int count = 0; count <= _dealerRequest.BRANCH_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEALER_BRANCH_DETAILS(FIRM_ID,DEALER_BRANCH_ID,DEALER_ID,BRANCH_ID,MODIFIED_BY,MODIFIED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_branch_id + "," + _dealerRequest.DEALER_ID + "," + _dealerRequest.BRANCH_DETAILS[count].BRANCH_ID + ",'" + _dealerRequest.MODIFIED_BY + "',sysdate)");
                        dealer_branch_id += 1;
                    }
                    for (int count = 0; count <= _dealerRequest.PRODUCT_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEALER_PRODUCT_DETAILS(FIRM_ID,DEALER_PRODUCT_ID,DEALER_ID,PRODUCT_ID,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_product_id + "," + _dealerRequest.DEALER_ID + "," + _dealerRequest.PRODUCT_DETAILS[count].PRODUCT_ID + ",'" + _dealerRequest.ENTERED_BY + "',sysdate)");
                        dealer_product_id += 1;
                    }
                    for (int count = 0; count <= _dealerRequest.PARTNER_DETAILS.Count() - 1; count++)
                    {
                        _CMD.Add("insert into DEALER_PARTNER_DETAILS(FIRM_ID,DEALER_PARTNER_ID,DEALER_ID,PARTNER_NAME,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_partner_id + "," + _dealerRequest.DEALER_ID + ",'" + _dealerRequest.PARTNER_DETAILS[count].PARTNER_NAME + "','" + _dealerRequest.ENTERED_BY + "',sysdate)");
                        dealer_partner_id += 1;
                    }
                    if (_dealerRequest.FLAG == 1)
                    {
                        _CMD.Add("update DEALER_CREDIT_DETAILS set TO_DATE = sysdate where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + " and to_date is null");
                        _CMD.Add("insert into DEALER_CREDIT_DETAILS(FIRM_ID,DEALER_CREDIT_ID,DEALER_ID,CREDIT_PERIOD,CREDIT_AMOUNT,FROM_DATE,ENTERED_BY,ENTERED_DATE)values(" + _dealerRequest.FIRM_ID + "," + dealer_credit_id + "," + _dealerRequest.DEALER_ID + "," + _dealerRequest.CREDIT_PERIOD + "," + _dealerRequest.CREDIT_AMOUNT + ",sysdate,'" + _dealerRequest.ENTERED_BY + "',sysdate)");
                    }
                    if (_dealerRequest.DEALER_IMAGE != null && _dealerRequest.DEALER_IMAGE.Length > 0)
                    {

                        DynamicParameters dynamicParameters = new DynamicParameters();
                        List<string> cmd = new List<string>();
                        cmd.Clear();
                        string img = "dealer_image";
                        try
                        {
                            dynamicParameters.Add(img, Convert.FromBase64String(_dealerRequest.DEALER_IMAGE), DbType.Binary, ParameterDirection.Input);
                        }
                        catch (Exception ex)
                        {

                        }
                        cmd.Add("update dealer_image_mst set image=:" + img + " where dealer_id=" + _dealerRequest.DEALER_ID + " ");
                        dynamicParameterList[0] = dynamicParameters;
                        objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                    }

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        dealerResponse.status.code = APIStatus.success;
                        dealerResponse.status.message = "Success";
                        dealerResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        dealerResponse.status.code = APIStatus.failed;
                        dealerResponse.status.message = "Insertion Failed";
                        dealerResponse.status.flag = ProcessStatus.failed;
                    }
                //}
                //else
                //{
                //    dealerResponse.status.code = APIStatus.alreadyExist;
                //    dealerResponse.status.message = "Dealer name already exists";
                //    dealerResponse.status.flag = ProcessStatus.failed;
                //}
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/UpdateDealer", _dealerRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        public DealerResponse DeleteDealerData(DealerRequest _dealerRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DealerResponse dealerResponse = new DealerResponse();
            if (_dealerRequest.DEALER_ID == 0)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.invalidParameterValue;
                dealerResponse.status.message = "invalid dealer id";
                return dealerResponse;
            }
            if (_dealerRequest.MODIFIED_BY == string.Empty)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.invalidParameterValue;
                dealerResponse.status.message = "Please enter Modified By";
                return dealerResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into dealer_master_his select * from dealer_master where dealer_id = " + _dealerRequest.DEALER_ID + " and firm_id = " + _dealerRequest.FIRM_ID + "");
                _CMD.Add("insert into DEALER_BRANCH_DETAILS_his select * from DEALER_BRANCH_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");
                _CMD.Add("insert into DEALER_PRODUCT_DETAILS_his select * from DEALER_PRODUCT_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");
                _CMD.Add("insert into DEALER_PARTNER_DETAILS_his select * from DEALER_PARTNER_DETAILS where dealer_id = " + _dealerRequest.DEALER_ID + "  and firm_id = " + _dealerRequest.FIRM_ID + "");

                _CMD.Add("update dealer_master set STATUS_ID = " + _dealerRequest.STATUS_ID + ",MODIFIED_BY = '" + _dealerRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where DEALER_ID = " + _dealerRequest.DEALER_ID + " and firm_id = " + _dealerRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    dealerResponse.status.code = APIStatus.success;
                    dealerResponse.status.message = "Success";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerResponse.status.code = APIStatus.failed;
                    dealerResponse.status.message = "Deletion Failed";
                    dealerResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/DeleteDealer", _dealerRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        // commented on 10/08/2020 for live publish , uncommented on 12/9/2020
        public InactiveDealerResponse GetInActiveDealer(GeneralRequest _generalRequest, InactiveDealerRequest objReq)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            InactiveDealerResponse dealerResponse = new InactiveDealerResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {
                string query = "select distinct( t1.DEALER_ID),t1.FIRM_ID, t1.DEALER_NAME,t1.DEALER_TYPE,t1.VAP_CATEGORY_ID,t1.ADDRESS,t1.PHONENO,t1.MOBILENO, " +
                            "t1.EMAILID,t1.PANNO,t1.GST_TYPE,t1.GSTNO,t1.COUNTRY_ID,t1.STATE_ID,t1.DISTRICT_ID,t1.BANK_ID,t1.BANK_BRANCH,t1.ACCOUNT_NO, " +
                            "t1.GL_ACCOUNT_NO,t1.account_type_id,t1.SUB_ACC_NO,t1.REGISTRATION_NO,t1.ACCOUNT_HOLDER_NAME,t1.PAN_HOLDER_NAME,t1.pincode,t1.ZIPCODE_ID, " +
                            "case t1.DEALER_TYPE when 1 then 'Dealer' else'VAP Partner' end as DEALERTYPE,t2.VAP_CATEGORY_NAME as VAP_CATEGORY,t3.COMMON_DATA_NAME as GSTTYPE, " +
                            "t4.COUNTRY_NAME,t5.STATE_NAME,t6.DISTRICT_NAME,t8.BANK_NAME,t9.BRANCH as BANKBRANCH,t1.STATUS_ID, " +
                            "case t1.status_id when 1 then 'Active' when 3 then'Active' else'InActive' end as IS_ACTIVE, " +
                            "t9.ifsc_code,t1.image_id,dd.credit_period,dd.credit_amount,t1.account_type_id from dealer_master t1 " +
                            "inner join dealer_product_details dp on t1.dealer_id = dp.dealer_id " +
                            "inner join dealer_branch_Details db on t1.dealer_id = db.dealer_id " +
                            "inner join common_master t3 on t1.GST_TYPE = t3.common_data_id " +
                            "inner join country_master t4 on t1.country_id = t4.country_id " +
                            "inner join DEALER_CREDIT_DETAILS dd on dd.dealer_id=t1.dealer_id  and dd.firm_id= t1.firm_id " +
                            "inner join state_master t5 on t1.state_id = t5.state_id " +
                            "inner join district_master t6 on t1.district_id = t6.district_id " +
                            "inner join bank_master t8 on t1.bank_id = t8.bank_id " +
                            "inner join bank_branch_details t9 on t1.bank_branch = t9.BANK_BRANCH_ID " +
                            "left outer join VAP_Category_master t2 on t1.VAP_CATEGORY_ID =t2.VAP_CATEGORY_ID " +
                            "where t1.firm_id = " + _generalRequest.FIRM_ID + " and dp.product_id =" + objReq.PRODUCT_ID + " and t1.status_id = 5 order by t1.DEALER_NAME ";  //and db.BRANCH_ID ="+objReq.Branch_ID+" 

                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 12;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<CommonMasterProperties> gstTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 15;
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<CommonMasterProperties> accTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                VAPCategoryManager vAPCategoryManager = new VAPCategoryManager();
                List<VAPCategoryProperties> vapCategoryList = vAPCategoryManager.GetVAPCategoryDetails(1, _generalRequest).VAPCategoryList;

                CountryMasterManager countryMasterManager = new CountryMasterManager();
                List<CountryProperties> countryList = countryMasterManager.GetCountries(1).countryList;

                BankMasterManager bankMasterManager = new BankMasterManager();
                List<BankMasterProperties> bankList = bankMasterManager.GetBankDetails(firmRequest, 1).bankList;

                LoansManager loansManager = new LoansManager();
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<InactivedealerProperties> dealerList = objDbConnectionHandler.GetRecords<InactivedealerProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (statusList.Count() > 0)
                {
                    dealerResponse.statusList = statusList;
                    dealerResponse.vapCategoryList = vapCategoryList;
                    dealerResponse.accTypeList = accTypeList;
                    dealerResponse.countryList = countryList;
                    dealerResponse.bankList = bankList;
                    dealerResponse.accountNoList = accountList;
                    dealerResponse.dealerList = dealerList;
                    dealerResponse.gstTypeList = gstTypeList;
                    dealerResponse.status.code = APIStatus.success;
                    dealerResponse.status.message = "Success";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerResponse.status.code = APIStatus.no_Data_Found;
                    dealerResponse.status.message = "No Data Found";
                    dealerResponse.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getInActiveDealer", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        public UpdateDealerResponse UpdateDealerStatus(UpdateDealerRequest updateRequest)
        {
            UpdateDealerResponse updateResponse = new UpdateDealerResponse();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update dealer_master set status_id = " + updateRequest.Status + " where firm_id = " + updateRequest.FIRM_ID + " and dealer_id = " + updateRequest.DEALER_ID + "and PRODUCT_ID=" + updateRequest.ProductId + " and  status_id =5 ");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    updateResponse.status.code = APIStatus.success;
                    updateResponse.status.message = "Success";
                    updateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    updateResponse.status.code = APIStatus.failed;
                    updateResponse.status.message = "Updation Failed";
                    updateResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                updateResponse.status.flag = ProcessStatus.failed;
                updateResponse.status.code = APIStatus.exception;
                updateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/UpdateDealerStatus", updateRequest.ToString(), ex.Message.ToString(), null);

            }
            return updateResponse;
        }
        public DealerImageResponse GetDealerImageDtl(int DealerId)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DealerImageResponse objResponse = new DealerImageResponse();
            string query = string.Empty;
            try
            {


                query = " select t.dealer_id,d.image_id,d.image from dealer_master t " +
                        "  left outer join dealer_image_mst d on d.dealer_id=t.dealer_id where t.dealer_id=" + DealerId + " ";
                List<DealerImageProperties> imageList = objDbConnectionHandler.GetRecords<DealerImageProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (imageList.Count > 0)
                {
                    objResponse.ImageList = imageList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "no data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getDealerImage", "", ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public DealerResponse GetDealerDataas(GeneralRequest _generalRequest, int dealer_id)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            DealerResponse dealerResponse = new DealerResponse();


            try
            {
                string query = "select t1.FIRM_ID,t1.DEALER_NAME,t1.DEALER_TYPE,t1.VAP_CATEGORY_ID,t1.ADDRESS,t1.PHONENO,t1.MOBILENO,t1.EMAILID," +
                    "t1.PANNO,t1.GST_TYPE,t1.GSTNO,t1.COUNTRY_ID,t1.STATE_ID,t1.DISTRICT_ID,t1.BANK_ID,t1.BANK_BRANCH,t1.ACCOUNT_NO,t1.GL_ACCOUNT_NO,t1.account_type_id," +
                    "t1.SUB_ACC_NO,t1.REGISTRATION_NO,t1.ACCOUNT_HOLDER_NAME,t1.PAN_HOLDER_NAME,t1.pincode,t1.ZIPCODE_ID,case t1.DEALER_TYPE when 1 then 'Dealer' else 'VAP Partner' end as DEALERTYPE," +
                    "t2.VAP_CATEGORY_NAME as VAP_CATEGORY,t3.COMMON_DATA_NAME as GSTTYPE,t4.COUNTRY_NAME,t5.STATE_NAME,t6.DISTRICT_NAME,t8.BANK_NAME,t9.BRANCH as BANKBRANCH, t9.ifsc_code," +
                    "t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE, t1.image_id from dealer_master t1  inner join " +
                    "common_master t3 on t1.GST_TYPE = t3.common_data_id inner join country_master t4 on t1.country_id = t4.country_id left outer join state_master t5 on t1.state_id = t5.state_id left outer join district_master t6 " +
                    "on t1.district_id = t6.district_id left outer join bank_master t8 on t1.bank_id = t8.bank_id left outer join bank_branch_details t9 on t1.bank_branch = t9.BANK_BRANCH_ID left outer join VAP_Category_master t2 " +
                    " on t1.VAP_CATEGORY_ID = t2.VAP_CATEGORY_ID   and t2.product_id=" + _generalRequest.PRODUCT_ID + " where  t1.dealer_id=" + dealer_id + " order by t1.DEALER_NAME";



                List<DealerProperties> dealerList = objDbConnectionHandler.GetRecords<DealerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                dealerResponse.dealerList = dealerList;
                dealerResponse.status.code = APIStatus.success;
                dealerResponse.status.message = "Success";
                dealerResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/getDealerDataas", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }

        public ApprovalDealerResponse GetApprovalDealerList(GeneralRequest _generalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            ApprovalDealerResponse dealerResponse = new ApprovalDealerResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();
            GeneralManager generalManager = new GeneralManager();

            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
            try
            {
                string query = "select distinct( t1.DEALER_ID),t1.FIRM_ID,t1.DEALER_NAME,t1.DEALER_TYPE,t1.VAP_CATEGORY_ID,t1.ADDRESS,t1.PHONENO,t1.MOBILENO,t1.EMAILID," +
                    "t1.PANNO,t1.GST_TYPE,t1.GSTNO,t1.COUNTRY_ID,t1.STATE_ID,t1.DISTRICT_ID,t1.BANK_ID,t1.BANK_BRANCH,t1.ACCOUNT_NO,t1.GL_ACCOUNT_NO,t1.account_type_id," +
                    "t1.SUB_ACC_NO,t1.REGISTRATION_NO,t1.ACCOUNT_HOLDER_NAME,t1.PAN_HOLDER_NAME,t1.pincode,t1.ZIPCODE_ID,case t1.DEALER_TYPE when 1 then 'Dealer' else 'VAP Partner' end as DEALERTYPE," +
                    "t2.VAP_CATEGORY_NAME as VAP_CATEGORY,t3.COMMON_DATA_NAME as GSTTYPE,t4.COUNTRY_NAME,t5.STATE_NAME,t6.DISTRICT_NAME,t8.BANK_NAME,t9.BRANCH as BANKBRANCH, t9.ifsc_code," +
                    "t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE, t1.image_id from dealer_master t1 inner join dealer_product_details dp on t1.dealer_id = dp.dealer_id inner join dealer_branch_Details db on t1.dealer_id = db.dealer_id inner join " +
                    "common_master t3 on t1.GST_TYPE = t3.common_data_id inner join country_master t4 on t1.country_id = t4.country_id left outer join state_master t5 on t1.state_id = t5.state_id left outer join district_master t6 " +
                    "on t1.district_id = t6.district_id left outer join bank_master t8 on t1.bank_id = t8.bank_id left outer join bank_branch_details t9 on t1.bank_branch = t9.BANK_BRANCH_ID left outer join VAP_Category_master t2 " +
                    " on t1.VAP_CATEGORY_ID = t2.VAP_CATEGORY_ID   and t2.product_id=" + _generalRequest.PRODUCT_ID + " where t1.firm_id = " + _generalRequest.FIRM_ID + " and dp.product_id=" + _generalRequest.PRODUCT_ID + "  and t1.status_id=4 order by t1.DEALER_NAME";

                string qry1 = "select t.dealer_id,t.document_no,t.document_type,t.remarks,t.status_id from dealer_document_dtl t where t.dealer_id='' and t.status_id=1";

                List<DealerProperties> dealerList = objDbConnectionHandler.GetRecords<DealerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
             if( dealerList.Count>0)
               { 
                    dealerResponse.dealerList = dealerList;
                    dealerResponse.status.code = APIStatus.success;
                    dealerResponse.status.message = "Success";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dealerResponse.status.code = APIStatus.no_Data_Found;
                    dealerResponse.status.message = "No Data Found";
                    dealerResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dealerResponse.status.flag = ProcessStatus.failed;
                dealerResponse.status.code = APIStatus.exception;
                dealerResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/GetApprovalDealerList", _generalRequest.ToString(), ex.Message.ToString(), null);

            }
            return dealerResponse;
        }
        public DealerDocResponse GetDealerAttachement(int dealerID)
        {
            DealerDocResponse response = new DealerDocResponse();
            try
            {
                string query = "select t.dealer_id,t.document_no,t.document_type,t.remarks,t.status_id from dealer_document_dtl t where t.dealer_id='' and t.status_id=1";
                List<DealerApprovalDocProperties> dealerList = objDbConnectionHandler.GetRecords<DealerApprovalDocProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dealerList.Count > 0)
                {
                    response.DataList = dealerList;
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
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = "failed";
                response.status.flag = ProcessStatus.success;
            }
            return response;
        }

        public DocumentDealerResponse getDoc(int DocumentID)
        {
            DocumentDealerResponse response = new DocumentDealerResponse();
            try
            {
                response.DealerList = Get(DocumentID);
                response.status.code = response.DealerList != null ? APIStatus.success : APIStatus.no_Data_Found;
                response.status.message = response.DealerList != null ? "Success" : "No data found";
                response.status.flag = ProcessStatus.success;
                return response;

            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/Document", "" , ex.Message.ToString(), null);

            }
            return response;
        }


        public UpdateDealerResponse DealerApproval(UpdateDealerRequest updateRequest)
        {
            UpdateDealerResponse updateResponse = new UpdateDealerResponse();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update dealer_master set status_id = " + updateRequest.Status + ",approved_by='" + updateRequest.Enter_by + "' ,approved_date=to_date(sysdate),Approval_remarks='"+updateRequest.REMARKS+"'  where firm_id = " + updateRequest.FIRM_ID + " and dealer_id = " + updateRequest.DEALER_ID + " and  status_id =4 ");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    updateResponse.status.code = APIStatus.success;
                    updateResponse.status.message = "Success";
                    updateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    updateResponse.status.code = APIStatus.failed;
                    updateResponse.status.message = "Updation Failed";
                    updateResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                updateResponse.status.flag = ProcessStatus.failed;
                updateResponse.status.code = APIStatus.exception;
                updateResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dealer/DealerApproval", updateRequest.ToString(), ex.Message.ToString(), null);

            }
            return updateResponse;
        }

        private DealerDocsProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            OracleDocManger docManger = new OracleDocManger();
            DealerDocsProperties applicationDocument = new DealerDocsProperties();
            try
            {
                int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    applicationDocument = mongoDbConnectionHandler.Select<DealerDocsProperties>("Dealer_Documents", "DocumentNo", DocumentNo);

                }
                else
                {
                    //applicationDocument = docManger.GetApplicationDocument(DocumentNo);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return applicationDocument;
        }
    }
}

