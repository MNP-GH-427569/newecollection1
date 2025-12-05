using DataAccessLibrary;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.BLL
{
    public class WLGeneralParameterManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public WLGeneralParameterResponse Getdata()
        {
            WLGeneralParameterResponse response = new WLGeneralParameterResponse();
            try
            {
                response.duplicateNoc = objDbConnectionHandler.GetRecord<int>("select parmtr_value from general_parameter where parmtr_id =236", DbConnectionHandler.SQLMode.Query, null);
                response.preclosureAfter = objDbConnectionHandler.GetRecord<int>("select parmtr_value from general_parameter where parmtr_id =237", DbConnectionHandler.SQLMode.Query, null);
                response.preclosureWithin = objDbConnectionHandler.GetRecord<int>("select parmtr_value from general_parameter where parmtr_id =238", DbConnectionHandler.SQLMode.Query, null);
                response.postDatedCheques = objDbConnectionHandler.GetRecord<int>("select parmtr_value from general_parameter where parmtr_id =239", DbConnectionHandler.SQLMode.Query, null);
                response.chequeDishonor = objDbConnectionHandler.GetRecord<int>("select parmtr_value from general_parameter where parmtr_id =240", DbConnectionHandler.SQLMode.Query, null);
                response.fieldvisitCharge = objDbConnectionHandler.GetRecord<int>("select parmtr_value from general_parameter where parmtr_id =241", DbConnectionHandler.SQLMode.Query, null);
                response.actualpaymentDue = objDbConnectionHandler.GetRecord<string>("select parmtr_value from general_parameter where parmtr_id =242", DbConnectionHandler.SQLMode.Query, null);

                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
            }
            return response;
        }
        public WLDataResponse GetDtl(WLDataRequest request)
        {
            WLDataResponse response = new WLDataResponse();
            WLDataPropeties propeties = new WLDataPropeties();
            try
            {
                string query = "select t.APPLICATION_ID, (select c.description from common_master c where " +
                    " t.int_rate_type = c.common_data_name and c.common_datatype_id=18) as INT_RATE_TYPE, " +
                    "(select c.description from common_master c where  t.repayment_frequency = c.common_data_name and c.common_datatype_id=19)as repayment_frequency," +
                    "  (select c.description  from common_master c  where t.installment_type = c.common_data_name  and c.common_datatype_id = 74) as installment_type, t.adv_inst, p.product_name, " +
                    " case l.loan_status  when 1 then  'Active'   when 0 then  'Inactive' end as loan_status," +
                    " t.adv_inst as no_of_adv_installments," +
                    "  decode(nvl(t.adv_inst,0),0,0,t.inst_amount) as adv_amount" +
                    " from loan_parameters t," +
                    " loan_master l,product_master p where t.application_id = l.application_id and l.product_id=p.product_id and l.loan_id = '" + request.loanId + "'";
                //string query = "select t.APPLICATION_ID, (select c.description from common_master c where " +
                //    " t.int_rate_type = c.common_data_name and c.common_datatype_id=18) as INT_RATE_TYPE, " +
                //    "(select c.description from common_master c where  t.repayment_frequency = c.common_data_name and c.common_datatype_id=19)as repayment_frequency," +
                //    "  (select c.description  from common_master c  where t.installment_type = c.common_data_name  and c.common_datatype_id = 74) as installment_type, t.adv_inst, p.product_name, " +
                //    " case l.loan_status  when 1 then  'Active'   when 0 then  'Inactive' end as loan_status," +
                //    " t.adv_inst as no_of_adv_installments," +
                //    " t.inst_amount as adv_amount," +
                //    //" (select count(RECEIPT_DATE) from LOAN_COLLECTION_MASTER where loan_id='"+ request.loanId + "' and RECEIPT_DATE >(select max(due_date) from LOAN_INSTALLMENT_DTL ff where loan_id='"+ request.loanId + "' and ff.processed_date is not null)) as no_of_adv_installments, " +
                //    //"(select sum(COLLECTION_AMOUNT) from LOAN_COLLECTION_MASTER where loan_id='" + request.loanId + "'  and RECEIPT_DATE<(select due_date from LOAN_INSTALLMENT_DTL where loan_id='" + request.loanId + "' and installment_no=1)) as adv_amount" +
                //    " from loan_parameters t," +
                //    " loan_master l,product_master p where t.application_id = l.application_id and l.product_id=p.product_id and l.loan_id = '" + request.loanId + "'";
                propeties = objDbConnectionHandler.GetRecord<WLDataPropeties>(query, DbConnectionHandler.SQLMode.Query, null);
                response.propeties = propeties;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch(Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
            }
            return response;
        }
    }
}
