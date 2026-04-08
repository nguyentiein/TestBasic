using BhnBusinessLogic.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.IServices
{
    public  interface IStatisticServices
    {
        Task<List<ProductSalesDto>> GetSales(DateTime from, DateTime to);
        Task<RevenueDto> GetRevenue(string productName, DateTime from, DateTime to);
    }
}
