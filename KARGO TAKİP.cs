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
    public partial class KARGO_TAKİP : Form
    {
        private GonderiSureci _kargo;
        private string _takipNo;
        private int _asama = 0;

        // Varsayılan constructor

        // Ödeme ekranından seçilen kargo firması ile açmak için constructor 
        public   KARGO_TAKİP()
        {
            InitializeComponent();
            _kargo = new ArasKargo();
            _takipNo = "TR" + new Random().Next(100000, 999999);
        }
        public KARGO_TAKİP(GonderiSureci secilenKargo, string takipNo)
        {
            InitializeComponent();
            _kargo = secilenKargo;
            _takipNo = takipNo;
        }

        private void KARGO_TAKİP_Load(object sender, EventArgs e)
        {
            // Kargo firma adını ve temel bilgileri yazdır
            labelkargofirmasigir.Text = _kargo is ArasKargo ? "Aras Kargo" : "DHL Kargo";
            labeltakipnumarasigir.Text = _takipNo;
            labeltahminiteslimattarihigir.Text = DateTime.Now.AddDays(3).ToString("dd.MM.yyyy");
            labelkargodurumu.Text = "Sipariş Hazırlanıyor";
            labelsiparisnogir.Text = FATURA.SiparisNo;
            progressBar1.Value = 25;
        }

        private void buttonkargosorgula_Click(object sender, EventArgs e)
        {
           
            // Polimorfizm: Seçilen kargo sınıfının Gonder() metodu çalışır
            string mesaj = _kargo.Gonder();

            if (_asama == 0)
            {
                labelkargodurumu.Text = "Kargoya Verildi";
                progressBar1.Value = 50;
                dataGridView1.Rows.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), "Çıkış Şubesi", mesaj);
                _asama++;
            }
            else if (_asama == 1)
            {
                labelkargodurumu.Text = "Transfer Merkezinde";
                progressBar1.Value = 75;
                dataGridView1.Rows.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), "Transfer Merkezi", "Kargo yola çıktı (Ücret: " + _kargo.Ucret + " TL)");
                _asama++;
            }
            else if (_asama == 2)
            {
                labelkargodurumu.Text = "Dağıtıma Çıktı";
                progressBar1.Value = 90;
                dataGridView1.Rows.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), "Dağıtım Şubesi", "Kurye dağıtıma çıkardı.");
                _asama++;
            }
            else
            {
                labelkargodurumu.Text = "Teslim Edildi";
                progressBar1.Value = 100;
                dataGridView1.Rows.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), "Teslimat", "Alıcıya teslim edildi.");
                MessageBox.Show("Kargonuz teslim edilmiştir.");
            }
        }
        

        private void buttonfaturagoruntule_Click(object sender, EventArgs e)
        {
            FATURA frm = new FATURA();
            frm.Show();
        }

        private void buttonanasayfadon_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Close(); this.Close();
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        // FATURA GÖRÜNTÜ
    }
}

