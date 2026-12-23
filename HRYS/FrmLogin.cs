using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace HRYS
{
    public partial class FrmLogin : Form
    {
        HRYSEntities _db = new HRYSEntities();
        GlobalFunc _globall = new GlobalFunc();

        ComboBox cmbRol;
        TextBox txtKullanici;
        TextBox txtSifre;
        CheckBox chkGoster;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            //form
            this.Text = "Sisteme Giriş";
            this.Size = new Size(350, 550);
            this.CenterToScreen();
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            //panel
            Panel pnlHeader = new Panel() { Dock = DockStyle.Top, Height = 80, BackColor = Color.SteelBlue };
            Label lblBaslik = new Label() { Text = "Sisteme Giriş", ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            pnlHeader.Controls.Add(lblBaslik);
            this.Controls.Add(pnlHeader);

            //rol secimi
            Label lblRol = new Label() { Text = "Kullanıcı Rolü:", Location = new Point(40, 100), AutoSize = true, Font = new Font("Segoe UI", 9) };
            cmbRol = new ComboBox() { Location = new Point(40, 120), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbRol.DataSource = _db.roller.ToList();
            cmbRol.DisplayMember = "Ad";
            cmbRol.ValueMember = "Id";

            //kullanıcı adı
            Label lblKullanici = new Label() { Text = "Kullanıcı Adı:", Location = new Point(40, 170), AutoSize = true, Font = new Font("Segoe UI", 9) };
            txtKullanici = new TextBox() { Location = new Point(40, 190), Width = 250, Font = new Font("Segoe UI", 12) };

            //sifre
            Label lblSifre = new Label() { Text = "Şifre:", Location = new Point(40, 240), AutoSize = true, Font = new Font("Segoe UI", 9) };
            txtSifre = new TextBox() { Location = new Point(40, 260), Width = 250, Font = new Font("Segoe UI", 12), UseSystemPasswordChar = true };

            //checkbox
            chkGoster = new CheckBox() { Text = "Şifreyi Göster", Location = new Point(40, 295), AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            
            chkGoster.CheckedChanged += ChkGoster_CheckedChanged;

            //girisyap butonu
            Button btnGiris = new Button() { Text = "GİRİŞ YAP", Location = new Point(40, 340), Width = 250, Height = 40, BackColor = Color.MediumSeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

            //kayıt butonu
            Button btnKayit = new Button() { Text = "KAYIT OL", Location = new Point(40, 390), Width = 250, Height = 40, BackColor = Color.SlateGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnKayit.FlatAppearance.BorderSize = 0;
            btnKayit.Click += BtnKayit_Click;

            //çıkış butonu
            Button btnCikis = new Button() { Text = "ÇIKIŞ", Location = new Point(40, 440), Width = 250, Height = 40, BackColor = Color.IndianRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCikis.FlatAppearance.BorderSize = 0;
            
            btnCikis.Click += BtnCikis_Click;

            this.Controls.Add(lblRol);
            this.Controls.Add(cmbRol);
            this.Controls.Add(lblKullanici);
            this.Controls.Add(txtKullanici);
            this.Controls.Add(lblSifre);
            this.Controls.Add(txtSifre);
            this.Controls.Add(chkGoster);
            this.Controls.Add(btnGiris);
            this.Controls.Add(btnKayit);
            this.Controls.Add(btnCikis);
        }
        private void ChkGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKullanici.Text) || string.IsNullOrEmpty(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı veya şifre boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenRolId = (int)cmbRol.SelectedValue;

            string girilenKullanici = txtKullanici.Text;

            string sifreliParola = _globall.SifreyiMD5Yap(txtSifre.Text);

            var kullanici = _db.kullanicilar.FirstOrDefault(k => k.RolId == secilenRolId && k.Kullanıcı_Adı == girilenKullanici && k.Parola == sifreliParola);

            if (kullanici != null && kullanici.Kullanıcı_Adı.Trim() == girilenKullanici)
            {
                MessageBox.Show($"Hoşgeldiniz, {kullanici.Ad}!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FrmHastaListe anaForm = new FrmHastaListe();
                anaForm.GirisYapanRolId = Convert.ToInt32(kullanici.RolId);
                anaForm.GirisYapanKullaniciAdi = kullanici.Ad;
                anaForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı, Şifre veya Rol seçimi! (Büyük/küçük harflere dikkat ediniz)", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnKayit_Click(object sender, EventArgs e)
        {
            FrmKullaniciKayit kayitFormu = new FrmKullaniciKayit();
            kayitFormu.ShowDialog();
        }


    }


    public class FrmKullaniciKayit : Form
    {
        HRYSEntities _db = new HRYSEntities();
        GlobalFunc _globall = new GlobalFunc();
        ComboBox cmbKayitRol;
        TextBox txtKayitKullanici, txtKayitAd, txtKayitSifre;

        public FrmKullaniciKayit()
        {
            this.Text = "Yeni Kullanıcı Kaydı";
            this.Size = new Size(350, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            Label lblKayitRol = new Label() { Text = "Rol Seçiniz:", Location = new Point(40, 30), AutoSize = true };
            cmbKayitRol = new ComboBox() { Location = new Point(40, 50), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbKayitRol.DataSource = _db.roller.Where(r => r.Id != 3).ToList(); // Sekreter hesabı buradan açılamaz
            cmbKayitRol.DisplayMember = "Ad";
            cmbKayitRol.ValueMember = "Id";

            Label lblKayitKullanici = new Label() { Text = "Kullanıcı Adı belirleyin:", Location = new Point(40, 90), AutoSize = true };
            txtKayitKullanici = new TextBox() { Location = new Point(40, 110), Width = 250 };

            Label lblKayitAd = new Label() { Text = "Adınız Soyadınız:", Location = new Point(40, 150), AutoSize = true };
            txtKayitAd = new TextBox() { Location = new Point(40, 170), Width = 250 };

            Label lblKayitSifre = new Label() { Text = "Şifre belirleyin:", Location = new Point(40, 210), AutoSize = true };
            txtKayitSifre = new TextBox() { Location = new Point(40, 230), Width = 250, UseSystemPasswordChar = true };

            Button btnOlustur = new Button() { Text = "KULLANICIYI OLUŞTUR", Location = new Point(40, 290), Width = 250, Height = 40, BackColor = Color.MediumSeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnOlustur.Click += BtnOlustur_Click;

            this.Controls.Add(lblKayitRol);
            this.Controls.Add(cmbKayitRol);
            this.Controls.Add(lblKayitKullanici);
            this.Controls.Add(txtKayitKullanici);
            this.Controls.Add(lblKayitAd);
            this.Controls.Add(txtKayitAd);
            this.Controls.Add(lblKayitSifre);
            this.Controls.Add(txtKayitSifre);
            this.Controls.Add(btnOlustur);
        }

        private void BtnOlustur_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKayitKullanici.Text) || string.IsNullOrEmpty(txtKayitAd.Text) || string.IsNullOrEmpty(txtKayitSifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!"); return;
            }

            
            string yeniKullanici = txtKayitKullanici.Text.Trim();
            if (_db.kullanicilar.Any(k => k.Kullanıcı_Adı == yeniKullanici))
            {
                MessageBox.Show("Bu kullanıcı adı zaten alınmış. Lütfen başka bir tane seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            
            kullanicilar yeniKayit = new kullanicilar
            {
                RolId = (int)cmbKayitRol.SelectedValue,
                Kullanıcı_Adı = yeniKullanici,
                Ad = txtKayitAd.Text.Trim(),
                Parola = _globall.SifreyiMD5Yap(txtKayitSifre.Text.Trim()) 
            };

            _db.kullanicilar.Add(yeniKayit);
            _db.SaveChanges();

            MessageBox.Show("Kayıt başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close(); 
        }
    }
}