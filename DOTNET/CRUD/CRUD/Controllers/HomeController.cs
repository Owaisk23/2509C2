using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        //[HttpGet]
        //public IActionResult AddProduct()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult AddProduct(Clothe clothe)
        //{
        //    db.Clothes.Add(clothe);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}

        public IActionResult Create()
        {
            ViewBag.CatId = new SelectList(db.Categories, "CatId", "CatName");


            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Clothe item, IFormFile file)
        {
            var imageName = DateTime.Now.ToString("yymmddhhmmss");//25070855454454
            imageName += Path.GetFileName(file.FileName);//24074455454454apple.png

            string imagepath = Path.Combine(HttpContext.Request.PathBase.Value, "wwwroot/Uploads");
            var imagevalue = Path.Combine(imagepath, imageName);

            using (var stream = new FileStream(imagevalue, FileMode.Create))
            {

                file.CopyTo(stream);

            }

            var dbimage = Path.Combine("/Uploads", imageName);//   /uploads/240715343434apple.png
            item.Image = dbimage;

            db.Clothes.Add(item);
            db.SaveChanges();


            ViewBag.CatId = new SelectList(db.Categories, "CatId", "CatName");
            return RedirectToAction("Index");
        }






        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = db.Clothes.FirstOrDefault(x => x.Id == id);
            //var product = db.Clothes.Find(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Clothe clothe)
        {
            db.Clothes.Update(clothe);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            var product = db.Clothes.FirstOrDefault(x => x.Id == id);
            //var product = db.Clothes.Find(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult DeleteProduct(Clothe clothe)
        {
            db.Clothes.Remove(clothe);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

  
        public IActionResult Details(int id)
        {
            var product = db.Clothes.FirstOrDefault(x => x.Id == id);
            //var product = db.Clothes.Find(id);
            return View(product);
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
