using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTO.Orders;
using Server.Models;

namespace Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrderController(ApplicationDBContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("Order must contain at least one item.");

            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            if (products.Count != dto.Items.Count)
                return BadRequest("One or more products not found.");

            var totalPrice = dto.Items.Sum(i => i.Price * i.Quantity);

            var order = new Order
            {
                UserId = user.Id,
                TotalPrice = totalPrice
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var orderItems = dto.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price,
                OrderId = order.Id
            }).ToList();

            _context.OrderItems.AddRange(orderItems);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Order created successfully", OrderId = order.Id });
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (isAdmin)
            {
                var allOrders = await _context.Orders
                    .OrderByDescending(o => o.CreatedAt)
                    .Select(o => new
                    {
                        UserName = o.User!.UserName,
                        OrderId = o.Id,
                        TotalPrice = o.TotalPrice,
                        CreatedAt = o.CreatedAt
                    })
                    .ToListAsync();

                return Ok(allOrders);
            }
            else
            {
                var userOrders = await _context.Orders
                    .Include(o => o.User)
                    .Where(o => o.UserId == user.Id)
                    .OrderByDescending(o => o.CreatedAt)
                    .Select(o => new
                    {
                        UserName = o.User!.UserName,
                        OrderId = o.Id,
                        TotalPrice = o.TotalPrice,
                        CreatedAt = o.CreatedAt
                    })
                    .ToListAsync();

                return Ok(userOrders);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var order = await _context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return NotFound();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (!isAdmin && order.UserId != user.Id)
                return Forbid();

            var orderItems = await _context.OrderItems
                .Where(oi => oi.OrderId == order.Id)
                .Include(oi => oi.Product)
                .ToListAsync();

            var result = new
            {
                UserName = order.User!.UserName,
                OrderId = order.Id,
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt,
                OrderItems = orderItems.Select(oi => new
                {
                    ItemId = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product!.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                })
            };

            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] UpdateOrderDTO dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (!isAdmin && order.UserId != user.Id)
                return Forbid();

            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            if (products.Count != dto.Items.Count)
                return BadRequest("One or more products not found.");

            var oldItems = await _context.OrderItems
                .Where(oi => oi.OrderId == id)
                .ToListAsync();
            _context.OrderItems.RemoveRange(oldItems);

            var newItems = dto.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price,
                OrderId = order.Id
            }).ToList();

            _context.OrderItems.AddRange(newItems);

            order.TotalPrice = newItems.Sum(i => i.Price * i.Quantity);

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Order updated successfully" });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (!isAdmin && order.UserId != user.Id)
                return Forbid();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Order deleted successfully" });
        }
    }
}
