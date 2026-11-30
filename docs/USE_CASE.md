# Use Case — Smart Transportation CLI

**Tema kelas:** Smart Transportation  
**Jenis aplikasi:** Command Line Interface (CLI)  
**Database:** SQLite (`smarttransport.db`)  
**Tujuan:** Mengelola armada, rute, halte, jadwal, serta transaksi pemesanan tiket transportasi umum.

---

## 1. Aktor

| Aktor | Deskripsi |
|---|---|
| **Admin / Operator** | Mengelola data master (bus, rute, halte, jadwal) dan melihat rekap omzet. |
| **Penumpang** | Melihat dan mencari jadwal, memesan tiket, melihat riwayat, serta membatalkan tiket. |

> Aktor **Driver** sengaja tidak disertakan sesuai keputusan kelas.

---

## 2. Daftar Use Case

| ID | Nama Use Case | Aktor | Jenis |
|---|---|---|---|
| UC-01 | Kelola Bus / Armada | Admin | CRUD |
| UC-02 | Kelola Rute | Admin | CRUD |
| UC-03 | Kelola Halte | Admin | CRUD |
| UC-04 | Kelola Jadwal | Admin | CRUD |
| UC-05 | Lihat Rekap Omzet | Admin | Read |
| UC-06 | Lihat Rute & Jadwal | Penumpang | Read |
| UC-07 | Cari Jadwal | Penumpang | Read |
| UC-08 | Pesan Tiket | Penumpang | Create |
| UC-09 | Lihat Riwayat Tiket | Penumpang | Read |
| UC-10 | Batalkan Tiket | Penumpang | Delete |
| UC-13 | Ubah Tiket | Penumpang | Update |
| UC-11 | Cek Kursi Tersedia | Sistem (include) | Read |
| UC-12 | Cetak Tiket PDF | Sistem (include) | Create file |

---

## 3. Diagram Use Case

```mermaid
usecaseDiagram
    actor Admin
    actor Penumpang

    rectangle "Smart Transportation CLI" {
        usecase UC1 "UC-01 Kelola Bus (CRUD)"
        usecase UC2 "UC-02 Kelola Rute (CRUD)"
        usecase UC3 "UC-03 Kelola Halte (CRUD)"
        usecase UC4 "UC-04 Kelola Jadwal (CRUD)"
        usecase UC5 "UC-05 Lihat Rekap Omzet"
        usecase UC6 "UC-06 Lihat Rute & Jadwal"
        usecase UC7 "UC-07 Cari Jadwal"
        usecase UC8 "UC-08 Pesan Tiket"
        usecase UC9 "UC-09 Lihat Riwayat Tiket"
        usecase UC10 "UC-10 Batalkan Tiket"
        usecase UC13 "UC-13 Ubah Tiket"
        usecase UC11 "UC-11 Cek Kursi Tersedia"
        usecase UC12 "UC-12 Cetak Tiket PDF"
    }

    Admin --> UC1
    Admin --> UC2
    Admin --> UC3
    Admin --> UC4
    Admin --> UC5

    Penumpang --> UC6
    Penumpang --> UC7
    Penumpang --> UC8
    Penumpang --> UC9
    Penumpang --> UC10
    Penumpang --> UC13

    UC8 ..> UC11 : <<include>>
    UC8 ..> UC12 : <<include>>
    UC10 ..> UC9 : <<extend>>
```

---

## 4. Narasi Use Case

### UC-01 s.d. UC-04 — Kelola Data Master (Admin)
- **Aktor:** Admin
- **Prasyarat:** Admin memilih menu **Mode Admin**
- **Alur:** Pilih submenu Kelola Bus / Rute / Halte / Jadwal → pilih **Lihat / Tambah / Ubah / Hapus** → sistem memvalidasi input → `SaveChanges()` ke SQLite
- **Hasil:** Data master tersimpan, terubah, atau terhapus. Data yang masih dipakai jadwal/tiket tidak bisa dihapus.
- **Catatan:** Penghapusan Bus/Rute ditolak jika masih ada Jadwal; penghapusan Jadwal ditolak jika sudah ada Tiket.

### UC-05 — Lihat Rekap Omzet (Admin)
- **Aktor:** Admin
- **Alur:** Sistem mengambil seluruh `Tiket` beserta `Jadwal`, `Rute`, dan `Bus` → menampilkan tiap transaksi → menjumlahkan `TotalBayar`
- **Hasil:** Total omzet dan total kursi terjual tampil di layar.

### UC-06 — Lihat Rute & Jadwal (Penumpang)
- **Aktor:** Penumpang
- **Alur:** Sistem menampilkan seluruh jadwal dari SQLite lengkap dengan bus, rute, harga, dan sisa kursi
- **Hasil:** Penumpang mengetahui pilihan perjalanan.

