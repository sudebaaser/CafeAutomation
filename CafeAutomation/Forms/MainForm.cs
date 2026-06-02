using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CafeAutomation.Data;
using CafeAutomation.Models;

namespace CafeAutomation.Forms
{
    /// <summary>
    /// Ana Form — Müşteri yönetimi ve LINQ raporları.
    /// İşlemler: Listele, Ekle, Güncelle, Sil.
    /// </summary>
    public partial class MainForm : Form
    {
        // ─── Veritabanı bağlamı ───────────────────────────────────
        private CafeDbContext _db;

        // ─── Seçili müşteri ID'si (güncelleme için) ──────────────
        private int _selectedCustomerId = -1;

        // ─────────────────────────────────────────────────────────
        // Constructor
        // ─────────────────────────────────────────────────────────
        public MainForm()
        {
            InitializeComponent();
            _db = new CafeDbContext();
        }

        // ─────────────────────────────────────────────────────────
        // Form yüklendiğinde
        // ─────────────────────────────────────────────────────────
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Pencere başlığını ayarla
            this.Text = "☕ Kafe Sipariş Otomasyonu — Müşteri Yönetimi";

            // DataGridView sütun modunu ayarla
            dgv_customers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_customers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_customers.MultiSelect = false;
            dgv_customers.ReadOnly = true;
            dgv_customers.AllowUserToAddRows = false;

            // Müşterileri yükle
            MusterileriListele();
        }

        // ═════════════════════════════════════════════════════════
        // BÖLÜM 1 — MÜŞTERİ CRUD İŞLEMLERİ
        // ═════════════════════════════════════════════════════════

