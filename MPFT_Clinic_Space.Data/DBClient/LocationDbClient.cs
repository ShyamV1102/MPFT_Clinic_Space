using Microsoft.EntityFrameworkCore;
using MPFT_Clinic_Space.Data.Models;

namespace MPFT_Clinic_Space.Data.DBClient
{
    public class LocationDbClient : ILocationDbClient
    {
        private readonly ClinicSpaceDbContext _dbContext;
        public LocationDbClient(ClinicSpaceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<RegionDto>> GetRegionList()
        {
            return await _dbContext.Regions
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new RegionDto
                {
                    Id = r.Id,
                    Name = r.Name,
                })
                .ToListAsync();
        }

        public async Task<List<SiteDto>> GetSiteList(int regionId)
        {
            return await _dbContext.Sites
                .AsNoTracking()
                .Where(s => s.RegionId == regionId)
                .OrderBy(s => s.Name)
                .Select(s => new SiteDto
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .ToListAsync();
        }
        public async Task<List<BuildingDto>> GetBuildingList(int siteId)
        {
            return await _dbContext.Buildings
                .AsNoTracking()
                .Where(b => b.SiteId == siteId)
                .OrderBy(b => b.Name)
                .Select(b => new BuildingDto
                {
                    Id = b.Id,
                    Name = b.Name
                })
                .ToListAsync();
        }
    }
}
