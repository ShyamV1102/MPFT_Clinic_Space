using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Data.DBClient
{
    public interface ILocationDbClient
    {
        Task<List<RegionDto>> GetRegionList();
        Task<List<SiteDto>> GetSiteList(int regionId);
        Task<List<BuildingDto>> GetBuildingList(int siteId);
    }
}
