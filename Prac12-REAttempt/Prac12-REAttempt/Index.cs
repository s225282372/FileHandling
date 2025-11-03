using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Console;
using System.Threading.Tasks;

namespace Prac12_REAttempt
{
    internal class Index
    {
        string IDNumber;
        int Position;

        public Index(string IDNumber, int Position)
        {
            this.IDNumber = IDNumber;
            this.Position = Position;
        }
        public string getIDNumber()
        {
            return IDNumber;
        }
        public int getPosition()
        {
            return Position;
        }
        public void DisplayObjects()
        {
            WriteLine("ID Number: {0}, Position: {1}", IDNumber, Position);
        }

    }
}
