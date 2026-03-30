using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class Passwords
    {
        public List<string> passwords = new List<string>();
        
        public void AddPassword(string password)
        {
            passwords.Add(password);
        }
    }
}
