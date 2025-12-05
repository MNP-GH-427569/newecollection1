using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class EmployeResponse:BaseResponse
    {
        public EmployeResponse()
        {
            IsDataAvailable = false;
            employeeData = new EmployeeData();
        }

        public EmployeeData employeeData { get; set; }
        public List<EmployeeData> employeeDatas { get; set; }
        public BranchMasterResponsee branchMasters
        {
            get; set;
        }
        public bool IsDataAvailable { get; set; }

        public string errorStatus { get; set; }
        public string msg { get; set; }
        public int concurrentCheck { get; set; }
        public string concurrentCheckmsg { get; set; }


        public class EmployeeData
        {

            public string userName { get; set; }
            public string userId { get; set; }
            public string mobile { get; set; }
            public string email { get; set; }
            public string branchId { get; set; }
            public string branchName { get; set; }

            public string stateId { get; set; }
            public string stateName { get; set; }

            public string zoneId { get; set; }
            public string zoneName { get; set; }
            public string otpFlag { get; set; }

        }
        public class BranchMasterResponsee
        {
            public BranchMasterResponsee()
            {
                isDataAvailable = false;
            }
            public bool isDataAvailable { get; set; }

            public List<BranchMasterData> branchMasterProperties { get; set; }

        }
        public class BranchMasterData
        {
            public string branch { get; set; }
            public long branchId { get; set; }


        }
    }
}
