using ECommerce.Core.Domain;
using ECommerce.Core.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly EcommerceContext _ecommerceContext;

        public CategoryRepository(EcommerceContext ecommerceContext)
        {
            _ecommerceContext = ecommerceContext;
        }
        public string Insert(Category Category)
        {
            int Id = 0;
            string result = string.Empty;
            try
            {
                _ecommerceContext.Categories.Add(Category);
                Id = _ecommerceContext.SaveChanges();
                if (Id>0)
                {
                    result = "Category Added Successfully";
                }
                else
                {
                    result="Something went Wrong";
                }
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public string Delete(int id)
        {
            int Id = 0;
            string result = string.Empty;
            try
            {
                var cat=_ecommerceContext.Categories.Where(x => x.Id == id).FirstOrDefault();
                if (cat != null)
                {
                    _ecommerceContext.Categories.Remove(cat);

                    Id = _ecommerceContext.SaveChanges();
                    if (Id > 0)
                    {
                        result = "Category Deleted Successfully";
                    }
                    else
                    {
                        result = "Something went Wrong";
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public List<Category> GetAll()
        {
            List<Category> category = new List<Category>();
            try
            {
                category = _ecommerceContext.Categories.ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return category;
        }

        public Category GetById(int id)
        {
            Category Category = new Category();
            try
            {
                Category=_ecommerceContext.Categories.Where(x => x.Id == id).FirstOrDefault();
            }
            catch (Exception)
            {

                throw;
            }
            return Category;
        }

        public string Update(Category Category)
        {
            int Id = 0;
            string result = string.Empty;
            try
            {
                _ecommerceContext.Categories.Update(Category);
                Id = _ecommerceContext.SaveChanges();
                if (Id > 0)
                {
                    result = "Category Updated Successfully";
                }
                else
                {
                    result = "Something went wrong";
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
