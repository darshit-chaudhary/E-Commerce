using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.ViewModel
{
    public class ProductVM
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? About { get; set; }

        public string? Price { get; set; }

        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public string? Image { get; set; }
    }
}
