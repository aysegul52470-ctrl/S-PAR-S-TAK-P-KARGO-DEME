namespace SIPARIS_TAKIP_KARGO_ODEME
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void ÜRÜNLER_Click(object sender, EventArgs e)
        {
            URUNLER frmurun = new URUNLER();
            frmurun.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SEPETİM frmSepetim = new SEPETİM();
            frmSepetim.Show();
        }

        private void buttonodeme_Click(object sender, EventArgs e)
        {
            ODEME frmodeme = new ODEME();
            frmodeme.Show();
        }

        private void buttonsıparıslerım_Click(object sender, EventArgs e)
        {
            FATURA frmfatura = new FATURA();
            frmfatura.Show();
        }

        private void buttonkargotakıp_Click(object sender, EventArgs e)
        {
            KARGO_TAKİP frmkargo = new KARGO_TAKİP();
            frmkargo.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
