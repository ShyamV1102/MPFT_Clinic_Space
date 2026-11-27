using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Data.DBClient
{
    public interface IClinicSpaceRequestDbClient
    {
        Task<int> CreateNewRequest(ClinicalSpaceRequest request);
        Task<List<RequestSummaryDto>> GetRequestList(int requesterId);
        Task<List<RequestSummaryDto>> GetAdminRequestList();
        Task<RequestDetailDto?> GetRequestById(int requestId, int userId, bool isAdmin);
        Task<int> RequestApproval(int requestId, RequestStatus newStatus, int adminId);
        Task<bool> BuildingExists(int buildingId);
    }
}
