using BhnBusinessLogic.Dto;
using BhnBusinessLogic.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BhnWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticController : ControllerBase
    {
        private readonly IStatisticServices _service;

        public StatisticController(IStatisticServices service)
        {
            _service = service;
        }

        // GET: api/statistic/sales
        [HttpGet("sales")]
        public async Task<List<ProductSalesDto>> GetSales(DateTime from, DateTime to)
        {
            return await _service.GetSales(from, to);
        }

        // GET: api/statistic/revenue
        [HttpGet("revenue")]
        public async Task<RevenueDto> GetRevenue(string productName, DateTime from, DateTime to)
        {
            return await _service.GetRevenue(productName, from, to);
        }
    }
 }
