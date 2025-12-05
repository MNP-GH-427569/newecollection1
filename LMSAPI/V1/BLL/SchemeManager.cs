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
namespace LMSAPI.V1.BLL
{
    public class SchemeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();       
        public SchemeResponse GetSchemeData(GeneralRequest _generalRequest,int flag,int typeofscheme)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeResponse schemeResponse = new SchemeResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();           
            GeneralManager generalManager = new GeneralManager();            
            CommonMasterRequest commonMasterRequest = new CommonMasterRequest();  
            List<AssetCategoryProperties> rest_asset_cat_List = new List<AssetCategoryProperties>();
            List<CommonMasterProperties> empTypeList = new List<CommonMasterProperties>();
            List<EmployerMasterProperties> employerList = new List<EmployerMasterProperties>();
            List<BranchMasterProperties> branchList = new List<BranchMasterProperties>();
            List<PolicyProperties> policyList = new List<PolicyProperties>();
            List<CommonMasterProperties> typeofSchemeList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> schemeTypeList = new List<CommonMasterProperties>();
            List<CommonMasterProperties> genderList = new List<CommonMasterProperties>();
            try
            {
                
                AssetCategoryManager assetCategoryManager = new AssetCategoryManager();
               
                rest_asset_cat_List = assetCategoryManager.GetAssetCategoryData(_generalRequest, 1).assetcatList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest.COMMON_DATA_TYPE_ID = 59;
                empTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest.COMMON_DATA_TYPE_ID = 49;
                schemeTypeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest.COMMON_DATA_TYPE_ID = 117;
                typeofSchemeList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.FIRM_ID = _generalRequest.FIRM_ID;
                commonMasterRequest.COMMON_DATA_TYPE_ID = 105;
                genderList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                string emplQuery = "select - 1 as EMPLOYER_ID,'All' as EMPLOYER_NAME from dual union all select EMPLOYER_ID,EMPLOYER_NAME from employer_master where (status_id = 1 or status_id = 3) and firm_ID = " + _generalRequest.FIRM_ID + " and EMPLOYER_ID != 0 order by EMPLOYER_NAME";
                employerList = objDbConnectionHandler.GetRecords<EmployerMasterProperties>(emplQuery, DbConnectionHandler.SQLMode.Query, null);

                BranchMasterManager branchMasterManager = new BranchMasterManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                branchList = branchMasterManager.GetBranches(firmRequest,1,0 ).branchList;

                PolicyManager policyManager = new PolicyManager();
                policyList = policyManager.GetPolicies(_generalRequest, 1).policyList;
                string query = string.Empty;

                if (flag == 1)
                   query = "select t1.SCHEME_ID,t1.scheme_type,t1.SCHEME_CODE,t1.SCHEME_NAME,t1.SCHEME_DESC,t1.PRODUCT_ID,t1.START_DATE,t1.END_DATE,t1.MIN_NO_OF_GUARANTORS,t1.MIN_INT_PER,t1.MAX_INT_PER,t1.MIN_IRR,t1.MAX_IRR,t1.MIN_CIRR,t1.MAX_CIRR,t1.GENDER,t1.INTEREST_COLLECTION_METHOD,t1.TYPE_OF_SCHEME,t1.ELIGIBILE_PER," +
                   "t1.Scheme_Loan_Type,t1.WITHOUT_INCOME_PROOF,t1.IS_COAPPLICANT_ALLOWED,t1.IS_CREDIT_SHIELD_CHARGE,t1.IS_TDS_APPLICABLE,t1.IS_LOAN_SPLITABLE,t1.LOAN_SPLIT_PER1,t1.LOAN_SPLIT_PER2,t1.OUTSTANDING_PER,t1.MIN_INTEREST,t1.MIN_LOCK_IN_PERIOD,t1.MIN_INTEREST_TYPE,t1.MIN_LOCK_IN_PERIOD_TYPE,t1.STATUS_ID, t1.Lady_Guarantor,t1.Outside_Guarantor,T1.IS_GUARANTOR,t1.min_curr_exp MinCurrExp,t1.min_tot_exp MinTotExp, t1.PRIORITY_SCHEME PriorityScheme" +
                   " from scheme_master t1 where (t1.status_id = 1 or t1.status_id = 3) and t1.type_of_scheme = " + typeofscheme + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + " order by t1.scheme_name";
                else
                    query = "select t1.SCHEME_ID,t1.scheme_type,t1.SCHEME_CODE,t1.SCHEME_NAME,t1.SCHEME_DESC,t1.PRODUCT_ID,t1.START_DATE,t1.END_DATE,t1.MIN_NO_OF_GUARANTORS,t1.MIN_INT_PER,t1.MAX_INT_PER,t1.MIN_IRR,t1.MAX_IRR,t1.MIN_CIRR,t1.MAX_CIRR,t1.GENDER,t1.INTEREST_COLLECTION_METHOD,t1.TYPE_OF_SCHEME,t1.ELIGIBILE_PER," +
                    "t1.Scheme_Loan_Type,t1.WITHOUT_INCOME_PROOF,t1.IS_COAPPLICANT_ALLOWED,t1.IS_CREDIT_SHIELD_CHARGE,t1.IS_TDS_APPLICABLE,t1.IS_LOAN_SPLITABLE,t1.LOAN_SPLIT_PER1,t1.LOAN_SPLIT_PER2,t1.OUTSTANDING_PER,t1.MIN_INTEREST,t1.MIN_LOCK_IN_PERIOD,t1.MIN_INTEREST_TYPE,t1.MIN_LOCK_IN_PERIOD_TYPE,t1.STATUS_ID, t1.Lady_Guarantor,t1.Outside_Guarantor,T1.IS_GUARANTOR,t1.min_curr_exp MinCurrExp,t1.min_tot_exp MinTotExp, t1.PRIORITY_SCHEME PriorityScheme," +
                    "case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from scheme_master t1 where t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID  + " order by t1.scheme_name";
                List<SchemeProperties> schemeList = objDbConnectionHandler.GetRecords<SchemeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                
                List<ProductMasterProperties> productList = productMasterManager.GetProducts(1, firmRequest).productList; 

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;             
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                if (productList.Count() > 0)
                {
                    //schemeResponse.schemeAssetCatList = asset_cat_List;
                    schemeResponse.schemeRestAssetCatList = rest_asset_cat_List;
                    schemeResponse.schemeBranchList = branchList;
                    schemeResponse.productList = productList;
                    schemeResponse.statusList = statusList;
                    schemeResponse.schemeEmployerList = employerList;
                    schemeResponse.schemeEmpTypeList = empTypeList;
                    schemeResponse.schemePolicyList = policyList;
                    schemeResponse.schemeTypeList = schemeTypeList;
                    schemeResponse.typeofSchemeList = typeofSchemeList;
                    schemeResponse.genderList = genderList;
                    schemeResponse.schemeList = schemeList;
                    schemeResponse.status.code = APIStatus.success;
                    schemeResponse.status.message = "Success";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeResponse.status.code = APIStatus.no_Data_Found;
                    schemeResponse.status.message = "No Data Found";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/getSchemeData", _generalRequest.ToString(), ex.Message, null);
            }
            return schemeResponse;
        }
        public SchemeDetailsResponse GetSchemeDetails(FirmRequest _firmRequest,int schemeID, int occupationId)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeDetailsResponse schemeResponse = new SchemeDetailsResponse();          
            try
            {

              
                string query = "select t1.branch_id,case t1.branch_id when -1 then 'All' else t2.branch_name end as branch_name from scheme_branch_Details t1 left outer join branch_master t2 on t1.branch_id = t2.branch_id where t1.scheme_id = " + schemeID + "";
                List<SchemeBranchDetailsProperties> schemeBranchList = objDbConnectionHandler.GetRecords<SchemeBranchDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select distinct t1.ASSET_CATEGORY_ID, t1.MIN_AMT,t1.MAX_AMT, t1.MAX_LTV_PER,  t1.MIN_TENURE,   t1.MIN_TENURE_TYPE, t1.MAX_TENURE, t1.MAX_TENURE_TYPE, t1.INST_NO,   case t1.ASSET_CATEGORY_ID" +
                " when - 1 then  t3.ASSET_CATEGORY_ID else  t1.ASSET_CATEGORY_ID end as ASSET_CATEGORY_ID, case t1.ASSET_CATEGORY_ID   when - 1 then t3.ASSET_CATEGORY_NAME else  t2.ASSET_CATEGORY_NAME  end as ASSET_CATEGORY_NAME" +
                " from scheme_asset_details t1 left outer join asset_category t2 on t1.asset_category_id =  t2.asset_category_id,  (select d.ASSET_CATEGORY_ID, d.ASSET_CATEGORY_NAME  from asset_category d    where d.status_id in (1, 3) and  d.product_id="+ _firmRequest.ProductID+ " ) t3  where t1.scheme_id = " + schemeID + "";
                //query = "select t1.ASSET_CATEGORY_ID,t1.MIN_AMT,t1.MAX_AMT,t1.MAX_LTV_PER,t1.MIN_TENURE,t1.MIN_TENURE_TYPE,t1.MAX_TENURE,t1.MAX_TENURE_TYPE,t1.INST_NO,case t1.ASSET_CATEGORY_ID when -1 then 'All' else t2.ASSET_CATEGORY_NAME end as ASSET_CATEGORY_NAME " +
                //    "from scheme_asset_details t1 left outer join asset_category t2 on t1.asset_category_id = t2.asset_category_id where t1.scheme_id = " + schemeID + "";
                List<SchemeAsstCatProperties> schemeAssetList = objDbConnectionHandler.GetRecords<SchemeAsstCatProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = " select distinct t4.occupation_id ,   t4.min_loan_amount , t4.max_loan_amount , case t6.without_income_proof  when 0 then  t4.ltv_per_with_inc_proof  when 1 then    t4.ltv_per_without_inc_proof   end as MAX_LTV_PER,     t4.min_tenure,  0 MIN_TENURE_TYPE,   t4.max_tenure, 0 MAX_TENURE_TYPE,   0 INST_NO,   t4.occupation_id " +
                    " from scheme_master t6,scheme_ltv_occupation t4 where t4.scheme_id = "+ schemeID + " and t4.scheme_id = t6.scheme_id and t4.occupation_id=" + occupationId+ "";

                List<SchemeOccupationProperties> schemeOccuList = objDbConnectionHandler.GetRecords<SchemeOccupationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.CHARGE_ID,t1.MIN_AMT,t1.MAX_AMT,t1.AMOUNT_PER,case t1.CHARGE_ID when -1 then 'All' else t2.charge_description end as charge_description, case t1.is_direct when 1 then 'Direct' when 2 then 'Indirect' when 3 then 'All' end as is_direct " +
                  "from scheme_charges_details t1 left outer join charge_master t2 on t1.CHARGE_ID = t2.charge_id where t1.scheme_id = " + schemeID + "";
                List<SchemeChargeProperties> schemeChargesList = objDbConnectionHandler.GetRecords<SchemeChargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                //query = "select t1.CHARGE_ID,t1.MIN_AMT,t1.MAX_AMT,t1.AMOUNT_PER,case t1.CHARGE_ID when -1 left outer join occupation_master t5 on t4.OCCUPATION_ID =    t5.occupation_id,(select p.occupation_id,  p.occupation   from occupation_master p  where p.status_id in (1, 3)  ) t3 'All' else t2.charge_description end as charge_description," +
                //    " case t1.is_direct when 1 then 'Direct' when 2 then 'Indirect' when 3 then 'All' end as is_direct " +
                //    "from scheme_charges_details t1 left outer join charge_master t2 on t1.CHARGE_ID = t2.charge_id where t1.scheme_id = " + schemeID + "";
                //List<SchemeChargeProperties> schemeChargesList = objDbConnectionHandler.GetRecords<SchemeChargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t1.EMPLOYER_ID,case t1.EMPLOYER_ID when -1 then 'All' else t2.EMPLOYER_NAME end as EMPLOYER_NAME from scheme_employer_details t1 left outer join employer_master t2 on t1.EMPLOYER_ID = t2.EMPLOYER_ID where t1.scheme_id = " + schemeID + "";
                List<SchemeEmployerProperties> schemeEmployerList = objDbConnectionHandler.GetRecords<SchemeEmployerProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.employment_type,t2.description as Emp_TYPE,t1.minimum_age,t1.maximum_age,t2.common_data_name as emptype from scheme_employment_Details t1,common_master t2 where t1.employment_type = t2.common_data_id and t1.scheme_id = " + schemeID + " and t2.common_datatype_id =59";
                List<SchemeEmployementProperties> schemeEmploymentList = objDbConnectionHandler.GetRecords<SchemeEmployementProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t1.ASSET_CATEGORY_ID,t2.ASSET_CATEGORY_NAME as ASSET_CATEGORY_NAME " +
                   "from scheme_rest_asset_cat_details t1,asset_category t2 where t1.asset_category_id = t2.asset_category_id and t1.scheme_id = " + schemeID + "";
                List<AssetCategoryProperties> schemeRestrAssetList = objDbConnectionHandler.GetRecords<AssetCategoryProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t1.policy_id,t2.policy_type as policy_name,t1.is_override " +
                  "from scheme_policy_details t1,policy_mst t2 where t1.policy_id = t2.policy_id and t1.scheme_id = " + schemeID + "";
                List<PolicyProperties> schemePolicyList = objDbConnectionHandler.GetRecords<PolicyProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select OVERDUE_ID,GRACE_PERIOD,FIXED_AMOUNT,FIXED_AMOUNT_TYPE,FIXED_OD_PER,FIXED_OD_PER_TYPE,AMOUNT_FROM,AMOUNT_TO,SLAB_OVERDUE_ID,SLAB_FIXED_AMOUNT," +
                    "SLAB_FIXED_AMOUNT_TYPE,SLAB_FIXED_OD_PER,SLAB_FIXED_OD_PER_TYPE,ROI_OVERDUE from scheme_overdue_details where scheme_id = " + schemeID + "";
                List<SchemeOverdueProperties> schemeOVerDueList = objDbConnectionHandler.GetRecords<SchemeOverdueProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                query = "select t1.OUTSTANDING_PER,t1.MIN_INTEREST,t1.MIN_LOCK_IN_PERIOD,t1.MIN_INTEREST_TYPE,t1.MIN_LOCK_IN_PERIOD_TYPE,t1.OUTSTANDING_PER_FROM,t1.OUTSTANDING_PER_TO " +
                   "from scheme_preclosure_details t1 where t1.scheme_id = " + schemeID + "";
                List<SchemePreClosureProperties> schemePreClosureList = objDbConnectionHandler.GetRecords<SchemePreClosureProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t1.GRACE_PERIOD,t1.CHEQUE_BOUNCE_CHARGE,t1.RETRUN_NO_FROM,t1.RETURN_NO_TO " +
                   "from scheme_cheque_bounce_Details t1 where t1.scheme_id = " + schemeID + "";
                List<SchemeChqBounceDtlProperties> schemeChqBounceList = objDbConnectionHandler.GetRecords<SchemeChqBounceDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t1.OUTSTANDING_PER,t1.MIN_INTEREST,t1.MIN_LOCK_IN_PERIOD,t1.MIN_INTEREST_TYPE,t1.MIN_LOCK_IN_PERIOD_TYPE,t1.OUTSTANDING_PER_FROM,t1.OUTSTANDING_PER_TO " +
                  "from SCHEME_PRE_PART_PAYMT_DETAILS t1 where t1.scheme_id = " + schemeID + "";
                List<SchemePrePartPaymentProperties> schemePrePartPymntList = objDbConnectionHandler.GetRecords<SchemePrePartPaymentProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                query = "select t1.VERIFICATION_TYPE_ID,t2.VERIFICATION_TYPE  from SCHEME_VERIFICATION_DETAILS t1,VERIFICATION_TYPE_MASTER t2 where t1.VERIFICATION_TYPE_ID = t2.VERIFICATION_TYPE_ID and t1.scheme_id = " + schemeID + "";
                List<SchemeVerificationDetailsProperties> schemeVerificationList = objDbConnectionHandler.GetRecords<SchemeVerificationDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                if (schemeBranchList.Count() > 0 || schemeAssetList.Count() > 0 || schemeChargesList.Count() > 0 || schemeEmployerList.Count() > 0 || schemeEmploymentList.Count() > 0)
                {
                    schemeResponse.schemePreClosureList = schemePreClosureList;
                    schemeResponse.schemePrePartPymtList = schemePrePartPymntList;
                    schemeResponse.schemeAssetList = schemeAssetList;
                    schemeResponse.schemeRestrAssetList = schemeRestrAssetList;
                    schemeResponse.schemeBranchList = schemeBranchList;
                    schemeResponse.schemeChargesList = schemeChargesList;
                    schemeResponse.schemeEmployerList = schemeEmployerList;
                    schemeResponse.schemeEmploymentList = schemeEmploymentList;
                    schemeResponse.schemePolicyList = schemePolicyList;
                    schemeResponse.schemeOverdueList = schemeOVerDueList;
                    schemeResponse.schemeChqBounceDtlList = schemeChqBounceList;
                    schemeResponse.schemeVerificationList = schemeVerificationList;
                    schemeResponse.schemeOccupationList = schemeOccuList;
                    schemeResponse.status.code = APIStatus.success;
                    schemeResponse.status.message = "Success";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeResponse.status.code = APIStatus.no_Data_Found;
                    schemeResponse.status.message = "No Data Found";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/getSchemeDetails", _firmRequest.ToString(), ex.Message, null);
            }
            return schemeResponse;
        }







