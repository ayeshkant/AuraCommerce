using AuraCommerce.Orders.Api.Contracts;
using AuraCommerce.Orders.Application.DTOs;
using AuraCommerce.Orders.Application.Services;
using AuraCommerce.Orders.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuraCommerce.Orders.Api.Controllers
{
    [Route("api/orders")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService orderService;
        private string customerId { get; set; }
        public OrdersController(OrderService order)
        {
            orderService = order;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrderAsync([FromHeader(Name = "Idempotency-Key")] string idempotencyKey, [FromBody] List<PlaceOrderBody> orders)
        {
            customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(customerId))
            {
                return BadRequest("Invalid Customer id");
            }
            else if (orders.Count==0||orders==null)
            {
                return Problem(detail: "Order list is empty",statusCode: StatusCodes.Status400BadRequest);
            }
            else if (idempotencyKey.Length>100)
            {
                return Problem(detail: "Invalid Idempotency Key", statusCode: StatusCodes.Status400BadRequest);
            }
            else
            {
                List<CreateOrderItemRequest> orderItems = new List<CreateOrderItemRequest>();
                foreach (var item in orders)
                {
                    orderItems.Add(new CreateOrderItemRequest(item.ProductSku, item.Quantity ));
                }
                var result=await orderService.CreateOrderAsync(new CreateOrderRequest(customerId, orderItems, idempotencyKey));
                if (result.IsSuccess)
                {
                    return CreatedAtAction(nameof(GetOrder), new { id = result.Value }, new { orderId = result.Value });
                }
                var status = result.Type == ErrorType.Conflict? StatusCodes.Status409Conflict: StatusCodes.Status400BadRequest;

                return Problem(detail: result.Error, statusCode: status);
            }
            
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(customerId))
            {
                return BadRequest("Invalid Customer id");
            }
            else
            {
                var result = await orderService.GetOrderAsync(id, customerId);
                if (result.IsSuccess)
                {
                    return Ok(result.Value);
                }
                else
                {
                    return Problem(detail: result.Error, statusCode: StatusCodes.Status404NotFound);
                }
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            return Ok(await orderService.GetOrdersAsync(userId));
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> CancelOrder(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await orderService.CancelOrderAsync(id, userId);
            if (result.IsSuccess) return NoContent();

            var status = result.Type == ErrorType.NotFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status409Conflict;
            return Problem(detail: result.Error, statusCode: status);
        }
    }
}
