using AutoMapper;
using BhnBusinessLogic.Dto;
using BhnDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Common.Mappings
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {

            CreateMap<Product, ProductDto>();
        }
    }
}
