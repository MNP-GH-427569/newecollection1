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
    public class MonthlyPayoutManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public MonthlyPayoutResponse MonthlyPayout(MonthlyPayoutRequest monthlypayoutRequest)
        {
            MonthlyPayoutResponse monthlypayoutResponse = new MonthlyPayoutResponse();
            

            try
            {
                string Query = "insert into TBL_MONTHLY_PAYOUT t (select t.)";

                int count = objDbConnectionHandler.GetRecord<int>(Query, DbConnectionHandler.SQLMode.Query, null);

                if (count > 0)
                {
                    // monthlypayoutResponse.ecollectionList = ecollectionList;
                    monthlypayoutResponse.status.message = "Success";
                    monthlypayoutResponse.status.code = APIStatus.success;
                    monthlypayoutResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    monthlypayoutResponse.status.message = "Failed";
                    monthlypayoutResponse.status.code = APIStatus.failed;
                    monthlypayoutResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                monthlypayoutResponse.status.message = ex.Message;
                monthlypayoutResponse.status.code = APIStatus.failed; 
                monthlypayoutResponse.status.flag = ProcessStatus.failed;
            }

            return monthlypayoutResponse;
        }
    }

}
