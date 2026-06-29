using Final_Work.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Work.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("max-id")]
        public async Task<ActionResult<int>> GetMaxOrderId()
        {
            var maxId = await _context.Orders.MaxAsync(o => (int?)o.OrderID) ?? 0;
            return Ok(maxId);
        }

        [HttpPost]
        public async Task<IActionResult> PostOrder([FromBody] Final_Work.Models.OrderPost dto)
        {
            if (dto == null || dto.OrderProducts.Count == 0)
            {
                return BadRequest("Данные заказа пусты или неполны.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var newOrder = new Order
                {
                    OrderID = dto.OrderID,
                    OrderDate = dto.OrderDate,
                    DeliveryDate = dto.DeliveryDate,
                    ClientID = dto.ClientID,
                    PickupCode = dto.PickupCode,
                    Status = dto.Status
                };

                _context.Orders.Add(newOrder);
                await _context.SaveChangesAsync();

                foreach (var prodDto in dto.OrderProducts)
                {
                    var orderProduct = new OrderProduct
                    {
                        OrderID = newOrder.OrderID,
                        ProductSKU = prodDto.ProductSKU,
                        Quantity = prodDto.Quantity
                    };

                    _context.OrderProducts.Add(orderProduct);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { message = "Заказ успешно сохранен в БД" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Внутренняя ошибка при сохранении: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
