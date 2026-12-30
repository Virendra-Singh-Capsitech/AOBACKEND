using AOBACKEND.Entities.SA100;
using AOBACKEND.Entities.SA100.Forms;
using System;
using System.Collections.Generic;

namespace AOBACKEND.Models.SA100
{
    // Create Tax Return DTO
    public class CreateTaxReturnDTO
    {
        public int YearId { get; set; }
        public int RefNo { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsSA102 { get; set; }
        public bool IsSA103 { get; set; }
    }

    // Complete SA100 Return DTO
    public class SA100ReturnDTO
    {
        public string Id { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public int YearId { get; set; }
        public int RefNo { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";

        // Supplementary Form Selection
        public bool IsSA102 { get; set; }
        public bool IsSA103 { get; set; }

        // SA100 Main Form
        public SA100Form SA100 { get; set; } = new();

        // SA102 Supplementary Form
        public List<SA102Form> SA102 { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // SA100 Return Response DTO
    public class SA100ReturnResponseDTO
    {
        public string Id { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public int YearId { get; set; }
        public int RefNo { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsSA102 { get; set; }
        public bool IsSA103 { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
