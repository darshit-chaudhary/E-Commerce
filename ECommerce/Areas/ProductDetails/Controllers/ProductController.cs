using ECommerce.Core.Domain;
using ECommerce.Core.ViewModel;
using ECommerce.Service.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.ProductDetails.Controllers
{
    [Authorize(Roles="Admin")]
    [Area("ProductDetails")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IProductService productService,ICartService cartService ,ICategoryService categoryService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _cartService = cartService;
            _categoryService = categoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult GetAll()
        {
            List<ProductVM> ProductList = new List<ProductVM>();
            try
            {
                ProductList = _productService.GetAll();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return View(ProductList);
        }
        public IActionResult Insert()
        {
            ViewBag.CategorySelectList = _categoryService.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Insert(Product product)
        {
            string result = string.Empty;
            try
            {
                var files = HttpContext.Request.Form.Files;
                string webrootpath = _webHostEnvironment.WebRootPath;
                string upload = webrootpath + @"\ProductImages";
                string filenames = Guid.NewGuid().ToString();
                string extension = Path.GetExtension(files[0].FileName);

                using (var filestream = new FileStream(Path.Combine(upload, filenames + extension), FileMode.Create))
                {
                    files[0].CopyTo(filestream);
                }
                product.Image = filenames + extension;

                result = _productService.Insert(product);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            ViewBag.Message = result;
            return RedirectToAction("GetAll");
        }

        public IActionResult Update(int Id)
        {
            Product product = new Product();
            try
            {
                product = _productService.GetById(Id);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.CategorySelectList = _categoryService.GetAll();
            return View(product);
        }

        [HttpPost]
        public IActionResult Update(Product product)
        {
            string result = string.Empty;
            try
            {
                var data = _productService.GetById(product.Id);

                var files = HttpContext.Request.Form.Files;
                string webrootpath = _webHostEnvironment.WebRootPath;

                if (files.Count > 0)
                {
                    string upload = webrootpath + @"\ProductImages";
                    string filenames = Guid.NewGuid().ToString();
                    string extension = Path.GetExtension(files[0].FileName);
                    var oldfile = Path.Combine(upload, data.Image);
                    if (System.IO.File.Exists(oldfile))
                    {
                        System.IO.File.Delete(oldfile);
                    }
                    using (var filestream = new FileStream(Path.Combine(upload, filenames + extension), FileMode.Create))
                    {
                        files[0].CopyTo(filestream);
                    }
                    product.Image = filenames + extension;
                }
                else
                {
                    product.Image = data.Image;
                }
                data.Price = product.Price;
                data.Name = product.Name;
                data.About = product.About;
                data.CategoryId = product.CategoryId;
                data.Image = product.Image;
                result = _productService.Update(data);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.CategorySelectList = _categoryService.GetAll();
            ViewBag.Message = result;
            return RedirectToAction("GetAll");
        }
        public IActionResult Delete(int Id)
        {
            string result = string.Empty;
            try
            {
                result = _productService.Delete(Id);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Message = result;
            return RedirectToAction("GetAll");
        }
        public IActionResult GetById(int Id)
        {
            Product product = new Product();
            Category category = new Category();
            bool AlreadyCart = false;
            string result = string.Empty;
            try
            {
                product= _productService.GetById(Id);
                AlreadyCart = _cartService.AlreadyAdded(product.Name);
                /*category = _categoryService.GetById(product.CategoryId);
                product.Category = category;*/
            }
            catch (Exception)
            {
                throw;
            }
            ViewBag.Message = result;
            return Json(new {prod=product,Cart=AlreadyCart});
        }
    }
}
