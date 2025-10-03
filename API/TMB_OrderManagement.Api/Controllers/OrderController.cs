using Microsoft.AspNetCore.Mvc;
using System.Net;
using TMB_OrderManagement.Api.Models.Order;
using TMB_OrderManagement.Domain.Entities;
using TMB_OrderManagement.Domain.Interfaces.Services;

namespace TMB_OrderManagement.Api.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Creates a new order.
        /// </summary>
        /// <param name="input">Order data input.</param>
        /// <param name="cancellationToken">Request cancellation token.</param>
        /// <returns>The newly created order.</returns>
        /// <response code="201">Order successfully created.</response>
        /// <response code="400">Invalid input data.</response>
        /// <response code="500">Internal server error while creating order.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Order), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(object), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> AddOrder(AddOrderInput input, CancellationToken cancellationToken)
        {
            try
            {
                var order = new Order(input.Client, input.Product, input.Price);
                await _orderService.AddOrder(order, cancellationToken);

                return Created($"/orders/{order.Id}", order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Unexpected error creating order." });
            }
        }

        /// <summary>
        /// Gets an order by its Id.
        /// </summary>
        /// <param name="id">Order identifier.</param>
        /// <returns>The order with the specified Id.</returns>
        /// <response code="200">Returns the order.</response>
        /// <response code="404">Order not found.</response>
        /// <response code="500">Internal server error while retrieving order.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Order), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(object), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            try
            {
                var order = await _orderService.GetOrderById(id);

                if (order == null)
                    return NotFound();

                return Ok(order);
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Unexpected error retrieving order." });
            }
        }

        /// <summary>
        /// Gets all orders.
        /// </summary>
        /// <returns>List of all orders.</returns>
        /// <response code="200">Returns list of orders.</response>
        /// <response code="500">Internal server error while retrieving orders.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IQueryable<Order>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(object), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _orderService.GetOrders();
                return Ok(orders);
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Unexpected error retrieving orders." });
            }
        }
    }
}
