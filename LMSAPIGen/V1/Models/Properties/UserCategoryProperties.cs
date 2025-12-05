using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class UserCategoryProperties
    {
        public int categoryId { get; set; }
        public string categoryName { get; set; }
    }
    public class CategoryDetailsProperties
    {
        public string displayValue { get; set; }
        public string displayName { get; set; }
    }

    public class fieldNameProperty
    {
        public string valueField { get; set; }
        public string displayField { get; set; }

        public string tableName { get; set; }
    }
}
