using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Services.Interfaces
{
    public interface IClinicSpaceRequestService
    {
        Task<ResultModel<string>> CreateNewRequest(CreateRequestDto request, int requesterId, DateTime date);

        Task<ResultModel<List<RequestSummaryDto>>> GetRequestList(int requesterId, string role);
        Task<ResultModel<RequestDetailDto>> GetRequestById(int requestId, int userId, string role);
        Task<ResultModel<string>> RequestApproval(RequestApprovalDto dto, int adminId);

    }
}
