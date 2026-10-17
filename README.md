# 🛒 BeeMart - Integrated Point of Sale (POS) Web Application
> **.NET C# IT BOOTCAMP TEST 2026/2027**  
> *Sistem Kasir Terintegrasi Modern, Rapi, dan Mudah Dipahami (Separation of Concerns).*

---

## ⚡ Panduan Cepat 1-Klik (Quick Start)

Untuk kemudahan pengujian dan review tanpa repot membuka banyak terminal atau konfigurasi rumit:

### 1. Jalankan Aplikasi (1-Click Run)
Cukup **klik dua kali** file berikut di Windows Explorer, atau jalankan via terminal:
```cmd
run.cmd
```
*(Atau `.\run.ps1` jika menggunakan PowerShell)*

> 🌟 **Apa yang terjadi secara otomatis:**
> 1. Server **Backend API** aktif di: `http://localhost:5000` (menggunakan database SQLite bawaan tanpa setup eksternal).
> 2. WebClient **Frontend** aktif di: `http://localhost:5001`.
> 3. Browser default Anda otomatis terbuka ke halaman aplikasi!

Untuk mematikan semua layanan latar belakang:
```cmd
stop.cmd
```

---

### 2. Jalankan Pengujian Otomatis (1-Click Test)
Untuk memvalidasi seluruh 12 kriteria penerimaan teknis dalam sekejap:
```cmd
test.cmd
```
Hasil: `[PASS] RESULTS: 12 of 12 TESTS PASSED!`

---

## 🔑 Akun Default untuk Login

Semua akun di bawah ini telah di-hash dengan aman (PBKDF2 / SHA-256) dan siap langsung digunakan:

| Username | Password | Role (Pilihan Dropdown) | ID User | Hak Akses & Keterangan |
| :--- | :--- | :--- | :--- | :--- |
| **steven** | `password123` | **Kasir** | `76985` | Akun kasir utama untuk transaksi POS baru & melihat riwayat transaksi miliknya |
| **admin** | `password123` | **Admin** | `00001` | Akun administrator untuk melihat rekap riwayat transaksi **seluruh kasir** |
| **gabri** | `password123` | **Kasir** | `66859` | Kasir pendukung (data riwayat tanggal 2026-09-03) |
| **mona** | `password123` | **Kasir** | `55794` | Kasir pendukung (data riwayat tanggal 2026-09-03) |
| **felix** | `password123` | **Kasir** | `78886` | Kasir pendukung (data riwayat tanggal 2026-09-03) |
| **gobuta** | `password123` | **Kasir** | `55356` | Kasir pendukung (data riwayat tanggal 2026-09-03) |

---

## 🗺️ Arsitektur & Cara Kerja Sistem (Architecture Overview)

Proyek ini dibangun dengan prinsip **Separation of Concerns (SoC)** yang memisahkan Frontend dan Backend secara bersih:

```text
+-------------------------------------------------------------------------+
|                         FRONTEND (Web Client)                           |
|  - ASP.NET Core Razor Pages (.NET 8)                                    |
|  - 100% Custom Vanilla CSS (Strictly Zero Bootstrap)                    |
|  - URL: http://localhost:5001                                           |
+-------------------------------------------------------------------------+
                                   │
                   HTTP REST Calls (JSON API)
                                   │
                                   ▼
+-------------------------------------------------------------------------+
|                         BACKEND (RESTful API)                           |
|  - ASP.NET Core Web API (.NET 8) + Swagger UI                           |
|  - Entity Framework Core (EF Core)                                      |
|  - URL: http://localhost:5000 | Swagger: http://localhost:5000/swagger  |
+-------------------------------------------------------------------------+
                                   │
                    EF Core Database Provider
                                   │
                                   ▼
+-------------------------------------------------------------------------+
|                               DATABASE                                  |
|  - Default : SQLite (BeeMart.db - Siap pakai tanpa instalasi tambahan)   |
|  - Opsional: Microsoft SQL Server (Auto-switch bila server terdeteksi)  |
+-------------------------------------------------------------------------+
```

---

## 🔄 Alur Fitur Utama (Feature Flows)

### 1. Autentikasi Pengguna (Login & Register)
- **Halaman Login (`/Auth/Login`)**:
  - Pengguna memasukkan `Username`, `Password`, dan memilih `Role` (Kasir / Admin).
  - Backend memverifikasi hash PBKDF2 pada password dan mencocokkan peran pengguna.
  - Jika tidak cocok, menampilkan pesan error `"Invalid login"`.
