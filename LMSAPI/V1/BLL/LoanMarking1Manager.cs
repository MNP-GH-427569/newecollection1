using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class LoanMarking1Manager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AssetDetailResponse GetAssetDtl1(LoanMarkingRequest objReq)
        {
            AssetDetailResponse objResponse = new AssetDetailResponse();
            try
            {
                int product_id = objDbConnectionHandler.GetRecord<int>("select t.product_id from loan_master t where t.loan_id='" + objReq.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                int cnt= objDbConnectionHandler.GetRecord<int>("select count(*) from cv_los.product_master where product_id ='" +product_id+ "'", DbConnectionHandler.SQLMode.Query, null);
                string query;
                if (cnt >= 1)
                {
                    query = "   select distinct t.loan_id, t.application_id, t.customer_id, t.customer_name, t.branch_id, b.branch_name, a.asset_id, m.asset_model_name, 'Asset' as Collateral_type, p.product_name as Collateral_Subtype, a.manufacture_year, c.asset_category_name, a.asset_description, l.repo_status, a.asset_cost from loan_master t left outer join tbl_loan_marking l on l.loan_id = t.loan_id, cv_los.dealer_master d, cv_los.loan_asset_dtl a, product_master p, branch_master b, cv_los.asset_models m, cv_los.asset_category c where t.application_id = a.application_id and b.branch_id = t.branch_id and m.asset_model_id = a.asset_model and p.product_id = t.product_id and c.asset_category_id = a.asset_category and t.loan_id = '" + objReq.Loan_ID + "' ";
                }
                else
                {
                    query = " select distinct t.loan_id,t.application_id,t.customer_id,t.customer_name,t.branch_id,b.branch_name,a.asset_id,m.asset_model_name, " +
                                   " 'Asset' as Collateral_type,p.product_name as Collateral_Subtype,a.manufacture_year,c.asset_category_name,a.asset_description,l.repo_status,a.asset_cost " +
                                   " from loan_master t left outer join tbl_loan_marking l on l.loan_id=t.loan_id, dealer_master d, loan_asset_dtl a, product_master p,branch_master b, " +
                                   " asset_models m,asset_category c where t.application_id = a.application_id and b.branch_id = t.branch_id and m.asset_model_id = a.asset_model " +
                                   " and p.product_id = t.product_id and c.asset_category_id = a.asset_category and t.loan_id = '" + objReq.Loan_ID + "' ";
                }
                List<AssetProperties> list = objDbConnectionHandler.GetRecords<AssetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (list.Count > 0)
                {

                    objResponse.AssetList = list;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Asset details not found for the Loan Id";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/GetAssetDetails1", objReq.ToString(), ex.Message, null);


            }
            return objResponse;
        }
        public AddLoanMarkingResponse AddLoanMarking1(AddLoanMarkingRequest objReq)
        {
            
            AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
            try
            {
                string Req_ID;
                int result;
                List<string> cmd = new List<string>();
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_master t where t.loan_id='" + objReq.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No LoanID found";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                if(objReq.Status==1 || objReq.Status==2)
                {
                    
                    count = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_LOAN_MARKING where loan_id ='" + objReq.Loan_ID + "' and repo_status =" + objReq.Status + " and approval_status  in (2,1,3)", DbConnectionHandler.SQLMode.Query, null);
                    if (count > 0)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Already Requested.Please Check Loan Number";
                        objResponse.status.flag = ProcessStatus.failed;
                        return objResponse;
                    }
                     Req_ID = objDbConnectionHandler.GetRecord<string>("select t.value from key_master t where t.firm_id=1 and t.branch_id=0 and t.module_id=3 and t.key_id=500 and t.product_id=43", DbConnectionHandler.SQLMode.Query, null);
                    cmd.Add("update loan_master t set t.loan_marking_flag=1 where t.loan_id='" + objReq.Loan_ID + "'");
                    cmd.Add("insert into tbl_loan_marking(req_id,loan_id,cust_id,repo_agency,reason_id,reason_description,repo_date,enter_date,enter_by,repo_status,collateral_id,approval_status,external_flag, employee_code ,employee_name,DELINQUENT_REASONS) values('" + Req_ID + "','" + objReq.Loan_ID + "','" + objReq.Customer_ID + "'," + objReq.Repo_Agency_ID + "," + objReq.Reason_ID + ",'" + objReq.Reason + "',to_date('" + objReq.Repo_Date + "', 'dd/MM/yyyy'),sysdate,'" + objReq.Enter_By + "'," + objReq.Status + ",'" + objReq.Asset_ID + "',2," + objReq.External_Status + ",'" + objReq.Employee_code + "','" + objReq.Employee_Name + "','" + objReq.DELINQUENT_REASONS + "')");
                    cmd.Add("update key_master t set t.value=t.value+1  where t.firm_id=1 and t.branch_id=0 and t.module_id=3 and t.key_id=500 and t.product_id=43");
                    result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Loan Marking Requested Successfully";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    count = objDbConnectionHandler.GetRecord<int>("select count(*) from TBL_LOAN_MARKING where loan_id ='" + objReq.Loan_ID + "' and repo_status =" + objReq.Status + " and approval_status  in (2)", DbConnectionHandler.SQLMode.Query, null);
                    if (count > 0)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Already Requested.Please Check Loan Number";
                        objResponse.status.flag = ProcessStatus.failed;
                        return objResponse;
                    }
                    Req_ID = objDbConnectionHandler.GetRecord<string>("select t.value from key_master t where t.firm_id=1 and t.branch_id=0 and t.module_id=3 and t.key_id=500 and t.product_id=43", DbConnectionHandler.SQLMode.Query, null);
                    cmd.Add("update loan_master t set t.loan_marking_flag=1 where t.loan_id='" + objReq.Loan_ID + "'");
                    cmd.Add("insert into tbl_loan_marking(req_id,loan_id,cust_id,repo_agency,reason_id,reason_description,repo_date,enter_date,enter_by,repo_status,collateral_id,approval_status,external_flag, employee_code ,employee_name,DELINQUENT_REASONS) values('" + Req_ID + "','" + objReq.Loan_ID + "','" + objReq.Customer_ID + "'," + objReq.Repo_Agency_ID + "," + objReq.Reason_ID + ",'" + objReq.Reason + "',to_date('" + objReq.Repo_Date + "', 'dd/MM/yyyy'),sysdate,'" + objReq.Enter_By + "'," + objReq.Status + ",'" + objReq.Asset_ID + "',2," + objReq.External_Status + ",'" + objReq.Employee_code + "','" + objReq.Employee_Name + "','" + objReq.DELINQUENT_REASONS + "')");
                    cmd.Add("update key_master t set t.value=t.value+1  where t.firm_id=1 and t.branch_id=0 and t.module_id=3 and t.key_id=500 and t.product_id=43");
                    result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Loan Marking Requested Successfully";
                    objResponse.status.flag = ProcessStatus.success;
                }
                

            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/AddLoanMarking1", objReq.ToString(), ex.Message, null);

            }
            return objResponse;
        }
        public LoanMarkingResponse GetLoanMarkingDetails1(LoanMarkingRequest objReq)
        {
            LoanMarkingResponse objResponse = new LoanMarkingResponse();
            try
            {
                string query = string.Empty;
                int product_id = objDbConnectionHandler.GetRecord<int>("select t.product_id from loan_master t where t.loan_id='" + objReq.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from cv_los.product_master where product_id ='" + product_id + "'", DbConnectionHandler.SQLMode.Query, null);

                if (objReq.Form_status == 1) //Request page 
                {
                    if (cnt >= 1)
                    {
                        query = " select t.loan_id, t.application_id, t.customer_id, t.customer_name, l.req_id, l.repo_agency, d.dealer_name as Agency_Name, l.repo_date, l.repo_status, l.reason_ID, l.reason_description, l.DELINQUENT_REASONS, a.asset_id, 'Asset' as Asset_type, p.product_name as Collateral_Subtype, a.asset_description, l.approval_status as Loan_marking_status, l.external_flag external_flag, l.employee_code, l.employee_name from loan_master t, tbl_loan_marking l left outer join cv_los.dealer_master d on d.dealer_id = l.repo_agency, cv_los.loan_asset_dtl a, product_master p where t.loan_id = l.loan_id and t.application_id = a.application_id and p.product_id = t.product_id and t.loan_id ='" + objReq.Loan_ID + "' and l.approval_status not in (4)";
                    }
                    else
                    {
                        query = " select t.loan_id,t.application_id,t.customer_id,t.customer_name,l.req_id ,l.repo_agency,d.dealer_name as Agency_Name,l.repo_date,l.repo_status,l.reason_ID,l.reason_description,l.DELINQUENT_REASONS, " +
                               " a.asset_id,'Asset' as Asset_type,p.product_name as Collateral_Subtype,a.asset_description,l.approval_status as Loan_marking_status,l.external_flag external_flag, l.employee_code ,l.employee_name " +
                               " from loan_master t, tbl_loan_marking l left outer join dealer_master    d on d.dealer_id = l.repo_agency, loan_asset_dtl a,product_master p where t.loan_id = l.loan_id " +
                              " and t.application_id = a.application_id and p.product_id = t.product_id and t.loan_id='" + objReq.Loan_ID + "' and l.approval_status not in(4)"; //and l.approval_status  in(1,4) ";
                    }
                  
                }
                else if (objReq.Form_status == 2) // approval page
                {
                    if (cnt >= 1)
                    {
                        query = "select t.loan_id, t.application_id, t.customer_id, t.customer_name, l.req_id, l.repo_agency, d.dealer_name as Agency_Name, to_char(l.repo_date, 'dd/MM/yyyy') repo_date, l.repo_status, case nvl(l.repo_status, 0) when 1 then (select c.description from common_master c where c.common_datatype_id = 169 and c.common_data_NAME = l.reason_id) when 2 then (select c.description from common_master c where c.common_datatype_id = 168 and c.common_data_NAME = l.reason_id) else (select c.description from common_master c where c.common_datatype_id = 221 and c.common_data_NAME = l.reason_id) END reason_ID, l.reason_description, a.asset_id, 'Asset' as Asset_type, p.product_name as Collateral_Subtype, a.asset_description, l.approval_status as Loan_marking_status, l.external_flag external_flAg, l.employee_code, l.employee_name, l.DELINQUENT_REASONS from loan_master t, tbl_loan_marking l left outer join dealer_master d on d.dealer_id = l.repo_agency, cv_los.loan_asset_dtl a, product_master p where t.loan_id = l.loan_id and t.application_id = a.application_id and p.product_id = t.product_id and t.loan_id = '" + objReq.Loan_ID + "' and l.approval_status not in (1,4,0)";// and l.approval_status in (2,3) ";
                    }
                    else
                    {
                        query = "select t.loan_id, t.application_id, t.customer_id, t.customer_name, l.req_id, l.repo_agency, d.dealer_name as Agency_Name, to_char(l.repo_date, 'dd/MM/yyyy') repo_date, l.repo_status, case nvl(l.repo_status, 0) when 1 then (select c.description from common_master c where c.common_datatype_id = 169 and c.common_data_NAME = l.reason_id) when 2 then (select c.description from common_master c where c.common_datatype_id = 168 and c.common_data_NAME = l.reason_id) else (select c.description from common_master c where c.common_datatype_id = 221 and c.common_data_NAME = l.reason_id) END reason_ID, l.reason_description, a.asset_id, 'Asset' as Asset_type, p.product_name as Collateral_Subtype, a.asset_description, l.approval_status as Loan_marking_status, l.external_flag external_flAg, l.employee_code, l.employee_name, l.DELINQUENT_REASONS from loan_master t, tbl_loan_marking l left outer join dealer_master d on d.dealer_id = l.repo_agency, loan_asset_dtl a, product_master p where t.loan_id = l.loan_id and t.application_id = a.application_id and p.product_id = t.product_id and t.loan_id = '" + objReq.Loan_ID + "' and l.approval_status not in (1,4,0)";// and l.approval_status in (2,3) ";
                    }
                        
                }
                List<LoanMarkingProperties> LoanData = objDbConnectionHandler.GetRecords<LoanMarkingProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //if(LoanData.Count == 0)
                //{
                //    query = " select t.loan_id,t.application_id,t.customer_id,t.customer_name,l.req_id ,l.repo_agency,d.dealer_name as Agency_Name,l.repo_date,l.repo_status,l.reason_ID,l.reason_description, " +
                //            " a.asset_id,'Asset' as Asset_type,p.product_name as Collateral_Subtype,a.asset_description,l.approval_status as Loan_marking_status " +
                //            "from loan_master t left outer join tbl_loan_marking l on t.loan_id = l.loan_id   left outer join dealer_master d on d.dealer_id = l.repo_agency," +
                //            " loan_asset_dtl a, product_master p where  t.application_id = a.application_id and p.product_id = t.product_id and t.loan_id = '" + objReq.Loan_ID + "'";
                //    LoanData = objDbConnectionHandler.GetRecords<LoanMarkingProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                //}

                if (LoanData.Count > 0)
                {
                    for (int i = 0; i < LoanData.Count; i++)
                    {
                        if (LoanData[i].Loan_marking_status == 4)
                        {
                            LoanData[i].Reason_ID = "0";
                            LoanData[i].Repo_date = "";
                            LoanData[i].Repo_status = 0;
                            LoanData[i].Repo_agency = 0;
                            LoanData[i].Reason_description = "";
                            LoanData[i].Agency_Name = "";
                        }
                    }
                    objResponse.LoanList = LoanData;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    if (objReq.Form_status == 1) //Request page 
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Already requested for loan marking and Removed";
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                    if (objReq.Form_status == 2) //Approval page 
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Loan Marking Request Details not found";
                        objResponse.status.flag = ProcessStatus.failed;
                    }

                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/GetLoanMarking1", objReq.ToString(), ex.Message, null);

            }
            return objResponse;
        }

        public AddLoanMarkingResponse Approval1(LoanMarkingApprovalRequest objReq)
        {
            AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
            try
            {
                string query1 = "select nvl(enter_by,'0') from tbl_loan_marking where loan_id='" + objReq.Loan_ID + "' and req_id = '" + objReq.Req_ID + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == objReq.Enter_By)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Maker and Author should not be same";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t where t.loan_id='" + objReq.Loan_ID + "' and t.repo_status=" + objReq.Repo_Status + "  and t.approval_status=2", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    if(objReq.Status==1)
                    {
                        string query = "update tbl_loan_marking set approved_date=sysdate, approved_by='" + objReq.Enter_By + "',  approval_status =1 where loan_id ='" + objReq.Loan_ID + "' and repo_status=" + objReq.Repo_Status + " and approved_by is null and req_id='" + objReq.Req_ID + "'";
                        objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "Loan Marking Approved Successfully";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                    if(objReq.Status==2)
                    {
                        string query = "update tbl_loan_marking set approved_date=sysdate, approved_by='" + objReq.Enter_By + "',  approval_status =0 where loan_id ='" + objReq.Loan_ID + "' and repo_status=" + objReq.Repo_Status + " and approved_by is null and req_id='" + objReq.Req_ID + "'";
                        objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                        objResponse.status.code = APIStatus.success;
                        objResponse.status.message = "Loan Marking Rejected Successfully";
                        objResponse.status.flag = ProcessStatus.success;
                    }
                    
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Loan Id Not Requested";
                    objResponse.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/ApprovalLoanMarking1", objReq.ToString(), ex.Message, null);

            }
            return objResponse;
        }

        public AddLoanMarkingResponse UpdateLoanStatus1(UpdateLoanMarkingRequest objReq)
        {
            AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
            try
            {
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_master t where t.loan_id='" + objReq.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No LoanID found";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t where t.loan_id='" + objReq.Loan_ID + "' and t.approval_status=1 and removed_by is null", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t where t.loan_id='" + objReq.Loan_ID + "' and t.approval_status=3 and repo_status=" + objReq.Status + "", DbConnectionHandler.SQLMode.Query, null);
                    if (count > 0)
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Loan ID Is Already Requested For Loan Marking Removal";
                        objResponse.status.flag = ProcessStatus.failed;
                        return objResponse;
                    }
                    else
                    {
                        objResponse.status.code = APIStatus.failed;
                        objResponse.status.message = "Loan ID is not Loan marked";
                        objResponse.status.flag = ProcessStatus.failed;
                        return objResponse;
                    }
                }

                List<string> cmd = new List<string>();

                cmd.Add("update tbl_loan_marking set approval_status =3 ,remove_date=to_date('" + objReq.Enter_Date + "', 'dd/MM/yyyy'), removed_by='" + objReq.Enter_by + "', remarks='" + objReq.Remarks + "' where loan_id='" + objReq.Loan_ID + "' and repo_status=" + objReq.Status + " and req_id='" + objReq.Req_ID + "'");
                objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                objResponse.status.code = APIStatus.success;
                objResponse.status.message = "Loan marking Removal Requested";
                objResponse.status.flag = ProcessStatus.success;

            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/UpdateLoanMarking1", objReq.ToString(), ex.Message, null);

            }
            return objResponse;
        }

        public AddLoanMarkingResponse ApproveRemoval1(UpdateLoanMarkingRequest objReq)
        {
            AddLoanMarkingResponse objResponse = new AddLoanMarkingResponse();
            try
            {
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from loan_master t where t.loan_id='" + objReq.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No LoanID found";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                string query1 = "select nvl(REMOVED_BY,'0') from tbl_loan_marking  where loan_id='" + objReq.Loan_ID + "' and req_id='" + objReq.Req_ID + "'";
                object enterby = objDbConnectionHandler.ExecuteScalar<object>(query1, DbConnectionHandler.SQLMode.Query, null);
                if (enterby.ToString() == objReq.Enter_by)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Maker and Author should not be same";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t where t.loan_id = '" + objReq.Loan_ID + "' and t.approval_status = 3", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Please Request For Loan Marking Removal";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t  where loan_id='" + objReq.Loan_ID + "' and req_id='" + objReq.Req_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Please Request For Loan Marking Removal";
                    objResponse.status.flag = ProcessStatus.failed;
                    return objResponse;
                }
                if(objReq.Status==1)
                {
                    List<string> cmd = new List<string>();

                    cmd.Add("update tbl_loan_marking set approval_status =4 ,rem_approved_date=to_date('" + objReq.Enter_Date + "', 'dd/MM/yyyy'), rem_approved_by='" + objReq.Enter_by + "', remarks='" + objReq.Remarks + "' where loan_id='" + objReq.Loan_ID + "' and req_id='" + objReq.Req_ID + "'");
                    objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t where t.loan_id='" + objReq.Loan_ID + "' and  t.approval_status in(1,2,3)", DbConnectionHandler.SQLMode.Query, null);
                    if (count == 0)
                    {
                        cmd.Add("update loan_master t set t.loan_marking_flag=0 where t.loan_id='" + objReq.Loan_ID + "'");
                        objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    }
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Loan Marking Removed Successfully";
                    objResponse.status.flag = ProcessStatus.success;
                }
                if(objReq.Status==2)
                {
                    List<string> cmd = new List<string>();

                    cmd.Add("update tbl_loan_marking set approval_status =0 ,rem_approved_date=to_date('" + objReq.Enter_Date + "', 'dd/MM/yyyy'), rem_approved_by='" + objReq.Enter_by + "', remarks='" + objReq.Remarks + "' where loan_id='" + objReq.Loan_ID + "' and req_id='" + objReq.Req_ID + "'");
                    objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    //count = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_loan_marking t where t.loan_id='" + objReq.Loan_ID + "' and  t.approval_status in(1,2,3)", DbConnectionHandler.SQLMode.Query, null);
                    //if (count == 0)
                    //{
                    //    cmd.Add("update loan_master t set t.loan_marking_flag=0 where t.loan_id='" + objReq.Loan_ID + "'");
                    //    objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    //}
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Loan Marking Removal Rejected Successfully";
                    objResponse.status.flag = ProcessStatus.success;
                }

               
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/RemoveLoanMarking1", objReq.ToString(), ex.Message, null);

            }
            return objResponse;
        }

        public RepoAgencyResponse GetAgency1()
        {
            RepoAgencyResponse objResponse = new RepoAgencyResponse();
            try
            {
                string query = "select t.dealer_id Id, t.dealer_name Name from dealer_master t where t.vap_category_id = 56 and t.product_id=43 and t.status_id=1";
                List<RepoProperties> List = objDbConnectionHandler.GetRecords<RepoProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count > 0)
                {
                    objResponse.AgencyList = List;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;

                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No Data found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.exception;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string error = objDbConnectionHandler.InsertErrorLog("LoanMarking1/GetRepoAgency1", "", ex.Message, null);

            }
            return objResponse;
        }

    }
}
