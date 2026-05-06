using System;
namespace pbo6mei
{
    public class Item //Membuat class Item
    {
        //membuat properti judul dan tahun
        public string judul;
        public int tahun;

        //membuat method Deskripsi() dan InfoItem()
        public virtual void Deskripsi() //karena method Deskripsi di override di setiap subclass, maka menggunakan virtual void
        {
            Console.WriteLine($"Item berjudul {judul}, diterbitkan tahun {tahun}");
        }

        public void InfoItem()
        {
            Console.WriteLine($"Judul: {judul}, Tahun Terbit: {tahun}");
        }
    }

    public class Buku : Item //membuat kelas yang mewarisi Item
    {
        public string penulis; //properti tambahannya yaitu penulis
        public void CekPenulis() //dengan method CekPenulis()
        {
            Console.WriteLine($"Buku berjudul {judul} merupakan karangan dari {penulis}");
        }

        public override void Deskripsi() //penerapan override dari method Deskripsi nya kelas induk
        {
            Console.WriteLine($"Judul Buku: {judul}, Penulis Buku: {penulis}, Tahun Terbit: {tahun}");
        }
    }

    public class Majalah : Item //membuat kelas Majalah yang mewarisi Item
    {
        public int edisi; //membuat properti tambahan yakni edisi
        public void InfoEdisi() //membuat method InfoEdisi()
        {
            Console.WriteLine($"Majalah berjudul {judul}, Edisi: {edisi}, Tahun {tahun}");
        }

        public override void Deskripsi() //penerapan override dari method Deskripsi nya kelas induk
        {
            Console.WriteLine($"Judul Majalah: {judul}, Edisi: {edisi}, Tahun Terbit: {tahun}");
        }
    }

    public class Novel : Buku //membuat kelas Novel yang mewarisi Buku
    {
        public void BacaSinopsis()
        {
            Console.WriteLine($"Sinopsis Novel {judul}");
        }//membuat method BacaSinopsis() untuk Novel

        //penerapan override dari method Deskripsi nya kelas induk
        public override void Deskripsi()
        {
            Console.WriteLine($"Judul Novel: {judul}, Penulis Novel: {penulis}, Tahun Terbit: {tahun}");
        }
    }
    public class Komik : Buku
    {
        public void TampilkanIlustrasi()
        {
            Console.WriteLine($"Ilustrasi Komik {judul}");
        }//membuat method TampilkanIlustrasi() untuk Komik

        //penerapan override dari method Deskripsi nya kelas induk
        public override void Deskripsi()
        {
            Console.WriteLine($"Judul Komik: {judul}, Penulis Komik: {penulis}, Tahun Terbit: {tahun}");
        }
    }

    public class MajalahAnak : Majalah //MajalahAnak mewarisi Majalah
    {
        //membuat method KategoriAnak()
        public void KategoriAnak()
        {
            Console.WriteLine("Kategori: Majalah Anak");
        }
    }

    public class MajalahTeknologi : Majalah //majalahTeknologi mewarisi Majalah
    {
        //membuat method TopikTeknologi()
        public void TopikTeknologi()
        {
            Console.WriteLine("Topik: Robot");
        }
    }

    public class Perpustakaan // membuat class yang memiliki koleksi Item
    {
        public static Item[] koleksi = new Item[100];
        public static int jumlahSekarang = 0;

        //hasil pengimplementasian method TambahItem(Item item) dan DaftarItem menggunakan static
        public static void TambahItem(Item item)
        {
            if (jumlahSekarang < koleksi.Length)
            {
                koleksi[jumlahSekarang] = item;
                jumlahSekarang++;
            }
        }
        public static void DaftarItem()
        {
            Console.WriteLine("Daftar Koleksi");
            for (int i = 0; i < jumlahSekarang; i++)
            {
                koleksi[i].Deskripsi();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //membuat objek perpustakaan
            //langsung panggil kelasnya karena menggunakan static

            //membuat objek item dan tambahkan ke perpustakaan
            Novel novel1 = new Novel { judul = "Bumi", tahun = 2005, penulis = "Tere Liye" };
            MajalahTeknologi majalah1 = new MajalahTeknologi { judul = "Robotic", tahun = 2024, edisi = 4 };

            Perpustakaan.TambahItem(novel1);
            Perpustakaan.TambahItem(majalah1);

            // menampilkan semua data
            Perpustakaan.DaftarItem();

            Console.WriteLine("\n--- Jawaban No 1-5 ---");

            // SOAL 1
            Console.WriteLine("SOAL 1");
            novel1.Deskripsi();
            majalah1.Deskripsi();

            // SOAL 2
            Console.WriteLine("\nSOAL 2");
            novel1.BacaSinopsis();

            //SOAL 3
            Console.WriteLine("\nSOAL 3:");
            Console.WriteLine($"Informasi Lengkap Novel: {novel1.judul}, {novel1.tahun}, {novel1.penulis}");

            // SOAL 4
            Console.WriteLine("\nSOAL 4");
            majalah1.TopikTeknologi();

            // SOAL 5
            Console.WriteLine("\nSOAL 5");
            Item itemKomik = new Komik { judul = "Ghost Writer", tahun = 1999, penulis = "Jennie" };
            itemKomik.Deskripsi();

            Console.ReadKey();
        }
    }
}