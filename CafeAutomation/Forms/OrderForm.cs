using System;
using System.Linq;
using System.Windows.Forms;
using CafeAutomation.Data;
using CafeAutomation.Models;

namespace CafeAutomation.Forms
{
    /// <summary>
    /// Sipariş Formu — Sipariş ekleme, listeleme ve silme işlemleri.
    /// Müşteri ve ürün ComboBox'larından seçim yapılır.
    /// </summary>
    public partial class OrderForm : Form
    {
        // ─── Veritabanı bağlamı ───────────────────────────────────
        private CafeDbContext _db;

        // ─── Seçili sipariş ID'si (silme için) ───────────────────
        private int _selectedOrderId = -1;

        // ─────────────────────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────────────────────
        public OrderForm()
        {
            InitializeComponent();
            _db = new CafeDbContext();
        }

        // ─────────────────────────────────────────────────────────
        // Form yüklendiğinde
        // ─────────────────────────────────────────────────────────
        private void OrderForm_Load(object sender, EventArgs e)
        {
            this.Text = "🛒 Kafe Sipariş Otomasyonu — Sipariş Yönetimi";

            // DataGridView ayarları
            dgv_orders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_orders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_orders.MultiSelect = false;
            dgv_orders.ReadOnly = true;
            dgv_orders.AllowUserToAddRows = false;

            // ComboBox'ları doldur
            MusterileriYukle();
            UrunleriYukle();
            SiparisleriListele();

            // Varsayılan tarih: bugün
            dtp_orderDate.Value = DateTime.Now;
            nud_quantity.Value = 1;
        }

        // ═════════════════════════════════════════════════════════
        // BÖLÜM 1 — VERİ YÜKLEME
        // ═════════════════════════════════════════════════════════

