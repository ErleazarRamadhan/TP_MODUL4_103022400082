using System;
using System.Collections.Generic;
    class KodePos
    {
        public string getKodePos(string kelurahan)
        {
            Dictionary<string, string> tabelKodePos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"Batununggal", "40266"}, {"Kujangsari", "40287"},
                {"Mengger", "40267"}, {"Wates", "40256"},
                {"Cijaura", "40287"}, {"Jatisari", "40286"},
                {"Margasari", "40286"}, {"Sekejati", "40286"},
                {"Kebonwaru", "40272"}, {"Maleer", "40274"}
            };

            return tabelKodePos.TryGetValue(kelurahan, out string kode) ? kode : "Kelurahan tidak ditemukan";
        }
    }



 
