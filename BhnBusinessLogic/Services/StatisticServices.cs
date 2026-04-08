using BhnBusinessLogic.Dto;
using BhnBusinessLogic.IServices;
using BhnDataAccess.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.Services
{
    public class StatisticServices : IStatisticServices
    {
        private readonly IStatisticRepos _repo;

        public StatisticServices(IStatisticRepos repo)
        {
            _repo = repo;
        }

        public async Task<List<ProductSalesDto>> GetSales(DateTime from, DateTime to)
        {
            return await _repo.GetSales(from, to);
        }

        public async Task<RevenueDto> GetRevenue(string productName, DateTime from, DateTime to)
        {
            var total = await _repo.GetRevenue(productName, from, to);

            return new RevenueDto
            {
                ProductName = productName,
                TotalRevenue = total
            };
        }
    }
}
