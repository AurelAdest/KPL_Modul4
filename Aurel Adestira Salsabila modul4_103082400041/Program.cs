using System;

namespace Aurel_Adestira_Salsabila_modul4_103082400041
{
    class Program
    {
        static void Main(string[] args)
        {
            KodeBuah kode = new KodeBuah();
            kode.getKodeBuah();

            Console.WriteLine("\n");

            PosisiKarakterGame posisi = new PosisiKarakterGame();

            posisi.TombolX();
            posisi.TombolS();
            posisi.TombolS();
            posisi.TombolW();
            posisi.TombolW();
        }
    }
}
