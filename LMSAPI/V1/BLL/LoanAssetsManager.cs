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
    public class LoanAssetsManager
    {
        DocconnectionHandler DocconnectionHandler = new DocconnectionHandler();
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public LoanAssetVehicleDataResponse GetLoanAssetVehicleDetsils(int optionId, string searchValue, int flag)
        {
            LoanAssetVehicleDataResponse loanAssetVehicleDataResponse = new LoanAssetVehicleDataResponse();
            try
            {
                int tw_product = dbConnectionHandler.ExecuteScalar<int>(" select count(*) from application_mst t,loan_asset_vehicle_dtl tt where t.application_id='" + searchValue + "' and tt.application_id=t.application_id", DbConnectionHandler.SQLMode.Query, null);
                int cv_product = dbConnectionHandler.ExecuteScalar<int>(" select count(*) from cv_los.application_mst t,cv_los.loan_asset_vehicle_dtl tt where t.application_id='" + searchValue + "' and tt.application_id=t.application_id", DbConnectionHandler.SQLMode.Query, null);

                if (tw_product > 0)
                {


                    if (optionId == 1) // All
                    {
                        loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from loan_asset_vehicle_dtl t left join loan_asset_dtl dt on t.application_id = dt.application_id left join asset_models c on dt.asset_model = c.asset_model_id", DbConnectionHandler.SQLMode.Query, null);
                    }
                    else if (optionId == 2) // Application ID
                    {
                        bool b = int.TryParse(searchValue, out int result);
                        int applicationCount;
                        applicationCount = dbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                        if (applicationCount == 0)
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid application no ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }
                        if (flag != 1)
                        {
                            applicationCount = dbConnectionHandler.GetRecord<int>(" select count(*) from loan_asset_vehicle_dtl t where t.application_id='" + result + "' and  t.approve_sendback_ind='A'", DbConnectionHandler.SQLMode.Query, null);

                            if (applicationCount > 0)
                            {
                                loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                                loanAssetVehicleDataResponse.status.message = "Vehicle Details Already Updated.";
                                loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                                return loanAssetVehicleDataResponse;
                            }
                        }

                        if (b == true)
                        {
                            loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from  " +
                                "loan_asset_vehicle_dtl t left join loan_asset_dtl dt on t.application_id = dt.application_id left join asset_models c on dt.asset_model = c.asset_model_id   where  t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                            if (loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count() > 0)
                            {
                                loanAssetVehicleDataResponse.rcDocument = Get(loanAssetVehicleDataResponse.LoanAssetVehicleDataList[0].RC_DOC_ID);

                            }
                            if (loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count == 0)
                            {
                                loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select '' application_id,'' asset_id,t.engine_no  engine_number,t.chassis_no chassis_number,'' fip_number,'' delivery_date,'' regisration_number,'' registration_date,'' rto_id,'' name_registered,'' Registration_Expiry_Date,'' RC_Received_Date,'' Manufacture_Year,'' Color,'' Vehicle_Capacity,'' Asset_Life,'' Initial_Odometer_Reading,'' Exshowroom_Price,'' Road_Tax,'' RT_Office,'' remarks,'' rt_office , nvl(b.HYPOTHECATED,'0')  hypothetic_value from loan_quotpdd_dtl t left join insurance_Details b on  t.APPLICATION_ID =b.APPLICATION_ID   where t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);

                            }
                        }

                    }
                    else if (optionId == 3) // Asset ID
                    {
                        int assetCount;
                        assetCount = dbConnectionHandler.GetRecord<int>("select count(*) from loan_asset_dtl where asset_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (assetCount == 0)
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid asset id ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }
                        loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from  " +
                            "loan_asset_vehicle_dtl t left join loan_asset_dtl dt on t.application_id = dt.application_id left join asset_models c on dt.asset_model = c.asset_model_id where t.asset_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                    }
                    else if (optionId == 4) // loan id created on 19-aug-2020
                    {
                        string application_id = string.Empty;
                        application_id = dbConnectionHandler.GetRecord<string>("select t.application_id  from loan_master t where t.loan_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (string.IsNullOrEmpty(application_id))
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid Loan id ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }

                        //query = " select t.*, 'RTO-' || rto_id rt_office, c.asset_model_name assetModelName" +
                        //        " from loan_asset_vehicle_dtl t" +
                        //        " left join loan_asset_dtl dt on t.application_id = dt.application_id" +
                        //        " left join asset_models c on dt.asset_model = c.asset_model_id" +
                        //        " left outer join loan_master lm on lm.application_id = t.application_id and lm.application_id = dt.application_id" +
                        //        " where lm.loan_id = '"+ searchValue + "' ";
                        bool b = int.TryParse(application_id, out int result);
                        int applicationCount;
                        applicationCount = dbConnectionHandler.GetRecord<int>("select count(*) from application_mst where application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                        if (applicationCount == 0)
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid application no ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }
                        if (b == true)
                        {
                            loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from  " +
                                "loan_asset_vehicle_dtl t left join loan_asset_dtl dt on t.application_id = dt.application_id left join asset_models c on dt.asset_model = c.asset_model_id where  t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                            if (loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count == 0)
                            {
                                loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select '' application_id,'' asset_id,t.engine_no  engine_number,t.chassis_no chassis_number,'' fip_number,'' delivery_date,'' regisration_number,'' registration_date,'' rto_id,'' name_registered,'' Registration_Expiry_Date,'' RC_Received_Date,'' Manufacture_Year,'' Color,'' Vehicle_Capacity,'' Asset_Life,'' Initial_Odometer_Reading,'' Exshowroom_Price,'' Road_Tax,'' RT_Office,'' remarks,'' rt_office from loan_quotpdd_dtl t where t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                            }
                        }
                    }
                    else
                    {
                        loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                        loanAssetVehicleDataResponse.status.message = "Please provide a valid search option 1- All | 2- Application ID | 3- Asset ID ";
                        loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                        return loanAssetVehicleDataResponse;
                    }
                    loanAssetVehicleDataResponse.status.code = loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count() > 0 ? APIStatus.success : APIStatus.no_Data_Found;
                    loanAssetVehicleDataResponse.status.message = loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count() > 0 ? "Asset Vehicle details fetched" : "No data found";
                    loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                    return loanAssetVehicleDataResponse;
                }
                else if (cv_product > 0 && tw_product==0)
                {


                    if (optionId == 1) // All
                    {
                        loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from cv_los.loan_asset_vehicle_dtl t left join cv_los.loan_asset_dtl dt on t.application_id = dt.application_id left join cv_los.asset_models c on dt.asset_model = c.asset_model_id", DbConnectionHandler.SQLMode.Query, null);
                    }
                    else if (optionId == 2) // Application ID
                    {
                        bool b = int.TryParse(searchValue, out int result);
                        int applicationCount;
                        applicationCount = dbConnectionHandler.GetRecord<int>("select count(*) from cv_los.application_mst where application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                        if (applicationCount == 0)
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid application no ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }
                        if (flag != 1)
                        {
                            applicationCount = dbConnectionHandler.GetRecord<int>(" select count(*) from cv_los.loan_asset_vehicle_dtl t where t.application_id='" + result + "' and  t.approve_sendback_ind='A'", DbConnectionHandler.SQLMode.Query, null);

                            if (applicationCount > 0)
                            {
                                loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                                loanAssetVehicleDataResponse.status.message = "Vehicle Details Already Updated.";
                                loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                                return loanAssetVehicleDataResponse;
                            }
                        }

                        if (b == true)
                        {
                            loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from  " +
                                "cv_los.loan_asset_vehicle_dtl t left join cv_los.loan_asset_dtl dt on t.application_id = dt.application_id left join cv_los.asset_models c on dt.asset_model = c.asset_model_id   where  t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                            if (loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count() > 0)
                            {
                                loanAssetVehicleDataResponse.rcDocument = Get(loanAssetVehicleDataResponse.LoanAssetVehicleDataList[0].RC_DOC_ID);

                            }
                            if (loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count == 0)
                            {
                                loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select '' application_id,'' asset_id,t.engine_no  engine_number,t.chassis_no chassis_number,'' fip_number,'' delivery_date,'' regisration_number,'' registration_date,'' rto_id,'' name_registered,'' Registration_Expiry_Date,'' RC_Received_Date,'' Manufacture_Year,'' Color,'' Vehicle_Capacity,'' Asset_Life,'' Initial_Odometer_Reading,'' Exshowroom_Price,'' Road_Tax,'' RT_Office,'' remarks,'' rt_office , nvl(b.HYPOTHECATED,'0')  hypothetic_value from cv_los. loan_quotpdd_dtl t left join cv_los.insurance_Details b on  t.APPLICATION_ID =b.APPLICATION_ID   where t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);

                            }
                        }

                    }
                    else if (optionId == 3) // Asset ID
                    {
                        int assetCount;
                        assetCount = dbConnectionHandler.GetRecord<int>("select count(*) from cv_los.loan_asset_dtl where asset_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (assetCount == 0)
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid asset id ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }
                        loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from  " +
                            "cv_los.loan_asset_vehicle_dtl t left join cv_los.loan_asset_dtl dt on t.application_id = dt.application_id left join cv_los.asset_models c on dt.asset_model = c.asset_model_id where t.asset_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                    }
                    else if (optionId == 4) // loan id created on 19-aug-2020
                    {
                        string application_id = string.Empty;
                        application_id = dbConnectionHandler.GetRecord<string>("select t.application_id  from loan_master t where t.loan_id='" + searchValue + "'", DbConnectionHandler.SQLMode.Query, null);
                        if (string.IsNullOrEmpty(application_id))
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid Loan id ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }

                        //query = " select t.*, 'RTO-' || rto_id rt_office, c.asset_model_name assetModelName" +
                        //        " from loan_asset_vehicle_dtl t" +
                        //        " left join loan_asset_dtl dt on t.application_id = dt.application_id" +
                        //        " left join asset_models c on dt.asset_model = c.asset_model_id" +
                        //        " left outer join loan_master lm on lm.application_id = t.application_id and lm.application_id = dt.application_id" +
                        //        " where lm.loan_id = '"+ searchValue + "' ";
                        bool b = int.TryParse(application_id, out int result);
                        int applicationCount;
                        applicationCount = dbConnectionHandler.GetRecord<int>("select count(*) from cv_los.application_mst where application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                        if (applicationCount == 0)
                        {
                            loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                            loanAssetVehicleDataResponse.status.message = "Please provide a valid application no ";
                            loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                            return loanAssetVehicleDataResponse;
                        }
                        if (b == true)
                        {
                            loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select t.*,'RTO-'||rto_id rt_office,c.asset_model_name assetModelName from  " +
                                "cv_los.loan_asset_vehicle_dtl t left join cv_los.loan_asset_dtl dt on t.application_id = dt.application_id left join cv_los.asset_models c on dt.asset_model = c.asset_model_id where  t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                            if (loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count == 0)
                            {
                                loanAssetVehicleDataResponse.LoanAssetVehicleDataList = dbConnectionHandler.GetRecords<LoanAssetVehicleProperties>("select '' application_id,'' asset_id,t.engine_no  engine_number,t.chassis_no chassis_number,'' fip_number,'' delivery_date,'' regisration_number,'' registration_date,'' rto_id,'' name_registered,'' Registration_Expiry_Date,'' RC_Received_Date,'' Manufacture_Year,'' Color,'' Vehicle_Capacity,'' Asset_Life,'' Initial_Odometer_Reading,'' Exshowroom_Price,'' Road_Tax,'' RT_Office,'' remarks,'' rt_office from cv_los.loan_quotpdd_dtl t where t.application_id=" + result, DbConnectionHandler.SQLMode.Query, null);
                            }
                        }
                    }
                    else
                    {
                        loanAssetVehicleDataResponse.status.code = APIStatus.invalidParameterValue;
                        loanAssetVehicleDataResponse.status.message = "Please provide a valid search option 1- All | 2- Application ID | 3- Asset ID ";
                        loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                        return loanAssetVehicleDataResponse;
                    }
                    loanAssetVehicleDataResponse.status.code = loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count() > 0 ? APIStatus.success : APIStatus.no_Data_Found;
                    loanAssetVehicleDataResponse.status.message = loanAssetVehicleDataResponse.LoanAssetVehicleDataList.Count() > 0 ? "Asset Vehicle details fetched" : "No data found";
                    loanAssetVehicleDataResponse.status.flag = ProcessStatus.success;
                    return loanAssetVehicleDataResponse;
                }
            }
            catch (Exception ex)
            {
                loanAssetVehicleDataResponse.status.code = APIStatus.failed;
                loanAssetVehicleDataResponse.status.message = "Internal Server Error";
                loanAssetVehicleDataResponse.status.flag = ProcessStatus.failed;
                string error = dbConnectionHandler.InsertErrorLog("LoanAssets/GetVehicleDetails", "", ex.Message, null);

                return loanAssetVehicleDataResponse;
            }
            return loanAssetVehicleDataResponse;
        }

        private RCDocumentProperties Get(int DocumentNo)
        {
            MongoDbConnectionHandler mongoDbConnectionHandler = new MongoDbConnectionHandler();
            OracleDocManger docManger = new OracleDocManger();
            RCDocumentProperties applicationDocument = new RCDocumentProperties();
            try
            {
                int Docflag = dbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111 ", DbConnectionHandler.SQLMode.Query, null);
                if (Docflag == 0)
                {
                    applicationDocument = mongoDbConnectionHandler.Select<RCDocumentProperties>("RC_Document", "DocumentNo", DocumentNo);

                }
                else
                {
                    applicationDocument = docManger.GetPDDRCDocument(DocumentNo);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return applicationDocument;
        }

        
    }
}
