using ECommerce.Core.Domain;
using ECommerce.Service.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.CategoriesDetails.Controllers
{
    [Authorize(Roles="Admin")]
    [Area("CategoriesDetails")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Category> category = new List<Category>();
            try
            {
                category = _categoryService.GetAll();
            }
            catch (Exception)
            {

                throw;
            }

            return View(category);
        }
        public IActionResult Insert()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Insert(Category category)
        {
            string result = string.Empty;
            try
            {

                result = _categoryService.Insert(category);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Message = result;
            return RedirectToAction("GetAll");
        }

        public IActionResult Update(int Id)
        {
            Category category = new Category();
            try
            {
            category = _categoryService.GetById(Id);

            }
            catch (Exception)
            {

                throw;
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult Update(Category category)
        {
            string result = string.Empty;
            try
            {
                result = _categoryService.Update(category);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Message = result;
            return RedirectToAction("GetAll");
        }
        
        public IActionResult Delete(int id)
        {
            string result = string.Empty;
            try
            {
                result = _categoryService.Delete(id);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Message = result;
            return RedirectToAction("GetAll");
        }
        public IActionResult GetById(int id)
        {
            Category category = new Category();
            try
            {
                category = _categoryService.GetById(id);
            }
            catch (Exception)
            {

                throw;
            }
            return View(category);
        }
    }
}
