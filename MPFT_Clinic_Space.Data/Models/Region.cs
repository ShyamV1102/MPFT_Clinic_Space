using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MPFT_Clinic_Space.Data.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Region
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public List<Site> Sites { get; set; } = new();
    }
}
