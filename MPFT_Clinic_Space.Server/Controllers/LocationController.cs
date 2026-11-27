using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MPFT_Clinic_Space.Services.Interfaces;

namespace MPFT_Clinic_Space.Server.Controllers
{
    [Authorize(Roles = "Requester")]
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;
        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet("GetRegionList")]
        public async Task<IActionResult> GetRegionList()
        {
            var result = await _locationService.GetRegionList();
            if(!result.IsSuccess)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet("GetSiteList/{regionId}")]
        public async Task<IActionResult> GetSiteList(int regionId)
        {
            var result = await _locationService.GetSiteList(regionId);
            if (!result.IsSuccess)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet("GetBuildingList/{siteId}")]
        public async Task<IActionResult> GetBuildingList(int siteId)
        {
            var result = await _locationService.GetBuildingList(siteId);
            if (!result.IsSuccess)
                return NotFound(result);
            return Ok(result);
        }

    }
}
