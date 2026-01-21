using System.Security.Claims;
using ExpenseTracker.DTOs;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseController : ControllerBase
    {
        private readonly ExpenseService _expenseService;
        public ExpenseController(ExpenseService expenseService)
        {
            _expenseService = expenseService;
        }
        [HttpPost]
         public IActionResult Create(CreateExpenseDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _expenseService.Create(dto, userId);
            return Ok();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(_expenseService.GetUserExpenses(userId));
        }
    }
}