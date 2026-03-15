using System;

namespace Aurel_Adestira_Salsabila_modul4_103082400041
{
    internal class PosisiKarakterGame
    {
        enum State
        {
            Berdiri,
            Jongkok,
            Tengkurap,
            Terbang
        }

        private State state;

        public PosisiKarakterGame()
        {
            state = State.Berdiri;
            Console.WriteLine("posisi standby");
        }

        public void TombolS()
        {
            if (state == State.Berdiri)
            {
                state = State.Jongkok;
                Console.WriteLine("Karakter Jongkok");
            }
            else if (state == State.Jongkok)
            {
                state = State.Tengkurap;
                Console.WriteLine("posisi istirahat");
            }
            else if (state == State.Terbang)
            {
                state = State.Jongkok;
                Console.WriteLine("posisi landing");
            }
        }

        public void TombolW()
        {
            if (state == State.Jongkok)
            {
                state = State.Berdiri;
                Console.WriteLine("posisi standby");
            }
            else if (state == State.Tengkurap)
            {
                state = State.Jongkok;
                Console.WriteLine("Karakter Jongkok");
            }
        }

        public void TombolX()
        {
            if (state == State.Berdiri)
            {
                state = State.Terbang;
                Console.WriteLine("posisi take off");
            }
        }
    }
}
