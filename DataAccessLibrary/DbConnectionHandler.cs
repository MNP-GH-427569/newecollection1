using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace DataAccessLibrary
{

   
   
    
    public class DbConnectionHandler
    {
        #region "Constructor"       
        public DbConnectionHandler()
        {
            AppConfiguration appcon_obj = new AppConfiguration();
            PasswordSecurity passwordSecurity = new PasswordSecurity(); 

            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=comdb))); User Id=cv_los;Password=zsd#1234";
            // connectionString = appcon_obj.ConnectionString;
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.2.11 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=comdb))); User Id=maafin_lms ;Password=abc#123";
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(10.192.2.11 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=comdb))); User Id=lms_tw ;Password=asd#1234";
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.2.11 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=comdb))); User Id=lms_tw ;Password=asd#1234";
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13)(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_los;Password=slm#1234";
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13)(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_customer;Password=plm#1234";
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.11)(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=UATDB))); User Id=mflacc;Password=pass#1234";
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13)(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_general;Password=plm#1234";
            //connectionString = appcon_obj.ConnectionString;
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=NEETHI-PC)(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=xe))); User Id=system;Password=neethi";
            //connectionString = "Persist Security Info=False;Data Source=testdb; User Id=lms_los;Password=plm#1234 providerName=Oracle.ManagedDataAccess.client";
            //string constr = "user id=lms_general;password=plm#1234;data source=testdb";
            //OracleConnection con = new OracleConnection(constr);
            //con.Open();
            //Console.WriteLine("Connected to Oracle Database {0}", con.ServerVersion);
            //con.Dispose();
            //Console.WriteLine("Press RETURN to exit.");
            //Console.ReadLine();








            //lms_los
             //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_los ;Password=slm#1234";

            //lms_tw
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.2.11 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=comdb))); User Id=lms_tw ;Password=asd#1234";

            //lms_customer
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_customer ;Password=plm#1234";

            //lms_tw@macuat
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.15 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=macuat))); User Id=LMS_TW  ;Password=qweASD#086";


            //tw_uat////
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=tw_uat ;Password=wsd#1234";
            //CV_uat
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.2.11 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=comdb))); User Id=cv_los ;Password=zsd#1234";
            //lms_migration
            //connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.15 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=macuat))); User Id=lms_migration;Password=pass#1234";

            connectionString = appcon_obj.ConnectionString;
            //connectionString = appcon_obj.ConnectionString + passwordSecurity.Decrypt(appcon_obj._password);

        }



        #endregion

        #region "Properties"

        public enum SQLMode
        {
            Query = 1,
            StoredProcedure = 2
        }

        private string _ConnectionName = null;
        public string ConnectionName
        {

            get { return _ConnectionName; }
            set
            {
                _ConnectionName = value;
                //DbFactory = DbProviderFactories.GetFactory(conSettings.ProviderName);
            }
        }

        private string _connectionString = null;
        public string connectionString
        {
            get { return _connectionString; }
            set { _connectionString = value; }
        }


        #endregion

        #region "Methods"

        #region "ExecuteNonQuery"
        public int ExecuteNonQuery(string query, SQLMode sqlMode, DynamicParameters dyParam)
        {
            int retVal = -1;
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    retVal = SqlMapper.Execute(objConnection, query, dyParam, commandType: commandType);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return retVal;

        }

        public int ExecuteNonQuery(string[] query, SQLMode sqlMode, DynamicParameters[] dyParam)
        {
            int retVal = -1;
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    using (var transaction = objConnection.BeginTransaction())
                    {
                       foreach (string cmds in query)
                        {
                            var affectedRows = objConnection.Execute(cmds, dyParam, transaction: transaction, commandType: commandType);
                        }
                        transaction.Commit();
                        retVal = 1;
                    }
                    //retVal = SqlMapper.Execute(objConnection, query, dyParam, commandType: commandType);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return retVal;
        }

        #region "Dataset"

        public DataSet ExecuteDataSet(string query)
        {
            DataSet ds = new DataSet();
            OracleConnection objConnection = new OracleConnection(connectionString);
            try
            {


                OracleCommand cmd = new OracleCommand(query, objConnection);
                if ((query.StartsWith("SELECT") | query.StartsWith("select")))
                {
                    cmd.CommandType = CommandType.Text;
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                }
                OracleDataAdapter da = new OracleDataAdapter();
                da.SelectCommand = cmd;

                da.Fill(ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();
            }
            return ds;
        }
        #endregion


        public int ExecuteNonQuerywithOracleDynamicParameters(string query, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {
            int retVal = -1;
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    retVal = SqlMapper.Execute(objConnection, query, dyParam, commandType: commandType);
                    retVal = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if(objConnection.State==ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return retVal;

        }

        public IDisposable GetConnection()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region "ExecuteScalar"
        public T ExecuteScalar<T>(string query, SQLMode sqlMode, DynamicParameters dyParam)
        {
            T retval = Activator.CreateInstance<T>();
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    retval = SqlMapper.ExecuteScalar<T>(objConnection, query, dyParam, commandType: commandType);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return retval;
        }

        #endregion

        #region "GetRecord"
        public T GetRecord<T>(string queryName, SQLMode sqlMode, DynamicParameters dyParam)
        {
            T objRecord = default(T);
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    objRecord = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return objRecord;
        }
        public T GetRecordwithOracleDynamicParameters<T>(string queryName, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {
            T objRecord = default(T);
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    objRecord = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return objRecord;
        }
        public List<T> GetRecords<T>(string queryName, SQLMode sqlMode, DynamicParameters dyParam)
        {
            List<T> recordList = new List<T>();
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    recordList = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return recordList;


        }
        //public static IEnumerable<IDictionary<string, string>> QueryDictionary(this IDbConnection connection, string query)
        //{
        //    var data = Dapper.SqlMapper.Query(connection, query) as IEnumerable<IDictionary<string, object>>;
        //    return data.Select(r => r.ToDictionary(d => d.Key, d => d.Value?.ToString()));
        //}
        public IEnumerable<IDictionary<string, string>> GetRecords(string queryName, SQLMode sqlMode, DynamicParameters dyParam)
        {
            IEnumerable<IDictionary<string, object>> recordList;        
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    recordList = SqlMapper.Query(objConnection, queryName, dyParam, commandType: commandType) as IEnumerable<IDictionary<string, object>>;
                    return recordList.Select(r => r.ToDictionary(d => d.Key, d => d.Value?.ToString()));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            //return recordList;
        }


        public DataTable ExecuteReaderwithOracleDynamicParameters(string query, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {

            var dataTable = new DataTable();

            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    var dataReader = SqlMapper.ExecuteReader(objConnection, query, dyParam, commandType: commandType);
                    dataTable.Load(dataReader);
                    objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                objConnection.Close();
                throw ex;
            }
            return dataTable;

        }

        public List<T> GetRecordswithOracleDynamicParameters<T>(string queryName, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {
            List<T> recordList = new List<T>();
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(connectionString))
                {
                    objConnection.Open();
                    recordList = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objConnection.State == ConnectionState.Open)
                    objConnection.Close();
                objConnection.Dispose();

            }
            return recordList;
        }
        #endregion

        #region ErrorLog

        public string InsertErrorLog(string Module, string Request, string ErrorMessage, string UserID)
        {
            string result = "";
            List<string> cmd = new List<string>();
            cmd.Clear();
            //int refCustId = GetKeyValue(1, 0, 5, 1);
            //cmd.Add(UpdateKeyValue(1, 0, 5, 1));
            string value = new DbConnectionHandler().GetRecord<string>("select max(to_number(log_id)) from TBL_COLLECTION_ERRORLOG", DbConnectionHandler.SQLMode.Query, null);
            if (value == null)
            {
                result = "0";
            }
            else
            {
                int value1 = Convert.ToInt32(value.ToString()) + 1;
                result = value1.ToString();
            }



            cmd.Add("insert into TBL_COLLECTION_ERRORLOG(log_id,api_name,request_data,error_message,user_id,log_date) " +
                "values('" + result + "','" + Module + "','" + Request + "','" + ErrorMessage + "','" + UserID + "',sysdate)");
            new DbConnectionHandler().ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
            return result;


        }

        #endregion 
        #endregion

    }
}