        /// <summary>
        /// Tüm müşterileri veritabanından çekip DataGridView'e yükler.
        /// LINQ: OrderBy ile soyada göre sıralar.
        /// </summary>
        private void MusterileriListele()
        {
            try
            {
                // LINQ sorgusu: soyada göre sıralı müşteri listesi
                var musteriler = _db.Customers
                    .OrderBy(c => c.Customer_Surname)
                    .ThenBy(c => c.Customer_Name)
                    .Select(c => new
                    {
                        ID         = c.Customer_Id,
                        Ad         = c.Customer_Name,
                        Soyad      = c.Customer_Surname,
                        Telefon    = c.Customer_Phone,
                        SiparisSayisi = c.Orders.Count()
                    })
                    .ToList();

                dgv_customers.DataSource = musteriler;

                // Sütun başlıklarını Türkçeleştir
                if (dgv_customers.Columns.Count > 0)
                {
                    dgv_customers.Columns["ID"].Visible           = false; // ID gizli
                    dgv_customers.Columns["Ad"].HeaderText         = "Ad";
                    dgv_customers.Columns["Soyad"].HeaderText      = "Soyad";
                    dgv_customers.Columns["Telefon"].HeaderText    = "Telefon";
                    dgv_customers.Columns["SiparisSayisi"].HeaderText = "Sipariş Sayısı";
                }

                // Satır sayısını durum çubuğuna yaz
                lbl_status.Text = $"Toplam {musteriler.Count} müşteri listelendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteriler yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // Listele Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_listele_Click(object sender, EventArgs e)
        {
            MusterileriListele();
            FormTemizle();
        }

        // ─────────────────────────────────────────────────────────
        // Ekle Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                // Alan doğrulama
                if (!AlanlariDogrula()) return;

                // Yeni müşteri nesnesi oluştur
                var yeniMusteri = new Customer
                {
                    Customer_Name    = txt_customerName.Text.Trim(),
                    Customer_Surname = txt_customerSurname.Text.Trim(),
                    Customer_Phone   = txt_phone.Text.Trim()
                };

                // Veritabanına ekle ve kaydet
                _db.Customers.Add(yeniMusteri);
                _db.SaveChanges();

                MessageBox.Show(
                    $"✅ {yeniMusteri.Customer_Name} {yeniMusteri.Customer_Surname} başarıyla eklendi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Listeyi yenile ve formu temizle
                MusterileriListele();
                FormTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteri eklenirken hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // Güncelle Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            try
            {
                // Seçim kontrolü
                if (_selectedCustomerId == -1)
                {
                    MessageBox.Show("Lütfen güncellenecek müşteriyi listeden seçin.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Alan doğrulama
                if (!AlanlariDogrula()) return;

                // Müşteriyi bul
                var musteri = _db.Customers.Find(_selectedCustomerId);
                if (musteri == null)
                {
                    MessageBox.Show("Seçilen müşteri bulunamadı.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Güncelle
                musteri.Customer_Name    = txt_customerName.Text.Trim();
                musteri.Customer_Surname = txt_customerSurname.Text.Trim();
                musteri.Customer_Phone   = txt_phone.Text.Trim();

                _db.SaveChanges();

                MessageBox.Show("✅ Müşteri bilgileri başarıyla güncellendi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusterileriListele();
                FormTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme sırasında hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // Sil Butonu
        // ─────────────────────────────────────────────────────────
        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                // Seçim kontrolü
                if (_selectedCustomerId == -1)
                {
                    MessageBox.Show("Lütfen silinecek müşteriyi listeden seçin.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Onay al
                var sonuc = MessageBox.Show(
                    "Bu müşteriyi silmek istediğinizden emin misiniz?\nİlgili siparişler de silinecektir.",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (sonuc == DialogResult.No) return;

                // Müşteriyi ve ilgili siparişleri bul
                var musteri = _db.Customers.Find(_selectedCustomerId);
                if (musteri == null)
                {
                    MessageBox.Show("Müşteri bulunamadı.", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Önce ilgili siparişleri sil (FK kısıtlaması)
                var ilgiliSiparisler = _db.Orders
                    .Where(o => o.Customer_Id == _selectedCustomerId)
                    .ToList();

                _db.Orders.RemoveRange(ilgiliSiparisler);

                // Sonra müşteriyi sil
                _db.Customers.Remove(musteri);
                _db.SaveChanges();

                MessageBox.Show("✅ Müşteri ve ilgili siparişleri başarıyla silindi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusterileriListele();
                FormTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme sırasında hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────
        // DataGridView satır seçimi — alanları doldur
        // ─────────────────────────────────────────────────────────
        private void dgv_customers_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgv_customers.SelectedRows.Count == 0) return;

                var row = dgv_customers.SelectedRows[0];

                // Gizli ID sütunundan ID al
                _selectedCustomerId = (int)row.Cells["ID"].Value;

                // Alanları doldur
                txt_customerName.Text    = row.Cells["Ad"].Value?.ToString();
                txt_customerSurname.Text = row.Cells["Soyad"].Value?.ToString();
                txt_phone.Text           = row.Cells["Telefon"].Value?.ToString();
            }
            catch (Exception ex)
            {
                // Seçim hatası kritik değil, sadece logla
                lbl_status.Text = $"Seçim hatası: {ex.Message}";
            }
        }

        // ═════════════════════════════════════════════════════════
        // BÖLÜM 2 — LINQ RAPORLARI
        // ═════════════════════════════════════════════════════════

        /// <summary>
        /// LINQ Sorgusu 1: En çok sipariş veren müşteriyi bulur.
        /// </summary>
        private void btn_enCokSiparis_Click(object sender, EventArgs e)
        {
            try
            {
                // En çok sipariş veren müşteri (toplam adet bazında)
                var enCokSiparis = _db.Orders
                    .GroupBy(o => new { o.Customer_Id, o.Customer.Customer_Name, o.Customer.Customer_Surname })
                    .Select(g => new
                    {
                        Ad          = g.Key.Customer_Name,
                        Soyad       = g.Key.Customer_Surname,
                        ToplamAdet  = g.Sum(o => o.Order_Quantity),
                        SiparisSay  = g.Count()
                    })
                    .OrderByDescending(x => x.ToplamAdet)
                    .FirstOrDefault();

                if (enCokSiparis == null)
                {
                    MessageBox.Show("Henüz sipariş kaydı bulunmuyor.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    $"🏆 En Çok Sipariş Veren Müşteri\n\n" +
                    $"Ad Soyad : {enCokSiparis.Ad} {enCokSiparis.Soyad}\n" +
                    $"Toplam Adet : {enCokSiparis.ToplamAdet}\n" +
                    $"Sipariş Sayısı : {enCokSiparis.SiparisSay}",
                    "LINQ Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// LINQ Sorgusu 2: En çok satılan ürünü bulur.
        /// </summary>
        private void btn_enCokSatilanUrun_Click(object sender, EventArgs e)
        {
            try
            {
                var enCokSatilan = _db.Orders
                    .GroupBy(o => new { o.Product_Id, o.Product.Product_Name, o.Product.Product_Price })
                    .Select(g => new
                    {
                        Urun          = g.Key.Product_Name,
                        Fiyat         = g.Key.Product_Price,
                        ToplamAdet    = g.Sum(o => o.Order_Quantity),
                        ToplamCiro    = g.Sum(o => o.Order_Quantity * o.Product.Product_Price)
                    })
                    .OrderByDescending(x => x.ToplamAdet)
                    .FirstOrDefault();

                if (enCokSatilan == null)
                {
                    MessageBox.Show("Henüz sipariş kaydı bulunmuyor.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    $"🥇 En Çok Satılan Ürün\n\n" +
                    $"Ürün      : {enCokSatilan.Urun}\n" +
                    $"Fiyat     : {enCokSatilan.Fiyat:C2}\n" +
                    $"Satılan   : {enCokSatilan.ToplamAdet} adet\n" +
                    $"Ciro      : {enCokSatilan.ToplamCiro:C2}",
                    "LINQ Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// LINQ Sorgusu 3: Bugünkü toplam kazancı hesaplar.
        /// </summary>
        private void btn_gunlukKazanc_Click(object sender, EventArgs e)
        {
            try
            {
                var bugun = DateTime.Today;

                var gunlukRapor = _db.Orders
                    .Where(o => System.Data.Entity.DbFunctions.TruncateTime(o.Order_Date) == bugun)
                    .GroupBy(o => 1)
                    .Select(g => new
                    {
                        ToplamSiparis = g.Count(),
                        ToplamAdet    = g.Sum(o => o.Order_Quantity),
                        ToplamKazanc  = g.Sum(o => o.Order_Quantity * o.Product.Product_Price)
                    })
                    .FirstOrDefault();

                if (gunlukRapor == null || gunlukRapor.ToplamSiparis == 0)
                {
                    MessageBox.Show($"📅 {bugun:dd.MM.yyyy} tarihinde henüz sipariş alınmamış.",
                        "Günlük Rapor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    $"📅 Günlük Kazanç Raporu — {bugun:dd.MM.yyyy}\n\n" +
                    $"Toplam Sipariş : {gunlukRapor.ToplamSiparis}\n" +
                    $"Toplam Adet    : {gunlukRapor.ToplamAdet}\n" +
                    $"Toplam Kazanç  : {gunlukRapor.ToplamKazanc:C2}",
                    "LINQ Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// LINQ Sorgusu 4: Kategoriye göre satış miktarı.
        /// Sonuçlar DataGridView'de gösterilir.
        /// </summary>
        private void btn_kategoriSatis_Click(object sender, EventArgs e)
        {
            try
            {
                var kategoriRapor = _db.Orders
                    .GroupBy(o => new { o.Product.Category.Category_Name })
                    .Select(g => new
                    {
                        Kategori     = g.Key.Category_Name,
                        ToplamAdet   = g.Sum(o => o.Order_Quantity),
                        ToplamCiro   = g.Sum(o => o.Order_Quantity * o.Product.Product_Price),
                        SiparisSay   = g.Count()
                    })
                    .OrderByDescending(x => x.ToplamCiro)
                    .ToList();

                if (kategoriRapor.Count == 0)
                {
                    MessageBox.Show("Henüz sipariş kaydı bulunmuyor.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Rapor DataGridView'e yükle
                dgv_report.DataSource = kategoriRapor;
                dgv_report.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgv_report.Columns.Count > 0)
                {
                    dgv_report.Columns["Kategori"].HeaderText   = "Kategori";
                    dgv_report.Columns["ToplamAdet"].HeaderText = "Toplam Adet";
                    dgv_report.Columns["ToplamCiro"].HeaderText = "Ciro (₺)";
                    dgv_report.Columns["SiparisSay"].HeaderText = "Sipariş Sayısı";
                }

                lbl_status.Text = $"Kategori raporu oluşturuldu. ({kategoriRapor.Count} kategori)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════
        // BÖLÜM 3 — FORM GEÇİŞİ
        // ═════════════════════════════════════════════════════════

        /// <summary>Sipariş yönetimi formunu açar.</summary>
        private void btn_siparisForm_Click(object sender, EventArgs e)
        {
            var orderForm = new OrderForm();
            orderForm.ShowDialog();
        }

        // ═════════════════════════════════════════════════════════
        // YARDIMCI METODLAR
        // ═════════════════════════════════════════════════════════

        /// <summary>Formdaki alanları temizler, seçimi sıfırlar.</summary>
        private void FormTemizle()
        {
            txt_customerName.Text    = string.Empty;
            txt_customerSurname.Text = string.Empty;
            txt_phone.Text           = string.Empty;
            _selectedCustomerId      = -1;
            txt_customerName.Focus();
        }

        /// <summary>Zorunlu alanların dolu olup olmadığını kontrol eder.</summary>
        private bool AlanlariDogrula()
        {
            if (string.IsNullOrWhiteSpace(txt_customerName.Text))
            {
                MessageBox.Show("Lütfen müşteri adını girin.",
                    "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_customerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_customerSurname.Text))
            {
                MessageBox.Show("Lütfen müşteri soyadını girin.",
                    "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_customerSurname.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_phone.Text))
            {
                MessageBox.Show("Lütfen telefon numarasını girin.",
                    "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_phone.Focus();
                return false;
            }

            return true;
        }

        // ─────────────────────────────────────────────────────────
        // Form kapanırken DbContext'i dispose et
        // ─────────────────────────────────────────────────────────
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _db?.Dispose();
        }
    }
}
