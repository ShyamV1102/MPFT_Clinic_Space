using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Services.Interfaces
{
    public interface ILocationService
    {
        Task<ResultModel<List<RegionDto>>> GetRegionList();
        Task<ResultModel<List<SiteDto>>> GetSiteList(int regionId);
        Task<ResultModel<List<BuildingDto>>> GetBuildingList(int siteId);
    }
}
