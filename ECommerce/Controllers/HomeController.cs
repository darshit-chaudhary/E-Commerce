using System.Diagnostics;
using ECommerce.Core.ViewModel;
using ECommerce.Models;
using ECommerce.Service.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICategoryService categoryService;
        private readonly IDepartmentService departmentService;
        private readonly IHomeService _homeService;

        public HomeController(ILogger<HomeController> logger,ICategoryService categoryService,IDepartmentService departmentService,IHomeService homeService)
        {
            _logger = logger;
            this.categoryService = categoryService;
            this.departmentService = departmentService;
            _homeService = homeService;
        }

        public IActionResult Index()
        {
            HomeVM homeVM = new HomeVM();
            try
            {
                homeVM = _homeService.GetAll();
            }
            catch (Exception)
            {

                throw;
            }
            return View(homeVM);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
