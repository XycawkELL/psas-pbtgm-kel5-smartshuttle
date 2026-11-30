using Microsoft.EntityFrameworkCore;
using SmartTransportation.Models;

namespace SmartTransportation.Menus;

public class AdminMenu
{
    public void Menu(AppDbContext db)
    {
        bool kembali = false;
        while (!kembali)
        {
            Konsol.Bersihkan();
            Console.WriteLine("--- MODE ADMIN ---");
            Console.WriteLine("1. Kelola Bus / Armada");
            Console.WriteLine("2. Kelola Rute");
            Console.WriteLine("3. Kelola Halte");
            Console.WriteLine("4. Kelola Jadwal");
            Console.WriteLine("5. Lihat Rekap Omzet");
            Console.WriteLine("6. Kembali ke Menu Utama");
            string p = Konsol.Baca("Pilih [1-6]: ");

            switch (p)
            {
                case "1": KelolaBus(db); break;
                case "2": KelolaRute(db); break;
                case "3": KelolaHalte(db); break;
                case "4": KelolaJadwal(db); break;
                case "5": LihatOmzet(db); break;
                case "6": kembali = true; break;
                default:
                    Console.WriteLine("\nPilihan tidak valid!");
                    Konsol.Jeda();
                    break;
            }
        }
    }

