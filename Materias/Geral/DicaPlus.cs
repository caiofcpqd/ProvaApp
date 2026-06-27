using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaApp.Materias.Geral
{
    public class DicaPlus
    {
        private string dica;
        private bool unlock;

        public bool pOnDica
        {
            get { return unlock; }
            set { unlock = value; }
        }

        public string pDica
        {
            get { return dica; }
            set { dica = value; }
        }
    }
}
