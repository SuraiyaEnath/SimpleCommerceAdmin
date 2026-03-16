using Microsoft.AspNetCore.Mvc;
using SimpleCommerceAdmin.BLL.Services;
using SimpleCommerceAdmin.Domain;

namespace SimpleCommerceAdmin.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var products = _service.GetAll();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = _service.GetById(id);
            return View(product);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            _service.Create(product);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var product = _service.GetById(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _service.Update(product);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = _service.GetById(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
        

