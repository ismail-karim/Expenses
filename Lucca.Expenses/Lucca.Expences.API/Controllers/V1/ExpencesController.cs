using AutoMapper;
using Lucca.Expences.Application.Dtos;
using Lucca.Expences.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Lucca.Expences.API.Controllers.V1
{
    [Route(Routes.API_V1 + Routes.Expences)]
    [ApiController]
    public class ExpencesController
        (ILogger<ExpencesController> logger,
        IExpenseService expenseService,
        IMapper mapper
        ) : BaseController(logger)
    {

        /// <summary>
        /// Create an expense
        /// </summary>
        /// <param name="dto">The Expense to create</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns>
        /// The created <see cref="CreationExpenseResultDto"/>
        /// </returns>
        /// <response code="201">
        /// The given <see cref="CreateExpenseDto"/> created successfully
        /// </response>
        /// <response code="500">
        /// An error has occurred
        /// </response>
        [HttpPost("create")]
        [SwaggerResponse(StatusCodes.Status201Created, null, typeof(CreationExpenseResultDto), ApplicationJson)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, null, typeof(ProblemDetails), ApplicationProblemJson)]
        public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseDto dto, CancellationToken cancellationToken)
        {
            var result = await expenseService.CreateExpenseAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(RetreiveExpenseById), result);
        }



        /// <summary>
        /// Retreive expense 
        /// </summary>
        /// <param name="id">The id of <see cref="ExpenseDto"/></param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns>The <see cref="ExpenseDto"/> retreived</returns>
        /// <response code="200">
        /// The expense withe the given id was found
        /// </response>
        /// <response code="500">
        /// An error has occurred
        /// </response>
        [HttpGet("expense-by-id")]
        [SwaggerResponse(StatusCodes.Status200OK, null, typeof(ExpenseDto), ApplicationJson)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, null, typeof(ProblemDetails), ApplicationProblemJson)]
        public async Task<IActionResult> RetreiveExpenseById([FromQuery] int id, CancellationToken cancellationToken)
        {
            var expense = await expenseService.GetById(id, cancellationToken);
            return Ok(mapper.Map<ExpenseDto>(expense));
        }

        /// <summary>
        /// Retreive an expense by user id
        /// </summary>
        /// <param name="userId">The uniq user id</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns></returns>
        /// <response code="200">
        /// The expense withe the given user id was found
        /// </response>
        /// <response code="500">
        /// An error has occurred
        /// </response>
        [HttpGet("expense-by-userId")]
        [SwaggerResponse(StatusCodes.Status200OK, null, typeof(ExpenseDto), ApplicationJson)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, null, typeof(ProblemDetails), ApplicationProblemJson)]
        public async Task<IActionResult> RetreiveExpenseByUserId([FromQuery] int userId, CancellationToken cancellationToken)
        {
            var expense = await expenseService.RetreiveExpenseByUserIdAsync(userId, cancellationToken);
            return Ok(expense);
        }
    }
}