### UC-07 — Cari Jadwal (Penumpang)
- **Aktor:** Penumpang
- **Alur:** Penumpang memasukkan kata kunci asal/tujuan → sistem mencari jadwal yang cocok (case-insensitive)
- **Hasil:** Daftar jadwal yang sesuai tampil.

### UC-08 — Pesan Tiket (Penumpang)
- **Aktor:** Penumpang
- **Prasyarat:** Ada jadwal dengan kursi tersedia
- **Alur:**
  1. Penumpang memilih ID jadwal
  2. Sistem menjalankan **UC-11 Cek Kursi Tersedia**
  3. Penumpang memasukkan jumlah kursi dan nama
  4. Sistem menghitung total, menerima uang bayar, menghitung kembalian
  5. Sistem menyimpan `Tiket` dan mengurangi `KursiTersedia`
  6. Sistem menjalankan **UC-12 Cetak Tiket PDF**
- **Hasil:** Tiket tersimpan di database dan file `Tiket_yyyyMMdd_HHmmss.pdf` dibuat.
- **Alternatif:** Uang bayar kurang / kursi tidak cukup → transaksi dibatalkan.

### UC-09 — Lihat Riwayat Tiket (Penumpang)
- **Aktor:** Penumpang
- **Alur:** Penumpang bisa mengisi nama (opsional) → sistem menampilkan tiket beserta ID, kode tiket, rute, bus, jumlah kursi, dan total
- **Hasil:** Riwayat tampil; ID dipakai untuk UC-10.

### UC-10 — Batalkan Tiket (Penumpang)
- **Aktor:** Penumpang
- **Prasyarat:** Tiket dengan ID tersebut ada
- **Alur:** Penumpang memasukkan ID tiket → sistem konfirmasi `(y/t)` → jika `y`, kursi dikembalikan ke jadwal dan tiket dihapus
- **Hasil:** Tiket terhapus, stok kursi bertambah kembali.

### UC-13 — Ubah Tiket (Penumpang)
- **Aktor:** Penumpang
- **Prasyarat:** Tiket dengan ID tersebut ada
- **Alur:** Penumpang memasukkan ID tiket → mengubah nama dan/atau jumlah kursi → sistem menghitung selisih kursi → sistem menyesuaikan `KursiTersedia` dan `TotalBayar` → `SaveChanges()`
- **Hasil:** Tiket terubah, total bayar diperbarui, stok kursi disesuaikan.
- **Alternatif:** Jika penambahan kursi melebihi stok yang tersedia, perubahan ditolak.

### UC-11 — Cek Kursi Tersedia (Sistem, `<<include>>` UC-08)
- **Alur:** Sistem membandingkan jumlah permintaan dengan `KursiTersedia`
- **Hasil:** Jika tidak cukup, UC-08 dihentikan.

### UC-12 — Cetak Tiket PDF (Sistem, `<<include>>` UC-08)
- **Alur:** QuestPDF membuat file A7 berisi kode tiket, penumpang, rute, bus, jam, jumlah kursi, total, bayar, dan kembalian
- **Hasil:** File PDF dibuat di folder kerja aplikasi. Jika gagal, tiket tetap tersimpan.

---

## 5. Pemetaan Use Case ke Menu CLI

| Use Case | Menu utama | Submenu |
|---|---|---|
| UC-01 | 1. Mode Admin | 1. Kelola Bus / Armada |
| UC-02 | 1. Mode Admin | 2. Kelola Rute |
| UC-03 | 1. Mode Admin | 3. Kelola Halte |
| UC-04 | 1. Mode Admin | 4. Kelola Jadwal |
| UC-05 | 1. Mode Admin | 5. Lihat Rekap Omzet |
| UC-06 | 2. Mode Penumpang | 1. Lihat Rute & Jadwal |
| UC-07 | 2. Mode Penumpang | 2. Cari Jadwal |
| UC-08 | 2. Mode Penumpang | 3. Pesan Tiket |
| UC-09 | 2. Mode Penumpang | 4. Lihat Riwayat Tiket |
| UC-10 | 2. Mode Penumpang | 5. Batalkan Tiket |
| UC-13 | 2. Mode Penumpang | 6. Ubah Tiket |

---

## 6. Hubungan dengan Database

| Use Case | Tabel yang terlibat |
|---|---|
| UC-01 | `Buses`, `Jadwals` (validasi) |
| UC-02 | `Rutes`, `Haltes`, `Jadwals` (validasi) |
| UC-03 | `Haltes`, `Rutes` |
| UC-04 | `Jadwals`, `Buses`, `Rutes`, `Tikets` (validasi) |
| UC-05 | `Tikets`, `Jadwals`, `Rutes`, `Buses` |
| UC-06 / UC-07 | `Jadwals`, `Buses`, `Rutes` |
| UC-08 | `Jadwals`, `Tikets` |
| UC-09 | `Tikets`, `Jadwals`, `Rutes`, `Buses` |
| UC-10 | `Tikets`, `Jadwals` |
| UC-13 | `Tikets`, `Jadwals` |
