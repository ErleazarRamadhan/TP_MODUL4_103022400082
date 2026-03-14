using System;
using System.Collections.Generic;


    // Bagian C: Table-Driven
    class KodePos
    {
        public string getKodePos(string kelurahan)
        {
            Dictionary<string, string> tabel = new Dictionary<string, string>()
            {
                {"Batununggal", "40266"}, {"Kujangsari", "40287"}, {"Mengger", "40267"},
                {"Wates", "40256"}, {"Cijaura", "40287"}, {"Jatisari", "40286"},
                {"Margasari", "40286"}, {"Sekejati", "40286"}, {"Kebonwaru", "40272"},
                {"Maleer", "40274"}
            };

            return tabel.ContainsKey(kelurahan) ? tabel[kelurahan] : "Tidak ditemukan";
        }
    }

    // Bagian E: State-Based Construction
    class DoorMachine
    {
        // Enum untuk merepresentasikan State sesuai diagram di gambar
        public enum State { Terkunci, Terbuka }
        public State currentState;

        public DoorMachine()
        {
            // Instruksi: "asumsikan state awal adalah terkunci"
            currentState = State.Terkunci;
            Console.WriteLine("Pintu terkunci");
        }

        public void BukaPintu()
        {
            if (currentState == State.Terkunci)
            {
                currentState = State.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
        }

        public void KunciPintu()
        {
            if (currentState == State.Terbuka)
            {
                currentState = State.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Simulasi Bagian C
            Console.WriteLine("--- Output Kode Pos ---");
            KodePos kp = new KodePos();
            string kel = "Batununggal";
            Console.WriteLine($"Kelurahan: {kel}, Kode Pos: {kp.getKodePos(kel)}");
            Console.WriteLine();

            // Simulasi Bagian E
            Console.WriteLine("--- Simulasi Door Machine ---");
            DoorMachine pintu = new DoorMachine(); // Output: Pintu terkunci

            // Simulasi perubahan state sesuai diagram
            pintu.BukaPintu();  // Output: Pintu tidak terkunci
            pintu.KunciPintu(); // Output: Pintu terkunci
        }
    }
