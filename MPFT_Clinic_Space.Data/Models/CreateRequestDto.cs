using System.ComponentModel.DataAnnotations;

namespace MPFT_Clinic_Space.Data.Models
{
    public class CreateRequestDto
    {
        [Required, MaxLength(50)]
        public string CostCode { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string BudgetHolderName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(256)]
        public string BudgetHolderEmail { get; set; } = string.Empty;

        [Required]
        public int? BuildingId { get; set; }

        [Required]
        public DateTime? StartDateTime { get; set; }

        [Required]
        public DateTime? EndDateTime { get; set; }

        public bool SinkRequired { get; set; }
        public bool ClinicalCouchRequired { get; set; }

        [MaxLength(1000)]
        public string? AdditionalRequirements { get; set; }

        public bool TermsAccepted { get; set; }
    }
}