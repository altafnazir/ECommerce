using Inventory.Application.Stock.DTOs;
using Inventory.Application.Stock.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(
            IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpPost("stock")]
        public async Task<IActionResult> AddStock(
            AddStockRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _inventoryService.AddStockAsync(
                request,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("{productId:guid}")]
        public async Task<IActionResult> GetStock(
            Guid productId,
            CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetStockAsync(
                productId,
                cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("{productId:guid}/reserve")]
        public async Task<IActionResult> ReserveStock(
            Guid productId,
            [FromQuery] int quantity,
            CancellationToken cancellationToken)
        {
            var result = await _inventoryService.ReserveStockAsync(
                productId,
                quantity,
                cancellationToken);

            return Ok(result);
        }

        [HttpPost("{productId:guid}/release")]
        public async Task<IActionResult> ReleaseStock(
            Guid productId,
            [FromQuery] int quantity,
            CancellationToken cancellationToken)
        {
            var result = await _inventoryService.ReleaseStockAsync(
                productId,
                quantity,
                cancellationToken);

            return Ok(result);
        }
    }
}
