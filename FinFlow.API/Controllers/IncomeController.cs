using FinFlow.Application.DTOs.Income;
using FinFlow.Application.Interfaces;
using FinFlow_Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinFlow.API.Controllers
{
    [ApiController]
    [Route("api/income")]
    [Authorize]
    public class IncomeController(IIncomeService incomeService) : ControllerBase
    {
        private Guid GetUserId() =>
            Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
            throw new UnauthorizedAccessException());

        [HttpPost]
        public async Task<IActionResult> AddIncome(IncomeDto dto)
        {
            await incomeService.AddIncomeAsync(GetUserId(), dto);
            return Ok("Income added");
        }

        [HttpGet]
        public async Task<IActionResult> GetIncome()
        {
            var result = await incomeService.GetUserIncomeAsync(GetUserId());
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIncome(Guid id)
        {
            await incomeService.DeleteIncomeAsync(id, GetUserId());
            return Ok("Deleted");
        }
    }
}