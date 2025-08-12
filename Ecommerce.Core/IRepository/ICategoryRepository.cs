using ECommerce.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.IRepository
{
    public interface ICategoryRepository
    {
        public string Insert(Category Category);
        public string Update(Category Category);
        public string Delete(int id);
        public Category GetById(int id);
        public List<Category> GetAll();

    }
}
