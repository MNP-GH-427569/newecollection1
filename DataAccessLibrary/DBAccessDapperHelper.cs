using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Linq;
using Oracle.ManagedDataAccess.Client;

namespace DataAccessLibrary
{
    public class DBAccessDapperHelper
    {
        private string strConnectionString = "";
        public enum SQLMode
        {
            Query = 1,
            StoredProcedure = 2
        }

        public DBAccessDapperHelper()
        {

            //strConnectionString = "Data Source=(DESCRIPTION= (ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=10.193.200.236)(PORT=1521))) (CONNECT_DATA=(SERVICE_NAME=uatdb1))); User Id=mactech ;Password=tech#1234";
            //strConnectionString = "data source = UATDBNW; user id = lms_tw; persist security info = True; password = pass#1234";

            AppConfiguration appcon_obj = new AppConfiguration();            
            strConnectionString = appcon_obj.ConnectionString;
        }

        public int ExecuteNonQuery(string query, SQLMode sqlMode, DynamicParameters dyParam)
        {
            int retVal = -1;
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    retVal = SqlMapper.Execute(objConnection, query, dyParam, commandType: commandType);
                    objConnection.Close();
                }
            }catch(Exception ex)
            {
                objConnection.Close();
                throw ex;
            }
            return retVal;

        }
        public SqlMapper.GridReader ExecuteMultipleQuery(string query, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {
            SqlMapper.GridReader retVal;
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    retVal = SqlMapper.QueryMultiple(objConnection, query, dyParam, commandType: commandType);
                    //objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                //objConnection.Close();
                throw ex;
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
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    retVal = SqlMapper.Execute(objConnection, query, dyParam, commandType: commandType);
                    objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                objConnection.Close();
                throw ex;
            }
            return retVal;

        }


        public DataTable ExecuteReaderwithOracleDynamicParameters(string query, SQLMode sqlMode, OracleDynamicParameters dyParam)
        {
           
            var dataTable = new DataTable();
           
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                OracleParameter oracleParameter = new OracleParameter();
                using (objConnection = new OracleConnection(strConnectionString))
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


        public T ExecuteScalar<T>(string query, SQLMode sqlMode, DynamicParameters dyParam)
        {
            T Obj = Activator.CreateInstance<T>();
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    Obj = SqlMapper.ExecuteScalar<T>(objConnection, query, dyParam, commandType: commandType);
                    objConnection.Close();
                }
            }catch(Exception ex)
            {
                objConnection.Close();
                throw ex;
            }
            return Obj;
        }

        public T GetRecord<T>(string queryName, SQLMode sqlMode, DynamicParameters dyParam)
        {
            T objRecord = default(T);
            OracleConnection objConnection = new OracleConnection();
            try
            {
                CommandType commandType = sqlMode == SQLMode.Query ? CommandType.Text : CommandType.StoredProcedure;
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    objRecord = SqlMapper.Query<T>(objConnection,queryName, dyParam, commandType: commandType).FirstOrDefault();
                    objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                objConnection.Close();
                throw ex;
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
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    objRecord = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).FirstOrDefault();
                    objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                objConnection.Close();
                throw ex;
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
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    recordList = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).ToList();
                    objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                objConnection.Close();
                throw ex;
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
                using (objConnection = new OracleConnection(strConnectionString))
                {
                    objConnection.Open();
                    recordList = SqlMapper.Query<T>(objConnection, queryName, dyParam, commandType: commandType).ToList();
                    objConnection.Close();
                }
            }
            catch (Exception ex)
            {
                objConnection.Close();
                throw ex;
            }
            return recordList;
        }


    }
}
