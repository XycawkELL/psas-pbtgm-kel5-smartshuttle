using QuestPDF.Infrastructure;
using SmartTransportation.Menus;

namespace SmartTransportation;

class Program
{
    static void Main(string[] args)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        var adminMenu = new AdminMenu();
        var penumpangMenu = new PenumpangMenu();

        bool selesai = false;
        while (!selesai)
        {
            Konsol.Bersihkan();
            Console.WriteLine("==========================================");
            Console.WriteLine("      SMART TRANSPORTATION - CLI");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Mode Admin");
            Console.WriteLine("2. Mode Penumpang");
            Console.WriteLine("3. Keluar");
            Console.Write("Pilih [1-3]: ");
            string pilihan = Console.ReadLine() ?? string.Empty;

            switch (pilihan)
            {
                case "1":
                    adminMenu.Menu(db);
                    break;
                case "2":
                    penumpangMenu.Menu(db);
                    break;
                case "3":
                    selesai = true;
                    Console.WriteLine("\nTerima kasih telah menggunakan Smart Transportation.");
                    break;
                default:
                    Console.WriteLine("\nPilihan tidak valid! Tekan Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
