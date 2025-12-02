//Class - İş yapan
//Esasında "Duvarı" (Interface) ve "İşçiyi" (Repository Class) oluşturacağız.
using ArabaGalerisi.Data;
using ArabaGalerisi.Models;
using System.Collections.Generic;
using System.Linq;

namespace ArabaGalerisi.Repositories
{
    // Interface'den miras alıyoruz (IArabaRepository)
    public class ArabaRepository : IArabaRepository
    {
        private readonly AppDbContext _context;

        // Veritabanı bağlantısını buraya alıyoruz
        public ArabaRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Araba> TumunuGetir()
        {
            return _context.Arabalar.ToList();
        }

        public Araba GetirById(int id)
        {
            return _context.Arabalar.Find(id);
        }

        public void Ekle(Araba araba)
        {
            _context.Arabalar.Add(araba);
            _context.SaveChanges();
        }

        public void Guncelle(Araba araba)
        {
            _context.Arabalar.Update(araba);
            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            var araba = _context.Arabalar.Find(id);
            if (araba != null)
            {
                _context.Arabalar.Remove(araba);
                _context.SaveChanges();
            }
        }
    }
}

//Burası veritabanı (DbContext) ile konuşan tek yer olacak.