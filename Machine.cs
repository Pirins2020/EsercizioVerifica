using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class Machine
    {
        public List<Erogator> erogators = new List<Erogator>();
        public ListeErogatori erogatori = new ListeErogatori();
        public List<User> users = new List<User>();
        public bool AnUserIsUsingTheMachine { get; set; }
        public Machine()
        {
            AnUserIsUsingTheMachine = false;
            erogators.Add(erogatori.erogator1);
            erogators.Add(erogatori.erogator2);
            erogators.Add(erogatori.erogator3);
            erogators.Add(erogatori.erogator4);
            erogators.Add(erogatori.erogator5);
            erogators.Add(erogatori.erogator6);

        }

        public void AddUser(User user, string name , string key)
        {
            user.Name = name;
            user.Password = key;
            users.Add(user);
        }

        public void Using(string password)
        { 
            if (users.Any(u => u.Password == password))
                AnUserIsUsingTheMachine = true;
        }

        public void PrintUsers()
        {
            Console.WriteLine("Users:");
            foreach (var user in users)
            {
                Console.WriteLine($"User ID: {user.Name}, Password: {user.Password}");
            }
        }

        public void PrintNumberOfErogatorsTurnedOn()
        {
            Console.WriteLine("Erogators turned on:");
            int count = 0;
            foreach (var erogator in erogators)
            {
                if (erogator.IsOn)
                {
                    Console.WriteLine($"Erogator ID: {erogator.Id}, Drink: {erogator.myDrink.Name}");
                    count++;
                }

            }
            Console.WriteLine($"Total number of erogators turned on: {count}");
        }

        public void PrintNumberOfErogators()
        {
            Console.WriteLine($"Number of erogators: {erogators.Count}");
        }

        public void PrintNumberOfErogatorsOutOfStock()
        {
            Console.WriteLine("Erogators out of stock:");
            int count = 0;
            foreach (var erogator in erogators)
            {
                if (erogator.Status == true && erogator.Quantity == 0)
                {
                    Console.WriteLine($"Erogator ID: {erogator.Id}, Drink: {erogator.myDrink.Name}");
                    count++;
                }

            }
            Console.WriteLine($"Total number of erogators out of stock: {count}");


        }

        public void PrintNumberOfErogatorsOutOfWorking()
        {
            Console.WriteLine("Erogators out of working:");
            int count = 0;
            foreach (var erogator in erogators)
            {
                if (erogator.Status == false)
                {
                    Console.WriteLine($"Erogator ID: {erogator.Id}, Drink: {erogator.myDrink.Name}");
                    count++;
                }
            }
            Console.WriteLine($"Total number of erogators out of working: {count}");
        }


        public void RefillErogator(int position, int amount)
        {
            if (position < 1 || position > erogators.Count)
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and " + erogators.Count);
                return;
            }
            erogators[position - 1].Refill(amount);
        }

        public void ChangeDrinkInErogator(int position, DrinkC newDrink)
        {
            if (position < 1 || position > erogators.Count)
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and " + erogators.Count);
                return;
            }
            erogators[position - 1].ChangeDrink(newDrink);
        }

        public void TurnOnErogator(int position)
        {
            if (position < 1 || position > erogators.Count)
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and " + erogators.Count);
                return;
            }
            erogators[position - 1].IsOn = true;
        }

        public void TurnOffErogator(int position)
        {
            if (position < 1 || position > erogators.Count)
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and " + erogators.Count);
                return;
            }
            erogators[position - 1].IsOn = false;

        }

        public void PrintErogatorInfo(int position)
        {
            if (position < 1 || position > erogators.Count)
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and " + erogators.Count);
                return;
            }
            erogators[position - 1].PrintInfo();
        }

        public void BuyDrinkFromErogator(int position, int temp)
        {
            if (position < 1 || position > erogators.Count && AnUserIsUsingTheMachine == true)
            {
                Console.WriteLine("Invalid position. Please enter a number between 1 and " + erogators.Count);
                return;
            }
            erogators[position - 1].CarriesOutDispensing(temp);
            AnUserIsUsingTheMachine = false;
        }

        public void PrintAllErogatorsInfo()
        {
            Console.WriteLine("All erogators info:");
            foreach (var erogator in erogators)
            {
                erogator.PrintInfo();
                Console.WriteLine();
            }
        }
    }
}
