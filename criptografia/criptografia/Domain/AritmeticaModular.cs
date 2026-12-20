using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace criptografia.Domain
{
    public static class AritmeticaModular
    {
            public const int MODULO = 26;

        public static int Normalizar(int x)
        {
            return ((x % MODULO) + MODULO) % MODULO;
        }

        public static int InversoModular(int x)
        {
            x = Normalizar(x);
            for (int y = 1; y < MODULO; y++)
                if ((x * y) % MODULO == 1)
                    return y;
            return -1;
        }
    }
}
