using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sim3.DAL;
using Sim3.Models;

namespace Sim3.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Category> categories = await _db.Categories
                .Include(c => categories.Cryptos)
                .ToListAsync();
            return View(categories);

           
            List<Crypto> cryptos = await _db.Cryptos.ToListAsync();
                .Include(c => c.Category)
                .Include(c => cryptos)
            return View(cryptos);
        }
    }
}
