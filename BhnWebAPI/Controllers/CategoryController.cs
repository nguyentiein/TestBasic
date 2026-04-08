using BhnBusinessLogic.Dto;
using BhnBusinessLogic.IServices;
using BhnBusinessLogic.Services;
using Microsoft.AspNetCore.Mvc;

namespace BhnWebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        private readonly ICategoryServices _services;
        public CategoryController(ICategoryServices services)
        {
            _services = services;
        }


        [HttpGet]
        public async Task<List<CategoryDto>> GetCategoryAsync()
        {
            var products = await _services.GetCatergory();
            return products;
        }

        // GET: api/category/1
        [HttpGet("{id}")]
        public async Task<CategoryDto> GetById(int id)
        {
            return await _services.GetById(id);
        }

        // POST: api/category
        [HttpPost]
        public async Task<CategoryDto> Create([FromBody] CategoryDto dto)
        {
            return await _services.Create(dto);
        }

        // PUT: api/category/1
        [HttpPut("{id}")]
        public async Task<bool> Update(int id, [FromBody] CategoryDto dto)
        {
            return await _services.Update(id, dto);
        }

        // DELETE: api/category/1
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _services.Delete(id);
        }
    }
}
