using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace MPFT_Clinic_Space.Data.Models
{
    public class ResultModel<T>
    {
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        [AllowNull]
        public T Data { get; set; } 
    }
}
