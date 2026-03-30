using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Prep.Models;

namespace Prep.Controllers
{
    public class ArticleController : Controller
    {
        private readonly MyDbContext _dbContext;
        public ArticleController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var model = _dbContext.Articles
                .Include(a => a.Tags)
                .Include(a => a.Category)
                .ToList();
            return View(model);
        }

        private void LoadData()
        {
            ViewBag.Categories = _dbContext.Categories.Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList() ;
            ViewBag.Tags = _dbContext.Tags.Select(t => new SelectListItem(t.Name,t.Id.ToString()))
                .ToList();
        }

        public IActionResult Add()
        {
            LoadData();
            return View();
        }

        [HttpPost]
        public IActionResult Add(Article article, List<int> tags)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            var category = _dbContext.Categories.FirstOrDefault(c => c.Id == article.CategoryId);
            if (category == null)
                return BadRequest();

            article.Category = category;

            var selectedTags = tags != null ? _dbContext.Tags.Where(t => tags.Contains(t.Id))
                .ToList() : new List<Tag>();
            article.Tags= selectedTags;

            _dbContext.Articles.Add(article);
            _dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
