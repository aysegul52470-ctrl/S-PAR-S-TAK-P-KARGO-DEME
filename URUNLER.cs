using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SEPETİM sepetFormu = new SEPETİM();
            sepetFormu.Show();

            
        }
        

        private void button1_Click(object sender, EventArgs e)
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

        private void UrunleriListele(string kategori)
        {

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

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                baglanti.Open();
                string sorgu = "SELECT Kategori, UrunAdi, Fiyat, StokDurumu FROM Urunler";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        tumUrunler.Add(new Urun
                        {
                            Kategori = okuyucu["Kategori"].ToString(),
                            UrunAdi = okuyucu["UrunAdi"].ToString(),
                            Fiyat = Convert.ToDecimal(okuyucu["Fiyat"]),
                            StokDurumu = okuyucu["StokDurumu"].ToString()
                        });
                    }
                }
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
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not Urun seciliUrun)
            {
                MessageBox.Show("Lütfen önce sepete eklenecek bir ürün seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliUrun.StokDurumu.Contains("Yok", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bu ürün şu an stokta bulunmuyor.", "Stok Bilgisi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SepetYonetimi.Ekle(seciliUrun);
            MessageBox.Show($"{seciliUrun.UrunAdi} sepete eklendi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
