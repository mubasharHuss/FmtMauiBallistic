using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FmtMauiBallistic.Exceptions
{
    public class FmtException : Exception
    {
        public FmtException(string message) : base(message)
        {
        }
    }
}
