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
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public string Insert(Category Category)
        {
            return _categoryRepository.Insert(Category);
        }

        public string Delete(int id)
        {
            return _categoryRepository.Delete(id);
        }

        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll();
        }

        public Category GetById(int id)
        {
            return _categoryRepository.GetById(id);
        }

        public string Update(Category Category)
        {
            return _categoryRepository.Update(Category);
        }
    }
}
