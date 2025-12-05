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
    public class AllocationPriorityManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AllocationPriorityResponse GetAllocationPriorityData(FirmRequest _firmRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AllocationPriorityResponse allocationPriorityResponse = new AllocationPriorityResponse();

            ProductMasterManager productMasterManager = new ProductMasterManager();           
            GeneralManager generalManager = new GeneralManager();
            
            CommonMasterRequest commonMasterRequest = new CommonMasterRequest(); 
            try
            {
                string query = "select t1.FIRM_ID,t1.ALLOCATION_PRIORITY_ID,t1.PRODUCT_ID,t1.LOAN_CLASSIFICATION_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.product_name as PRODUCT,t3.description as loan_Classification from Allocation_Priority t1, product_master t2,loan_classification_master t3 where t1.product_id = t2.product_id and t1.loan_classification_id = t3.loan_classification_id and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.product_name,t3.description";
                List<AllocationPriorityProperties> allocationPriorityList = objDbConnectionHandler.GetRecords<AllocationPriorityProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                
                List<ProductMasterProperties> productList = productMasterManager.GetProducts(1, _firmRequest).productList; 

                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;             
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;

                if (productList.Count() > 0)
                {
                    allocationPriorityResponse.productList = productList;                 
                    allocationPriorityResponse.statusList = statusList;
                    allocationPriorityResponse.allocationPriorityList = allocationPriorityList;
                    allocationPriorityResponse.status.code = APIStatus.success;
                    allocationPriorityResponse.status.message = "Success";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    allocationPriorityResponse.status.code = APIStatus.no_Data_Found;
                    allocationPriorityResponse.status.message = "No Data Found";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.exception;
                allocationPriorityResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AllocationPriority/getAllocationPriorityData", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return allocationPriorityResponse;
        }

        public AllocationPriorityChgResponse GetAllocationPriorityChgDtl(FirmRequest _firmRequest,int allocationPriorityID)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            AllocationPriorityChgResponse allocationPriorityChgResponse = new AllocationPriorityChgResponse();
            if (allocationPriorityID == 0)
            {
                allocationPriorityChgResponse.status.flag = ProcessStatus.failed;
                allocationPriorityChgResponse.status.code = APIStatus.invalidParameterValue;
                allocationPriorityChgResponse.status.message = "invalid allocation priority id";
                return allocationPriorityChgResponse;
            }
            try
            {
                string query = "select t1.CHARGE_ID,t1.PRIORITY,t2.CHARGE_DESCRIPTION as charge_name from allocation_priority_charge_dtl t1,charge_master t2 where t1.charge_id = t2.charge_id and t1.ALLOCATION_PRIORITY_ID = " + allocationPriorityID + " and t1.firm_id = " + _firmRequest.FIRM_ID + " order by t2.CHARGE_DESCRIPTION";
                List<AllocationPriorityChgProperties> allocationPriorityChgs = objDbConnectionHandler.GetRecords<AllocationPriorityChgProperties>(query, DbConnectionHandler.SQLMode.Query, null);               
                if (allocationPriorityChgs.Count() > 0)
                {
                    allocationPriorityChgResponse.allocationPriorityChgList = allocationPriorityChgs;
                    allocationPriorityChgResponse.status.code = APIStatus.success;
                    allocationPriorityChgResponse.status.message = "Success";
                    allocationPriorityChgResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    allocationPriorityChgResponse.status.code = APIStatus.no_Data_Found;
                    allocationPriorityChgResponse.status.message = "No Data Found";
                    allocationPriorityChgResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                allocationPriorityChgResponse.status.flag = ProcessStatus.failed;
                allocationPriorityChgResponse.status.code = APIStatus.exception;
                allocationPriorityChgResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AllocationPriority/getAllocationPriorityChgDetails", _firmRequest.ToString(), ex.Message.ToString(), null);

            }
            return allocationPriorityChgResponse;
        }      
        public AllocationPriorityResponse GetLoanChargeData(GeneralRequest _generalRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AllocationPriorityResponse allocationPriorityResponse = new AllocationPriorityResponse();

            LoanClassificationManager loanClassificationManager = new LoanClassificationManager();
            ChargeMasterManager chargeMasterManager = new ChargeMasterManager();
            try
            {
                List<LoanClassificationProperties> loanclassList = loanClassificationManager.GetLoanClassificationDetails(1,_generalRequest).loanClassificationList;
                List<ChargeMasterProperties> chargeList = chargeMasterManager.GetChargesDetails(_generalRequest,1).chargeList;
                if (loanclassList.Count() > 0 || chargeList.Count() > 0)
                {
                    allocationPriorityResponse.loanClassList = loanclassList;
                    allocationPriorityResponse.chargesList = chargeList;
                    allocationPriorityResponse.status.code = APIStatus.success;
                    allocationPriorityResponse.status.message = "Success";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    allocationPriorityResponse.status.code = APIStatus.no_Data_Found;
                    allocationPriorityResponse.status.message = "No Data Found";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.exception;
                allocationPriorityResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AllocationPriority/getLoanChargeData", _generalRequest.ToString(), ex.Message.ToString(), null);
            }
            return allocationPriorityResponse;
        }
        public AllocationPriorityResponse AddAllocationPriority(AllocationPriorityRequest _allocationPriorityRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            AllocationPriorityResponse allocationPriorityResponse = new AllocationPriorityResponse();           
            try
            {
                int allocation_priority_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 2 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                int allocation_priority_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 3 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 2");
                _CMD.Add("update key_master set value = value+" + _allocationPriorityRequest.CHARGE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 3");
                _CMD.Add("insert into allocation_priority(FIRM_ID,ALLOCATION_PRIORITY_ID,PRODUCT_ID,LOAN_CLASSIFICATION_ID,STATUS_ID,ENTERED_BY,ENTERED_DATE)values(" + _allocationPriorityRequest.FIRM_ID + "," + allocation_priority_id + "," + _allocationPriorityRequest.PRODUCT_ID + "," + _allocationPriorityRequest.LOAN_CLASSIFICATION_ID + "," + _allocationPriorityRequest.STATUS_ID + ",'" + _allocationPriorityRequest.ENTERED_BY + "',  sysdate)");
                for(int count = 0;count<=_allocationPriorityRequest.CHARGE_DETAILS.Count() - 1;count++)
                { 
                    _CMD.Add("insert into ALLOCATION_PRIORITY_CHARGE_DTL(FIRM_ID,ALLOCATION_PRIORITY_DTLS_ID,ALLOCATION_PRIORITY_ID,CHARGE_ID,PRIORITY,ENTERED_BY,ENTERED_DATE)values(" + _allocationPriorityRequest.FIRM_ID + "," + allocation_priority_dtls_id + "," + allocation_priority_id + "," + _allocationPriorityRequest.CHARGE_DETAILS[count].CHARGE_ID + "," + _allocationPriorityRequest.CHARGE_DETAILS[count].PRIORITY + ",'" + _allocationPriorityRequest.ENTERED_BY + "',sysdate)");
                    allocation_priority_dtls_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    allocationPriorityResponse.status.code = APIStatus.success;
                    allocationPriorityResponse.status.message = "Success";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    allocationPriorityResponse.status.code = APIStatus.failed;
                    allocationPriorityResponse.status.message = "Insertion Failed";
                    allocationPriorityResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.exception;
                allocationPriorityResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AllocationPriority", _allocationPriorityRequest.ToString(), ex.Message.ToString(), null);

            }
            return allocationPriorityResponse;
        }
        public AllocationPriorityResponse UpdateAllocationPriority(AllocationPriorityRequest _allocationPriorityRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
           
            AllocationPriorityResponse allocationPriorityResponse = new AllocationPriorityResponse();
            if (_allocationPriorityRequest.ALLOCATION_PRIORITY_ID == 0)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.invalidParameterValue;
                allocationPriorityResponse.status.message = "invalid allocation priority id";
                return allocationPriorityResponse;
            }
            if (_allocationPriorityRequest.MODIFIED_BY == string.Empty)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.invalidParameterValue;
                allocationPriorityResponse.status.message = "Please enter Modified By";
                return allocationPriorityResponse;
            }
            try
            {
                
                int allocation_priority_dtls_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 3 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into allocation_priority_his select * from allocation_priority where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + " and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                _CMD.Add("insert into ALLOC_PRIORITY_CHG_DTL_HIS select * from ALLOCATION_PRIORITY_CHARGE_DTL where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + "  and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                _CMD.Add("update key_master set value = value+" + _allocationPriorityRequest.CHARGE_DETAILS.Count() + " where firm_id=0 and branch_id=0 and module_id=3 and key_id= 3");
                _CMD.Add("update allocation_priority set PRODUCT_ID = " + _allocationPriorityRequest.PRODUCT_ID + ",LOAN_CLASSIFICATION_ID = " + _allocationPriorityRequest.LOAN_CLASSIFICATION_ID + ",STATUS_ID = " + _allocationPriorityRequest.STATUS_ID + ",MODIFIED_BY = '" + _allocationPriorityRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + " and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                _CMD.Add("Delete from ALLOCATION_PRIORITY_CHARGE_DTL where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + "  and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                for (int count = 0; count <= _allocationPriorityRequest.CHARGE_DETAILS.Count() - 1; count++)
                {
                    _CMD.Add("insert into ALLOCATION_PRIORITY_CHARGE_DTL(FIRM_ID,ALLOCATION_PRIORITY_DTLS_ID,ALLOCATION_PRIORITY_ID,CHARGE_ID,PRIORITY,MODIFIED_BY,MODIFIED_DATE)values(" + _allocationPriorityRequest.FIRM_ID + "," + allocation_priority_dtls_id + "," + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + "," + _allocationPriorityRequest.CHARGE_DETAILS[count].CHARGE_ID + "," + _allocationPriorityRequest.CHARGE_DETAILS[count].PRIORITY + ",'" + _allocationPriorityRequest.MODIFIED_BY + "',sysdate)");
                    allocation_priority_dtls_id += 1;
                }
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    allocationPriorityResponse.status.code = APIStatus.success;
                    allocationPriorityResponse.status.message = "Success";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    allocationPriorityResponse.status.code = APIStatus.failed;
                    allocationPriorityResponse.status.message = "Insertion Failed";
                    allocationPriorityResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.exception;
                allocationPriorityResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AllocationPriority/UpdateAllocationPriority", _allocationPriorityRequest.ToString(), ex.Message.ToString(), null);

            }
            return allocationPriorityResponse;
        }
        public AllocationPriorityResponse DeleteAllocationPriority(AllocationPriorityRequest _allocationPriorityRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            AllocationPriorityResponse allocationPriorityResponse = new AllocationPriorityResponse();
            if (_allocationPriorityRequest.ALLOCATION_PRIORITY_ID == 0)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.invalidParameterValue;
                allocationPriorityResponse.status.message = "invalid allocation priority id";
                return allocationPriorityResponse;
            }
            if (_allocationPriorityRequest.MODIFIED_BY == string.Empty)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.invalidParameterValue;
                allocationPriorityResponse.status.message = "Please enter Modified By";
                return allocationPriorityResponse;
            }
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into allocation_priority_his select * from allocation_priority where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + " and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                _CMD.Add("insert into ALLOC_PRIORITY_CHG_DTL_HIS select * from ALLOCATION_PRIORITY_CHARGE_DTL where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + " and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                _CMD.Add("update allocation_priority set STATUS_ID = " + _allocationPriorityRequest.STATUS_ID + ",MODIFIED_BY = '" + _allocationPriorityRequest.MODIFIED_BY + "',MODIFIED_DATE = sysdate where ALLOCATION_PRIORITY_ID = " + _allocationPriorityRequest.ALLOCATION_PRIORITY_ID + " and firm_id = " + _allocationPriorityRequest.FIRM_ID + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    allocationPriorityResponse.status.code = APIStatus.success;
                    allocationPriorityResponse.status.message = "Success";
                    allocationPriorityResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    allocationPriorityResponse.status.code = APIStatus.failed;
                    allocationPriorityResponse.status.message = "Deletion Failed";
                    allocationPriorityResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                allocationPriorityResponse.status.flag = ProcessStatus.failed;
                allocationPriorityResponse.status.code = APIStatus.exception;
                allocationPriorityResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("AllocationPriority/DeleteAllocationPriority", _allocationPriorityRequest.ToString(), ex.Message.ToString(), null);

            }
            return allocationPriorityResponse;
        }
    }
}
