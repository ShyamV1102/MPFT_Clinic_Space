using MPFT_Clinic_Space.Data.DBClient;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;

namespace MPFT_Clinic_Space.Services.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationDbClient _dbClient;
        public LocationService(ILocationDbClient dbClient)
        {
            _dbClient = dbClient;
        }
        public async Task<ResultModel<List<RegionDto>>> GetRegionList()
        {
            var resultModel = new ResultModel<List<RegionDto>>();
            var result = await _dbClient.GetRegionList();
            if(result.Count == 0)
            {
                resultModel.Message = "Error getting region list";
                return resultModel;
            }
            resultModel.IsSuccess = true;
            resultModel.Data = result;

            return resultModel;
        }

        public async Task<ResultModel<List<SiteDto>>> GetSiteList(int regionId)
        {
            var resultModel = new ResultModel<List<SiteDto>>();
            var result = await _dbClient.GetSiteList(regionId);
            if (result.Count == 0)
            {
                resultModel.Message = "No sites found for this region";
                return resultModel;
            }
            resultModel.IsSuccess = true;
            resultModel.Data = result;

            return resultModel;
        }
        public async Task<ResultModel<List<BuildingDto>>> GetBuildingList(int siteId)
        {
            var resultModel = new ResultModel<List<BuildingDto>>();
            var result = await _dbClient.GetBuildingList(siteId);
            if (result.Count == 0)
            {
                resultModel.Message = "No buildings found for this site";
                return resultModel;
            }
            resultModel.IsSuccess = true;
            resultModel.Data = result;

            return resultModel;
        }
    }
}
