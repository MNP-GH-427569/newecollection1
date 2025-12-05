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
using static LMSAPI.V1.Models.Properties.hospitalinsuranceproperties;

namespace LMSAPI.V1.BLL
{
    public class InsuranceClaimsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public InsuranceClaimsResponse Dropdown(InsuranceClaimsRequest request)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            InsuranceClaimsResponse response = new InsuranceClaimsResponse();
            try
            {
                if (request.flag == 1)
                {

                    //response.customer_name = objDbConnectionHandler.GetRecord<string>("select a.customer_name from loan_master a, Life_InsuranceClaim t where t.status_id  not in (1, 2) and a.loan_id = t.loan_id and a.loan_id ='" + request.loan_id + "' union select a.customer_name from loan_master a where a.loan_id='" + request.loan_id + "' ", DbConnectionHandler.SQLMode.Query, null);
                    response.custname = objDbConnectionHandler.GetRecords<ClaimsProperties>("select a.customer_name, b.customer_name Coapplicant from loan_master a, loan_applicants_dtl b, Life_InsuranceClaim c where a.loan_id ='" + request.loan_id + "' and c.status_id not in (1,2,4) and a.loan_id = c.loan_id and b.applicant_type='C' and a.application_id = b.application_id UNION select a.customer_name, b.customer_name from loan_master a, loan_applicants_dtl b WHERE a.application_id = b.application_id and a.loan_id = '" + request.loan_id + "' ", DbConnectionHandler.SQLMode.Query, null);
                    response.sendbackinsurancedoc = objDbConnectionHandler.GetRecords<sendbackdocproperties>("select t.send_back_remarks,t.credit_shield_application_form,t.claim_form,t.death_certificate,t.nominee_banking,t.nominee_kyc,t.cause_of_death_certificate,t.police_records_fir,t.post_morterm_report,t.others from Life_InsuranceClaim t  where  t.loan_id='" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (response.custname != null)
                    {
                        response.droplist = objDbConnectionHandler.GetRecords<InsuranceClaimsProperties>("select t.applicant_type,t.cause_of_death from insurance_drops t ", DbConnectionHandler.SQLMode.Query, null);

                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success ";
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "No Data Found";
                    }
                }
                else if (request.flag == 2)
                {
                   // response.customer_name = objDbConnectionHandler.GetRecord<string>("select a.customer_name from loan_master a,hospital_insurance_claim t where a.loan_id='" + request.loan_id + "'and t.status_id not in(1,2)and a.loan_id=t.loan_id UNION select a.customer_name from loan_master a WHERE a.loan_id ='" + request.loan_id + "' ", DbConnectionHandler.SQLMode.Query, null);
                    response.custname = objDbConnectionHandler.GetRecords<ClaimsProperties>("select a.customer_name, b.customer_name Coapplicant from loan_master a, loan_applicants_dtl b, Life_InsuranceClaim c where a.loan_id ='" + request.loan_id + "' and c.status_id not in (1,2,4) and a.loan_id = c.loan_id and b.applicant_type='C' and a.application_id = b.application_id UNION select a.customer_name, b.customer_name from loan_master a, loan_applicants_dtl b WHERE a.application_id = b.application_id and a.loan_id = '" + request.loan_id + "' ", DbConnectionHandler.SQLMode.Query, null);
                    response.sendbackhospildoc = objDbConnectionHandler.GetRecords<sendbackhospproperties>("select t.send_back_remarks,t.hospi_claim_form,t.hospital_bills,t.nominee_banking,t.nominee_kyc,t.personal_accident_claim_form,t.ckyc_form,t.death_certificate,t.others,t.HOSPITAL_DISCHARGE_CARD,t.FIR_REPORT,t.POST_MORTERM_REPORT  from hospital_insurance_claim t  where  t.loan_id='" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

                    if (response.custname != null)
                    {
                        response.droplist = objDbConnectionHandler.GetRecords<InsuranceClaimsProperties>("select t.applicant_type,t.cause_of_death from insurance_drops t ", DbConnectionHandler.SQLMode.Query, null);

                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "No Data Found";
                    }
                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Add Flag🚩";
                }
               


            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;

            }

            return response;
        }

        public InsuranceinsertResponce insertData(InsuranceinsertRequest request)
        {
            InsuranceinsertResponce responce = new InsuranceinsertResponce();

            try
            {
                

                if (request.flag == 1)
                {
                   
                        string query = "update Life_InsuranceClaim t set t.insurance_claims='" + request.Insurance_claims + "',t.applicant_type='" + request.applicant_type + "',t.customer_name='" + request.Customer_Name + "',t.date_of_death=To_date('" + request.Date_of_Death + "','DD/MM/YYYY'),t.cause_of_death='" + request.Cause_of_Death + "',t.MAKER_REMARKS='" + request.MAKER_REMARKS + "',t.MAKER_BY='" + request.MAKER_BY + "',t.MAKER_ON=sysdate,t.CAUSE_OF_DEATH_OTHER='" + request.CAUSE_OF_DEATH_OTHER + "',t.status_id=1 where t.loan_id='" + request.Loan_id + "'";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {
                            responce.status.flag = ProcessStatus.success;
                            responce.status.code = APIStatus.success;
                            responce.status.message = "Success and data inserted";


                        }
                    else
                    {
                        responce.status.flag = ProcessStatus.failed;
                        responce.status.code = APIStatus.failed;
                        responce.status.message = "Invalid Data";
                    }

                }
                else if (request.flag == 2)
                {
                   
                        string query = "update hospital_insurance_claim t set t.insurance_claims='" + request.Insurance_claims + "',t.applicant_type='" + request.applicant_type + "',t.customer_name='" + request.Customer_Name + "',t.date_of_death=to_date('" + request.Date_of_Death + "','dd/mm/yyyy'),t.cause_of_death='" + request.Cause_of_Death + "',t.MAKER_REMARKS='" + request.MAKER_REMARKS + "',t.MAKER_BY='" + request.MAKER_BY + "',t.MAKER_ON=sysdate,t.CAUSE_OF_DEATH_OTHER='" + request.CAUSE_OF_DEATH_OTHER + "',t.status_id=1  where t.loan_id='" + request.Loan_id + "'";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {
                            responce.status.flag = ProcessStatus.success;
                            responce.status.code = APIStatus.success;
                            responce.status.message = "Success and data inserted";


                        }
                    else
                    {
                        responce.status.flag = ProcessStatus.failed;
                        responce.status.code = APIStatus.failed;
                        responce.status.message = "Invalid Data";
                    }




                }
                else
                {
                    responce.status.flag = ProcessStatus.failed;
                    responce.status.code = APIStatus.failed;
                    responce.status.message = "Add flag🚩";

                }




            }
            catch (Exception ex)
            {

                responce.status.flag = ProcessStatus.failed;
                responce.status.code = APIStatus.exception;
                responce.status.message = ex.Message;
            }

            return responce;


        }

        public InsuranceDocumentUploadResponse DocUpload(InsuranceDocumentUploadRequest request)
        {
            InsuranceDocumentUploadResponse response = new InsuranceDocumentUploadResponse();
            try
            {
                List<string> CMD = new List<string>();
                List<string> CMD1 = new List<string>();
                List<string> CMD2 = new List<string>();

                DynamicParameters dynamicParameters1 = new DynamicParameters();
                DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];

                byte[] Data = null;
                byte[] Data1 = null;
                byte[] Data2 = null;
                byte[] Data3 = null;
                byte[] Data4 = null;
                byte[] Data5 = null;
                byte[] Data6 = null;
                byte[] Data7 = null;
                byte[] Data8 = null;

                string cnt = "select  count (t.loan_id) from   Life_InsuranceClaim t  where t.loan_id='" + request.Loan_id + "'";
                int cnt_ln = objDbConnectionHandler.GetRecord<int>(cnt, DbConnectionHandler.SQLMode.Query, null);

                if (cnt_ln >1)
                {

                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "The loan is already added";
                    return response;

                }
                else if (cnt_ln == 0)
                {
                    string qry = "insert into LIFE_INSURANCECLAIM t(t.loan_id) values('" + request.Loan_id + "')";
                    int reslt = objDbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);

                    int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10017 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    CMD.Add("update Life_InsuranceClaim set REQUEST_ID=" + id + " where Loan_id = '" + request.Loan_id + "' ");

                    try
                    {
                        if (request.Credit_Shield_Application_form != null && request.Credit_Shield_Application_form != "")
                        {
                            Data = Convert.FromBase64String(request.Credit_Shield_Application_form);
                            dynamicParameters1.Add("Data", Data, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Credit_Shield_Application_form=:Data,CREDIT_SHIELD_APPLICATION_FORM_EXT='" + request.CREDIT_SHIELD_APPLICATION_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Claim_Form != null && request.Claim_Form != "")
                        {
                            Data1 = Convert.FromBase64String(request.Claim_Form);
                            dynamicParameters1.Add("Data1", Data1, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Claim_Form=:Data1,CLAIM_FORM_EXT='" + request.CLAIM_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Death_Certificate != null && request.Death_Certificate != "")
                        {
                            Data2 = Convert.FromBase64String(request.Death_Certificate);
                            dynamicParameters1.Add("Data2", Data2, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Death_Certificate=:Data2,DEATH_CERTIFICATE_EXT='" + request.DEATH_CERTIFICATE_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Nominee_Banking != null && request.Nominee_Banking != "")
                        {

                            Data3 = Convert.FromBase64String(request.Nominee_Banking);
                            dynamicParameters1.Add("Data3", Data3, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Nominee_Banking=:Data3,NOMINEE_BANKING_EXT='" + request.NOMINEE_BANKING_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Nominee_Kyc != null && request.Nominee_Kyc != "")
                        {

                            Data4 = Convert.FromBase64String(request.Nominee_Kyc);
                            dynamicParameters1.Add("Data4", Data4, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Nominee_Kyc=:Data4,NOMINEE_KYC_EXT='" + request.NOMINEE_KYC_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Cause_of_Death_Certificate != null && request.Cause_of_Death_Certificate != "")
                        {
                            Data5 = Convert.FromBase64String(request.Cause_of_Death_Certificate);
                            dynamicParameters1.Add("Data5", Data5, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Cause_of_Death_Certificate=:Data5,CAUSE_OF_DEATH_CERTIFICATE_EXT='" + request.CAUSE_OF_DEATH_CERTIFICATE_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Police_Records_FIR != null && request.Police_Records_FIR != "")
                        {
                            Data6 = Convert.FromBase64String(request.Police_Records_FIR);
                            dynamicParameters1.Add("Data6", Data6, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Police_Records_FIR=:Data6,POLICE_RECORDS_FIR_EXT='" + request.POLICE_RECORDS_FIR_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Post_Morterm_Report != null && request.Post_Morterm_Report != "")
                        {
                            Data7 = Convert.FromBase64String(request.Post_Morterm_Report);
                            dynamicParameters1.Add("Data7", Data7, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Post_Morterm_Report=:Data7,POST_MORTERM_REPORT_EXT='" + request.POST_MORTERM_REPORT_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Others != null && request.Others != "")
                        {
                            Data8 = Convert.FromBase64String(request.Others);
                            dynamicParameters1.Add("Data8", Data8, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Others=:Data8,OTHERS_EXT='" + request.OTHERS_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }



                    }
                    catch (Exception ex)
                    {
                        response.status.code = APIStatus.invalidParameterValue;
                        response.status.message = "Please provide a valid document";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }

                }
                
                else if(cnt_ln >0&&cnt_ln<2)
                {
                    
                    int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10017 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    CMD.Add("update Life_InsuranceClaim set REQUEST_ID=" + id + " where Loan_id = '" + request.Loan_id + "' ");

                    try
                    {
                        if (request.Credit_Shield_Application_form != null && request.Credit_Shield_Application_form != "")
                        {
                            Data = Convert.FromBase64String(request.Credit_Shield_Application_form);
                            dynamicParameters1.Add("Data", Data, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Credit_Shield_Application_form=:Data,CREDIT_SHIELD_APPLICATION_FORM_EXT='" + request.CREDIT_SHIELD_APPLICATION_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Claim_Form != null && request.Claim_Form != "")
                        {
                            Data1 = Convert.FromBase64String(request.Claim_Form);
                            dynamicParameters1.Add("Data1", Data1, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Claim_Form=:Data1,CLAIM_FORM_EXT='" + request.CLAIM_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Death_Certificate != null && request.Death_Certificate != "")
                        {
                            Data2 = Convert.FromBase64String(request.Death_Certificate);
                            dynamicParameters1.Add("Data2", Data2, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Death_Certificate=:Data2,DEATH_CERTIFICATE_EXT='" + request.DEATH_CERTIFICATE_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Nominee_Banking != null && request.Nominee_Banking != "")
                        {

                            Data3 = Convert.FromBase64String(request.Nominee_Banking);
                            dynamicParameters1.Add("Data3", Data3, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Nominee_Banking=:Data3,NOMINEE_BANKING_EXT='" + request.NOMINEE_BANKING_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Nominee_Kyc != null && request.Nominee_Kyc != "")
                        {

                            Data4 = Convert.FromBase64String(request.Nominee_Kyc);
                            dynamicParameters1.Add("Data4", Data4, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Nominee_Kyc=:Data4,NOMINEE_KYC_EXT='" + request.NOMINEE_KYC_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Cause_of_Death_Certificate != null && request.Cause_of_Death_Certificate != "")
                        {
                            Data5 = Convert.FromBase64String(request.Cause_of_Death_Certificate);
                            dynamicParameters1.Add("Data5", Data5, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Cause_of_Death_Certificate=:Data5,CAUSE_OF_DEATH_CERTIFICATE_EXT='" + request.CAUSE_OF_DEATH_CERTIFICATE_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Police_Records_FIR != null && request.Police_Records_FIR != "")
                        {
                            Data6 = Convert.FromBase64String(request.Police_Records_FIR);
                            dynamicParameters1.Add("Data6", Data6, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Police_Records_FIR=:Data6,POLICE_RECORDS_FIR_EXT='" + request.POLICE_RECORDS_FIR_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }
                        if (request.Post_Morterm_Report != null && request.Post_Morterm_Report != "")
                        {
                            Data7 = Convert.FromBase64String(request.Post_Morterm_Report);
                            dynamicParameters1.Add("Data7", Data7, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Post_Morterm_Report=:Data7,POST_MORTERM_REPORT_EXT='" + request.POST_MORTERM_REPORT_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Others != null && request.Others != "")
                        {
                            Data8 = Convert.FromBase64String(request.Others);
                            dynamicParameters1.Add("Data8", Data8, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update Life_InsuranceClaim set Others=:Data8,OTHERS_EXT='" + request.OTHERS_EXT + "'  where Loan_id='" + request.Loan_id + "' ");

                        }



                    }
                    catch (Exception ex)
                    {
                        response.status.code = APIStatus.invalidParameterValue;
                        response.status.message = "Please provide a valid document";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }
                

                    CMD2.Add("update key_master set value=value+1 where key_id = 10017 and firm_id = 0 and branch_id = 0 and module_id = 3");
                    dynamicParameterList2[0] = dynamicParameters1;
                
                    int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                
                if (result > 0)
                {
                    int result2 = objDbConnectionHandler.ExecuteNonQuery(CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                    int result3 = objDbConnectionHandler.ExecuteNonQuery(CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result2 > 0)
                    {
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }

                    response.status.code = APIStatus.success;
                    response.status.message = "Douments Uploaded";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                        response.status.code = APIStatus.failed;
                        response.status.message = "No Data Found";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                }
                

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
               
            }
            return response;

        }

        public ClaimCheckerFetchdataResponse Fetchdata(ClaimCheckerFetchdataRequest request)
        {
            ClaimCheckerFetchdataResponse response = new ClaimCheckerFetchdataResponse();
           // hospialClaimCheckerFetchdataResponse Response = new hospialClaimCheckerFetchdataResponse();

                try
                {
                    if (request.flag == 1)
                    {

                        response. insurancedocs = objDbConnectionHandler.GetRecords<insuranceclaimproperties>("select t.insurance_claims, t.applicant_type,t.customer_name,to_char(t.date_of_death,'DD/MM/YYYY')date_of_death,t.cause_of_death,t.cause_of_death_other,t.credit_shield_application_form,t.CREDIT_SHIELD_APPLICATION_FORM_EXT,t.claim_form,claim_form_ext,t.death_certificate,t.death_certificate_ext,t.nominee_banking,t.nominee_banking_ext,t.nominee_kyc,t.nominee_kyc_ext,t.cause_of_death_certificate,cause_of_death_certificate_ext,t.police_records_fir,police_records_fir_ext,t.post_morterm_report,post_morterm_report_ext,t.others,others_ext,t.MAKER_REMARKS,t.MAKER_BY,t.MAKER_ON  from Life_InsuranceClaim t where t.loan_id='" + request.Loan_id + "' and STATUS_ID in (4,1)", DbConnectionHandler.SQLMode.Query, null);

                
                        if (response.insurancedocs.Count>0)
                        {
                            response.droplist = objDbConnectionHandler.GetRecords<insuranceclaimcheckerProperties>("select t.current_claim_status,t.rejected,t.settled,t.LOAN_ACCOUNT_STATUS     from insurance_drops t ", DbConnectionHandler.SQLMode.Query, null);

                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "success";
                        }
                       
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "No Data Found";
                        }
                    }
                    else if(request.flag==2)
                    {
                      response.hospdocs = objDbConnectionHandler.GetRecords<hospitalclaimdocumentproperties>("select t.insurance_claims,t.applicant_type,t.customer_name,to_char(t.date_of_death,'DD/MM/YYYY')date_of_death,t.cause_of_death,t.cause_of_death_other,t.HOSPI_CLAIM_FORM,t.Hospital_Discharge_Card,t.HOSPITAL_BILLS,t.NOMINEE_BANKING,t.NOMINEE_KYC,t.PERSONAL_ACCIDENT_CLAIM_FORM,t.CKYC_FORM,t.DEATH_CERTIFICATE,t.POST_MORTERM_REPORT,t.fir_report,t.Others,t.MAKER_REMARKS,t.MAKER_BY,t.MAKER_ON from hospital_insurance_claim t where t.loan_id='" + request.Loan_id + "' and STATUS_ID in (4,1)", DbConnectionHandler.SQLMode.Query, null);


                        if (response.hospdocs.Count>0)
                        {
                            response.droplist = objDbConnectionHandler.GetRecords<insuranceclaimcheckerProperties>("select t.current_claim_status,t.rejected,t.settled,t.LOAN_ACCOUNT_STATUS     from insurance_drops t ", DbConnectionHandler.SQLMode.Query, null);

                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "success";
                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "No Data Found";
                        }

                    }
                    else
                    {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Add Flag🚩";

                    }

                }
                catch (Exception ex)
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.exception;
                    response.status.message = ex.Message;

                }
                return response;
            
            

        }
        
        public ClaimCheckerinsertResponse insert(ClaimCheckerinsertRequest request)
        {
            ClaimCheckerinsertResponse response = new ClaimCheckerinsertResponse();
            try
            {
                if (request.flag == 1)
                {
                    string[] value1 = request.CHECKER_BY.Split('~');

                    string emp = value1[0];

                    string Query = "select count (*) from MAKER_ROLE_DTL t where t.status=1 and t.employe_id ='" + emp + "'";
                    int r = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);

                    if (r > 0)
                    {


                        string query = "update Life_InsuranceClaim set current_claim_status='" + request.current_claim_status + "',rejected='" + request.rejected + "',settled='" + request.settled + "',Settlement_Amount='" + request.Settlement_Amount + "',Payment_UTRN='" + request.Payment_UTRN + "',Settlement_Date='" + request.Settlement_Date + "',Loan_Account_Status='" + request.Loan_Account_Status + "',CHECKER_REMARKS='" + request.CHECKER_REMARKS + "',CHECKER_BY='" + request.CHECKER_BY + "',CHECKER_ON=sysdate,SEND_BACK_REMARKS='" + request.SEND_BACK_REMARKS + "',status_id=2 where loan_id='" + request.loan_id + "'";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {

                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success and data inserted";

                            if(request.current_claim_status== "Under Process")
                            {
                                string uery = "Update Life_InsuranceClaim  set status_id=4 where loan_id='" + request.loan_id + "' ";
                                int Result = objDbConnectionHandler.ExecuteNonQuery(uery, DbConnectionHandler.SQLMode.Query, null);
                            }

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "No data found";

                        }
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "You are not Authorized";
                    }
                }
                else if(request.flag==2)
                {
                    string[] value1 = request.CHECKER_BY.Split('~');

                    string emp = value1[0];

                    string Query = "select count (*) from MAKER_ROLE_DTL t where t.status=1 and t.employe_id ='" + request.CHECKER_BY + "'";
                    int r = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);

                    if (r > 0)
                    {

                        string query = "update hospital_insurance_claim set current_claim_status='" + request.current_claim_status + "',rejected='" + request.rejected + "',settled='" + request.settled + "',Settlement_Amount='" + request.Settlement_Amount + "',Payment_UTRN='" + request.Payment_UTRN + "',Settlement_Date='" + request.Settlement_Date + "',Loan_Account_Status='" + request.Loan_Account_Status + "',CHECKER_REMARKS='" + request.CHECKER_REMARKS + "',CHECKER_BY='" + request.CHECKER_BY + "',CHECKER_ON=sysdate,SEND_BACK_REMARKS='" + request.SEND_BACK_REMARKS + "',status_id=2 where loan_id='" + request.loan_id + "'";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success and data inserted";

                            if (request.current_claim_status == "Under Process")
                            {
                                string uery = "Update hospital_insurance_claim  set status_id=4,SEND_BACK_REMARKS='"+request.SEND_BACK_REMARKS+"' where loan_id='" + request.loan_id + "' ";
                                int Result = objDbConnectionHandler.ExecuteNonQuery(uery, DbConnectionHandler.SQLMode.Query, null);
                            }

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "No data found";

                        }
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "You are not Authorized";
                    }

                }
                else if(request.flag==3)
                {

                    string[] value1 = request.CHECKER_BY.Split('~');

                    string emp = value1[0]  ;


                    //string[] value = new string[1];
                    //value = request.CHECKER_BY.Split("~");
                    //string emp = value[0];
                    string Query = "select count (*) from MAKER_ROLE_DTL t where t.status=1 and t.employe_id ='" + emp + "'";
                    int r = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);

                    if (r > 0)
                    {



                        string query = "update Life_InsuranceClaim set status_id=3,current_claim_status='" + request.current_claim_status + "',rejected='" + request.rejected + "',settled='" + request.settled + "',Settlement_Amount='" + request.Settlement_Amount + "',Payment_UTRN='" + request.Payment_UTRN + "',Settlement_Date='" + request.Settlement_Date + "',Loan_Account_Status='" + request.Loan_Account_Status + "',CHECKER_REMARKS='" + request.CHECKER_REMARKS + "',CHECKER_BY='" + request.CHECKER_BY + "',CHECKER_ON=sysdate,SEND_BACK_REMARKS='" + request.SEND_BACK_REMARKS + "' where loan_id='" + request.loan_id + "'";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Send Back";

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "No data found";

                        }
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "You are not Authorized";
                    }

                }
                else if (request.flag == 4)
                {

                    string[] value1 = request.CHECKER_BY.Split('~');

                    string emp = value1[0];


                    string Query = "select count (*) from MAKER_ROLE_DTL t where t.status=1 and t.employe_id ='" + emp + "'";
                    int r = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);
                    if (r > 0)
                    {



                        string query = "update hospital_insurance_claim set status_id=3,current_claim_status='" + request.current_claim_status + "',rejected='" + request.rejected + "',settled='" + request.settled + "',Settlement_Amount='" + request.Settlement_Amount + "',Payment_UTRN='" + request.Payment_UTRN + "',Settlement_Date='" + request.Settlement_Date + "',Loan_Account_Status='" + request.Loan_Account_Status + "',CHECKER_REMARKS='" + request.CHECKER_REMARKS + "',CHECKER_BY='" + request.CHECKER_BY + "',CHECKER_ON=sysdate,SEND_BACK_REMARKS='" + request.SEND_BACK_REMARKS + "' where loan_id='" + request.loan_id + "'";
                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {
                            response.status.flag = ProcessStatus.success;
                            response.status.code = APIStatus.success;
                            response.status.message = "Send Back";

                        }
                        else
                        {
                            response.status.flag = ProcessStatus.failed;
                            response.status.code = APIStatus.failed;
                            response.status.message = "No data found";

                        }
                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "You are not Authorized";
                    }


                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Add flag🚩";
                }
            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;

            }
            return response;

        }

        public hospitalclaimviewerResponse viewdata(hospitalclaimviewerRequest Request)
        {
            hospitalclaimviewerResponse response = new hospitalclaimviewerResponse();
            try
            {
                if (Request.flag == 1)
                {

                    response. InsuranceClaimView = objDbConnectionHandler.GetRecords<insuranceclaimproperties>("select t.insurance_claims, t.applicant_type,t.customer_name,to_char(t.date_of_death,'DD/MM/YYYY')date_of_death,t.cause_of_death,t.credit_shield_application_form,credit_shield_application_form_ext,t.claim_form,claim_form_ext,t.death_certificate,death_certificate_ext,t.death_certificate,death_certificate_ext,t.nominee_banking,nominee_banking_ext,t.nominee_banking,nominee_banking_ext,t.nominee_kyc,nominee_kyc_ext,t.nominee_kyc,nominee_kyc_ext,t.cause_of_death_certificate,cause_of_death_certificate_ext,t.police_records_fir,police_records_fir_ext,t.post_morterm_report,post_morterm_report_ext,t.others,others_ext,t.MAKER_REMARKS,t.MAKER_BY,t.MAKER_ON,t.checker_remarks, t.CHECKER_BY, t.checker_on, t.current_claim_status, t.settled, t.rejected, t.settlement_amount, t.payment_utrn, t.settlement_date, t.loan_account_status,t.SEND_BACK_REMARKS  from Life_InsuranceClaim t where t.loan_id='" + Request.Loan_id + "' and STATUS_ID=2 ", DbConnectionHandler.SQLMode.Query, null);
                    if (response.InsuranceClaimView.Count>0)
                    {
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Sucess";

                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Loan Not verified";

                    }
                }
                else if (Request.flag == 2)
                {


                    response.HospitalClaimview = objDbConnectionHandler.GetRecords<hospitalclaimdocumentproperties>("select t.insurance_claims,t.applicant_type, t.customer_name,to_char(t.date_of_death,'DD/MM/YYYY')date_of_death, t.cause_of_death, t.HOSPI_CLAIM_FORM, HOSPI_CLAIM_FORM_ext,t.Hospital_Discharge_Card, Hospital_Discharge_Card_ext,t.HOSPITAL_BILLS, HOSPITAL_BILLS_ext,t.NOMINEE_BANKING, NOMINEE_BANKING_ext,t.NOMINEE_KYC, NOMINEE_KYC_ext,t.PERSONAL_ACCIDENT_CLAIM_FORM, PERSONAL_ACCIDENT_CLAIM_FORM_ext,t.CKYC_FORM, CKYC_FORM_ext,t.DEATH_CERTIFICATE,DEATH_CERTIFICATE_ext, t.POST_MORTERM_REPORT,POST_MORTERM_REPORT_ext, t.fir_report,fir_report_ext, t.Others,Others_ext, t.maker_remarks, t.maker_by, t.maker_on, t.checker_remarks, t.CHECKER_BY, t.checker_on, t.current_claim_status, t.settled, t.rejected, t.settlement_amount, t.payment_utrn, t.settlement_date, t.loan_account_status,t.SEND_BACK_REMARKS from hospital_insurance_claim t where t.loan_id = '" + Request.Loan_id + "' and STATUS_ID=2 ", DbConnectionHandler.SQLMode.Query, null);
                    if (response.HospitalClaimview.Count>0)
                    {
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "Sucess";

                    }
                    else
                    {
                        response.status.flag = ProcessStatus.failed;
                        response.status.code = APIStatus.failed;
                        response.status.message = "Loan Not verified";

                    }
                }
                else
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "Add flag🚩";

                }

                 

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;



        }






        //select t.loan_id Loan_Account_Number, t.customer_name, t.date_of_death, t.cause_of_death, Documents_uploaded_status, t.maker_remarks, t.checker_remarks, t.current_claim_status, t.settlement_date, t.settlement_amount, t.payment_utrn, t.loan_account_status from life_insuranceclaim t

    }
}