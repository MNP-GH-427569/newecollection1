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
    public class DashboardManager
    {
       
        public DisbursementDBResponse GetDashBoardData(int firmId, int flag)
        {
            DisbursementDBResponse disbursementDBResponse = new DisbursementDBResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string query1 = string.Empty;
                string query2 = string.Empty;
                string query3 = string.Empty;

                List<DisbursementDBProperties> disbDBLIst = new List<DisbursementDBProperties>();
                List<DisbursementDBProperties> dueList = new List<DisbursementDBProperties>();
                List<DisbursementDBProperties> collList = new List<DisbursementDBProperties>();
                List<DisbursementDBProperties> bucketList = new List<DisbursementDBProperties>();
                if (flag == 1)
                {
                    query = "select sum(b.disbused_amount) as value,to_char(to_date(b.disbursed_date, 'DD-MM-YYYY'), 'Month') as name from disbursement_details b where extract(year from disbursed_date) = extract(year from sysdate) group by to_char(to_date(b.disbursed_date, 'DD-MM-YYYY'), 'Month'),EXTRACT(month from disbursed_date) order by EXTRACT(month from disbursed_date)";
                    disbDBLIst = objDbConnectionHandler.GetRecords<DisbursementDBProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                else if (flag == 2)
                {
                    query1 = "select sum(b.installment_amount) as value,to_char(to_date(b.due_date, 'DD-MM-YYYY'), 'Month')as name from loan_installment_dtl b where extract(year from due_date) = extract(year from sysdate) and firm_id = " + firmId + " group by to_char(to_date(b.due_date, 'DD-MM-YYYY'), 'Month'),EXTRACT(month from due_date) order by EXTRACT(month from due_date)";
                    query2 = "select sum(b.collected_amount) as value,to_char(to_date(b.due_date, 'DD-MM-YYYY'), 'Month')as name from loan_installment_dtl b where extract(year from due_date) = extract(year from sysdate) and firm_id = " + firmId + " group by to_char(to_date(b.due_date, 'DD-MM-YYYY'), 'Month'),EXTRACT(month from due_date) order by EXTRACT(month from due_date)";
                    dueList = objDbConnectionHandler.GetRecords<DisbursementDBProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                    collList = objDbConnectionHandler.GetRecords<DisbursementDBProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                }
                else if (flag == 3)
                {
                    query3 = "select  sum(a.value) as value,a.dueno,a.name from(select sum(debt_bal) as value,case when due_no > 4 then 4 else due_no end as dueno, case due_no when 0 then '0-Bucket'  when 1 then '1-Bucket'   when 2 then  '2-Bucket'  when 3 then  '3-Bucket'  else  '4 and Above -Bucket'  end as name  from loan_accrual t where t.firm_id = 1  group by due_no)  a group by dueno, name";

                    bucketList = objDbConnectionHandler.GetRecords<DisbursementDBProperties>(query3, DbConnectionHandler.SQLMode.Query, null);

                }




                if (disbDBLIst.Count() > 0 || dueList.Count() > 0 || collList.Count() > 0 || bucketList.Count() > 0)
                {
                    disbursementDBResponse.disbDBList = disbDBLIst;
                    disbursementDBResponse.dueList = dueList;
                    disbursementDBResponse.collList = collList;
                    disbursementDBResponse.bucketList = bucketList;

                    disbursementDBResponse.status.code = APIStatus.success;
                    disbursementDBResponse.status.message = "Success";
                    disbursementDBResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementDBResponse.status.code = APIStatus.no_Data_Found;
                    disbursementDBResponse.status.message = "No Data Found";
                    disbursementDBResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursementDBResponse.status.flag = ProcessStatus.failed;
                disbursementDBResponse.status.code = APIStatus.exception;
                disbursementDBResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dashboard/getDisbursementDB", "", ex.Message.ToString(), null);

            }
            return disbursementDBResponse;
        }
        public BucketDBResponse GetBucketData(int bucket)
        {

            BucketDBResponse bucketDBResponse = new BucketDBResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                List<BucketDBproperties> bucketDBList = new List<BucketDBproperties>();
                if (bucket < 5)
                {
                    query = "select LOAN_NO,CUST_NAME,LOAN_AMT,LOAN_DT from loan_accrual where firm_id =1 and due_no=" + bucket + "";
                    bucketDBList = objDbConnectionHandler.GetRecords<BucketDBproperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                else
                {
                    query = "select LOAN_NO,CUST_NAME,LOAN_AMT,LOAN_DT from loan_accrual where firm_id =1 and due_no >=" + bucket + "";
                    bucketDBList = objDbConnectionHandler.GetRecords<BucketDBproperties>(query, DbConnectionHandler.SQLMode.Query, null);
                }
                if (bucketDBList.Count() > 0)
                {
                    bucketDBResponse.bucketDBList = bucketDBList;

                    bucketDBResponse.status.code = APIStatus.success;
                    bucketDBResponse.status.message = "Success";
                    bucketDBResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    bucketDBResponse.status.code = APIStatus.no_Data_Found;
                    bucketDBResponse.status.message = "No Data Found";
                    bucketDBResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                bucketDBResponse.status.flag = ProcessStatus.failed;
                bucketDBResponse.status.code = APIStatus.exception;
                bucketDBResponse.status.message = "Internal Server Error";
                string errorcode = objDbConnectionHandler.InsertErrorLog("Dashboard/getBucketDB", "", ex.Message.ToString(), null);

            }
            return bucketDBResponse;
        }
    }
}
