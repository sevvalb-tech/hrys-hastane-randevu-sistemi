using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace gorselprogramlama_sinav
{
    public partial class FrmDoktorEkrani : Form
    {
        HRYSEntities _db = new HRYSEntities();
        public int HastaId;
        public int GirisYapanRolId;
        public string GirisYapanKullaniciAdi;

        // Dışarıdan erişmek için sınıf seviyesine aldık
        TextBox txtTani;
        TextBox txtIlac;
        Panel pnlGiris;      // Görünürlüğünü (Visible) açıp kapatmak için
        DataGridView dgv;    // Yenilemek için
        int aktifRandevuId = 0;

        public FrmDoktorEkrani()
        {
            InitializeComponent();
        }

        private void FrmDoktorEkrani_Load(object sender, EventArgs e)
        {
            this.Text = "Doktor Muayene Paneli";
            this.Size = new Size(950, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            if (HastaId == 0)
            {
                MessageBox.Show("Lütfen muayene edilecek hastayı seçiniz!");
                this.Close();
                return;
            }

            var hasta = _db.hastalar.Find(HastaId);
            if (hasta == null) return;
            
            Panel pnlHeader = new Panel() { Location = new Point(0, 0), Width = this.ClientSize.Width, Height = 160, BackColor = Color.LightSteelBlue, BorderStyle = BorderStyle.Fixed3D };
            PictureBox pbProfil = new PictureBox() { Size = new Size(110, 130), Location = new Point(15, 15), SizeMode = PictureBoxSizeMode.StretchImage, BorderStyle = BorderStyle.Fixed3D };

            var path = Path.Combine("../../profiller/", hasta.TC + ".jpg");
            if (File.Exists(path)) pbProfil.ImageLocation = path;

            Label lblDetay = new Label()
            {
                Location = new Point(140, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Text = $"TC: {hasta.TC}\nAd Soyad: {hasta.AdSoyad.ToUpper()}\nKan Grubu: {(hasta.kan_grupları != null ? hasta.kan_grupları.Ad : "-")}\nDoğum Tarihi: {hasta.DoğumTarihi.ToShortDateString()}"
            };

            pnlHeader.Controls.Add(pbProfil); 
            pnlHeader.Controls.Add(lblDetay);
            this.Controls.Add(pnlHeader);


            Label lblGecmis = new Label() { Text = "HASTA RANDEVU VE MUAYENE GEÇMİŞİ", Location = new Point(10, pnlHeader.Bottom + 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            this.Controls.Add(lblGecmis);

            dgv = new DataGridView()
            {
                Location = new Point(10, lblGecmis.Bottom + 10),
                Width = this.ClientSize.Width - 20,
                Height = 220,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            
            dgv.CellContentClick += Dgv_CellContentClick;
            this.Controls.Add(dgv);

            
            TabloyuDoldur();


            pnlGiris = new Panel()
            {
                Location = new Point(10, dgv.Bottom + 20),
                Width = this.ClientSize.Width - 20,
                Height = 280,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false 
            };

            Label lblTani = new Label() { Text = "Tanı Giriniz:", Location = new Point(20, 20), Width = 100, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtTani = new TextBox() { Location = new Point(130, 20), Width = 500, Multiline = true, Height = 70 };
            Label lblIlac = new Label() { Text = "İlaç / Tedavi:", Location = new Point(20, 110), Width = 100, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtIlac = new TextBox() { Location = new Point(130, 110), Width = 500, Multiline = true, Height = 70 };

            Button btnTamam = new Button() { Text = "MUAYENEYİ TAMAMLA VE KAYDET", Location = new Point(130, 200), Width = 350, Height = 45, BackColor = Color.ForestGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnTamam.Click += BtnTamam_Click;

            pnlGiris.Controls.Add(lblTani); 
            pnlGiris.Controls.Add(txtTani); 
            pnlGiris.Controls.Add(lblIlac); 
            pnlGiris.Controls.Add(txtIlac); 
            pnlGiris.Controls.Add(btnTamam);
            this.Controls.Add(pnlGiris);
        }

        private void TabloyuDoldur()
        {
            var randevuListesi = _db.randevular.Where(r => r.HastaId == HastaId).OrderByDescending(r => r.RandevuTarihi).ToList()
                .Select(r => {
                    var muayene = _db.muayenekayit.FirstOrDefault(m => m.RandevuId == r.Id);
                    var recete = muayene != null ? _db.receteler.FirstOrDefault(rc => rc.MuayeneKayıtId == muayene.Id) : null;

                    
                    string islemYazisi = "Tamamlandı";
                    if (muayene == null) // Henüz muayene edilmemiş bir randevu ise
                    {
                        // Eğer giren kişi doktorsa ve randevudaki doktor o değilse
                        if (GirisYapanRolId == 1 && r.doktorlar != null && r.doktorlar.AdSoyad != GirisYapanKullaniciAdi)
                        {
                            islemYazisi = "Yetkiniz Yok";
                        }
                        else
                        {
                            islemYazisi = "MUAYENE ET";
                        }
                    }

                    return new
                    {
                        RandevuId = r.Id,
                        Tarih = r.RandevuTarihi,
                        Hastane = r.hastaneler != null ? r.hastaneler.Ad : "-",
                        Poliklinik = (r.doktorlar != null && r.doktorlar.poliklinikler != null) ? r.doktorlar.poliklinikler.Ad : "-",
                        Doktor = r.doktorlar != null ? r.doktorlar.AdSoyad : "-",
                        Tanı = muayene != null ? muayene.Tanı : "-",
                        İlaç_Tedavi = recete != null ? recete.Tedavi : "-",
                        İslem = islemYazisi
                    };
                }).ToList();

            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.DataSource = randevuListesi;
            dgv.Columns["RandevuId"].Visible = false;

            DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
            btnCol.Name = "BtnIslem";
            btnCol.HeaderText = "İşlem";
            btnCol.DataPropertyName = "İslem";
            btnCol.UseColumnTextForButtonValue = false;
            btnCol.FlatStyle = FlatStyle.Flat;
            dgv.Columns.Add(btnCol);
        }

        
        private void Dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "BtnIslem")
            {
                string islemDurumu = dgv.Rows[e.RowIndex].Cells["İslem"].Value.ToString();

                if (islemDurumu == "Tamamlandı")
                {
                    MessageBox.Show("Bu randevunun muayenesi zaten yapılmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (islemDurumu == "Yetkiniz Yok")
                {
                    MessageBox.Show("Bu randevu başka bir doktora aittir. Sadece kendi hastalarınızı muayene edebilirsiniz!", "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                aktifRandevuId = (int)dgv.Rows[e.RowIndex].Cells["RandevuId"].Value;
                txtTani.Clear();
                txtIlac.Clear();
                pnlGiris.Visible = true;
            }
        
        }

        private void BtnTamam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTani.Text) || string.IsNullOrEmpty(txtIlac.Text))
            {
                MessageBox.Show("Lütfen tanı ve ilaç bilgilerini boş bırakmayınız!");
                return;
            }

            try
            {               
                muayenekayit yeniKayit = new muayenekayit
                {
                    RandevuId = aktifRandevuId,
                    Tanı = txtTani.Text
                };
                _db.muayenekayit.Add(yeniKayit);
                _db.SaveChanges(); 

                receteler yeniRecete = new receteler
                {
                    MuayeneKayıtId = yeniKayit.Id,
                    Tedavi = txtIlac.Text
                };
                _db.receteler.Add(yeniRecete);
                _db.SaveChanges();

                MessageBox.Show("Muayene başarıyla tamamlandı ve reçete kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                pnlGiris.Visible = false; 
                TabloyuDoldur(); // Eksi olan yerler dolsun buton tamamlandıya dönsün
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }
    }
}