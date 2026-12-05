using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    public partial class SEPETİM : Form
    {
        public SEPETİM()
        {
            InitializeComponent();
        }
        private void SepetiGoster()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();

            foreach (SepetItem item in SepetYonetimi.Sepet)
            {
                if (item == null || item.Urun == null) continue;

                dataGridView1.Rows.Add(
                    item.Urun.UrunNo,
                    item.Urun.UrunAdi,
                    item.Urun.Fiyat,
                    item.Adet,
                    item.ToplamTutar
                );
            }
        }
        private void SEPETIM_Load(object sender, EventArgs e)
        {
            SepetiGoster();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (SepetYonetimi.Sepet.Count == 0)
            {
                MessageBox.Show("Sepet boş");
                return;
            }

            SepetIslem islem = new SiparisTamamlaIslem();
            islem.Calistir("");

            ODEME frm = new ODEME();
            frm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string seciliUrun = "";
            if (dataGridView1.CurrentRow != null)
            {
                seciliUrun = dataGridView1.CurrentRow.Cells[1].Value?.ToString() ?? "";
            }

            SepetIslem islem = new UrunSilIslem();
            islem.Calistir(seciliUrun);
            SepetiGoster();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SepetIslem islem = new SepetTemizleIslem();
            islem.Calistir("");
            SepetiGoster();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            URUNLER frm = new URUNLER();
            frm.Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SEPETİM_Load(object sender, EventArgs e)
        {
            SepetiGoster();
        }
    }
}

