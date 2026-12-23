using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HRYS 
{
    internal class GlobalFunc
    {        
        HRYSEntities _db = new HRYSEntities();

        public GlobalFunc() { }

        public void KanGrubuDoldur(ComboBox cmb, int id = 0)
        {
            var liste = _db.kan_grupları.ToList();
            cmb.DataSource = liste;
            cmb.DisplayMember = "Ad";
            cmb.ValueMember = "Id";

            SecimAyarla(cmb, id);
        }

        public void HastaneDoldur(ComboBox cmb, int id = 0)
        {
            
            var liste = _db.hastaneler.ToList();
            cmb.DataSource = liste;
            cmb.DisplayMember = "Ad";
            cmb.ValueMember = "Id";
          
            SecimAyarla(cmb, id);
        }
       
        public void PoliklinikDoldur(ComboBox cmb, int id = 0)
        {
            var liste = _db.poliklinikler.ToList();
            cmb.DataSource = liste;
            cmb.DisplayMember = "Ad";
            cmb.ValueMember = "Id";

            SecimAyarla(cmb, id);
        }

        
        public void DoktorDoldurFiltreli(ComboBox cmb, int hastaneId, int poliklinikId, int id = 0)
        {
            
            var liste = _db.doktorlar.Where(x => x.HastaneId == hastaneId && x.PoliklinikId == poliklinikId).ToList();

            cmb.DataSource = liste;
            cmb.DisplayMember = "AdSoyad";
            cmb.ValueMember = "Id";

            SecimAyarla(cmb, id);
        }

        // id 0 ise listeden hiçbir şey seçili gelmez, kullanıcı seçim yapmak zorunda kalır
        private void SecimAyarla(ComboBox cmb, int id)
        {
            if (id == 0)
            {
                cmb.SelectedIndex = -1;
                cmb.Text = "Seçiniz";
            }
            else
            {
                cmb.SelectedValue = id;
            }
        }

        public string SifreyiMD5Yap(string metin)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] veri = md5.ComputeHash(Encoding.UTF8.GetBytes(metin));

                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < veri.Length; i++)
                {
                    sb.Append(veri[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}