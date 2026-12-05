namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TEKNOMARKET = new Panel();
            label1 = new Label();
            buttonkargotakıp = new Button();
            buttonodeme = new Button();
            buttonfatura = new Button();
            buttonsepetım = new Button();
            buttonurunler = new Button();
            TEKNOMARKET.SuspendLayout();
            SuspendLayout();
            // 
            // TEKNOMARKET
            // 
            TEKNOMARKET.BackColor = Color.WhiteSmoke;
            TEKNOMARKET.Controls.Add(label1);
            TEKNOMARKET.Controls.Add(buttonkargotakıp);
            TEKNOMARKET.Controls.Add(buttonodeme);
            TEKNOMARKET.Controls.Add(buttonfatura);
            TEKNOMARKET.Controls.Add(buttonsepetım);
            TEKNOMARKET.Controls.Add(buttonurunler);
            TEKNOMARKET.Location = new Point(0, 2);
            TEKNOMARKET.Name = "TEKNOMARKET";
            TEKNOMARKET.Size = new Size(1002, 691);
            TEKNOMARKET.TabIndex = 0;
            TEKNOMARKET.Paint += TEKNOMARKET_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Historic", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(238, 31);
            label1.Name = "label1";
            label1.Size = new Size(467, 81);
            label1.TabIndex = 5;
            label1.Text = "TEKNO MARKET";
            // 
            // buttonkargotakıp
            // 
            buttonkargotakıp.BackColor = Color.FromArgb(245, 158, 11);
            buttonkargotakıp.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonkargotakıp.ForeColor = SystemColors.ButtonHighlight;
            buttonkargotakıp.Location = new Point(170, 504);
            buttonkargotakıp.Name = "buttonkargotakıp";
            buttonkargotakıp.Size = new Size(476, 69);
            buttonkargotakıp.TabIndex = 4;
            buttonkargotakıp.Text = "KARGO TAKİP";
            buttonkargotakıp.UseVisualStyleBackColor = false;
            buttonkargotakıp.Click += buttonkargotakıp_Click;
            // 
            // buttonodeme
            // 
            buttonodeme.BackColor = Color.FromArgb(30, 41, 59);
            buttonodeme.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonodeme.ForeColor = SystemColors.ButtonHighlight;
            buttonodeme.Location = new Point(62, 358);
            buttonodeme.Name = "buttonodeme";
            buttonodeme.Size = new Size(331, 81);
            buttonodeme.TabIndex = 3;
            buttonodeme.Text = "ÖDEME";
            buttonodeme.UseVisualStyleBackColor = false;
            buttonodeme.Click += buttonodeme_Click;
            // 
            // buttonfatura
            // 
            buttonfatura.BackColor = Color.FromArgb(30, 41, 59);
            buttonfatura.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonfatura.ForeColor = SystemColors.ButtonHighlight;
            buttonfatura.Location = new Point(473, 358);
            buttonfatura.Name = "buttonfatura";
            buttonfatura.Size = new Size(331, 81);
            buttonfatura.TabIndex = 2;
            buttonfatura.Text = "FATURA";
            buttonfatura.UseVisualStyleBackColor = false;
            buttonfatura.Click += buttonsıparıslerım_Click;
            // 
            // buttonsepetım
            // 
            buttonsepetım.BackColor = Color.FromArgb(16, 185, 129);
            buttonsepetım.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonsepetım.ForeColor = SystemColors.ButtonHighlight;
            buttonsepetım.Location = new Point(473, 187);
            buttonsepetım.Name = "buttonsepetım";
            buttonsepetım.Size = new Size(333, 81);
            buttonsepetım.TabIndex = 1;
            buttonsepetım.Text = "SEPETİM";
            buttonsepetım.UseVisualStyleBackColor = false;
            buttonsepetım.Click += button2_Click;
            // 
            // buttonurunler
            // 
            buttonurunler.BackColor = Color.FromArgb(37, 99, 235);
            buttonurunler.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonurunler.ForeColor = SystemColors.ButtonHighlight;
            buttonurunler.Location = new Point(60, 187);
            buttonurunler.Name = "buttonurunler";
            buttonurunler.Size = new Size(331, 81);
            buttonurunler.TabIndex = 0;
            buttonurunler.Text = "ÜRÜNLER";
            buttonurunler.UseVisualStyleBackColor = false;
            buttonurunler.Click += ÜRÜNLER_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 691);
            Controls.Add(TEKNOMARKET);
            Name = "Form1";
            Text = "ANA SAYFA";
            Load += Form1_Load;
            TEKNOMARKET.ResumeLayout(false);
            TEKNOMARKET.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel TEKNOMARKET;
        private Button buttonsepetım;
        private Button buttonurunler;
        private Button buttonfatura;
        private Label label1;
        private Button buttonkargotakıp;
        private Button buttonodeme;
    }
}
