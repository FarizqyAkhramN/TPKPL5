using System;

namespace ModulGeneric
{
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
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Masukan Data (NIM): ");
            string inputNIM = Console.ReadLine();
            DataGeneric<string> dataNIM = new DataGeneric<string>(inputNIM);
            dataNIM.PrintData();
            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}