using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class Erogator
    {
        public Guid Id { get; set; }
        public bool IsOn { get; set; }
        public bool Status { get; set; }
        public int Quantity { get; set; }
        public DrinkC myDrink { get; set; }

        public const int MaxQuantity = 45;

        public Payment paymentSistem = new Payment();
        public Erogator(DrinkC drink)
        {
                Id = Guid.NewGuid();
                IsOn = false;
                Status = false;
                Quantity = 0;
                myDrink = drink;
        }

        public void TurnOn()
        {
            IsOn = true;
            if (Quantity > 0)
            {
                Status = true;
            }
        }

        public void TurnOff()
        { 
            IsOn = false;
            Status = false;
        }

        public void PrintStatus()
        {
            if (Status == false)
            {
                Console.WriteLine("Dispenser out of working.");
            }
            else if (Status == true && Quantity > 0)
            {
                Console.WriteLine("Avaible.");
            }
            else if (Status == true && Quantity == 0)
            {
                Console.WriteLine("Out of stock.");
            }
        }

        public void Refill(int amount)
        {
            if (amount > 0 && amount + Quantity <= 45)
            {
                Quantity += amount;
                if (IsOn == true && Quantity > 0)
                {
                    Status = true;
                }
            }
        }

        public void ChangeDrink(DrinkC newDrink)
        {
            myDrink = newDrink;
        }

        public void CarriesOutDispensing(int temp)
        {
            if (IsOn == true)
            { 
                myDrink.SetTemperature( temp );
                paymentSistem.PaymentCommand(myDrink);
                if (paymentSistem.IsPayed == true)
                { 

                    Quantity -= 1;
                    if (Quantity <= 0)
                    {
                        Console.WriteLine("Out of stock.");
                    }
                }
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Erogator ID: {Id}");
            Console.WriteLine($"Is On: {IsOn}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"Quantity: {Quantity}");
            Console.WriteLine($"Drink Name: {myDrink.Name}");
            Console.WriteLine($"Drink Price: {myDrink.Price}");
        }




    }

}
