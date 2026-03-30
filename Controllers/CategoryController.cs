using Microsoft.AspNetCore.Mvc;
using Prep.Models;

namespace Prep.Controllers
{
    public class CategoryController : Controller
    {
        private readonly MyDbContext _dbContext;

        public CategoryController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var model = _dbContext.Categories.ToList();
            return View(model);
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Category category)
        {
            if (category == null)
                return BadRequest();
            _dbContext.Categories.Add(category);
            _dbContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var category = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();
            return View(category);
        }

        [HttpPost]
        public IActionResult Delete(int? id, string decision)
        {
            if (id == null)
                return BadRequest();

            if (decision == "Accept")
            {
                var category = _dbContext.Categories.Find(id);

                if (category == null)
                    return NotFound();
                _dbContext.Categories.Remove(category);
                _dbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
