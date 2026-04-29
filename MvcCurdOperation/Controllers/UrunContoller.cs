using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcCurdOperation.Data;
using MvcCurdOperation.Models;

namespace MvcCurdOperation.Controllers
{
    public class UrunController : Controller
    {
        private readonly AppDbContext _context;

        public UrunController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Include ile kategori bilgisiniyle birlikte urunleri cekecegiz join islemidir.

            var urunler = _context.Urunler.Include(u => u.Kategori).ToList();

            return View(urunler);
        }

        [HttpGet]
        // Get : Urun\Create
        public IActionResult Create()
        {
            //Dropdown ile kategori listesini viewbag@e koyacagiz
            return View();

        }
        [HttpPost]
        public IActionResult Create(Urun urun)
        {
            ModelState.Remove("Kategori"); //Kategori  bilgisi view tarafinda gelmeyecegi icin modelstate den kaldiriyoruz yoksa validation hatasi verir burada simdilik ignore ettik
            if (ModelState.IsValid)
            {
                _context.Urunler.Add(urun);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            foreach (var item in ModelState)
            {
                foreach (var mesaj in item.Value.Errors)
                {
                    Console.WriteLine($"{ item.Key} : { mesaj.ErrorMessage}");
                }
            }

            ViewBag.Kategoriler = new SelectList(
                _context.Kategoriler,
                "Id",
                "KategoriAdi",
                urun.KategoriId
            );

            return View(urun);
        }
        // Get : Urun/Edit/Id update Urunler set = UrunAdi= @UrunAdi, Fiyat=@Fiyat, Stok=@Stok, KategriId=@KategoriId where Id=@Id
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var urun = _context.Urunler.Find(id);
            if (urun==null)
            {
                return NotFound();//bulunamadi gonderiyoruz
            }
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi", urun.KategoriId);
            return View(urun);

        }
        [HttpPost]
        public IActionResult Edit(int id, Urun urun)
        {
            if (id != urun.Id) return NotFound();
            ModelState.Remove("Kategori");
            if (ModelState.IsValid)
            {
                _context.Urunler.Update(urun);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi", urun.KategoriId);
            return View(urun);
        }

        //Get Urun/Delete/5

        public IActionResult Delete(int id)
        {
            var urun = _context.Urunler.Include(u => u.Kategori).FirstOrDefault(u => u.Id == id);
            if (urun == null)
            {
                return NotFound();
            }
            return View(urun);
        }
         //Post Urun/Delete/5
         [HttpPost, ActionName("Delete")]
         public IActionResult DeleteConfirmed(int id)
         {
                var urun = _context.Urunler.Find(id);// where Id =7
                if (urun != null)
                {
                    _context.Urunler.Remove(urun);//delete from Urunler where Id=7
                    _context.SaveChanges();
                    return RedirectToAction("Index");

                }
                return RedirectToAction("Index");
         }
            

        

    }
}