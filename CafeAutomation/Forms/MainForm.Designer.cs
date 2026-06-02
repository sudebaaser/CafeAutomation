namespace CafeAutomation.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            
            this.pnl_header          = new System.Windows.Forms.Panel();
            this.lbl_title           = new System.Windows.Forms.Label();
            this.lbl_subtitle        = new System.Windows.Forms.Label();
            this.btn_siparisForm     = new System.Windows.Forms.Button();

            this.grp_customer        = new System.Windows.Forms.GroupBox();
            this.lbl_name            = new System.Windows.Forms.Label();
            this.txt_customerName    = new System.Windows.Forms.TextBox();
            this.lbl_surname         = new System.Windows.Forms.Label();
            this.txt_customerSurname = new System.Windows.Forms.TextBox();
            this.lbl_phone           = new System.Windows.Forms.Label();
            this.txt_phone           = new System.Windows.Forms.TextBox();
            this.btn_listele         = new System.Windows.Forms.Button();
            this.btn_ekle            = new System.Windows.Forms.Button();
            this.btn_guncelle        = new System.Windows.Forms.Button();
            this.btn_sil             = new System.Windows.Forms.Button();

            this.grp_report          = new System.Windows.Forms.GroupBox();
            this.btn_enCokSiparis    = new System.Windows.Forms.Button();
            this.btn_enCokSatilanUrun= new System.Windows.Forms.Button();
            this.btn_gunlukKazanc    = new System.Windows.Forms.Button();
            this.btn_kategoriSatis   = new System.Windows.Forms.Button();
            this.dgv_report          = new System.Windows.Forms.DataGridView();

            this.dgv_customers       = new System.Windows.Forms.DataGridView();
            this.lbl_status          = new System.Windows.Forms.Label();

            this.pnl_header.SuspendLayout();
            this.grp_customer.SuspendLayout();
            this.grp_report.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report)).BeginInit();
            this.SuspendLayout();

            this.pnl_header.BackColor = System.Drawing.Color.FromArgb(31, 31, 46);
            this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_header.Height = 80;
            this.pnl_header.Controls.Add(this.lbl_subtitle);
            this.pnl_header.Controls.Add(this.lbl_title);
            this.pnl_header.Controls.Add(this.btn_siparisForm);

            
            this.lbl_title.AutoSize = false;
            this.lbl_title.Text = "☕ Kafe Sipariş Otomasyonu";
            this.lbl_title.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_title.ForeColor = System.Drawing.Color.FromArgb(255, 210, 100);
            this.lbl_title.Location = new System.Drawing.Point(15, 10);
            this.lbl_title.Size = new System.Drawing.Size(420, 35);

          
            this.lbl_subtitle.AutoSize = false;
            this.lbl_subtitle.Text = "Müşteri Yönetimi & LINQ Raporları";
            this.lbl_subtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_subtitle.ForeColor = System.Drawing.Color.FromArgb(160, 160, 200);
            this.lbl_subtitle.Location = new System.Drawing.Point(17, 50);
            this.lbl_subtitle.Size = new System.Drawing.Size(300, 20);

           
            this.btn_siparisForm.Text = "🛒  Sipariş Yönetimi  →";
            this.btn_siparisForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_siparisForm.BackColor = System.Drawing.Color.FromArgb(255, 140, 60);
            this.btn_siparisForm.ForeColor = System.Drawing.Color.White;
            this.btn_siparisForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_siparisForm.FlatAppearance.BorderSize = 0;
            this.btn_siparisForm.Size = new System.Drawing.Size(200, 42);
            this.btn_siparisForm.Location = new System.Drawing.Point(1020, 18);
            this.btn_siparisForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_siparisForm.Click += new System.EventHandler(this.btn_siparisForm_Click);

            this.grp_customer.Text = "  Müşteri Bilgileri";
            this.grp_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grp_customer.ForeColor = System.Drawing.Color.FromArgb(60, 130, 200);
            this.grp_customer.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.grp_customer.Location = new System.Drawing.Point(10, 90);
            this.grp_customer.Size = new System.Drawing.Size(320, 220);
            this.grp_customer.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lbl_name, this.txt_customerName,
                this.lbl_surname, this.txt_customerSurname,
                this.lbl_phone, this.txt_phone,
                this.btn_listele, this.btn_ekle, this.btn_guncelle, this.btn_sil
            });

            this.lbl_name.Text = "Ad:";
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.lbl_name.Location = new System.Drawing.Point(12, 30);
            this.lbl_name.Size = new System.Drawing.Size(60, 20);

          
            this.txt_customerName.Location = new System.Drawing.Point(80, 28);
            this.txt_customerName.Size = new System.Drawing.Size(220, 22);
            this.txt_customerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_customerName.Name = "txt_customerName";

           
            this.lbl_surname.Text = "Soyad:";
            this.lbl_surname.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_surname.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.lbl_surname.Location = new System.Drawing.Point(12, 62);
            this.lbl_surname.Size = new System.Drawing.Size(60, 20);

           
            this.txt_customerSurname.Location = new System.Drawing.Point(80, 60);
            this.txt_customerSurname.Size = new System.Drawing.Size(220, 22);
            this.txt_customerSurname.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_customerSurname.Name = "txt_customerSurname";

           
            this.lbl_phone.Text = "Telefon:";
            this.lbl_phone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_phone.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.lbl_phone.Location = new System.Drawing.Point(12, 94);
            this.lbl_phone.Size = new System.Drawing.Size(60, 20);

           
            this.txt_phone.Location = new System.Drawing.Point(80, 92);
            this.txt_phone.Size = new System.Drawing.Size(220, 22);
            this.txt_phone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_phone.Name = "txt_phone";

          
            void StilButon(System.Windows.Forms.Button btn, string text, System.Drawing.Color renk, int x, int y)
            {
                btn.Text = text;
                btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                btn.BackColor = renk;
                btn.ForeColor = System.Drawing.Color.White;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Size = new System.Drawing.Size(130, 34);
                btn.Location = new System.Drawing.Point(x, y);
                btn.Cursor = System.Windows.Forms.Cursors.Hand;
            }

            StilButon(this.btn_listele, "🔄 Listele", System.Drawing.Color.FromArgb(70, 130, 180), 12, 135);
            this.btn_listele.Name = "btn_listele";
            this.btn_listele.Click += new System.EventHandler(this.btn_listele_Click);

            StilButon(this.btn_ekle, "➕ Ekle", System.Drawing.Color.FromArgb(50, 160, 100), 155, 135);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);

            StilButon(this.btn_guncelle, "✏️ Güncelle", System.Drawing.Color.FromArgb(200, 140, 40), 12, 175);
            this.btn_guncelle.Name = "btn_guncelle";
            this.btn_guncelle.Click += new System.EventHandler(this.btn_guncelle_Click);

            StilButon(this.btn_sil, "🗑️ Sil", System.Drawing.Color.FromArgb(190, 60, 60), 155, 175);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);

           
            this.grp_report.Text = "  📊 LINQ Raporları";
            this.grp_report.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grp_report.ForeColor = System.Drawing.Color.FromArgb(100, 60, 180);
            this.grp_report.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.grp_report.Location = new System.Drawing.Point(340, 90);
            this.grp_report.Size = new System.Drawing.Size(890, 220);
            this.grp_report.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btn_enCokSiparis, this.btn_enCokSatilanUrun,
                this.btn_gunlukKazanc, this.btn_kategoriSatis,
                this.dgv_report
            });

            StilButon(this.btn_enCokSiparis, "🏆 En Çok Sipariş", System.Drawing.Color.FromArgb(80, 80, 180), 10, 28);
            this.btn_enCokSiparis.Name = "btn_enCokSiparis";
            this.btn_enCokSiparis.Click += new System.EventHandler(this.btn_enCokSiparis_Click);

            StilButon(this.btn_enCokSatilanUrun, "🥇 En Çok Ürün", System.Drawing.Color.FromArgb(150, 80, 160), 150, 28);
            this.btn_enCokSatilanUrun.Name = "btn_enCokSatilanUrun";
            this.btn_enCokSatilanUrun.Click += new System.EventHandler(this.btn_enCokSatilanUrun_Click);

            StilButon(this.btn_gunlukKazanc, "📅 Günlük Kazanç", System.Drawing.Color.FromArgb(30, 150, 130), 290, 28);
            this.btn_gunlukKazanc.Name = "btn_gunlukKazanc";
            this.btn_gunlukKazanc.Click += new System.EventHandler(this.btn_gunlukKazanc_Click);

            StilButon(this.btn_kategoriSatis, "📂 Kategoriye Göre", System.Drawing.Color.FromArgb(180, 100, 30), 430, 28);
            this.btn_kategoriSatis.Name = "btn_kategoriSatis";
            this.btn_kategoriSatis.Click += new System.EventHandler(this.btn_kategoriSatis_Click);

         
            this.dgv_report.Location = new System.Drawing.Point(10, 72);
            this.dgv_report.Size = new System.Drawing.Size(865, 135);
            this.dgv_report.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgv_report.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_report.RowHeadersVisible = false;
            this.dgv_report.ReadOnly = true;
            this.dgv_report.AllowUserToAddRows = false;
            this.dgv_report.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_report.Name = "dgv_report";

           
            this.dgv_customers.Location = new System.Drawing.Point(10, 322);
            this.dgv_customers.Size = new System.Drawing.Size(1220, 350);
            this.dgv_customers.Name = "dgv_customers";
            this.dgv_customers.BackgroundColor = System.Drawing.Color.White;
            this.dgv_customers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_customers.RowHeadersVisible = false;
            this.dgv_customers.AllowUserToAddRows = false;
            this.dgv_customers.ReadOnly = true;
            this.dgv_customers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_customers.MultiSelect = false;
            this.dgv_customers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_customers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgv_customers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 31, 46);
            this.dgv_customers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_customers.EnableHeadersVisualStyles = false;
            this.dgv_customers.SelectionChanged += new System.EventHandler(this.dgv_customers_SelectionChanged);

           
            this.lbl_status.Text = "Hazır.";
            this.lbl_status.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lbl_status.ForeColor = System.Drawing.Color.FromArgb(100, 100, 130);
            this.lbl_status.Location = new System.Drawing.Point(10, 682);
            this.lbl_status.Size = new System.Drawing.Size(600, 20);
            this.lbl_status.Name = "lbl_status";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 237, 245);
            this.ClientSize = new System.Drawing.Size(1240, 710);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1240, 750);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "☕ Kafe Sipariş Otomasyonu";
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnl_header,
                this.grp_customer,
                this.grp_report,
                this.dgv_customers,
                this.lbl_status
            });

            this.pnl_header.ResumeLayout(false);
            this.grp_customer.ResumeLayout(false);
            this.grp_report.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

     
        private System.Windows.Forms.Panel pnl_header;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_subtitle;
        private System.Windows.Forms.Button btn_siparisForm;

        private System.Windows.Forms.GroupBox grp_customer;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.TextBox txt_customerName;
        private System.Windows.Forms.Label lbl_surname;
        private System.Windows.Forms.TextBox txt_customerSurname;
        private System.Windows.Forms.Label lbl_phone;
        private System.Windows.Forms.TextBox txt_phone;
        private System.Windows.Forms.Button btn_listele;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.Button btn_guncelle;
        private System.Windows.Forms.Button btn_sil;

        private System.Windows.Forms.GroupBox grp_report;
        private System.Windows.Forms.Button btn_enCokSiparis;
        private System.Windows.Forms.Button btn_enCokSatilanUrun;
        private System.Windows.Forms.Button btn_gunlukKazanc;
        private System.Windows.Forms.Button btn_kategoriSatis;
        private System.Windows.Forms.DataGridView dgv_report;

        private System.Windows.Forms.DataGridView dgv_customers;
        private System.Windows.Forms.Label lbl_status;
    }
}
