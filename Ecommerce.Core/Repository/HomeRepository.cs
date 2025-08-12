using ECommerce.Core.Domain;
using ECommerce.Core.IRepository;
using ECommerce.Core.ViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.Repository
{
    public class HomeRepository:IHomeRepository
    {
        private readonly EcommerceContext _ecommerceContext;

        public HomeRepository(EcommerceContext ecommerceContext)
        {
            _ecommerceContext = ecommerceContext;
        }

        public HomeVM GetAll()
        {
            HomeVM vm = new HomeVM();
            try
            {
                vm.Products = _ecommerceContext.Products.Include(x => x.Category);
                vm.Categories = _ecommerceContext.Categories;
                vm.CartDetails = _ecommerceContext.Carts;
            }
            catch (Exception)
            {

                throw;
            }
            return vm;
        }
    }
}
