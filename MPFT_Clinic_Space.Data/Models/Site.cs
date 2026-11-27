using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MPFT_Clinic_Space.Data.Models
{
    [Index(nameof(RegionId), nameof(Name), IsUnique = true)]
    public class Site
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public Region Region { get; set; } = null!;
        public List<Building> Buildings { get; set; } = new();
    }
}
