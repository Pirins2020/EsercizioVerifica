using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;

namespace EsercizioVerifica
{
    public class Program
    {
        static void Main(string[] args)
        {
            Machine machine = new Machine();
            Console.WriteLine("Welcome to the drink machine!");
            Console.WriteLine("Please enter your password to use the machine:");
            var exit = false;
            string password = Console.ReadLine();
            if (password == "CopriteTastieraConMano")
            {
                while(exit == false)
                {
                    Console.Clear();
                    Console.WriteLine("Welcome Admin");
                    Console.WriteLine("- For see the number of erogators turned on; press [A] ");
                    Console.WriteLine("- For see the number of erogators out of stock; press [B] ");
                    Console.WriteLine("- For see the number of erogators out of working; press [C] ");
                    Console.WriteLine("- For see the number of all erogators; press [D] ");
                    Console.WriteLine("- For affirm the refill of a erogator; press [E]");
                    Console.WriteLine("- For change drink in a erogator; press [F]");
                    Console.WriteLine("- For turn on an erogator; press [G]");
                    Console.WriteLine("- For turn off an erogator; press [H]");
                    Console.WriteLine("- For see the info of an erogator; press [I]");
                    Console.WriteLine("- For see the info of all erogators; press [J]");
                    Console.WriteLine("- For exit; press [K]");
                    ConsoleKeyInfo pulsante = Console.ReadKey();

                    if (pulsante.Key == ConsoleKey.A)
                    {
                        Console.Clear();
                        machine.PrintNumberOfErogatorsTurnedOn();
                        ConsoleKeyInfo cont = Console.ReadKey();
                        
                        while (cont.Key != ConsoleKey.W)
                        { 
                            cont = Console.ReadKey();
                            Console.Clear();
                            Console.WriteLine("Press [W] for return into the menu");
                        }
                    }
                    else if (pulsante.Key == ConsoleKey.B)
                    {
                        Console.Clear();
                        machine.PrintNumberOfErogatorsOutOfStock();
                        ConsoleKeyInfo cont = Console.ReadKey();
                        while (cont.Key != ConsoleKey.W)
                        {
                            cont = Console.ReadKey();
                            Console.Clear();
                            Console.WriteLine("Press [W] for return into the menu");
                        }
                    }
                }
            }



        }
            
    }
}
       
