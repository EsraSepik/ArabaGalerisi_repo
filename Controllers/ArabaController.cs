using Microsoft.AspNetCore.Mvc;
using ArabaGalerisi.Models;
using ArabaGalerisi.Repositories; // Artık Data değil, Repositories kullanıyoruz

namespace ArabaGalerisi.Controllers
{
    public class ArabaController : Controller
    {
        // ARTIK DBCONTEXT YOK! SADECE INTERFACE VAR.
        private readonly IArabaRepository _repo;

        // Constructor'da Interface istiyoruz
        public ArabaController(IArabaRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var arabalar = _repo.TumunuGetir(); // SQL kodu yok, sadece emir var
            return View(arabalar);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Araba yeniAraba)
        {
            if (ModelState.IsValid)
            {
                _repo.Ekle(yeniAraba); // Veritabanına nasıl eklediği umurumuzda değil
                return RedirectToAction("Index");
            }
            return View(yeniAraba);
        }
      //Controller diyor ki: "Ben veritabanını tanımam. Sadece 'Ekle' derim, gerisini Depo (Repo) halleder."
       //_repo.Ekle(araba);
      
        public IActionResult Delete(int id)
        {
            _repo.Sil(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var araba = _repo.GetirById(id);
            if (araba == null) return NotFound();
            return View(araba);
        }

        [HttpPost]
        public IActionResult Edit(Araba guncelVeri)
        {
            if (ModelState.IsValid)
            {
                _repo.Guncelle(guncelVeri);
                return RedirectToAction("Index");
            }
            return View(guncelVeri);
        }
    }
}