using Microsoft.AspNetCore.Mvc;
using Prep.Models;

namespace Prep.Controllers
{
    public class TagController : Controller
    {
        private readonly MyDbContext _dbContext;
        public TagController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var model = _dbContext.Tags.ToList();
            return View(model);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Tag tag)
        {
            if (tag == null)
                return BadRequest();
            _dbContext.Tags.Add(tag);
            _dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
