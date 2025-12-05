using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class OracleDocManger
    {
        DocconnectionHandler DocconnectionHandler = new DocconnectionHandler();
        DbConnectionHandler DbConnectionHandler = new DbConnectionHandler();
        AppConfiguration appconfig = new AppConfiguration();
        List<string> cmd = new List<string>();
        #region Save Documents"


        #endregion


        public RCDocumentProperties GetPDDRCDocument(int DocumentNo)
        {
            RCDocumentProperties applicationDocument = new RCDocumentProperties();
            try
            {
                applicationDocument = DocconnectionHandler.GetRecord<RCDocumentProperties>(" select DOCUMENTNO, APPLICATIONID,EXTENSION, Data from TBL_RCPDD_DOCUMENT where documentno = " + DocumentNo + "", DocconnectionHandler.SQLMode.Query, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return applicationDocument;
        }
    }
}
