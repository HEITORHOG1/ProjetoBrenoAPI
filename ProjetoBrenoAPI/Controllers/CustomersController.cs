using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoBrenoAPI.Application.Customers;
using ProjetoBrenoAPI.Models.Customers;

namespace ProjetoBrenoAPI.Controllers
{
    [ApiController]
    [Route("clientes")]
    [Authorize]
    public sealed class CustomersController : ControllerBase
    {
        private readonly ICustomerRegistrationService _customerRegistrationService;

        public CustomersController(ICustomerRegistrationService customerRegistrationService)
        {
            _customerRegistrationService = customerRegistrationService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _customerRegistrationService.RegisterAsync(request, HttpContext.RequestAborted);
            if (!result.CepFound)
            {
                return BadRequest(new { message = "CEP not found.", cep = result.Cep });
            }

            return Created($"/clientes/{result.Id}", result);
        }
    }
}
