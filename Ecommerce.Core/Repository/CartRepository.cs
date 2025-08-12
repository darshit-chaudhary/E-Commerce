using ECommerce.Core.Domain;
using ECommerce.Core.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.Repository
{

    public class CartRepository : ICartRepository
    {
        private readonly EcommerceContext _context;

        public CartRepository(EcommerceContext context)
        {
            _context = context;
        }

        public string Delete(int id)
        {
            string result = string.Empty;
            int count = 0;
            try
            {
                var data = _context.Carts.Where(x => x.Id == id).FirstOrDefault();
                _context.Carts.Remove(data);
                count = _context.SaveChanges();
                if (count > 0)
                {
                    result = "Successfully Deleted";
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

        public string Insert(Cart carts)
        {
            string result = string.Empty;
            int count = 0;
            try
            {
                _context.Carts.Add(carts);
                count = _context.SaveChanges();
                if (count > 0)
                {
                    result = "Successfully Inserted";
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


        public bool AlreadyAdded(string name)
        {
            bool result = false;
            try
            {
                var Already=_context.Carts.Where(x => x.ProductName == name).FirstOrDefault();
                if (Already!=null)
                {
                    result = true;
                }
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }


        public List<Cart> GetAll()
        {
            List<Cart> result = new List<Cart>();
            try
            {
                result = _context.Carts.ToList();
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
    }
}
