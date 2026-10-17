# BeeMart - Integrated Point of Sale (POS) Web Application
**.NET C# IT BOOTCAMP TEST 2026/2027**

BeeMart POS adalah platform sistem kasir terintegrasi yang dibangun menggunakan bahasa C# pada framework **.NET 8** dengan arsitektur **Separation of Concerns (SoC)**. Sistem terpisah secara tegas menjadi dua proyek mandiri:
1. **Frontend (UI / WebClient)**: Dibangun menggunakan ASP.NET Core Razor Pages dengan **100% Custom Vanilla CSS (Strictly Zero Bootstrap)**, bertindak sebagai pengonsumsi data via REST API.
2. **Backend (RESTful API)**: Dibangun menggunakan ASP.NET Core Web API dengan Entity Framework (EF) Core terhubung ke SQL Server (dilengkapi auto-fallback SQLite untuk kemudahan pengujian mandiri tanpa konfigurasi eksternal).

---

## 🏗️ Cleaned Project Structure

Struktur direktori proyek telah dibersihkan dari file template bawaan yang tidak terpakai, proyek scratch, file ekstraksi sementara, serta cache lokal:

```text
BeeMart/
├── BeeMart.sln                              # Visual Studio Solution File (Backend & Frontend)
├── BeeMart.pdf                              # Dokumen Spesifikasi Kebutuhan Proyek & Kriteria Ujian
├── QUERY CREATE TABLE N INSERT DATA.sql     # Skrip SQL Server DDL (Tabel) & DML (Data Seeding)
├── README.md                                # Dokumentasi Teknis & Panduan Menjalankan Proyek
│
├── Backend/                                 # Proyek Backend RESTful API (.NET 8)
│   ├── Controllers/
│   │   ├── AuthController.cs                # REST API Login & Register dengan Hashing Password
│   │   ├── PaymentMethodsController.cs      # REST API Master Metode Pembayaran Dinamis (Cash, Debit, Credit)
│   │   ├── ProductsController.cs            # REST API Pencarian Produk (Maksimal 10 data)
│   │   └── TransactionsController.cs        # REST API Generator Invoice, Checkout, & Riwayat (Pagination)
│   ├── Data/
│   │   ├── BeeMartDbContext.cs              # EF Core DbContext (Tabel & Relasi ERD)
│   │   └── DataSeeder.cs                    # Auto-Seeding Database & Mockup Riwayat Transaksi
│   ├── Models/
│   │   ├── DTOs.cs                          # Request & Response Data Transfer Objects
│   │   └── Entities.cs                      # Entitas MsUser, MsProduct, LtPaymentMethod, TrTransaction, TrTransactionDetail
│   ├── Properties/
│   │   └── launchSettings.json              # Profil peluncuran HTTP/HTTPS
│   ├── Services/
│   │   └── PasswordHasher.cs                # Keamanan Password Hashing PBKDF2 / SHA-256
│   ├── appsettings.json                     # Konfigurasi Koneksi Database (SQL Server & SQLite)
│   ├── appsettings.Development.json         # Konfigurasi Environment Development
│   ├── Backend.csproj                       # Definisi Proyek Backend & NuGet Packages
│   ├── BeeMart.db                           # Database SQLite (Siap Pakai Tanpa Setup Eksternal)
│   ├── Program.cs                           # Inisialisasi API, CORS, Swagger, & Database Provider
│   └── VerificationTests.cs                 # Otomasi Pengujian 12 Kriteria Penerimaan (Acceptance Tests)
│
└── Frontend/                                # Proyek Frontend WebClient (.NET 8 Razor Pages)
    ├── Pages/
    │   ├── Auth/
    │   │   ├── Login.cshtml                 # Halaman Login (Sesuai Mockup Ujian)
    │   │   ├── Login.cshtml.cs              # Handler Login & Manajemen Sesi Pengguna
    │   │   ├── Logout.cshtml.cs             # Handler Logout & Pembersihan Sesi
    │   │   ├── Register.cshtml              # Halaman Registrasi Akun (Sesuai Mockup Ujian)
    │   │   └── Register.cshtml.cs           # Handler Registrasi Akun Baru
    │   ├── Shared/
    │   │   └── _Layout.cshtml               # Master Layout (Header, Live Clock, Info Sesi, Navigasi)
    │   ├── Transaction/
    │   │   ├── History.cshtml               # Halaman Riwayat Transaksi (Sesuai Mockup Admin & Kasir)
    │   │   └── History.cshtml.cs            # Handler Riwayat Transaksi & Filter Tanggal
    │   ├── Error.cshtml                     # Halaman Tampilan Error
    │   ├── Error.cshtml.cs                  # Handler Diagnostik Error
    │   ├── Index.cshtml                     # Halaman Utama POS (Transaksi Baru, Pencarian, Keranjang, Checkout)
    │   ├── Index.cshtml.cs                  # Handler Transaksi Baru
    │   ├── _ViewImports.cshtml              # Global Razor Imports & Tag Helpers
    │   └── _ViewStart.cshtml                # Konfigurasi Default Layout
    ├── Properties/
    │   └── launchSettings.json              # Profil peluncuran HTTP/HTTPS Frontend
    ├── wwwroot/
    │   ├── css/
    │   │   └── site.css                     # 100% Custom Vanilla CSS (Design System Mockup, ZERO BOOTSTRAP)
    │   ├── js/
    │   │   └── site.js                      # Formatting Rupiah, Real-time Clock, & Popup Alert Modal
    │   └── favicon.ico                      # Icon Web
    ├── appsettings.json                     # Konfigurasi URL Endpoint Backend API
    ├── appsettings.Development.json         # Konfigurasi Environment Development
    ├── Frontend.csproj                      # Definisi Proyek Frontend
    └── Program.cs                           # Konfigurasi Razor Pages, In-Memory Session, & HttpClient
```

