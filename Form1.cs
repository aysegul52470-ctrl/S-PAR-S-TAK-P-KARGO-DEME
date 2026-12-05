namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void TEKNOMARKET_Paint(object sender, PaintEventArgs e)
        {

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
            ODEME frm = new ODEME();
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
