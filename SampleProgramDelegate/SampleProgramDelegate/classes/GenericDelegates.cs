using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleProgramDelegate.classes
{
    public delegate X DisplayOutput<X>(X arg);
    class GenericDelegates
    {
        public static string getMessage(string msg) => msg;
    }
}
