using ECommerce.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.IRepository
{
    public interface ICartRepository
    {
        public string Insert(Cart carts);
        public List<Cart> GetAll();
        public string Delete(int id);
        public bool AlreadyAdded(string name);

    }
}