        public SchemeDetailsResponse GetSchemeEmployementList(FirmRequest _firmRequest, int schemeID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeDetailsResponse schemeResponse = new SchemeDetailsResponse();
            try
            {

                string query = "";
                query = "select distinct case t1.EMPLOYER_ID when -1 then t3.employer_id else t1.employer_id end EMPLOYER_ID,case t1.EMPLOYER_ID when -1 then t3.employer_name else t2.EMPLOYER_NAME end as EMPLOYER_NAME from scheme_employer_details t1 left outer join employer_master t2 on t1.employer_id = t2.EMPLOYER_ID, (select d.employer_id, d.employer_name from employer_master d where d.status_id in (1,3)) t3 where t1.scheme_id ="+schemeID;
                List<SchemeEmployerProperties> schemeEmployementList = objDbConnectionHandler.GetRecords<SchemeEmployerProperties>(query, DbConnectionHandler.SQLMode.Query, null);

            
                if (schemeEmployementList.Count() > 0)
                {
               
                    schemeResponse.schemeEmployerList = schemeEmployementList;
                   
                    schemeResponse.status.code = APIStatus.success;
                    schemeResponse.status.message = "Success";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeResponse.status.code = APIStatus.no_Data_Found;
                    schemeResponse.status.message = "No Data Found";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/getSchemeEmployement", _firmRequest.ToString(), ex.Message, null);
            }
            return schemeResponse;
        }






        public SchemeDataResponse GetSchemeDataDetails(SchemeDataRequest _schemeDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeDataResponse schemeDataResponse = new SchemeDataResponse();
            try
            {
                int branchID = objDbConnectionHandler.ExecuteScalar<int>("select branch_id from application_dtl where application_id =  " + _schemeDataRequest.ApplicationId + "", DbConnectionHandler.SQLMode.Query, null);





                string query = "select distinct t1.SCHEME_ID,t1.SCHEME_NAME,t1.MIN_INT_PER,t1.MAX_INT_PER,t1.IS_COAPPLICANT_ALLOWED,t1.MIN_NO_OF_GUARANTORS,t2.MIN_TENURE,t2.MAX_TENURE,t2.MIN_AMT,t2.MAX_AMT,t1.lady_guarantor,t1.outstanding_per,t7.amount_per,nvl(t1.min_curr_exp,0)MinCurrExp,nvl(t1.min_tot_exp,0)MinTotExp " +
                    "from scheme_master t1,scheme_asset_details t2, scheme_employment_details t3,scheme_branch_details t4, scheme_employer_details t5,common_master t6 , scheme_charges_details    t7 where t1.scheme_id = t2.scheme_id " +
                    "and t1.scheme_id = t3.scheme_id and t1.scheme_id = t4.scheme_id and t1.scheme_id = t5.scheme_id   and t1.scheme_id=t7.scheme_id  and t6.common_data_id = t3.employment_type and t6.common_datatype_id = 59 and t2.ASSET_CATEGORY_ID in   (select * from table(getObject(3," + _schemeDataRequest.ASSET_CATEGORY + ")))  and " +
                    "t6.common_data_name in (select * from table(getObject(4," + _schemeDataRequest.EMPLOYMENT_TYPE + "))) and t4.branch_id in (select * from table(getObject(1," + branchID + ")))  and t5.EMPLOYER_ID in (select * from table(getObject(2," + _schemeDataRequest.EMPLOYER_ID + "))) and  " +
                    "t3.minimum_age <= " + _schemeDataRequest.AGE + "  and t3.maximum_age >= " + _schemeDataRequest.AGE + " and t1.gender in ('A','" + _schemeDataRequest.GENDER + "') and (t1.status_id = 1 or t1.status_id = 3) and t1.start_Date <= to_date('" + DateTime.Now.ToShortDateString() + "','MM-dd-yyyy') and (t1.end_date is null or t1.end_date >= to_date('" + DateTime.Now.ToShortDateString() + "', 'MM-dd-yyyy')) " +
                    " and t2.ASSET_CATEGORY_ID not in (select asset_category_id from scheme_rest_asset_cat_details t3 where t3.scheme_id = t1.scheme_id) and scheme_type=" + _schemeDataRequest.SCHEME_TYPE + " and t1.type_of_scheme = " + _schemeDataRequest.TYPE_OF_SCHEME + " and t1.product_id = " + _schemeDataRequest.ProductId + "";
                List<SchemeDataProperties> schemeDataList = objDbConnectionHandler.GetRecords<SchemeDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);



                if (schemeDataList.Count() > 0)
                {
                    schemeDataResponse.schemeDataList = schemeDataList;
                    schemeDataResponse.status.code = APIStatus.success;
                    schemeDataResponse.status.message = "Success";
                    schemeDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeDataResponse.status.code = APIStatus.no_Data_Found;
                    schemeDataResponse.status.message = "No Data Found";
                    schemeDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeDataResponse.status.flag = ProcessStatus.failed;
                schemeDataResponse.status.code = APIStatus.exception;
                schemeDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/getSchemeDataDetails", _schemeDataRequest.ToString(), ex.Message, null);
            }
            return schemeDataResponse;
        }
        //public SchemeDataResponse GetSchemeDataDetails(SchemeDataRequest _schemeDataRequest)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();

        //    SchemeDataResponse schemeDataResponse = new SchemeDataResponse();
        //    try
        //    {
        //        string query = "select distinct t1.SCHEME_ID,t1.SCHEME_NAME,t1.MIN_INT_PER,t1.MAX_INT_PER,t1.IS_COAPPLICANT_ALLOWED,t1.MIN_NO_OF_GUARANTORS,t2.MIN_TENURE,t2.MAX_TENURE,t2.MIN_AMT,t2.MAX_AMT,t1.lady_guarantor,t1.outstanding_per,t7.amount_per,nvl(t1.min_curr_exp,0)MinCurrExp,nvl(t1.min_tot_exp,0)MinTotExp " +
        //            "from scheme_master t1,scheme_asset_details t2, scheme_employment_details t3,scheme_branch_details t4, scheme_employer_details t5,common_master t6 , scheme_charges_details    t7 where t1.scheme_id = t2.scheme_id " +
        //            "and t1.scheme_id = t3.scheme_id and t1.scheme_id = t4.scheme_id and t1.scheme_id = t5.scheme_id   and t1.scheme_id=t7.scheme_id  and t6.common_data_id = t3.employment_type and t6.common_datatype_id = 59 and t2.ASSET_CATEGORY_ID in   (select * from table(getObject(3," + _schemeDataRequest.ASSET_CATEGORY + ")))  and " +
        //            "t6.common_data_name in (select * from table(getObject(4," + _schemeDataRequest.EMPLOYMENT_TYPE + "))) and t4.branch_id in (select * from table(getObject(1," + _schemeDataRequest.BRANCH_ID + ")))  and t5.EMPLOYER_ID in (select * from table(getObject(2," + _schemeDataRequest.EMPLOYER_ID + "))) and  " +
        //            "t3.minimum_age <= " + _schemeDataRequest.AGE + "  and t3.maximum_age >= " + _schemeDataRequest.AGE + " and t1.gender in ('A','" + _schemeDataRequest.GENDER + "') and (t1.status_id = 1 or t1.status_id = 3) and t1.start_Date <= to_date('" + DateTime.Now.ToShortDateString() + "','MM-dd-yyyy') and (t1.end_date is null or t1.end_date >= to_date('" + DateTime.Now.ToShortDateString() + "', 'MM-dd-yyyy')) " +
        //            " and t2.ASSET_CATEGORY_ID not in (select asset_category_id from scheme_rest_asset_cat_details t3 where t3.scheme_id = t1.scheme_id) and scheme_type=" + _schemeDataRequest.SCHEME_TYPE + " and t1.type_of_scheme = " + _schemeDataRequest.TYPE_OF_SCHEME + "and t1.product_id=" + _schemeDataRequest.ProductId + "";
        //        List<SchemeDataProperties> schemeDataList = objDbConnectionHandler.GetRecords<SchemeDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);



        //        if (schemeDataList.Count() > 0)
        //        {
        //            schemeDataResponse.schemeDataList = schemeDataList;
        //            schemeDataResponse.status.code = APIStatus.success;
        //            schemeDataResponse.status.message = "Success";
        //            schemeDataResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            schemeDataResponse.status.code = APIStatus.no_Data_Found;
        //            schemeDataResponse.status.message = "No Data Found";
        //            schemeDataResponse.status.flag = ProcessStatus.success;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        schemeDataResponse.status.flag = ProcessStatus.failed;
        //        schemeDataResponse.status.code = APIStatus.exception;
        //        schemeDataResponse.status.message = ex.Message;
        //    }
        //    return schemeDataResponse;
        //}
        public SchemeDataResponse GetSchemePolicyDetails(SchemePolicyRequest _schemePolicyRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeDataResponse schemeDataResponse = new SchemeDataResponse();
            try
            {
                string query = string.Empty;
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from scheme_ltv_occupation where OCCUPATION_ID =  " + _schemePolicyRequest.OCCUPATION_TYPE + " and scheme_id = " + _schemePolicyRequest.SCHEME_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    query = "select t1.min_interest,t1.max_interest,t1.MAX_LTV_PER,t1.MAX_TENURE,t1.MIN_TENURE,t1.MIN_LOAN_AMOUNT,t1.MAX_LOAN_AMOUNT " +
                    "from scheme_ltv_occupation t1,scheme_master t2 where t1.scheme_id = t2.scheme_id and t1.scheme_id = " + _schemePolicyRequest.SCHEME_ID + " and (t2.status_id = 1 or t2.status_id = 3) and t1.IS_NEGATIVE_AREA = " + _schemePolicyRequest.NEGATIVE_AREA + " and ";
                    if (_schemePolicyRequest.OCCUPATION_TYPE != 0)
                        query = query + "t1.OCCUPATION_ID = " + _schemePolicyRequest.OCCUPATION_TYPE + "";

                    if (_schemePolicyRequest.AGE != 0)
                        query = query + " and t1.MIN_AGE <= " + _schemePolicyRequest.AGE + "";

                    if (_schemePolicyRequest.EXPERIENCE != 0)
                        query = query + " and t1.MIN_CURRENT_EXP <= " + _schemePolicyRequest.EXPERIENCE + "";
                    if (_schemePolicyRequest.TOT_EXPERIENCE != 0)
                        query = query + " and t1.MIN_TOTAL_EXP <= " + _schemePolicyRequest.TOT_EXPERIENCE + "";
                    if (_schemePolicyRequest.RESIDENTIAL_STATUS != 0)
                        query = query + " and t1.RESIDENTIAL_TYPE = " + _schemePolicyRequest.RESIDENTIAL_STATUS + "";
                    if (_schemePolicyRequest.ASSET_CATEGORY != 0)
                        query = query + " and t1.ASSET_CATEGORY_ID in(-1," + _schemePolicyRequest.ASSET_CATEGORY + ")";
                    if (_schemePolicyRequest.NET_INCOME != 0)
                        query = query + " and t1.NET_INCOME <= " + _schemePolicyRequest.NET_INCOME + "";
                }
                else
                {
                    query = "select t1.MIN_INT_PER as MIN_INTEREST,t1.MAX_INT_PER as MAX_INTEREST,t2.MAX_LTV_PER as MAX_LTV_PER,t2.max_tenure,t2.min_tenure,t2.MIN_AMT as MIN_LOAN_AMOUNT,t2.max_amt as MAX_LOAN_AMOUNT from scheme_master t1, scheme_asset_details t2 " +
                        "where t1.scheme_id = t2.scheme_id and t1.scheme_id = " + _schemePolicyRequest.SCHEME_ID + " and (t1.status_id = 1 or t1.status_id = 3) and t2.ASSET_CATEGORY_ID in(-1, " + _schemePolicyRequest.ASSET_CATEGORY + ")";
                }
                List<SchemePolicyDataProperties> schemePolicyDataList = objDbConnectionHandler.GetRecords<SchemePolicyDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                string chgquery = "select t1.MIN_AMT,t1.MAX_AMT,t1.AMOUNT_PER,t1.CHARGE_ID,t2.CHARGE_DESCRIPTION " +
                   "from scheme_charges_details t1,charge_master t2 where t1.charge_id = t2.charge_id and t1.scheme_id = " + _schemePolicyRequest.SCHEME_ID + "";
                List<SchemeChargeProperties> schemeChargesList = objDbConnectionHandler.GetRecords<SchemeChargeProperties>(chgquery, DbConnectionHandler.SQLMode.Query, null);


                if (schemePolicyDataList.Count() > 0)
                {
                    schemeDataResponse.schemePolicyDataList = schemePolicyDataList;
                    schemeDataResponse.schemeChargesList = schemeChargesList;
                    schemeDataResponse.status.code = APIStatus.success;
                    schemeDataResponse.status.message = "Success";
                    schemeDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeDataResponse.status.code = APIStatus.no_Data_Found;
                    schemeDataResponse.status.message = "No Data Found";
                    schemeDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeDataResponse.status.flag = ProcessStatus.failed;
                schemeDataResponse.status.code = APIStatus.exception;
                schemeDataResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/getSchemePolicyDetails", _schemePolicyRequest.ToString(), ex.Message, null);
            }
            return schemeDataResponse;
        }       
        public SchemeResponse AddSchemes(SchemeRequest _schemeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            SchemeResponse schemeResponse = new SchemeResponse();
            if (_schemeRequest.SCHEME_BRANCH_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter branch details";
                return schemeResponse;
            }
            int cnttt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from product_master where firm_id = "+ _schemeRequest.FIRM_ID +" and product_id = "+ _schemeRequest.PRODUCT_ID + " and security_type_id=1", DbConnectionHandler.SQLMode.Query, null);
            if (_schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() == 0 && cnttt>0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter asset details";
                return schemeResponse;
            }
            if (_schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter employer details";
                return schemeResponse;
            }
            if (_schemeRequest.SCHEME_EMPLOYMENT_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter employment details";
                return schemeResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from scheme_master where firm_id = " + _schemeRequest.FIRM_ID + " and product_id = " + _schemeRequest.PRODUCT_ID + " and upper(scheme_name)=upper('" + _schemeRequest.SCHEME_NAME + "')", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from scheme_master where firm_id = " + _schemeRequest.FIRM_ID + " and product_id = " + _schemeRequest.PRODUCT_ID + " and upper(scheme_code)=upper('" + _schemeRequest.SCHEME_CODE + "')", DbConnectionHandler.SQLMode.Query, null);
                    if (cnt == 0)
                    {
                        string startDate = _schemeRequest.START_DATE.HasValue ? _schemeRequest.START_DATE.Value.ToString("dd/MM/yyyy") : "";
                        string enddate = _schemeRequest.END_DATE.HasValue ? _schemeRequest.END_DATE.Value.ToString("dd/MM/yyyy") : "01/01/3000";
                        int scheme_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 25 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 26 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_rest_asset_cat_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 27 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_charge_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 28 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_asset_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 29 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_employer_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 30 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_policy_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 31 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_employment_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 32 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_overdue_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 33 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_preclosure_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 56 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_prepartpymt_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 57 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_chq_bounce_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 63 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_verification_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 86 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);

                        List<string> _CMD = new List<string>();
                        _CMD.Clear();

                        _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 25"); 
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 26");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_REST_ASSET_CAT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 27 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_CHARGE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 28 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 29");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=30 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_POLICY_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=31 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=32 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_OVERDUE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=33");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_PRECLOSURE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=56");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=57");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=63");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_VERIFICATION_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=86 ");
                        _CMD.Add("insert into scheme_master(FIRM_ID,SCHEME_ID,SCHEME_TYPE,SCHEME_CODE,SCHEME_NAME,SCHEME_DESC,PRODUCT_ID,START_DATE,END_DATE,MIN_NO_OF_GUARANTORS,MIN_INT_PER,MAX_INT_PER,MIN_IRR," +
                            "MAX_IRR,MIN_CIRR,MAX_CIRR,GENDER,INTEREST_COLLECTION_METHOD,SCHEME_LOAN_TYPE,WITHOUT_INCOME_PROOF,IS_COAPPLICANT_ALLOWED,IS_TDS_APPLICABLE,IS_LOAN_SPLITABLE,LOAN_SPLIT_PER1,LOAN_SPLIT_PER2,STATUS_ID,IS_CREDIT_SHIELD_CHARGE,TYPE_OF_SCHEME,ELIGIBILE_PER,ENTERED_BY,ENTERED_DATE,LADY_GUARANTOR,OUTSIDE_GUARANTOR,IS_GUARANTOR,MIN_CURR_EXP,MIN_TOT_EXP,PRIORITY_SCHEME)" +
                            "values(" + _schemeRequest.FIRM_ID + "," + scheme_id + "," + _schemeRequest.SCHEME_TYPE + ",upper('" + _schemeRequest.SCHEME_CODE + "'),upper('" + _schemeRequest.SCHEME_NAME + "'),upper('" + _schemeRequest.SCHEME_DESC + "')," + _schemeRequest.PRODUCT_ID + "," +
                            "to_date('" + startDate + "', 'dd/MM/yyyy'),to_date('" + enddate + "', 'dd/MM/yyyy')," + _schemeRequest.MIN_NO_OF_GUARANTORS + "," + _schemeRequest.MIN_INT_PER + "," + _schemeRequest.MAX_INT_PER + "," +
                            "" + _schemeRequest.MIN_IRR + "," + _schemeRequest.MAX_IRR + "," + _schemeRequest.MIN_CIRR + "," + _schemeRequest.MAX_CIRR + ",'" + _schemeRequest.GENDER + "'," + _schemeRequest.INTEREST_COLLECTION_METHOD + "," +
                            "" + _schemeRequest.SCHEME_LOAN_TYPE + "," + _schemeRequest.WITHOUT_INCOME_PROOF + "," + _schemeRequest.IS_COAPPLICANT_ALLOWED + "," + _schemeRequest.IS_TDS_APPLICABLE + "," + _schemeRequest.IS_LOAN_SPLITABLE + "," + _schemeRequest.LOAN_SPLIT_PER1 + "," + _schemeRequest.LOAN_SPLIT_PER2 + "," +                          
                            "" + _schemeRequest.STATUS_ID + "," + _schemeRequest.IS_CREDIT_SHIELD_CHARGE + "," + _schemeRequest.TYPE_OF_SCHEME + "," + _schemeRequest.ELIGIBLE_PER + ",'" + _schemeRequest.ENTERED_BY + "',sysdate,"+ _schemeRequest .Lady_Guarantor+ ","+ _schemeRequest .Outside_Guarantor+ ","+ _schemeRequest .Is_Guarantor+ "," + _schemeRequest.MinCurrExp + "," + _schemeRequest.MinTotExp + ","+ _schemeRequest.Priority_Scheme+ ")");

                        FirmRequest firmRequest = new FirmRequest();
                        firmRequest.FIRM_ID = _schemeRequest.FIRM_ID;

                        if (_schemeRequest.SCHEME_BRANCH_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_BRANCH_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_BRANCH_DETAILS(FIRM_ID,SCHEME_BRANCH_ID,SCHEME_ID,BRANCH_ID,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_branch_id + "," + scheme_id + "," + _schemeRequest.SCHEME_BRANCH_DETAILS[count].BRANCH_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_branch_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into scheme_cheque_bounce_Details(FIRM_ID,SCHEME_CHQ_BOUNCE_DTL_ID,SCHEME_ID,GRACE_PERIOD,CHEQUE_BOUNCE_CHARGE,RETRUN_NO_FROM,RETURN_NO_TO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_chq_bounce_dtl_id + "," + scheme_id + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].GRACE_PERIOD + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].CHEQUE_BOUNCE_CHARGE + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].RETRUN_NO_FROM + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].RETURN_NO_TO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_chq_bounce_dtl_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_PRECLOSURE_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_PRECLOSURE_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_PRECLOSURE_DETAILS(FIRM_ID,SCHEME_PRECLOSURE_ID,SCHEME_ID,OUTSTANDING_PER,MIN_INTEREST,MIN_LOCK_IN_PERIOD,MIN_INTEREST_TYPE,MIN_LOCK_IN_PERIOD_TYPE,OUTSTANDING_PER_FROM,OUTSTANDING_PER_TO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_preclosure_id + "," + scheme_id + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].OUTSTANDING_PER + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_INTEREST + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_LOCK_IN_PERIOD + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_INTEREST_TYPE + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_LOCK_IN_PERIOD_TYPE + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].OUTSTANDING_PER_FROM + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].OUTSTANDING_PER_TO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_preclosure_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_PRE_PART_PAYMT_DETAILS(FIRM_ID,SCHEME_PRE_PART_PYMNT_ID,SCHEME_ID,OUTSTANDING_PER,MIN_INTEREST,MIN_LOCK_IN_PERIOD,MIN_INTEREST_TYPE,MIN_LOCK_IN_PERIOD_TYPE,OUTSTANDING_PER_FROM,OUTSTANDING_PER_TO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_prepartpymt_id + "," + scheme_id + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].OUTSTANDING_PER + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_INTEREST + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_LOCK_IN_PERIOD + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_INTEREST_TYPE + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_LOCK_IN_PERIOD_TYPE + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].OUTSTANDING_PER_FROM + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].OUTSTANDING_PER_TO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_prepartpymt_id += 1;
                            }
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_REST_ASSET_CAT_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_REST_ASSET_CAT_DETAILS(FIRM_ID,SCHEME_REST_ASSET_CAT_ID,SCHEME_ID,ASSET_CATEGORY_ID,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_rest_asset_cat_id + "," + scheme_id + "," + _schemeRequest.SCHEME_REST_ASSET_CAT_DETAILS[count].ASSET_CATEGORY_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_rest_asset_cat_id += 1;
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_VERIFICATION_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_VERIFICATION_DETAILS(FIRM_ID,SCHEME_VERIFICATION_ID,SCHEME_ID,VERIFICATION_TYPE_ID,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_verification_id + "," + scheme_id + "," + _schemeRequest.SCHEME_VERIFICATION_DETAILS[count].VERIFICATION_TYPE_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_verification_id += 1;
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_CHARGE_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_CHARGES_DETAILS(FIRM_ID,SCHEME_CHARGE_ID,SCHEME_ID,CHARGE_ID,MIN_AMT,MAX_AMT,AMOUNT_PER,ENTERED_BY,ENTERED_DATE,IS_DIRECT)values(" + _schemeRequest.FIRM_ID + "," + scheme_charge_id + "," + scheme_id + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].CHARGE_ID + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].MIN_AMT + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].MAX_AMT + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].AMOUNT_PER + ",'" + _schemeRequest.ENTERED_BY + "',sysdate,"+ _schemeRequest.SCHEME_CHARGE_DETAILS[count].IS_DIRECT + ")");
                            scheme_charge_id += 1;
                        }
                        if (_schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_ASSET_DETAILS(FIRM_ID,SCHEME_ASSET_CAT_ID,SCHEME_ID,ASSET_CATEGORY_ID,MIN_AMT,MAX_AMT,MAX_LTV_PER,MIN_TENURE,MIN_TENURE_TYPE,MAX_TENURE,MAX_TENURE_TYPE,INST_NO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_asset_id + "," + scheme_id + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].ASSET_CATEGORY_ID + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MIN_AMT + "," +
                                    "" + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_AMT + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_LTV_PER + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MIN_TENURE + "," +
                                    "" + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MIN_TENURE_TYPE + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_TENURE + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_TENURE_TYPE + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].INST_NO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_asset_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_EMPLOYER_DETAILS(FIRM_ID,SCHEME_EMPLOYER_ID,SCHEME_ID,EMPLOYER_ID,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_employer_id + "," + scheme_id + "," + _schemeRequest.SCHEME_EMPLOYER_DETAILS[count].EMPLOYER_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_employer_id += 1;
                            }
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_POLICY_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_POLICY_DETAILS(FIRM_ID,SCHEME_POLICY_ID,SCHEME_ID,POLICY_ID,IS_OVERRIDE,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_policy_id + "," + scheme_id + "," + _schemeRequest.SCHEME_POLICY_DETAILS[count].POLICY_ID + "," + _schemeRequest.SCHEME_POLICY_DETAILS[count].IS_OVERRIDE + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_policy_id += 1;
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_EMPLOYMENT_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_EMPLOYMENT_DETAILS(FIRM_ID,SCHEME_EMPLOYMENT_TYPE_ID,SCHEME_ID,EMPLOYMENT_TYPE,MINIMUM_AGE,MAXIMUM_AGE,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_employment_id + "," + scheme_id + "," + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS[count].EMPLOYMENT_TYPE + "," + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS[count].MINIMUM_AGE + "," + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS[count].MAXIMUM_AGE + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_employment_id += 1;
                        }

                        for (int count = 0; count <= _schemeRequest.SCHEME_OVERDUE_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_OVERDUE_DETAILS(FIRM_ID,SCHEME_OVERDUE_ID,SCHEME_ID,OVERDUE_ID,GRACE_PERIOD,FIXED_AMOUNT,FIXED_AMOUNT_TYPE,FIXED_OD_PER,FIXED_OD_PER_TYPE,AMOUNT_FROM,AMOUNT_TO,SLAB_OVERDUE_ID,SLAB_FIXED_AMOUNT,SLAB_FIXED_AMOUNT_TYPE,SLAB_FIXED_OD_PER,SLAB_FIXED_OD_PER_TYPE,ROI_OVERDUE,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_overdue_id + "," + scheme_id + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].OVERDUE_ID + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].GRACE_PERIOD + "," +
                                "" + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_AMOUNT + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_AMOUNT_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_OD_PER + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_OD_PER_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].AMOUNT_FROM + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].AMOUNT_TO + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_OVERDUE_ID + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_AMOUNT + "," +
                                "" + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_AMOUNT_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_OD_PER + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_OD_PER_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].ROI_OVERDUE + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_overdue_id += 1;
                        }
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            schemeResponse.status.code = APIStatus.success;
                            schemeResponse.status.message = "Success";
                            schemeResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            schemeResponse.status.code = APIStatus.failed;
                            schemeResponse.status.message = "Insertion Failed";
                            schemeResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        schemeResponse.status.code = APIStatus.alreadyExist;
                        schemeResponse.status.message = "Scheme code already exists";
                        schemeResponse.status.flag = ProcessStatus.failed;
                    }
                }                            
                else
                {
                    schemeResponse.status.code = APIStatus.alreadyExist;
                    schemeResponse.status.message = "Scheme name already exists";
                    schemeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme", _schemeRequest.ToString(), ex.Message, null);

            }
            return schemeResponse;
        }
        public SchemeResponse UpdateSchemes(SchemeRequest _schemeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeResponse schemeResponse = new SchemeResponse();
            if (_schemeRequest.SCHEME_ID == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "invalid scheme id";
                return schemeResponse;
            }
            if (_schemeRequest.MODIFIED_BY == string.Empty)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter Modified By";
                return schemeResponse;
            }
            if (_schemeRequest.SCHEME_BRANCH_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter branch details";
                return schemeResponse;
            }
            if (_schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter asset details";
                return schemeResponse;
            }
            if (_schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter employer details";
                return schemeResponse;
            }
            if (_schemeRequest.SCHEME_EMPLOYMENT_DETAILS.Count() == 0)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.invalidParameterValue;
                schemeResponse.status.message = "Please enter employment details";
                return schemeResponse;
            }
            try
            {
                int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from scheme_master where firm_id = " + _schemeRequest.FIRM_ID + " and product_id = " + _schemeRequest.PRODUCT_ID + " and upper(scheme_name)=upper('" + _schemeRequest.SCHEME_NAME + "') and scheme_id != " + _schemeRequest.SCHEME_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (cnt == 0)
                {
                    cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from scheme_master where firm_id = " + _schemeRequest.FIRM_ID + " and product_id = " + _schemeRequest.PRODUCT_ID + " and upper(scheme_code)=upper('" + _schemeRequest.SCHEME_CODE + "') and scheme_id != " + _schemeRequest.SCHEME_ID + "", DbConnectionHandler.SQLMode.Query, null);
                    if (cnt == 0)
                    {
                        List<string> _CMD = new List<string>();
                        _CMD.Clear();
                        string startDate = _schemeRequest.START_DATE.HasValue ? _schemeRequest.START_DATE.Value.ToString("dd/MM/yyyy") : "";
                        string enddate = _schemeRequest.END_DATE.HasValue ? _schemeRequest.END_DATE.Value.ToString("dd/MM/yyyy") : "01/01/3000";
                        _CMD.Add("insert into scheme_master_his select * from scheme_master where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        int scheme_branch_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 26 and firm_id = 0 and branch_id = 0 and module_id = 3 " , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_rest_asset_cat_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 27 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_charge_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 28 and firm_id = 0 and branch_id = 0 and module_id = 3 ", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_asset_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 29 and firm_id = 0 and branch_id = 0 and module_id = 3  ", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_employer_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 30 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_policy_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 31 and firm_id = 0 and branch_id = 0 and module_id = 3  ", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_employment_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 32 and firm_id = 0 and branch_id = 0 and module_id = 3" , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_overdue_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 33 and firm_id = 0 and branch_id = 0 and module_id = 3  ", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_preclosure_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 56 and firm_id = 0 and branch_id = 0 and module_id = 3"  , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_prepartpymt_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 57 and firm_id = 0 and branch_id = 0 and module_id = 3 " , DbConnectionHandler.SQLMode.Query, null);
                        int scheme_chq_bounce_dtl_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 63 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                        int scheme_verification_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 86 and firm_id = 0 and branch_id = 0 and module_id = 3  ", DbConnectionHandler.SQLMode.Query, null);

                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_BRANCH_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 26 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_REST_ASSET_CAT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 27 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_CHARGE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 28 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 29");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=30");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_POLICY_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=31");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=32 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_OVERDUE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=33 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_PRECLOSURE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=56 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=57 ");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=63");
                        _CMD.Add("update key_master set value = value+" + _schemeRequest.SCHEME_VERIFICATION_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id=86  ");



                        _CMD.Add("insert into SCHEME_BRANCH_DETAILS_HIS select * from SCHEME_BRANCH_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_REST_ASSET_CAT_DTLS_HIS select * from SCHEME_REST_ASSET_CAT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_CHARGES_DETAILS_HIS select * from SCHEME_CHARGES_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_ASSET_DETAILS_HIS select * from SCHEME_ASSET_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_EMPLOYER_DETAILS_HIS select * from SCHEME_EMPLOYER_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_POLICY_DETAILS_HIS select * from SCHEME_POLICY_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_EMPLOYMENT_DETAILS_HIS select * from SCHEME_EMPLOYMENT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_OVERDUE_DETAILS_HIS select * from SCHEME_OVERDUE_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_PRECLOSURE_DETAILS_HIS select * from SCHEME_PRECLOSURE_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_PRE_PART_PAYMT_DTLS_HIS select * from SCHEME_PRE_PART_PAYMT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_CHQ_BOUNCE_DTLS_HIS select * from scheme_cheque_bounce_Details where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("insert into SCHEME_VERIFICATION_DTLS_HIS select * from scheme_verification_Details where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");


                        _CMD.Add("update scheme_master set SCHEME_CODE = upper('" + _schemeRequest.SCHEME_CODE + "'),SCHEME_TYPE = " + _schemeRequest.SCHEME_TYPE + ",SCHEME_NAME = upper('" + _schemeRequest.SCHEME_NAME + "'),SCHEME_DESC =upper('" + _schemeRequest.SCHEME_DESC + "'),PRODUCT_ID = " + _schemeRequest.PRODUCT_ID + "," +
                            "START_DATE = to_date('" + startDate + "', 'dd/MM/yyyy'),END_DATE = to_date('" + enddate + "', 'dd/MM/yyyy'),MIN_NO_OF_GUARANTORS = " + _schemeRequest.MIN_NO_OF_GUARANTORS + ",MIN_INT_PER = " + _schemeRequest.MIN_INT_PER + ",MAX_INT_PER = " + _schemeRequest.MAX_INT_PER + "," +
                            "MIN_IRR = " + _schemeRequest.MIN_IRR + ",MAX_IRR = " + _schemeRequest.MAX_IRR + ",MIN_CIRR = " +_schemeRequest.MIN_CIRR + ",MAX_CIRR = " + _schemeRequest.MAX_CIRR + ",GENDER = '" + _schemeRequest.GENDER + "',INTEREST_COLLECTION_METHOD = " + _schemeRequest.INTEREST_COLLECTION_METHOD + ",SCHEME_LOAN_TYPE = " + _schemeRequest.SCHEME_LOAN_TYPE + ",WITHOUT_INCOME_PROOF=" + _schemeRequest.WITHOUT_INCOME_PROOF + ",IS_COAPPLICANT_ALLOWED = " + _schemeRequest.IS_COAPPLICANT_ALLOWED + ",IS_TDS_APPLICABLE = " + _schemeRequest.IS_TDS_APPLICABLE + "," +
                            "IS_LOAN_SPLITABLE = " + _schemeRequest.IS_LOAN_SPLITABLE + ",LOAN_SPLIT_PER1 = " + _schemeRequest.LOAN_SPLIT_PER1 + ",LOAN_SPLIT_PER2 = " + _schemeRequest.LOAN_SPLIT_PER2 + "," +
                            "STATUS_ID = " + _schemeRequest.STATUS_ID + ",IS_CREDIT_SHIELD_CHARGE = " + _schemeRequest.IS_CREDIT_SHIELD_CHARGE + ",TYPE_OF_SCHEME = " + _schemeRequest.TYPE_OF_SCHEME + ",ELIGIBILE_PER = " + _schemeRequest.ELIGIBLE_PER + "," +
                            "MODIFIED_BY = '" + _schemeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate,LADY_GUARANTOR="+ _schemeRequest .Lady_Guarantor+ ",OUTSIDE_GUARANTOR="+ _schemeRequest .Outside_Guarantor+ ",IS_GUARANTOR="+ _schemeRequest .Is_Guarantor+ ",min_curr_exp="+ _schemeRequest.MinCurrExp + ",min_tot_exp="+ _schemeRequest.MinTotExp + ", PRIORITY_SCHEME="+ _schemeRequest.Priority_Scheme+ "  where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");


                        _CMD.Add("Delete from SCHEME_BRANCH_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_REST_ASSET_CAT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_CHARGES_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_ASSET_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_EMPLOYER_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_POLICY_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_EMPLOYMENT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_OVERDUE_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_PRECLOSURE_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_PRE_PART_PAYMT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from scheme_cheque_bounce_Details where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                        _CMD.Add("Delete from SCHEME_VERIFICATION_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");

                        if (_schemeRequest.SCHEME_PRECLOSURE_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_PRECLOSURE_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_PRECLOSURE_DETAILS(FIRM_ID,SCHEME_PRECLOSURE_ID,SCHEME_ID,OUTSTANDING_PER,MIN_INTEREST,MIN_LOCK_IN_PERIOD,MIN_INTEREST_TYPE,MIN_LOCK_IN_PERIOD_TYPE,OUTSTANDING_PER_FROM,OUTSTANDING_PER_TO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_preclosure_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].OUTSTANDING_PER + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_INTEREST + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_LOCK_IN_PERIOD + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_INTEREST_TYPE + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].MIN_LOCK_IN_PERIOD_TYPE + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].OUTSTANDING_PER_FROM + "," + _schemeRequest.SCHEME_PRECLOSURE_DETAILS[count].OUTSTANDING_PER_TO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_preclosure_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into scheme_cheque_bounce_Details(FIRM_ID,SCHEME_CHQ_BOUNCE_DTL_ID,SCHEME_ID,GRACE_PERIOD,CHEQUE_BOUNCE_CHARGE,RETRUN_NO_FROM,RETURN_NO_TO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_chq_bounce_dtl_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].GRACE_PERIOD + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].CHEQUE_BOUNCE_CHARGE + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].RETRUN_NO_FROM + "," + _schemeRequest.SCHEME_CHQ_BOUNCE_CHG_DETAILS[count].RETURN_NO_TO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_chq_bounce_dtl_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_PRE_PART_PAYMT_DETAILS(FIRM_ID,SCHEME_PRE_PART_PYMNT_ID,SCHEME_ID,OUTSTANDING_PER,MIN_INTEREST,MIN_LOCK_IN_PERIOD,MIN_INTEREST_TYPE,MIN_LOCK_IN_PERIOD_TYPE,OUTSTANDING_PER_FROM,OUTSTANDING_PER_TO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_prepartpymt_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].OUTSTANDING_PER + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_INTEREST + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_LOCK_IN_PERIOD + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_INTEREST_TYPE + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].MIN_LOCK_IN_PERIOD_TYPE + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].OUTSTANDING_PER_FROM + "," + _schemeRequest.SCHEME_PRE_PART_PAYMENT_DETAILS[count].OUTSTANDING_PER_TO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_prepartpymt_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_BRANCH_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_BRANCH_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_BRANCH_DETAILS(FIRM_ID,SCHEME_BRANCH_ID,SCHEME_ID,BRANCH_ID,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_branch_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_BRANCH_DETAILS[count].BRANCH_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_branch_id += 1;
                            }
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_REST_ASSET_CAT_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_REST_ASSET_CAT_DETAILS(FIRM_ID,SCHEME_REST_ASSET_CAT_ID,SCHEME_ID,ASSET_CATEGORY_ID,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_rest_asset_cat_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_REST_ASSET_CAT_DETAILS[count].ASSET_CATEGORY_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_rest_asset_cat_id += 1;
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_VERIFICATION_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_VERIFICATION_DETAILS(FIRM_ID,SCHEME_VERIFICATION_ID,SCHEME_ID,VERIFICATION_TYPE_ID,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_verification_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_VERIFICATION_DETAILS[count].VERIFICATION_TYPE_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_verification_id += 1;
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_CHARGE_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_CHARGES_DETAILS(FIRM_ID,SCHEME_CHARGE_ID,SCHEME_ID,CHARGE_ID,MIN_AMT,MAX_AMT,AMOUNT_PER,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_charge_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].CHARGE_ID + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].MIN_AMT + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].MAX_AMT + "," + _schemeRequest.SCHEME_CHARGE_DETAILS[count].AMOUNT_PER + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_charge_id += 1;
                        }

                        if (_schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_ASSET_CAT_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_ASSET_DETAILS(FIRM_ID,SCHEME_ASSET_CAT_ID,SCHEME_ID,ASSET_CATEGORY_ID,MIN_AMT,MAX_AMT,MAX_LTV_PER,MIN_TENURE,MIN_TENURE_TYPE,MAX_TENURE,MAX_TENURE_TYPE,INST_NO,ENTERED_BY,ENTERED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_asset_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].ASSET_CATEGORY_ID + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MIN_AMT + "," +
                                   "" + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_AMT + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_LTV_PER + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MIN_TENURE + "," +
                                   "" + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MIN_TENURE_TYPE + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_TENURE + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].MAX_TENURE_TYPE + "," + _schemeRequest.SCHEME_ASSET_CAT_DETAILS[count].INST_NO + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_asset_id += 1;
                            }
                        }
                        if (_schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() > 0)
                        {
                            for (int count = 0; count <= _schemeRequest.SCHEME_EMPLOYER_DETAILS.Count() - 1; count++)
                            {
                                _CMD.Add("insert into SCHEME_EMPLOYER_DETAILS(FIRM_ID,SCHEME_EMPLOYER_ID,SCHEME_ID,EMPLOYER_ID,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_employer_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_EMPLOYER_DETAILS[count].EMPLOYER_ID + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                                scheme_employer_id += 1;
                            }
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_POLICY_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_POLICY_DETAILS(FIRM_ID,SCHEME_POLICY_ID,SCHEME_ID,POLICY_ID,IS_OVERRIDE,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_policy_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_POLICY_DETAILS[count].POLICY_ID + "," + _schemeRequest.SCHEME_POLICY_DETAILS[count].IS_OVERRIDE + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_policy_id += 1;
                        }
                        for (int count = 0; count <= _schemeRequest.SCHEME_EMPLOYMENT_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_EMPLOYMENT_DETAILS(FIRM_ID,SCHEME_EMPLOYMENT_TYPE_ID,SCHEME_ID,EMPLOYMENT_TYPE,MINIMUM_AGE,MAXIMUM_AGE,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_employment_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS[count].EMPLOYMENT_TYPE + "," + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS[count].MINIMUM_AGE + "," + _schemeRequest.SCHEME_EMPLOYMENT_DETAILS[count].MAXIMUM_AGE + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_employment_id += 1;
                        }

                        for (int count = 0; count <= _schemeRequest.SCHEME_OVERDUE_DETAILS.Count() - 1; count++)
                        {
                            _CMD.Add("insert into SCHEME_OVERDUE_DETAILS(FIRM_ID,SCHEME_OVERDUE_ID,SCHEME_ID,OVERDUE_ID,GRACE_PERIOD,FIXED_AMOUNT,FIXED_AMOUNT_TYPE,FIXED_OD_PER,FIXED_OD_PER_TYPE,AMOUNT_FROM,AMOUNT_TO,SLAB_OVERDUE_ID,SLAB_FIXED_AMOUNT,SLAB_FIXED_AMOUNT_TYPE,SLAB_FIXED_OD_PER,SLAB_FIXED_OD_PER_TYPE,ROI_OVERDUE,MODIFIED_BY,MODIFIED_DATE)values(" + _schemeRequest.FIRM_ID + "," + scheme_overdue_id + "," + _schemeRequest.SCHEME_ID + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].OVERDUE_ID + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].GRACE_PERIOD + "," +
                                "" + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_AMOUNT + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_AMOUNT_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_OD_PER + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].FIXED_OD_PER_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].AMOUNT_FROM + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].AMOUNT_TO + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_OVERDUE_ID + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_AMOUNT + "," +
                                "" + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_AMOUNT_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_OD_PER + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].SLAB_FIXED_OD_PER_TYPE + "," + _schemeRequest.SCHEME_OVERDUE_DETAILS[count].ROI_OVERDUE + ",'" + _schemeRequest.ENTERED_BY + "',sysdate)");
                            scheme_overdue_id += 1;
                        }
                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            schemeResponse.status.code = APIStatus.success;
                            schemeResponse.status.message = "Success";
                            schemeResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            schemeResponse.status.code = APIStatus.failed;
                            schemeResponse.status.message = "Insertion Failed";
                            schemeResponse.status.flag = ProcessStatus.failed;
                        }
                    }
                    else
                    {
                        schemeResponse.status.code = APIStatus.alreadyExist;
                        schemeResponse.status.message = "Scheme code already exists";
                        schemeResponse.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    schemeResponse.status.code = APIStatus.alreadyExist;
                    schemeResponse.status.message = "Scheme name already exists";
                    schemeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/UpdateSchemes", _schemeRequest.ToString(), ex.Message, null);
            }
            return schemeResponse;
        }
        public SchemeResponse DeleteSchemes(SchemePatchRequest _schemeRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            SchemeResponse schemeResponse = new SchemeResponse();           
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                
                _CMD.Add("update scheme_master set STATUS_ID = " + _schemeRequest.STATUS_ID + ",MODIFIED_BY = '" + _schemeRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into scheme_master_his select * from scheme_master where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_BRANCH_DETAILS_HIS select * from SCHEME_BRANCH_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_REST_ASSET_CAT_DTLS_HIS select * from SCHEME_REST_ASSET_CAT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_CHARGES_DETAILS_HIS select * from SCHEME_CHARGES_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_ASSET_DETAILS_HIS select * from SCHEME_ASSET_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_EMPLOYER_DETAILS_HIS select * from SCHEME_EMPLOYER_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_POLICY_DETAILS_HIS select * from SCHEME_POLICY_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_EMPLOYMENT_DETAILS_HIS select * from SCHEME_EMPLOYMENT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_OVERDUE_DETAILS_HIS select * from SCHEME_OVERDUE_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_PRECLOSURE_DETAILS_HIS select * from SCHEME_PRECLOSURE_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_PRE_PART_PAYMT_DTLS_HIS select * from SCHEME_PRE_PART_PAYMT_DETAILS where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_CHQ_BOUNCE_DTLS_HIS select * from scheme_cheque_bounce_Details where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");
                _CMD.Add("insert into SCHEME_VERIFICATION_DTLS_HIS select * from scheme_verification_Details where scheme_id = " + _schemeRequest.SCHEME_ID + " and firm_id = " + _schemeRequest.FIRM_ID + "");



                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    schemeResponse.status.code = APIStatus.success;
                    schemeResponse.status.message = "Success";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeResponse.status.code = APIStatus.failed;
                    schemeResponse.status.message = "Deletion Failed";
                    schemeResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/DeleteSchemes", _schemeRequest.ToString(), ex.Message, null);
            }
            return schemeResponse;
        }

        public SchemeResponse GetSchemeFillData(GeneralRequest _generalRequest, int flag, int typeofscheme, int branchID)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            SchemeResponse schemeResponse = new SchemeResponse();

            try
            {


                string query = "select t1.SCHEME_ID,t1.scheme_type,t1.SCHEME_CODE,t1.SCHEME_NAME,t1.SCHEME_DESC,t1.PRODUCT_ID,t1.START_DATE,t1.END_DATE,t1.MIN_NO_OF_GUARANTORS,t1.MIN_INT_PER,t1.MAX_INT_PER,t1.MIN_IRR,t1.MAX_IRR,t1.MIN_CIRR,t1.MAX_CIRR,t1.GENDER,t1.INTEREST_COLLECTION_METHOD,t1.TYPE_OF_SCHEME,t1.ELIGIBILE_PER," +
                   "t1.Scheme_Loan_Type,t1.WITHOUT_INCOME_PROOF,t1.IS_COAPPLICANT_ALLOWED,t1.IS_CREDIT_SHIELD_CHARGE,t1.IS_TDS_APPLICABLE,t1.IS_LOAN_SPLITABLE,t1.LOAN_SPLIT_PER1,t1.LOAN_SPLIT_PER2,t1.OUTSTANDING_PER,t1.MIN_INTEREST,t1.MIN_LOCK_IN_PERIOD,t1.MIN_INTEREST_TYPE,t1.MIN_LOCK_IN_PERIOD_TYPE,t1.STATUS_ID, t1.Lady_Guarantor,t1.Outside_Guarantor,T1.IS_GUARANTOR,t1.min_curr_exp MinCurrExp,t1.min_tot_exp MinTotExp,t1.RESIDUAL_FLAG" +
                    " from scheme_master t1,scheme_branch_details t2 where t1.scheme_id = t2.scheme_id and (t1.status_id = 1 or t1.status_id = 3) and t1.type_of_scheme = " + typeofscheme + " and t1.firm_id = " + _generalRequest.FIRM_ID + " and t1.product_id = " + _generalRequest.PRODUCT_ID + "" +
                    " and t2.branch_id in (select * from table(getObject(1," + branchID + ")))  order by t1.scheme_name";
                List<SchemeProperties> schemeList = objDbConnectionHandler.GetRecords<SchemeProperties>(query, DbConnectionHandler.SQLMode.Query, null);


                if (schemeList.Count() > 0)
                {
                    schemeResponse.schemeList = schemeList;
                    schemeResponse.status.code = APIStatus.success;
                    schemeResponse.status.message = "Success";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeResponse.status.code = APIStatus.no_Data_Found;
                    schemeResponse.status.message = "No Data Found";
                    schemeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeResponse.status.flag = ProcessStatus.failed;
                schemeResponse.status.code = APIStatus.exception;
                schemeResponse.status.message = "Internal Server Error";
                string error = objDbConnectionHandler.InsertErrorLog("Scheme/getSchemeFillData", _generalRequest.ToString(), ex.Message, null);
            }
            return schemeResponse;
        }
    }
}
