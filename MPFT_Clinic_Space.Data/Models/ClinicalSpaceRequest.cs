using System.ComponentModel.DataAnnotations;

namespace MPFT_Clinic_Space.Data.Models
{
    public class ClinicalSpaceRequest
    {
        public int Id { get; set; }

        public int RequesterId { get; set; }
        public User Requester { get; set; } = null!;

        [Required, MaxLength(50)]
        public string CostCode { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string BudgetHolderName { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string BudgetHolderEmail { get; set; } = string.Empty;

        public int BuildingId { get; set; }
        public Building Building { get; set; } = null!;

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public bool SinkRequired { get; set; }
        public bool ClinicalCouchRequired { get; set; }

        [MaxLength(1000)]
        public string? AdditionalRequirements { get; set; }

        public DateTime TermsAcceptedAt { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Submitted;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? ProcessedById { get; set; }
        public User? ProcessedBy { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
