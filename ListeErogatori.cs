using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class ListeErogatori
    {
        public Erogator erogator1 = new Erogator(new DrinkC("Cofee", false, 1.5));
        public Erogator erogator2 = new Erogator(new DrinkC("Tea", false, 1.0));
        public Erogator erogator3 = new Erogator(new DrinkC("Hot Tea", false, 1.0));
        public Erogator erogator4 = new Erogator(new DrinkC("Cold Cofee", false, 1.5));
        public Erogator erogator5 = new Erogator(new DrinkC("Sparkling Water", false, 2.0));
        public Erogator erogator6 = new Erogator(new DrinkC("Hot Chocolate", false, 2.0));


        
    }
}
