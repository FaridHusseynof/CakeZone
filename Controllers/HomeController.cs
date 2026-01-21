using CakeZone.Data;
using Microsoft.AspNetCore.Mvc;

namespace CakeZone.Controllers
{
    public class HomeController : Controller
    {
        private CakeDbContext _context { get; }
        public HomeController(CakeDbContext context)
        {
            _context=context;
        }
        public IActionResult Index()
        {
            return View(_context.cakes.Where(c=>!c.IsDeleted));
        }
    }
}
