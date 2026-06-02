
class Stand
{
    public string Nama { get; set; }
    public int HargaPerHari { get; set; }
    public bool Tersedia { get; set; }

    public Stand(string nama, int harga)
    {
        Nama = nama;
        HargaPerHari = harga;
        Tersedia = true;
    }

    public virtual double HitungTotal(int hari)
    {
        return HargaPerHari * hari;
    }

    public void UbahStatus(bool status)
    {
        Tersedia = status;
    }
}

class OutdoorStand : Stand
{
    public OutdoorStand(string nama, int harga)
        : base(nama, harga)
    {
    }

    public override double HitungTotal(int hari)
    {
        // Diskon 5%
        return HargaPerHari * hari * 0.95;
    }
}

class IndoorStand : Stand
{
    public IndoorStand(string nama, int harga)
        : base(nama, harga)
    {
    }

    public override double HitungTotal(int hari)
    {
        return HargaPerHari * hari;
    }
}

class PremiumStand : Stand
{
    public PremiumStand(string nama, int harga)
        : base(nama, harga)
    {
    }

    public override double HitungTotal(int hari)
    {
        // Tambahan biaya 10%
        return HargaPerHari * hari * 1.10;
    }
}

class Program
{
    static void Main()
    {
        List<Stand> daftarStand = new List<Stand>()
        {
            new OutdoorStand("Outdoor-1", 450000),
            new OutdoorStand("Outdoor-2", 500000),
            new IndoorStand("Indoor-1", 600000),
            new IndoorStand("Indoor-2", 700000),
            new PremiumStand("Premium-1", 1800000),
            new PremiumStand("Premium-2", 2000000)
        };

        int pilihan;

        do
        {
            Console.Clear();
            Console.WriteLine("=== Moklet Expo Management Center ===");
            Console.WriteLine("\nDaftar Stand");

            foreach (Stand s in daftarStand)
            {
                Console.WriteLine($"{s.Nama} | Rp {s.HargaPerHari:N0}/hari | {(s.Tersedia ? "Tersedia" : "Tidak tersedia")}");
            }

            Console.WriteLine("\n1. Sewa Stand");
            Console.WriteLine("2. Akhiri Sewa Stand");
            Console.WriteLine("3. Keluar");

            Console.Write("\nPilih Menu: ");
            int.TryParse(Console.ReadLine(), out pilihan);

            switch (pilihan)
            {
                case 1:
                    Console.Write("\nMasukkan nama stand: ");
                    string namaSewa = Console.ReadLine();

                    Stand standSewa = daftarStand.FirstOrDefault(
                        s => s.Nama.Equals(namaSewa, StringComparison.OrdinalIgnoreCase));

                    if (standSewa == null)
                    {
                        Console.WriteLine("Stand tidak ditemukan.");
                    }
                    else if (!standSewa.Tersedia)
                    {
                        Console.WriteLine("Stand sedang tidak tersedia.");
                    }
                    else
                    {
                        Console.WriteLine($"Stand ditemukan: {standSewa.Nama} | Rp {standSewa.HargaPerHari:N0}/hari");

                        Console.Write("Masukkan jumlah hari: ");
                        int hari = int.Parse(Console.ReadLine());

                        double total = standSewa.HitungTotal(hari);

                        Console.WriteLine($"Total Biaya: Rp {total:N0}");

                        standSewa.UbahStatus(false);

                        Console.WriteLine($"Stand {standSewa.Nama} berhasil disewakan selama {hari} hari");
                    }
                    break;

                case 2:
                    Console.WriteLine("\nDaftar Stand yang Sedang Disewakan:");

                    foreach (Stand s in daftarStand.Where(x => !x.Tersedia))
                    {
                        Console.WriteLine($"{s.Nama} | Rp {s.HargaPerHari:N0}/hari");
                    }

                    Console.Write("\nMasukkan nama stand: ");
                    string namaAkhir = Console.ReadLine();

                    Stand standAkhir = daftarStand.FirstOrDefault(
                        s => s.Nama.Equals(namaAkhir, StringComparison.OrdinalIgnoreCase));

                    if (standAkhir == null)
                    {
                        Console.WriteLine("Stand tidak ditemukan.");
                    }
                    else if (standAkhir.Tersedia)
                    {
                        Console.WriteLine("Stand belum disewa.");
                    }
                    else
                    {
                        standAkhir.UbahStatus(true);
                        Console.WriteLine($"Sewa stand {standAkhir.Nama} berhasil diakhiri.");
                    }
                    break;

                case 3:
                    Console.WriteLine("Terima kasih...");
                    break;

                default:
                    Console.WriteLine("Pilihan tidak valid.");
                    break;
            }

            Console.WriteLine("\nTekan ENTER...");
            Console.ReadLine();

        } while (pilihan != 3);
    }
}
