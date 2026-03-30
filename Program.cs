using System.Security.Cryptography.X509Certificates;

namespace EsercizioVerifica
{
    public class Program
    {
        static void Main(string[] args)
        { 
            Machine machine = new Machine();
            Console.WriteLine("Welcome to the drink machine!");
            Console.WriteLine("Please enter your password to use the machine:");
            string password = Console.ReadLine();
            if (password == "CopriteTastieraConMano")
            {
                Console.WriteLine("Welcome Admin");
                Console.WriteLine("- For ");
            }



            try
            {
                User user = new User(password);
                machine.AddUser(user);
                machine.Using(password);
                if (machine.AnUserIsUsingTheMachine)
                {
                    Console.WriteLine("You can use the machine now.");
                    machine.PrintNumberOfErogators();
                    machine.PrintNumberOfErogatorsTurnedOn();
                    machine.PrintNumberOfErogatorsOutOfStock();
                }
                else
                {
                    Console.WriteLine("Invalid password. You cannot use the machine.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
    }
}
       