---

## 🚀 Panduan Menjalankan Proyek (How to Start This Project)

### 1. Prasyarat Sistem (Prerequisites)
Pastikan komputer Anda telah terinstal:
- **.NET 8 SDK** (unduh di [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download/dotnet/8.0))
- Browser modern (Chrome, Edge, Firefox)
- *(Opsional)* Visual Studio 2022 / VS Code / JetBrains Rider

---

### 2. Opsi Database (Database Setup)
Proyek ini dirancang agar dapat langsung dijalankan tanpa repot:
- **Default (SQLite)**: File `BeeMart.db` sudah tersedia dan otomatis terkonfigurasi. Data awal (Master Users, Produk, Metode Pembayaran, dan Transaksi Seeding) akan otomatis dimuat saat Backend berjalan.
- **Opsional (Microsoft SQL Server)**:
  1. Buka SQL Server Management Studio (SSMS).
  2. Buka dan jalankan file `QUERY CREATE TABLE N INSERT DATA.sql`.
  3. Sesuaikan *Connection String* pada `Backend/appsettings.json` jika menggunakan nama server/kredensial berbeda. Backend akan secara otomatis mencoba menghubungkan ke SQL Server terlebih dahulu, dan beralih ke SQLite jika SQL Server tidak aktif.

---

### 3. Cara Menjalankan via Terminal / .NET CLI (Direkomendasikan)

Buka **dua jendela terminal** terpisah di folder root proyek `BeeMart`:

#### Langkah A: Jalankan Backend API (Terminal 1)
```powershell
cd Backend
dotnet run --launch-profile http
```
- API Backend akan aktif di: **`http://localhost:5000`**
- Dokumentasi Swagger UI interaktif: **`http://localhost:5000/swagger`**

#### Langkah B: Jalankan Frontend WebClient (Terminal 2)
```powershell
cd Frontend
dotnet run --launch-profile http
```
- Web Application akan aktif di: **`http://localhost:5001`**

#### Langkah C: Akses Aplikasi di Browser
Buka browser dan navigasikan ke:
👉 **`http://localhost:5001`** (Akan otomatis diarahkan ke halaman Login `/Auth/Login`)

---

### 4. Cara Menjalankan via Visual Studio 2022

1. Klik ganda file **`BeeMart.sln`** untuk membuka solusi di Visual Studio.
2. Atur **Multiple Startup Projects**:
   - Klik kanan pada `Solution 'BeeMart'` di *Solution Explorer* -> pilih **Properties**.
   - Pilih **Common Properties** -> **Startup Project**.
   - Pilih opsi **Multiple startup projects**:
     - `Backend` -> Action: **Start**
     - `Frontend` -> Action: **Start**
   - Klik **Apply** lalu **OK**.
3. Tekan **F5** (Debug) atau **Ctrl + F5** (Run without debugging).
4. Browser akan terbuka otomatis menampilkan aplikasi web.

---

### 5. Menjalankan Otomasi Pengujian Kriteria Ujian (Acceptance Tests)

Untuk memvalidasi seluruh 12 kriteria penerimaan teknis (validasi login, enkripsi hash, limit 10 produk pencarian, stok berkurang, invoice running number, otorisasi kasir vs admin, dan pagination riwayat transaksi):

