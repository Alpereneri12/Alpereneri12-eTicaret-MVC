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


        //OLUŞTURMALAR
        public IActionResult Create()//IActionResult genel bir tiptir dönüş değeri hepsini tutar.
        {
            return View();//kullanıcıya sadece doldurulacak formu açar başka işlevi yok.
        }

        //RedirectToAction demeseydik kullanıcı tekrardan post sayfasına yönlendirilirdi
        [HttpPost]
        public IActionResult Create(Kategori kategori) //formu kaydettiğimiz metod
        {
            _context.Kategori.Add(kategori);
            _context.SaveChanges();
            return RedirectToAction("Index"); //listeye geri dönmek için
        }

        //UPDATELER
        public IActionResult Update(int id) //sadece ilgili istenen id yi bulur
        {
            var veri = _context.Kategori.Find(id);
            if(veri==null)
            {
                return NotFound();
            }
            return View(veri);
        }
        [HttpPost]
        public IActionResult Update(Kategori kategori)
        {
            _context.Kategori.Update(kategori);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        
        //DELETELER
        public IActionResult Delete(int id)
        {
            var veri = _context.Kategori.Find(id);
            if(veri==null)
            {
                return NotFound();
            }
            return View(veri);
        }
        [HttpPost]//DELETE DE bile post kullanılmasının sebebi html sadece get ve postu destekliyor.
        public IActionResult Delete(Kategori kategori)
        {
            _context.Kategori.Remove(kategori);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //LİSTELEME
        public IActionResult Index()
        {
            var list=_context.Kategori.ToList();
            return View(list);
        }
    }
}
