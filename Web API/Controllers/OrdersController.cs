using Application.Services;
using Core.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Application.DTOs.Order.OrderDTOs;

namespace Web_API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        // POST: /api/orders
        [HttpPost]
        public async Task<ActionResult<OrderHeaderResponse>> CreateOrder([FromBody] CreateOrderHeaderRequest request)
        {
            try
            {
                var result = await _orderService.CreateAsync(request);
                return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderHeaderResponse>>> GetAllCustomers()
        {
            var orders = await _orderService.GetAllAsync();
            return Ok(orders);
        }

        // GET: /api/orders/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderHeaderResponse>> GetOrderById(Guid id)
        {
            try
            {
                var order = await _orderService.GetAsync(id);
            if (order == null)
                return NotFound(new { error = "Order not found" });

             return Ok(order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("by-customer/{customerId:guid}")]
        public async Task<IActionResult> GetByCustomer(Guid customerId, CancellationToken ct)
        {
            try
            {
                var orders = await _orderService.GetByCustomerAsync(customerId, ct);
                return Ok(orders);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
