using ECommerce.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.IRepository
{
    public interface IDepartmentRepository
    {
        public string Add(Department Department);
        public string Update(Department Department);
        public string Delete(int id);
        public Department GetById(int id);
        public List<Department> GetAllDetails();

    }
}
