using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClotheContext db;

        public HomeController(ClotheContext _db)
        {
            db = _db;
        }

        public IActionResult Index()
        {
            return View(db.Clothes.ToList());
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult AddProduct(Clothe clothe)
        {
            db.Clothes.Add(clothe);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = db.Clothes.FirstOrDefault(x => x.Id == id);
            //var product = db.Clothes.Find(id);
            return View();
        }

        [HttpPut]
        public IActionResult EditProduct(Clothe clothe)
        {
            db.Clothes.Update(clothe);
            db.SaveChanges();
            return RedirectToAction("Index");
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
