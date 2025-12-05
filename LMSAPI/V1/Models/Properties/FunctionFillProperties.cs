using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class FunctionFillProperties
    {
        public string FUNCTION_ID { get; set; }
        public string FUNCTION_NAME { get; set; }
        public string ROUTER_LINK { get; set; }
        public string HREF { get; set; }
        public int HAS_SUB_MENU { get; set; }
        public int PARENT_ID { get; set; }
        public string ICON { get; set; }

    }
}
