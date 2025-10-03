using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web_API.Controllers
{
    [ApiController]
    [Route("api/items")]
    public class ItemController : ControllerBase
    {
        private readonly IItemRepository _items;

        public ItemController(IItemRepository items)
        {
            _items = items;
        }

        // GET: /api/items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Item>>> GetAllItems()
        {
            var result = await _items.ListAsync();
            return Ok(result);
        }

        // GET: /api/items/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Item>> GetItemById(Guid id)
        {
            var item = await _items.GetAsync(id);
            if (item == null)
                return NotFound(new { message = $"Item {id} not found" });

            return Ok(item);
        }
    }
}
