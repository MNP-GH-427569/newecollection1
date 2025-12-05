using DataAccessLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.BLL
{
    public class GeneralDataManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public DateTime SysDate()
        {
            DateTime dt;

            dt = dbConnectionHandler.GetRecord<DateTime>("select get_sysdate from dual", DbConnectionHandler.SQLMode.Query, null);
            return dt;
        }

        /// <summary>
        /// Will Return the Key Value 
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        /// <param name="moduleId"> Module ID , for example module id of LOS  is 2</param>
        /// <param name="keyId"> Key ID for the key value </param>
        public int GetKeyValue(int firmId, int branchId, int moduleId, int keyId, int productId)
        {

            int value = 0;
            if (productId != 0)
                value = dbConnectionHandler.GetRecord<int>("select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
                "  and module_id=" + moduleId + "  and key_id=" + keyId + " and product_id=" + productId, DbConnectionHandler.SQLMode.Query, null);
            else
                value = dbConnectionHandler.GetRecord<int>("select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
               "  and module_id=" + moduleId + "  and key_id=" + keyId + "", DbConnectionHandler.SQLMode.Query, null);
            return value;
        }
        /// <summary>
        /// Will Return the  query to update the Key Value 
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        /// <param name="moduleId"> Module ID , for example module id of LOS  is 2</param>
        /// <param name="keyId"> Key ID for the key value </param>
        public string UpdateKeyValue(int firmId, int branchId, int moduleId, int keyId, int productId)
        {
            string query = string.Empty;
            if (productId != 0)
                query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
                moduleId + "  and key_id = " + keyId + " and product_id=" + productId;
            else
                query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
               moduleId + "  and key_id = " + keyId + "";
            return query;
        }

        public int GetandUpdateKeyValue(int firmId, int branchId, int moduleId, int keyId, int productId)
        {

            int value = 0;
            string query = string.Empty;
            if (productId != 0)
            {
                value = dbConnectionHandler.GetRecord<int>("select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
                                "  and module_id=" + moduleId + "  and key_id=" + keyId + " and product_id=" + productId, DbConnectionHandler.SQLMode.Query, null);
                query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
                moduleId + "  and key_id = " + keyId + " and product_id=" + productId;

            }
            else
            {
                value = dbConnectionHandler.GetRecord<int>("select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
               "  and module_id=" + moduleId + "  and key_id=" + keyId + "", DbConnectionHandler.SQLMode.Query, null);
                query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
               moduleId + "  and key_id = " + keyId + "";

            }
            dbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

            return value;
        }

        /// <summary>
        /// Will Return the  Customer ID
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        // <param name="sequence"> Customer Squence - Generated Key value</param>
        public string GenerateCustID(int firmId, int branchId, int sequence)
        {
            string custId;
            custId = firmId.ToString().PadLeft(2, '0') + branchId.ToString().PadLeft(4, '0') + sequence.ToString().PadLeft(8, '0');
            return custId;
        }
        public string GenerateTempCustID(int branchId, int sequence)
        {
            string custId;
            custId = "TP".PadLeft(2, '0') + branchId.ToString().PadLeft(4, '0') + sequence.ToString().PadLeft(8, '0');
            return custId;
        }
        public string GenerateNonTempCustID(int branchId, int sequence)
        {
            string custId;
            custId = "NP".PadLeft(2, '0') + branchId.ToString().PadLeft(4, '0') + sequence.ToString().PadLeft(8, '0');
            return custId;
        }
        /// <summary>90
        /// Will Return the Parameter Value from GENERAL_PARAMETER
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="moduleId"> Module ID , for example module id of LOS  is 2</param>
        // <param name="parameterId">Parameter Reference ID</param>

        public string GetParameter(int firmId, int moduleId, int parameterId, int productId)
        {
            string value = dbConnectionHandler.GetRecord<string>("select parmtr_value from general_parameter  where firm_id=" + firmId + "and module_id=" +
                moduleId + "  and parmtr_id=" + parameterId + " and product_id=" + productId + "", DbConnectionHandler.SQLMode.Query, null);
            return value;
        }

        /// <summary>
        /// Will Return the Asset ID
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        // <param name="sequence"> Customer Squence - Generated Key value</param>
        public string GenerateAssetID(int sequence)
        {
            string custId;
            custId = "ASSET" + sequence.ToString().PadLeft(7, '0');
            return custId;
        }
        /// <summary>
        /// Will Return the Asset ID
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        // <param name="sequence"> Customer Squence - Generated Key value</param>
        public string GenerateSecurityID(int sequence)
        {
            string custId;
            custId = "SEC" + sequence.ToString().PadLeft(7, '0');
            return custId;
        }

        /// <summary>
        /// Will Return the Proposal ID
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        // <param name="sequence"> Proposal Squence - Generated Key value</param>
        public string GenerateProposalID(int firmId, int branchId, int sequence)
        {
            string proposalId;
            proposalId = firmId.ToString().PadLeft(2, '0') + branchId.ToString().PadLeft(4, '0') + sequence.ToString().PadLeft(8, '0');
            return proposalId;
        }

        /// <summary>
        /// Will Return the SMS ID
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        // <param name="sequence"> Proposal Squence - Generated Key value</param>
        public int GenerateSMSID(int firmId, int sequence)
        {
            int smsId;
            smsId = Convert.ToInt32(firmId.ToString() + sequence.ToString());
            return smsId;
        }
        /// <summary>
        /// Will Return the trade reference ID
        /// </summary>
        /// <param name="firmId">Organization Code</param>
        /// <param name="branchId"> Cost center or branch code</param>
        // <param name="sequence"> Customer Squence - Generated Key value</param>
        public string GenerateTradeRefID(int sequence)
        {
            string custId;
            custId = "TRADE" + sequence.ToString().PadLeft(9, '0');
            return custId;
        }
    }
}
