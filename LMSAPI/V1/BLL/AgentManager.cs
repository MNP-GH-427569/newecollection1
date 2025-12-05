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
    public class AgentManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AddAgentResponse AddAgent(AddAgentRequest objReq)
        {
            AddAgentResponse objResponse = new AddAgentResponse();
            try
            {
                string qry = string.Empty;
                int result = 0;
                int agent_id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 115 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                List<string> CMD = new List<string>();
                CMD.Add("insert into agent_master(AGENT_ID,AGENT_NAME,AGENCY_ID,AGENT_CODE,ADDRESS,PHONE,FIRM_ID,STATUS) values(" + agent_id + ",'" + objReq.AGENT_NAME.ToUpper() + "'," + objReq.AGENCY_ID + ",'"+objReq.AGENT_CODE+"','"+objReq.ADDRESS.ToUpper()+"','"+objReq.PHONE+"',"+objReq.FIRM_ID+",1)");
                CMD.Add("update key_master set value = value+1 where firm_id=0 and branch_id=0 and module_id=3 and key_id= 115");
                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "Insertion Failed";
                    objResponse.status.flag = ProcessStatus.failed;
                }

            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Agent/AddAgent", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }
        public AgentResponse GetAgent(AgentRequest objReq)
        {
            AgentResponse objResponse = new AgentResponse();
            try
            {
                string query = string.Empty;
                query = "select  AGENT_ID,AGENT_NAME,AGENCY_ID,AGENT_CODE,ADDRESS,PHONE,FIRM_ID,STATUS from agent_master where AGENCY_ID="+objReq.AGENCY_ID+"";
                List<AgentProperties> AgentList = objDbConnectionHandler.GetRecords<AgentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if(AgentList.Count>0)
                {
                    objResponse.AgentList = AgentList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No Agents found";
                    objResponse.status.flag = ProcessStatus.failed;
                }

            }
            catch(Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = "Internal Server Error";
                objResponse.status.flag = ProcessStatus.failed;
                string errorcode = objDbConnectionHandler.InsertErrorLog("Agent/GetAgent", objReq.ToString(), ex.Message.ToString(), null);

            }
            return objResponse;
        }

    }
}
