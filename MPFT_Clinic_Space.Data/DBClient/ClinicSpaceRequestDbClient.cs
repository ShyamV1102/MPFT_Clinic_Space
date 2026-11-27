using Microsoft.EntityFrameworkCore;
using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Data.DBClient
{
    public class ClinicSpaceRequestDbClient : IClinicSpaceRequestDbClient
    {
        private readonly ClinicSpaceDbContext _context;
        public ClinicSpaceRequestDbClient(ClinicSpaceDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task <int> CreateNewRequest(ClinicalSpaceRequest request)
        {
            _context.ClinicalSpaceRequests.Add(request);
            await _context.SaveChangesAsync();
            return request.Id;
        }

        public async Task<List<RequestSummaryDto>> GetRequestList(int requesterId)
        {
            return await _context.ClinicalSpaceRequests
                .AsNoTracking()
                .Where(r => r.RequesterId == requesterId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RequestSummaryDto
                {
                    Id = r.Id,
                    BuildingName = r.Building.Name,
                    SiteName = r.Building.Site.Name,
                    RegionName = r.Building.Site.Region.Name,
                    StartDateTime = r.StartDateTime,
                    EndDateTime = r.EndDateTime,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<RequestSummaryDto>> GetAdminRequestList()
        {
            return await _context.ClinicalSpaceRequests
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RequestSummaryDto
                {
                    Id = r.Id,
                    RequesterName = r.Requester.Name,
                    BuildingName = r.Building.Name,
                    SiteName = r.Building.Site.Name,
                    RegionName = r.Building.Site.Region.Name,
                    StartDateTime = r.StartDateTime,
                    EndDateTime = r.EndDateTime,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<RequestDetailDto?> GetRequestById(int requestId, int userId, bool isAdmin)
        {
            return await _context.ClinicalSpaceRequests
                .AsNoTracking()
                .Where(r => r.Id == requestId && (isAdmin || r.RequesterId == userId))
                .Select(r => new RequestDetailDto
                {
                    Id = r.Id,
                    RequesterName = r.Requester.Name,
                    RequesterEmail = r.Requester.Email,
                    CostCode = r.CostCode,
                    BudgetHolderName = r.BudgetHolderName,
                    BudgetHolderEmail = r.BudgetHolderEmail,
                    RegionName = r.Building.Site.Region.Name,
                    SiteName = r.Building.Site.Name,
                    BuildingName = r.Building.Name,
                    StartDateTime = r.StartDateTime,
                    EndDateTime = r.EndDateTime,
                    SinkRequired = r.SinkRequired,
                    ClinicalCouchRequired = r.ClinicalCouchRequired,
                    AdditionalRequirements = r.AdditionalRequirements,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt,
                    ProcessedByName = r.ProcessedBy != null ? r.ProcessedBy.Name : null,
                    ProcessedAt = r.ProcessedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> RequestApproval(int requestId, RequestStatus newStatus, int adminId)
        {
            return await _context.ClinicalSpaceRequests
                .Where(r => r.Id == requestId && r.Status == RequestStatus.Submitted)
                .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, newStatus)
                .SetProperty(r => r.ProcessedById, adminId)
                .SetProperty(r => r.ProcessedAt, DateTime.UtcNow)
                .SetProperty(r => r.UpdatedAt, DateTime.UtcNow)
                );
        }

        public async Task<bool> BuildingExists(int buildingId)
        {
            return await _context.Buildings.AnyAsync(b => b.Id == buildingId);
        }
    }
}
