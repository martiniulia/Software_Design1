using FlowerShop.Extensions;
using FlowerShop.Models;
using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class OrdersApiController : ControllerBase
{
    private readonly IOrdersService _ordersService;

    public OrdersApiController(IOrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    [HttpGet]
    [ApiAuthorize]
    public async Task<IActionResult> Get([FromQuery] string? status, [FromQuery] string? fromDate, [FromQuery] string? toDate)
    {
        var role = HttpContext.Session.GetString("UserRole");
        var userId = HttpContext.Session.GetInt32("UserId");
        var canManage = (role == "Admin" || role == "Florist");

        var orders = await _ordersService.GetIndexAsync(canManage, userId, status, fromDate, toDate);
        return Ok(new { success = true, data = orders });
    }

    [HttpGet("{id}")]
    [ApiAuthorize]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _ordersService.GetDetailsAsync(id);
        if (order == null)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Order not found.",
                    code = ApiErrorCodes.ORDER_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var role = HttpContext.Session.GetString("UserRole");
        var userId = HttpContext.Session.GetInt32("UserId");

        if (role != "Admin" && role != "Florist" && order.UserId != userId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                success = false,
                error = new
                {
                    message = "Forbidden. You do not have permission to view this order.",
                    code = ApiErrorCodes.FORBIDDEN,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        return Ok(new { success = true, data = order });
    }

    public class CreateOrderRequest
    {
        public Order Order { get; set; } = null!;
        public List<int>? FlowerIds { get; set; }
        public List<int>? Quantities { get; set; }
    }

    [HttpPost]
    [ApiAuthorize]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        if (request == null || request.Order == null || !ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Invalid order data.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var userId = HttpContext.Session.GetInt32("UserId");
        var flowerIds = request.FlowerIds ?? new List<int>();
        var quantities = request.Quantities ?? new List<int>();

        var result = await _ordersService.CreateAsync(request.Order, flowerIds, quantities, userId!.Value);
        if (!result.Success)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = result.ErrorMessage ?? "Unable to place order due to stock or validation limitations.",
                    code = ApiErrorCodes.OUT_OF_STOCK,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        return StatusCode(StatusCodes.Status201Created, new { success = true, data = new { orderId = result.OrderId } });
    }

    public class UpdateOrderStatusRequest
    {
        public OrderStatus Status { get; set; }
    }

    [HttpPut("{id}/status")]
    [ApiAuthorize]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (request == null)
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Invalid status request.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Florist" && role != "Admin")
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                success = false,
                error = new
                {
                    message = "Forbidden. Only florists or admins can modify order statuses.",
                    code = ApiErrorCodes.FORBIDDEN,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var updated = await _ordersService.UpdateStatusAsync(id, request.Status);
        if (!updated)
        {
            return NotFound(new
            {
                success = false,
                error = new
                {
                    message = "Order not found.",
                    code = ApiErrorCodes.ORDER_NOT_FOUND,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        return Ok(new { success = true, data = true });
    }
}
