using BhnBusinessLogic.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.IServices
{
    public interface IProductServices
    {
        public Task<List<ProductDto>> GetProducts();

        
    }
}
