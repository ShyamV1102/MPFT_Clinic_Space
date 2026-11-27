using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Data.Models
{
    public class RequestApprovalDto
    {
        public int Id { get; set; }
        public RequestStatus Status { get; set; }
    }
}
