using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net.Practicas.Personas.Domain.Exceptions
{
    public class CurpNotUniqueException : Exception
    {
        public CurpNotUniqueException() : base() { }

        public CurpNotUniqueException(string message) : base(message) { }

        public CurpNotUniqueException(string message, Exception inner) : base(message, inner) { }

    }
}
