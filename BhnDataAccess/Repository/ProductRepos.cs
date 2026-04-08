using BhnDataAccess.IRepository;
using BhnDataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnDataAccess.Repository
{
    public class ProductRepos : IProductRepos
    {
        private readonly  AppDbBhnContext _appDbBhnContext;
        public ProductRepos(AppDbBhnContext appDbBhnContext)
        {
            _appDbBhnContext = appDbBhnContext;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _appDbBhnContext.Products.ToListAsync();
        }
    }
}
