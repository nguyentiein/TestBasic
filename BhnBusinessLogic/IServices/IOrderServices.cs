using BhnBusinessLogic.Dto.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnBusinessLogic.IServices
{
    public  interface IOrderServices
    {
        Task<bool> CreateOrder(CreateOrderRequest request);

    }
}
