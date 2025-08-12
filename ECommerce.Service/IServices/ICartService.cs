using ECommerce.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.IServices
{
    public interface ICartService
    {
        public List<Cart> GetAll();
        public string Insert(Cart cart);
        public string Delete(int id);

        public bool AlreadyAdded(string name);
        /*
        public string Update(int id);
        public AddToCart GetById(int id);*/
    }
}
