namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    partial class ODEME
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            textBoxadres = new TextBox();
            textBoxtelefon = new TextBox();
            textBoxisimsoyisim = new TextBox();
            labeladres = new Label();
            labeltelefon = new Label();
            labelisimsoyisim = new Label();
            comboBoxkargofirma = new ComboBox();
            labelkargofirmasi = new Label();
            buttonsiparisitamamla = new Button();
            comboBoxyil = new ComboBox();
            comboBoxay = new ComboBox();
            textBoxcvv = new TextBox();
            textBoxkartnumara = new TextBox();
            textBoxkartisim = new TextBox();
            labelcvv = new Label();
            labelsonkullanmatarihi = new Label();
            labelkartnumara = new Label();
            labelkartisim = new Label();
            labelodemeyontemi = new Label();
            comboBoxodemeyontemi = new ComboBox();
            label1 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(comboBoxyil);
            panel1.Controls.Add(comboBoxay);
            panel1.Controls.Add(textBoxcvv);
            panel1.Controls.Add(textBoxkartnumara);
            panel1.Controls.Add(textBoxkartisim);
            panel1.Controls.Add(labelcvv);
            panel1.Controls.Add(labelsonkullanmatarihi);
            panel1.Controls.Add(labelkartnumara);
            panel1.Controls.Add(labelkartisim);
            panel1.Controls.Add(labelodemeyontemi);
            panel1.Controls.Add(comboBoxodemeyontemi);
            panel1.Location = new Point(26, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(547, 712);
            panel1.TabIndex = 0;
            // 
            // textBoxadres
            // 
            textBoxadres.Location = new Point(30, 558);
            textBoxadres.Name = "textBoxadres";
            textBoxadres.Size = new Size(297, 27);
            textBoxadres.TabIndex = 19;
            // 
            // textBoxtelefon
            // 
            textBoxtelefon.Location = new Point(39, 431);
            textBoxtelefon.MaxLength = 11;
            textBoxtelefon.Name = "textBoxtelefon";
            textBoxtelefon.Size = new Size(297, 27);
            textBoxtelefon.TabIndex = 18;
            // 
            // textBoxisimsoyisim
            // 
            textBoxisimsoyisim.Location = new Point(39, 304);
            textBoxisimsoyisim.Name = "textBoxisimsoyisim";
            textBoxisimsoyisim.Size = new Size(297, 27);
            textBoxisimsoyisim.TabIndex = 17;
            // 
            // labeladres
            // 
            labeladres.AutoSize = true;
            labeladres.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labeladres.Location = new Point(39, 479);
            labeladres.Name = "labeladres";
            labeladres.Size = new Size(90, 38);
            labeladres.TabIndex = 16;
            labeladres.Text = "Adres";
            // 
            // labeltelefon
            // 
            labeltelefon.AutoSize = true;
            labeltelefon.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labeltelefon.Location = new Point(39, 357);
            labeltelefon.Name = "labeltelefon";
            labeltelefon.Size = new Size(109, 38);
            labeltelefon.TabIndex = 15;
            labeltelefon.Text = "Telefon";
            // 
            // labelisimsoyisim
            // 
            labelisimsoyisim.AutoSize = true;
            labelisimsoyisim.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelisimsoyisim.Location = new Point(39, 231);
            labelisimsoyisim.Name = "labelisimsoyisim";
            labelisimsoyisim.Size = new Size(174, 38);
            labelisimsoyisim.TabIndex = 14;
            labelisimsoyisim.Text = "İsim Soyisim";
            // 
            // comboBoxkargofirma
            // 
            comboBoxkargofirma.FormattingEnabled = true;
            comboBoxkargofirma.Items.AddRange(new object[] { "Aras Kargo", "DHL Kargo" });
            comboBoxkargofirma.Location = new Point(39, 150);
            comboBoxkargofirma.Name = "comboBoxkargofirma";
            comboBoxkargofirma.Size = new Size(243, 28);
            comboBoxkargofirma.TabIndex = 13;
            // 
            // labelkargofirmasi
            // 
            labelkargofirmasi.AutoSize = true;
            labelkargofirmasi.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelkargofirmasi.Location = new Point(30, 81);
            labelkargofirmasi.Name = "labelkargofirmasi";
            labelkargofirmasi.Size = new Size(285, 38);
            labelkargofirmasi.TabIndex = 12;
            labelkargofirmasi.Text = "Kargo Firması Seçiniz";
            // 
            // buttonsiparisitamamla
            // 
            buttonsiparisitamamla.BackColor = Color.FromArgb(16, 185, 129);
            buttonsiparisitamamla.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonsiparisitamamla.ForeColor = SystemColors.ButtonHighlight;
            buttonsiparisitamamla.Location = new Point(395, 740);
            buttonsiparisitamamla.Name = "buttonsiparisitamamla";
            buttonsiparisitamamla.Size = new Size(394, 56);
            buttonsiparisitamamla.TabIndex = 11;
            buttonsiparisitamamla.Text = "Siparişi Tamamla";
            buttonsiparisitamamla.UseVisualStyleBackColor = false;
            buttonsiparisitamamla.Click += button1_Click;
            // 
            // comboBoxyil
            // 
            comboBoxyil.FormattingEnabled = true;
            comboBoxyil.Location = new Point(238, 557);
            comboBoxyil.Name = "comboBoxyil";
            comboBoxyil.Size = new Size(151, 28);
            comboBoxyil.TabIndex = 10;
            // 
            // comboBoxay
            // 
            comboBoxay.FormattingEnabled = true;
            comboBoxay.Location = new Point(50, 557);
            comboBoxay.Name = "comboBoxay";
            comboBoxay.Size = new Size(151, 28);
            comboBoxay.TabIndex = 9;
            // 
            // textBoxcvv
            // 
            textBoxcvv.Location = new Point(50, 656);
            textBoxcvv.MaxLength = 3;
            textBoxcvv.Name = "textBoxcvv";
            textBoxcvv.Size = new Size(235, 27);
            textBoxcvv.TabIndex = 8;
            // 
            // textBoxkartnumara
            // 
            textBoxkartnumara.Location = new Point(50, 431);
            textBoxkartnumara.MaxLength = 12;
            textBoxkartnumara.Name = "textBoxkartnumara";
            textBoxkartnumara.Size = new Size(235, 27);
            textBoxkartnumara.TabIndex = 7;
            // 
            // textBoxkartisim
            // 
            textBoxkartisim.Location = new Point(50, 304);
            textBoxkartisim.Name = "textBoxkartisim";
            textBoxkartisim.Size = new Size(239, 27);
            textBoxkartisim.TabIndex = 6;
            textBoxkartisim.TextChanged += textkartisim_TextChanged;
            // 
            // labelcvv
            // 
            labelcvv.AutoSize = true;
            labelcvv.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelcvv.Location = new Point(50, 603);
            labelcvv.Name = "labelcvv";
            labelcvv.Size = new Size(70, 38);
            labelcvv.TabIndex = 5;
            labelcvv.Text = "CVV";
            // 
            // labelsonkullanmatarihi
            // 
            labelsonkullanmatarihi.AutoSize = true;
            labelsonkullanmatarihi.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelsonkullanmatarihi.Location = new Point(50, 479);
            labelsonkullanmatarihi.Name = "labelsonkullanmatarihi";
            labelsonkullanmatarihi.Size = new Size(266, 38);
            labelsonkullanmatarihi.TabIndex = 4;
            labelsonkullanmatarihi.Text = "Son Kullanma Tarihi";
            // 
            // labelkartnumara
            // 
            labelkartnumara.AutoSize = true;
            labelkartnumara.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelkartnumara.Location = new Point(50, 357);
            labelkartnumara.Name = "labelkartnumara";
            labelkartnumara.Size = new Size(199, 38);
            labelkartnumara.TabIndex = 3;
            labelkartnumara.Text = "Kart Numarası";
            // 
            // labelkartisim
            // 
            labelkartisim.AutoSize = true;
            labelkartisim.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelkartisim.Location = new Point(50, 236);
            labelkartisim.Name = "labelkartisim";
            labelkartisim.Size = new Size(235, 33);
            labelkartisim.TabIndex = 2;
            labelkartisim.Text = "Kart Üzerindeki İsim";
            // 
            // labelodemeyontemi
            // 
            labelodemeyontemi.AutoSize = true;
            labelodemeyontemi.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelodemeyontemi.Location = new Point(50, 91);
            labelodemeyontemi.Name = "labelodemeyontemi";
            labelodemeyontemi.Size = new Size(316, 38);
            labelodemeyontemi.TabIndex = 1;
            labelodemeyontemi.Text = "Ödeme Yöntemi Seçiniz";
            // 
            // comboBoxodemeyontemi
            // 
            comboBoxodemeyontemi.FormattingEnabled = true;
            comboBoxodemeyontemi.Items.AddRange(new object[] { "Kartla Ödeme", "Kapıda ödeme" });
            comboBoxodemeyontemi.Location = new Point(50, 161);
            comboBoxodemeyontemi.Name = "comboBoxodemeyontemi";
            comboBoxodemeyontemi.Size = new Size(242, 28);
            comboBoxodemeyontemi.TabIndex = 0;
            comboBoxodemeyontemi.SelectedIndexChanged += comboBoxodemeyontemi_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MidnightBlue;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(16, 12);
            label1.Name = "label1";
            label1.Size = new Size(212, 38);
            label1.TabIndex = 11;
            label1.Text = "Ödeme Bilgileri";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(labelkargofirmasi);
            panel2.Controls.Add(comboBoxkargofirma);
            panel2.Controls.Add(textBoxadres);
            panel2.Controls.Add(labeladres);
            panel2.Controls.Add(labelisimsoyisim);
            panel2.Controls.Add(textBoxisimsoyisim);
            panel2.Controls.Add(labeltelefon);
            panel2.Controls.Add(textBoxtelefon);
            panel2.Location = new Point(660, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(555, 712);
            panel2.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.MidnightBlue;
            label2.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(18, 12);
            label2.Name = "label2";
            label2.Size = new Size(222, 38);
            label2.TabIndex = 20;
            label2.Text = "Teslimat Bilgileri";
            // 
            // ODEME
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1535, 829);
            Controls.Add(panel2);
            Controls.Add(buttonsiparisitamamla);
            Controls.Add(panel1);
            Name = "ODEME";
            Text = "ÖDEME";
            Load += ODEME_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox comboBoxodemeyontemi;
        private Label labelodemeyontemi;
        private Label labelcvv;
        private Label labelsonkullanmatarihi;
        private Label labelkartnumara;
        private Label labelkartisim;
        private TextBox textBoxkartnumara;
        private TextBox textBoxkartisim;
        private Button buttonsiparisitamamla;
        private ComboBox comboBoxyil;
        private ComboBox comboBoxay;
        private TextBox textBoxcvv;
        private ComboBox comboBoxkargofirma;
        private Label labelkargofirmasi;
        private Label labeladres;
        private Label labeltelefon;
        private Label labelisimsoyisim;
        private TextBox textBoxtelefon;
        private TextBox textBoxisimsoyisim;
        private TextBox textBoxadres;
        private Label label1;
        private Panel panel2;
        private Label label2;
    }
}