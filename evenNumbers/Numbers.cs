using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace evenNumbers
{
    internal class Numbers
    {
        public Numbers(int number)
        {
            this.number = number;
        }

        public int number {  get; set; }

        public override string ToString()
        {
            return number.ToString();
        }
    }
}
