using Microsoft.AspNetCore.Mvc;
using ParkirApp.Models;
using ParkirApp.Services;
using System.Linq;

namespace ParkirApp.Controllers
{
    public class ProsesParkirController : Controller
    {
        [HttpGet("/tambah")]
        public IActionResult FormParkir()
        {
            LayananParkir.InitKapasitasParkir();

            // Membuat string semua no plat
            var semua = string.Join("|", LayananParkir.DataParkir.Select(p => p.NoPlatKendaraan));

            ViewData["kapasitasParkir"] = LayananParkir.KapasitasParkir;
            ViewData["dataParkir"] = semua;
            return View("Tambah", new ParkirApp.Models.Parkir());
        }

        [HttpPost("/prosesParkir")]
        public IActionResult ProsesParkir(ParkirApp.Models.Parkir parkir)
        {
            if (ModelState.IsValid)
            {
                LayananParkir.TambahBaru(parkir);

                ViewData["noPlatKendaraan"] = parkir.NoPlatKendaraan;
                ViewData["lokasiParkir"] = parkir.LokasiParkir;
                ViewData["dataParkir"] = LayananParkir.DataParkir;

                return View("Sukses", parkir);
            }

            // Kalau validasi gagal, kembali ke form
            LayananParkir.InitKapasitasParkir();
            ViewData["kapasitasParkir"] = LayananParkir.KapasitasParkir;
            return View("Tambah", parkir);
        }

        [HttpGet("/lihat")]
        public IActionResult LihatSemua()
        {
            return View("Lihat", LayananParkir.DataParkir);
        }

        [HttpGet("/hapus")]
        public IActionResult Hapus(string noplat)
        {
            var item = LayananParkir.DataParkir.FirstOrDefault(p => p.NoPlatKendaraan == noplat);
            if (item != null)
            {
                LayananParkir.DataParkir.Remove(item);

                switch (item.LokasiParkir)
                {
                    case "Gedung A":
                        LayananParkir.KapasitasParkir[0]++;
                        break;
                    case "Gedung B":
                        LayananParkir.KapasitasParkir[1]++;
                        break;
                    case "Gedung C":
                        LayananParkir.KapasitasParkir[2]++;
                        break;
                }
            }

            return View("Lihat", LayananParkir.DataParkir);
        }
    }
}
