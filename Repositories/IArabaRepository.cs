//Interface - Sözleşme
using ArabaGalerisi.Models;
using System.Collections.Generic;

namespace ArabaGalerisi.Repositories
{
    public interface IArabaRepository
    {
        List<Araba> TumunuGetir();
        Araba GetirById(int id);
        void Ekle(Araba araba);
        void Guncelle(Araba araba);
        void Sil(int id);
    }
}
//Burada sadece "Hangi işlemler yapılacak?" sorusunun cevabı var.