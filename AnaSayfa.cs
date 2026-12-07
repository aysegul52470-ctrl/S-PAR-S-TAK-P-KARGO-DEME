namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void ÜRÜNLER_Click(object sender, EventArgs e)
        {
            URUNLER frm = new URUNLER();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SEPETİM frmSepetim = new SEPETİM();
            frmSepetim.Show();
        }

        private void buttonodeme_Click(object sender, EventArgs e)
        {
            ODEME frm= new ODEME();
            frm.Show();
        }

        private void buttonsıparıslerım_Click(object sender, EventArgs e)
        {
            FATURA ftr = new FATURA();
            ftr.Show();
        }

        private void buttonkargotakıp_Click(object sender, EventArgs e)
        {
            KARGO_TAKİP frm = new KARGO_TAKİP();
            frm.Show();
        }
    }
}
