using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class User
    {
        Passwords passwords = new Passwords();
        public string Password { get; set; }
        public string Name { get; set; }


        public User(string password, string name)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("La password non può essere vuota.");
            }
            else if (password.Length < 6 || password.Length > 6)
            { 
                Console.WriteLine("La password deve essere lunga esattamente 6 caratteri.");
            }
            else if (passwords.passwords.Contains(password))
            {
                Console.WriteLine("La password è già in uso. Scegli una password diversa.");
            }
            else
            {
                Password = password;
                passwords.AddPassword(password);
            }
            Name = name;
        }
    }
}
