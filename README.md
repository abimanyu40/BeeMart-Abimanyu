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
├── Backend/                            # RESTful API (.NET 8) - Hanya 4 File Inti!
│   ├── Program.cs                      # Inisialisasi API, CORS, Swagger, dan DB Provider (~45 baris)
│   ├── Controllers.cs                  # Semua API: Auth, Produk, Pembayaran, Transaksi (~180 baris)
│   ├── Models.cs                       # Semua Entitas Database & DTO Request/Response (~140 baris)
│   ├── AppDbContext.cs                 # EF Core DbContext & Auto-Seeding Database (~130 baris)
│   ├── VerificationTests.cs            # Otomasi pengujian 12 kriteria penerimaan
│   ├── BeeMart.db                      # Database SQLite bawaan (siap pakai)
│   ├── appsettings.json                # Konfigurasi Database (Default: SQLite BeeMart.db)
│   └── Backend.csproj                  # Project file Backend
│
└── Frontend/                           # WebClient Razor Pages (.NET 8)
    ├── Pages/
    │   ├── Auth/
    │   │   ├── Login.cshtml (.cs)      # Halaman & Handler Login Pengguna
    │   │   ├── Register.cshtml (.cs)   # Halaman & Handler Registrasi Akun Baru
    │   │   └── Logout.cshtml.cs        # Handler Logout & Clear Session
    │   ├── Transaction/
    │   │   └── History.cshtml (.cs)    # Halaman Riwayat Transaksi & Filter Tanggal
    │   ├── Index.cshtml (.cs)          # Halaman Utama POS (Cari, Keranjang, Checkout)
    │   ├── Shared/_Layout.cshtml       # Master Layout (Header, Live Clock, Info Sesi)
    │   ├── _ViewImports.cshtml         # Global Razor Imports
    │   └── _ViewStart.cshtml           # Default Layout Config
    ├── wwwroot/
    │   ├── css/site.css                # Custom Vanilla CSS Ringkas & Rapi (~80 baris)
    │   └── js/site.js                  # Helper Realtime Clock, Format Rupiah, Popup Modal (~35 baris)
    ├── Program.cs                      # Konfigurasi Razor Pages, Session, & HttpClient (~28 baris)
    └── Frontend.csproj                 # Project file Frontend
```

---

## ✅ Matriks Pemenuhan 12 Kriteria Penerimaan (Acceptance Criteria)

Semua kriteria spesifikasi telah diverifikasi dan dapat diuji secara otomatis via `test.cmd`:

| No | Kriteria Penerimaan Ujian | Lokasi Implementasi Kode | Status Uji |
| :-: | :--- | :--- | :-: |
| **1** | Valid Login (`steven` / `Cashier`) berhasil masuk | `Backend/Controllers.cs` (`AuthController`) | **PASS** |
| **2** | Password salah mengembalikan pesan `"Invalid login"` | `Backend/Controllers.cs` (`AuthController`) | **PASS** |
| **3** | Role tidak cocok mengembalikan pesan `"Invalid login"` | `Backend/Controllers.cs` (`AuthController`) | **PASS** |
| **4** | Username duplikat mengembalikan `"username has already exists"` | `Backend/Controllers.cs` (`AuthController`) | **PASS** |
| **5** | Pencarian produk mengembalikan maksimal 10 data serupa | `Backend/Controllers.cs` (`ProductsController`) | **PASS** |
| **6** | Metode pembayaran memuat `Cash`, `Debit`, `Credit` | `Backend/Controllers.cs` (`PaymentMethodsController`) | **PASS** |
| **7** | Format invoice `[5 digit IdUser][ddmmyy][3 digit running no]` | `Backend/Controllers.cs` (`TransactionsController`) | **PASS** |
| **8** | Qty > Stok menghasilkan pesan `"Jumlah barang yang dimasukkan melebihi sisa stok."` | `Backend/Controllers.cs` & `Frontend/Pages/Index.cshtml` | **PASS** |
| **9** | Submit transaksi memotong stok & menghasilkan nomor invoice baru | `Backend/Controllers.cs` (`TransactionsController`) | **PASS** |
| **10**| Kasir hanya melihat transaksi miliknya sendiri pada riwayat | `Backend/Controllers.cs` (`TransactionsController`) | **PASS** |
| **11**| Admin melihat riwayat seluruh kasir (21 data pada 2026-09-03, 2 halaman) | `Backend/Controllers.cs` (`TransactionsController`) | **PASS** |
| **12**| Riwayat transaksi diurutkan secara **Ascending** berdasarkan tanggal/jam | `Backend/Controllers.cs` (`TransactionsController`) | **PASS** |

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
