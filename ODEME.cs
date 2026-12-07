

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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

        private void buttonsiparisitamamlaclick(object sender, EventArgs e)
        {
            if (SepetYonetimi.Sepet.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş! Lütfen önce ürün ekleyiniz.");
                return;
            }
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
                    textBoxkartnumara.Text.Length != 12 || !textBoxkartnumara.Text.All(char.IsDigit) ||
                    textBoxcvv.Text.Length != 3 || !textBoxcvv.Text.All(char.IsDigit) ||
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
            // Fiyat hesaplama

            decimal urunFiyati = 0;

            foreach (SepetItem item in SepetYonetimi.Sepet)
            {
                urunFiyati += item.ToplamTutar;
            }

            decimal kargoUcreti = kargo.Ucret;

            decimal toplamTutar = urunFiyati + kargoUcreti;
            // Mesajlar

            string odemeMesaji = odeme.OdemeYap(toplamTutar);

            string kargoMesaji = kargo.Gonder();
            string baglantiAdresi = @"Server=.\SQLEXPRESS;Database=TeknoMarketDB;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
                {
                    baglanti.Open();
                    // Sipariş öncesi stok kontrolü
                    foreach (SepetItem item in SepetYonetimi.Sepet)
                    {
                        if (item == null || item.Urun == null)
                            continue;

                        string stokSorgu = "SELECT StokDurumu FROM Urunler WHERE UrunNo = @UrunNo";

                        using (SqlCommand stokKontrolKomut = new SqlCommand(stokSorgu, baglanti))
                        {
                            stokKontrolKomut.Parameters.AddWithValue("@UrunNo", item.Urun.UrunNo);

                            object sonuc = stokKontrolKomut.ExecuteScalar();

                            if (sonuc == null || sonuc == DBNull.Value)
                            {
                                MessageBox.Show("Ürün stok bilgisi bulunamadı: " + item.Urun.UrunAdi);
                                return;
                            }

                            string stokDurumu = sonuc.ToString();

                            if (stokDurumu == "Stokta Yok")
                            {
                                MessageBox.Show(item.Urun.UrunAdi + " stokta bulunmamaktadır!");
                                return;
                            }

                            if (stokDurumu.StartsWith("Son "))
                            {
                                string sayi = stokDurumu.Replace("Son ", "").Replace(" Ürün", "");
                                int mevcutStok = Convert.ToInt32(sayi);

                                if (item.Adet > mevcutStok)
                                {
                                    MessageBox.Show(
                                        item.Urun.UrunAdi +
                                        " için yeterli stok bulunmamaktadır.\nMevcut stok: " +
                                        mevcutStok
                                    );
                                    return;
                                }
                            }
                        }
                    }

                    string siparisNo = "SIP-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    FATURA.SiparisNo = siparisNo;
                    string siparisSorgu = @"INSERT INTO Siparisler 
                                        (SiparisNo, MusteriAd, Telefon, Adres, OdemeYontemi, KargoFirmasi, AraToplam, KargoUcreti, GenelToplam, Tarih) 
                                        VALUES 
                                        (@SiparisNo, @MusteriAd, @Telefon, @Adres, @OdemeYontemi, @KargoFirmasi, @AraToplam, @KargoUcreti, @GenelToplam, @Tarih)";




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

                        komut.ExecuteNonQuery();
                    }

                    // Takip numarasını bir kez oluştur
                    string takipNo = "TRK-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    FATURA.TakipNo = takipNo;
                    FATURA.KargoFirmasi = comboBoxkargofirma.Text;

                    foreach (var urun in SepetYonetimi.Sepet)
                    {
                        // Sipariş detaylarını kaydet
                        string detaySorgu = @"INSERT INTO SiparisDetaylari
(SiparisNo, UrunNo, UrunAdi, BirimFiyat, Adet, Toplam)
VALUES
(@SiparisNo, @UrunNo, @UrunAdi, @BirimFiyat, @Adet, @Toplam)";

                        using (SqlCommand detayKomut = new SqlCommand(detaySorgu, baglanti))
                        {
                            detayKomut.Parameters.AddWithValue("@SiparisNo", siparisNo);
                            detayKomut.Parameters.AddWithValue("@UrunNo", urun.Urun.UrunNo);
                            detayKomut.Parameters.AddWithValue("@UrunAdi", urun.Urun.UrunAdi);
                            detayKomut.Parameters.AddWithValue("@BirimFiyat", urun.Urun.Fiyat);
                            detayKomut.Parameters.AddWithValue("@Adet", urun.Adet);
                            detayKomut.Parameters.AddWithValue("@Toplam", urun.Urun.Fiyat * urun.Adet);

                            detayKomut.ExecuteNonQuery();
                        }

                        // Ürün stok durumunu güncelle
                        string stokGuncelleSorgu = @"
UPDATE Urunler
SET StokDurumu = CASE
    WHEN StokDurumu = 'Son 5 Ürün' AND @Adet <= 5 THEN
        CASE WHEN 5 - @Adet = 0 THEN 'Stokta Yok'
        ELSE 'Son ' + CAST(5 - @Adet AS VARCHAR(2)) + ' Ürün' END

    WHEN StokDurumu = 'Son 4 Ürün' AND @Adet <= 4 THEN
        CASE WHEN 4 - @Adet = 0 THEN 'Stokta Yok'
        ELSE 'Son ' + CAST(4 - @Adet AS VARCHAR(2)) + ' Ürün' END

    WHEN StokDurumu = 'Son 3 Ürün' AND @Adet <= 3 THEN
        CASE WHEN 3 - @Adet = 0 THEN 'Stokta Yok'
        ELSE 'Son ' + CAST(3 - @Adet AS VARCHAR(2)) + ' Ürün' END

    WHEN StokDurumu = 'Son 2 Ürün' AND @Adet <= 2 THEN
        CASE WHEN 2 - @Adet = 0 THEN 'Stokta Yok'
        ELSE 'Son ' + CAST(2 - @Adet AS VARCHAR(2)) + ' Ürün' END

    WHEN StokDurumu = 'Son 1 Ürün' AND @Adet = 1 THEN 'Stokta Yok'

    ELSE StokDurumu
END
WHERE UrunNo = @UrunNo";

                        using (SqlCommand stokKomut = new SqlCommand(stokGuncelleSorgu, baglanti))
                        {
                            stokKomut.Parameters.AddWithValue("@UrunNo", urun.Urun.UrunNo);
                            stokKomut.Parameters.AddWithValue("@Adet", urun.Adet);
                            stokKomut.ExecuteNonQuery();
                        }
                    }

                    // KargoTakip kaydını bir kez oluştur
                    string kargoSorgu = @"INSERT INTO KargoTakip
(SiparisNo, TakipNo, KargoFirmasi, KargoDurumu, TahminiTeslimat)
VALUES
(@SiparisNo, @TakipNo, @KargoFirmasi, @KargoDurumu, @TahminiTeslimat)";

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
                    FATURA.FaturaNo = "";
                    FATURA faturasayfasi = new FATURA();
                    faturasayfasi.Show();
                    this.Hide();

                }


            }


            catch (Exception ex)
            {
                MessageBox.Show("Sipariş işlemi sırasında bir hata oluştu: " + ex.Message);
            }
        }


    }

}

    





           