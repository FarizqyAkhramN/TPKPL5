using System;

namespace ModulGeneric
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T input)
        {
            Console.WriteLine($"Halo user {input}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric sapaan = new HaloGeneric();
            Console.Write("Masukkan Nama: ");
            string inputNama = Console.ReadLine();
            sapaan.SapaUser<string>(inputNama);
            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}