using BhnBusinessLogic.Dto;
using BhnBusinessLogic.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BhnWebAPI.Controllers
{
    [Route("api/controller")]
    [ApiController]
    public class ProductController : Controller
    {
        
        private readonly IProductServices _productServices;

        public ProductController( IProductServices productServices){
            _productServices = productServices;
        }

        [HttpGet]
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            var products = await _productServices.GetProducts();
            return products;
        }
    }
}
