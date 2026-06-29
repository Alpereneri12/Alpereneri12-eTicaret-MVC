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

        //CREATE
        public IActionResult Create()
        {
            //boş formu kategorilerle dolduruyoruz
            ViewBag.Kategoriler = _context.Kategori.ToList();
            return View();//boş veri açmaması için yukarıda kategori verilerini view e atıyoruz
        }

        [HttpPost]
        public IActionResult Create(Urunler urun)
        {
            _context.Urunler.Add(urun);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //UPDATELER
        public IActionResult Update(int id)
        {
            ViewBag.Kategoriler = _context.Kategori.ToList();
            var veri = _context.Urunler.Find(id);
            if(veri==null)
            {
                return NotFound();
            }
            return View(veri);
        }

        [HttpPost]
        public IActionResult Update(Urunler urun)
        {
            _context.Urunler.Update(urun);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //DELETELER
        public IActionResult Delete(int id)
        {
            var veri = _context.Urunler.Find(id);
            if (veri == null)
            {
                return NotFound();
            }
            return View(veri);
        }

        [HttpPost]
        public IActionResult Delete(Urunler urun)
        {
            _context.Urunler.Remove(urun);
            _context.SaveChanges();
            return RedirectToAction("Index");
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
