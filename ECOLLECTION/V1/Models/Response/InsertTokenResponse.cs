using APIBaseClassLibrary.V1.Models.Response;
using ECOLLECTION.V1.Models.Properties;
using System.Collections.Generic;

namespace ECOLLECTION.V1.Models.Response
{
    public class InsertTokenResponse :BaseResponse
    {
        public List<InsertTokenProperties> Properties { get; set; }
    }
}
