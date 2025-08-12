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
    public class HomeService:IHomeService
    {
        private readonly IHomeRepository _homeRepository;

        public HomeService(IHomeRepository homeRepository)
        {
            
            _homeRepository = homeRepository;
        }

        public HomeVM GetAll()
        {
            return _homeRepository.GetAll();
        }
    }
}