    private static void KelolaBus(AppDbContext db)
    {
        bool kembali = false;
        while (!kembali)
        {
            Konsol.Bersihkan();
            Console.WriteLine("=== KELOLA BUS / ARMADA ===");
            Console.WriteLine("1. Lihat Daftar Bus");
            Console.WriteLine("2. Tambah Bus");
            Console.WriteLine("3. Ubah Bus");
            Console.WriteLine("4. Hapus Bus");
            Console.WriteLine("5. Kembali");
            string p = Konsol.Baca("Pilih [1-5]: ");

            if (p == "1")
            {
                Konsol.Bersihkan();
                Console.WriteLine("------------------------------------------------------------------");
                Console.WriteLine(string.Format("| {0,-3} | {1,-18} | {2,-14} | {3,8} |", "ID", "Nama Bus", "No Plat", "Kursi"));
                Console.WriteLine("------------------------------------------------------------------");
                foreach (var b in db.Buses.OrderBy(x => x.Id).ToList())
                    Console.WriteLine(string.Format("| {0,-3} | {1,-18} | {2,-14} | {3,8} |", b.Id, b.NamaBus, b.NoPlat, b.KapasitasKursi));
                Console.WriteLine("------------------------------------------------------------------");
                Konsol.Jeda();
            }
            else if (p == "2")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== TAMBAH BUS ===");
                string nama = Konsol.Baca("Nama Bus        : ");
                string plat = Konsol.Baca("No Plat         : ");
                int kursi = Konsol.BacaInt("Kapasitas Kursi : ");
                db.Buses.Add(new Bus { NamaBus = nama, NoPlat = plat, KapasitasKursi = kursi });
                db.SaveChanges();
                Console.WriteLine("\nBus berhasil ditambahkan.");
                Konsol.Jeda();
            }
            else if (p == "3")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== UBAH BUS ===");
                int id = Konsol.BacaInt("ID Bus yang diubah: ");
                var b = db.Buses.Find(id);
                if (b == null)
                {
                    Console.WriteLine("\nBus tidak ditemukan.");
                }
                else
                {
                    string nama = Konsol.Baca($"Nama Bus [{b.NamaBus}]: ");
                    string plat = Konsol.Baca($"No Plat [{b.NoPlat}]: ");
                    string kursi = Konsol.Baca($"Kapasitas Kursi [{b.KapasitasKursi}]: ");

                    if (!string.IsNullOrWhiteSpace(nama)) b.NamaBus = nama;
                    if (!string.IsNullOrWhiteSpace(plat)) b.NoPlat = plat;
                    if (!string.IsNullOrWhiteSpace(kursi) && int.TryParse(kursi, out int k)) b.KapasitasKursi = k;

                    db.SaveChanges();
                    Console.WriteLine("\nBus berhasil diperbarui.");
                }
                Konsol.Jeda();
            }
            else if (p == "4")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== HAPUS BUS ===");
                int id = Konsol.BacaInt("ID Bus yang dihapus: ");
                var b = db.Buses.Find(id);
                if (b == null)
                {
                    Console.WriteLine("\nBus tidak ditemukan.");
                }
                else if (db.Jadwals.Any(j => j.BusId == id))
                {
                    Console.WriteLine("\nBus tidak bisa dihapus karena masih dipakai oleh jadwal.");
                }
                else
                {
                    db.Buses.Remove(b);
                    db.SaveChanges();
                    Console.WriteLine("\nBus berhasil dihapus.");
                }
                Konsol.Jeda();
            }
            else if (p == "5")
            {
                kembali = true;
            }
            else
            {
                Console.WriteLine("\nPilihan tidak valid!");
                Konsol.Jeda();
            }
        }
    }

    private static void KelolaRute(AppDbContext db)
    {
        bool kembali = false;
        while (!kembali)
        {
            Konsol.Bersihkan();
            Console.WriteLine("=== KELOLA RUTE ===");
            Console.WriteLine("1. Lihat Daftar Rute");
            Console.WriteLine("2. Tambah Rute");
            Console.WriteLine("3. Ubah Rute");
            Console.WriteLine("4. Hapus Rute");
            Console.WriteLine("5. Kembali");
            string p = Konsol.Baca("Pilih [1-5]: ");

            if (p == "1")
            {
                Konsol.Bersihkan();
                Console.WriteLine("-----------------------------------------------------------------------");
                Console.WriteLine(string.Format("| {0,-3} | {1,-15} | {2,-15} | {3,8} | {4,12} |", "ID", "Asal", "Tujuan", "JarakKm", "TarifDasar"));
                Console.WriteLine("-----------------------------------------------------------------------");
                foreach (var r in db.Rutes.OrderBy(x => x.Id).ToList())
                    Console.WriteLine(string.Format("| {0,-3} | {1,-15} | {2,-15} | {3,8} | {4,12} |", r.Id, r.Asal, r.Tujuan, r.JarakKm, $"Rp {r.TarifDasar:N0}"));
                Console.WriteLine("-----------------------------------------------------------------------");
                Konsol.Jeda();
            }
            else if (p == "2")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== TAMBAH RUTE ===");
                string asal = Konsol.Baca("Asal        : ");
                string tujuan = Konsol.Baca("Tujuan      : ");
                int jarak = Konsol.BacaInt("Jarak (km)  : ");
                decimal tarif = Konsol.BacaDecimal("Tarif dasar : ");
                db.Rutes.Add(new Rute { Asal = asal, Tujuan = tujuan, JarakKm = jarak, TarifDasar = tarif });
                db.SaveChanges();
                Console.WriteLine("\nRute berhasil ditambahkan.");
                Konsol.Jeda();
            }
            else if (p == "3")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== UBAH RUTE ===");
                int id = Konsol.BacaInt("ID Rute yang diubah: ");
                var r = db.Rutes.Find(id);
                if (r == null)
                {
                    Console.WriteLine("\nRute tidak ditemukan.");
                }
                else
                {
                    string asal = Konsol.Baca($"Asal [{r.Asal}]: ");
                    string tujuan = Konsol.Baca($"Tujuan [{r.Tujuan}]: ");
                    string jarak = Konsol.Baca($"Jarak km [{r.JarakKm}]: ");
                    string tarif = Konsol.Baca($"Tarif dasar [{r.TarifDasar}]: ");

                    if (!string.IsNullOrWhiteSpace(asal)) r.Asal = asal;
                    if (!string.IsNullOrWhiteSpace(tujuan)) r.Tujuan = tujuan;
                    if (!string.IsNullOrWhiteSpace(jarak) && int.TryParse(jarak, out int j)) r.JarakKm = j;
                    if (!string.IsNullOrWhiteSpace(tarif) && decimal.TryParse(tarif.Replace(",", "."), out decimal t)) r.TarifDasar = t;

                    db.SaveChanges();
                    Console.WriteLine("\nRute berhasil diperbarui.");
                }
                Konsol.Jeda();
            }
            else if (p == "4")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== HAPUS RUTE ===");
                int id = Konsol.BacaInt("ID Rute yang dihapus: ");
                var r = db.Rutes.Find(id);
                if (r == null)
                {
                    Console.WriteLine("\nRute tidak ditemukan.");
                }
                else if (db.Haltes.Any(h => h.RuteId == id) || db.Jadwals.Any(j => j.RuteId == id))
                {
                    Console.WriteLine("\nRute tidak bisa dihapus karena masih dipakai halte/jadwal.");
                }
                else
                {
                    db.Rutes.Remove(r);
                    db.SaveChanges();
                    Console.WriteLine("\nRute berhasil dihapus.");
                }
                Konsol.Jeda();
            }
            else if (p == "5")
            {
                kembali = true;
            }
            else
            {
                Console.WriteLine("\nPilihan tidak valid!");
                Konsol.Jeda();
            }
        }
    }

    private static void KelolaHalte(AppDbContext db)
    {
        bool kembali = false;
        while (!kembali)
        {
            Konsol.Bersihkan();
            Console.WriteLine("=== KELOLA HALTE ===");
            Console.WriteLine("1. Lihat Daftar Halte");
            Console.WriteLine("2. Tambah Halte");
            Console.WriteLine("3. Ubah Halte");
            Console.WriteLine("4. Hapus Halte");
            Console.WriteLine("5. Kembali");
            string p = Konsol.Baca("Pilih [1-5]: ");

            if (p == "1")
            {
                Konsol.Bersihkan();
                Console.WriteLine("------------------------------------------------------------------------------");
                Console.WriteLine(string.Format("| {0,-3} | {1,-32} | {2,-18} | {3,-20} |", "ID", "Nama Halte", "Lokasi", "Rute"));
                Console.WriteLine("------------------------------------------------------------------------------");
                foreach (var h in db.Haltes.Include(x => x.Rute).OrderBy(x => x.Id).ToList())
                    Console.WriteLine(string.Format("| {0,-3} | {1,-32} | {2,-18} | {3,-20} |", h.Id, h.NamaHalte, h.Lokasi, $"{h.Rute?.Asal}-{h.Rute?.Tujuan}"));
                Console.WriteLine("------------------------------------------------------------------------------");
                Konsol.Jeda();
            }
            else if (p == "2")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== TAMBAH HALTE ===");
                Console.WriteLine("Daftar Rute:");
                foreach (var r in db.Rutes.OrderBy(x => x.Id).ToList())
                    Console.WriteLine($"  {r.Id}. {r.Asal} - {r.Tujuan}");

                int ruteId = Konsol.BacaInt("ID Rute    : ");
                if (!db.Rutes.Any(r => r.Id == ruteId))
                {
                    Console.WriteLine("Rute tidak ditemukan.");
                    Konsol.Jeda();
                    continue;
                }

                string nama = Konsol.Baca("Nama Halte : ");
                string lokasi = Konsol.Baca("Lokasi     : ");
                db.Haltes.Add(new Halte { NamaHalte = nama, Lokasi = lokasi, RuteId = ruteId });
                db.SaveChanges();
                Console.WriteLine("\nHalte berhasil ditambahkan.");
                Konsol.Jeda();
            }
            else if (p == "3")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== UBAH HALTE ===");
                int id = Konsol.BacaInt("ID Halte yang diubah: ");
                var h = db.Haltes.Find(id);
                if (h == null)
                {
                    Console.WriteLine("\nHalte tidak ditemukan.");
                }
                else
                {
                    string nama = Konsol.Baca($"Nama Halte [{h.NamaHalte}]: ");
                    string lokasi = Konsol.Baca($"Lokasi [{h.Lokasi}]: ");
                    string rute = Konsol.Baca($"ID Rute [{h.RuteId}]: ");

                    if (!string.IsNullOrWhiteSpace(nama)) h.NamaHalte = nama;
                    if (!string.IsNullOrWhiteSpace(lokasi)) h.Lokasi = lokasi;
                    if (!string.IsNullOrWhiteSpace(rute) && int.TryParse(rute, out int rid))
                    {
                        if (db.Rutes.Any(r => r.Id == rid)) h.RuteId = rid;
                        else Console.WriteLine("ID Rute tidak ditemukan, perubahan diabaikan.");
                    }

                    db.SaveChanges();
                    Console.WriteLine("\nHalte berhasil diperbarui.");
                }
                Konsol.Jeda();
            }
            else if (p == "4")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== HAPUS HALTE ===");
                int id = Konsol.BacaInt("ID Halte yang dihapus: ");
                var h = db.Haltes.Find(id);
                if (h == null)
                {
                    Console.WriteLine("\nHalte tidak ditemukan.");
                }
                else
                {
                    db.Haltes.Remove(h);
                    db.SaveChanges();
                    Console.WriteLine("\nHalte berhasil dihapus.");
                }
                Konsol.Jeda();
            }
            else if (p == "5")
            {
                kembali = true;
            }
            else
            {
                Console.WriteLine("\nPilihan tidak valid!");
                Konsol.Jeda();
            }
        }
    }

    private static void KelolaJadwal(AppDbContext db)
    {
        bool kembali = false;
        while (!kembali)
        {
            Konsol.Bersihkan();
            Console.WriteLine("=== KELOLA JADWAL ===");
            Console.WriteLine("1. Lihat Daftar Jadwal");
            Console.WriteLine("2. Tambah Jadwal");
            Console.WriteLine("3. Ubah Jadwal");
            Console.WriteLine("4. Hapus Jadwal");
            Console.WriteLine("5. Kembali");
            string p = Konsol.Baca("Pilih [1-5]: ");

            if (p == "1")
            {
                Konsol.Bersihkan();
                TampilkanJadwal(db.Jadwals.Include(j => j.Bus).Include(j => j.Rute).OrderBy(j => j.Id).ToList());
                Konsol.Jeda();
            }
            else if (p == "2")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== TAMBAH JADWAL ===");
                Console.WriteLine("Daftar Bus:");
                foreach (var b in db.Buses.OrderBy(x => x.Id).ToList())
                    Console.WriteLine($"  {b.Id}. {b.NamaBus} ({b.KapasitasKursi} kursi)");

                int busId = Konsol.BacaInt("ID Bus  : ");
                var bus = db.Buses.Find(busId);
                if (bus == null)
                {
                    Console.WriteLine("Bus tidak ditemukan.");
                    Konsol.Jeda();
                    continue;
                }

                Console.WriteLine("Daftar Rute:");
                foreach (var r in db.Rutes.OrderBy(x => x.Id).ToList())
                    Console.WriteLine($"  {r.Id}. {r.Asal} - {r.Tujuan}");

                int ruteId = Konsol.BacaInt("ID Rute : ");
                if (!db.Rutes.Any(r => r.Id == ruteId))
                {
                    Console.WriteLine("Rute tidak ditemukan.");
                    Konsol.Jeda();
                    continue;
                }

                string berangkat = Konsol.Baca("Jam Berangkat (HH:mm) : ");
                string tiba = Konsol.Baca("Jam Tiba (HH:mm)      : ");
                decimal harga = Konsol.BacaDecimal("Harga Tiket           : ");
                string kursiStr = Konsol.Baca($"Kursi Tersedia [{bus.KapasitasKursi}] : ");
                int kursi = string.IsNullOrWhiteSpace(kursiStr)
                    ? bus.KapasitasKursi
                    : (int.TryParse(kursiStr, out int k) ? k : bus.KapasitasKursi);

                db.Jadwals.Add(new Jadwal
                {
                    BusId = busId,
                    RuteId = ruteId,
                    JamBerangkat = berangkat,
                    JamTiba = tiba,
                    HargaTiket = harga,
                    KursiTersedia = kursi
                });
                db.SaveChanges();
                Console.WriteLine("\nJadwal berhasil ditambahkan.");
                Konsol.Jeda();
            }
            else if (p == "3")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== UBAH JADWAL ===");
                int id = Konsol.BacaInt("ID Jadwal yang diubah: ");
                var j = db.Jadwals.Find(id);
                if (j == null)
                {
                    Console.WriteLine("\nJadwal tidak ditemukan.");
                }
                else
                {
                    string bus = Konsol.Baca($"ID Bus [{j.BusId}]: ");
                    string rute = Konsol.Baca($"ID Rute [{j.RuteId}]: ");
                    string berangkat = Konsol.Baca($"Jam Berangkat [{j.JamBerangkat}]: ");
                    string tiba = Konsol.Baca($"Jam Tiba [{j.JamTiba}]: ");
                    string harga = Konsol.Baca($"Harga Tiket [{j.HargaTiket}]: ");
                    string kursi = Konsol.Baca($"Kursi Tersedia [{j.KursiTersedia}]: ");

                    if (!string.IsNullOrWhiteSpace(bus) && int.TryParse(bus, out int bid) && db.Buses.Any(b => b.Id == bid)) j.BusId = bid;
                    if (!string.IsNullOrWhiteSpace(rute) && int.TryParse(rute, out int rid) && db.Rutes.Any(r => r.Id == rid)) j.RuteId = rid;
                    if (!string.IsNullOrWhiteSpace(berangkat)) j.JamBerangkat = berangkat;
                    if (!string.IsNullOrWhiteSpace(tiba)) j.JamTiba = tiba;
                    if (!string.IsNullOrWhiteSpace(harga) && decimal.TryParse(harga.Replace(",", "."), out decimal h)) j.HargaTiket = h;
                    if (!string.IsNullOrWhiteSpace(kursi) && int.TryParse(kursi, out int k)) j.KursiTersedia = k;

                    db.SaveChanges();
                    Console.WriteLine("\nJadwal berhasil diperbarui.");
                }
                Konsol.Jeda();
            }
            else if (p == "4")
            {
                Konsol.Bersihkan();
                Console.WriteLine("=== HAPUS JADWAL ===");
                int id = Konsol.BacaInt("ID Jadwal yang dihapus: ");
                var j = db.Jadwals.Find(id);
                if (j == null)
                {
                    Console.WriteLine("\nJadwal tidak ditemukan.");
                }
                else if (db.Tikets.Any(t => t.JadwalId == id))
                {
                    Console.WriteLine("\nJadwal tidak bisa dihapus karena sudah ada tiket terjual.");
                }
                else
                {
                    db.Jadwals.Remove(j);
                    db.SaveChanges();
                    Console.WriteLine("\nJadwal berhasil dihapus.");
                }
                Konsol.Jeda();
            }
            else if (p == "5")
            {
                kembali = true;
            }
            else
            {
                Console.WriteLine("\nPilihan tidak valid!");
                Konsol.Jeda();
            }
        }
    }

    private static void LihatOmzet(AppDbContext db)
    {
        Konsol.Bersihkan();
        Console.WriteLine("=== REKAP OMZET ===");

        var tikets = db.Tikets
            .Include(t => t.Jadwal)
            .ThenInclude(j => j!.Rute)
            .Include(t => t.Jadwal)
            .ThenInclude(j => j!.Bus)
            .OrderBy(t => t.TanggalPesan)
            .ToList();

        if (!tikets.Any())
        {
            Console.WriteLine("Belum ada tiket terjual.");
        }
        else
        {
            decimal omzet = 0;
            int totalKursi = 0;

            foreach (var t in tikets)
            {
                var j = t.Jadwal;
                Console.WriteLine($"[{t.TanggalPesan:dd/MM/yyyy HH:mm}] {t.KodeTiket} | " +
                                  $"{j?.Rute?.Asal}->{j?.Rute?.Tujuan} | {t.NamaPenumpang} " +
                                  $"({t.JumlahKursi} kursi) | Rp {t.TotalBayar:N0}");
                omzet += t.TotalBayar;
                totalKursi += t.JumlahKursi;
            }

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"TOTAL OMZET : Rp {omzet:N0}");
            Console.WriteLine($"TOTAL KURSI : {totalKursi}");
        }

        Konsol.Jeda();
    }

    private static void TampilkanJadwal(List<Jadwal> jadwals)
    {
        Console.WriteLine("--------------------------------------------------------------------------------------");
        Console.WriteLine(string.Format("| {0,-3} | {1,-16} | {2,-22} | {3,-9} | {4,-9} | {5,10} | {6,6} |", "ID", "Bus", "Rute", "Berangkat", "Tiba", "Harga", "Kursi"));
        Console.WriteLine("--------------------------------------------------------------------------------------");
        foreach (var j in jadwals)
            Console.WriteLine(string.Format("| {0,-3} | {1,-16} | {2,-22} | {3,-9} | {4,-9} | {5,10} | {6,6} |", j.Id, j.Bus?.NamaBus ?? "-", $"{j.Rute?.Asal}-{j.Rute?.Tujuan}", j.JamBerangkat, j.JamTiba, $"Rp {j.HargaTiket:N0}", j.KursiTersedia));
        Console.WriteLine("--------------------------------------------------------------------------------------");
    }
}
