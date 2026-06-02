# UML Sınıf Diyagramı — Kafe Sipariş Otomasyonu

```mermaid
classDiagram
    direction TB

    %% ── MODEL SINIFLARI ──────────────────────────────────

    class Category {
        +int Category_Id [PK]
        +string Category_Name
        +ICollection~Product~ Products
    }

    class Product {
        +int Product_Id [PK]
        +string Product_Name
        +decimal Product_Price
        +int Category_Id [FK]
        +Category Category
        +ICollection~Order~ Orders
        +ToString() string
    }

    class Customer {
        +int Customer_Id [PK]
        +string Customer_Name
        +string Customer_Surname
        +string Customer_Phone
        +ICollection~Order~ Orders
        +ToString() string
    }

    class Order {
        +int Order_Id [PK]
        +int Customer_Id [FK]
        +int Product_Id [FK]
        +DateTime Order_Date
        +int Order_Quantity
        +Customer Customer
        +Product Product
    }

    %% ── VERİTABANI KATMANI ───────────────────────────────

    class CafeDbContext {
        +DbSet~Customer~ Customers
        +DbSet~Category~ Categories
        +DbSet~Product~ Products
        +DbSet~Order~ Orders
        +CafeDbContext()
        #OnModelCreating(DbModelBuilder) void
    }

    %% ── FORM SINIFLARI ───────────────────────────────────

    class MainForm {
        -CafeDbContext _db
        -int _selectedCustomerId
        +MainForm()
        -MainForm_Load() void
        -MusterileriListele() void
        -btn_listele_Click() void
        -btn_ekle_Click() void
        -btn_guncelle_Click() void
        -btn_sil_Click() void
        -btn_enCokSiparis_Click() void
        -btn_enCokSatilanUrun_Click() void
        -btn_gunlukKazanc_Click() void
        -btn_kategoriSatis_Click() void
        -btn_siparisForm_Click() void
        -FormTemizle() void
        -AlanlariDogrula() bool
    }

    class OrderForm {
        -CafeDbContext _db
        -int _selectedOrderId
        +OrderForm()
        -OrderForm_Load() void
        -MusterileriYukle() void
        -UrunleriYukle() void
        -SiparisleriListele() void
        -btn_orderEkle_Click() void
        -btn_orderListele_Click() void
        -btn_orderSil_Click() void
        -btn_geriDon_Click() void
    }

    %% ── İLİŞKİLER ────────────────────────────────────────

    Category "1" --> "0..*" Product      : içerir
    Customer  "1" --> "0..*" Order       : verir
    Product   "1" --> "0..*" Order       : içerir

    CafeDbContext --> Customer            : DbSet
    CafeDbContext --> Category            : DbSet
    CafeDbContext --> Product             : DbSet
    CafeDbContext --> Order               : DbSet

    MainForm  --> CafeDbContext           : kullanır
    MainForm  --> OrderForm               : açar
    OrderForm --> CafeDbContext           : kullanır
```

---

## Tablo İlişkileri (ER)

```
┌──────────────┐         ┌──────────────┐         ┌──────────────┐
│  Categories  │ 1     N │   Products   │ 1     N │    Orders    │
│──────────────│─────────│──────────────│─────────│──────────────│
│ Category_Id  │◄────────│ Category_Id  │◄────────│ Product_Id   │
│ Category_Name│         │ Product_Id   │         │ Order_Id     │
└──────────────┘         │ Product_Name │         │ Customer_Id  │
                         │ Product_Price│         │ Order_Date   │
                         └──────────────┘         │ Order_Qty    │
                                                   └──────┬───────┘
┌──────────────┐                                          │
│  Customers   │ 1                                      N │
│──────────────│◄─────────────────────────────────────────┘
│ Customer_Id  │
│ Customer_Name│
│ Customer_Surn│
│ Customer_Phone│
└──────────────┘
```

---

## DataAnnotations Özeti

| Model    | Alan              | Annotation                              |
|----------|-------------------|-----------------------------------------|
| Category | Category_Id       | `[Key]`, `[DatabaseGenerated(Identity)]` |
| Category | Category_Name     | `[Required]`, `[MaxLength(100)]`         |
| Customer | Customer_Id       | `[Key]`, `[DatabaseGenerated(Identity)]` |
| Customer | Customer_Name     | `[Required]`, `[MaxLength(100)]`         |
| Customer | Customer_Surname  | `[Required]`, `[MaxLength(100)]`         |
| Customer | Customer_Phone    | `[Required]`, `[MaxLength(20)]`          |
| Product  | Product_Id        | `[Key]`, `[DatabaseGenerated(Identity)]` |
| Product  | Product_Name      | `[Required]`, `[MaxLength(150)]`         |
| Product  | Product_Price     | `[Required]`, `[Column("decimal(10,2)")]`|
| Product  | Category_Id       | `[Required]`, `[ForeignKey("Category")]` |
| Order    | Order_Id          | `[Key]`, `[DatabaseGenerated(Identity)]` |
| Order    | Customer_Id       | `[Required]`, `[ForeignKey("Customer")]` |
| Order    | Product_Id        | `[Required]`, `[ForeignKey("Product")]`  |
| Order    | Order_Quantity    | `[Required]`, `[Range(1, int.MaxValue)]` |
