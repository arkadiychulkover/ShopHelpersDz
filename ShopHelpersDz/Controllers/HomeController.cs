using Microsoft.AspNetCore.Mvc;
using ShopHelpersDz.Models;
using ShopHelpersDz.Services;

namespace ShopHelpersDz.Controllers
{
    public class HomeController : Controller
    {
        private readonly ThingService _service;

        public HomeController(ThingService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAllThings());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Add");
        }

        [HttpPost]
        public IActionResult Add(ThingViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _service.Add(new Thing(model.Name, model.Description, model.Price));
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var thing = _service.GetThing(id);
            return View(thing);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var thing = _service.GetThing(id);
            return View(thing);
        }

        [HttpPost]
        public IActionResult Edit(Thing thing)
        {
            if (!ModelState.IsValid)
                return View(thing);

            _service.Update(thing);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _service.Remove(id);
            return RedirectToAction("Index");
        }
    }
}
