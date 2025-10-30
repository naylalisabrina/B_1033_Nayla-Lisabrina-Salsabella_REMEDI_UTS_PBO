using System;
using System.Collections.Generic;
public abstract class Barang
{
    public string Kode { get; private set; }
    public string Nama { get; set; }
    private int stok;

    public int Stok
    {
        get { return stok; }
        protected set { stok = value; }
    }

    public Barang(string kode, string nama, int stok)
    {
        Kode = kode;
        Nama = nama;
        Stok = stok;
    }

    public abstract void TampilkanInfo();

    public void TambahStok(int jumlah)
    {
        if (jumlah > 0)
            Stok += jumlah;
    }

    public virtual bool KurangiStok(int jumlah)
    {
        if (jumlah > 0 && jumlah <= Stok)
        {
            Stok -= jumlah;
            return true;
        }
        return false;
    }
}

public class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stok) : base(kode, nama, stok) { }

    public override void TampilkanInfo()
    {
        Console.WriteLine($"[Barang Umum] Kode: {Kode}, Nama: {Nama}, Stok: {Stok}");
    }
}

public class BarangMudahPecah : Barang
{
    public BarangMudahPecah(string kode, string nama, int stok) : base(kode, nama, stok) { }

    public override void TampilkanInfo()
    {
        Console.WriteLine($"[Barang Mudah Pecah] Kode: {Kode}, Nama: {Nama}, Stok: {Stok}");
    }

    public override bool KurangiStok(int jumlah)
    {
        if (jumlah > 10)
        {
            Console.WriteLine("Maksimal 10 unit per transaksi untuk barang mudah pecah!");
            return false;
        }
        return base.KurangiStok(jumlah);
    }
}

public interface ITransaksi
{
    void BarangMasuk(string kode, int jumlah);
    void BarangKeluar(string kode, int jumlah);
    void LihatRiwayat();
}

public class Warehouse : ITransaksi
{
    private List<Barang> daftarBarang = new List<Barang>();
    private List<string> riwayatTransaksi = new List<string>();

    public void TambahBarang(Barang barang)
    {
        daftarBarang.Add(barang);
        Console.WriteLine("Barang berhasil ditambahkan!");
    }

    public void UbahBarang(string kode, string namaBaru)
    {
        var barang = daftarBarang.Find(b => b.Kode == kode);
        if (barang != null)
        {
            barang.Nama = namaBaru;
            Console.WriteLine("Nama barang berhasil diubah!");
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan.");
        }
    }

    public void LihatSemuaBarang()
    {
        Console.WriteLine("\n=== DAFTAR BARANG ===");
        foreach (var b in daftarBarang)
        {
            b.TampilkanInfo();
        }
    }
    public void BarangMasuk(string kode, int jumlah)
    {
        var barang = daftarBarang.Find(b => b.Kode == kode);
        if (barang != null)
        {
            barang.TambahStok(jumlah);
            riwayatTransaksi.Add($"IN - {barang.Nama} ({kode}) +{jumlah}");
            Console.WriteLine("Barang masuk berhasil.");
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan.");
        }
    }

    public void BarangKeluar(string kode, int jumlah)
    {
        var barang = daftarBarang.Find(b => b.Kode == kode);
        if (barang != null)
        {
            if (barang.KurangiStok(jumlah))
            {
                riwayatTransaksi.Add($"OUT - {barang.Nama} ({kode}) -{jumlah}");
                Console.WriteLine("Barang keluar berhasil.");
            }
            else
            {
                Console.WriteLine("Jumlah tidak valid atau stok tidak cukup.");
            }
        }
        else
        {
            Console.WriteLine("Barang tidak ditemukan.");
        }
    }

    public void LihatRiwayat()
    {
        Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
        foreach (var r in riwayatTransaksi)
            Console.WriteLine(r);
    }

    public void RingkasanStok()
    {
        Console.WriteLine("\n=== RINGKASAN STOK ===");
        int total = 0;
        foreach (var b in daftarBarang)
        {
            Console.WriteLine($"{b.Nama} : {b.Stok}");
            total += b.Stok;
        }
        Console.WriteLine($"TOTAL STOK: {total}");
    }
}

public class Program
{
    public static void Main()
    {
        Warehouse warehouse = new Warehouse();
        int pilihan;

        do
        {
            Console.WriteLine("\n=== MENU WAREHOUSE ===");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Lihat Daftar Barang");
            Console.WriteLine("4. Barang Masuk");
            Console.WriteLine("5. Barang Keluar");
            Console.WriteLine("6. Lihat Riwayat Transaksi");
            Console.WriteLine("7. Ringkasan Stok");
            Console.WriteLine("0. Keluar");
            Console.Write("Pilih menu: ");
            pilihan = int.Parse(Console.ReadLine());

            switch (pilihan)
            {
                case 1:
                    Console.Write("Kode Barang: ");
                    string kode = Console.ReadLine();
                    Console.Write("Nama Barang: ");
                    string nama = Console.ReadLine();
                    Console.Write("Stok Awal: ");
                    int stok = int.Parse(Console.ReadLine());
                    Console.Write("Jenis (1=Umum, 2=Mudah Pecah): ");
                    int jenis = int.Parse(Console.ReadLine());
                    if (jenis == 1)
                        warehouse.TambahBarang(new BarangUmum(kode, nama, stok));
                    else
                        warehouse.TambahBarang(new BarangMudahPecah(kode, nama, stok));
                    break;

                case 2:
                    Console.Write("Masukkan Kode Barang: ");
                    string kodeUbah = Console.ReadLine();
                    Console.Write("Nama Baru: ");
                    string namaBaru = Console.ReadLine();
                    warehouse.UbahBarang(kodeUbah, namaBaru);
                    break;

                case 3:
                    warehouse.LihatSemuaBarang();
                    break;

                case 4:
                    Console.Write("Kode Barang: ");
                    string kodeIn = Console.ReadLine();
                    Console.Write("Jumlah Masuk: ");
                    int jmlIn = int.Parse(Console.ReadLine());
                    warehouse.BarangMasuk(kodeIn, jmlIn);
                    break;

                case 5:
                    Console.Write("Kode Barang: ");
                    string kodeOut = Console.ReadLine();
                    Console.Write("Jumlah Keluar: ");
                    int jmlOut = int.Parse(Console.ReadLine());
                    warehouse.BarangKeluar(kodeOut, jmlOut);
                    break;

                case 6:
                    warehouse.LihatRiwayat();
                    break;

                case 7:
                    warehouse.RingkasanStok();
                    break;

                case 0:
                    Console.WriteLine("Keluar dari program...");
                    break;

                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    break;
            }
        } while (pilihan != 0);
    }
}
