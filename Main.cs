using System;
using TP_MOD4_103022400054;

namespace TP_MOD4_103022400054
{
    class Program
    {
        static void Main(string[] args)
        {
            // Bagian C: Table-Driven
            Console.WriteLine("--- Output Kode Pos ---");
            string kelurahan = "Batununggal";
            Console.WriteLine("Kelurahan: " + kelurahan + " | Kode Pos: " + KodePos.getKodePos(kelurahan));

            Console.WriteLine();

            // Bagian E: State-Based Construction
            Console.WriteLine("--- Simulasi Door Machine ---");
            DoorMachine pintu = new DoorMachine();
            pintu.PerubahanState("BukaPintu");
            pintu.PerubahanState("KunciPintu");

            // Menahan terminal
            Console.WriteLine("\nProgram Selesai. Tekan tombol apa saja...");
            Console.ReadKey();
        }
    }
}