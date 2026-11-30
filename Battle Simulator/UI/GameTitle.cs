using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator
{
    internal class GameTitle
    {
        private const string Title = "\t\t\t ===== BATTLE SIMULATOR ===== \n\n\n";

        public static void PrintTitle() // method for printing the Game Title 
        {
            Console.Clear();
            Console.WriteLine(Title);
        }
    }
}
