using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class ProposalBureauScoreRequest
    {
        [Required(ErrorMessage = "Proposal ID is required")]
        [StringLength(16, ErrorMessage = "Provide a Valid Proposal ID")]
        [JsonProperty("ProposalID")]
        public int proposalId { get; set; }

        [Required(ErrorMessage = "Internal Score ID is required")]
        [JsonProperty("InternalScore")]
        public decimal bureauScore { get; set; }
        [Required(ErrorMessage = "Type of Proposal is required")]
        [JsonProperty("Type")]
        public string type { get; set; }
        public string enterby { get; set; }
        public string  customerId{get;set;}
    }
    public class GetInternalScoreRequest
    {
        [Required(ErrorMessage = "Proposal ID is required")]
        [StringLength(16, ErrorMessage = "Provide a Valid Proposal ID")]
        [JsonProperty("ProposalID")]
        public int proposalId { get; set; }
       
    }
    public class ProposalInternalScoreRequest
    {
        [Required(ErrorMessage = "Proposal ID is required")]
        [StringLength(16, ErrorMessage = "Provide a Valid Proposal ID")]
        [JsonProperty("ProposalID")]
        public int proposalId { get; set; }

        [Required(ErrorMessage = "Internal Score ID is required")]
        [JsonProperty("InternalScore")]
        public decimal internalScore { get; set; }
      
        
        public string customerId { get; set; }
    }
}
