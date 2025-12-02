using System.ComponentModel.DataAnnotations; // Bu kütüphane validation (doğrulama) için şart!

namespace ArabaGalerisi.Models
{
    public class Araba
    {
        // Benzersiz kimlik
        public int Id { get; set; }

        [Required(ErrorMessage = "Marka alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Marka en fazla 50 karakter olabilir.")]
        public string? Marka { get; set; } // Örn: BMW, Toyota

        [Required(ErrorMessage = "Model alanı zorunludur.")]
        public string? Model { get; set; } // Örn: 3.20i, Corolla

        [Required(ErrorMessage = "Renk seçimi yapmalısınız.")]
        public string? Renk { get; set; }

        [Required(ErrorMessage = "Yıl bilgisi zorunludur.")]
        [Range(1950, 2025, ErrorMessage = "Yıl 1950 ile 2025 arasında olmalıdır.")]
        public int Yil { get; set; }

        // İsteğin üzerine Motor Hacmi kontrolü (Örn: 1.0 ile 6.0 arasında olmalı)
        // Kullanıcı 1600 cc girecekse aralığı ona göre ayarlarız.
        [Required(ErrorMessage = "Motor hacmi zorunludur.")]
        [Range(800, 8000, ErrorMessage = "Motor hacmi 800cc ile 8000cc arasında olmalıdır.")] 
        public int MotorHacmi { get; set; } 

        public bool IkinciElMi { get; set; } // Checkbox için
    }
}