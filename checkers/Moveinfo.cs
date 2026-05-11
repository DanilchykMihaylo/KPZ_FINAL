using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace checkers
{
    public struct Moveinfo_f
    {
        public Square From;
        public Square To;
        public List<Square> Captured;
    }
}