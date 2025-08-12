using ECommerce.Core.Domain;
using ECommerce.Core.IRepository;
using ECommerce.Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }
        public string Delete(int id)
        {
           return _cartRepository.Delete(id);
        }

        public bool AlreadyAdded(string name)
        {
            return _cartRepository.AlreadyAdded(name);
        }

        public List<Cart> GetAll()
        {
            return _cartRepository.GetAll();
        }

        public string Insert(Cart cart)
        {
            return _cartRepository.Insert(cart);
        }
    }
}
