using System.ComponentModel.DataAnnotations;

namespace ParkirApp.Models
{
    public class Parkir
    {
        [Required] // optional, kalau wajib diisi
        [Display(Name = "No. Plat Kendaraan")]
        public string? NoPlatKendaraan { get; set; }

        [Required] // optional, kalau wajib diisi
        [Display(Name = "Lokasi Parkir")]
        public string? LokasiParkir { get; set; }
    }
}
