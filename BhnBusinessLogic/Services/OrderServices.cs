using BhnBusinessLogic.Dto.Request;
using BhnBusinessLogic.IServices;
using BhnDataAccess.IRepository;
using BhnDataAccess.Models;
using BhnDataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IOrdersRepos _orderRepo;
        private readonly AppDbBhnContext _context; 

        public OrderServices(IOrdersRepos orderRepo, AppDbBhnContext context)
        {
            _orderRepo = orderRepo;
            _context = context;
        }
        public async Task<bool> CreateOrder(CreateOrderRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = 0,
                    OrderDetails = new List<OrderDetail>()
                };

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);

                    if (product == null || product.StockQuantity < item.Quantity)
                        return false;

                    var total = item.Quantity * product.CurrentPrice;

                    order.TotalAmount += total;

                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.CurrentPrice,
                        TotalPrice = total
                    });

                    product.StockQuantity -= item.Quantity;
                }

                await _orderRepo.Create(order);

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