```powershell
cd Backend
dotnet run -- --test
```
Hasil verifikasi otomatis:
```text
=================================================
RUNNING BEEMART POS ACCEPTANCE CRITERIA TESTS
=================================================
[PASS] 1. Valid Login (steven/Cashier)
[PASS] 2. Invalid Password returns 'Invalid login'
[PASS] 3. Invalid Role returns 'Invalid login'
[PASS] 4. Duplicate Username returns 'username has already exists'
[PASS] 5. Search Products returns items and <= 10 results
[PASS] 6. Payment Methods contains Cash, Debit, Credit
[PASS] 7. Invoice format [5 digit ID][ddmmyy][3 digit running no]
[PASS] 8. Qty > Stock returns 'Jumlah barang yang dimasukkan melebihi sisa stok.'
[PASS] 9. Valid Transaction deducts stock and returns new invoice
[PASS] 10. History: Cashier sees only own transactions (5 transactions on 2026-09-03)
[PASS] 11. History: Admin sees all cashiers (21 total, 20 on page 1, 2 pages)
[PASS] 12. History Order By TransactionDate Ascending
=================================================
RESULTS: 12 of 12 TESTS PASSED!
=================================================
```

---

## 🔑 Akun Default untuk Pengujian

Semua akun berikut telah di-hash dan di-seed secara otomatis pada database:

| Username | Password | Role | ID User | Hak Akses & Deskripsi |
| :--- | :--- | :--- | :--- | :--- |
| **admin** | `password123` | **Admin** | `00001` | Melihat riwayat transaksi seluruh kasir (21 transaksi, navigasi pagination 2 halaman) |
| **steven** | `password123` | **Kasir** | `76985` | Melakukan transaksi POS baru & melihat riwayat transaksi miliknya sendiri |
| **gabri** | `password123` | **Kasir** | `66859` | Kasir transaksi POS |
| **mona** | `password123` | **Kasir** | `55794` | Kasir transaksi POS |
| **felix** | `password123` | **Kasir** | `78886` | Kasir transaksi POS |
| **gobuta** | `password123` | **Kasir** | `55356` | Kasir transaksi POS |

---

## 📋 Fitur Utama Sesuai Spesifikasi Ujian

### 1. Autentikasi & Registrasi
- **Pencocokan Password**: Menggunakan hashing PBKDF2/SHA-256 yang aman (password tersimpan di DB tidak berupa plain-text).
- **Validasi Login**: Menampilkan popup error `"Invalid login"` jika kombinasi username, password, atau role tidak sesuai.
- **Validasi Registrasi**: Semua field wajib diisi, password dicocokkan dengan konfirmasi password, dan validasi username unik mengembalikan pesan `"username has already exists"`.
- **Role Selection**: Dropdown role `Kasir` (`Cashier`) dan `Admin`.

### 2. Transaksi Baru (New Transaction)
- **Jam Real-Time**: Jam lokal diperbarui setiap detik di header (`d/M/yyyy, HH.mm.ss | Kasir: <username>`).
- **Nomor Invoice Otomatis**: Dihasilkan secara otomatis dengan format baku `[5 digit userID][ddmmyy][3 digit running number]` (contoh: `76985040926001`), bersifat *read-only*.
- **Pencarian Produk**: Mengambil maksimal 10 data dari database dengan nama serupa ketika pengguna menekan tombol Enter.
- **Pilih Barang & Dialog Qty**: Menampilkan kotak dialog `"Barang Terpilih"`, harga satuan, sisa stok, input qty, dan tombol `"Masukkan ke Keranjang"`.
- **Validasi Sisa Stok**: Menampilkan pesan error `"Jumlah barang yang dimasukkan melebihi sisa stok."` jika qty melebihi stok yang tersedia.
- **Kalkulasi Otomatis**: Subtotal dihitung otomatis sesuai diskon barang `Price * (1 - Diskon/100) * Qty`, serta Total dalam format Rupiah (`Rp ...`).
- **Metode Pembayaran Dinamis**: Diambil secara dinamis dari API (`Cash`, `Debit`, `Credit`).
- **Submit Transaksi**: Mengurangi stok barang secara konsisten, menyimpan transaksi ke database, menampilkan popup sukses, mengosongkan keranjang, dan otomatis meng-generate nomor invoice baru untuk transaksi selanjutnya.

### 3. Riwayat Transaksi (History Transaction)
- **Filter Tanggal**: Wajib memilih tanggal menggunakan komponen *date picker* sebelum mencari.
- **Role-based Authorization**:
  - **Kasir**: Menampilkan subtitle `"Pencarian Data Transaksi (Hanya Kasir: <username>)"` dan hanya menampilkan riwayat transaksinya sendiri.
  - **Admin**: Menampilkan subtitle `"Pencarian Data Transaksi (Menampilkan Semua Kasir)"` dan menampilkan riwayat transaksi seluruh kasir.
- **Sorting**: Diurutkan secara **Ascending** berdasarkan Tanggal dan Jam transaksi.
- **Pagination**: Menerapkan batas maksimal **20 data per halaman** dengan tombol navigasi halaman.
