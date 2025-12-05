using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class FunctionFillManager
    {
        public FunctionFillResponse GetFunctionDetails()
        {

            FunctionFillResponse Response = new FunctionFillResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                List<FunctionFillProperties> list = new List<FunctionFillProperties>();
                
                    query = "select distinct to_char(t2.function_id) function_id, t2.function_name, t2.ROUTER_LINK, t2.HREF, t2.HAS_SUB_MENU, t2.PARENT_ID, t2.ICON from function_master_tb t2 where t2.status_id=1";
                    list = objDbConnectionHandler.GetRecords<FunctionFillProperties>(query, DbConnectionHandler.SQLMode.Query, null);
               
                    
                
                if (list.Count() > 0)
                {
                    Response.List = list;

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = "Internal Server Error";
            }
            return Response;
        }
    }
}
