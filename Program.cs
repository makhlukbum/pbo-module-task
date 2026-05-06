public class Item
{
    public string Judul;
    public int Tahun;

    public Item(string judul, int tahun)
    {
        this.Judul = judul;
        this.Tahun = tahun;
    }

    public virtual void Deskripsi()
    {
        Console.WriteLine($"Item {Judul} tersedia, tahun terbit {Tahun}.");
    }

    public void InfoItem()
    {
        Console.WriteLine($"Judul : {Judul}");
        Console.WriteLine($"Tahun : {Tahun}");
    }
}

public class Buku : Item
{
    public string Penulis;

    public Buku(string judul, int tahun, string penulis) : base(judul, tahun)
    {
        this.Penulis = penulis;
    }

    public void CekPenulis()
    {
        Console.WriteLine($"Penulis buku {Judul} adalah {Penulis}.");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Buku {Judul} ditulis oleh {Penulis}, terbit tahun {Tahun}.");
    }
}

public class Majalah : Item
{
    public int Edisi;

    public Majalah(string judul, int tahun, int edisi) : base(judul, tahun)
    {
        this.Edisi = edisi;
    }

    public void InfoEdisi()
    {
        Console.WriteLine($"Majalah {Judul} edisi ke-{Edisi}, tahun {Tahun}.");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Majalah {Judul} edisi {Edisi} diterbitkan tahun {Tahun}.");
    }
}

public class Novel : Buku
{
    public Novel(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }

    public void BacaSinopsis()
    {
        Console.WriteLine($"Sinopsis novel {Judul} sedang dibaca.");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Novel {Judul} ditulis oleh {Penulis} dan diterbitkan pada tahun {Tahun}.");
    }
}

public class Komik : Buku
{
    public Komik(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }

    public void TampilkanIlustrasi()
    {
        Console.WriteLine($"Komik {Judul} memiliki ilustrasi yang menarik.");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Komik {Judul} merupakan karya {Penulis} yang terbit tahun {Tahun}.");
    }
}

public class MajalahAnak : Majalah
{
    public MajalahAnak(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }

    public void KategoriAnak()
    {
        Console.WriteLine($"Majalah {Judul} ditujukan untuk pembaca anak-anak.");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Majalah anak {Judul} edisi {Edisi} diterbitkan tahun {Tahun}.");
    }
}

public class MajalahTeknologi : Majalah
{
    public MajalahTeknologi(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }

    public void TopikTeknologi()
    {
        Console.WriteLine($"Majalah {Judul} membahas perkembangan teknologi terbaru.");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Majalah teknologi {Judul} edisi {Edisi} diterbitkan tahun {Tahun}.");
    }
}

public class Perpustakaan
{
    private List<Item> koleksi = new List<Item>();

    public void TambahItem(Item item)
    {
        koleksi.Add(item);
        Console.WriteLine($"Item {item.Judul} telah ditambahkan ke perpustakaan.");
    }

    public void DaftarItem()
    {
        Console.WriteLine("\nDaftar Koleksi Perpustakaan");
        Console.WriteLine("---------------------------");
        foreach (Item item in koleksi)
        {
            item.Deskripsi();
        }
    }
}

class Program
{
    static void Main()
    {
        Perpustakaan perpus = new Perpustakaan();

        Novel nv = new Novel("Bumi Manusia", 2005, "Pramoedya Ananta Toer");
        Komik km = new Komik("Garudayana", 2009, "Is Yuniarto");
        MajalahAnak ma = new MajalahAnak("Ceria", 2022, 5);
        MajalahTeknologi mt = new MajalahTeknologi("Chip", 2024, 12);

        Console.WriteLine("Menambahkan Item ke Perpustakaan");
        Console.WriteLine("---------------------------");
        perpus.TambahItem(nv);
        perpus.TambahItem(km);
        perpus.TambahItem(ma);
        perpus.TambahItem(mt);

        perpus.DaftarItem();

        Console.WriteLine("\nMenampilkan Data");
        Console.WriteLine("---------------------------");
        nv.Deskripsi();
        ma.Deskripsi();

        nv.BacaSinopsis();

        nv.InfoItem();
        nv.CekPenulis();

        mt.TopikTeknologi();

        Item itemKomik = new Komik("Garudayana", 2009, "Is Yuniarto");
        itemKomik.Deskripsi();

        Console.WriteLine("\nDemonstrasi Polymorphism");
        Console.WriteLine("---------------------------");
        List<Item> daftar = new List<Item>();
        daftar.Add(new Novel("Ronggeng Dukuh Paruk", 2003, "Ahmad Tohari"));
        daftar.Add(new Komik("Garudayana", 2009, "Is Yuniarto"));
        daftar.Add(new MajalahAnak("Ceria", 2022, 5));
        daftar.Add(new MajalahTeknologi("Chip", 2024, 12));
        foreach (Item item in daftar)
        {
            item.Deskripsi();
        }

        Console.WriteLine("\nMethod Khusus");
        Console.WriteLine("---------------------------");
        nv.BacaSinopsis();
        km.TampilkanIlustrasi();
        ma.KategoriAnak();
        mt.TopikTeknologi();
    }
}