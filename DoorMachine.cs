using System;

namespace TP_MOD4_103022400054
{
    public class DoorMachine
    {
        public enum State { Terkunci, Terbuka }
        public State currentState;

        public DoorMachine()
        {
            currentState = State.Terkunci;
            Console.WriteLine("Pintu terkunci");
        }

        public void PerubahanState(string aksi)
        {
            if (currentState == State.Terkunci && aksi == "BukaPintu")
            {
                currentState = State.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
            else if (currentState == State.Terbuka && aksi == "KunciPintu")
            {
                currentState = State.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
        }
    }
}