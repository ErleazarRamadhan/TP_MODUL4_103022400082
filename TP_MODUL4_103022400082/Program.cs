using System;
using System.Collections.Generic;
    class KodePos
    {
        public string getKodePos(string kelurahan)
        {
            Dictionary<string, string> tabelKodePos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"Batununggal", "40266"}, 
                {"Kujangsari", "40287"},
                {"Mengger", "40267"}, 
                {"Wates", "40256"},
                {"Cijaura", "40287"}, 
                {"Jatisari", "40286"},
                {"Margasari", "40286"},
                {"Sekejati", "40286"},
                {"Kebonwaru", "40272"}, 
                {"Maleer", "40274"}
            };

            return tabelKodePos.TryGetValue(kelurahan, out string kode) ? kode : "Kelurahan tidak ditemukan";
        }
    }

class DoorMachine
{
    public enum State { Terkunci, Terbuka };
    private State currentState;

    public DoorMachine()
    {
        currentState = State.Terkunci;
        Console.WriteLine("Pintu terkunci");
    }

    public void BukaPintu()
    {
        currentState = State.Terbuka;
        Console.WriteLine("Pintu tidak terkunci");
    }

    public void KunciPintu()
    {
        currentState = State.Terkunci;
        Console.WriteLine("Pintu terkunci");
    }
}

class Program
{
    static void Main(string[] args)
    {
        KodePos kodePos = new KodePos();
        Console.Write("Masukkan nama Kelurahan: ");
        string inputKelurahan = Console.ReadLine();
        Console.WriteLine($"Kode Pos: {kodePos.getKodePos(inputKelurahan)}\n");

        DoorMachine pintu = new DoorMachine();

        while (true)
        {
            Console.Write("Masukkan perintah pintu (Buka/Kunci/Keluar): ");
            string perintah = Console.ReadLine();

            if (perintah.Equals("Keluar", StringComparison.OrdinalIgnoreCase))
                break;
            else if (perintah.Equals("Buka", StringComparison.OrdinalIgnoreCase))
                pintu.BukaPintu();
            else if (perintah.Equals("Kunci", StringComparison.OrdinalIgnoreCase))
                pintu.KunciPintu();
            else
                Console.WriteLine("Perintah tidak valid.");
        }
    }
}





