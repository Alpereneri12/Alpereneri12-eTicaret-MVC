using eTicaret.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eTicaret.Controllers
{
    public class UrunlerController : Controller
    {
        private readonly eTicaretContext _context;

        public UrunlerController(eTicaretContext context)
        {
            _context = context;
        }










        //LİSTELEME
        public IActionResult Index()
        {
            //include ile her ürünün navigation property sini de getirir
            var list=_context.Urunler.Include(u=>u.Kategori).ToList();
            return View(list);
        }
    }
}
