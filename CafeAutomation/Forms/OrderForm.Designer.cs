namespace CafeAutomation.Forms
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            
            this.pnl_orderHeader    = new System.Windows.Forms.Panel();
            this.lbl_orderTitle     = new System.Windows.Forms.Label();
            this.lbl_orderSubtitle  = new System.Windows.Forms.Label();
            this.btn_geriDon        = new System.Windows.Forms.Button();

            this.grp_orderInput     = new System.Windows.Forms.GroupBox();
            this.lbl_customer       = new System.Windows.Forms.Label();
            this.combo_customer     = new System.Windows.Forms.ComboBox();
            this.lbl_product        = new System.Windows.Forms.Label();
            this.combo_product      = new System.Windows.Forms.ComboBox();
            this.lbl_quantity       = new System.Windows.Forms.Label();
            this.nud_quantity       = new System.Windows.Forms.NumericUpDown();
            this.lbl_date           = new System.Windows.Forms.Label();
            this.dtp_orderDate      = new System.Windows.Forms.DateTimePicker();
            this.btn_orderEkle      = new System.Windows.Forms.Button();
            this.btn_orderListele   = new System.Windows.Forms.Button();
            this.btn_orderSil       = new System.Windows.Forms.Button();

            this.dgv_orders         = new System.Windows.Forms.DataGridView();
            this.lbl_totalRevenue   = new System.Windows.Forms.Label();
            this.lbl_orderStatus    = new System.Windows.Forms.Label();

            this.pnl_orderHeader.SuspendLayout();
            this.grp_orderInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_orders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_quantity)).BeginInit();
            this.SuspendLayout();

            this.pnl_orderHeader.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.pnl_orderHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_orderHeader.Height = 80;
            this.pnl_orderHeader.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lbl_orderTitle, this.lbl_orderSubtitle, this.btn_geriDon });

            this.lbl_orderTitle.AutoSize = false;
            this.lbl_orderTitle.Text = "🛒 Sipariş Yönetimi";
            this.lbl_orderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_orderTitle.ForeColor = System.Drawing.Color.FromArgb(100, 220, 180);
            this.lbl_orderTitle.Location = new System.Drawing.Point(15, 10);
            this.lbl_orderTitle.Size = new System.Drawing.Size(380, 35);

            this.lbl_orderSubtitle.AutoSize = false;
            this.lbl_orderSubtitle.Text = "Sipariş Ekle / Listele / Sil";
            this.lbl_orderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_orderSubtitle.ForeColor = System.Drawing.Color.FromArgb(140, 160, 180);
            this.lbl_orderSubtitle.Location = new System.Drawing.Point(17, 50);
            this.lbl_orderSubtitle.Size = new System.Drawing.Size(300, 20);

            this.btn_geriDon.Text = "← Ana Menü";
            this.btn_geriDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_geriDon.BackColor = System.Drawing.Color.FromArgb(60, 80, 120);
            this.btn_geriDon.ForeColor = System.Drawing.Color.White;
            this.btn_geriDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_geriDon.FlatAppearance.BorderSize = 0;
            this.btn_geriDon.Size = new System.Drawing.Size(150, 42);
            this.btn_geriDon.Location = new System.Drawing.Point(1070, 18);
            this.btn_geriDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_geriDon.Click += new System.EventHandler(this.btn_geriDon_Click);

            this.grp_orderInput.Text = "  Yeni Sipariş";
            this.grp_orderInput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grp_orderInput.ForeColor = System.Drawing.Color.FromArgb(50, 180, 140);
            this.grp_orderInput.BackColor = System.Drawing.Color.FromArgb(240, 248, 245);
            this.grp_orderInput.Location = new System.Drawing.Point(10, 90);
            this.grp_orderInput.Size = new System.Drawing.Size(1220, 135);
            this.grp_orderInput.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lbl_customer, this.combo_customer,
                this.lbl_product, this.combo_product,
                this.lbl_quantity, this.nud_quantity,
                this.lbl_date, this.dtp_orderDate,
                this.btn_orderEkle, this.btn_orderListele, this.btn_orderSil
            });

          
            this.lbl_customer.Text = "Müşteri:";
            this.lbl_customer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_customer.ForeColor = System.Drawing.Color.FromArgb(50, 60, 80);
            this.lbl_customer.Location = new System.Drawing.Point(12, 33);
            this.lbl_customer.Size = new System.Drawing.Size(65, 20);

           
            this.combo_customer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_customer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.combo_customer.Location = new System.Drawing.Point(82, 30);
            this.combo_customer.Size = new System.Drawing.Size(220, 24);
            this.combo_customer.Name = "combo_customer";

            
            this.lbl_product.Text = "Ürün:";
            this.lbl_product.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_product.ForeColor = System.Drawing.Color.FromArgb(50, 60, 80);
            this.lbl_product.Location = new System.Drawing.Point(315, 33);
            this.lbl_product.Size = new System.Drawing.Size(50, 20);

          
            this.combo_product.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_product.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.combo_product.Location = new System.Drawing.Point(370, 30);
            this.combo_product.Size = new System.Drawing.Size(340, 24);
            this.combo_product.Name = "combo_product";

            this.lbl_quantity.Text = "Miktar:";
            this.lbl_quantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_quantity.ForeColor = System.Drawing.Color.FromArgb(50, 60, 80);
            this.lbl_quantity.Location = new System.Drawing.Point(725, 33);
            this.lbl_quantity.Size = new System.Drawing.Size(55, 20);

           
            this.nud_quantity.Location = new System.Drawing.Point(785, 30);
            this.nud_quantity.Size = new System.Drawing.Size(80, 24);
            this.nud_quantity.Minimum = 1;
            this.nud_quantity.Maximum = 999;
            this.nud_quantity.Value = 1;
            this.nud_quantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nud_quantity.Name = "nud_quantity";

           
            this.lbl_date.Text = "Tarih:";
            this.lbl_date.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_date.ForeColor = System.Drawing.Color.FromArgb(50, 60, 80);
            this.lbl_date.Location = new System.Drawing.Point(878, 33);
            this.lbl_date.Size = new System.Drawing.Size(45, 20);

           
            this.dtp_orderDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_orderDate.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtp_orderDate.ShowUpDown = false;
            this.dtp_orderDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtp_orderDate.Location = new System.Drawing.Point(928, 30);
            this.dtp_orderDate.Size = new System.Drawing.Size(165, 24);
            this.dtp_orderDate.Name = "dtp_orderDate";

           
            void StilButon(System.Windows.Forms.Button btn, string text, System.Drawing.Color renk, int x, int y)
            {
                btn.Text = text;
                btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                btn.BackColor = renk;
                btn.ForeColor = System.Drawing.Color.White;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Size = new System.Drawing.Size(140, 34);
                btn.Location = new System.Drawing.Point(x, y);
                btn.Cursor = System.Windows.Forms.Cursors.Hand;
            }

            StilButon(this.btn_orderEkle, "➕ Sipariş Ekle", System.Drawing.Color.FromArgb(40, 160, 100), 82, 80);
            this.btn_orderEkle.Name = "btn_orderEkle";
            this.btn_orderEkle.Click += new System.EventHandler(this.btn_orderEkle_Click);

            StilButon(this.btn_orderListele, "🔄 Listele", System.Drawing.Color.FromArgb(60, 100, 180), 235, 80);
            this.btn_orderListele.Name = "btn_orderListele";
            this.btn_orderListele.Click += new System.EventHandler(this.btn_orderListele_Click);

            StilButon(this.btn_orderSil, "🗑️ Seçili Sil", System.Drawing.Color.FromArgb(190, 60, 60), 388, 80);
            this.btn_orderSil.Name = "btn_orderSil";
            this.btn_orderSil.Click += new System.EventHandler(this.btn_orderSil_Click);

            
            this.dgv_orders.Location = new System.Drawing.Point(10, 240);
            this.dgv_orders.Size = new System.Drawing.Size(1220, 400);
            this.dgv_orders.Name = "dgv_orders";
            this.dgv_orders.BackgroundColor = System.Drawing.Color.White;
            this.dgv_orders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_orders.RowHeadersVisible = false;
            this.dgv_orders.AllowUserToAddRows = false;
            this.dgv_orders.ReadOnly = true;
            this.dgv_orders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_orders.MultiSelect = false;
            this.dgv_orders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_orders.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgv_orders.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.dgv_orders.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_orders.EnableHeadersVisualStyles = false;
            this.dgv_orders.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 250, 248);
            this.dgv_orders.SelectionChanged += new System.EventHandler(this.dgv_orders_SelectionChanged);

            
            this.lbl_totalRevenue.AutoSize = false;
            this.lbl_totalRevenue.Text = "Toplam Ciro: —";
            this.lbl_totalRevenue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_totalRevenue.ForeColor = System.Drawing.Color.FromArgb(40, 150, 100);
            this.lbl_totalRevenue.BackColor = System.Drawing.Color.FromArgb(225, 245, 235);
            this.lbl_totalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_totalRevenue.Location = new System.Drawing.Point(10, 235);
            this.lbl_totalRevenue.Size = new System.Drawing.Size(500, 30);
            this.lbl_totalRevenue.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lbl_totalRevenue.Name = "lbl_totalRevenue";

            this.lbl_orderStatus.Text = "Hazır.";
            this.lbl_orderStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lbl_orderStatus.ForeColor = System.Drawing.Color.FromArgb(100, 100, 130);
            this.lbl_orderStatus.Location = new System.Drawing.Point(10, 650);
            this.lbl_orderStatus.Size = new System.Drawing.Size(600, 20);
            this.lbl_orderStatus.Name = "lbl_orderStatus";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 245, 242);
            this.ClientSize = new System.Drawing.Size(1240, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1240, 720);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🛒 Sipariş Yönetimi";
            this.Name = "OrderForm";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OrderForm_FormClosing);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnl_orderHeader,
                this.grp_orderInput,
                this.lbl_totalRevenue,
                this.dgv_orders,
                this.lbl_orderStatus
            });

            this.pnl_orderHeader.ResumeLayout(false);
            this.grp_orderInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_orders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_quantity)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

       
        private System.Windows.Forms.Panel pnl_orderHeader;
        private System.Windows.Forms.Label lbl_orderTitle;
        private System.Windows.Forms.Label lbl_orderSubtitle;
        private System.Windows.Forms.Button btn_geriDon;

        private System.Windows.Forms.GroupBox grp_orderInput;
        private System.Windows.Forms.Label lbl_customer;
        private System.Windows.Forms.ComboBox combo_customer;
        private System.Windows.Forms.Label lbl_product;
        private System.Windows.Forms.ComboBox combo_product;
        private System.Windows.Forms.Label lbl_quantity;
        private System.Windows.Forms.NumericUpDown nud_quantity;
        private System.Windows.Forms.Label lbl_date;
        private System.Windows.Forms.DateTimePicker dtp_orderDate;
        private System.Windows.Forms.Button btn_orderEkle;
        private System.Windows.Forms.Button btn_orderListele;
        private System.Windows.Forms.Button btn_orderSil;

        private System.Windows.Forms.DataGridView dgv_orders;
        private System.Windows.Forms.Label lbl_totalRevenue;
        private System.Windows.Forms.Label lbl_orderStatus;
    }
}
