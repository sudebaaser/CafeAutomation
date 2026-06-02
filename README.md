# ☕ Kafe Sipariş Otomasyonu

.NET Framework 4.8 + Windows Forms + Entity Framework 6 + MSSQL tabanlı tam işlevsel kafe yönetim sistemi.

---

## 📁 Proje Yapısı

```
CafeAutomation/
├── CafeAutomation.sln
└── CafeAutomation/
    ├── App.config                 ← ConnectionString (burayı düzenle)
    ├── Program.cs                 ← Giriş noktası
    ├── CafeAutomation.csproj
    ├── packages.config
    ├── Models/
    │   ├── Category.cs
    │   ├── Customer.cs
    │   ├── Product.cs
    │   └── Order.cs
    ├── Data/
    │   └── CafeDbContext.cs
    ├── Forms/
    │   ├── MainForm.cs / .Designer.cs
    │   └── OrderForm.cs / .Designer.cs
    └── SQL/
        ├── DatabaseSetup.sql      ← Önce bunu çalıştır!
        └── ClassDiagram.md        ← UML diyagramı
```

---

## 🚀 Kurulum Adımları

### 1. Veritabanı Oluştur
SQL Server Management Studio (SSMS) veya Azure Data Studio'yu aç ve
`SQL/DatabaseSetup.sql` dosyasını çalıştır.

Bu script:
- `CafeAutomationDB` veritabanını oluşturur
- 4 tabloyu oluşturur (FK ilişkileriyle)
- Örnek veri ekler (kategoriler, ürünler, müşteriler, siparişler)

### 2. Bağlantı Dizesini Ayarla
`App.config` dosyasını aç ve `Data Source` değerini kendi SQL Server örneğine göre düzenle:

```xml
<!-- LocalDB (varsayılan) -->
Data Source=(LocalDB)\MSSQLLocalDB

<!-- SQL Server Express -->
Data Source=.\SQLEXPRESS

<!-- Uzak sunucu -->
Data Source=SUNUCU_ADI_VEYA_IP
```

### 3. EntityFramework NuGet Paketini Yükle
Visual Studio'da **Package Manager Console**'u aç ve şunu çalıştır:

```
Install-Package EntityFramework -Version 6.4.4
```

Veya Solution'a sağ tıkla → **Manage NuGet Packages** → EntityFramework 6.x ara ve yükle.

### 4. Projeyi Derle ve Çalıştır
- `CafeAutomation.sln` dosyasını Visual Studio ile aç
- `F5` veya **Start** butonuna bas

---

## 🗃️ Veritabanı Tabloları

| Tablo | Açıklama | İlişki |
|-------|----------|--------|
| `Categories` | Ürün kategorileri | 1:N → Products |
| `Products` | Kafe ürünleri ve fiyatlar | N:1 → Categories, 1:N → Orders |
| `Customers` | Müşteri bilgileri | 1:N → Orders |
| `Orders` | Sipariş kayıtları | N:1 → Customers, N:1 → Products |

---

## 🖥️ Formlar

### Ana Form (MainForm)
| Bölüm | İşlev |
|-------|-------|
| Üst Panel | Uygulama başlığı, Sipariş Formuna geçiş butonu |
| Müşteri GroupBox | Ad/Soyad/Telefon giriş alanları |
| Listele Butonu | Tüm müşterileri DataGridView'e yükler |
| Ekle Butonu | Yeni müşteri ekler |
| Güncelle Butonu | Seçili müşteriyi günceller |
| Sil Butonu | Seçili müşteriyi ve siparişlerini siler |
| LINQ Raporları | 4 farklı analiz raporu |
| Alt DataGridView | Müşteri listesi |

### Sipariş Formu (OrderForm)
| Bölüm | İşlev |
|-------|--------|
| Müşteri ComboBox | Müşteri seçimi |
| Ürün ComboBox | Ürün seçimi (kategori + fiyat gösterir) |
| Miktar (NumericUpDown) | Sipariş miktarı |
| Tarih (DateTimePicker) | Sipariş tarihi |
| Sipariş Ekle | Yeni sipariş oluşturur |
| Listele | Tüm siparişleri JOIN ile gösterir |
| Seçili Sil | Seçilen siparişi siler |
| Toplam Ciro | Tüm siparişlerin toplam tutarı |

---

## 🔍 LINQ Sorguları

| # | Sorgu | Çıktı |
|---|-------|-------|
| 1 | En çok sipariş veren müşteri | MessageBox |
| 2 | En çok satılan ürün + ciro | MessageBox |
| 3 | Bugünkü toplam kazanç | MessageBox |
| 4 | Kategoriye göre satış miktarı | DataGridView |

---

## 🛠️ Teknolojiler

- **Dil:** C# (.NET Framework 4.8)
- **UI:** Windows Forms
- **ORM:** Entity Framework 6 (Database-First uyumlu)
- **DB:** Microsoft SQL Server
- **Sorgular:** LINQ to Entities

---

## ⚠️ Notlar

- Projeyi ilk açışta NuGet restore otomatik çalışabilir
- `packages.config` içinde EF 6.4.4 tanımlıdır
- SQL Server bağlantısı için `Integrated Security=True` (Windows Auth) kullanılır
- Farklı auth için App.config'te `User Id` ve `Password` ekleyin
