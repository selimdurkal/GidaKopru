using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace PROJE
{
    public partial class Form1 : Form
    {
        Rectangle eskiGıdaKonum; // eski konumu bu satıra ekledik.
        Rectangle eskiDegerlendirmeKonum;

        // Toplam bağış sayısını tutar
        int bagis = 0;

        // Toplam gıda miktarını tutar
        double toplamKg = 0;

        // Toplam kayıt sayısını tutar
        int kayitSayisi = 0;

        // Ek kontrol gereken işlemlerin sayısını tutar
        int ekKontrol = 0;

        // Olumsuz işlemlerin sayısını tutar
        int olumsuz = 0;


        public Form1()
        {
            InitializeComponent();

            // Sekme başlıklarını gizleme
            tabSayfalar.Appearance = TabAppearance.FlatButtons;
            tabSayfalar.SizeMode = TabSizeMode.Fixed;
            tabSayfalar.ItemSize = new Size(0, 1);

        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {

        }

        private void lblbAnabaslik_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pnlToplamKayit_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void grpGidaBilgileri_Enter(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnYeniBagis_Click(object sender, EventArgs e)
        {
            tabSayfalar.SelectedIndex = 1;
        }
        //butonları yuvarlak yapar.
        void YuvarlakKoseUygula(Button btn)
        {
            GraphicsPath yol = new GraphicsPath();
            int cap = 20;

            yol.AddArc(0, 0, cap, cap, 180, 90);
            yol.AddArc(btn.Width - cap, 0, cap, cap, 270, 90);
            yol.AddArc(btn.Width - cap, btn.Height - cap, cap, cap, 0, 90);
            yol.AddArc(0, btn.Height - cap, cap, cap, 90, 90);
            yol.CloseFigure();

            btn.Region = new Region(yol);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            renkOlumlu.Width = 0;
            renkEkKontrol.Width = 0;
            renkOlumsuz.Width = 0;

            YuvarlakKoseUygula(btnAnaEkran);
            YuvarlakKoseUygula(btnYeniBagis);
            YuvarlakKoseUygula(btnGecmis);
            YuvarlakKoseUygula(btnHakkinda);

        }
        

        private void btnAnaEkran_Click(object sender, EventArgs e)
        {
            tabSayfalar.SelectedIndex = 0;
        }

        private void btnGecmis_Click(object sender, EventArgs e)
        {
            tabSayfalar.SelectedIndex = 2;
        }

        private void tabYeniBagis_Click(object sender, EventArgs e)
        {

        }

        private void btnHakkinda_Click(object sender, EventArgs e)
        {
            tabSayfalar.SelectedIndex = 3;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Boş alanları kontrol eder
            if (bagisciTürü.Text == "" || gidaAdi.Text == "" ||
                gidaKategorisi.Text == "")
            {
                MessageBox.Show("Lütfen tüm bilgileri doldurunuz.");
                return;
            }

            // Girilen gıda miktarını alır
            double miktar = Convert.ToDouble(miktarKg.Value);

            // Miktarın sıfırdan büyük olmasını kontrol eder
            if (miktar <= 0)
            {
                MessageBox.Show("Miktar sıfırdan büyük olmalıdır.");
                return;
            }

            // Bugünün tarihini alır
            DateTime bugun = DateTime.Today;

            // Seçilen son tüketim tarihini alır
            DateTime sonTarih = sonTüketimTarihi.Value.Date;

            // Tüketime kalan gün sayısını hesaplar
            int kalanGun = (sonTarih - bugun).Days;

            // Tarihin geçip geçmediğini kontrol eder
            if (kalanGun < 0)
            {
                tüketimeKalanSüre.Text = "Tarihi geçmiş";
            }
            else
            {
                tüketimeKalanSüre.Text = kalanGun.ToString() + " gün";
            }

            // Gıda durumunun seçilip seçilmediğini kontrol eder
            if (ambalajlı.Checked == false && açıkÜrün.Checked == false)
            {
                MessageBox.Show("Lütfen gıda durumunu seçiniz.");
                return;
            }
            // Başlangıçta sonucu olumsuz ve kırmızı yapar
            labelSonuc.Text = "Ön İnceleme Olumsuz";
            tabloSonuc.BackColor = Color.LightCoral;

            // Son tüketim tarihini kontrol eder
            if (kalanGun < 0)
            {
                aciklama1.Text = "Son tüketim tarihi geçmiş.";
            }

            // Saklama koşullarını kontrol eder
            else if (uygunKoşul.Checked == false)
            {
                aciklama1.Text = "Uygun koşulda saklanmamış.";
            }

            // Ambalaj durumunu kontrol eder
            else if (ambalajHasarlı.Checked == true)
            {
                aciklama1.Text = "Ambalaj hasarlı.";
            }

            // Soğuk zinciri kontrol eder
            else if (soğukZincirGerekli.Checked == true &&
                     soğukZincirKorundu.Checked == false)
            {
                aciklama1.Text = "Soğuk zincir korunmamış.";
            }

            // Açık ürünlerde ek kontrol ister
            else if (açıkÜrün.Checked == true)
            {
                labelSonuc.Text = "Ek Kontrol Gerekli";
                aciklama1.Text = "Gıda açık ürün.";
                tabloSonuc.BackColor = Color.Khaki;
            }

            // Koşullar uygunsa sonucu olumlu yapar
            else
            {
                labelSonuc.Text = "Ön İnceleme Olumlu";
                aciklama1.Text = "İleri kontrole yönlendirilebilir.";
                tabloSonuc.BackColor = Color.FromArgb(181, 214, 157);
            }

            // Ön inceleme olumsuzsa kırmızı renk verir
            if (labelSonuc.Text == "Ön İnceleme Olumsuz")
            {
                label17.Text = "Bağışa Uygun Değil";
                label17.BackColor = Color.LightCoral;
            }

            // Süre azalmışsa veya ek kontrol gerekiyorsa sarı renk verir
            else if (kalanGun <= 3 || labelSonuc.Text == "Ek Kontrol Gerekli")
            {
                label17.Text = "Öncelikli Kontrol";
                label17.BackColor = Color.Khaki;
            }

            // Diğer durumlarda yeşil renk verir
            else
            {
                label17.Text = "Normal İşlem";
                label17.BackColor = Color.FromArgb(181, 214, 157);
            }
        }

        private void miktarKg_ValueChanged(object sender, EventArgs e)
        {

        }

        private void aciklama1_Click(object sender, EventArgs e)
        {

        }

        private void bagısıKaydet_Click(object sender, EventArgs e)
        {
            // Gıdayı güncel bilgilerle değerlendirir
            labelSonuc.Text = "Sonuç Bekleniyor...";
            button1_Click(sender, e);

            // Değerlendirme yapılmadıysa kayıt oluşturmaz
            if (labelSonuc.Text == "Sonuç Bekleniyor...")
            {
                return;
            }

            // Yeni kayıt oluşturur
            ListViewItem kayit = new ListViewItem();

            // Sadece durum işaretinin rengini değiştirir
            kayit.UseItemStyleForSubItems = false;

            // Olumlu sonuçlarda yeşil tik ekler
            if (labelSonuc.Text == "Ön İnceleme Olumlu")
            {
                kayit.Text = "✓";
                kayit.ForeColor = Color.Green;
            }

            // Olumsuz sonuçlarda kırmızı çarpı ekler
            else if (labelSonuc.Text == "Ön İnceleme Olumsuz")
            {
                kayit.Text = "✗";
                kayit.ForeColor = Color.Red;
            }

            // Ek kontrol gerekiyorsa ünlem ekler
            else
            {
                kayit.Text = "!";
                kayit.ForeColor = Color.Goldenrod;
            }

            // Gıda bilgilerini sütunlara ekler
            kayit.SubItems.Add(bagisciTürü.Text);
            kayit.SubItems.Add(gidaAdi.Text);
            kayit.SubItems.Add(miktarKg.Value.ToString());
            kayit.SubItems.Add(aciklama1.Text);

            // Kaydı işlem geçmişine ekler
            bagısveİslemGecmisi.Items.Add(kayit);

            // Her işlemde toplam kayıt sayısını artırır
            kayitSayisi = kayitSayisi + 1;

            // Olumlu sonuçlarda bağış sayısını ve miktarını artırır
            if (labelSonuc.Text == "Ön İnceleme Olumlu")
            {
                bagis = bagis + 1;
                toplamKg = toplamKg + Convert.ToDouble(miktarKg.Value);
            }

            // Güncel değerleri ana ekrana yazdırır
            bagısSayısı.Text = bagis.ToString();
            bagıslananGıda.Text = toplamKg.ToString() + " KG";
            toplamKayıt.Text = kayitSayisi.ToString();

            // Ek kontrol gereken işlemlerin sayısını artırır
            if (labelSonuc.Text == "Ek Kontrol Gerekli")
            {
                ekKontrol = ekKontrol + 1;
            }

            // Olumsuz işlemlerin sayısını artırır
            else if (labelSonuc.Text == "Ön İnceleme Olumsuz")
            {
                olumsuz = olumsuz + 1;
            }

            // İşlem sayılarını ana ekrana yazdırır
            olumluSayisi.Text = bagis.ToString();
            ekKontrolSayisi.Text = ekKontrol.ToString();
            olumsuzSayisi.Text = olumsuz.ToString();

            renkOlumlu.BringToFront();
            renkEkKontrol.BringToFront();
            renkOlumsuz.BringToFront();

            renkOlumlu.Width = zeminOlumlu.Width * bagis / kayitSayisi;
            renkEkKontrol.Width = zeminEkKontrol.Width * ekKontrol / kayitSayisi;
            renkOlumsuz.Width = zeminOlumsuz.Width * olumsuz / kayitSayisi;

            // Bilgilendirme mesajı verir
            MessageBox.Show("İşlem kaydedildi.");

        }

        private void Bagisveİslem_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Bağışçı ve gıda kategorisi seçimlerini temizler
            bagisciTürü.SelectedIndex = -1;
            gidaKategorisi.SelectedIndex = -1;

            // Gıda adını ve miktarını sıfırlar
            gidaAdi.Text = "";
            miktarKg.Value = 0;

            // Tarihi bugünün tarihine getirir
            sonTüketimTarihi.Value = DateTime.Today;

            // RadioButton seçimlerini kaldırır
            ambalajlı.Checked = false;
            açıkÜrün.Checked = false;

            // CheckBox seçimlerini kaldırır
            uygunKoşul.Checked = false;
            ambalajHasarlı.Checked = false;
            soğukZincirGerekli.Checked = false;
            soğukZincirKorundu.Checked = false;

            // Değerlendirme sonucunu sıfırlar
            labelSonuc.Text = "Sonuç Bekleniyor...";
            aciklama1.Text = "";
            tabloSonuc.BackColor = Color.FromArgb(181, 214, 157);

            // Kalan süreyi ve yönlendirmeyi sıfırlar
            tüketimeKalanSüre.Text = "-- gün";
            label17.Text = "Bekleniyor...";
            label17.BackColor = Color.Khaki;
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void bagısveİslemGecmisi_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            // Sütun başlığının arka planını yeşil yapar
            e.Graphics.FillRectangle(Brushes.Green, e.Bounds);

            // Sütun başlığındaki yazıyı beyaz yapar
            e.Graphics.DrawString(e.Header.Text, Font,
                                  Brushes.White, e.Bounds);
        }

        private void bagısveİslemGecmisi_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            // Kayıtların normal şekilde çizilmesini sağlar
            e.DrawDefault = true;
        }

        private void bagısveİslemGecmisi_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            // Sütunlardaki bilgileri normal şekilde gösterir
            e.DrawDefault = true;
        }
    }
}
