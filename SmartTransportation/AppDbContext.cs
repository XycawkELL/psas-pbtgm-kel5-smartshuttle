using Microsoft.EntityFrameworkCore;
using SmartTransportation.Models;

namespace SmartTransportation;

public class AppDbContext : DbContext
{
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<Rute> Rutes => Set<Rute>();
    public DbSet<Halte> Haltes => Set<Halte>();
    public DbSet<Jadwal> Jadwals => Set<Jadwal>();
    public DbSet<Tiket> Tikets => Set<Tiket>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=smarttransport.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Jadwal>()
            .HasOne(j => j.Bus)
            .WithMany(b => b.Jadwals)
            .HasForeignKey(j => j.BusId);

        modelBuilder.Entity<Jadwal>()
            .HasOne(j => j.Rute)
            .WithMany(r => r.Jadwals)
            .HasForeignKey(j => j.RuteId);

        modelBuilder.Entity<Halte>()
            .HasOne(h => h.Rute)
            .WithMany(r => r.Haltes)
            .HasForeignKey(h => h.RuteId);

        modelBuilder.Entity<Tiket>()
            .HasOne(t => t.Jadwal)
            .WithMany(j => j.Tikets)
            .HasForeignKey(t => t.JadwalId);

        // Seed data agar menu langsung bisa dicoba tanpa input manual dulu.
        modelBuilder.Entity<Bus>().HasData(
            new Bus { Id = 1, NamaBus = "Bus A", NoPlat = "B 1234 ABC", KapasitasKursi = 40 },
            new Bus { Id = 2, NamaBus = "Bus B", NoPlat = "B 5678 DEF", KapasitasKursi = 35 },
            new Bus { Id = 3, NamaBus = "Bus C", NoPlat = "B 9012 GHI", KapasitasKursi = 30 });

        modelBuilder.Entity<Rute>().HasData(
            new Rute { Id = 1, Asal = "Jakarta", Tujuan = "Bandung", JarakKm = 150, TarifDasar = 50000 },
            new Rute { Id = 2, Asal = "Bandung", Tujuan = "Yogyakarta", JarakKm = 350, TarifDasar = 90000 },
            new Rute { Id = 3, Asal = "Jakarta", Tujuan = "Semarang", JarakKm = 420, TarifDasar = 110000 });

        modelBuilder.Entity<Halte>().HasData(
            new Halte { Id = 1, NamaHalte = "Terminal Kampung Rambutan", Lokasi = "Jakarta Timur", RuteId = 1 },
            new Halte { Id = 2, NamaHalte = "Terminal Leuwi Panjang", Lokasi = "Bandung", RuteId = 1 },
            new Halte { Id = 3, NamaHalte = "Terminal Giwangan", Lokasi = "Yogyakarta", RuteId = 2 });

        modelBuilder.Entity<Jadwal>().HasData(
            new Jadwal { Id = 1, BusId = 1, RuteId = 1, JamBerangkat = "07:00", JamTiba = "10:30", HargaTiket = 55000, KursiTersedia = 40 },
            new Jadwal { Id = 2, BusId = 2, RuteId = 2, JamBerangkat = "08:30", JamTiba = "15:00", HargaTiket = 95000, KursiTersedia = 35 },
            new Jadwal { Id = 3, BusId = 3, RuteId = 3, JamBerangkat = "19:00", JamTiba = "03:00", HargaTiket = 115000, KursiTersedia = 30 });
    }
}
