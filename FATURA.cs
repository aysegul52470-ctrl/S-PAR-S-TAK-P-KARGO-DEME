using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    public partial class FATURA : Form
    {
        public static string SiparisNo = "";
        public FATURA()
        {
            InitializeComponent();
        }


        public FATURA(string isim, string telefon, string adres, decimal araToplam, decimal kargoUcreti)
        {
            InitializeComponent();
            // 1. Fatura No ve Tarih
            Random rnd = new Random();
            labelfaturanogir.Text = "FTR-" + rnd.Next(100000, 999999).ToString();
            labeltarihgir.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            // 2. Müşteri Bilgileri
            labelisimsoyisimgir.Text = isim;
            labeltelefongir.Text = telefon;
            labeladresgir.Text = adres;

            // 3. Fatura Tutarı
            labelaratoplamgir.Text = araToplam.ToString("C2");
            labelkargoucretigir.Text = kargoUcreti.ToString("C2");
            labelgeneltoplamgir.Text = (araToplam + kargoUcreti).ToString("C2");

            // 4. Satın Alınan Ürünler Tablosu (SepetYonetimi.Sepet üzerinden)
            dataGridView1.Rows.Clear();
            foreach (SepetItem item in SepetYonetimi.Sepet)
            {
                if (item == null || item.Urun == null) continue;

                dataGridView1.Rows.Add(
                    item.Urun.UrunNo,
                    item.Urun.UrunAdi,
                    item.Urun.Fiyat.ToString("C2"),
                    item.Adet,
                    item.ToplamTutar.ToString("C2")
                );
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void FATURA_Load(object sender, EventArgs e)
        {

            // 1. Fatura No ve Tarih
            SiparisNo = "FTR-" + new Random().Next(100000, 999999);
            labelfaturanogir.Text = SiparisNo;
            // 2. Müşteri Bilgileri (ODEME.cs'den gelen)
            labelisimsoyisimgir.Text = ODEME.MusteriAd;
            labeltelefongir.Text = ODEME.MusteriTel;
            labeltarihgir.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            labeladresgir.Text = ODEME.MusteriAdres;

            // 3. Sepetteki Ürünleri Tabloya (dataGridView1) Doldur
            dataGridView1.Rows.Clear();
            decimal araToplam = 0;

            foreach (SepetItem item in SepetYonetimi.Sepet)
            {
                if (item == null || item.Urun == null) continue;

                dataGridView1.Rows.Add(
                    item.Urun.UrunNo,
                    item.Urun.UrunAdi,
                    item.Urun.Fiyat + " TL",
                    item.Adet,
                    item.ToplamTutar + " TL"
                );

                araToplam += item.ToplamTutar;
            }

            // 4. Fatura Tutarları
            decimal kargoUcreti = ODEME.SecilenKargoUcreti;
            decimal genelToplam = araToplam + kargoUcreti;

            labelaratoplamgir.Text = araToplam.ToString("N2") + " TL";
            labelkargoucretigir.Text = kargoUcreti.ToString("N2") + " TL";
            labelgeneltoplamgir.Text = genelToplam.ToString("N2") + " TL";
        }

        // Kargo Takip Sayfasına Geçiş Yap Butonu (Tekil metot)
        private void buttonkargo_Click(object sender, EventArgs e)
        {
            KARGO_TAKİP frm = new KARGO_TAKİP();
            frm.Show();
            this.Close();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
