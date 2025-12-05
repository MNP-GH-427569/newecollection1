using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class ReportsRequest
    {
    }
    public class GetReportRequest
    {
        [Required(ErrorMessage = "FirmId is required")]
        public int FirmID { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Product id is required")]
        public int ProductID { get; set; }

    }
}
