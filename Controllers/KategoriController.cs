using eTicaret.Models;
using Microsoft.AspNetCore.Mvc;

namespace eTicaret.Controllers
{
    public class KategoriController : Controller
    {
        private readonly eTicaretContext _context;

        public KategoriController(eTicaretContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list=_context.Kategori.ToList();
            return View(list);
        }
    }
}