- **Halaman Registrasi (`/Auth/Register`)**:
  - Semua field wajib diisi; mencocokkan `Password` dan `Re-Password`.
  - Backend memvalidasi keunikan username (jika sudah ada, menghasilkan `"username has already exists"`).
  - Menghasilkan 5-digit `IdUser` acak yang unik.

---

### 2. Transaksi Baru (New POS Transaction)
- **Jam Real-Time**: Jam lokal diperbarui setiap detik di header (`d/M/yyyy, HH.mm.ss | Kasir: <username>`).
- **Nomor Invoice Otomatis**:
  - Dihasilkan dengan format baku: `[5 digit IdUser][ddMMyy][3 digit running number]` (contoh: `76985040926001`).
  - Bersifat *read-only* pada bagian atas form transaksi.
- **Pencarian Barang**:
  - Ketik kata kunci (contoh: `Apel` atau `Susu`), lalu tekan tombol **Enter**.
  - Mengambil maksimal 10 data barang dari database yang sesuai.
- **Dialog Barang Terpilih & Validasi Stok**:
  - Menampilkan nama barang, harga satuan, dan sisa stok.
  - Pengguna memasukkan jumlah (Qty) dan menekan **"Masukkan ke Keranjang"**.
  - **Validasi Stok**: Jika `Qty > Sisa Stok`, sistem menampilkan pesan:
    > `"Jumlah barang yang dimasukkan melebihi sisa stok."`
- **Daftar Belanjaan (Keranjang)**:
  - Menghitung subtotal dengan rumus: `Harga * (1 - Diskon/100) * Qty`.
  - Menghitung grand total dalam format Rupiah (`Rp ...`).
- **Metode Pembayaran & Checkout**:
  - Pilihan metode pembayaran dimuat secara dinamis dari API (`Cash`, `Debit`, `Credit`).
  - Saat tombol **"Submit Transaksi"** diklik:
    1. Mengurangi stok barang secara konsisten di database.
    2. Menyimpan rincian transaksi (`TrTransaction` dan `TrTransactionDetail`).
    3. Menampilkan pesan sukses `"Transaksi berhasil disimpan!"`.
    4. Mengosongkan keranjang belanja.
    5. Menghasilkan nomor invoice baru untuk transaksi kasir berikutnya.

---

### 3. Riwayat Transaksi (History Transaction)
- **Filter Tanggal**: Pengguna wajib memilih tanggal transaksi sebelum melakukan pencarian data.
- **Otorisasi Berdasarkan Role**:
  - **Kasir**: Subtitle `"Pencarian Data Transaksi (Hanya Kasir: <username>)"` dan hanya menampilkan transaksinya sendiri.
  - **Admin**: Subtitle `"Pencarian Data Transaksi (Menampilkan Semua Kasir)"` dan dapat melihat rekap transaksi seluruh kasir.
- **Pengurutan (Sorting)**: Diurutkan secara **Ascending** berdasarkan Tanggal & Jam transaksi.
- **Paginasi (Pagination)**: Dibatasi maksimal **20 data per halaman** dengan tombol navigasi nomor halaman.

---

## 📂 Struktur Direktori Proyek (Project Structure)

