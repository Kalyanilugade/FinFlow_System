using FinFlow.Application.DTOs.Expense;
using FinFlow.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace FinFlow.API.Controllers
{
    [ApiController]

    [Route("api/expense")]

    [Authorize]
    public class ExpenseController
        : ControllerBase
    {
        private readonly IExpenseService
            _expenseService;

        public ExpenseController(
            IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(
                User.FindFirst(
                    ClaimTypes.NameIdentifier)
                ?.Value!);
        }

        [HttpPost]
        public async Task<IActionResult>
            AddExpense(ExpenseDto dto)
        {
            await _expenseService
                .AddExpenseAsync(
                    GetUserId(),
                    dto);

            return Ok("Expense Added");
        }

        [HttpGet]
        public async Task<IActionResult>
            GetExpense()
        {
            var result =
                await _expenseService
                .GetUserExpenseAsync(
                    GetUserId());

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>
            DeleteExpense(Guid id)
        {
            await _expenseService
                .DeleteExpenseAsync(
                    id,
                    GetUserId());

            return Ok("Deleted");
        }
    }
}