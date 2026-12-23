using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gorselprogramlama_sinav.ViewModels
{
    internal class RandevuVM
    {
        
        public int Id { get; set; }
        public int HastaId { get; set; }
        public int HastaneId { get; set; }
        public int DoktorId { get; set; }

        
        public string HastaAdSoyad { get; set; }
        public string HastaneAd { get; set; }
        public string Poliklinik { get; set; }
        public string DoktorAdSoyad { get; set; }
        public DateTime RandevuTarihi { get; set; }
    }
}