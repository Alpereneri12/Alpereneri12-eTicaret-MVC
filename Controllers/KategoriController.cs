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


        public IActionResult Index()
        {
            var list=_context.Kategori.ToList();
            return View(list);
        }
    }
}
