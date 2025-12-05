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
    public class HospitalInsuranceClaimsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public InsuranceClaimsResponse Dropdown(InsuranceClaimsRequest request)
        {

            objDbConnectionHandler = new DbConnectionHandler();
            InsuranceClaimsResponse response = new InsuranceClaimsResponse();
            try
            {

                //response. customer_name = objDbConnectionHandler.GetRecords< ClaimsProperties>("select t.customer_name,t.SEND_BACK_REMARKS from hospital_insurance_claim t where t.loan_id='" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);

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
                    response.status.message = "no data";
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

        public InsuranceinsertResponce insertData(InsuranceinsertRequest request)
        {
            InsuranceinsertResponce responce = new InsuranceinsertResponce();

            try
            {
                string query = "insert into hospital_insurance_claim t(t.loan_id,t.insurance_claims,t.applicant_type,t.customer_name,t.date_of_death,t.cause_of_death,t.MAKER_REMARKS,t.MAKER_BY,t.MAKER_ON)values ('" + request.Loan_id + "','" + request.Insurance_claims + "','" + request.applicant_type + "','" + request.Customer_Name + "',to_date('" + request.Date_of_Death + "','dd/mm/yyyy/'),'" + request.Cause_of_Death + "','" + request.MAKER_REMARKS + "','" + request.MAKER_BY + "',sysdate)";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    responce.status.flag = ProcessStatus.success;
                    responce.status.code = APIStatus.success;
                    responce.status.message = "Success and data inserted";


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

        public InsuranceDocumentUploadResponse DocUpload(hospitalInsuranceDocumentUploadRequest request)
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
                byte[] Data9 = null;
                byte[] Data10 = null;
                

                string cnt = "select  count (t.loan_id) from   hospital_insurance_claim t  where t.loan_id='" + request.Loan_id + "'";
                int cnt_ln = objDbConnectionHandler.GetRecord<int>(cnt, DbConnectionHandler.SQLMode.Query, null);

                if (cnt_ln >1)
                {

                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.failed;
                    response.status.message = "The loan is already added";
                    return response;

                }
                else if(cnt_ln == 0)
                {
                    string qry = "insert into hospital_insurance_claim t(t.loan_id) values('" + request.Loan_id + "')";
                    int reslt = objDbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);


                    int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10017 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    CMD.Add("update hospital_insurance_claim set REQUEST_ID=" + id + " where Loan_id = '" + request.Loan_id + "' ");

                    try
                    {
                        if (request.HOSPI_CLAIM_FORM != null && request.HOSPI_CLAIM_FORM != "")
                        {
                            Data = Convert.FromBase64String(request.HOSPI_CLAIM_FORM);
                            dynamicParameters1.Add("Data", Data, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set HOSPI_CLAIM_FORM=:Data,HOSPI_CLAIM_FORM_EXT='" + request.HOSPI_CLAIM_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Hospital_Discharge_Card != null && request.Hospital_Discharge_Card != "")
                        {
                            Data1 = Convert.FromBase64String(request.Hospital_Discharge_Card);
                            dynamicParameters1.Add("Data1", Data1, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set Hospital_Discharge_Card=:Data1,HOSPITAL_DISCHARGE_CARD_EXT='" + request.HOSPITAL_DISCHARGE_CARD_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.HOSPITAL_BILLS != null && request.HOSPITAL_BILLS != "")
                        {
                            Data2 = Convert.FromBase64String(request.HOSPITAL_BILLS);
                            dynamicParameters1.Add("Data2", Data2, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set HOSPITAL_BILLS=:Data2  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.NOMINEE_BANKING != null && request.NOMINEE_BANKING != "")
                        {
                            Data3 = Convert.FromBase64String(request.NOMINEE_BANKING);
                            dynamicParameters1.Add("Data3", Data3, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set NOMINEE_BANKING=:Data3,HOSPITAL_BILLS_EXT='" + request.HOSPITAL_BILLS_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.NOMINEE_KYC != null && request.NOMINEE_KYC != "")
                        {
                            Data4 = Convert.FromBase64String(request.NOMINEE_KYC);
                            dynamicParameters1.Add("Data4", Data4, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set NOMINEE_KYC=:Data4,NOMINEE_KYC_EXT='" + request.NOMINEE_KYC_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.PERSONAL_ACCIDENT_CLAIM_FORM != null && request.PERSONAL_ACCIDENT_CLAIM_FORM != "")
                        {
                            Data5 = Convert.FromBase64String(request.PERSONAL_ACCIDENT_CLAIM_FORM);
                            dynamicParameters1.Add("Data5", Data5, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set PERSONAL_ACCIDENT_CLAIM_FORM=:Data5,PERSONAL_ACCIDENT_CLAIM_FORM_EXT='" + request.PERSONAL_ACCIDENT_CLAIM_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.CKYC_FORM != null && request.CKYC_FORM != "")
                        {
                            Data6 = Convert.FromBase64String(request.CKYC_FORM);
                            dynamicParameters1.Add("Data6", Data6, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set CKYC_FORM=:Data6,CKYC_FORM_EXT='" + request.CKYC_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.DEATH_CERTIFICATE != null && request.DEATH_CERTIFICATE != "")
                        {
                            Data7 = Convert.FromBase64String(request.DEATH_CERTIFICATE);
                            dynamicParameters1.Add("Data7", Data7, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set DEATH_CERTIFICATE=:Data7,DEATH_CERTIFICATE_EXT='" + request.DEATH_CERTIFICATE_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.POST_MORTERM_REPORT != null && request.POST_MORTERM_REPORT != "")
                        {
                            Data8 = Convert.FromBase64String(request.POST_MORTERM_REPORT);
                            dynamicParameters1.Add("Data8", Data8, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set POST_MORTERM_REPORT=:Data8,POST_MORTERM_REPORT_EXT='" + request.POST_MORTERM_REPORT_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.FIR_REPORT != null && request.FIR_REPORT != "")
                        {
                            Data9 = Convert.FromBase64String(request.FIR_REPORT);
                            dynamicParameters1.Add("Data9", Data9, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set FIR_REPORT=:Data9,FIR_REPORT_EXT='" + request.FIR_REPORT_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Others != null && request.Others != "")
                        {
                            Data10 = Convert.FromBase64String(request.Others);
                            dynamicParameters1.Add("Data10", Data10, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set Others=:Data10,OTHERS_EXT='" + request.OTHERS_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }


                    }
                    catch (Exception e)
                    {
                        response.status.code = APIStatus.invalidParameterValue;
                        response.status.message = "Please provide a valid documents";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }
                else if(cnt_ln > 0 && cnt_ln < 2)
                {
                     

                    int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 10017 and firm_id = 1 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                    CMD.Add("update hospital_insurance_claim set REQUEST_ID=" + id + " where Loan_id = '" + request.Loan_id + "' ");

                    try
                    {
                        if (request.HOSPI_CLAIM_FORM != null && request.HOSPI_CLAIM_FORM != "")
                        {
                            Data = Convert.FromBase64String(request.HOSPI_CLAIM_FORM);
                            dynamicParameters1.Add("Data", Data, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set HOSPI_CLAIM_FORM=:Data,HOSPI_CLAIM_FORM_EXT='" + request.HOSPI_CLAIM_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Hospital_Discharge_Card != null && request.Hospital_Discharge_Card != "")
                        {
                            Data1 = Convert.FromBase64String(request.Hospital_Discharge_Card);
                            dynamicParameters1.Add("Data1", Data1, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set Hospital_Discharge_Card=:Data1,HOSPITAL_DISCHARGE_CARD_EXT='" + request.HOSPITAL_DISCHARGE_CARD_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.HOSPITAL_BILLS != null && request.HOSPITAL_BILLS != "")
                        {
                            Data2 = Convert.FromBase64String(request.HOSPITAL_BILLS);
                            dynamicParameters1.Add("Data2", Data2, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set HOSPITAL_BILLS=:Data2  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.NOMINEE_BANKING != null && request.NOMINEE_BANKING != "")
                        {
                            Data3 = Convert.FromBase64String(request.NOMINEE_BANKING);
                            dynamicParameters1.Add("Data3", Data3, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set NOMINEE_BANKING=:Data3,HOSPITAL_BILLS_EXT='" + request.HOSPITAL_BILLS_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.NOMINEE_KYC != null && request.NOMINEE_KYC != "")
                        {
                            Data4 = Convert.FromBase64String(request.NOMINEE_KYC);
                            dynamicParameters1.Add("Data4", Data4, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set NOMINEE_KYC=:Data4,NOMINEE_KYC_EXT='" + request.NOMINEE_KYC_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.PERSONAL_ACCIDENT_CLAIM_FORM != null && request.PERSONAL_ACCIDENT_CLAIM_FORM != "")
                        {
                            Data5 = Convert.FromBase64String(request.PERSONAL_ACCIDENT_CLAIM_FORM);
                            dynamicParameters1.Add("Data5", Data5, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set PERSONAL_ACCIDENT_CLAIM_FORM=:Data5,PERSONAL_ACCIDENT_CLAIM_FORM_EXT='" + request.PERSONAL_ACCIDENT_CLAIM_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.CKYC_FORM != null && request.CKYC_FORM != "")
                        {
                            Data6 = Convert.FromBase64String(request.CKYC_FORM);
                            dynamicParameters1.Add("Data6", Data6, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set CKYC_FORM=:Data6,CKYC_FORM_EXT='" + request.CKYC_FORM_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.DEATH_CERTIFICATE != null && request.DEATH_CERTIFICATE != "")
                        {
                            Data7 = Convert.FromBase64String(request.DEATH_CERTIFICATE);
                            dynamicParameters1.Add("Data7", Data7, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set DEATH_CERTIFICATE=:Data7,DEATH_CERTIFICATE_EXT='" + request.DEATH_CERTIFICATE_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.POST_MORTERM_REPORT != null && request.POST_MORTERM_REPORT != "")
                        {
                            Data8 = Convert.FromBase64String(request.POST_MORTERM_REPORT);
                            dynamicParameters1.Add("Data8", Data8, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set POST_MORTERM_REPORT=:Data8,POST_MORTERM_REPORT_EXT='" + request.POST_MORTERM_REPORT_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.FIR_REPORT != null && request.FIR_REPORT != "")
                        {
                            Data9 = Convert.FromBase64String(request.FIR_REPORT);
                            dynamicParameters1.Add("Data9", Data9, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set FIR_REPORT=:Data9,FIR_REPORT_EXT='" + request.FIR_REPORT_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }
                        if (request.Others != null && request.Others != "")
                        {
                            Data10 = Convert.FromBase64String(request.Others);
                            dynamicParameters1.Add("Data10", Data10, DbType.Binary, ParameterDirection.Input);
                            CMD1.Add("update hospital_insurance_claim set Others=:Data10,OTHERS_EXT='" + request.OTHERS_EXT + "'  where Loan_id='" + request.Loan_id + "' ");
                        }


                    }
                    catch (Exception e)
                    {
                        response.status.code = APIStatus.invalidParameterValue;
                        response.status.message = "Please provide a valid documents";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }

                    //CMD1.Add("update hospital_insurance_claim set HOSPI_CLAIM_FORM=:Data,Hospital_Discharge_Card=:Data1,HOSPITAL_BILLS=:Data2,NOMINEE_BANKING=:Data3,NOMINEE_KYC=:Data4,PERSONAL_ACCIDENT_CLAIM_FORM=:Data5,CKYC_FORM =:Data6,DEATH_CERTIFICATE=:Data7,POST_MORTERM_REPORT=:Data8,FIR_REPORT=:Data9,Others=:Data10 where Loan_id='" + request.Loan_id + "' ");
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
            {
                try
                {
                    response.hospdocs  = objDbConnectionHandler.GetRecords<hospitalclaimdocumentproperties>("select t.insurance_claims,t.applicant_type,t.customer_name,t.date_of_death,t.cause_of_death,t.HOSPI_CLAIM_FORM,t.Hospital_Discharge_Card,t.HOSPITAL_BILLS,t.NOMINEE_BANKING,t.NOMINEE_KYC,t.PERSONAL_ACCIDENT_CLAIM_FORM,t.CKYC_FORM,t.DEATH_CERTIFICATE,t.POST_MORTERM_REPORT,t.fir_report,t.Others,t.MAKER_REMARKS,t.MAKER_BY,t.MAKER_ON from hospital_insurance_claim t where t.loan_id='" + request.Loan_id + "'", DbConnectionHandler.SQLMode.Query, null);


                    if (response.hospdocs != null)
                    {
                        response.droplist = objDbConnectionHandler.GetRecords<insuranceclaimcheckerProperties>("select t.current_claim_status,t.rejected,t.settled,t.LOAN_ACCOUNT_STATUS     from insurance_drops t ", DbConnectionHandler.SQLMode.Query, null);

                    }
                    
                        response.status.flag = ProcessStatus.success;
                        response.status.code = APIStatus.success;
                        response.status.message = "success";
                    

                }
                catch (Exception ex)
                {
                    response.status.flag = ProcessStatus.failed;
                    response.status.code = APIStatus.exception;
                    response.status.message = ex.Message;

                }
                return response;
            }
              

        }

        public ClaimCheckerinsertResponse insert(ClaimCheckerinsertRequest request)
        {
            ClaimCheckerinsertResponse response = new ClaimCheckerinsertResponse();
            try
            {
                string query = "update hospital_insurance_claim set current_claim_status='" + request.current_claim_status + "',rejected='" + request.rejected + "',settled='" + request.settled + "',Settlement_Amount='" + request.Settlement_Amount + "',Payment_UTRN='" + request.Payment_UTRN + "',Settlement_Date='" + request.Settlement_Date + "',Loan_Account_Status='" + request.Loan_Account_Status + "',CHECKER_REMARKS='" + request.CHECKER_REMARKS + "',CHECKER_BY='" + request.CHECKER_BY + "',CHECKER_ON=sysdate,SEND_BACK_REMARKS='" + request.SEND_BACK_REMARKS + "' where loan_id='" + request.loan_id + "'";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    response.status.flag = ProcessStatus.success;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success and data inserted";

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

       

    }
}
   
