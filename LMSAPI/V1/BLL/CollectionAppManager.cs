using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class CollectionAppManager
    {
        public GetVehicle3rdPartyDtlResponse GetVehicle3rdPartyDtl(GetVehicle3rdPartyDtlRequest request)
        {
            GetVehicle3rdPartyDtlResponse Response = new GetVehicle3rdPartyDtlResponse();
            try
            {

                List<string> cmd = new List<string>();
                cmd.Clear();

                if (request.flag == 0)
                {
                    List<GetVehicle3rdPartyDtlProperties> list = new DBAccessDapperHelper().GetRecords<GetVehicle3rdPartyDtlProperties>("select * from vehicle_avail_thrd_party_dtl t where t.LOAN_ID='" + request.loan_id + "'", DBAccessDapperHelper.SQLMode.Query, null);

                    if (list.Count > 0)
                    {
                        Response.List = list;
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.message = "No Data Found!";
                        Response.status.code = APIStatus.failed;
                        Response.status.flag = ProcessStatus.failed;
                    }
                }
                else if (request.flag == 1)
                {
                    List<GetVehicle3rdPartyDtlProperties> list = new DBAccessDapperHelper().GetRecords<GetVehicle3rdPartyDtlProperties>("select t.loan_id , t.thrd_party_name , t.mob_no , t.buisness , t.location_ , t.state , t.vehicle_trnsfr_date ,t.relationship ,t.enter_by , t.enter_date , t.updated_by , t.updated_date , t.kyc , t.vehicle_photo from mavef.vehicle_avail_thrd_party_dtl t where t.enter_date between to_date('" + request.from_date + "','dd-mm-yyyy') and to_date('" + request.to_date + "','dd-mm-yyyy') order by t.enter_date", DBAccessDapperHelper.SQLMode.Query, null);

                    if (list.Count > 0)
                    {
                        Response.List = list;
                        Response.status.code = APIStatus.success;
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.message = "No Data Found!";
                        Response.status.code = APIStatus.failed;
                        Response.status.flag = ProcessStatus.failed;
                    }
                }

            }
            catch (Exception ex)
            {
                Response.message = ex.Message;
            }

            return Response;
        }

    }
}
