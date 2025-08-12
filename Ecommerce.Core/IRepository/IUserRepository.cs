using ECommerce.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.IRepository
{
    public interface IUserRepository
    {
        public string Add(User User);
        public string Update(User User);
        public string Delete(int id);
        public User GetById(int id);
        public List<User> GetAllDetails();

    }
}
