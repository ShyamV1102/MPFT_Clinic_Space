namespace MPFT_Clinic_Space.Data.Models
{
    public class RequestSummaryDto
    {
        public int Id { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string RegionName { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string BuildingName { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}