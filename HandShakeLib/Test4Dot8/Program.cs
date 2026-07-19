using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HandShakeLib_net48;

namespace Test4Dot8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HandShakeSettings settings = new HandShakeSettings();
            HandshakeService s = new HandshakeService(settings);
            s.TestHandshake();
        }
    }
}
