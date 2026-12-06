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
        public static string FaturaNo = "";
        public static string TakipNo = "";
        public static string KargoFirmasi = "";
        public FATURA()
        {
            InitializeComponent();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void FATURA_Load(object sender, EventArgs e)
        {

            // 1. Fatura No ve Tarih
            if (string.IsNullOrEmpty(FaturaNo))
            {
                FaturaNo = "FTR-" + new Random().Next(100000, 999999);
            }
            labelfaturanogir.Text = FaturaNo;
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
    }
}
