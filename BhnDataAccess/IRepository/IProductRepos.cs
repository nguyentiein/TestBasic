using BhnDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnDataAccess.IRepository
{
    public interface IProductRepos
    {
        public  Task<List<Product>> GetProductsAsync();

    }
}
