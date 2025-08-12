using ECommerce.Core.Domain;
using ECommerce.Core.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.IServices
{
    public interface IProductService
    {

        public string Insert(Product Product);
        public string Update(Product Product);
        public string Delete(int id);
        public Product GetById(int id);
        public List<ProductVM> GetAll();
    }
}
