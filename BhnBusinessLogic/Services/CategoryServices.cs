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
    public class CategoryServices : ICategoryServices
    {
        private readonly ICategoryRepos _repo;
        private readonly IMapper _mapper;
        public CategoryServices(ICategoryRepos repos,IMapper mapper ) { 
            _repo = repos;
            _mapper = mapper;
        }
        public async Task<List<CategoryDto>> GetCatergory()
        {
            var data = await _repo.GetAll();
            return _mapper.Map<List<CategoryDto>>(data);
        }

        public async Task<CategoryDto> GetById(int id)
        {
            var c = await _repo.GetById(id);
            if (c == null) return null;

            return _mapper.Map<CategoryDto>(c);
        }
        public async Task<CategoryDto> Create(CategoryDto dto)
        {
            var entity = _mapper.Map<Category>(dto);
            var result = await _repo.Create(entity);

            return _mapper.Map<CategoryDto>(result);
        }
        public async Task<bool> Update(int id, CategoryDto dto)
        {
            var c = await _repo.GetById(id);
            if (c == null) return false;

            _mapper.Map(dto, c); 

            return await _repo.Update(c);
        }
        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }
    }
}
