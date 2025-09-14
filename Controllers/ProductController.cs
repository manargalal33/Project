using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;
using MyProject.MyContext;

namespace MyProject.Controllers
{
    public class ProductController : Controller
    {
        AppDbContext db = new AppDbContext();
       

//            /*------------------------------------------------------------------*/
//            // Index - GET
//            [HttpGet]
//            public IActionResult Index()
//            {
//                var products = db.Products.Include(p => p.Category).ToList();
//                return View(products);
//            }

//            /*------------------------------------------------------------------*/
//            // Details - GET
//            [HttpGet]
//            public IActionResult Details(int id)
//            {
//                var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
//                if (product == null)
//                {
//                    return RedirectToAction("Index");
//                }
//                return View(product);
//            }

//            /*------------------------------------------------------------------*/
//            // Create - GET
//            [HttpGet]
//            public IActionResult Create()
//            {
//                ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name");
//                return View();
//            }

//            /*------------------------------------------------------------------*/
//            // Create - POST

//            [HttpPost]
//            [ValidateAntiForgeryToken]
//            public IActionResult Create(Product product)
//            {
//                if (ModelState.IsValid)
//                {
//                    db.Products.Add(product);
//                    db.SaveChanges();
//                    return RedirectToAction("Index");
//                }
//                ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
//                return View(product);
//            }

//            /*------------------------------------------------------------------*/
//            // Edit - GET
//            [HttpGet]
//            public IActionResult Edit(int id)
//            {
//                var product = db.Products.FirstOrDefault(p => p.ProductId == id);
//                if (product== null)
//                {
//                    return RedirectToAction("Index");
//                }
//                ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
//                return View(product);
//            }

//            /*------------------------------------------------------------------*/
//            // Edit - POST
//            [HttpPost]
//            [ValidateAntiForgeryToken]
//            public IActionResult Edit(Product product)
//            {
//                if (!ModelState.IsValid)
//                {
//                    ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
//                    return View(product);
//                }

//                var productToUpdate = db.Products.Find(product.ProductId);
//                if (productToUpdate == null)
//                {
//                    return RedirectToAction("Index");
//                }
//                productToUpdate.Title = product.Title;
//                productToUpdate.Price = product.Price;
//                productToUpdate.Description = product.Description;
//                productToUpdate.Quantity = product.Quantity;
//                productToUpdate.ImagePath = product.ImagePath;
//                productToUpdate.CategoryId = product.CategoryId;
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }

//            /*------------------------------------------------------------------*/
//            // Delete - GET 
//            [HttpGet]
//            public IActionResult Delete(int id)
//            {
//                var productToDelete = db.Products.Find(id);
//                if (productToDelete == null)
//                {
//                    return RedirectToAction("Index");
//                }
//                db.Products.Remove(productToDelete);
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }
//        }
//}

        
        [HttpGet]
        public IActionResult Index()
        {
            var products = db.Products.Include(p => p.Category).ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
          
            var existProduct = db.Products.FirstOrDefault(p => p.Title == product.Title);
            if (existProduct != null)
            {
                ModelState.AddModelError("", "Product with this title already exists.");
                ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
                return View(product);
            }

           
            ModelState.Remove("Category");

            if (product != null && ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Please fill all required fields.");
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            
            ModelState.Remove("Category");

            if (product != null && ModelState.IsValid)
            {
                db.Products.Update(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
