using Dapper;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace DataAccessLibrary
{
  public  class DocconnectionHandler
    {
        
        #region "Constructor"
        AppConfiguration appConfiguration = new AppConfiguration();
        PasswordSecurity passwordSecurity = new PasswordSecurity();
        public DocconnectionHandler()
        {
            //  connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_los ;Password=slm#1234";
            // connectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.192.5.13 )(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=testdb))); User Id=lms_docs ;Password=asd#1234";
            //connectionString = "data source=testdb;password=plm#1234;persist security info=True;user id=lms_los";
            //string xx = passwordSecurity.Encrypt(appConfiguration.Password);
            connectionString = appConfiguration.DocConnectionString;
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
                DynamicParameters oracleParameter = new DynamicParameters();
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
        public int ExecuteNonQueryoracle(string query, SQLMode sqlMode, OracleDynamicParameters dyParam)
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


        public int ExecuteNonQuerywithOracleDynamicParameters(string query, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {
            int retVal = -1;
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleDynamicParameters oracleParameter = new OracleDynamicParameters();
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

        #endregion

    }
}
