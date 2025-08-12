using ECommerce.Core.Domain;
using ECommerce.Core.IRepository;
using ECommerce.Core.ViewModel;
using ECommerce.Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public string Insert(Product Product)
        {
            return _productRepository.Insert(Product);
        }

        public string Delete(int id)
        {
            return _productRepository.Delete(id);
        }

        public List<ProductVM> GetAll()
        {
            return _productRepository.GetAll();
            
        }

        public Product GetById(int id)
        {
            return _productRepository.GetById(id);
        }

        public string Update(Product Product)
        {
            return _productRepository.Update(Product);
        }
    }
}