        /// <summary>
        /// Müşterileri combo_customer'a yükler.
        /// LINQ: Ada göre sıralı.
        /// </summary>
        private void MusterileriYukle()
        {
            try
            {
                var musteriler = _db.Customers
                    .OrderBy(c => c.Customer_Surname)
                    .ThenBy(c => c.Customer_Name)
                    .ToList();

                combo_customer.DataSource    = musteriler;
                combo_customer.DisplayMember = "Customer_Name"; // ToString() kullanmak için null bırakabilirsiniz
                combo_customer.ValueMember   = "Customer_Id";

                // Özel format için
                combo_customer.Format += (s, e) =>
                {
                    if (e.ListItem is Customer c)
                        e.Value = $"{c.Customer_Surname}, {c.Customer_Name}";
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteriler yüklenirken hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ürünleri combo_product'a yükler.
        /// LINQ: Kategoriye ve ürün adına göre sıralı.
        /// </summary>
        private void UrunleriYukle()
        {
            try
            {
                var urunler = _db.Products
                    .OrderBy(p => p.Category.Category_Name)
                    .ThenBy(p => p.Product_Name)
                    .ToList();

                combo_product.DataSource    = urunler;
                combo_product.DisplayMember = "Product_Name";
                combo_product.ValueMember   = "Product_Id";

                // Ürün adı + fiyat + kategori göster
                combo_product.Format += (s, e) =>
                {
                    if (e.ListItem is Product p)
                        e.Value = $"[{p.Category?.Category_Name}] {p.Product_Name} — {p.Product_Price:N2} ₺";
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ürünler yüklenirken hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════
        // BÖLÜM 2 — SİPARİŞ CRUD İŞLEMLERİ
        // ═════════════════════════════════════════════════════════

        /// <summary>
        /// Tüm siparişleri JOIN sorgusu ile listeler.
        /// LINQ: Tarihine göre azalan sıralı.
        /// </summary>
        private void SiparisleriListele()
        {
            try
            {
                // JOIN: Orders + Customers + Products
                var siparisler = _db.Orders
                    .OrderByDescending(o => o.Order_Date)
                    .Select(o => new
                    {
                        SiparisID     = o.Order_Id,
                        Musteri       = o.Customer.Customer_Name + " " + o.Customer.Customer_Surname,
                        Urun          = o.Product.Product_Name,
                        Kategori      = o.Product.Category.Category_Name,
                        BirimFiyat    = o.Product.Product_Price,
                        Miktar        = o.Order_Quantity,
                        Toplam        = o.Order_Quantity * o.Product.Product_Price,
                        Tarih         = o.Order_Date
                    })
                    .ToList();

                dgv_orders.DataSource = siparisler;

                // Sütun başlıklarını düzenle
                if (dgv_orders.Columns.Count > 0)
                {
                    dgv_orders.Columns["SiparisID"].Visible         = false;
                    dgv_orders.Columns["Musteri"].HeaderText         = "Müşteri";
                    dgv_orders.Columns["Urun"].HeaderText            = "Ürün";
                    dgv_orders.Columns["Kategori"].HeaderText        = "Kategori";
                    dgv_orders.Columns["BirimFiyat"].HeaderText      = "Birim Fiyat (₺)";
                    dgv_orders.Columns["Miktar"].HeaderText          = "Miktar";
                    dgv_orders.Columns["Toplam"].HeaderText          = "Toplam (₺)";
                    dgv_orders.Columns["Tarih"].HeaderText           = "Sipariş Tarihi";
                    dgv_orders.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dgv_orders.Columns["BirimFiyat"].DefaultCellStyle.Format = "N2";
                    dgv_orders.Columns["Toplam"].DefaultCellStyle.Format = "N2";
                }

                // Toplam ciro hesapla
                decimal toplamCiro = siparisler.Sum(s => s.Toplam);
                lbl_totalRevenue.Text = $"Toplam Ciro: {toplamCiro:N2} ₺  |  {siparisler.Count} Sipariş";

                lbl_orderStatus.Text = $"Toplam {siparisler.Count} sipariş listelendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Siparişler yüklenirken hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // Listele Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_orderListele_Click(object sender, EventArgs e)
        {
            SiparisleriListele();
        }

        // ─────────────────────────────────────────────────────────
        // Sipariş Ekle Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_orderEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Seçim kontrolü
                if (combo_customer.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir müşteri seçin.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (combo_product.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir ürün seçin.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var secilenMusteri = (Customer)combo_customer.SelectedItem;
                var secilenUrun    = (Product)combo_product.SelectedItem;
                int miktar         = (int)nud_quantity.Value;

                // Yeni sipariş oluştur
                var yeniSiparis = new Order
                {
                    Customer_Id    = secilenMusteri.Customer_Id,
                    Product_Id     = secilenUrun.Product_Id,
                    Order_Date     = dtp_orderDate.Value,
                    Order_Quantity = miktar
                };

                // Toplam tutarı hesapla (bilgi amaçlı)
                decimal toplam = secilenUrun.Product_Price * miktar;

                _db.Orders.Add(yeniSiparis);
                _db.SaveChanges();

                MessageBox.Show(
                    $"✅ Sipariş başarıyla eklendi!\n\n" +
                    $"Müşteri : {secilenMusteri.Customer_Name} {secilenMusteri.Customer_Surname}\n" +
                    $"Ürün    : {secilenUrun.Product_Name}\n" +
                    $"Miktar  : {miktar} adet\n" +
                    $"Toplam  : {toplam:N2} ₺",
                    "Sipariş Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sipariş eklenirken hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // Sipariş Sil Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_orderSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedOrderId == -1)
                {
                    MessageBox.Show("Lütfen silinecek siparişi listeden seçin.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Onay al
                var sonuc = MessageBox.Show(
                    "Seçilen siparişi silmek istediğinizden emin misiniz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (sonuc == DialogResult.No) return;

                // Siparişi bul ve sil
                var siparis = _db.Orders.Find(_selectedOrderId);
                if (siparis == null)
                {
                    MessageBox.Show("Sipariş bulunamadı.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _db.Orders.Remove(siparis);
                _db.SaveChanges();

                MessageBox.Show("✅ Sipariş başarıyla silindi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _selectedOrderId = -1;
                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme sırasında hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // DataGridView seçim değiştiğinde — sipariş ID al
        // ─────────────────────────────────────────────────────────
        private void dgv_orders_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgv_orders.SelectedRows.Count == 0) return;

                var row = dgv_orders.SelectedRows[0];
                _selectedOrderId = (int)row.Cells["SiparisID"].Value;
            }
            catch (Exception ex)
            {
                lbl_orderStatus.Text = $"Seçim hatası: {ex.Message}";
            }
        }

        // ═════════════════════════════════════════════════════════
        // BÖLÜM 3 — FORM ARAÇLARI
        // ═════════════════════════════════════════════════════════

        /// <summary>Ana forma dön butonu.</summary>
        private void btn_geriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OrderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _db?.Dispose();
        }
    }
}
