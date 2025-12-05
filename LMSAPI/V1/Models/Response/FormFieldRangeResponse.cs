using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
namespace LMSAPI.V1.Models.Response
{
    public class FormFieldRangeResponse : BaseResponse
    {
        public List<FormProperties> formList { get; set; } 
        public List<CommonMasterProperties> statusList { get; set; }
        public List<CommonMasterProperties> typeList { get; set; }
        public List<FormFieldRangeProperties> formFieldList { get; set; }    
    }
    public class FormResponse : BaseResponse
    {
        public List<FormProperties> formList { get; set; }   
    }
    public class FunctionResponse : BaseResponse
    {
        public List<FunctionProperties> functionList { get; set; }
    }
    public class FieldResponse : BaseResponse
    {
        public List<FieldProperties> fieldList { get; set; }
    }
}
