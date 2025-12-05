using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class InsuranceAmountManager
    {
        public InsuranceAmountResponse InsuranceAmount(InsuranceAmountRequest request)
        {
            InsuranceAmountResponse Response = new InsuranceAmountResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                if (request.flag == 1)//for loan_id
                {
                    string Qwerty = "select t.product_id from loan_master t join product_master p on t.product_id = p.product_id where t.loan_id='"+request.loan_id+"'";
                    int product_id = objDbConnectionHandler.GetRecord<int>(Qwerty, DbConnectionHandler.SQLMode.Query, null);

                    if (product_id == 11 || product_id == 12 || product_id == 13)
                    {

                        string Queryy = " select t.dealer_id, t.dealer_name from cv_los.DEALER_MASTER t WHERE T.VAP_CATEGORY_ID=56 and t.product_id='" + request.product_id + "'";
                        int cnt = objDbConnectionHandler.GetRecord<int>(Queryy, DbConnectionHandler.SQLMode.Query, null);
                       
                    }
                    if (product_id == 42 || product_id == 43 || product_id == 44 || product_id == 45 || product_id == 46 || product_id == 10)
                    {

                        //string Query1 = " select t.dealer_id, t.dealer_name from DEALER_MASTER t WHERE T.VAP_CATEGORY_ID=52 and t.product_id='" + request.product_id + "'";
                        //int cnt = objDbConnectionHandler.GetRecord<int>(Query1, DbConnectionHandler.SQLMode.Query, null);




                        string QuerY = "select count(*) from cv_los.application_mst t join loan_master l on t.application_id = l.application_id where l.loan_id='" + request.loan_id + "' and to_date(l.loan_date)>'01/Oct/2024'";
                        int count = objDbConnectionHandler.GetRecord<int>(QuerY, DbConnectionHandler.SQLMode.Query, null);
                        string QuerY1 = "select count(*) from application_mst t join loan_master l on t.application_id = l.application_id where  l.loan_id='" + request.loan_id + "' and to_date(l.loan_date)>'01/Oct/2024'";
                        int countt = objDbConnectionHandler.GetRecord<int>(QuerY1, DbConnectionHandler.SQLMode.Query, null);

                        if (count > 0 || countt > 0)
                        {

                            string query = "select t.loan_id, t.application_id, i.state_name, t.loan_date, t.customer_name, (k.house_name || ', ' || k.address_line_2 || ', ' || k.address_line_3) as address, trunc(months_between(sysdate, c.dob) / 12) as age, k.sumdob dob, tk.GENDER, k.sum_assured_person_name dealer_name, k.nominee_name, k.nominee_dob, k.nominee_gender, r.relation_name, k.sum_assured_tenure, k.sum_assured_amt, k.premium_amt from loan_master t left join insurance_details d on d.application_id = t.application_id left join customer c on c.cust_id = t.customer_id left join los_creditshield_dtl k on t.product_id = k.product_id and d.application_id = k.application_id left join customer_temp tk on tk.CUST_ID = k.customer_id left join relation_dtl r on k.applicant_relation = r.relation_id left join LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join DEALER_MASTER m on q.insurance_provider = m.dealer_id join branch_master v on t.branch_id = v.branch_id join state_master i on i.state_id = v.state_id join lms_tw.disbursement_details dt on dt.application_id = t.application_id where t.loan_id = '" + request.loan_id + "' and dt.status_id = 6 and t.loan_status = 1 AND t.loan_id NOT IN (SELECT q.loan_id FROM insurance_amount_payable q WHERE q.status IN ('1', '2')) union all select s.loan_id, s.application_id, e.state_name, s.loan_date, s.customer_name, (l.house_name || ', ' || l.locality || ', ' || l.street_name || ', ' || l.city) as address, trunc(months_between(sysdate, c.dob) / 12) as age, l.sum_assured_person_dob dob, tt.GENDER, l.sum_assured_person_name dealer_name, l.nominee_name, l.nom_dob, l.nom_gender, l.relationship_with_nominee, l.sum_assured_tenure, l.sum_assured_amount, l.premium_amount from cv_los.loan_master s left join cv_los.insurance_details d on d.application_id = s.application_id left join cv_los.customer c on c.cust_id = s.customer_id left join CV_LOS.CREDIT_SHIELD_CHARGE l on s.product_id = l.product_id and d.application_id = l.application_id left join customer_temp tt on tt.CUST_ID = l.cust_id left join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join branch_master g on s.branch_id = g.branch_id join state_master e on e.state_id = g.state_id join lms_tw.disbursement_details dd on dd.application_id = s.application_id where s.loan_id = '" + request.loan_id + "' and dd.status_id = 6 and s.loan_status = 1 and s.loan_id not in (select o.loan_id from insurance_amount_payable o where o.status in ('1', '2'))";
                            Response.InsuranceAmountList = objDbConnectionHandler.GetRecords<InsuranceAmountProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                            //string qwerty = "select d.dealer_id from loan_master t join DEALER_MASTER d on t.product_id = d.product_id where t.loan_id = '" + request.loan_id + "'";
                            //string dealer_id = objDbConnectionHandler.GetRecord<string>(qwerty, DbConnectionHandler.SQLMode.Query, null);
                            //string Query = "select t.account_no BNK_ACCOUNT_NO,b.bank_name ,d.ifsc_code from dealer_master t join bank_master b on b.bank_id = t.bank_id join bank_branch_details d on d.bank_branch_id = t.bank_branch where t.dealer_id = " + dealer_id + "";
                            string Query = "select t.dealer_id from insurance_dealer_acc t join loan_master l on t.product_id = l.product_id where l.product_id = '" + product_id + "'";
                            string dealer_id = objDbConnectionHandler.GetRecord<string>(Query, DbConnectionHandler.SQLMode.Query, null);
                            string query77 = "select t.bnk_account_no,t.bank_name,t.ifsc_code from insurance_dealer_acc t join loan_master l on t.product_id = l.product_id where t.dealer_id = '" + dealer_id + "' and t.product_id = '" + product_id + "' and l.loan_id ='" + request.loan_id + "' ";
                            Response.InsuranceAmount1List = objDbConnectionHandler.GetRecords<InsuranceAmountProperties1>(query77, DbConnectionHandler.SQLMode.Query, null);

                            string query12 = "select count(*) from insurance_payment_cancel qp where qp.status IN ('1','3')";
                            int loan_cancel = objDbConnectionHandler.GetRecord<int>(query12, DbConnectionHandler.SQLMode.Query, null);
                            if (loan_cancel>0)
                            {
                                string query13 = "select t.loan_id, t.application_id, i.state_name, t.loan_date, t.customer_name, (k.house_name || ', ' || k.address_line_2 || ', ' || k.address_line_3) as address, trunc(months_between(sysdate, c.dob) / 12) as age, k.sumdob dob, tk.GENDER, k.sum_assured_person_name dealer_name, k.nominee_name, k.nominee_dob, k.nominee_gender, r.relation_name, k.sum_assured_tenure, k.sum_assured_amt, k.premium_amt from loan_master t left join insurance_details d on d.application_id = t.application_id left join customer c on c.cust_id = t.customer_id left join los_creditshield_dtl k on t.product_id = k.product_id and d.application_id = k.application_id left join customer_temp tk on tk.CUST_ID = k.customer_id left join relation_dtl r on k.applicant_relation = r.relation_id left join LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join DEALER_MASTER m on q.insurance_provider = m.dealer_id join branch_master v on t.branch_id = v.branch_id join state_master i on i.state_id = v.state_id join lms_tw.disbursement_details dt on dt.application_id = t.application_id where t.loan_id = '" + request.loan_id + "' and dt.status_id = 6 and t.loan_status = 1 union all select s.loan_id, s.application_id, e.state_name, s.loan_date, s.customer_name, (l.house_name || ', ' || l.locality || ', ' || l.street_name || ', ' || l.city) as address, trunc(months_between(sysdate, c.dob) / 12) as age, l.sum_assured_person_dob dob, tt.GENDER, l.sum_assured_person_name dealer_name, l.nominee_name, l.nom_dob, l.nom_gender, l.relationship_with_nominee, l.sum_assured_tenure, l.sum_assured_amount, l.premium_amount from cv_los.loan_master s left join cv_los.insurance_details d on d.application_id = s.application_id left join cv_los.customer c on c.cust_id = s.customer_id left join CV_LOS.CREDIT_SHIELD_CHARGE l on s.product_id = l.product_id and d.application_id = l.application_id left join customer_temp tt on tt.CUST_ID = l.cust_id left join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join branch_master g on s.branch_id = g.branch_id join state_master e on e.state_id = g.state_id join lms_tw.disbursement_details dd on dd.application_id = s.application_id where s.loan_id = '" + request.loan_id + "' and dd.status_id = 6 and s.loan_status = 1 ";
                                Response.InsuranceAmountList = objDbConnectionHandler.GetRecords<InsuranceAmountProperties>(query13, DbConnectionHandler.SQLMode.Query, null);

                            }

                        }
                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Payment not completed";
                        Response.status.flag = ProcessStatus.success;
                    }
                    
                    if (Response.InsuranceAmountList==null || Response.InsuranceAmountList.Count ==0)
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }
                }
                if (request.flag == 2) //for product name,insurance company,from date ,to date 
                {
                    if (request.product_id == 11 || request.product_id == 12 || request.product_id == 13)
                    {

                        string query = " select t.dealer_id, t.dealer_name from cv_los.DEALER_MASTER t WHERE T.VAP_CATEGORY_ID=56 and t.product_id='" + request.product_id + "'";
                        int cnt = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        string query11 = "select distinct t.loan_id, t.application_id, i.state_name, t.loan_date, t.customer_name, (l.house_name || ', ' || l.address_line_2 || ', ' || l.address_line_3) as address, trunc(months_between(sysdate, c.dob) / 12) as age, l.sumdob dob, tk.GENDER, l.sum_assured_person_name dealer_name, l.nominee_name, l.nominee_dob, l.nominee_gender, r.relation_name, l.sum_assured_tenure, l.sum_assured_amt, l.premium_amt from loan_master t left join insurance_details d on d.application_id = t.application_id left join customer c on c.cust_id = t.customer_id left join los_creditshield_dtl l on t.product_id = l.product_id and d.application_id = l.application_id left join relation_dtl r on l.applicant_relation = r.relation_id left join LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join customer_temp tk on tk.CUST_ID = l.customer_id left join INSURANCE_DEALER_ACC m on q.insurance_provider = m.dealer_id join branch_master v on t.branch_id = v.branch_id join state_master i on i.state_id = v.state_id left join lms_tw.disbursement_details dd on dd.application_id = t.application_id where m.dealer_id = '" + request.dealer_id + "' and to_date(t.loan_date) between to_date('01-10-2024', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') and dd.status_id = 6 and t.loan_status = 1 AND t.loan_id NOT IN (SELECT q.loan_id FROM insurance_amount_payable q WHERE q.status IN ('1', '2')) union all select distinct s.loan_id, s.application_id, e.state_name, s.loan_date, s.customer_name, (k.house_name || ', ' || k.locality || ', ' || k.street_name || ', ' || k.city) as address, trunc(months_between(sysdate, b.dob) / 12) as age, k.sum_assured_person_dob dob, tt.GENDER, k.sum_assured_person_name dealer_name, k.nominee_name, k.nom_dob, k.nom_gender, k.relationship_with_nominee, k.sum_assured_tenure, k.sum_assured_amount, k.premium_amount from cv_los.loan_master s left join cv_los.insurance_details a on a.application_id = s.application_id left join cv_los.customer b on b.cust_id = s.customer_id left join CV_LOS.CREDIT_SHIELD_CHARGE k on s.product_id = k.product_id and a.application_id = k.application_id left join customer_temp tt on tt.CUST_ID = k.cust_id left join cv_los.LOAN_QUOTPDD_DTL w on w.application_id = a.application_id left join cv_los.DEALER_MASTER n on w.insurance_provider = n.dealer_id join branch_master g on s.branch_id = g.branch_id join state_master e on e.state_id = g.state_id left join lms_tw.disbursement_details dt on dt.application_id = s.application_id where n.dealer_id = '" + request.dealer_id + "' and to_date(s.loan_date) between to_date('01-10-2024', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') and dt.status_id = 6 and s.loan_status = 1 and s.loan_id not in (select o.loan_id from insurance_amount_payable o where o.status in ('1', '2'))";
                        Response.InsuranceAmountList = objDbConnectionHandler.GetRecords<InsuranceAmountProperties>(query11, DbConnectionHandler.SQLMode.Query, null);
                    }
                    if (request.product_id == 42 || request.product_id == 43 || request.product_id == 44 || request.product_id == 45 || request.product_id == 46 || request.product_id == 10)
                    {

                        //string query = " select t.dealer_id, t.dealer_name from DEALER_MASTER t WHERE T.VAP_CATEGORY_ID=52 and t.product_id='" + request.product_id + "'";
                        //int cnt = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                        string query12 = "select distinct t.loan_id, t.application_id, i.state_name, t.loan_date, t.customer_name, (l.house_name || ', ' || l.address_line_2 || ', ' || l.address_line_3) as address, trunc(months_between(sysdate, c.dob) / 12) as age, l.sumdob dob, tk.GENDER, l.sum_assured_person_name dealer_name, l.nominee_name, l.nominee_dob, l.nominee_gender, r.relation_name, l.sum_assured_tenure, l.sum_assured_amt, l.premium_amt from loan_master t left join insurance_details d on d.application_id = t.application_id left join customer c on c.cust_id = t.customer_id left join los_creditshield_dtl l on t.product_id = l.product_id and d.application_id = l.application_id left join relation_dtl r on l.applicant_relation = r.relation_id left join LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join customer_temp tk on tk.CUST_ID = l.customer_id left join INSURANCE_DEALER_ACC m on q.insurance_provider = m.dealer_id join branch_master v on t.branch_id = v.branch_id join state_master i on i.state_id = v.state_id left join lms_tw.disbursement_details dd on dd.application_id = t.application_id where m.dealer_id = '" + request.dealer_id + "' and to_date(t.loan_date) between to_date('01-10-2024', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') and dd.status_id = 6 and t.loan_status = 1 AND t.loan_id NOT IN (SELECT q.loan_id FROM insurance_amount_payable q WHERE q.status IN ('1', '2')) union all select distinct s.loan_id, s.application_id, e.state_name, s.loan_date, s.customer_name, (k.house_name || ', ' || k.locality || ', ' || k.street_name || ', ' || k.city) as address, trunc(months_between(sysdate, b.dob) / 12) as age, k.sum_assured_person_dob dob, tt.GENDER, k.sum_assured_person_name dealer_name, k.nominee_name, k.nom_dob, k.nom_gender, k.relationship_with_nominee, k.sum_assured_tenure, k.sum_assured_amount, k.premium_amount from cv_los.loan_master s left join cv_los.insurance_details a on a.application_id = s.application_id left join cv_los.customer b on b.cust_id = s.customer_id left join CV_LOS.CREDIT_SHIELD_CHARGE k on s.product_id = k.product_id and a.application_id = k.application_id left join customer_temp tt on tt.CUST_ID = k.cust_id left join cv_los.LOAN_QUOTPDD_DTL w on w.application_id = a.application_id left join cv_los.DEALER_MASTER n on w.insurance_provider = n.dealer_id join branch_master g on s.branch_id = g.branch_id join state_master e on e.state_id = g.state_id left join lms_tw.disbursement_details dt on dt.application_id = s.application_id where n.dealer_id = '" + request.dealer_id + "' and to_date(s.loan_date) between to_date('01-10-2024', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') and dt.status_id = 6 and s.loan_status = 1 and s.loan_id not in (select o.loan_id from insurance_amount_payable o where o.status in ('1', '2'))";
                        Response.InsuranceAmountList = objDbConnectionHandler.GetRecords<InsuranceAmountProperties>(query12, DbConnectionHandler.SQLMode.Query, null);
                    }

                    //string query1 = "select t.loan_id, t.application_id, i.state_name, t.loan_date, t.customer_name, (l.house_name || ', ' || l.address_line_2 || ', ' || l.address_line_3) as address, trunc(months_between(sysdate, c.dob) / 12) as age,  l.sumdob dob,  tk.GENDER, l.sum_assured_person_name dealer_name, l.nominee_name, l.nominee_dob, l.nominee_gender, r.relation_name, l.sum_assured_tenure, l.sum_assured_amt, l.premium_amt from loan_master t left join insurance_details d on d.application_id = t.application_id left join customer c on c.cust_id = t.customer_id left join los_creditshield_dtl l on t.product_id = l.product_id and d.application_id = l.application_id left join relation_dtl r on l.applicant_relation = r.relation_id left join LOAN_QUOTPDD_DTL q on q.application_id = d.application_id left join customer_temp tk on tk.CUST_ID = l.customer_id left join DEALER_MASTER m on q.insurance_provider = m.dealer_id join branch_master v on t.branch_id = v.branch_id join state_master i on i.state_id = v.state_id where m.dealer_id = '" + request.dealer_id + "' and to_date(t.loan_date) between to_date('" + request.from_date + "', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') AND t.loan_id NOT IN (SELECT q.loan_id FROM insurance_amount_payable q WHERE q.status IN ('1', '2')) union all select s.loan_id, s.application_id, e.state_name, s.loan_date, s.customer_name, (k.house_name || ', ' || k.locality || ', ' || k.street_name || ', ' || k.city ) as address, trunc(months_between(sysdate, b.dob) / 12) as age, k.sum_assured_person_dob dob, tt.GENDER, k.sum_assured_person_name dealer_name, k.nominee_name, k.nom_dob, k.nom_gender, k.relationship_with_nominee, k.sum_assured_tenure, k.sum_assured_amount, k.premium_amount from cv_los.loan_master s left join cv_los.insurance_details a on a.application_id = s.application_id left join cv_los.customer b on b.cust_id = s.customer_id left join CV_LOS.CREDIT_SHIELD_CHARGE k on s.product_id = k.product_id and a.application_id = k.application_id left join customer_temp tt on tt.CUST_ID = k.cust_id left join cv_los.LOAN_QUOTPDD_DTL w on w.application_id = a.application_id left join cv_los.DEALER_MASTER n on w.insurance_provider = n.dealer_id join branch_master g on s.branch_id = g.branch_id join state_master e on e.state_id = g.state_id where n.dealer_id = '" + request.dealer_id + "' and to_date(s.loan_date) between to_date('" + request.from_date + "', 'dd-mm-yyyy') and to_date('" + request.to_date + "', 'dd-mm-yyyy') and s.loan_id not in (select t.loan_id from lms_tw.loan_master t) and s.loan_id not in (select o.loan_id from insurance_amount_payable o where o.status in('1','2'))";
                   // Response.InsuranceAmountList = objDbConnectionHandler.GetRecords<InsuranceAmountProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                    // string Query = "select t.account_no BNK_ACCOUNT_NO,b.bank_name,d.ifsc_code from dealer_master t join bank_master b on b.bank_id = t.bank_id join bank_branch_details d on d.bank_branch_id = t.bank_branch where t.dealer_id = '" + request.dealer_id + "'";
                    // string Query = "select distinct t.account_no BNK_ACCOUNT_NO,m.bank_name, m.ifsc_code,m.beneficiary_name from dealer_master t join bank_branch_details d on d.bank_branch_id = t.bank_branch join MAVEF.FINNONE_NEFTAUTO_DISP_TEMP m on m.dealer_code = t.dealer_code and to_char(t.bank_branch) = m.bank_branch where t.dealer_id = " +request.dealer_id + "";
                    string Query = "select distinct t.bnk_account_no,t.bank_name,t.ifsc_code from insurance_dealer_acc t join loan_master l on t.product_id = l.product_id where t.dealer_id = '" + request.dealer_id+"'";
                    Response.InsuranceAmount1List = objDbConnectionHandler.GetRecords<InsuranceAmountProperties1>(Query, DbConnectionHandler.SQLMode.Query, null);

               
                }

                if (Response.InsuranceAmountList == null || Response.InsuranceAmountList.Count == 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }


        public InsurancePayableResponse InsurancePayable(InsurancePayableRequest request)
        {
            InsurancePayableResponse Response = new InsurancePayableResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {


                string query3 = "select t.value from key_master t where t.key_id = 55 and t.firm_id = 1 and t.branch_id = 0 and t.module_id = 4";
                int Request_id = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);

                foreach (var insurance in request.InsuranceAmount2List)
                {
                    //string query9 = "select count(*) from INSURANCE_AMOUNT_PAYABLE t where t.loan_id='" + insurance.loan_id + "' and t.status ='2'";
                    //int requests = objDbConnectionHandler.GetRecord<int>(query9, DbConnectionHandler.SQLMode.Query, null);
                    //if (requests > 0)
                    //{

                    //    Response.status.code = APIStatus.failed;
                    //    Response.status.message = "Already Requested";
                    //    Response.status.flag = ProcessStatus.success;
                    //    return Response;
                    //}
                    //string QUERY = "select count(*) from insurance_amount_payable t where t.loan_id='" + insurance.loan_id + "' and t.premium_amt ='" + insurance.premium_amt + "'";
                    //int loan_id_count = objDbConnectionHandler.GetRecord<int>(QUERY, DbConnectionHandler.SQLMode.Query, null);
                    //if (loan_id_count == 0)
                    //{
                        string loan = "select count(*) from loan_master t where t.loan_status in(0,9) and t.loan_id = '" + insurance.loan_id + "'";
                        int counts = objDbConnectionHandler.GetRecord<int>(loan, DbConnectionHandler.SQLMode.Query, null);
                        if (counts == 0)
                        {
                            string query2 = "insert into insurance_amount_payable (loan_id, application_id, loan_date, customer_name, address, age, dob, gender, dealer_name, nominee_name, nominee_dob, nominee_gender, relation_name, sum_assured_tenure, sum_assured_amt, premium_amt, bank_name, BNK_ACCOUNT_NO, ifsc_code, paymode, SUB_ACC, remarks, enter_by, request_id, enter_date, enter_name, product_id,status,state_name,check_ref_no,loan_from_date,loan_to_date) values('" + insurance.loan_id + "','" + insurance.application_id + "','" + insurance.loan_date + "','" + insurance.customer_name + "','" + insurance.address + "','" + insurance.age + "','" + insurance.dob + "','" + insurance.gender + "','" + insurance.dealer_name + "','" + insurance.nominee_name + "','" + insurance.nominee_dob + "','" + insurance.nominee_gender + "','" + insurance.relation_name + "','" + insurance.sum_assured_tenure + "','" + insurance.sum_assured_amt + "','" + insurance.premium_amt + "','" + request.bank_name + "','" + request.bnk_account_no + "','" + request.ifsc_code + "','" + request.paymode + "','" + request.check_sub_type + "','" + request.remarks + "','" + request.enter_by + "'," + Request_id + ",sysdate,'" + request.enter_name + "','" + request.Product_ID + "','" + request.status + "','" + insurance.state_name + "','"+request.check_ref_no+"','"+request.loan_from_date+"','"+request.loan_to_date+"')";
                            int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);

                        }
                        else
                        {
                            Response.status.code = APIStatus.failed;
                            Response.status.message = "Cancelled/Closed loan";
                            Response.status.flag = ProcessStatus.success;
                            return Response;
                        }
                    //}
                    //else
                    //{
                    //    Response.status.code = APIStatus.failed;
                    //    Response.status.message = "Already requested";
                    //    Response.status.flag = ProcessStatus.success;
                    //}
                }
                string query = "update KEY_MASTER t set value= value+1  where t.firm_id=1 and t.branch_id=0 and t.module_id=4 and t.key_id=55 ";
                int cnt1 = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                Response.status.code = APIStatus.success;
                Response.status.message = "Requested successfully with Batch Id -" + Request_id + "";
                Response.status.flag = ProcessStatus.success;
            

                    
                

            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }



        public InsuranceDropDownResponse InsuranceDropDown(InsuranceDropDownRequest request)
        {
            InsuranceDropDownResponse Response = new InsuranceDropDownResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                string query = "select m.dealer_id, m.dealer_name from insurance_dealer_acc m where m.product_id ='" + request.product_id + "'";
                Response.InsuranceAmount3List = objDbConnectionHandler.GetRecords<InsuranceAmountProperties3>(query, DbConnectionHandler.SQLMode.Query, null);

                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }


        public GetInsurancePayableResponse GetInsurancePayable(GetInsurancePayableRequest request)
        {
            GetInsurancePayableResponse Response = new GetInsurancePayableResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.flag == 1)
                {
                   
                        string Query2 = "select count(*) from INSURANCE_AMOUNT_PAYABLE t where t.loan_id='" + request.loan_id + "' and t.status =2";
                        int loanid_count = objDbConnectionHandler.GetRecord<int>(Query2, DbConnectionHandler.SQLMode.Query, null);
                        if (loanid_count > 0)
                        {
                        //string QUERY = "select count(t.loan_id) from INSURANCE_AMOUNT_PAYABLE t where t.loan_id='" + request.loan_id + "' and t.status ='2'";
                        //int loan_id_count = objDbConnectionHandler.GetRecord<int>(QUERY, DbConnectionHandler.SQLMode.Query, null);
                        //if (loan_id_count > 0)
                        //{
                            string query = "select max(t.request_id) from INSURANCE_AMOUNT_PAYABLE t where t.status = '2' and t.loan_id ='" + request.loan_id + "' ";
                                string request_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                                string query1 = "select t.loan_id,t.application_id,t.state_name,t.loan_date,t.customer_name,t.address,t.age,t.dob,t.gender,t.dealer_name,t.nominee_name,t.nominee_dob,t.nominee_gender,t.relation_name,t.sum_assured_tenure,t.sum_assured_amt,t.premium_amt,t.bank_name,t.bnk_account_no,t.ifsc_code,t.paymode,t.sub_acc,t.remarks,t.enter_by,t.enter_date,t.approved_by,t.approved_date,t.approval_remark,t.request_id,t.enter_name,t.approver_name,t.loan_from_date,t.loan_to_date from insurance_amount_payable t where t.loan_id = '" + request.loan_id + "' and t.request_id ='"+ request_id + "'";
                                Response.GetInsurancePayableList = objDbConnectionHandler.GetRecords<GetInsurancePayableProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                                if (Response.GetInsurancePayableList == null || Response.GetInsurancePayableList.Count == 0)
                                {
                                    Response.status.code = APIStatus.failed;
                                    Response.status.message = "No data found";
                                    Response.status.flag = ProcessStatus.success;
                                }
                                else
                                {
                                    Response.status.code = APIStatus.success;
                                    Response.status.message = "Success";
                                    Response.status.flag = ProcessStatus.success;
                                }
                            
                        }
                        else
                        {
                            Response.status.code = APIStatus.failed;
                            Response.status.message = "No data found";
                            Response.status.flag = ProcessStatus.success;
                        }
                    }


                if (request.flag == 2)
                {
                    string query10 = "select count(*) from INSURANCE_AMOUNT_PAYABLE t where t.request_id='" + request.request_id + "' and t.status =2";
                    int requests = objDbConnectionHandler.GetRecord<int>(query10, DbConnectionHandler.SQLMode.Query, null);
                    if (requests > 0)
                    {
                        
                        string query = "select count(*) from INSURANCE_AMOUNT_PAYABLE t where t.status = '2' and t.request_id ='" + request.request_id + "' ";
                        string request_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);


                        string query1 = "select t.loan_id,t.application_id,t.state_name,t.loan_date,t.customer_name,t.address,t.age,t.dob,t.gender,t.dealer_name,t.nominee_name,t.nominee_dob,t.nominee_gender,t.relation_name,t.sum_assured_tenure,t.sum_assured_amt,t.premium_amt,t.bank_name,t.bnk_account_no,t.ifsc_code,t.paymode,t.sub_acc,t.remarks,t.enter_by,t.enter_date,t.approved_by,t.approved_date,t.approval_remark,t.request_id,t.enter_name,t.approver_name,t.loan_from_date,t.loan_to_date from insurance_amount_payable t where t.request_id = '" + request.request_id + "' and t.status ='2'";
                        Response.GetInsurancePayableList = objDbConnectionHandler.GetRecords<GetInsurancePayableProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                        if (Response.GetInsurancePayableList == null || Response.GetInsurancePayableList.Count == 0)
                        {
                            Response.status.code = APIStatus.failed;
                            Response.status.message = "No data found";
                            Response.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Success";
                            Response.status.flag = ProcessStatus.success;
                        }
                    }

                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "No data found";
                        Response.status.flag = ProcessStatus.success;
                    }
                    


                }


            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }

        public GDDVResponse DDV(DDVRequest request)
        {
            GDDVResponse Response = new GDDVResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.product_id == 42 || request.product_id == 43 || request.product_id == 44 || request.product_id == 45 || request.product_id == 46 || request.product_id == 10)
                {
                    string query = "select * from macom_ddv_yesterday t join LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join DEALER_MASTER m on q.insurance_provider = m.dealer_id join loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id where l.loan_id = '" + request.loan_id + "'";
                    Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                if (request.product_id == 11 || request.product_id == 12 || request.product_id == 13)
                {
                    string query = " select * from cv_auto_ddv t join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join cv_los.loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id where  l.loan_id = '" + request.loan_id + "'";
                    Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                if (Response.DDVList == null || Response.DDVList.Count == 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }

        public PaymentReversalResponse PaymentReversal(PaymentReversalRequest request)
        {
            PaymentReversalResponse Response = new PaymentReversalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                foreach (var PaymentReversal in request.PaymentReversalList)
                {
                    //string query9 = "select count(*) from INSURANCE_AMOUNT_PAYABLE t where LOAN_ID = '" + PaymentReversal.LoanId + "' and request_id = '" + PaymentReversal.request_id + "' and status =1";
                    //int approve = objDbConnectionHandler.GetRecord<int>(query9, DbConnectionHandler.SQLMode.Query, null);
                    //if(approve > 0)
                    //{
                    //    Response.status.code = APIStatus.failed;
                    //    Response.status.message = "Already Approved";
                    //    Response.status.flag = ProcessStatus.failed;
                    //    return Response;
                    //}
                        string Query7 = "update insurance_amount_payable t set t.app_status ='1' where t.loan_id='"+ PaymentReversal.LoanId+ "' and t.request_id='"+ PaymentReversal.request_id+ "'";
                      int app_status = objDbConnectionHandler.ExecuteNonQuery(Query7, DbConnectionHandler.SQLMode.Query, null);

                       string query6 = "select nvl(t.enter_by, '0') from INSURANCE_AMOUNT_PAYABLE t where LOAN_ID = '" + PaymentReversal.LoanId + "' and request_id = '" + PaymentReversal.request_id + "'";
                        string enterby = objDbConnectionHandler.GetRecord<string>(query6, DbConnectionHandler.SQLMode.Query, null);
                        if (enterby.ToString() == PaymentReversal.Enter_By)
                        {
                            Response.status.code = APIStatus.failed;
                            Response.status.message = "Maker and Author should not be same";
                            Response.status.flag = ProcessStatus.failed;
                            return Response;
                        }


                     
                    
                }
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("BranchId", request.PaymentReversalList[0].Branch_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("FirmId", request.PaymentReversalList[0].Firm_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", request.PaymentReversalList[0].LoanId, DbType.String, ParameterDirection.Input, 25);
                param1.Add("requestid", request.PaymentReversalList[0].request_id, DbType.String, ParameterDirection.Input, 25);
                param1.Add("desicionId", request.PaymentReversalList[0].desicionId, DbType.String, ParameterDirection.Input, 25);
                param1.Add("Approvedby", request.PaymentReversalList[0].Approvedby, DbType.String, ParameterDirection.Input, 25);
                param1.Add("Approvedremarks", request.PaymentReversalList[0].Approvedremarks, DbType.String, ParameterDirection.Input, 25);
                param1.Add("Approvername", request.PaymentReversalList[0].Approvername, DbType.String, ParameterDirection.Input, 25);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 2000);
                param1.Add("Status", null, DbType.Int32, ParameterDirection.Output, 10);
                objDbConnectionHandler.ExecuteNonQuery("sp_Loan_insurance_Approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                int status = param1.Get<int>("Status");
                if (status == 1)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = param1.Get<string>("OutputMessage");
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = param1.Get<string>("OutputMessage"); ;
                    Response.status.flag = ProcessStatus.failed;
                }
            }

            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }


        public PaymentReversalResponse PaymentReversal1(PaymentReversalRequest1 request)
        {
            PaymentReversalResponse response = new PaymentReversalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                foreach (var PaymentReversal1 in request.PaymentReversal1List)
                {
                    //string query9 = "select count(*) from INSURANCE_payment_cancel t where LOAN_ID = '" + PaymentReversal1.loan_Id + "' and Payment_cancel_id = '" + PaymentReversal1.Payment_cancel_id + "' and status =1";
                    //int approve = objDbConnectionHandler.GetRecord<int>(query9, DbConnectionHandler.SQLMode.Query, null);
                    //if (approve > 0)
                    //{
                    //    response.status.code = APIStatus.failed;
                    //    response.status.message = "Already Approved";
                    //    response.status.flag = ProcessStatus.failed;
                    //    return response;
                    //}

                    //string query3 = "select t.value from key_master t where t.key_id = 97 and t.firm_id = 1 and t.branch_id = 0 and t.module_id = 4";
                    //int cancel_id = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);
                    string query = "select nvl(t.enter_by, '0') from INSURANCE_payment_cancel t where LOAN_ID = '" + PaymentReversal1.loan_Id + "' and cancel_id = '" + PaymentReversal1.cancel_id + "'";
                    string enterby = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == PaymentReversal1.Enter_By)
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Maker and Author should not be same";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }

                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("LoanId", PaymentReversal1.loan_Id, DbType.String, ParameterDirection.Input, 25);
                    param1.Add("Payment_cancel_id", PaymentReversal1.Payment_cancel_id, DbType.Int32, ParameterDirection.Input, 4);
                    param1.Add("EnteredBy", PaymentReversal1.Enter_By, DbType.String, ParameterDirection.Input, 10);
                    param1.Add("CancelId", PaymentReversal1.cancel_id, DbType.Int32, ParameterDirection.Input, 20);
                    param1.Add("flag", PaymentReversal1.flag, DbType.Int32, ParameterDirection.Input);
                    param1.Add("appstatus", PaymentReversal1.appstatus, DbType.Int32, ParameterDirection.Input, 20);
                    param1.Add("Approvalremarks", PaymentReversal1.approval_remark, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("Approvedby", PaymentReversal1.approved_by, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("approvedname", PaymentReversal1.approver_name, DbType.String, ParameterDirection.Input, 4000);
                    param1.Add("outputmessage", null, DbType.String, ParameterDirection.Output, 4000);
                    param1.Add("status", null, DbType.Int32, ParameterDirection.Output, 10);
                    objDbConnectionHandler.ExecuteNonQuery("sp_Loan_Payt_Cancel_Approval", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    int outMessage = param1.Get<int>("status");
                    string outPutmsg = param1.Get<string>("outputmessage");
                    if (outMessage == 1)
                    {
                        response.status.code = APIStatus.success;
                        response.status.message = param1.Get<string>("outputmessage").ToString();
                        response.status.flag = ProcessStatus.success;
                    }

                    else
                    {

                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.status.flag = ProcessStatus.failed;
                    }
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }


        public GDDVResponse DDV1(DDV1Request request)
        {
            GDDVResponse Response = new GDDVResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.product_id == 42 || request.product_id == 43 || request.product_id == 44 || request.product_id == 45 || request.product_id == 46 || request.product_id == 10)
                {
                    string query = "select * from macom_ddv_yesterday t join LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join DEALER_MASTER m on q.insurance_provider = m.dealer_id join loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id where m.dealer_id = '" + request.dealer_id + "' and l.loan_date between to_date('" + request.from_date + "','dd-mm-yyyy') and to_date('" + request.to_date + "','dd-mm-yyyy') ";
                    Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                if (request.product_id == 11 || request.product_id == 12 || request.product_id == 13)
                {
                    string Query = " select * from cv_auto_ddv t join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join cv_los.loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id where  m.dealer_id = '" + request.dealer_id + "' and l.loan_date between to_date('" + request.to_date + "','dd-mm-yyyy') and to_date('" + request.to_date + "','dd-mm-yyyy')";
                    Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                }

                if (Response.DDVList == null || Response.DDVList.Count == 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }


        public GDDVResponse DDV2(DDV2Request request)
        {
            GDDVResponse Response = new GDDVResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.product_id == 42 || request.product_id == 43 || request.product_id == 44 || request.product_id == 45 || request.product_id == 46 || request.product_id == 10)
                {
                    string query = "select * from macom_ddv_yesterday t join LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join DEALER_MASTER m on q.insurance_provider = m.dealer_id join loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id join insurance_amount_payable i on i.application_id = t.application_id where i.request_id = '" + request.request_id + "'";
                    Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }

                if (request.product_id == 11 || request.product_id == 12 || request.product_id == 13)
                {
                    string Query = "select * from cv_auto_ddv t join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join cv_los.loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id join insurance_amount_payable i on i.application_id = t.application_id where i.request_id ='" + request.request_id + "'";
                    Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                }

                if (Response.DDVList == null || Response.DDVList.Count == 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }



        public GDDVResponse DDV3(DDV3Request request)
        {
            GDDVResponse Response = new GDDVResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.flag == 1)
                {
                    if (request.product_id == 42 || request.product_id == 43 || request.product_id == 44 || request.product_id == 45 || request.product_id == 46 || request.product_id == 10)
                    {
                        string query = "select * from macom_ddv_yesterday t join LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join DEALER_MASTER m on q.insurance_provider = m.dealer_id join loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id join insurance_amount_payable i on i.application_id = t.application_id where i.payment_cancel_id = '" + request.request_id + "'";
                        Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    }

                    if (request.product_id == 11 || request.product_id == 12 || request.product_id == 13)
                    {
                        string Query = "select * from cv_auto_ddv t join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join cv_los.loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id join insurance_amount_payable i on i.application_id = t.application_id where i.payment_cancel_id ='" + request.request_id + "'";
                        Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                    }
                }
                if (request.flag == 2)
                {
                    if (request.product_id == 42 || request.product_id == 43 || request.product_id == 44 || request.product_id == 45 || request.product_id == 46 || request.product_id == 10)
                    {
                        string query = "select * from macom_ddv_yesterday t join LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join DEALER_MASTER m on q.insurance_provider = m.dealer_id join loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id join insurance_amount_payable i on i.application_id = t.application_id where i.loan_id = '" + request.loan_id + "'";
                        Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    }

                    if (request.product_id == 11 || request.product_id == 12 || request.product_id == 13)
                    {
                        string Query = "select * from cv_auto_ddv t join cv_los.LOAN_QUOTPDD_DTL q on q.application_id = t.application_id join cv_los.DEALER_MASTER m on q.insurance_provider = m.dealer_id join cv_los.loan_master l on t.application_id = l.application_id and t.loan_account_no = l.loan_id join insurance_amount_payable i on i.application_id = t.application_id where i.loan_id ='" + request.loan_id + "'";
                        Response.DDVList = objDbConnectionHandler.GetRecords<DDVProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                    }
                }
                if (Response.DDVList == null || Response.DDVList.Count == 0)
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }


        public PaymentCancelResponse PaymentCancelRequest(PaymentCancelRequest request)
        {
            PaymentCancelResponse response = new PaymentCancelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                string query3 = "select t.value from key_master t where t.key_id = 97 and t.firm_id = 1 and t.branch_id = 0 and t.module_id = 4";
                int cancel_id = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);
                foreach (var insurance in request.CancelList)
                {
                    //string QUERY = " select count(*) from INSURANCE_payment_cancel t where t.loan_id='" + insurance.loan_id + "' and t.premium_amt ='" + insurance.premium_amt + "'";
                    //int loan_id_count = objDbConnectionHandler.GetRecord<int>(QUERY, DbConnectionHandler.SQLMode.Query, null);
                    //if (loan_id_count == 0)
                    //{
                    string query11 = "select count(*) from INSURANCE_payment_cancel t where t.loan_id='" + insurance.loan_id + "' and t.status ='2' ";
                    int already_req = objDbConnectionHandler.GetRecord<int>(query11, DbConnectionHandler.SQLMode.Query, null);
                    if (already_req > 0)
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Already Requested";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                    string query5 = "select t.request_id from insurance_amount_payable t where t.loan_id='" + insurance.loan_id + "'";
                    int Payment_cancel_id = objDbConnectionHandler.GetRecord<int>(query5, DbConnectionHandler.SQLMode.Query, null);

                        //int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*)  from INSURANCE_payment_cancel t where t.loan_id='" + insurance.loan_id + "' and t.status=1 and t.PAYMENT_CANCEL_ID=" + Payment_cancel_id + "", DbConnectionHandler.SQLMode.Query, null);
                        //if (count > 0)
                        //{
                        //    response.status.code = APIStatus.failed;
                        //    response.status.message = "Already Payment Cancel Requested";
                        //    response.status.flag = ProcessStatus.failed;
                        //    return response;
                        //}



                        string Query = "insert into INSURANCE_payment_cancel ( loan_id, application_id, loan_date, customer_name, address, age, dob, gender, dealer_name, nominee_name, nominee_dob, nominee_gender, relation_name, sum_assured_tenure, sum_assured_amt, premium_amt, bank_name, bnk_account_no, ifsc_code, sub_acc, enter_by, enter_date, enter_name, status, product_id, state_name, payment_cancel_id, utr_no, payment_mode, cancel_reason ,remarks,cancel_id,check_ref_no) values ('" + insurance.loan_id + "','" + insurance.application_id + "','" + insurance.loan_date + "','" + insurance.customer_name + "','" + insurance.address + "','" + insurance.age + "','" + insurance.dob + "','" + insurance.gender + "','" + insurance.dealer_name + "','" + insurance.nominee_name + "','" + insurance.nominee_dob + "','" + insurance.nominee_gender + "','" + insurance.relation_name + "','" + insurance.sum_assured_tenure + "','" + insurance.sum_assured_amt + "','" + insurance.premium_amt + "','" + insurance.bank_name + "','" + insurance.bnk_account_no + "','" + insurance.ifsc_code + "','" + insurance.sub_acc + "','" + insurance.enter_by + "','" + insurance.enter_date + "','" + insurance.enter_name + "','" + insurance.status + "','" + insurance.product_id + "','" + insurance.state_name + "'," + Payment_cancel_id + ",'" + insurance.utr_no + "','" + insurance.payment_mode + "','" + insurance.cancel_reason + "','" + insurance.remarks + "'," + cancel_id + ",'"+insurance.check_ref_no+"')";
                        // response.Cancel1List = objDbConnectionHandler.GetRecords<PaymentCancelProperties>(Query, DbConnectionHandler.SQLMode.Query, null);
                        int result = objDbConnectionHandler.ExecuteNonQuery(Query, DbConnectionHandler.SQLMode.Query, null);

                    //}
                    //else
                    //{
                    //    response.status.code = APIStatus.failed;
                    //    response.status.message = "Already requested";
                    //    response.status.flag = ProcessStatus.success;
                    //}
                }
                    string query = "update KEY_MASTER t set value= value+1  where t.firm_id=1 and t.branch_id=0 and t.module_id=4 and t.key_id=97 ";
                        int cnt1 = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);

                        response.status.code = APIStatus.success;
                        response.status.message = "Requested successfully";
                        response.status.flag = ProcessStatus.success;
                    
                   

                
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }



        public GetPaymentCancelResponse GetPaymentCancelRequest(GetPaymentCancelRequest request)
        {
            GetPaymentCancelResponse response = new GetPaymentCancelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.flag == 1)
                {
                    
                        string Query2 = "select count(*) from INSURANCE_payment_cancel t where t.loan_id='" + request.loan_id + "'";
                        int loanid_count = objDbConnectionHandler.GetRecord<int>(Query2, DbConnectionHandler.SQLMode.Query, null);
                        if (loanid_count > 0)
                        {
                        //string QUERY = "select count(*) from INSURANCE_payment_cancel t where t.loan_id='" + request.loan_id + "' and t.status ='2' ";
                        //int loan_id_count = objDbConnectionHandler.GetRecord<int>(QUERY, DbConnectionHandler.SQLMode.Query, null);
                        //if (loan_id_count == 0)
                        //{

                            string query = "select max(t.payment_cancel_id) from INSURANCE_payment_cancel t where t.status = '2' and t.loan_id ='" + request.loan_id + "' ";
                                string payment_cancel_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);


                                string query1 = "SELECT loan_id, application_id, loan_date, customer_name, address, age, dob, gender, dealer_name, nominee_name, nominee_dob, nominee_gender, relation_name, sum_assured_tenure, sum_assured_amt, premium_amt, bank_name,remarks, bnk_account_no, ifsc_code, sub_acc, enter_by, enter_date, enter_name, status, product_id, state_name, product_name, payment_cancel_id, utr_no, payment_mode, cancel_reason,cancel_id FROM INSURANCE_payment_cancel WHERE loan_id ='" + request.loan_id + "' and payment_cancel_id ='"+ payment_cancel_id + "'";
                                response.GetList = objDbConnectionHandler.GetRecords<GetPaymentCancelProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                                if (response.GetList == null || response.GetList.Count == 0)
                                {
                                    response.status.code = APIStatus.failed;
                                    response.status.message = "No data found";
                                    response.status.flag = ProcessStatus.success;
                                }
                                else
                                {
                                    response.status.code = APIStatus.success;
                                    response.status.message = "Success";
                                    response.status.flag = ProcessStatus.success;
                                }
                        //}
                        //else
                        //{
                        //    response.status.code = APIStatus.failed;
                        //    response.status.message = "Already Requested";
                        //    response.status.flag = ProcessStatus.success;
                        //}
                    }
                        else
                        {
                            response.status.code = APIStatus.failed;
                            response.status.message = "No data found";
                            response.status.flag = ProcessStatus.success;
                        }
                    }
                    
                
                if (request.flag == 2)
                {
                   
                        string Query2 = "select count(*) from INSURANCE_payment_cancel t where t.payment_cancel_id='" + request.payment_cancel_id + "'";
                        int payment_cancel_id_count = objDbConnectionHandler.GetRecord<int>(Query2, DbConnectionHandler.SQLMode.Query, null);
                        if (payment_cancel_id_count > 0)
                        {
                            string QUERY1 = "select count(*) from INSURANCE_payment_cancel t where t.payment_cancel_id='" + request.payment_cancel_id + "' and t.status ='2'";
                            int loan_id_count1 = objDbConnectionHandler.GetRecord<int>(QUERY1, DbConnectionHandler.SQLMode.Query, null);
                            if (loan_id_count1 > 0)
                            {
                                //string query = "select count(t.payment_cancel_id) from INSURANCE_payment_cancel t where t.status = '2' and t.payment_cancel_id ='" + request.payment_cancel_id + "' ";
                                //string payment_cancel_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);



                                string query1 = "SELECT loan_id, application_id, loan_date, customer_name, address, age, dob, gender, dealer_name, nominee_name, nominee_dob, nominee_gender, relation_name, sum_assured_tenure, sum_assured_amt, premium_amt, bank_name,remarks, bnk_account_no, ifsc_code, sub_acc, enter_by, enter_date, enter_name, status, product_id, state_name, product_name, payment_cancel_id, utr_no, payment_mode, cancel_reason,cancel_id FROM INSURANCE_payment_cancel WHERE payment_cancel_id ='" + request.payment_cancel_id + "'";
                                response.GetList = objDbConnectionHandler.GetRecords<GetPaymentCancelProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                                if (response.GetList == null || response.GetList.Count == 0)
                                {
                                    response.status.code = APIStatus.failed;
                                    response.status.message = "No data found";
                                    response.status.flag = ProcessStatus.success;
                                }
                                else
                                {
                                    response.status.code = APIStatus.success;
                                    response.status.message = "Success";
                                    response.status.flag = ProcessStatus.success;
                                }
                            }
                            else
                            {
                                response.status.code = APIStatus.failed;
                                response.status.message = "Already approved";
                                response.status.flag = ProcessStatus.success;
                            }
                        }
                        else
                        {
                            response.status.code = APIStatus.failed;
                            response.status.message = "No data found";
                            response.status.flag = ProcessStatus.success;
                        }

                   
                }
            }

            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }

        public PaymentCancelSearchResponse PaymentCancelSearch(PaymentCancelSearchRequest request)
        {
            PaymentCancelSearchResponse response = new PaymentCancelSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                if (request.flag == 1)
                {
                    string Query1 = "select case when t.status = 1 then 'Cancel Approved' when t.status = 2 then 'Cancel Requested' when t.status = 3 then 'Cancel Rejected' end as payment_status from insurance_payment_cancel t where t.loan_id = '" + request.loan_id + "' and t.status in (1,2,3)";
                    response.StatusList = objDbConnectionHandler.GetRecords<PaymentStatusProperties>(Query1, DbConnectionHandler.SQLMode.Query, null);

                }
                if (request.flag == 2)
                {
                    string Query1 = "select case when t.status = 1 then 'Approved' when t.status = 2 then 'Requested' when t.status = 3 then 'Rejected' end as payment_status from insurance_amount_payable t where t.loan_id = '" + request.loan_id + "' and t.status in (1,2,3)";
                    response.StatusList = objDbConnectionHandler.GetRecords<PaymentStatusProperties>(Query1, DbConnectionHandler.SQLMode.Query, null);

                }
                if (request.flag == 3)
                {
                    string Query1 = "select case when t.status = 1 then 'Cancel Approved' when t.status = 2 then 'Cancel Requested' when t.status = 3 then 'Cancel Rejected' end as payment_status from insurance_payment_cancel t where t.payment_cancel_id = '" + request.payment_cancel_id + "' and t.status in (1,2,3)";
                    response.StatusList = objDbConnectionHandler.GetRecords<PaymentStatusProperties>(Query1, DbConnectionHandler.SQLMode.Query, null);

                }
                
    
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;


            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }


        public GetInsurancePayableResponse GetInsurancePayable1(GetInsurancePayableRequest request)
        {
            GetInsurancePayableResponse Response = new GetInsurancePayableResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.flag == 1)
                {
                    
                    string query = "select max(t.request_id) from INSURANCE_AMOUNT_PAYABLE t where t.status = '1' and t.loan_id ='" + request.loan_id + "' ";
                    string request_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                    string query1 = "select t.loan_id,t.application_id,t.state_name,t.loan_date,t.customer_name,t.address,t.age,t.dob,t.gender,l.dealer_name,t.nominee_name,t.nominee_dob,t.nominee_gender,t.relation_name,t.sum_assured_tenure,t.sum_assured_amt,t.premium_amt,t.bank_name,t.bnk_account_no,t.ifsc_code,t.paymode,t.sub_acc,t.remarks,t.enter_by,t.enter_date,t.approved_by,t.approved_date,t.approval_remark,t.request_id,t.enter_name,t.approver_name,t.product_id from insurance_amount_payable t join insurance_dealer_acc l on t.product_id = l.product_id where t.loan_id = '" + request.loan_id + "'";
                    Response.GetInsurancePayableList = objDbConnectionHandler.GetRecords<GetInsurancePayableProperties>(query1, DbConnectionHandler.SQLMode.Query, null);

                }
                if (request.flag == 2)
                {
                    string query = "select count(*) from INSURANCE_AMOUNT_PAYABLE t where t.status = '1' and t.request_id ='" + request.request_id + "' ";
                    string request_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);


                    string query1 = "select t.loan_id,t.application_id,t.state_name,t.loan_date,t.customer_name,t.address,t.age,t.dob,t.gender,l.dealer_name,t.nominee_name,t.nominee_dob,t.nominee_gender,t.relation_name,t.sum_assured_tenure,t.sum_assured_amt,t.premium_amt,t.bank_name,t.bnk_account_no,t.ifsc_code,t.paymode,t.sub_acc,t.remarks,t.enter_by,t.enter_date,t.approved_by,t.approved_date,t.approval_remark,t.request_id,t.enter_name,t.approver_name,t.product_id from insurance_amount_payable t join insurance_dealer_acc l on t.product_id = l.product_id where t.request_id = '" + request.request_id + "'";
                    Response.GetInsurancePayableList = objDbConnectionHandler.GetRecords<GetInsurancePayableProperties>(query1, DbConnectionHandler.SQLMode.Query, null);



                }
                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;
            }

            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }


        public PaymentCancelReasonResponse PaymentCancelReason(PaymentCancelReasonRequest request)
        {
            PaymentCancelReasonResponse Response = new PaymentCancelReasonResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {


                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;

            }


            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }



        public GetPaymentCancelResponse GetPaymentCancelViewer(GetPaymentCancelRequest request)
        {
            GetPaymentCancelResponse response = new GetPaymentCancelResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                if (request.flag == 1)
                {
                    
                    string query15 = "select max(t.payment_cancel_id) from INSURANCE_payment_cancel t where t.loan_id ='" + request.loan_id + "' ";
                    string payment_cancel_id = objDbConnectionHandler.GetRecord<string>(query15, DbConnectionHandler.SQLMode.Query, null);


                    string query17 = "SELECT loan_id, application_id, loan_date, customer_name, address, age, dob, gender, dealer_name, nominee_name, nominee_dob, nominee_gender, relation_name, sum_assured_tenure, sum_assured_amt, premium_amt, bank_name, remarks, bnk_account_no, ifsc_code, sub_acc, enter_by, enter_date, enter_name, status, product_id, state_name, product_name, payment_cancel_id, utr_no, payment_mode, cancel_reason, cancel_id, approved_by,t.approved_date,t.approval_remark,t.approver_name FROM INSURANCE_payment_cancel t WHERE loan_id ='" + request.loan_id + "'";
                    response.GetList = objDbConnectionHandler.GetRecords<GetPaymentCancelProperties>(query17, DbConnectionHandler.SQLMode.Query, null);
                }

            
                     if (request.flag == 2)
            {
                string query = "select count(*) from insurance_amount_payable t where t.loan_id = '" + request.loan_id + "'";
                    string request_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);



                    string query1 = "SELECT t.loan_id, t.application_id, t.loan_date, t.customer_name, t.address, t.age, t.dob, t.gender, t.dealer_name, t.nominee_name, t.nominee_dob, t.nominee_gender, t.relation_name, t.sum_assured_tenure, t.sum_assured_amt, t.premium_amt, t.bank_name, t.remarks, t.bnk_account_no, t.ifsc_code, t.sub_acc, t.enter_by, t.enter_date, t.enter_name, t.status, t.product_id, t.state_name, t.product_name, t.request_id, t.paymode, t.approved_by, t.approved_date, t.approval_remark, t.approver_name FROM insurance_amount_payable t WHERE loan_id = '" + request.loan_id + "'";
                    response.Get1List = objDbConnectionHandler.GetRecords<GetPaymentCancel1Properties>(query1, DbConnectionHandler.SQLMode.Query, null);

            }
        
                
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                
            }



            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }



        public DatewisereportResponse Datewisereport(DatewisereportRequest request)
        {
            DatewisereportResponse response = new DatewisereportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                string query = "select t.loan_id,t.premium_amt,p.product_name,t.request_id batch_id from INSURANCE_AMOUNT_PAYABLE t join product_master p on t.product_id = p.product_id where to_date(t.enter_date,'dd-mm-yyyy') between to_date('" + request.from_date + "','dd-mm-yyyy') and to_date('" + request.to_date+"','dd-mm-yyyy') and t.status =2";
                response.DatewisereportList = objDbConnectionHandler.GetRecords<DatewisereportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (response.DatewisereportList == null || response.DatewisereportList.Count == 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }


        public DatewisereportResponse Datewisereport1(DatewisereportRequest request)
        {
            DatewisereportResponse response = new DatewisereportResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                string query = "select t.loan_id,t.premium_amt,p.product_name,t.payment_cancel_id batch_id from insurance_payment_cancel t join product_master p on t.product_id = p.product_id where to_date(t.enter_date,'dd-mm-yyyy') between to_date('" + request.from_date + "','dd-mm-yyyy') and to_date('" + request.to_date + "','dd-mm-yyyy') and t.status =2";
                response.DatewisereportList = objDbConnectionHandler.GetRecords<DatewisereportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (response.DatewisereportList == null || response.DatewisereportList.Count == 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }



        public ProductsResponse Products(ProductsRequest request)
        {
            ProductsResponse response = new ProductsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {

                string query = "select t.product_name,t.product_id from product_master t where t.status_id =1 ";
                response.ProductsList = objDbConnectionHandler.GetRecords<ProductsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (response.ProductsList == null || response.ProductsList.Count == 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }

        public BankdetailsResponse Bankdetails(BankdetailsRequest request)
        {
            BankdetailsResponse response = new BankdetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            try
            {
                string query = "select l.loan_id t.bnk_account_no,t.bank_name,t.ifsc_code,t.dealer_name from insurance_dealer_acc t join insurance_amount_payable l on t.product_id =l.product_id ";
                response.BankdetailsList = objDbConnectionHandler.GetRecords<BankdetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (response.BankdetailsList == null || response.BankdetailsList.Count == 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
            }

            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.status.flag = ProcessStatus.failed;
                return response;
            }
            return response;
        }
            }
}



