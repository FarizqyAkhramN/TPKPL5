using System;

namespace ModulGeneric
{
<<<<<<< HEAD
    public class HaloGeneric
    {
        public void SapaUser<T>(T input)
        {
            Console.WriteLine($"Halo user {input}");
=======
    public class DataGeneric<T>
    {
        private T data;
        public DataGeneric(T data)
        {
            this.data = data;
        }
        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
>>>>>>> generic-class
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
<<<<<<< HEAD
            HaloGeneric sapaan = new HaloGeneric();
            Console.Write("Masukkan Nama: ");
            string inputNama = Console.ReadLine();
            sapaan.SapaUser<string>(inputNama);
=======
            Console.Write("Masukan Data (NIM): ");
            string inputNIM = Console.ReadLine();
            DataGeneric<string> dataNIM = new DataGeneric<string>(inputNIM);
            dataNIM.PrintData();
>>>>>>> generic-class
            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}