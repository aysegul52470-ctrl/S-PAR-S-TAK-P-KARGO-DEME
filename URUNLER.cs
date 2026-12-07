using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    public partial class URUNLER : Form
    {
        private List<Urun> tumUrunler = new List<Urun>();



        public URUNLER()
        {
            InitializeComponent();
        }



       


        private void URUNLER_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Tümü");
            comboBox1.Items.Add("Beyaz Eşya");
            comboBox1.Items.Add("Akıllı Cihaz");
            comboBox1.Items.Add("Aksesuar");
            comboBox1.SelectedIndex = 0;

            // Örnek ürün listesi (İleride veritabanı veya dosyadan çekebilirsin)
            tumUrunler = new List<Urun>();

            string baglantiAdresi = @"Server=.\SQLEXPRESS;Database=TeknoMarketDB;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
                {
                    baglanti.Open();
                    string sorgu = "SELECT UrunNo, Kategori, UrunAdi, Fiyat, StokDurumu FROM Urunler";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            tumUrunler.Add(new Urun
                            {
                                UrunNo = Convert.ToInt32(okuyucu["UrunNo"]),
                                Kategori = okuyucu["Kategori"].ToString(),
                                UrunAdi = okuyucu["UrunAdi"].ToString(),
                                Fiyat = Convert.ToDecimal(okuyucu["Fiyat"]),
                                StokDurumu = okuyucu["StokDurumu"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken bir hata oluştu: " + ex.Message);
                return;
            }
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoGenerateColumns = false;

            // Mevcut sütunları model özellikleriyle eşleştirme
            // Tasarımdaki sütun sırasına göre Index veya Name kullanabilirsin
            if (dataGridView1.Columns.Count >= 4)
            {
                dataGridView1.Columns[0].DataPropertyName = nameof(Urun.Kategori);
                dataGridView1.Columns[1].DataPropertyName = nameof(Urun.UrunAdi);
                dataGridView1.Columns[2].DataPropertyName = nameof(Urun.Fiyat);
                dataGridView1.Columns[3].DataPropertyName = nameof(Urun.StokDurumu);
            }

            ListeyiYenile(tumUrunler);
        }

        private void ListeyiYenile(List<Urun> liste)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = liste;
        }


        private void buttonurunara(object sender, EventArgs e)
        {
            string seciliKategori = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(seciliKategori) || seciliKategori == "Tümü")
            {
                ListeyiYenile(tumUrunler);
                return;
            }

            var filtrelenmis = tumUrunler
                .Where(u => u.Kategori.Equals(seciliKategori, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ListeyiYenile(filtrelenmis);
        }

        private void buttonsepeteekle(object sender, EventArgs e)
        {
            // Ürün seçilmiş mi kontrol et
            if (dataGridView1.CurrentRow?.DataBoundItem is not Urun seciliUrun)
            {
                MessageBox.Show("Lütfen önce sepete eklenecek bir ürün seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ürün stokta mı kontrol et
            if (seciliUrun.StokDurumu.Contains("Yok", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bu ürün şu an stokta bulunmuyor.", "Stok Bilgisi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Seçilen adet
            int adet = (int)nudAdet.Value;

            // Ürün daha önce sepete eklenmiş mi?
            var mevcutUrun = SepetYonetimi.Sepet.Find(
    x => x.Urun.UrunNo == seciliUrun.UrunNo
);


            int sepettekiAdet = mevcutUrun != null ? mevcutUrun.Adet : 0;

            // Stok miktarını kontrol et
            if (seciliUrun.StokDurumu.StartsWith("Son "))
            {
                string sayi = seciliUrun.StokDurumu
                    .Replace("Son ", "")
                    .Replace(" Ürün", "");

                int mevcutStok = Convert.ToInt32(sayi);

                if (sepettekiAdet + adet > mevcutStok)
                {
                    MessageBox.Show(
                        "Yeterli stok bulunmamaktadır.\nMevcut stok: " + mevcutStok,
                        "Stok Uyarısı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            // Sepete ekle
            SepetYonetimi.Ekle(seciliUrun, adet);

            MessageBox.Show(
                $"{seciliUrun.UrunAdi} ({adet} adet) sepete eklendi.",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

        }

        private void buttonsepetgoruntule(object sender, EventArgs e)
        {
            SEPETİM sepetFormu = new SEPETİM();
            sepetFormu.Show();
        }
    }
}

