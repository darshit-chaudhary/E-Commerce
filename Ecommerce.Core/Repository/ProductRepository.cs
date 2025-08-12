using ECommerce.Core.Domain;
using ECommerce.Core.IRepository;
using ECommerce.Core.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly EcommerceContext _context;

        public ProductRepository(EcommerceContext context)
        {
            _context = context;
        }

        public string Insert(Product Product)
        {
            int Id = 0;
            string result = string.Empty;
            try
            {
                _context.Products.Add(Product);
                Id = _context.SaveChanges();
                if (Id>0)
                {
                    result = "Product Added";
                }
                else
                {
                    result = "Something Went Wrong";
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return result;
        }

        public string Delete(int id)
        {
            int Id = 0;
            string result = string.Empty;
            try
            {
                var product = _context.Products.Where(x => x.Id == id).FirstOrDefault();
                if (product != null) 
                {
                    _context.Products.Remove(product);
                    Id=_context.SaveChanges();
                    if (Id>0)
                    {
                        result = "Deleted Successfully";
                    }
                    else
                    {
                        result = "Something went wrong";
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public List<ProductVM> GetAll()
        {
            //List<Product> list = new List<Product>();
            List<ProductVM> listvm = new List<ProductVM>();
            try
            {
                //list = _context.Products.ToList();
                listvm = (from p in _context.Products
                          join c in _context.Categories on p.CategoryId equals c.Id
                          select new ProductVM() {
                              Id=p.Id,
                              Name=p.Name,
                              About=p.About,
                              Price=p.Price,
                              CategoryName=c.Name,
                              Image=p.Image
                          }).ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return listvm;
        }

        public Product GetById(int id)
        {
            Product product = new Product();
            try
            {
                if (id!=0)
                {
                    product=_context.Products.Where(x => x.Id == id).FirstOrDefault();

                }
            }
            catch (Exception)
            {

                throw;
            }
            return product;
        }

        public string Update(Product Product)
        {
            int Id = 0;
            string result = string.Empty;
            try
            {
                _context.Products.Update(Product);
                Id = _context.SaveChanges();
                if (Id>0)
                {
                    result = "Product Added Successfully";
                }
                else
                {
                    result = "Something went Wrong";
                }
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
    }
}
