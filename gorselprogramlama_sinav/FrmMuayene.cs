using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using gorselprogramlama_sinav.ViewModels;

namespace gorselprogramlama_sinav
{
    public partial class FrmMuayene : Form
    {
        HRYSEntities _db = new HRYSEntities();
        GlobalFunc globalfunc = new GlobalFunc();

        public int HastaId;

        public FrmMuayene()
        {
            InitializeComponent();
        }

        private void FrmMuayene_Load(object sender, EventArgs e)
        {
            if (HastaId == 0)
            {
                MessageBox.Show("Lütfen geçerli bir hasta seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            label3.Text = HastaId.ToString();
          
            globalfunc.HastaneDoldur(comboBox1);
            globalfunc.PoliklinikDoldur(comboBox3); 

            comboBox2.Text = "Önce Hastane ve Poliklinik Seçiniz";

            TabloYenile();
        }

        

        // Hastane seçimi değiştiğinde çalışacak
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoktorlariFiltrele();
        }

        // Poliklinik seçimi değiştiğinde çalışacak
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoktorlariFiltrele();
        }

        private void DoktorlariFiltrele()
        {           
            if (comboBox1.SelectedValue != null && comboBox3.SelectedValue != null)
            {                
                bool hastaneMi = int.TryParse(comboBox1.SelectedValue.ToString(), out int secilenHastaneId);
                bool poliklinikMi = int.TryParse(comboBox3.SelectedValue.ToString(), out int secilenPoliklinikId);
               
                if (hastaneMi && poliklinikMi && secilenHastaneId > 0 && secilenPoliklinikId > 0)
                {
                    globalfunc.DoktorDoldurFiltreli(comboBox2, secilenHastaneId, secilenPoliklinikId);
                }
            }
        }


        //ekle butonu
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null ||
                comboBox1.Text == "Seçiniz" || comboBox2.Text == "Seçiniz")
            {
                MessageBox.Show("Lütfen Hastane ve Doktor seçimini eksiksiz yapınız!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                randevular yeniRandevu = new randevular();
                yeniRandevu.HastaId = HastaId;               
                yeniRandevu.HastaneId = Convert.ToInt32(comboBox1.SelectedValue);
                yeniRandevu.DoktorId = Convert.ToInt32(comboBox2.SelectedValue);
                yeniRandevu.RandevuTarihi = dateTimePicker1.Value;

                _db.randevular.Add(yeniRandevu);
                _db.SaveChanges();

                MessageBox.Show("Randevu başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TabloYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt esnasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void TabloYenile()
        {           
            _db = new HRYSEntities();

            var dbList = _db.randevular.Where(x => x.HastaId == HastaId).ToList();

            List<RandevuVM> list = new List<RandevuVM>();

            foreach (var randevu in dbList)
            {
                RandevuVM VMModel = new RandevuVM();
                VMModel.Id = randevu.Id;
                VMModel.HastaId = (int)randevu.HastaId;
                VMModel.HastaneId = (int)randevu.HastaneId;
                VMModel.DoktorId = (int)randevu.DoktorId;

                VMModel.HastaAdSoyad = randevu.hastalar != null ? randevu.hastalar.AdSoyad : "-";
                VMModel.HastaneAd = randevu.hastaneler != null ? randevu.hastaneler.Ad : "-";
                VMModel.DoktorAdSoyad = randevu.doktorlar != null ? randevu.doktorlar.AdSoyad : "-";

                VMModel.Poliklinik = (randevu.doktorlar != null && randevu.doktorlar.poliklinikler != null)
                                     ? randevu.doktorlar.poliklinikler.Ad
                                     : "-";

                VMModel.RandevuTarihi = (DateTime)randevu.RandevuTarihi;

                list.Add(VMModel);
            }

            dataGridView1.DataSource = list;

            if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].Visible = false;
            if (dataGridView1.Columns["HastaId"] != null) dataGridView1.Columns["HastaId"].Visible = false;
            if (dataGridView1.Columns["HastaneId"] != null) dataGridView1.Columns["HastaneId"].Visible = false;
            if (dataGridView1.Columns["DoktorId"] != null) dataGridView1.Columns["DoktorId"].Visible = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        
    }
}