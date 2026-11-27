using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Data.Models
{
    public class EmailSettings
    {
        public const string SectionName = "Email";
        public string FromAddress { get; set; } = string.Empty;
        public string OutputDirectory { get; set; } = string.Empty;
    }
}
