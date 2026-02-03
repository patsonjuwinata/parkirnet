using System.Collections.Generic;
using System.Linq;
using ParkirApp.Models;

namespace ParkirApp.Services
{
    public static class LayananParkir
    {
        public static List<ParkirApp.Models.Parkir> DataParkir { get; set; } = new List<ParkirApp.Models.Parkir>();
        public static List<int> KapasitasParkir { get; set; } = new List<int>();

        public static void InitKapasitasParkir()
        {
            if (KapasitasParkir.Count < 3)
            {
                KapasitasParkir.Clear();
                KapasitasParkir.AddRange(new[] { 5, 5, 5 });
            }
        }

        public static List<int> GetKapasitasParkir()
        {
            return KapasitasParkir;
        }

        public static void TambahBaru(ParkirApp.Models.Parkir data)
        {
            DataParkir.Add(data);
            var lokasiParkir = data.LokasiParkir;

            switch (lokasiParkir)
            {
                case "Gedung A":
                    KapasitasParkir[0]--;
                    break;
                case "Gedung B":
                    KapasitasParkir[1]--;
                    break;
                case "Gedung C":
                    KapasitasParkir[2]--;
                    break;
            }
        }

        public static List<ParkirApp.Models.Parkir> GetDataParkir()
        {
            return DataParkir;
        }
    }
}
