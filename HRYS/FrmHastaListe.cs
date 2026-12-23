using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HRYS.ViewModels;

namespace HRYS
{
    public partial class FrmHastaListe : Form
    {
        
        HRYSEntities _db = new HRYSEntities();
        GlobalFunc _global = new GlobalFunc();

        // Login formundan gelecek olan rol ve kullanıcı adı bilgileri
        public int GirisYapanRolId;
        public string GirisYapanKullaniciAdi;

        public FrmHastaListe()
        {
            InitializeComponent();
        }

        private void FrmHastaListe_Load(object sender, EventArgs e)
        {
            
            _global.KanGrubuDoldur(comboBox1); // Kayıt formundaki ComboBox
            _global.KanGrubuDoldur(comboBox2); // Detaylı aramadaki ComboBox
          
            label3.Text = "0";

            TabloYenile();

            
            if (GirisYapanRolId == 1) // Doktorsa
            {                
                randevuOluşturToolStripMenuItem.Visible = false;
            }
            else if (GirisYapanRolId == 2) // Hastaysa
            {               
                muayeneEtToolStripMenuItem.Visible = false;

                HastaKendiKaydiniYukle();
            }
            else if (GirisYapanRolId == 3) // Sekreterse
            {
                muayeneEtToolStripMenuItem.Visible = false;
            }
        }

        // Giriş yapan kişinin görebileceği hastalar: doktor kendi randevularındakileri, hasta yalnızca kendini, sekreter herkesi görür
        private IQueryable<hastalar> ErisilebilirHastalar()
        {
            if (GirisYapanRolId == 1)
            {
                return _db.randevular
                          .Where(r => r.doktorlar.AdSoyad == GirisYapanKullaniciAdi)
                          .Select(r => r.hastalar)
                          .Distinct();
            }

            if (GirisYapanRolId == 2)
            {
                return _db.hastalar.Where(h => h.AdSoyad == GirisYapanKullaniciAdi);
            }

            return _db.hastalar;
        }

        // Hasta, formda yalnızca kendi kaydını oluşturabilir veya güncelleyebilir
        private void HastaKendiKaydiniYukle()
        {
            textBox2.ReadOnly = true;

            var girisYapanHasta = ErisilebilirHastalar().FirstOrDefault();

            if (girisYapanHasta != null)
            {
                HastaFormuDoldur(girisYapanHasta);//sarı yer

                button2.Text = "GÜNCELLE";
            }
            else
            {
                textBox2.Text = GirisYapanKullaniciAdi;
            }
        }

        public void TabloYenile(List<hastalar> DbList = null)
        {
            dataGridView1.CurrentCell = null;
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            if (GirisYapanRolId == 1) //doktor girisi
            {
                
                var doktor = _db.doktorlar.FirstOrDefault(d => d.AdSoyad == GirisYapanKullaniciAdi);
                if (doktor != null)
                {
                    var randevular = _db.randevular.Where(r => r.DoktorId == doktor.Id).OrderByDescending(r => r.RandevuTarihi).ToList();

                    if (DbList != null)
                    {
                        var arananHastaIdleri = DbList.Select(h => h.Id).ToList();
                        randevular = randevular.Where(r => arananHastaIdleri.Contains(r.HastaId)).ToList();
                    }

                    var randevuListesi = randevular.Select(r => new 
                    {
                        Id = r.HastaId,
                        RandevuId = r.Id,
                        Randevu_Tarihi = r.RandevuTarihi.ToString("dd.MM.yyyy HH:mm"),
                        TC = r.hastalar.TC,
                        AdSoyad = r.hastalar.AdSoyad.ToUpper(),
                        KanGrubu = r.hastalar.kan_grupları != null ? r.hastalar.kan_grupları.Ad : "-",
                        Yas = (DateTime.Now.Year - r.hastalar.DoğumTarihi.Year).ToString()
                    }).ToList();

                    dataGridView1.DataSource = randevuListesi;

                    if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].Visible = false;
                    if (dataGridView1.Columns["RandevuId"] != null) dataGridView1.Columns["RandevuId"].Visible = false;
                }
            }
            else
            {                
                if (DbList == null)
                {
                    DbList = ErisilebilirHastalar().ToList();
                }

                List<HastaListVM> list = new List<HastaListVM>();

                foreach (var hasta in DbList)
                {
                    HastaListVM VMModel = new HastaListVM();
                    VMModel.Id = hasta.Id;
                    VMModel.TC = hasta.TC;
                    VMModel.AdSoyad = hasta.AdSoyad.ToUpper();
                    VMModel.DoğumTarihi = hasta.DoğumTarihi;
                    VMModel.KanGrubuId = hasta.KanGrubuId;
                    VMModel.KanGrubu = hasta.kan_grupları != null ? hasta.kan_grupları.Ad : "-";
                    list.Add(VMModel);
                }

                dataGridView1.DataSource = list;

                if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].Visible = false;
                if (dataGridView1.Columns["KanGrubuId"] != null) dataGridView1.Columns["KanGrubuId"].Visible = false;

