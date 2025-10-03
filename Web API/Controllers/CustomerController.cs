using Application.Services;
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Application.DTOs.Customer.CustomerDTOs;

namespace Web_API.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customers;

        public CustomerController(CustomerService customers)
        {
            _customers = customers;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAllCustomers()
        {
            var customers = await _customers.GetAllAsync();
            return Ok(customers);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdCustomer = await _customers.AddAsync(request, ct);
                return CreatedAtAction(nameof(GetById), new { id = createdCustomer.UserId }, createdCustomer);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var customer = await _customers.GetByIdAsync(id, ct);
            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

    }
}
