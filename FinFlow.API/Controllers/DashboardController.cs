using FinFlow.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace FinFlow.API.Controllers
{
    [ApiController]

    [Route("api/dashboard")]

    [Authorize]
    public class DashboardController
        : ControllerBase
    {
        private readonly IDashboardService
            _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService =
                dashboardService;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(
                User.FindFirst(
                    ClaimTypes.NameIdentifier)
                ?.Value!);
        }

        [HttpGet]
        public async Task<IActionResult>
            GetDashboard()
        {
            var result =
                await _dashboardService
                .GetDashboardAsync(
                    GetUserId());

            return Ok(result);
        }
    }
}