                if (GirisYapanRolId != 2) // Hasta kayıt silemez
                {
                    DataGridViewButtonColumn btnSil = new DataGridViewButtonColumn();
                    btnSil.Text = "Hasta Sil";
                    btnSil.HeaderText = "Sil";
                    btnSil.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(btnSil);
                }
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            DataGridViewButtonColumn btnGuncelle = new DataGridViewButtonColumn();
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.HeaderText = "Güncelle";
            btnGuncelle.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(btnGuncelle);
        }

        //ekle butonu
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hastaId = Convert.ToInt32(label3.Text);

            if (hastaId == 0)
            {
                hastalar yeniHasta = new hastalar();
                yeniHasta.TC = textBox1.Text;
                yeniHasta.AdSoyad = textBox2.Text;
                yeniHasta.DoğumTarihi = dateTimePicker1.Value.Date;
                yeniHasta.KanGrubuId = (int)comboBox1.SelectedValue;

                _db.hastalar.Add(yeniHasta);
                _db.SaveChanges();
                MessageBox.Show("Hasta başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else 
            {
                var guncellenecekHasta = _db.hastalar.Find(hastaId);
                if (guncellenecekHasta != null)
                {
                    guncellenecekHasta.TC = textBox1.Text;
                    guncellenecekHasta.AdSoyad = textBox2.Text;
                    guncellenecekHasta.DoğumTarihi = dateTimePicker1.Value.Date;
                    guncellenecekHasta.KanGrubuId = (int)comboBox1.SelectedValue;

                    _db.SaveChanges();
                    MessageBox.Show("Hasta bilgiileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            FormuTemizle();
            TabloYenile();

            if (GirisYapanRolId == 2)
            {
                HastaKendiKaydiniYukle();
            }
        }

        //yükle butonu
        private void button3_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Profil fotoğrafı yüklemeden önce lütfen hastanın TC Kimlik Numarasını giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Resim Dosyaları(*.jpg)|*.jpg";

            if (open.ShowDialog() == DialogResult.OK)
            {
                string secilenResimYolu = open.FileName;
                string hedefKlasor = "../../profiller";

                if (!Directory.Exists(hedefKlasor))
                {
                    Directory.CreateDirectory(hedefKlasor);
                }

                string yeniResimAdi = textBox1.Text + ".jpg";
                var tamHedefYolu = Path.Combine(hedefKlasor, yeniResimAdi);

                File.Copy(secilenResimYolu, tamHedefYolu, true);

                pictureBox1.ImageLocation = tamHedefYolu;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

                MessageBox.Show("Fotoğraf seçildi ve kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns.Contains("Id"))
            {
                label3.Text = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value.ToString();
            }

            
            if (dataGridView1.Columns[e.ColumnIndex].HeaderText == "Sil")
            {
                var id = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                int hastaId = Convert.ToInt32(id);

                if (_db.randevular.Any(r => r.HastaId == hastaId))
                {
                    MessageBox.Show("Randevu kaydı olan hasta silinemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult secim = MessageBox.Show("Bu hastayı silmek istediğinize emin misiniz?", "Hasta Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (secim == DialogResult.Yes)
                {
                    var hasta = _db.hastalar.Find(hastaId);
                    if (hasta != null)
                    {
                        _db.hastalar.Remove(hasta);
                        _db.SaveChanges();
                        MessageBox.Show("Hasta silindi.");
                        FormuTemizle();
                        TabloYenile();
                    }
                }

                return;
            }

            if (dataGridView1.Columns[e.ColumnIndex].HeaderText == "Güncelle")
            {
                var id = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                int hastaId = Convert.ToInt32(id);

                var hasta = _db.hastalar.Find(hastaId);
                if (hasta != null)
                {
                    HastaFormuDoldur(hasta);
                    button2.Text = "GÜNCELLE";
                }
            }
        }

        public void HastaFormuDoldur(hastalar hasta)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            textBox1.Text = hasta.TC;
            textBox2.Text = hasta.AdSoyad;
            dateTimePicker1.Value = hasta.DoğumTarihi;

            _global.KanGrubuDoldur(comboBox1, hasta.KanGrubuId);

            label3.Text = hasta.Id.ToString();

            var path = Path.Combine("../../profiller/", hasta.TC + ".jpg");
            if (File.Exists(path))
            {
                pictureBox1.ImageLocation = path;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void FormuTemizle()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            dateTimePicker1.Value = DateTime.Now.Date;

            _global.KanGrubuDoldur(comboBox1);

            label3.Text = "0";
            button2.Text = "EKLE";
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
        }

        //arama butonu
        private void button4_Click_1(object sender, EventArgs e)
        {           
            var dbList = ErisilebilirHastalar().ToList();

            if (textBox5.Text.Length > 0)
            {
                dbList = dbList.Where(x => x.TC.StartsWith(textBox5.Text)).ToList();
            }

            if (textBox6.Text.Length > 0)
            {
                dbList = dbList.Where(x => x.AdSoyad.ToUpper().StartsWith(textBox6.Text.ToUpper())).ToList();
            }

            if (comboBox2.SelectedValue != null && comboBox2.Text != "Seçiniz")
            {
                int secilenKanId = (int)comboBox2.SelectedValue;
                dbList = dbList.Where(x => x.KanGrubuId == secilenKanId).ToList();
            }

            if (dateTimePicker2.Value.Date != DateTime.Now.Date)
            {
                dbList = dbList.Where(x => x.DoğumTarihi >= dateTimePicker2.Value.Date).ToList();
            }

            if (dateTimePicker3.Value.Date != DateTime.Now.Date)
            {
                dbList = dbList.Where(x => x.DoğumTarihi <= dateTimePicker3.Value.Date).ToList();
            }

            TabloYenile(dbList);
        }

        //yenile  butonu
        private void button1_Click_1(object sender, EventArgs e)
        {
            textBox5.Text = "";
            textBox6.Text = "";

            _global.KanGrubuDoldur(comboBox2);

            dateTimePicker2.Value = DateTime.Now.Date;
            dateTimePicker3.Value = DateTime.Now.Date;

            TabloYenile();
        }

        private void randevuOluşturToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (label3.Text == "0")
            {
                MessageBox.Show("Lütfen önce randevu oluşturulacak hastayı listeden seçiniz (Güncelle butonuna basarak seçebilirsiniz).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmMuayene frmRandevu = new FrmMuayene();
            frmRandevu.HastaId = Convert.ToInt32(label3.Text);
            frmRandevu.ShowDialog();
        }

        private void muayeneEtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (label3.Text == "0")
            {
                MessageBox.Show("Lütfen önce muayene edilecek hastayı listeden seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenHastaId = Convert.ToInt32(label3.Text);

            FrmDoktorEkrani frm = new FrmDoktorEkrani();
            frm.HastaId = secilenHastaId;
            frm.GirisYapanRolId = this.GirisYapanRolId;
            frm.GirisYapanKullaniciAdi = this.GirisYapanKullaniciAdi;//hangi doktor
            frm.ShowDialog();
        }

        private void FrmHastaListe_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        //excel butonu
        private void button10_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel Dosyası|*.xlsx";
            save.FileName = "Hasta_Listesi_" + DateTime.Now.ToString("yyyyMMdd");

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (ClosedXML.Excel.XLWorkbook workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Hastalar");
                        int excelColIndex = 1;

                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            var sutun = dataGridView1.Columns[i];

                            if (sutun.Visible == true && !(sutun is DataGridViewButtonColumn))
                            {
                                worksheet.Cell(1, excelColIndex).Value = sutun.HeaderText;
                                worksheet.Cell(1, excelColIndex).Style.Font.Bold = true;
                                excelColIndex++;
                            }
                        }

                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            excelColIndex = 1;

                            for (int j = 0; j < dataGridView1.Columns.Count; j++)
                            {
                                var sutun = dataGridView1.Columns[j];

                                if (sutun.Visible == true && !(sutun is DataGridViewButtonColumn))
                                {
                                    var hucreDegeri = dataGridView1.Rows[i].Cells[j].Value;
                                    worksheet.Cell(i + 2, excelColIndex).Value = hucreDegeri != null ? hucreDegeri.ToString() : "";
                                    excelColIndex++;
                                }
                            }
                        }

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(save.FileName);
                    }

                    MessageBox.Show("Excel dosyası başarıyla oluşturuldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Excel oluşturulurken hata meydana geldi:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "PDF Dosyası|*.pdf";
            save.FileName = "Hasta_Raporlari_" + DateTime.Now.ToString("yyyyMMdd");

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    iText.Kernel.Pdf.PdfWriter writer = new iText.Kernel.Pdf.PdfWriter(save.FileName);
                    iText.Kernel.Pdf.PdfDocument pdf = new iText.Kernel.Pdf.PdfDocument(writer);
                    iText.Layout.Document document = new iText.Layout.Document(pdf);

                    string arialYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    string arialKalinYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arialbd.ttf");

                    iText.Kernel.Font.PdfFont turkceNormal = iText.Kernel.Font.PdfFontFactory.CreateFont(arialYolu, iText.IO.Font.PdfEncodings.IDENTITY_H);
                    iText.Kernel.Font.PdfFont turkceKalin = iText.Kernel.Font.PdfFontFactory.CreateFont(arialKalinYolu, iText.IO.Font.PdfEncodings.IDENTITY_H);

                    document.SetFont(turkceNormal);

                    iText.Layout.Element.Paragraph header = new iText.Layout.Element.Paragraph("HASTA BİLGİ VE MUAYENE RAPORU")
                        .SetFont(turkceKalin)
                        .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                        .SetFontSize(18);
                    document.Add(header);
                    document.Add(new iText.Layout.Element.Paragraph("\n"));

                    
                    List<hastalar> tumHastalar = ErisilebilirHastalar().ToList();

                    foreach (var hasta in tumHastalar)
                    {
                        iText.Layout.Element.Table anaKutu = new iText.Layout.Element.Table(1).UseAllAvailableWidth().SetMarginBottom(20);
                        anaKutu.SetBorder(new iText.Layout.Borders.SolidBorder(iText.Kernel.Colors.ColorConstants.DARK_GRAY, 2));

                        iText.Layout.Element.Table ustTablo = new iText.Layout.Element.Table(new float[] { 1, 4 }).UseAllAvailableWidth();

                        iText.Layout.Element.Cell fotoHucresi = new iText.Layout.Element.Cell().SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(10);
                        string fotoYolu = Path.Combine("../../profiller/", hasta.TC + ".jpg");

                        if (File.Exists(fotoYolu))
                        {
                            iText.IO.Image.ImageData data = iText.IO.Image.ImageDataFactory.Create(fotoYolu);
                            iText.Layout.Element.Image img = new iText.Layout.Element.Image(data).SetWidth(75).SetHeight(90).SetAutoScale(false);
                            fotoHucresi.Add(img);
                        }
                        else
                        {
                            fotoHucresi.Add(new iText.Layout.Element.Paragraph("FOTO YOK").SetFontSize(10));
                        }
                        ustTablo.AddCell(fotoHucresi);

                        iText.Layout.Element.Cell bilgiHucresi = new iText.Layout.Element.Cell().SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(10);
                        string adSoyad = hasta.AdSoyad ?? "-";
                        string kanGrubu = hasta.kan_grupları != null ? hasta.kan_grupları.Ad : "-";
                        string dogumTarihi = hasta.DoğumTarihi != null ? hasta.DoğumTarihi.ToShortDateString() : "-";

                        bilgiHucresi.Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Kişisel Bilgiler").SetFont(turkceKalin).SetFontSize(14)));
                        bilgiHucresi.Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("TC Kimlik: ").SetFont(turkceKalin)).Add(hasta.TC ?? "-"));
                        bilgiHucresi.Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Ad Soyad: ").SetFont(turkceKalin)).Add(adSoyad.ToUpper()));
                        bilgiHucresi.Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Doğum Tarihi: ").SetFont(turkceKalin)).Add(dogumTarihi));
                        bilgiHucresi.Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Kan Grubu: ").SetFont(turkceKalin)).Add(kanGrubu));

                        ustTablo.AddCell(bilgiHucresi);
                        anaKutu.AddCell(new iText.Layout.Element.Cell().Add(ustTablo).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                        var hastaRandevulari = _db.randevular.Where(r => r.HastaId == hasta.Id).OrderByDescending(r => r.RandevuTarihi).ToList();

                        iText.Layout.Element.Cell gecmisHucresi = new iText.Layout.Element.Cell().SetPadding(10)
                            .SetBorderTop(new iText.Layout.Borders.SolidBorder(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY, 1))
                            .SetBorderLeft(iText.Layout.Borders.Border.NO_BORDER).SetBorderRight(iText.Layout.Borders.Border.NO_BORDER).SetBorderBottom(iText.Layout.Borders.Border.NO_BORDER);

                        gecmisHucresi.Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Hastane ve Tedavi Geçmişi").SetFont(turkceKalin).SetFontSize(12)).SetMarginBottom(5));

                        if (hastaRandevulari.Count > 0)
                        {
                            iText.Layout.Element.Table gecmisTablosu = new iText.Layout.Element.Table(4).UseAllAvailableWidth();

                            gecmisTablosu.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Tarih").SetFont(turkceKalin))).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));
                            gecmisTablosu.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Poliklinik / Doktor").SetFont(turkceKalin))).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));
                            gecmisTablosu.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("Tanı").SetFont(turkceKalin))).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));
                            gecmisTablosu.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(new iText.Layout.Element.Text("İlaç / Tedavi").SetFont(turkceKalin))).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));

                            foreach (var rnd in hastaRandevulari)
                            {
                                string tarih = rnd.RandevuTarihi.ToString("dd.MM.yyyy HH:mm");
                                string polDoktor = (rnd.doktorlar != null && rnd.doktorlar.poliklinikler != null ? rnd.doktorlar.poliklinikler.Ad : "-") + "\n" + (rnd.doktorlar != null ? rnd.doktorlar.AdSoyad : "-");

                                var muayene = _db.muayenekayit.FirstOrDefault(m => m.RandevuId == rnd.Id);

                                string tani = muayene != null ? (muayene.Tanı ?? "-") : "Muayene Bekleniyor";

                                string ilac = "-";
                                if (muayene != null)
                                {
                                    var recete = _db.receteler.FirstOrDefault(r => r.MuayeneKayıtId == muayene.Id);
                                    if (recete != null)
                                    {
                                        ilac = recete.Tedavi ?? "İlaç Yazılmamış";
                                    }
                                }

                                // GÖZDEN KAÇAN VE EKSİK OLAN HÜCRE EKLEME SATIRLARI GERİ EKLENDİ:
                                gecmisTablosu.AddCell(new iText.Layout.Element.Paragraph(tarih).SetFontSize(9));
                                gecmisTablosu.AddCell(new iText.Layout.Element.Paragraph(polDoktor).SetFontSize(9));
                                gecmisTablosu.AddCell(new iText.Layout.Element.Paragraph(tani).SetFontSize(9));
                                gecmisTablosu.AddCell(new iText.Layout.Element.Paragraph(ilac).SetFontSize(9));
                            }
                            gecmisHucresi.Add(gecmisTablosu);
                        }
                        else
                        {
                            gecmisHucresi.Add(new iText.Layout.Element.Paragraph("Hastanın geçmiş randevu veya muayene kaydı bulunmamaktadır.").SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY).SetFontSize(10));
                        }

                        anaKutu.AddCell(gecmisHucresi);
                        document.Add(anaKutu);
                    }

                    document.Close();
                    MessageBox.Show("Hasta raporları PDF olarak başarıyla oluşturuldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Rapor oluşturulurken hata:\n\n" + ex.ToString(), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}