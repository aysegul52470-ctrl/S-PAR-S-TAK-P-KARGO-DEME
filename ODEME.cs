

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
//using static SİPARİS_TAKİP_KARGO_ÖDEME.KrediKartiOdeme;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Data.SqlClient;

namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    public partial class ODEME : Form
    {
        public static string MusteriAd = "";
        public static string MusteriTel = "";
        public static string MusteriAdres = "";
        public static decimal SecilenKargoUcreti = 0;
        public ODEME()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Müşteri bilgileri kontrolü

            if (textBoxisimsoyisim.Text == "" ||
                textBoxtelefon.Text == "" ||
                textBoxadres.Text == "")
            {
                MessageBox.Show("Lütfen müşteri bilgilerini doldurunuz.");
                return;
            }

            // Telefon kontrolü

            if (!Regex.IsMatch(textBoxtelefon.Text, @"^\d{11}$"))
            {
                MessageBox.Show("Telefon numarası 11 rakam olmalıdır.");
                return;
            }

            // Ödeme ve kargo seçimi

            if (comboBoxodemeyontemi.SelectedIndex == -1 ||
                comboBoxkargofirma.SelectedIndex == -1)
            {
                MessageBox.Show("Ödeme ve kargo yöntemi seçiniz.");
                return;
            }





            // Ödeme nesnesi

            OdemeYontemi odeme;

            if (comboBoxodemeyontemi.Text == "Kartla Ödeme")
            {
                if (textBoxkartisim.Text.Trim() == "" ||
                    !Regex.IsMatch(textBoxkartnumara.Text, @"^\d{12}$") ||
                    !Regex.IsMatch(textBoxcvv.Text, @"^\d{3}$") ||
                    comboBoxay.SelectedIndex == -1 ||
                    comboBoxyil.SelectedIndex == -1)
                {
                    MessageBox.Show("Kart bilgileri eksik veya hatalı girildi!");
                    return;
                }

                odeme = new KartlaOdeme();
            }
            else
            {
                odeme = new KapidaOdeme();
            }

            // Kargo nesnesi

            GonderiSureci kargo;

            if (comboBoxkargofirma.Text == "Aras Kargo")
            {
                kargo = new ArasKargo();
            }
            else
            {
                kargo = new DHLKargo();
            }

            // Fiyat hesaplama

            decimal urunFiyati = 15000;

            decimal kargoUcreti = kargo.Ucret;

            decimal toplamTutar = urunFiyati + kargoUcreti;

            // Mesajlar

            string odemeMesaji = odeme.OdemeYap(toplamTutar);

            string kargoMesaji = kargo.Gonder();
            string baglantiAdresi = @"Server=.\SQLEXPRESS;Database=TeknoMarketDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                baglanti.Open();

                string siparisNo = "SIP-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                string siparisSorgu = @"INSERT INTO Siparisler 
                                        (SiparisNo, MusteriAd, Telefon, Adres, OdemeYontemi, KargoFirmasi, AraToplam, KargoUcreti, GenelToplam, Tarih) 
                                        VALUES 
                                        (@SiparisNo, @MusteriAd, @Telefon, @Adres, @OdemeYontemi, @KargoFirmasi, @AraToplam, @KargoUcreti, @GenelToplam, @Tarih);
                                        SELECT SCOPE_IDENTITY();";

                int yeniSiparisId = 0;

                using (SqlCommand komut = new SqlCommand(siparisSorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@SiparisNo", siparisNo);
                    komut.Parameters.AddWithValue("@MusteriAd", textBoxisimsoyisim.Text);
                    komut.Parameters.AddWithValue("@Telefon", textBoxtelefon.Text);
                    komut.Parameters.AddWithValue("@Adres", textBoxadres.Text);
                    komut.Parameters.AddWithValue("@OdemeYontemi", comboBoxodemeyontemi.Text);
                    komut.Parameters.AddWithValue("@KargoFirmasi", comboBoxkargofirma.Text);
                    komut.Parameters.AddWithValue("@AraToplam", urunFiyati);
                    komut.Parameters.AddWithValue("@KargoUcreti", kargoUcreti);
                    komut.Parameters.AddWithValue("@GenelToplam", toplamTutar);
                    komut.Parameters.AddWithValue("@Tarih", DateTime.Now);

                    yeniSiparisId = Convert.ToInt32(komut.ExecuteScalar());
                }


                foreach (var urun in SepetYonetimi.Sepet)
                {
                    string detaySorgu = @"INSERT INTO SiparisDetaylari (SiparisNo, UrunNo, UrunAdi, BirimFiyat, Adet, Toplam) 
                                          VALUES (@SiparisNo, (SELECT TOP 1 UrunNo FROM Urunler WHERE UrunAdi = @UrunAdi), @UrunAdi, @BirimFiyat, @Adet, @Toplam)";

                    using (SqlCommand detayKomut = new SqlCommand(detaySorgu, baglanti))
                    {
                        detayKomut.Parameters.AddWithValue("@SiparisNo", siparisNo);
                        detayKomut.Parameters.AddWithValue("@UrunAdi", urun.Urun.UrunAdi);
                        detayKomut.Parameters.AddWithValue("@BirimFiyat", urun.Urun.Fiyat);
                        detayKomut.Parameters.AddWithValue("@Adet", urun.Adet);
                        detayKomut.Parameters.AddWithValue("@Toplam", urun.Urun.Fiyat * urun.Adet);
                        detayKomut.ExecuteNonQuery();
                    }
                    // Ürün stoğunu güncelle (Son X Ürün -> 1 düşür)
                    string stokGuncelleSorgu = @"
    UPDATE Urunler 
    SET StokDurumu = CASE 
        WHEN StokDurumu = 'Son 5 Ürün' THEN 'Son 4 Ürün'
        WHEN StokDurumu = 'Son 4 Ürün' THEN 'Son 3 Ürün'
        WHEN StokDurumu = 'Son 3 Ürün' THEN 'Son 2 Ürün'
        WHEN StokDurumu = 'Son 2 Ürün' THEN 'Son 1 Ürün'
        WHEN StokDurumu = 'Son 1 Ürün' THEN 'Stokta Yok'
        ELSE StokDurumu 
    END
    WHERE UrunAdi = @UrunAdi";

                    using (SqlCommand stokKomut = new SqlCommand(stokGuncelleSorgu, baglanti))
                    {
                        stokKomut.Parameters.AddWithValue("@UrunAdi", urun.Urun.UrunAdi);
                        stokKomut.ExecuteNonQuery();
                    }
                    // KargoTakip tablosuna ilk kaydı ekle
                    string takipNo = "TRK-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    string kargoSorgu = @"INSERT INTO KargoTakip (SiparisNo, TakipNo, KargoFirmasi, KargoDurumu, TahminiTeslimat) 
                                      VALUES (@SiparisNo, @TakipNo, @KargoFirmasi, @KargoDurumu, @TahminiTeslimat)";

                    using (SqlCommand kargoKomut = new SqlCommand(kargoSorgu, baglanti))
                    {
                        kargoKomut.Parameters.AddWithValue("@SiparisNo", siparisNo);
                        kargoKomut.Parameters.AddWithValue("@TakipNo", takipNo);
                        kargoKomut.Parameters.AddWithValue("@KargoFirmasi", comboBoxkargofirma.Text);
                        kargoKomut.Parameters.AddWithValue("@KargoDurumu", "Sipariş Alındı");
                        kargoKomut.Parameters.AddWithValue("@TahminiTeslimat", DateTime.Now.AddDays(3));
                        kargoKomut.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                "Sayın " + textBoxisimsoyisim.Text +
                "\n\nÜrününüz kargoya verildi!" +
                "\n\nKargo Firması: " + comboBoxkargofirma.Text +
                "\n" + kargoMesaji +
                "\n\nÜrün Fiyatı: " + urunFiyati + " TL" +
                "\nKargo Ücreti: " + kargoUcreti + " TL" +
                "\nToplam Tutar: " + toplamTutar + " TL" +
                "\n\nÖdeme Yöntemi: " + comboBoxodemeyontemi.Text +
                "\n" + odemeMesaji,
                "Sipariş Tamamlandı"
            );
                    MusteriAd = textBoxisimsoyisim.Text;
                    MusteriTel = textBoxtelefon.Text;
                    MusteriAdres = textBoxadres.Text;
                    SecilenKargoUcreti = kargoUcreti;

                    FATURA faturasayfasi = new FATURA();
                    faturasayfasi.Show();
                    this.Hide();
                }

            }
        }

        private void textkartisim_TextChanged(object sender, EventArgs e)
        {

        }

        private void ODEME_Load(object sender, EventArgs e)
        {




            for (int i = 1; i <= 12; i++)
            {
                comboBoxay.Items.Add(i.ToString("00"));
            }

            for (int i = DateTime.Now.Year; i <= DateTime.Now.Year + 10; i++)
            {
                comboBoxyil.Items.Add(i.ToString());
            }

            KartAc();
        }


        private void KartKapat()
        {
            textBoxkartisim.Enabled = false;
            textBoxkartnumara.Enabled = false;
            textBoxcvv.Enabled = false;

            comboBoxay.Enabled = false;
            comboBoxyil.Enabled = false;
        }
        private void KartAc()
        {
            textBoxkartisim.Enabled = true;
            textBoxkartnumara.Enabled = true;
            textBoxcvv.Enabled = true;

            comboBoxay.Enabled = true;
            comboBoxyil.Enabled = true;
        }

        private void comboBoxodemeyontemi_SelectedIndexChanged(object sender, EventArgs e)
        {

            {
                bool kartSecili = (comboBoxodemeyontemi.SelectedItem?.ToString() ?? comboBoxodemeyontemi.Text).Trim() == "Kartla Ödeme";

                textBoxkartisim.Enabled = kartSecili;
                textBoxkartnumara.Enabled = kartSecili;
                textBoxcvv.Enabled = kartSecili;
                comboBoxay.Enabled = kartSecili;
                comboBoxyil.Enabled = kartSecili;

                if (!kartSecili)
                {
                    textBoxkartisim.Clear();
                    textBoxkartnumara.Clear();
                    textBoxcvv.Clear();
                    comboBoxay.SelectedIndex = -1;
                    comboBoxyil.SelectedIndex = -1;
                }

            }
        }
    }
}
    





           