using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gorselprogramlama_sinav.ViewModels
{
    internal class HastaListVM
    {
        public int Id { get; set; }
        public string TC { get; set; }
        public string AdSoyad { get; set; }
        public DateTime DoğumTarihi { get; set; }       
        public int KanGrubuId { get; set; }       
        public string KanGrubu { get; set; }

        public int Yas
        {
            get
            {
                int yas = DateTime.Now.Year - DoğumTarihi.Year;
                if (DateTime.Now.DayOfYear < DoğumTarihi.DayOfYear)
                    yas -= 1;
                return yas;
            }
        }
    }
}