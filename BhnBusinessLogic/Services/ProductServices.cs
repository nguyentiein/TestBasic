using AutoMapper;
using BhnBusinessLogic.Dto;
using BhnBusinessLogic.IServices;
using BhnDataAccess.IRepository;
using BhnDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IProductRepos _productRepos;
        private readonly IMapper _mapper;
        public ProductServices(IProductRepos productRepos,IMapper mapper) { 
           _productRepos = productRepos;
            _mapper = mapper;
        }
        public async Task<List<ProductDto>> GetProducts()
        {
            var _mapperProduct = await _productRepos.GetProductsAsync();
            var result = _mapper.Map<List<ProductDto>>(_mapperProduct);
            return result;
        }
    }
}
