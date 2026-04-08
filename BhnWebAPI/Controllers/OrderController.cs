using BhnBusinessLogic.Dto.Request;
using BhnBusinessLogic.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BhnWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderServices _orderService;

        public OrderController(IOrderServices orderService)
        {
            _orderService = orderService;
        }

        // POST: api/order
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var result = await _orderService.CreateOrder(request);

            if (!result)
                return BadRequest("Create order failed");

            return Ok("Order created successfully");
        }
    }

}