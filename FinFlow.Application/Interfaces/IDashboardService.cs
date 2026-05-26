using FinFlow.Application.DTOs.Dashboard;

namespace FinFlow.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto>
            GetDashboardAsync(Guid userId);
    }
}