```text
BeeMart-Abimanyu/
├── BeeMart.sln                         # Solusi Visual Studio (Backend & Frontend)
├── BeeMart.pdf                         # Dokumen Spesifikasi Ujian (.NET Bootcamp)
├── QUERY CREATE TABLE N INSERT DATA.sql# Skrip DDL & DML SQL Server
├── run.cmd / run.ps1                   # Skrip 1-Klik Menjalankan Backend + Frontend
├── test.cmd                            # Skrip 1-Klik Menjalankan 12 Automated Tests
├── stop.cmd                            # Skrip 1-Klik Menghentikan Layanan
├── .gitignore                          # Pengabaian file bin, obj, dan cache lokal
├── README.md                           # Dokumentasi lengkap proyek
│
├── Backend/                            # RESTful API (.NET 8)
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Login & Register (Hash Password & Validasi)
│   │   ├── PaymentMethodsController.cs # API Master Metode Pembayaran (Cash, Debit, Credit)
│   │   ├── ProductsController.cs       # API Pencarian Produk (Maks 10 item)
│   │   └── TransactionsController.cs   # API Invoice, Checkout, & Riwayat (Pagination)
│   ├── Data/
│   │   ├── BeeMartDbContext.cs         # Entity Framework Core DbContext
│   │   └── DataSeeder.cs               # Seeder data awal & fallback pencarian SQL
│   ├── Models/
│   │   ├── DTOs.cs                     # Request & Response Data Transfer Objects
│   │   └── Entities.cs                 # Entitas MsUser, MsProduct, LtPaymentMethod, TrTransaction
│   ├── Services/
│   │   └── PasswordHasher.cs           # Hashing PBKDF2 / SHA-256 yang aman
│   ├── BeeMart.db                      # Database SQLite bawaan (siap pakai)
│   ├── Program.cs                      # Inisialisasi API, CORS, Swagger, dan DB Provider
│   └── VerificationTests.cs            # Otomasi pengujian 12 kriteria penerimaan
│
└── Frontend/                           # WebClient Razor Pages (.NET 8)
    ├── Pages/
    │   ├── Auth/
    │   │   ├── Login.cshtml (.cs)      # Halaman & Handler Login Pengguna
    │   │   ├── Register.cshtml (.cs)   # Halaman & Handler Registrasi Akun
    │   │   └── Logout.cshtml.cs        # Handler Pembersihan Sesi Pengguna
    │   ├── Transaction/
    │   │   └── History.cshtml (.cs)    # Halaman Riwayat Transaksi & Filter Tanggal
    │   ├── Index.cshtml (.cs)          # Halaman Utama POS (Cari, Keranjang, Checkout)
    │   ├── Shared/_Layout.cshtml       # Master Layout (Header, Live Clock, Info Sesi)
    │   ├── _ViewImports.cshtml         # Global Razor Imports
    │   └── _ViewStart.cshtml           # Default Layout Config
    ├── wwwroot/
    │   ├── css/site.css                # 100% Custom Vanilla CSS (Strictly Zero Bootstrap)
    │   └── js/site.js                  # Realtime Clock, Format Rupiah, Popup Modal
    └── Program.cs                      # Konfigurasi Razor Pages, Session, & HttpClient
```

---

## ✅ Matriks Pemenuhan 12 Kriteria Penerimaan (Acceptance Criteria)

Semua kriteria spesifikasi telah diverifikasi dan dapat diuji secara otomatis via `test.cmd`:

| No | Kriteria Penerimaan Ujian | Lokasi Implementasi Kode | Status Uji |
| :-: | :--- | :--- | :-: |
| **1** | Valid Login (`steven` / `Cashier`) berhasil masuk | `Backend/Controllers/AuthController.cs` | **PASS** |
| **2** | Password salah mengembalikan pesan `"Invalid login"` | `Backend/Controllers/AuthController.cs` | **PASS** |
| **3** | Role tidak cocok mengembalikan pesan `"Invalid login"` | `Backend/Controllers/AuthController.cs` | **PASS** |
| **4** | Username duplikat mengembalikan `"username has already exists"` | `Backend/Controllers/AuthController.cs` | **PASS** |
| **5** | Pencarian produk mengembalikan maksimal 10 data serupa | `Backend/Controllers/ProductsController.cs` | **PASS** |
| **6** | Metode pembayaran memuat `Cash`, `Debit`, `Credit` | `Backend/Controllers/PaymentMethodsController.cs` | **PASS** |
| **7** | Format invoice `[5 digit IdUser][ddmmyy][3 digit running no]` | `Backend/Controllers/TransactionsController.cs` | **PASS** |
| **8** | Qty > Stok menghasilkan pesan `"Jumlah barang yang dimasukkan melebihi sisa stok."` | `Backend/Controllers/TransactionsController.cs` & `Frontend/Pages/Index.cshtml` | **PASS** |
| **9** | Submit transaksi memotong stok & menghasilkan nomor invoice baru | `Backend/Controllers/TransactionsController.cs` | **PASS** |
| **10**| Kasir hanya melihat transaksi miliknya sendiri pada riwayat | `Backend/Controllers/TransactionsController.cs` | **PASS** |
| **11**| Admin melihat riwayat seluruh kasir (21 data pada 2026-09-03, 2 halaman) | `Backend/Controllers/TransactionsController.cs` | **PASS** |
| **12**| Riwayat transaksi diurutkan secara **Ascending** berdasarkan tanggal/jam | `Backend/Controllers/TransactionsController.cs` | **PASS** |

---

## 🖥️ Menjalankan via Visual Studio 2022 (Alternatif)

1. Buka file **`BeeMart.sln`** dengan Visual Studio 2022.
2. Atur **Multiple Startup Projects**:
   - Klik kanan pada `Solution 'BeeMart'` di Solution Explorer -> pilih **Properties**.
   - Masuk ke **Common Properties** -> **Startup Project**.
   - Pilih opsi **Multiple startup projects**:
     - `Backend` -> Action: **Start**
     - `Frontend` -> Action: **Start**
   - Klik **Apply** lalu **OK**.
3. Tekan **F5** (atau **Ctrl + F5**). Browser akan langsung terbuka otomatis.
