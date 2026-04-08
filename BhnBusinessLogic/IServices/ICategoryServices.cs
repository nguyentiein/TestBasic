using BhnBusinessLogic.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.IServices
{
    public  interface ICategoryServices
    {
        public Task<List<CategoryDto>> GetCatergory();
        Task<CategoryDto> GetById(int id);
        Task<CategoryDto> Create(CategoryDto dto);
        Task<bool> Update(int id, CategoryDto dto);
        Task<bool> Delete(int id);

    }
}
