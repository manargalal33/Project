using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using MyProject.MyContext;

namespace MyProject.Controllers
{
    public class CategoryController : Controller
    {
       
            AppDbContext db = new AppDbContext();

             [HttpGet]
            public IActionResult Index()
            {
                var categories = db.Categories.ToList();
                return View(categories);
            }

            [HttpGet]
            public IActionResult Details(int id)
            {
                var category = db.Categories.FirstOrDefault(c => c.CategoryId == id);
                if (category == null)
                {
                    return RedirectToAction("Index");
                }
                return View(category);
            }

            [HttpGet]
            public IActionResult Create()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(Category category)
            {
            
                var existCategory = db.Categories.FirstOrDefault(c => c.Name == category.Name);
                if (existCategory != null)
                {
                    ModelState.AddModelError("", "Category with this name already exists.");
                    return View(category);
                }

                if (category != null && ModelState.IsValid)
                {
                    db.Categories.Add(category);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }

          
                return View(category);
            }
        public IActionResult Edit(int id)
        {
            var category = db.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return RedirectToAction("Index");
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (category != null && ModelState.IsValid)
            {
                var categoryToUpdate = db.Categories.Find(category.CategoryId);
                if (categoryToUpdate == null)
                {
                    return RedirectToAction("Index");
                }
                categoryToUpdate.Name = category.Name;
                categoryToUpdate.Description = category.Description;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }

        public IActionResult Delete(int id)
            {
                var category = db.Categories.Find(id);
                if (category == null)
                {
                    return RedirectToAction("Index");
                }
                 var hasProducts = db.Products.Any(p => p.CategoryId == id);
                if (hasProducts)
                {
                    TempData["Error"] = "Cannot delete category because it has related products.";
                    return RedirectToAction("Index");
                }

                db.Categories.Remove(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }

