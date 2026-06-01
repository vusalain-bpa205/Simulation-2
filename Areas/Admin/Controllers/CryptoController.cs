using Microsoft.AspNetCore.Mvc;
using Sim3.DAL;
using Sim3.Models;

namespace Sim3.Areas.Admin.Controllers
{
    public class CryptoController : Controller
    {
        private readonly AppDbContext _db;
        public CryptoController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(string password)
        {
            
            return View();
        }
        public async Task<IActionResult> Update(int?id)
        {
            Crypto crypto=_db.Cryptos.Find(id);
            return View(crypto);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Crypto crypto)
        {
            Crypto oldCrypto = _db.Cryptos.Find(crypto.Id);
            oldCrypto.Name = crypto.Name;
            _db.Cryptos.Update(oldCrypto);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int?id)
        {
            Crypto crypto = _db.Cryptos.Find(id);
            _db.Cryptos.Remove(crypto);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
