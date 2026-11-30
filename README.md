# Smart Transportation CLI

Aplikasi konsol (CLI) untuk PSAS MK2 Pemrograman Berbasis Teks, Grafis dan Multimedia.
Tema kelas: **Smart Transportation**. Database memakai **SQLite**, cetak tiket memakai **QuestPDF**.

## Fitur

### Admin
- Kelola Bus / Armada (Create, Read, Update, Delete)
- Kelola Rute (CRUD)
- Kelola Halte (CRUD)
- Kelola Jadwal (CRUD)
- Lihat Rekap Omzet

### Penumpang
- Lihat Rute & Jadwal
- Cari Jadwal berdasarkan asal/tujuan
- Pesan tiket (cek kursi, bayar, kurangi kursi, cetak PDF)
- Lihat Riwayat Tiket
- Ubah tiket (nama & jumlah kursi, stok/total otomatis disesuaikan)
- Batalkan tiket (kursi dikembalikan ke jadwal)

CRUD lengkap: **Admin** = Create–Read–Update–Delete pada Bus/Rute/Halte/Jadwal; **Penumpang** = Create (`Pesan`), Read (`Lihat`/`Cari`/`Riwayat`), Update (`Ubah`), Delete (`Batalkan`) pada Tiket.

Dokumen use case lengkap ada di [`docs/USE_CASE.md`](docs/USE_CASE.md).
Laporan proyek (format PSAS MK2) ada di [`Laporan.pdf`](Laporan.pdf), dan tautan repository ada di [`Link_GitHub.txt`](Link_GitHub.txt).

## Menjalankan di Visual Studio Community

1. Buka file `SmartTransportation.sln` (File → Open → Project/Solution).
2. Tunggu NuGet restore selesai.
3. Tekan **F5** atau klik **Start**.

## Menjalankan lewat Command Prompt

```cmd
cd /d C:\Users\acer\source\repos\smart-transportation-cli
dotnet restore
dotnet build
dotnet run --project SmartTransportation\SmartTransportation.csproj
```

## Lokasi file saat dijalankan

File berikut dibuat otomatis di **folder tempat perintah dijalankan** (current working directory):

- `smarttransport.db` — database SQLite
- `Tiket_yyyyMMdd_HHmmss.pdf` — tiket hasil cetak

Keduanya sengaja tidak disimpan di repo (lihat `.gitignore`).

## Catatan

- Target framework: .NET 9
- Lisensi QuestPDF: Community (diatur di `Program.cs`)
- Repository GitHub: https://github.com/XycawkELL/smart-transportation-cli
