using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MPFT_Clinic_Space.Data.Models
{
    [Index(nameof(SiteId), nameof(Name), IsUnique = true)]
    public class Building
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public int SiteId { get; set; }
        public Site Site { get; set; } = null!;
    }
}
