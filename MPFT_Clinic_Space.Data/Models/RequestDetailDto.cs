namespace MPFT_Clinic_Space.Data.Models
{
    public class RequestDetailDto
    {
        public int Id { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterEmail { get; set; } = string.Empty;
        public string CostCode { get; set; } = string.Empty;
        public string BudgetHolderName { get; set; } = string.Empty;
        public string BudgetHolderEmail { get; set; } = string.Empty;
        public string RegionName { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string BuildingName { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public bool SinkRequired { get; set; }
        public bool ClinicalCouchRequired { get; set; }
        public string? AdditionalRequirements { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? ProcessedByName { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
